using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Phân quyền đối tượng hệ thống — port 1:1 <c>Sys_Access</c>, <c>Sys_Object</c>, <c>Sys_Modules</c>.</summary>
[ApiController]
[Route("api/v1/sys-access")]
[Produces("application/json")]
public class ApiSysAccessController(ISysAccessService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("modules")]
    public async Task<IActionResult> ListModules() =>
        Ok(new { items = await svc.ListModulesAsync() });

    [HttpGet("objects")]
    public async Task<IActionResult> SearchObjects([FromQuery] string? objectCode, [FromQuery] string? objectName, [FromQuery] string? serviceCode, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var res = await svc.SearchObjectsAsync(objectCode, objectName, serviceCode, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("objects")]
    public async Task<IActionResult> CreateObject([FromBody] SysObject? r)
    {
        var res = await svc.CreateObjectAsync(r ?? new SysObject(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("objects/{objectCode}")]
    public async Task<IActionResult> UpdateObject(string objectCode, [FromBody] SysObjectUpdateReq? r)
    {
        var res = await svc.UpdateObjectAsync(objectCode, r ?? new SysObjectUpdateReq(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("objects/{objectCode}")]
    public async Task<IActionResult> DeleteObject(string objectCode)
    {
        var res = await svc.DeleteObjectAsync(objectCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet]
    public async Task<IActionResult> ListAccess([FromQuery] string? groupCode, [FromQuery] string? objectCode)
    {
        var items = await svc.ListAccessAsync(groupCode, objectCode);
        return Ok(new
        {
            items = items.Select(x => new
            {
                x.Id,
                x.GroupCode,
                x.ObjectCode,
                x.GroupName,
                x.ObjectName,
                x.ModuleCode,
                x.CanView,
                x.CanCreate,
                x.CanUpdate,
                x.CanExport,
                x.LogLUDTimeUTC,
                x.LogLUBy
            }),
            total = items.Count
        });
    }

    [HttpPost]
    public async Task<IActionResult> Assign([FromBody] SysAccessAssignDto? r)
    {
        var res = await svc.AssignAccessAsync(r?.GroupCode ?? "", r?.ObjectCode ?? "", CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("batch")]
    public async Task<IActionResult> SaveBatch([FromBody] SysAccessBatchDto? r)
    {
        var res = await svc.SaveGroupAccessBatchAsync(r?.GroupCode ?? "", r?.ObjectCodes ?? [], CurrentUser(), r?.VisibleObjectCodes);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, count = res.Items.Count })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete]
    public async Task<IActionResult> Revoke([FromQuery] string groupCode, [FromQuery] string objectCode)
    {
        var res = await svc.RevokeAccessAsync(groupCode, objectCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public record SysAccessAssignDto(string? GroupCode, string? ObjectCode);
public record SysAccessBatchDto(string? GroupCode, List<string>? ObjectCodes, List<string>? VisibleObjectCodes = null);
