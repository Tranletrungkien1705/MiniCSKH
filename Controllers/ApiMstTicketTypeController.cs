using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Loại eTicket &amp; Ánh xạ Phòng ban — port 1:1 <c>TblMst_TicketType</c>, <c>Mst_TicketCustomType</c>, <c>Map_TicketTypeDepartment</c>.</summary>
[ApiController]
[Route("api/v1/mst-ticket-type")]
[Produces("application/json")]
public class ApiMstTicketTypeController(IMstTicketTypeService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? ticketType,
        [FromQuery] string? name,
        [FromQuery] string? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchTypesAsync(ticketType, name, flagActive, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            customTypes = await svc.ListCustomTypesAsync(),
            mapCustoms = await svc.ListMapCustomsAsync(ticketType),
            mapDepartments = await svc.ListMapDepartmentsAsync(ticketType),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{ticketType}")]
    public async Task<IActionResult> GetByCode(string ticketType)
    {
        var item = await svc.GetTypeByCodeAsync(ticketType);
        if (item == null)
            return NotFound(new { ok = false, errorCode = MstTicketTypeErr.Mst_TicketType_CheckDB_TicketTypeNotFound, error = $"Không tìm thấy loại ticket '{ticketType}'." });
        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstTicketTypeCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstTicketTypeErr.Mst_TicketType_Update_InvalidInput, error = "Body JSON rỗng." });

        var entity = new MstTicketType
        {
            TicketType = r.TicketType ?? "",
            OrgID = r.OrgID,
            NetworkID = r.NetworkID,
            AgentTicketTypeName = r.AgentTicketTypeName ?? "",
            CustomerTicketTypeName = r.CustomerTicketTypeName ?? "",
            FlagUseType = r.FlagUseType ?? MstTicketConst.USE_TYPE1,
            FlagActive = r.FlagActive ?? MstTicketConst.FLAG_ACTIVE,
            BusinessType = r.BusinessType,
            Remark = r.Remark
        };

        var res = await svc.CreateTypeAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{ticketType}")]
    public async Task<IActionResult> Update(string ticketType, [FromBody] MstTicketTypeUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstTicketTypeErr.Mst_TicketType_Update_InvalidInput, error = "Body JSON rỗng." });
        var res = await svc.UpdateTypeAsync(ticketType, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{ticketType}")]
    public async Task<IActionResult> Delete(string ticketType)
    {
        var res = await svc.DeleteTypeAsync(ticketType);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("custom-types")]
    public async Task<IActionResult> CreateCustom([FromBody] MstTicketCustomType? r)
    {
        var res = await svc.CreateCustomTypeAsync(r ?? new MstTicketCustomType(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("custom-types/{code}")]
    public async Task<IActionResult> UpdateCustom(string code, [FromBody] MstTicketCustomTypeUpdateReq? r)
    {
        var res = await svc.UpdateCustomTypeAsync(code, r ?? new MstTicketCustomTypeUpdateReq(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("custom-types/{code}")]
    public async Task<IActionResult> DeleteCustom(string code)
    {
        var res = await svc.DeleteCustomTypeAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("map-custom")]
    public async Task<IActionResult> AddMapCustom([FromBody] MapCustomReq? r)
    {
        var res = await svc.AddMapCustomAsync(r?.TicketType ?? "", r?.TicketCustomType ?? "");
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("map-custom/{id:int}")]
    public async Task<IActionResult> RemoveMapCustom(int id)
    {
        var res = await svc.RemoveMapCustomAsync(id);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("map-department")]
    public async Task<IActionResult> AddMapDepartment([FromBody] MapDeptReq? r)
    {
        var res = await svc.AddMapDepartmentAsync(r?.DepartmentCode ?? "", r?.TicketType ?? "", r?.ScrTplCreateCodeSys, r?.ScrTplDetailCodeSys, r?.Idx ?? 0, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("map-department/{id:int}")]
    public async Task<IActionResult> RemoveMapDepartment(int id)
    {
        var res = await svc.RemoveMapDepartmentAsync(id);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstTicketType t) => new
    {
        t.Id,
        t.OrgID,
        t.TicketType,
        t.NetworkID,
        t.AgentTicketTypeName,
        t.CustomerTicketTypeName,
        t.FlagUseType,
        t.FlagActive,
        activeText = t.ActiveText,
        t.BusinessType,
        t.Remark,
        t.LogLUDTimeUTC,
        t.LogLUBy
    };
}

public class MstTicketTypeCreateDto
{
    public string? TicketType { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? AgentTicketTypeName { get; set; }
    public string? CustomerTicketTypeName { get; set; }
    public string? FlagUseType { get; set; }
    public string? FlagActive { get; set; }
    public string? BusinessType { get; set; }
    public string? Remark { get; set; }
}

public record MapCustomReq(string? TicketType, string? TicketCustomType);
public record MapDeptReq(string? DepartmentCode, string? TicketType, string? ScrTplCreateCodeSys = null, string? ScrTplDetailCodeSys = null, int Idx = 0);
