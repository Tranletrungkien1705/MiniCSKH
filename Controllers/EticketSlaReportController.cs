using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Bộ Báo cáo eTicket, SLA, Biến động &amp; Tiêu chí QTD — port 1:1 <c>Rpt_ET_*</c>, <c>Rpt_Criteria*</c>, <c>Rpt_TicketReceptionStatus</c>.</summary>
public class EticketSlaReportController(IEticketSlaReportService svc) : Controller
{
    [HttpGet("EticketSlaReport"), HttpGet("EticketSlaReport/Index")]
    public async Task<IActionResult> Index(string? keyword, string? ticketStatus, string? periodType, int page = 1, int pageSize = 20)
    {
        ViewBag.Keyword = keyword;
        ViewBag.TicketStatus = ticketStatus;
        ViewBag.PeriodType = periodType;
        var vol = await svc.SearchVolatilityAsync(ticketStatus: ticketStatus, keyword: keyword, page: page, pageSize: pageSize);
        ViewBag.Total = vol.Total;
        ViewBag.Page = vol.Page;
        ViewBag.PageSize = vol.PageSize;
        ViewBag.Syntheses = await svc.ListSynthesesAsync();
        ViewBag.Overdues = await svc.ListProcessingOverduesAsync();
        ViewBag.KpiAgents = await svc.ListKpiAgentsAsync();
        ViewBag.KpiSlas = await svc.ListKpiSlasAsync();
        ViewBag.SlaOrgs = await svc.ListSlaByOrgsAsync();
        ViewBag.CustomTypes = await svc.ListCustomTypesAsync();
        ViewBag.TypeHos = await svc.ListByTypeHosAsync();
        ViewBag.Receptions = await svc.ListReceptionStatusesAsync();
        ViewBag.OrgNotRelates = await svc.ListOrgNotRelatesAsync(periodType);
        ViewBag.OrgViolateds = await svc.ListOrgViolatedsAsync(periodType);
        ViewBag.CreditCalls = await svc.ListCreditFundCallsAsync(periodType);
        ViewBag.CreditEtickets = await svc.ListCreditFundEticketsAsync(periodType);
        return View(vol.Items);
    }

    [HttpPost("EticketSlaReport/CreateVolatility"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVolatility(RptEtTicketVolatility model)
    {
        var res = await svc.CreateVolatilityAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EticketSlaReport/CreateSlaByOrg"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSlaByOrg(RptEtTicketSlaByOrg model)
    {
        var res = await svc.CreateSlaByOrgAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
