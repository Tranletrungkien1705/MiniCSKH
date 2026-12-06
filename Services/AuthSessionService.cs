using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

/// <summary>Thông tin tổ chức trả về cho màn hình đăng nhập và chuyển đơn vị.</summary>
public record AuthOrgDto(Guid Id, string Name, string ApiKey, DateTime CreatedAt);

/// <summary>Thông tin phiên làm việc của chuyên viên / quản trị viên hiện tại.</summary>
public record AuthUserView(
    bool Authenticated,
    string? UserCode,
    string? UserName,
    string? Email,
    string? DepartmentCode,
    string? Role,
    Guid OrgId,
    string OrgName,
    string OrgApiKey);

/// <summary>Kết quả thao tác đăng nhập hệ thống.</summary>
public record AuthLoginResult(
    bool Ok,
    int HttpStatus,
    string? Error,
    AuthUserView? User = null,
    string? EncodedSessionCookie = null,
    Org? Organization = null);

/// <summary>Kết quả thao tác chuyển tổ chức làm việc (Multi-tenant).</summary>
public record AuthSwitchOrgResult(
    bool Ok,
    int HttpStatus,
    string? Error,
    Org? Organization = null);

/// <summary>
/// Tầng dịch vụ xác thực phiên đăng nhập nhẹ và chuyển tổ chức (Multi-tenant) cho SkyCS Contact Center 360°.
/// Tách biệt truy vấn dữ liệu người dùng/tổ chức khỏi Controller theo nguyên lý SOLID (SRP &amp; DIP).
/// </summary>
public interface IAuthSessionService
{
    /// <summary>Lấy danh sách toàn bộ tổ chức hiện có trong hệ thống.</summary>
    Task<List<AuthOrgDto>> ListOrgsAsync();

    /// <summary>Giải mã cookie phiên hiện tại và trả về thông tin người dùng cùng tổ chức đang hoạt động.</summary>
    Task<AuthUserView> GetCurrentSessionAsync(string? rawSessionCookie);

    /// <summary>Xác thực tài khoản chuyên viên hoặc quản trị viên theo tổ chức đích.</summary>
    Task<AuthLoginResult> LoginAsync(string? email, string? password, string? orgApiKey);

    /// <summary>Kiểm tra và trả về tổ chức đích khi người dùng chuyển đơn vị làm việc.</summary>
    Task<AuthSwitchOrgResult> ResolveSwitchOrgAsync(string? orgApiKey);
}

/// <summary>
/// Triển khai dịch vụ xác thực phiên đăng nhập và chuyển tổ chức đa tenant.
/// </summary>
public class AuthSessionService(AppDbContext db, ITenantContext tenant) : IAuthSessionService
{
    private record AuthSessionPayload(string UserCode, string UserName, string Email, string DepartmentCode, string Role);

    /// <inheritdoc />
    public Task<List<AuthOrgDto>> ListOrgsAsync() =>
        db.Orgs.IgnoreQueryFilters()
            .OrderBy(o => o.CreatedAt)
            .Select(o => new AuthOrgDto(o.Id, o.Name, o.ApiKey, o.CreatedAt))
            .ToListAsync();

    /// <inheritdoc />
    public async Task<AuthUserView> GetCurrentSessionAsync(string? rawSessionCookie)
    {
        var org = await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.Id == tenant.OrgId)
            ?? await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync();

        var orgId = org?.Id ?? tenant.OrgId;
        var orgName = org?.Name ?? "Demo CSKH";
        var orgApiKey = org?.ApiKey ?? TenantContext.DefaultApiKey;

