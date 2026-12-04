using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Quản lý Người dùng — port 1:1 <c>Sys_UserController.cs</c> — <c>Sys_User</c>.
/// </summary>
[ApiController]
[Route("api/v1/sys-users")]
[Produces("application/json")]
public class ApiSysUserController(ISysUserGroupService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? userCode,
        [FromQuery] string? userName,
        [FromQuery] string? departmentCode,
        [FromQuery] string? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchUsersAsync(userCode, userName, departmentCode, flagActive, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{userCode}")]
    public async Task<IActionResult> GetByCode(string userCode)
    {
        var u = await svc.GetUserByCodeAsync(userCode);
        if (u == null)
            return NotFound(new { ok = false, errorCode = SysUserGroupErr.Sys_User_CheckDB_UserCodeNotFound, error = $"Không tìm thấy người dùng '{userCode}'." });
        return Ok(ToDto(u));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SysUserCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SysUserGroupErr.Sys_User_Create_InvalidInput, error = "Body JSON rỗng." });

        var entity = new SysUser
        {
            UserCode = r.UserCode ?? "",
            NetworkID = r.NetworkID,
            UserName = r.UserName ?? "",
            EMail = r.EMail ?? r.UserCode ?? "",
            PhoneNo = r.PhoneNo,
            MST = r.MST,
            OrganCode = r.OrganCode,
            DepartmentCode = r.DepartmentCode,
            Position = r.Position,
            Avatar = r.Avatar,
            UUID = r.UUID,
            CustomerCodeSys = r.CustomerCodeSys,
            CustomerCode = r.CustomerCode,
            CustomerName = r.CustomerName,
            FlagSysAdmin = r.FlagSysAdmin ?? SysUserGroupConst.FLAG_INACTIVE,
            FlagDLAdmin = r.FlagDLAdmin ?? SysUserGroupConst.FLAG_INACTIVE,
            FlagNNTAdmin = r.FlagNNTAdmin ?? SysUserGroupConst.FLAG_INACTIVE,
            FlagActive = r.FlagActive ?? SysUserGroupConst.FLAG_ACTIVE,
            FlagCreditFund = r.FlagCreditFund ?? SysUserGroupConst.FLAG_INACTIVE,
            FlagBranch = r.FlagBranch ?? SysUserGroupConst.FLAG_INACTIVE,
            ACLanguage = r.ACLanguage ?? "vi",
            ACTimeZone = r.ACTimeZone ?? "+07:00",
            ACId = r.ACId,
            ACName = r.ACName,
            ACAvatar = r.ACAvatar,
            ACEmail = r.ACEmail,
            ACPhone = r.ACPhone,
            AuthorizeDTimeStart = r.AuthorizeDTimeStart,
            FlagBG = r.FlagBG,
            AgentId = r.AgentId,
            ExtId = r.ExtId,
            Alias = r.Alias
        };

        var res = await svc.CreateUserAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{userCode}")]
    public async Task<IActionResult> Update(string userCode, [FromBody] SysUserUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SysUserGroupErr.Sys_User_Update_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.UpdateUserAsync(userCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{userCode}")]
    public async Task<IActionResult> Delete(string userCode)
    {
        var res = await svc.DeleteUserAsync(userCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(SysUser u) => new
    {
        u.Id,
        u.UserCode,
        u.NetworkID,
        u.UserName,
        u.PhoneNo,
        u.EMail,
        u.MST,
        u.OrganCode,
        u.DepartmentCode,
        u.DepartmentName,
        u.Position,
        u.Avatar,
        u.UUID,
        u.FlagDLAdmin,
        u.FlagSysAdmin,
        u.FlagNNTAdmin,
        u.CustomerCodeSys,
        u.CustomerCode,
        u.CustomerName,
        u.FlagActive,
        activeText = u.ActiveText,
        u.ACLanguage,
        u.ACTimeZone,
        u.ACId,
        u.ACName,
        u.ACAvatar,
        u.ACEmail,
        u.ACPhone,
        u.AuthorizeDTimeStart,
        u.FlagBG,
        u.GroupName,
        u.FlagCreditFund,
        u.FlagBranch,
        u.AgentId,
        u.ExtId,
        u.Alias,
        u.LogLUDTimeUTC,
        u.LogLUBy
    };
}

public class SysUserCreateDto
{
    public string? UserCode { get; set; }
    public string? NetworkID { get; set; }
    public string? UserName { get; set; }
    public string? EMail { get; set; }
    public string? PhoneNo { get; set; }
    public string? MST { get; set; }
    public string? OrganCode { get; set; }
    public string? DepartmentCode { get; set; }
    public string? Position { get; set; }
    public string? Avatar { get; set; }
    public string? UUID { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? FlagSysAdmin { get; set; }
    public string? FlagDLAdmin { get; set; }
    public string? FlagNNTAdmin { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagCreditFund { get; set; }
    public string? FlagBranch { get; set; }
    public string? ACLanguage { get; set; }
    public string? ACTimeZone { get; set; }
    public string? ACId { get; set; }
    public string? ACName { get; set; }
    public string? ACAvatar { get; set; }
    public string? ACEmail { get; set; }
    public string? ACPhone { get; set; }
    public string? AuthorizeDTimeStart { get; set; }
    public string? FlagBG { get; set; }
    public string? AgentId { get; set; }
    public string? ExtId { get; set; }
    public string? Alias { get; set; }
}
