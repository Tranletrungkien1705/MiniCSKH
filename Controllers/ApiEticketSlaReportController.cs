using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Bộ Báo cáo eTicket, SLA, Biến động &amp; Tiêu chí QTD — port 1:1 <c>Rpt_ET_*</c>, <c>Rpt_Criteria*</c>, <c>Rpt_TicketReceptionStatus</c>.</summary>
[Authorize]
[ApiController]
[Produces("application/json")]
public class ApiEticketSlaReportController(IEticketSlaReportService svc) : ControllerBase
{
    [HttpGet("api/v1/rpt-et-synthesis")]
    public async Task<IActionResult> ListSyntheses([FromQuery] string? periodLabel) =>
        Ok(new { items = await svc.ListSynthesesAsync(periodLabel) });

    [HttpPost("api/v1/rpt-et-synthesis")]
    public async Task<IActionResult> CreateSynthesis([FromBody] RptEtTicketSynthesis? r)
    {
        var res = await svc.CreateSynthesisAsync(r ?? new RptEtTicketSynthesis());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-volatility")]
    public async Task<IActionResult> SearchVolatility([FromQuery] string? ticketId, [FromQuery] string? ticketStatus, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchVolatilityAsync(ticketId, ticketStatus, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/rpt-et-volatility")]
    public async Task<IActionResult> CreateVolatility([FromBody] RptEtTicketVolatility? r)
    {
        var res = await svc.CreateVolatilityAsync(r ?? new RptEtTicketVolatility());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-overdue")]
    public async Task<IActionResult> ListOverdues([FromQuery] string? ticketType) =>
        Ok(new { items = await svc.ListProcessingOverduesAsync(ticketType) });

    [HttpPost("api/v1/rpt-et-overdue")]
    public async Task<IActionResult> CreateOverdue([FromBody] RptEtTicketProcessingOverdue? r)
    {
        var res = await svc.CreateProcessingOverdueAsync(r ?? new RptEtTicketProcessingOverdue());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-kpi-agent")]
    public async Task<IActionResult> ListKpiAgents() =>
        Ok(new { items = await svc.ListKpiAgentsAsync() });

    [HttpPost("api/v1/rpt-et-kpi-agent")]
    public async Task<IActionResult> CreateKpiAgent([FromBody] RptEtTicketKpiAgent? r)
    {
        var res = await svc.CreateKpiAgentAsync(r ?? new RptEtTicketKpiAgent());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-kpi-sla")]
    public async Task<IActionResult> ListKpiSlas([FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListKpiSlasAsync(ticketId) });

    [HttpPost("api/v1/rpt-et-kpi-sla")]
    public async Task<IActionResult> CreateKpiSla([FromBody] RptEtTicketKpiSla? r)
    {
        var res = await svc.CreateKpiSlaAsync(r ?? new RptEtTicketKpiSla());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-sla-org")]
    public async Task<IActionResult> ListSlaByOrgs([FromQuery] string? srcOrgId) =>
        Ok(new { items = await svc.ListSlaByOrgsAsync(srcOrgId) });

    [HttpPost("api/v1/rpt-et-sla-org")]
    public async Task<IActionResult> CreateSlaByOrg([FromBody] RptEtTicketSlaByOrg? r)
    {
        var res = await svc.CreateSlaByOrgAsync(r ?? new RptEtTicketSlaByOrg());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-custom-type")]
    public async Task<IActionResult> ListCustomTypes() =>
        Ok(new { items = await svc.ListCustomTypesAsync() });

    [HttpPost("api/v1/rpt-et-custom-type")]
    public async Task<IActionResult> CreateCustomType([FromBody] RptEtTicketCustomType? r)
    {
        var res = await svc.CreateCustomTypeAsync(r ?? new RptEtTicketCustomType());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-type-ho")]
    public async Task<IActionResult> ListByTypeHos() =>
        Ok(new { items = await svc.ListByTypeHosAsync() });

    [HttpPost("api/v1/rpt-et-type-ho")]
    public async Task<IActionResult> CreateByTypeHo([FromBody] RptEtByTicketTypeHo? r)
    {
        var res = await svc.CreateByTypeHoAsync(r ?? new RptEtByTicketTypeHo());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-ticket-reception")]
    public async Task<IActionResult> ListReceptionStatuses([FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListReceptionStatusesAsync(ticketId) });

    [HttpPost("api/v1/rpt-ticket-reception")]
    public async Task<IActionResult> CreateReceptionStatus([FromBody] RptTicketReceptionStatus? r)
    {
        var res = await svc.CreateReceptionStatusAsync(r ?? new RptTicketReceptionStatus());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-criteria-org-not-relate")]
    public async Task<IActionResult> ListOrgNotRelates([FromQuery] string? periodType) =>
        Ok(new { items = await svc.ListOrgNotRelatesAsync(periodType) });

    [HttpPost("api/v1/rpt-criteria-org-not-relate")]
    public async Task<IActionResult> CreateOrgNotRelate([FromBody] RptCriteriaEticketOrgNotRelateTk? r)
    {
        var res = await svc.CreateOrgNotRelateAsync(r ?? new RptCriteriaEticketOrgNotRelateTk());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-criteria-org-violated")]
    public async Task<IActionResult> ListOrgViolateds([FromQuery] string? periodType) =>
        Ok(new { items = await svc.ListOrgViolatedsAsync(periodType) });

    [HttpPost("api/v1/rpt-criteria-org-violated")]
    public async Task<IActionResult> CreateOrgViolated([FromBody] RptCriteriaEticketOrgViolated? r)
    {
        var res = await svc.CreateOrgViolatedAsync(r ?? new RptCriteriaEticketOrgViolated());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-criteria-credit-call")]
    public async Task<IActionResult> ListCreditFundCalls([FromQuery] string? periodType) =>
        Ok(new { items = await svc.ListCreditFundCallsAsync(periodType) });

    [HttpPost("api/v1/rpt-criteria-credit-call")]
    public async Task<IActionResult> CreateCreditFundCall([FromBody] RptCriteriaCreditFundCall? r)
    {
        var res = await svc.CreateCreditFundCallAsync(r ?? new RptCriteriaCreditFundCall());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-criteria-credit-eticket")]
    public async Task<IActionResult> ListCreditFundEtickets([FromQuery] string? periodType) =>
        Ok(new { items = await svc.ListCreditFundEticketsAsync(periodType) });

    [HttpPost("api/v1/rpt-criteria-credit-eticket")]
    public async Task<IActionResult> CreateCreditFundEticket([FromBody] RptCriteriaCreditFundEticket? r)
    {
        var res = await svc.CreateCreditFundEticketAsync(r ?? new RptCriteriaCreditFundEticket());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
