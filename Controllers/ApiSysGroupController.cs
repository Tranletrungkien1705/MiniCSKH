using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Nhóm người dùng &amp; Phân quyền — port 1:1 <c>Sys_GroupController.cs</c> — <c>Sys_Group</c>.
/// </summary>
[ApiController]
[Route("api/v1/sys-groups")]
[Produces("application/json")]
public class ApiSysGroupController(ISysUserGroupService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? groupCode,
        [FromQuery] string? groupName,
        [FromQuery] string? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchGroupsAsync(groupCode, groupName, flagActive, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{groupCode}")]
    public async Task<IActionResult> Detail(string groupCode)
    {
        var view = await svc.GetGroupDetailAsync(groupCode);
        if (view == null)
            return NotFound(new { ok = false, errorCode = SysUserGroupErr.Sys_Group_NotFound, error = $"Không tìm thấy nhóm '{groupCode}'." });

        return Ok(new
        {
            group = ToDto(view.Group),
            members = view.Members.Select(m => new { m.Id, m.GroupCode, m.UserCode, m.LogLUDTimeUTC, m.LogLUBy }),
            abilityEticket = new
            {
                view.AbilityEticket.FlagViewUserAction,
                view.AbilityEticket.FlagViewDepartment,
                view.AbilityEticket.FlagViewCompany,
                view.AbilityEticket.FlagViewAll
            },
            abilityCustomer = new
            {
                view.AbilityCustomer.FlagCtmViewOwner,
                view.AbilityCustomer.FlagCtmViewDepartment,
                view.AbilityCustomer.FlagCtmViewCompany,
                view.AbilityCustomer.FlagCtmViewAll
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SysGroupCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SysUserGroupErr.Sys_Access_Save_InvalidInput, error = "Body JSON rỗng." });

        var entity = new SysGroup
        {
            GroupCode = r.GroupCode ?? "",
            GroupName = r.GroupName ?? "",
            GroupDesc = r.GroupDesc,
            FlagActive = r.FlagActive ?? SysUserGroupConst.FLAG_ACTIVE,
            GroupType = r.GroupType,
            DepartmentCode = r.DepartmentCode,
            ScopeLevel = r.ScopeLevel,
            PermissionCount = r.PermissionCount ?? 12
        };

        var res = await svc.CreateGroupAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{groupCode}")]
    public async Task<IActionResult> Update(string groupCode, [FromBody] SysGroupUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SysUserGroupErr.Sys_Access_Save_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.UpdateGroupAsync(groupCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{groupCode}/permissions")]
    public async Task<IActionResult> SavePermissions(string groupCode, [FromBody] GroupPermissionReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SysUserGroupErr.Sys_Access_Save_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.SaveGroupPermissionsAsync(groupCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{groupCode}/members")]
    public async Task<IActionResult> AddMember(string groupCode, [FromBody] GroupMemberDto? r)
    {
        if (r == null || string.IsNullOrWhiteSpace(r.UserCode))
            return BadRequest(new { ok = false, errorCode = SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidUserCode, error = "Thiếu UserCode." });

        var res = await svc.AddUserToGroupAsync(groupCode, r.UserCode, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{groupCode}/members/{userCode}")]
    public async Task<IActionResult> RemoveMember(string groupCode, string userCode)
    {
        var res = await svc.RemoveUserFromGroupAsync(groupCode, userCode, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{groupCode}")]
    public async Task<IActionResult> Delete(string groupCode)
    {
        var res = await svc.DeleteGroupAsync(groupCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(SysGroup g) => new
    {
        g.Id,
        g.GroupCode,
        g.NetworkID,
        g.GroupName,
        g.GroupDesc,
        g.FlagActive,
        activeText = g.ActiveText,
        g.QtyUser,
        g.GroupType,
        g.DepartmentCode,
        g.ScopeLevel,
        g.PermissionCount,
        g.LogLUDTimeUTC,
        g.LogLUBy
    };
}

public class SysGroupCreateDto
{
    public string? GroupCode { get; set; }
    public string? GroupName { get; set; }
    public string? GroupDesc { get; set; }
    public string? FlagActive { get; set; }
    public string? GroupType { get; set; }
    public string? DepartmentCode { get; set; }
    public string? ScopeLevel { get; set; }
    public int? PermissionCount { get; set; }
}

public class GroupMemberDto
{
    public string? UserCode { get; set; }
}
