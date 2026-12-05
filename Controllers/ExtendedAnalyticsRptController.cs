using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Báo cáo mở rộng (Chi tiết ET, Đơn vị gửi, Rủi ro phối hợp, Cuộc gọi thiếu ghi âm, Phản hồi Chiến dịch &amp; Khảo sát) — port 1:1 <c>Rpt_ET_Ticket_Detail</c>, <c>Rpt_ET_Ticket_SendOrg</c>, <c>Rpt_eTicketRiskCoordinateOrg</c>, <c>Rpt_CallWithoutRecordFile</c>, <c>Rpt_Cpn_*</c>, <c>Rpt_CriteriaETicket</c>.</summary>
public class ExtendedAnalyticsRptController(IExtendedAnalyticsRptService svc) : Controller
{
    [HttpGet("ExtendedAnalyticsRpt"), HttpGet("ExtendedAnalyticsRpt/Index")]
    public async Task<IActionResult> Index(string? ticketStatus, string? campaignCode, string? keyword, int page = 1)
    {
        ViewBag.TicketStatus = ticketStatus;
        ViewBag.CampaignCode = campaignCode;
        ViewBag.Keyword = keyword;
        var details = await svc.SearchTicketDetailsAsync(ticketStatus, keyword, page, 10);
        ViewBag.TicketDetails = details.Items;
        ViewBag.DetailTotal = details.Total;
        ViewBag.Page = details.Page;
        ViewBag.PageSize = details.PageSize;
        ViewBag.SendOrgs = await svc.ListSendOrgsAsync();
        ViewBag.RiskCoordinates = await svc.ListRiskCoordinatesAsync(ticketStatus);
        ViewBag.CallsNoRecord = await svc.ListCallsWithoutRecordAsync();
        ViewBag.CampaignFeedbacks = await svc.ListCampaignFeedbacksAsync(campaignCode);
        ViewBag.CampaignSummaries = await svc.ListCampaignSummaryResultsAsync(campaignCode);
        ViewBag.SurveyResults = await svc.ListSurveyTicketResultsAsync();
        ViewBag.CriteriaEtickets = await svc.ListCriteriaEticketsAsync();
        return View();
    }

    [HttpPost("ExtendedAnalyticsRpt/CreateRisk"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRisk(RptEticketRiskCoordinateOrg model)
    {
        var res = await svc.CreateRiskCoordinateAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
