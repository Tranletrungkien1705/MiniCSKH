using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Danh mục eTicket: Mst_TicketStatus, Mst_TicketPriority, Mst_TicketSource.</summary>
[ApiController]
[Produces("application/json")]
public class ApiMstTicketCatalogController(IMstTicketCatalogService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    // ───────────────────────── Mst_TicketStatus ─────────────────────────

    [HttpGet("api/v1/mst-ticket-status")]
    public async Task<IActionResult> SearchStatus([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await svc.SearchStatusAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = items.Select(ToStatusDto), total, page, pageSize });
    }

    [HttpGet("api/v1/mst-ticket-status/{code}")]
    public async Task<IActionResult> GetStatus(string code)
    {
        var item = await svc.GetStatusAsync(code);
        return item == null
            ? NotFound(new { ok = false, errorCode = MstTicketCatalogErr.Mst_TicketStatus_CheckDB_TicketStatusNotFound, error = $"Không tìm thấy trạng thái '{code}'." })
            : Ok(ToStatusDto(item));
    }

    [HttpPost("api/v1/mst-ticket-status")]
    public async Task<IActionResult> CreateStatus([FromBody] TicketCatalogCreateDto? r)
    {
        var res = await svc.CreateStatusAsync(new MstTicketStatus
        {
            OrgID = r?.OrgID,
            NetworkID = r?.NetworkID,
            TicketStatus = r?.Code ?? "",
            AgentTicketStatusName = r?.AgentName ?? "",
            CustomerTicketStatusName = r?.CustomerName ?? "",
            FlagUseType = r?.FlagUseType ?? MstTicketConst.USE_TYPE1,
            FlagActive = r?.FlagActive ?? MstTicketConst.FLAG_ACTIVE,
            Remark = r?.Remark
        }, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToStatusDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-ticket-status/{code}")]
    public async Task<IActionResult> UpdateStatus(string code, [FromBody] CatalogUpdateReq? r)
    {
        var res = await svc.UpdateStatusAsync(code, r ?? new CatalogUpdateReq(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToStatusDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-ticket-status/{code}")]
    public async Task<IActionResult> DeleteStatus(string code)
    {
        var res = await svc.DeleteStatusAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ───────────────────────── Mst_TicketPriority ─────────────────────────

    [HttpGet("api/v1/mst-ticket-priority")]
    public async Task<IActionResult> SearchPriority([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await svc.SearchPriorityAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = items.Select(ToPriorityDto), total, page, pageSize });
    }

    [HttpGet("api/v1/mst-ticket-priority/{code}")]
    public async Task<IActionResult> GetPriority(string code)
    {
        var item = await svc.GetPriorityAsync(code);
        return item == null
            ? NotFound(new { ok = false, errorCode = MstTicketCatalogErr.Mst_TicketPriority_CheckDB_TicketPriorityNotFound, error = $"Không tìm thấy mức ưu tiên '{code}'." })
            : Ok(ToPriorityDto(item));
    }

    [HttpPost("api/v1/mst-ticket-priority")]
    public async Task<IActionResult> CreatePriority([FromBody] TicketCatalogCreateDto? r)
    {
        var res = await svc.CreatePriorityAsync(new MstTicketPriority
        {
            OrgID = r?.OrgID,
            NetworkID = r?.NetworkID,
            TicketPriority = r?.Code ?? "",
            AgentTicketPriorityName = r?.AgentName ?? "",
            CustomerTicketPriorityName = r?.CustomerName ?? "",
            FlagUseType = r?.FlagUseType ?? MstTicketConst.USE_TYPE1,
            FlagActive = r?.FlagActive ?? MstTicketConst.FLAG_ACTIVE,
            Remark = r?.Remark
        }, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToPriorityDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-ticket-priority/{code}")]
    public async Task<IActionResult> UpdatePriority(string code, [FromBody] CatalogUpdateReq? r)
    {
        var res = await svc.UpdatePriorityAsync(code, r ?? new CatalogUpdateReq(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToPriorityDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-ticket-priority/{code}")]
    public async Task<IActionResult> DeletePriority(string code)
    {
        var res = await svc.DeletePriorityAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ───────────────────────── Mst_TicketSource ─────────────────────────

    [HttpGet("api/v1/mst-ticket-source")]
    public async Task<IActionResult> SearchSource([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await svc.SearchSourceAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = items.Select(ToSourceDto), total, page, pageSize });
    }

    [HttpGet("api/v1/mst-ticket-source/{code}")]
    public async Task<IActionResult> GetSource(string code)
    {
        var item = await svc.GetSourceAsync(code);
        return item == null
            ? NotFound(new { ok = false, errorCode = MstTicketCatalogErr.Mst_TicketSource_CheckDB_TicketSourceNotFound, error = $"Không tìm thấy nguồn '{code}'." })
            : Ok(ToSourceDto(item));
    }

    [HttpPost("api/v1/mst-ticket-source")]
    public async Task<IActionResult> CreateSource([FromBody] TicketCatalogCreateDto? r)
    {
        var res = await svc.CreateSourceAsync(new MstTicketSource
        {
            OrgID = r?.OrgID,
            NetworkID = r?.NetworkID,
            TicketSource = r?.Code ?? "",
            AgentTicketSourceName = r?.AgentName ?? "",
            CustomerTicketSourceName = r?.CustomerName ?? "",
            FlagUseType = r?.FlagUseType ?? MstTicketConst.USE_TYPE1,
            FlagActive = r?.FlagActive ?? MstTicketConst.FLAG_ACTIVE,
            Remark = r?.Remark
        }, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToSourceDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-ticket-source/{code}")]
    public async Task<IActionResult> UpdateSource(string code, [FromBody] CatalogUpdateReq? r)
    {
        var res = await svc.UpdateSourceAsync(code, r ?? new CatalogUpdateReq(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToSourceDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-ticket-source/{code}")]
    public async Task<IActionResult> DeleteSource(string code)
    {
        var res = await svc.DeleteSourceAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToStatusDto(MstTicketStatus x) => new
    {
        x.Id, x.OrgID, x.TicketStatus, x.NetworkID, x.AgentTicketStatusName, x.CustomerTicketStatusName,
        x.FlagUseType, x.FlagActive, activeText = x.ActiveText, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ToPriorityDto(MstTicketPriority x) => new
    {
        x.Id, x.OrgID, x.TicketPriority, x.NetworkID, x.AgentTicketPriorityName, x.CustomerTicketPriorityName,
        x.FlagUseType, x.FlagActive, activeText = x.ActiveText, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ToSourceDto(MstTicketSource x) => new
    {
        x.Id, x.OrgID, x.TicketSource, x.NetworkID, x.AgentTicketSourceName, x.CustomerTicketSourceName,
        x.FlagUseType, x.FlagActive, activeText = x.ActiveText, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };
}

public class TicketCatalogCreateDto
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? Code { get; set; }
    public string? AgentName { get; set; }
    public string? CustomerName { get; set; }
    public string? FlagUseType { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}
