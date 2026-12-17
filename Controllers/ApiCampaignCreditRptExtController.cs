using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Rpt_Cpn_CampaignSummaryCampaignStatus, Rpt_CriteriaCreditFund_Ticket/User, RptMissedCalls &amp; RptTicketTypeSynthesis — port 1:1.</summary>
[Authorize]
[ApiController]
[Produces("application/json")]
public class ApiCampaignCreditRptExtController(ICampaignCreditRptExtService svc) : ControllerBase
{
    [HttpGet("api/v1/rpt-cpn-summary-status")]
    public async Task<IActionResult> ListCampaignSummaryStatuses([FromQuery] string? campaignCode) =>
        Ok(new { items = await svc.ListCampaignSummaryStatusesAsync(campaignCode) });

    [HttpPost("api/v1/rpt-cpn-summary-status")]
    public async Task<IActionResult> CreateCampaignSummaryStatus([FromBody] RptCpnCampaignSummaryCampaignStatus? r)
    {
        var res = await svc.CreateCampaignSummaryStatusAsync(r ?? new RptCpnCampaignSummaryCampaignStatus());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-credit-fund-ticket")]
    public async Task<IActionResult> ListCreditFundTickets([FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListCreditFundTicketsAsync(keyword) });

    [HttpPost("api/v1/rpt-credit-fund-ticket")]
    public async Task<IActionResult> CreateCreditFundTicket([FromBody] RptCriteriaCreditFundTicket? r)
    {
        var res = await svc.CreateCreditFundTicketAsync(r ?? new RptCriteriaCreditFundTicket());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-credit-fund-user")]
    public async Task<IActionResult> ListCreditFundUsers([FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListCreditFundUsersAsync(keyword) });

    [HttpPost("api/v1/rpt-credit-fund-user")]
    public async Task<IActionResult> CreateCreditFundUser([FromBody] RptCriteriaCreditFundUser? r)
    {
        var res = await svc.CreateCreditFundUserAsync(r ?? new RptCriteriaCreditFundUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-missed-call")]
    public async Task<IActionResult> SearchMissedCalls([FromQuery] string? agentCode, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchMissedCallsAsync(agentCode, keyword, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/rpt-missed-call")]
    public async Task<IActionResult> CreateMissedCall([FromBody] RptMissedCall? r)
    {
        var res = await svc.CreateMissedCallAsync(r ?? new RptMissedCall());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-ticket-type-synthesis")]
    public async Task<IActionResult> ListTicketTypeSyntheses([FromQuery] string? ticketType) =>
        Ok(new { items = await svc.ListTicketTypeSynthesesAsync(ticketType) });

    [HttpPost("api/v1/rpt-ticket-type-synthesis")]
    public async Task<IActionResult> CreateTicketTypeSynthesis([FromBody] RptTicketTypeSynthesis? r)
    {
        var res = await svc.CreateTicketTypeSynthesisAsync(r ?? new RptTicketTypeSynthesis());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