        if (string.IsNullOrWhiteSpace(rawSessionCookie))
            return new AuthUserView(false, null, null, null, null, null, orgId, orgName, orgApiKey);

        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(rawSessionCookie));
            var info = JsonSerializer.Deserialize<AuthSessionPayload>(json);
            if (info == null || string.IsNullOrWhiteSpace(info.UserCode))
                return new AuthUserView(false, null, null, null, null, null, orgId, orgName, orgApiKey);

            return new AuthUserView(
                true,
                info.UserCode,
                info.UserName,
                info.Email,
                info.DepartmentCode,
                info.Role,
                orgId,
                orgName,
                orgApiKey);
        }
        catch
        {
            return new AuthUserView(false, null, null, null, null, null, orgId, orgName, orgApiKey);
        }
    }

    /// <inheritdoc />
    public async Task<AuthLoginResult> LoginAsync(string? email, string? password, string? orgApiKey)
    {
        var cleanEmail = (email ?? "").Trim();
        var cleanPass = password ?? "";
        if (string.IsNullOrWhiteSpace(cleanEmail) || string.IsNullOrWhiteSpace(cleanPass))
            return new AuthLoginResult(false, 400, "Vui lòng nhập đầy đủ email/tài khoản và mật khẩu.");

        if (cleanPass.Length < 3)
            return new AuthLoginResult(false, 401, "Mật khẩu phải có ít nhất 3 ký tự.");

        Org? org = null;
        if (!string.IsNullOrWhiteSpace(orgApiKey))
            org = await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.ApiKey == orgApiKey.Trim());

        org ??= await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.Id == tenant.OrgId)
            ?? await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync();

        var targetOrgId = org?.Id ?? TenantContext.DefaultOrgId;
        var lowEmail = cleanEmail.ToLowerInvariant();

        var sysUser = await db.SysUsers.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.OrgId == targetOrgId &&
                (u.UserCode.ToLower() == lowEmail || (u.EMail != null && u.EMail.ToLower() == lowEmail)));

        var agent = sysUser == null
            ? await db.Agents.IgnoreQueryFilters()
                .FirstOrDefaultAsync(a => a.OrgId == targetOrgId && a.Email.ToLower() == lowEmail)
            : null;

        AuthSessionPayload? session = null;
        if (sysUser != null)
        {
            if (sysUser.FlagActive == "0")
                return new AuthLoginResult(false, 401, $"Tài khoản '{cleanEmail}' đang bị tạm khóa.");

            session = new AuthSessionPayload(
                sysUser.UserCode,
                string.IsNullOrWhiteSpace(sysUser.UserName) ? sysUser.UserCode : sysUser.UserName,
                sysUser.EMail ?? sysUser.UserCode,
                sysUser.DepartmentCode ?? "CSKH",
                sysUser.FlagSysAdmin == "1" ? "Admin" : "Agent");
        }
        else if (agent != null)
        {
            session = new AuthSessionPayload(agent.Email, agent.Name, agent.Email, agent.DepartmentCode ?? "CSKH", "Agent");
        }
        else if (lowEmail is "admin@cskh.vn" or "admin")
        {
            session = new AuthSessionPayload("admin@cskh.vn", "Quản trị CSKH", "admin@cskh.vn", "CSKH", "Admin");
        }

        if (session == null)
            return new AuthLoginResult(false, 401, $"Không tìm thấy tài khoản '{cleanEmail}' trong hệ thống (thử ha@cskh.vn hoặc admin@cskh.vn).");

        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(session)));
        var userView = new AuthUserView(
            true,
            session.UserCode,
            session.UserName,
            session.Email,
            session.DepartmentCode,
            session.Role,
            targetOrgId,
            org?.Name ?? "Demo CSKH",
            org?.ApiKey ?? TenantContext.DefaultApiKey);

        return new AuthLoginResult(true, 200, null, userView, encoded, org);
    }

    /// <inheritdoc />
    public async Task<AuthSwitchOrgResult> ResolveSwitchOrgAsync(string? orgApiKey)
    {
        if (string.IsNullOrWhiteSpace(orgApiKey))
            return new AuthSwitchOrgResult(false, 400, "Cần OrgApiKey.");

        var org = await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.ApiKey == orgApiKey.Trim());
        if (org == null)
            return new AuthSwitchOrgResult(false, 404, "Không tìm thấy tổ chức.");

        return new AuthSwitchOrgResult(true, 200, null, org);
    }
}
