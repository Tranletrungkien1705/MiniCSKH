using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Workflow Phân bổ eTicket tự động — port 1:1 <c>Mst_EstablishAllocateETicket</c> &amp; <c>Sys_UserAutoAssignTicket</c>.
/// </summary>
[ApiController]
[Route("api/v1/establish-allocate")]
[Produces("application/json")]
public class ApiEstablishAllocateController(IEstablishWorkflowService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? allocateEtCode,
        [FromQuery] string? departmentCode,
        [FromQuery] bool? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAllocateAsync(allocateEtCode, departmentCode, flagActive, page, pageSize);
        var autoUsers = await svc.ListAutoAssignUsersAsync(departmentCode);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            autoAssignUsers = autoUsers.Select(u => new { u.Id, u.DepartmentCode, u.UserCode, u.su_UserName, u.LogLUDTimeUTC, u.LogLUBy }),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var item = await svc.GetAllocateByCodeAsync(code);
        if (item == null)
            return NotFound(new { ok = false, errorCode = EstablishErr.Mst_EstablishAllocateETicket_CheckDB_OrgIDNotFound, error = $"Không tìm thấy quy trình phân bổ '{code}'." });
        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EstablishAllocateCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidInput, error = "Body JSON rỗng." });

        var entity = new MstEstablishAllocateETicket
        {
            AllocateETCode = r.AllocateETCode ?? "",
            DepartmentCode = r.DepartmentCode ?? "",
            FlagAllocateEven = r.FlagAllocateEven ?? false,
            FlagAssignAgent = r.FlagAssignAgent ?? false,
            FlagAllMissedCall = r.FlagAllMissedCall ?? false,
            FlagActive = r.FlagActive ?? true,
            AgentCode = r.AgentCode,
            Remark = r.Remark
        };

        var res = await svc.CreateAllocateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, [FromBody] EstablishAllocateUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.UpdateAllocateAsync(code, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteAllocateAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("auto-assign")]
    public async Task<IActionResult> AddAutoAssign([FromBody] AutoAssignUserDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.AddAutoAssignUserAsync(r.DepartmentCode ?? "", r.UserCode ?? "", CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("auto-assign/{id:int}")]
    public async Task<IActionResult> RemoveAutoAssign(int id)
    {
        var res = await svc.RemoveAutoAssignUserAsync(id);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstEstablishAllocateETicket a) => new
    {
        a.Id,
        a.AllocateETCode,
        a.NetworkID,
        a.DepartmentCode,
        a.FlagAllocateEven,
        a.FlagAssignAgent,
        a.FlagAllMissedCall,
        a.FlagActive,
        a.AgentCode,
        a.Remark,
        a.LogLUDTimeUTC,
        a.LogLUBy
    };
}

public class EstablishAllocateCreateDto
{
    public string? AllocateETCode { get; set; }
    public string? DepartmentCode { get; set; }
    public bool? FlagAllocateEven { get; set; }
    public bool? FlagAssignAgent { get; set; }
    public bool? FlagAllMissedCall { get; set; }
    public bool? FlagActive { get; set; }
    public string? AgentCode { get; set; }
    public string? Remark { get; set; }
}

public class AutoAssignUserDto
{
    public string? DepartmentCode { get; set; }
    public string? UserCode { get; set; }
}
