using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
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
/// Tiện ích băm và xác thực mật khẩu bằng PBKDF2-SHA256 kèm salt ngẫu nhiên.
/// </summary>
public static class PasswordHashHelper
{
    private const string Prefix = "PBKDF2$";
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    /// <summary>Tạo chuỗi băm PBKDF2-SHA256 cho mật khẩu đầu vào.</summary>
    public static string Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Mật khẩu không được rỗng.", nameof(password));

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
        return $"{Prefix}{Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }

    /// <summary>Kiểm tra mật khẩu thô với chuỗi băm PBKDF2 (hoặc mật khẩu lưu trữ) theo thời gian hằng.</summary>
    public static bool Verify(string? password, string? storedHashOrPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHashOrPassword))
            return false;

        if (storedHashOrPassword.StartsWith(Prefix, StringComparison.Ordinal))
        {
            var parts = storedHashOrPassword.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], out var iter) || iter <= 0)
                return false;

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iter, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch
            {
                return false;
            }
        }

        var actualBytes = Encoding.UTF8.GetBytes(password);
        var expectedBytes = Encoding.UTF8.GetBytes(storedHashOrPassword);
        return CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes);
    }
}

/// <summary>
/// Triển khai dịch vụ xác thực phiên đăng nhập và chuyển tổ chức đa tenant.
/// Cookie phiên <c>cskh_user</c> được ký/mã hóa qua ASP.NET Core DataProtection để chống giả mạo.
/// </summary>
public class AuthSessionService(AppDbContext db, ITenantContext tenant, IDataProtectionProvider dataProtection) : IAuthSessionService
{
    private const string ProtectorPurpose = "MiniCSKH.Session.v1";
    private static readonly string DemoAdminPasswordHash =
        PasswordHashHelper.Hash(Environment.GetEnvironmentVariable("MINICSKH_ADMIN_PASSWORD") ?? MiniCSKH.Data.Seeder.DemoPassword());

    private readonly IDataProtector _protector = dataProtection.CreateProtector(ProtectorPurpose);

    private record AuthSessionPayload(string UserCode, string UserName, string Email, string DepartmentCode, string Role, Guid OrgId);

    private record Account(AuthSessionPayload Session, bool Active, string? PasswordHash);

    /// <inheritdoc />
    public Task<List<AuthOrgDto>> ListOrgsAsync() =>
        db.Orgs.IgnoreQueryFilters()
            .OrderBy(o => o.CreatedAt)
            .Select(o => new AuthOrgDto(o.Id, o.Name, o.ApiKey, o.CreatedAt))
            .ToListAsync();

    /// <inheritdoc />
    public async Task<AuthUserView> GetCurrentSessionAsync(string? rawSessionCookie)
    {
        var org = await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(o => o.Id == tenant.OrgId)
            ?? await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync();

        var orgId = org?.Id ?? tenant.OrgId;
        var orgName = org?.Name ?? "Demo CSKH";
        var orgApiKey = org?.ApiKey ?? TenantContext.DefaultApiKey;

        if (string.IsNullOrWhiteSpace(rawSessionCookie))
            return new AuthUserView(false, null, null, null, null, null, orgId, orgName, "");

        try
        {
            var json = _protector.Unprotect(rawSessionCookie);
            var info = JsonSerializer.Deserialize<AuthSessionPayload>(json);
            if (info == null || string.IsNullOrWhiteSpace(info.UserCode))
                return new AuthUserView(false, null, null, null, null, null, orgId, orgName, "");

            // Đọc lại tài khoản mỗi lần: khóa hoặc hạ quyền phải có hiệu lực ngay, không chờ cookie hết hạn.
            var account = await FindAccountAsync(info.OrgId, info.UserCode.ToLowerInvariant());
            if (account is not { Active: true })
                return new AuthUserView(false, null, null, null, null, null, orgId, orgName, "");

            var own = await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(o => o.Id == info.OrgId);
            var user = account.Session;
            return new AuthUserView(
                true,
                user.UserCode,
                user.UserName,
                user.Email,
                user.DepartmentCode,
                user.Role,
                user.OrgId,
                own?.Name ?? orgName,
                own?.ApiKey ?? orgApiKey);
        }
        catch (Exception ex)
        {
            Serilog.Log.Debug(ex, "Không thể giải mã cookie phiên cskh_user.");
            return new AuthUserView(false, null, null, null, null, null, orgId, orgName, "");
        }
    }

