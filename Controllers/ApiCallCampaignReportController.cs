using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Báo cáo Lịch sử Cuộc gọi, Tổng hợp Call &amp; Chiến dịch Call — port 1:1 <c>Rpt_Call*</c>, <c>Rpt_Campaign*</c>, <c>Rpt_Cpn_*</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCallCampaignReportController(ICallCampaignReportService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/rpt-call-history")]
    public async Task<IActionResult> SearchCallHistory([FromQuery] string? callType, [FromQuery] string? status, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCallHistoryAsync(callType, status, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/rpt-call-history")]
    public async Task<IActionResult> CreateCallHistory([FromBody] RptCallHistory? r)
    {
        var res = await svc.CreateCallHistoryAsync(r ?? new RptCallHistory());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/rpt-call-history/{id:int}")]
    public async Task<IActionResult> DeleteCallHistory(int id)
    {
        var res = await svc.DeleteCallHistoryAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-call-history-agent")]
    public async Task<IActionResult> ListCallHistoryAgentDtls([FromQuery] string? callId) =>
        Ok(new { items = await svc.ListCallHistoryAgentDtlsAsync(callId) });

    [HttpPost("api/v1/rpt-call-history-agent")]
    public async Task<IActionResult> CreateCallHistoryAgentDtl([FromBody] RptCallHistoryAgentDtl? r)
    {
        var res = await svc.CreateCallHistoryAgentDtlAsync(r ?? new RptCallHistoryAgentDtl());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-call-summary")]
    public async Task<IActionResult> ListCallSummaries([FromQuery] string? periodLabel) =>
        Ok(new { items = await svc.ListCallSummariesAsync(periodLabel) });

    [HttpPost("api/v1/rpt-call-summary")]
    public async Task<IActionResult> CreateCallSummary([FromBody] RptCallSummary? r)
    {
        var res = await svc.CreateCallSummaryAsync(r ?? new RptCallSummary());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-call-analysis-honorific")]
    public async Task<IActionResult> ListAnalysisHonorifics([FromQuery] string? callId) =>
        Ok(new { items = await svc.ListAnalysisHonorificsAsync(callId) });

    [HttpPost("api/v1/rpt-call-analysis-honorific")]
    public async Task<IActionResult> CreateAnalysisHonorific([FromBody] RptCallAnalysisByContentHonorific? r)
    {
        var res = await svc.CreateAnalysisHonorificAsync(r ?? new RptCallAnalysisByContentHonorific(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-call-analysis-time")]
    public async Task<IActionResult> ListAnalysisTimes([FromQuery] string? userCode) =>
        Ok(new { items = await svc.ListAnalysisTimesAsync(userCode) });

    [HttpPost("api/v1/rpt-call-analysis-time")]
    public async Task<IActionResult> CreateAnalysisTime([FromBody] RptCallAnalysisByTime? r)
    {
        var res = await svc.CreateAnalysisTimeAsync(r ?? new RptCallAnalysisByTime(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-campaign-agent")]
    public async Task<IActionResult> ListCampaignAgents([FromQuery] string? campaignCode) =>
        Ok(new { items = await svc.ListCampaignAgentsAsync(campaignCode) });

    [HttpPost("api/v1/rpt-campaign-agent")]
    public async Task<IActionResult> CreateCampaignAgent([FromBody] RptCampaignAgent? r)
    {
        var res = await svc.CreateCampaignAgentAsync(r ?? new RptCampaignAgent());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-campaign-result-call")]
    public async Task<IActionResult> ListCampaignResultCalls([FromQuery] string? campaignCode) =>
        Ok(new { items = await svc.ListCampaignResultCallsAsync(campaignCode) });

    [HttpPost("api/v1/rpt-campaign-result-call")]
    public async Task<IActionResult> CreateCampaignResultCall([FromBody] RptCpnCampaignResultCall? r)
    {
        var res = await svc.CreateCampaignResultCallAsync(r ?? new RptCpnCampaignResultCall());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rpt-campaign-statistic-call")]
    public async Task<IActionResult> ListCampaignStatisticCalls([FromQuery] string? campaignCode) =>
        Ok(new { items = await svc.ListCampaignStatisticCallsAsync(campaignCode) });

    [HttpPost("api/v1/rpt-campaign-statistic-call")]
    public async Task<IActionResult> CreateCampaignStatisticCall([FromBody] RptCpnCampaignStatisticCall? r)
    {
        var res = await svc.CreateCampaignStatisticCallAsync(r ?? new RptCpnCampaignStatisticCall());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
