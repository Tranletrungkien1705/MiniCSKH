using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Controllers;

/// <summary>
/// API xác thực & chuyển tổ chức cho React SPA.
/// Lưu phiên nhẹ qua cookie cskh_user (HttpOnly) và org_key (multi-tenant) để giữ tương thích 100% với các API nghiệp vụ hiện có.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class ApiAuthController(AppDbContext db, ITenantContext tenant) : ControllerBase
{
    public const string UserCookieName = "cskh_user";

    [HttpGet("orgs")]
    public async Task<IActionResult> Orgs()
    {
        var list = await db.Orgs.IgnoreQueryFilters()
            .OrderBy(o => o.CreatedAt)
            .Select(o => new { o.Id, o.Name, o.ApiKey, o.CreatedAt })
            .ToListAsync();
        Request.Cookies.TryGetValue(TenantContext.CookieName, out var curKey);
        return Ok(new { items = list, currentOrgKey = curKey ?? TenantContext.DefaultApiKey, currentOrgId = tenant.OrgId });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var org = await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.Id == tenant.OrgId)
            ?? await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync();

        if (!Request.Cookies.TryGetValue(UserCookieName, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            return Ok(new
            {
                authenticated = false,
                orgId = org?.Id ?? tenant.OrgId,
                orgName = org?.Name ?? "Demo CSKH",
                orgApiKey = org?.ApiKey ?? TenantContext.DefaultApiKey
            });
        }

        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(raw));
            var info = JsonSerializer.Deserialize<AuthSessionDto>(json);
            if (info == null || string.IsNullOrWhiteSpace(info.UserCode))
                return Ok(new { authenticated = false });

            return Ok(new
            {
                authenticated = true,
                userCode = info.UserCode,
                userName = info.UserName,
                email = info.Email,
                departmentCode = info.DepartmentCode,
                role = info.Role,
                orgId = org?.Id ?? tenant.OrgId,
                orgName = org?.Name ?? "Demo CSKH",
                orgApiKey = org?.ApiKey ?? TenantContext.DefaultApiKey
            });
        }
        catch
        {
            return Ok(new { authenticated = false });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginReq? req)
    {
        var email = (req?.Email ?? "").Trim();
        var password = req?.Password ?? "";
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return BadRequest(new { ok = false, error = "Vui lòng nhập đầy đủ email/tài khoản và mật khẩu." });

        if (password.Length < 3)
            return Unauthorized(new { ok = false, error = "Mật khẩu phải có ít nhất 3 ký tự." });

        // Xác định tổ chức đích
        Org? org = null;
        if (!string.IsNullOrWhiteSpace(req?.OrgApiKey))
        {
            org = await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.ApiKey == req.OrgApiKey.Trim());
        }
        org ??= await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.Id == tenant.OrgId)
            ?? await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync();

        var targetOrgId = org?.Id ?? TenantContext.DefaultOrgId;
        var lowEmail = email.ToLowerInvariant();

        // Tìm trong SysUsers hoặc Agents của tổ chức (hoặc mặc định admin@cskh.vn)
        var sysUser = await db.SysUsers.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.OrgId == targetOrgId &&
                (u.UserCode.ToLower() == lowEmail || (u.EMail != null && u.EMail.ToLower() == lowEmail)));

        var agent = sysUser == null
            ? await db.Agents.IgnoreQueryFilters()
                .FirstOrDefaultAsync(a => a.OrgId == targetOrgId && a.Email.ToLower() == lowEmail)
            : null;

        AuthSessionDto? session = null;
        if (sysUser != null)
        {
            if (sysUser.FlagActive == "0")
                return Unauthorized(new { ok = false, error = $"Tài khoản '{email}' đang bị tạm khóa." });
            session = new AuthSessionDto(
                sysUser.UserCode,
                string.IsNullOrWhiteSpace(sysUser.UserName) ? sysUser.UserCode : sysUser.UserName,
                sysUser.EMail ?? sysUser.UserCode,
                sysUser.DepartmentCode ?? "CSKH",
                sysUser.FlagSysAdmin == "1" ? "Admin" : "Agent");
        }
        else if (agent != null)
        {
            session = new AuthSessionDto(agent.Email, agent.Name, agent.Email, agent.DepartmentCode ?? "CSKH", "Agent");
        }
        else if (lowEmail is "admin@cskh.vn" or "admin")
        {
            session = new AuthSessionDto("admin@cskh.vn", "Quản trị CSKH", "admin@cskh.vn", "CSKH", "Admin");
        }

        if (session == null)
            return Unauthorized(new { ok = false, error = $"Không tìm thấy tài khoản '{email}' trong hệ thống (thử ha@cskh.vn hoặc admin@cskh.vn)." });

        var opt = new CookieOptions { HttpOnly = true, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(7) };
        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(session)));
        Response.Cookies.Append(UserCookieName, encoded, opt);

        if (org != null)
        {
            var orgOpt = new CookieOptions { HttpOnly = false, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(30) };
            Response.Cookies.Append(TenantContext.CookieName, org.ApiKey, orgOpt);
            Response.Cookies.Append("org_name", org.Name, orgOpt);
        }

        return Ok(new
        {
            ok = true,
            user = new
            {
                authenticated = true,
                userCode = session.UserCode,
                userName = session.UserName,
                email = session.Email,
                departmentCode = session.DepartmentCode,
                role = session.Role,
                orgId = targetOrgId,
                orgName = org?.Name ?? "Demo CSKH",
                orgApiKey = org?.ApiKey ?? TenantContext.DefaultApiKey
            }
        });
    }

    [HttpPost("switch-org")]
    public async Task<IActionResult> SwitchOrg([FromBody] SwitchOrgReq? req)
    {
        if (string.IsNullOrWhiteSpace(req?.OrgApiKey))
            return BadRequest(new { ok = false, error = "Cần OrgApiKey." });

        var org = await db.Orgs.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.ApiKey == req.OrgApiKey.Trim());
        if (org == null)
            return NotFound(new { ok = false, error = "Không tìm thấy tổ chức." });

        var orgOpt = new CookieOptions { HttpOnly = false, IsEssential = true, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(30) };
        Response.Cookies.Append(TenantContext.CookieName, org.ApiKey, orgOpt);
        Response.Cookies.Append("org_name", org.Name, orgOpt);
        return Ok(new { ok = true, orgId = org.Id, orgName = org.Name, orgApiKey = org.ApiKey });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(UserCookieName);
        return Ok(new { ok = true });
    }

    public record LoginReq(string? Email, string? Password, string? OrgApiKey);
    public record SwitchOrgReq(string? OrgApiKey);
    private record AuthSessionDto(string UserCode, string UserName, string Email, string DepartmentCode, string Role);
}
