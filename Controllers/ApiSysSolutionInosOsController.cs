using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Giải pháp, Object-Module, License &amp; Inos OpenService — port 1:1 <c>Sys_Solution</c>, <c>Sys_ObjectInModules</c>, <c>Sys_UserLicense</c>, <c>Sys_AbilityViewCall</c>, <c>OS_Inos_*</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiSysSolutionInosOsController(ISysSolutionInosOsService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/sys-solution")]
    public async Task<IActionResult> ListSolutions([FromQuery] string? solutionCode) =>
        Ok(new { items = await svc.ListSolutionsAsync(solutionCode) });

    [HttpPost("api/v1/sys-solution")]
    public async Task<IActionResult> CreateSolution([FromBody] SysSolution? r)
    {
        var res = await svc.CreateSolutionAsync(r ?? new SysSolution(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/sys-solution/{solutionCode}")]
    public async Task<IActionResult> UpdateSolution(string solutionCode, [FromBody] SysSolutionUpdateReq? r)
    {
        var res = await svc.UpdateSolutionAsync(solutionCode, r ?? new SysSolutionUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/sys-solution/{solutionCode}")]
    public async Task<IActionResult> DeleteSolution(string solutionCode)
    {
        var res = await svc.DeleteSolutionAsync(solutionCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/sys-object-in-modules")]
    public async Task<IActionResult> ListObjectInModules([FromQuery] string? moduleCode) =>
        Ok(new { items = await svc.ListObjectInModulesAsync(moduleCode) });

    [HttpPost("api/v1/sys-object-in-modules")]
    public async Task<IActionResult> AddObjectInModule([FromBody] SysObjectInModules? r)
    {
        var res = await svc.AddObjectInModuleAsync(r ?? new SysObjectInModules(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/sys-object-in-modules/{id:int}")]
    public async Task<IActionResult> DeleteObjectInModule(int id)
    {
        var res = await svc.DeleteObjectInModuleAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/sys-user-license")]
    public async Task<IActionResult> ListUserLicenses([FromQuery] string? userCode) =>
        Ok(new { items = await svc.ListUserLicensesAsync(userCode) });

    [HttpPost("api/v1/sys-user-license")]
    public async Task<IActionResult> CreateUserLicense([FromBody] SysUserLicenseCreateDto? r)
    {
        var model = r == null ? new SysUserLicense() : new SysUserLicense
        {
            SrcOrgID = r.SrcOrgID,
            UserCode = r.UserCode ?? "",
            SolutionCode = r.SolutionCode ?? "SKYCS",
            LicenseKey = r.LicenseKey,
            FlagActive = r.FlagActive ?? "1"
        };
        var res = await svc.CreateUserLicenseAsync(model, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/sys-user-license/{id:int}")]
    public async Task<IActionResult> DeleteUserLicense(int id)
    {
        var res = await svc.DeleteUserLicenseAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/sys-ability-view-call")]
    public async Task<IActionResult> ListAbilityViewCalls([FromQuery] string? groupCode) =>
        Ok(new { items = await svc.ListAbilityViewCallsAsync(groupCode) });

    [HttpPost("api/v1/sys-ability-view-call"), HttpPut("api/v1/sys-ability-view-call")]
    public async Task<IActionResult> UpsertAbilityViewCall([FromBody] SysAbilityViewCall? r)
    {
        var res = await svc.UpsertAbilityViewCallAsync(r ?? new SysAbilityViewCall(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-inos-org")]
    public async Task<IActionResult> SearchOsOrgs([FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchOsOrgsAsync(keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/os-inos-org")]
    public async Task<IActionResult> CreateOsOrg([FromBody] OsInosOrg? r)
    {
        var res = await svc.CreateOsOrgAsync(r ?? new OsInosOrg(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-inos-org/{srcInosOrgId}")]
    public async Task<IActionResult> UpdateOsOrg(string srcInosOrgId, [FromBody] OsInosOrgUpdateReq? r)
    {
        var res = await svc.UpdateOsOrgAsync(srcInosOrgId, r ?? new OsInosOrgUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-inos-user")]
    public async Task<IActionResult> ListOsUsers([FromQuery] string? email) =>
        Ok(new { items = await svc.ListOsUsersAsync(email) });

    [HttpPost("api/v1/os-inos-user")]
    public async Task<IActionResult> CreateOsUser([FromBody] OsInosUserCreateDto? r)
    {
        var model = r == null ? new OsInosUser() : new OsInosUser
        {
            SrcUserId = r.SrcUserId ?? "",
            Name = r.Name ?? "",
            Email = r.Email ?? "",
            Language = r.Language,
            TimeZone = r.TimeZone ?? 7,
            Avatar = r.Avatar,
            Password = r.Password,
            VerificationCode = r.VerificationCode
        };
        var res = await svc.CreateOsUserAsync(model, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-inos-user/{email}")]
    public async Task<IActionResult> UpdateOsUser(string email, [FromBody] OsInosUserUpdateReq? r)
    {
        var res = await svc.UpdateOsUserAsync(email, r ?? new OsInosUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-inos-user-license")]
    public async Task<IActionResult> ListOsUserLicenses([FromQuery] string? userId) =>
        Ok(new { items = await svc.ListOsUserLicensesAsync(userId) });

    [HttpPost("api/v1/os-inos-user-license")]
    public async Task<IActionResult> UpsertOsUserLicense([FromBody] OsInosUserLicense? r)
    {
        var res = await svc.UpsertOsUserLicenseAsync(r ?? new OsInosUserLicense());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-inos-user-license/{id:int}")]
    public async Task<IActionResult> UpdateOsUserLicense(int id, [FromBody] OsInosUserLicenseUpdateReq? r)
    {
        var res = await svc.UpdateOsUserLicenseAsync(id, r ?? new OsInosUserLicenseUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-inos-org-solution")]
    public async Task<IActionResult> ListOsOrgSolutions([FromQuery] string? srcOrgId) =>
        Ok(new { items = await svc.ListOsOrgSolutionsAsync(srcOrgId) });

    [HttpPost("api/v1/os-inos-org-solution")]
    public async Task<IActionResult> CreateOsOrgSolution([FromBody] OsInosOrgSolution? r)
    {
        var res = await svc.CreateOsOrgSolutionAsync(r ?? new OsInosOrgSolution(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class SysUserLicenseCreateDto
{
    public string? SrcOrgID { get; set; }
    public string? UserCode { get; set; }
    public string? SolutionCode { get; set; }
    public string? LicenseKey { get; set; }
    public string? FlagActive { get; set; }
}

public class OsInosUserCreateDto
{
    public string? SrcUserId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Language { get; set; }
    public int? TimeZone { get; set; }
    public string? Avatar { get; set; }
    public string? Password { get; set; }
    public string? VerificationCode { get; set; }
}
