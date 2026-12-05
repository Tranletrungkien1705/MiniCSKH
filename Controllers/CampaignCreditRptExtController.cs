using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Báo cáo Trạng thái chiến dịch, Quỹ tín dụng, Cuộc gọi nhỡ &amp; Loại Ticket tổng hợp — port 1:1.</summary>
public class CampaignCreditRptExtController(ICampaignCreditRptExtService svc) : Controller
{
    [HttpGet("CampaignCreditRptExt"), HttpGet("CampaignCreditRptExt/Index")]
    public async Task<IActionResult> Index(string? agentCode, string? campaignCode, string? keyword, int page = 1)
    {
        ViewBag.AgentCode = agentCode;
        ViewBag.CampaignCode = campaignCode;
        ViewBag.Keyword = keyword;
        ViewBag.CampaignSummaryStatuses = await svc.ListCampaignSummaryStatusesAsync(campaignCode);
        ViewBag.CreditFundTickets = await svc.ListCreditFundTicketsAsync(keyword);
        ViewBag.CreditFundUsers = await svc.ListCreditFundUsersAsync(keyword);
        var mc = await svc.SearchMissedCallsAsync(agentCode, keyword, page, 10);
        ViewBag.MissedCalls = mc.Items;
        ViewBag.McTotal = mc.Total;
        ViewBag.Page = mc.Page;
        ViewBag.PageSize = mc.PageSize;
        ViewBag.TicketTypeSyntheses = await svc.ListTicketTypeSynthesesAsync();
        return View();
    }

    [HttpPost("CampaignCreditRptExt/CreateMissedCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMissedCall(RptMissedCall model)
    {
        var res = await svc.CreateMissedCallAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
