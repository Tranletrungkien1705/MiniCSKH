using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Báo cáo Lịch sử Cuộc gọi, Tổng hợp Call &amp; Chiến dịch Call — port 1:1 <c>Rpt_Call*</c>, <c>Rpt_Campaign*</c>, <c>Rpt_Cpn_*</c>.</summary>
public class CallCampaignReportController(ICallCampaignReportService svc) : Controller
{
    [HttpGet("CallCampaignReport"), HttpGet("CallCampaignReport/Index")]
    public async Task<IActionResult> Index(string? callType, string? status, string? keyword, string? campaignCode, int page = 1, int pageSize = 20)
    {
        ViewBag.CallType = callType;
        ViewBag.Status = status;
        ViewBag.Keyword = keyword;
        ViewBag.CampaignCode = campaignCode;
        var hist = await svc.SearchCallHistoryAsync(callType, status, keyword, page, pageSize);
        ViewBag.Total = hist.Total;
        ViewBag.Page = hist.Page;
        ViewBag.PageSize = hist.PageSize;
        ViewBag.CallAgentDtls = await svc.ListCallHistoryAgentDtlsAsync();
        ViewBag.CallSummaries = await svc.ListCallSummariesAsync();
        ViewBag.AnalysisHonorifics = await svc.ListAnalysisHonorificsAsync();
        ViewBag.AnalysisTimes = await svc.ListAnalysisTimesAsync();
        ViewBag.CampaignAgents = await svc.ListCampaignAgentsAsync(campaignCode);
        ViewBag.CampaignResults = await svc.ListCampaignResultCallsAsync(campaignCode);
        ViewBag.CampaignStats = await svc.ListCampaignStatisticCallsAsync(campaignCode);
        return View(hist.Items);
    }

    [HttpPost("CallCampaignReport/CreateCallHistory"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCallHistory(RptCallHistory model)
    {
        var res = await svc.CreateCallHistoryAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CallCampaignReport/CreateCallSummary"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCallSummary(RptCallSummary model)
    {
        var res = await svc.CreateCallSummaryAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