    /// <summary>Tìm tài khoản theo thứ tự: người dùng hệ thống, chuyên viên, quản trị mặc định.</summary>
    private async Task<Account?> FindAccountAsync(Guid orgId, string lowEmail)
    {
        var sysUser = await db.SysUsers.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(u => u.OrgId == orgId &&
                (u.UserCode.ToLower() == lowEmail || (u.EMail != null && u.EMail.ToLower() == lowEmail)));
        if (sysUser != null)
            return new Account(new AuthSessionPayload(
                sysUser.UserCode,
                string.IsNullOrWhiteSpace(sysUser.UserName) ? sysUser.UserCode : sysUser.UserName,
                sysUser.EMail ?? sysUser.UserCode,
                sysUser.DepartmentCode ?? "CSKH",
                sysUser.FlagSysAdmin == "1" ? "Admin" : "Agent",
                orgId), sysUser.FlagActive != "0", sysUser.PasswordHash);

        var agent = await db.Agents.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(a => a.OrgId == orgId && a.Email.ToLower() == lowEmail);
        if (agent != null)
            return new Account(new AuthSessionPayload(agent.Email, agent.Name, agent.Email, agent.DepartmentCode ?? "CSKH", "Agent", orgId),
                agent.IsActive, agent.PasswordHash);

        return lowEmail is "admin@cskh.vn" or "admin"
            ? new Account(new AuthSessionPayload("admin@cskh.vn", "Quản trị CSKH", "admin@cskh.vn", "CSKH", "Admin", orgId), true, DemoAdminPasswordHash)
            : null;
    }

    /// <inheritdoc />
    public async Task<AuthLoginResult> LoginAsync(string? email, string? password, string? orgApiKey)
    {
        var cleanEmail = (email ?? "").Trim();
        var cleanPass = password ?? "";
        if (string.IsNullOrWhiteSpace(cleanEmail) || string.IsNullOrWhiteSpace(cleanPass))
            return new AuthLoginResult(false, 400, "Vui lòng nhập đầy đủ email/tài khoản và mật khẩu.");

        Org? org = null;
        if (!string.IsNullOrWhiteSpace(orgApiKey))
            org = await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(o => o.ApiKey == orgApiKey.Trim());

        org ??= await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(o => o.Id == tenant.OrgId)
            ?? await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync();

        var targetOrgId = org?.Id ?? TenantContext.DefaultOrgId;
        var lowEmail = cleanEmail.ToLowerInvariant();

        var account = await FindAccountAsync(targetOrgId, lowEmail);
        if (account == null)
            return new AuthLoginResult(false, 401, $"Không tìm thấy tài khoản '{cleanEmail}' trong hệ thống (thử ha@cskh.vn hoặc admin@cskh.vn).");

        if (!account.Active)
            return new AuthLoginResult(false, 401, $"Tài khoản '{cleanEmail}' đang bị tạm khóa.");

        if (!PasswordHashHelper.Verify(cleanPass, account.PasswordHash))
            return new AuthLoginResult(false, 401, "Email/tài khoản hoặc mật khẩu không đúng.");

        var session = account.Session;
        var encoded = _protector.Protect(JsonSerializer.Serialize(session));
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

        var org = await db.Orgs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(o => o.ApiKey == orgApiKey.Trim());
        if (org == null)
            return new AuthSwitchOrgResult(false, 404, "Không tìm thấy tổ chức.");

        return new AuthSwitchOrgResult(true, 200, null, org);
    }
}
