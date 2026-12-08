using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Đơn vị xử lý &amp; TalkTime eTicket — port 1:1 <c>ET_TicketOrg</c>, <c>ET_TicketOrgFollow</c>, <c>ET_Ticket_TalkTime</c>, <c>ET_TicketMessageCall</c>.</summary>
[ApiController]
[Route("api/v1/et-ticket-org")]
[Produces("application/json")]
public class ApiEtTicketOrgController(IEtTicketOrgService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> SearchOrgs([FromQuery] string? ticketId, [FromQuery] string? srcOrgId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchTicketOrgsAsync(ticketId, srcOrgId, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost]
    public async Task<IActionResult> UpsertOrg([FromBody] EtTicketOrgCreateDto? r)
    {
        if (r == null) return BadRequest(new { ok = false, errorCode = EtTicketOrgErr.ET_Ticket_Create_InvalidInput, error = "Body JSON rỗng." });
        var model = new EtTicketOrg
        {
            TicketID = r.TicketID ?? "",
            SrcOrgID = r.SrcOrgID ?? "",
            NNTFullName = r.NNTFullName,
            TicketName = r.TicketName,
            OrgRole = r.OrgRole,
            DepartmentCode = r.DepartmentCode,
            HandlerAgentCode = r.HandlerAgentCode,
            CoordStatus = r.CoordStatus,
            Remark = r.Remark
        };
        var res = await svc.UpsertTicketOrgAsync(model, r.Lst_ET_TicketOrgFollow, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{ticketId}/{srcOrgId}")]
    public async Task<IActionResult> UpdateOrg(string ticketId, string srcOrgId, [FromBody] EtTicketOrgBatchReq? r)
    {
        var res = await svc.UpdateTicketOrgAsync(ticketId, srcOrgId, r ?? new EtTicketOrgBatchReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteOrg(int id)
    {
        var res = await svc.DeleteTicketOrgAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("follows")]
    public async Task<IActionResult> ListFollows([FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListOrgFollowsAsync(ticketId) });

    [HttpPost("follows")]
    public async Task<IActionResult> AddFollow([FromBody] EtTicketOrgFollow? r)
    {
        var res = await svc.AddOrgFollowAsync(r ?? new EtTicketOrgFollow(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("follows/{id:int}")]
    public async Task<IActionResult> DeleteFollow(int id)
    {
        var res = await svc.DeleteOrgFollowAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("talk-times")]
    public async Task<IActionResult> ListTalkTimes([FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListTalkTimesAsync(ticketId) });

    [HttpPost("talk-times")]
    public async Task<IActionResult> UpsertTalkTime([FromBody] EtTicketTalkTime? r)
    {
        var res = await svc.UpsertTalkTimeAsync(r?.TicketID ?? "", r?.TalkTime ?? -1, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("message-calls")]
    public async Task<IActionResult> ListMessageCalls([FromQuery] string? ticketId, [FromQuery] string? callId) =>
        Ok(new { items = await svc.ListMessageCallsAsync(ticketId, callId) });

    [HttpPost("message-calls")]
    public async Task<IActionResult> AddMessageCall([FromBody] EtTicketMessageCall? r)
    {
        var res = await svc.AddMessageCallAsync(r ?? new EtTicketMessageCall(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("message-calls/{id:int}")]
    public async Task<IActionResult> DeleteMessageCall(int id)
    {
        var res = await svc.DeleteMessageCallAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class EtTicketOrgCreateDto
{
    public string? TicketID { get; set; }
    public string? SrcOrgID { get; set; }
    public string? NNTFullName { get; set; }
    public string? TicketName { get; set; }
    public string? OrgRole { get; set; }
    public string? DepartmentCode { get; set; }
    public string? HandlerAgentCode { get; set; }
    public string? CoordStatus { get; set; }
    public string? Remark { get; set; }
    public List<EtTicketOrgFollow>? Lst_ET_TicketOrgFollow { get; set; }
}
