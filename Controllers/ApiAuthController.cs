using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using VinaCore.Core.Consent;

namespace MiniCSKH.Controllers;

/// <summary>
/// API xác thực phiên đăng nhập và chuyển tổ chức (Multi-tenant) cho giao diện SkyCS Contact Center 360°.
/// Lưu phiên qua cookie <c>cskh_user</c> (HttpOnly) và <c>org_key</c>, ủy quyền nghiệp vụ cho <see cref="IAuthSessionService"/>.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class ApiAuthController(IAuthSessionService authSvc, ITenantContext tenant) : ControllerBase
{
    /// <summary>Tên cookie lưu phiên đăng nhập người dùng.</summary>
    public const string UserCookieName = "cskh_user";

    /// <summary>Lấy danh sách tổ chức và tổ chức đang được chọn trong phiên.</summary>
    [HttpGet("orgs")]
    public async Task<IActionResult> Orgs()
    {
        // ApiKey là chìa khóa dữ liệu của tổ chức: khách không thấy gì, chỉ Admin SSO thấy mọi tổ chức.
        if (User.Identity?.IsAuthenticated != true)
            return Ok(new { items = Array.Empty<AuthOrgDto>(), currentOrgKey = (string?)null, currentOrgId = tenant.OrgId });

        var list = await authSvc.ListOrgsAsync();
        var isSsoAdmin = User.Identity.AuthenticationType != "CskhCookie"
            && User.Claims.Any(c => (c.Type is "role" or System.Security.Claims.ClaimTypes.Role) && (c.Value is "Admin" or "SuperAdmin"));
        if (!isSsoAdmin) list = list.Where(o => o.Id == tenant.OrgId).ToList();
        Request.Cookies.TryGetValue(TenantContext.CookieName, out var curKey);
        return Ok(new { items = list, currentOrgKey = curKey ?? TenantContext.DefaultApiKey, currentOrgId = tenant.OrgId });
    }

    /// <summary>Kiểm tra trạng thái phiên đăng nhập hiện tại của người dùng.</summary>
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        Request.Cookies.TryGetValue(UserCookieName, out var raw);
        var session = await authSvc.GetCurrentSessionAsync(raw);
        return Ok(session);
    }

    /// <summary>Đăng nhập hệ thống theo tài khoản chuyên viên và tổ chức mục tiêu.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginReq? req)
    {
        var res = await authSvc.LoginAsync(req?.Email, req?.Password, req?.OrgApiKey);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { ok = false, error = res.Error });

        var opt = new CookieOptions { HttpOnly = true, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(7) };
        Response.Cookies.Append(UserCookieName, res.EncodedSessionCookie!, opt);

        if (res.Organization != null)
        {
            var orgOpt = new CookieOptions { HttpOnly = false, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(30) };
            Response.Cookies.Append(TenantContext.CookieName, res.Organization.ApiKey, orgOpt);
            Response.Cookies.Append("org_name", res.Organization.Name, orgOpt);
        }

        return Ok(new { ok = true, user = res.User });
    }

    /// <summary>Chuyển tổ chức làm việc hiện tại (Multi-tenant) thông qua OrgApiKey.</summary>
    [HttpPost("switch-org")]
    public async Task<IActionResult> SwitchOrg([FromBody] SwitchOrgReq? req)
    {
        var res = await authSvc.ResolveSwitchOrgAsync(req?.OrgApiKey);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { ok = false, error = res.Error });

        var org = res.Organization!;
        var orgOpt = new CookieOptions { HttpOnly = false, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(30) };
        Response.Cookies.Append(TenantContext.CookieName, org.ApiKey, orgOpt);
        Response.Cookies.Append("org_name", org.Name, orgOpt);
        return Ok(new { ok = true, orgId = org.Id, orgName = org.Name, orgApiKey = org.ApiKey });
    }

    /// <summary>Đăng ký tài khoản Chuyên viên CSKH kèm đồng thuận NĐ 13/2023/NĐ-CP 2 mức (khóa 400 nếu thiếu Mức 1).</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterReq? req, CancellationToken ct)
    {
        if (req == null || !req.ConsentProfileAndLogin)
        {
            return BadRequest(new
            {
                ok = false,
                error = "Bạn phải đồng ý Điều khoản Lưu trữ Dữ liệu Cá nhân (Mức 1 - NĐ 13/2023/NĐ-CP) trước khi đăng ký."
            });
        }

        var email = (req.Email ?? "").Trim().ToLowerInvariant();
        var fullName = (req.FullName ?? "").Trim();
        var password = req.Password ?? "";
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(fullName) || password.Length < 4)
            return BadRequest(new { ok = false, error = "Vui lòng nhập đầy đủ Họ tên, Email và Mật khẩu (tối thiểu 4 ký tự)." });

        var db = HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var org = !string.IsNullOrWhiteSpace(req.OrgApiKey)
            ? await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.ApiKey == req.OrgApiKey.Trim(), ct)
            : null;
        org ??= await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.Id == tenant.OrgId, ct)
            ?? await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(ct);

        var targetOrgId = org?.Id ?? TenantContext.DefaultOrgId;
        var exists = await db.Agents.IgnoreQueryFilters().AnyAsync(a => a.OrgId == targetOrgId && a.Email.ToLower() == email, ct)
            || await db.SysUsers.IgnoreQueryFilters().AnyAsync(u => u.OrgId == targetOrgId && (u.UserCode.ToLower() == email || (u.EMail != null && u.EMail.ToLower() == email)), ct);
        if (exists)
            return Conflict(new { ok = false, error = $"Tài khoản '{email}' đã tồn tại." });

        var agent = new Agent
        {
            OrgId = targetOrgId,
            Name = fullName,
            Email = email,
            DepartmentCode = "CSKH",
            IsActive = true,
            PasswordHash = PasswordHashHelper.Hash(password)
        };
        db.Agents.Add(agent);
        await db.SaveChangesAsync(ct);

        var consentStore = HttpContext.RequestServices.GetService<VinaConsentStore>();
        if (consentStore != null)
        {
            await consentStore.AcceptAsync(new AcceptConsentRequest(
                UserId: email,
                Email: email,
                FullName: fullName,
                Phone: req.Phone,
                Role: "Agent",
                SystemCode: "MiniCSKH",
                ConsentProfileAndLogin: true,
                ConsentPreferencesAndAiHistory: req.ConsentPreferencesAndAiHistory,
                PolicyVersion: string.IsNullOrWhiteSpace(req.PolicyVersion) ? VinaConsentPolicy.Default.PolicyVersion : req.PolicyVersion),
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                Request.Headers.UserAgent.ToString(),
                ct);
        }

        var loginRes = await authSvc.LoginAsync(email, password, org?.ApiKey);
        if (!loginRes.Ok)
            return StatusCode(loginRes.HttpStatus, new { ok = false, error = loginRes.Error });

        var opt = new CookieOptions { HttpOnly = true, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(7) };
        Response.Cookies.Append(UserCookieName, loginRes.EncodedSessionCookie!, opt);
        if (loginRes.Organization != null)
        {
            var orgOpt = new CookieOptions { HttpOnly = false, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(30) };
            Response.Cookies.Append(TenantContext.CookieName, loginRes.Organization.ApiKey, orgOpt);
            Response.Cookies.Append("org_name", loginRes.Organization.Name, orgOpt);
        }

        return Ok(new { ok = true, user = loginRes.User });
    }

    /// <summary>Đăng xuất khỏi phiên làm việc hiện tại và xóa cookie phiên.</summary>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(UserCookieName);
        return Ok(new { ok = true });
    }

    /// <summary>Dữ liệu yêu cầu đăng nhập.</summary>
    public record LoginReq(string? Email, string? Password, string? OrgApiKey);

    /// <summary>Dữ liệu yêu cầu đăng ký kèm đồng thuận NĐ 13/2023.</summary>
    public record RegisterReq(
        string? FullName,
        string? Email,
        string? Password,
        string? Phone,
        string? OrgApiKey,
        bool ConsentProfileAndLogin,
        bool ConsentPreferencesAndAiHistory,
        string? PolicyVersion);

    /// <summary>Dữ liệu yêu cầu chuyển tổ chức.</summary>
    public record SwitchOrgReq(string? OrgApiKey);
}
