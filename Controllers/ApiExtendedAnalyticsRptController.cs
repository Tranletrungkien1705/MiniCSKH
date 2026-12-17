using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Báo cáo mở rộng (Chi tiết ET, Đơn vị gửi, Rủi ro phối hợp, Cuộc gọi thiếu ghi âm, Phản hồi Chiến dịch &amp; Khảo sát) — port 1:1 <c>Rpt_ET_Ticket_Detail</c>, <c>Rpt_ET_Ticket_SendOrg</c>, <c>Rpt_eTicketRiskCoordinateOrg</c>, <c>Rpt_CallWithoutRecordFile</c>, <c>Rpt_Cpn_*</c>, <c>Rpt_CriteriaETicket</c>.</summary>
[Authorize]
[ApiController]
[Produces("application/json")]
public class ApiExtendedAnalyticsRptController(IExtendedAnalyticsRptService svc) : ControllerBase
{
    [HttpGet("api/v1/rpt-et-detail")]
    public async Task<IActionResult> SearchTicketDetails([FromQuery] string? ticketStatus, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchTicketDetailsAsync(ticketStatus, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/rpt-et-detail")]
    public async Task<IActionResult> CreateTicketDetail([FromBody] RptEtTicketDetail? r)
    {
        var res = await svc.CreateTicketDetailAsync(r ?? new RptEtTicketDetail());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-send-org")]
    public async Task<IActionResult> ListSendOrgs() =>
        Ok(new { items = await svc.ListSendOrgsAsync() });

    [HttpPost("api/v1/rpt-et-send-org")]
    public async Task<IActionResult> CreateSendOrg([FromBody] RptEtTicketSendOrg? r)
    {
        var res = await svc.CreateSendOrgAsync(r ?? new RptEtTicketSendOrg());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-et-risk-coordinate")]
    public async Task<IActionResult> ListRiskCoordinates([FromQuery] string? ticketStatus) =>
        Ok(new { items = await svc.ListRiskCoordinatesAsync(ticketStatus) });

    [HttpPost("api/v1/rpt-et-risk-coordinate")]
    public async Task<IActionResult> CreateRiskCoordinate([FromBody] RptEticketRiskCoordinateOrg? r)
    {
        var res = await svc.CreateRiskCoordinateAsync(r ?? new RptEticketRiskCoordinateOrg());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-call-without-record")]
    public async Task<IActionResult> ListCallsWithoutRecord([FromQuery] string? agentCode) =>
        Ok(new { items = await svc.ListCallsWithoutRecordAsync(agentCode) });

    [HttpPost("api/v1/rpt-call-without-record")]
    public async Task<IActionResult> AddCallWithoutRecord([FromBody] RptCallWithoutRecordFile? r)
    {
        var res = await svc.AddCallWithoutRecordAsync(r ?? new RptCallWithoutRecordFile());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-cpn-feedback")]
    public async Task<IActionResult> ListCampaignFeedbacks([FromQuery] string? campaignCode) =>
        Ok(new { items = await svc.ListCampaignFeedbacksAsync(campaignCode) });

    [HttpPost("api/v1/rpt-cpn-feedback")]
    public async Task<IActionResult> CreateCampaignFeedback([FromBody] RptCpnCampaignResultCtmFeedback? r)
    {
        var res = await svc.CreateCampaignFeedbackAsync(r ?? new RptCpnCampaignResultCtmFeedback());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-cpn-summary-result")]
    public async Task<IActionResult> ListCampaignSummaryResults([FromQuery] string? campaignCode) =>
        Ok(new { items = await svc.ListCampaignSummaryResultsAsync(campaignCode) });

    [HttpPost("api/v1/rpt-cpn-summary-result")]
    public async Task<IActionResult> CreateCampaignSummaryResult([FromBody] RptCpnCampaignSummaryResult? r)
    {
        var res = await svc.CreateCampaignSummaryResultAsync(r ?? new RptCpnCampaignSummaryResult());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-cpn-survey-result")]
    public async Task<IActionResult> ListSurveyTicketResults([FromQuery] string? cpnSvTicketCode) =>
        Ok(new { items = await svc.ListSurveyTicketResultsAsync(cpnSvTicketCode) });

    [HttpPost("api/v1/rpt-cpn-survey-result")]
    public async Task<IActionResult> CreateSurveyTicketResult([FromBody] RptCpnSurveyTicketResult? r)
    {
        var res = await svc.CreateSurveyTicketResultAsync(r ?? new RptCpnSurveyTicketResult());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-criteria-eticket")]
    public async Task<IActionResult> ListCriteriaEtickets() =>
        Ok(new { items = await svc.ListCriteriaEticketsAsync() });

    [HttpPost("api/v1/rpt-criteria-eticket")]
    public async Task<IActionResult> CreateCriteriaEticket([FromBody] RptCriteriaEticket? r)
    {
        var res = await svc.CreateCriteriaEticketAsync(r ?? new RptCriteriaEticket());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
