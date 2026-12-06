using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Data;
using MiniCSKH.Services;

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
        var list = await authSvc.ListOrgsAsync();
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

    /// <summary>Đăng xuất khỏi phiên làm việc hiện tại và xóa cookie phiên.</summary>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(UserCookieName);
        return Ok(new { ok = true });
    }

    /// <summary>Dữ liệu yêu cầu đăng nhập.</summary>
    public record LoginReq(string? Email, string? Password, string? OrgApiKey);

    /// <summary>Dữ liệu yêu cầu chuyển tổ chức.</summary>
    public record SwitchOrgReq(string? OrgApiKey);
}
