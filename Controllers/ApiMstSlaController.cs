using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Cấu hình SLA V20 — port 1:1 <c>Mst_SLA.cs</c>, <c>Mst_SLATicketType.cs</c>, <c>Mst_SLAWorkingDay.cs</c>.</summary>
[ApiController]
[Route("api/v1/mst-sla")]
[Produces("application/json")]
public class ApiMstSlaController(IMstSlaService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? slaId,
        [FromQuery] string? slaLevel,
        [FromQuery] string? slaStatus,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(slaId, slaLevel, slaStatus, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{slaId}")]
    public async Task<IActionResult> GetById(string slaId)
    {
        var d = await svc.GetDetailAsync(slaId);
        if (d == null)
            return NotFound(new { ok = false, errorCode = MstSlaErr.Mst_SLA_CheckDB_Mst_SLANotFound, error = $"Không tìm thấy SLA '{slaId}'." });

        return Ok(new
        {
            sla = ToDto(d.Sla),
            ticketTypes = d.TicketTypes.Select(t => new { t.Id, t.SLAID, t.OrgID, t.TicketType, t.LogLUDTimeUTC, t.LogLUBy }),
            workingDays = d.WorkingDays.Select(w => new { w.Id, w.SLAID, w.OrgID, w.SLAWorkingDayCode, w.Idx, w.SLAWorkingDayName, w.WorkingDTimeFrom, w.WorkingDTimeTo, w.LogLUDTimeUTC, w.LogLUBy })
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstSlaCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstSlaErr.Mst_SLA_Create_InvalidInput, error = "Body JSON rỗng." });

        var entity = new MstSla
        {
            SLAID = r.SLAID ?? "",
            OrgID = r.OrgID,
            NetworkID = r.NetworkID,
            SLALevel = r.SLALevel ?? "",
            SLADesc = r.SLADesc,
            FirstResTime = r.FirstResTime ?? 0,
            EveryResTime = r.EveryResTime ?? 0,
            ResolutionTime = r.ResolutionTime ?? 0,
            SLAStatus = r.SLAStatus ?? MstSlaConst.STATUS_ACTIVE,
            ANDConditionDetails = r.ANDConditionDetails,
            ORConditionDetails = r.ORConditionDetails,
            FlagAllTicketCustomType = r.FlagAllTicketCustomType ?? false,
            FlagAllTicketType = r.FlagAllTicketType ?? true,
            FlagAllCustomerCN = r.FlagAllCustomerCN ?? true,
            FlagAllCustomerGrpCN = r.FlagAllCustomerGrpCN ?? true,
            FlagAllCustomerDN = r.FlagAllCustomerDN ?? true,
            FlagAllCustomerGrpDN = r.FlagAllCustomerGrpDN ?? true
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{slaId}")]
    public async Task<IActionResult> Update(string slaId, [FromBody] MstSlaUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstSlaErr.Mst_SLA_Update_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.UpdateAsync(slaId, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{slaId}")]
    public async Task<IActionResult> Delete(string slaId)
    {
        var res = await svc.DeleteAsync(slaId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{slaId}/ticket-types")]
    public async Task<IActionResult> AddTicketType(string slaId, [FromBody] SlaTicketTypeDto? r)
    {
        var res = await svc.AddTicketTypeAsync(slaId, r?.TicketType ?? "", CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("ticket-types/{id:int}")]
    public async Task<IActionResult> RemoveTicketType(int id)
    {
        var res = await svc.RemoveTicketTypeAsync(id);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{slaId}/working-days")]
    public async Task<IActionResult> AddWorkingDay(string slaId, [FromBody] MstSlaWorkingDay? r)
    {
        var res = await svc.AddWorkingDayAsync(slaId, r ?? new MstSlaWorkingDay(), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("working-days/{id:int}")]
    public async Task<IActionResult> RemoveWorkingDay(int id)
    {
        var res = await svc.RemoveWorkingDayAsync(id);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstSla s) => new
    {
        s.Id,
        s.SLAID,
        s.OrgID,
        s.NetworkID,
        s.SLALevel,
        s.SLADesc,
        s.FirstResTime,
        s.EveryResTime,
        s.ResolutionTime,
        s.SLAStatus,
        statusText = s.StatusText,
        s.ANDConditionDetails,
        s.ORConditionDetails,
        s.FlagAllTicketCustomType,
        s.FlagAllTicketType,
        s.FlagAllCustomerCN,
        s.FlagAllCustomerGrpCN,
        s.FlagAllCustomerDN,
        s.FlagAllCustomerGrpDN,
        s.DTimeUsed,
        s.LogLUDTimeUTC,
        s.LogLUBy
    };
}

public class MstSlaCreateDto
{
    public string? SLAID { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? SLALevel { get; set; }
    public string? SLADesc { get; set; }
    public int? FirstResTime { get; set; }
    public int? EveryResTime { get; set; }
    public int? ResolutionTime { get; set; }
    public string? SLAStatus { get; set; }
    public string? ANDConditionDetails { get; set; }
    public string? ORConditionDetails { get; set; }
    public bool? FlagAllTicketCustomType { get; set; }
    public bool? FlagAllTicketType { get; set; }
    public bool? FlagAllCustomerCN { get; set; }
    public bool? FlagAllCustomerGrpCN { get; set; }
    public bool? FlagAllCustomerDN { get; set; }
    public bool? FlagAllCustomerGrpDN { get; set; }
}

public record SlaTicketTypeDto(string? TicketType);
