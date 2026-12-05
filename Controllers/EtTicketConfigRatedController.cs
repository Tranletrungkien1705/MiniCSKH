using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Cấu hình cột eTicket, Cảnh báo Email, Đánh giá &amp; Nhắc việc — port 1:1 <c>Config_ViewETColumn</c>, <c>Config_EmailNotiCallNoRecord</c>, <c>ET_TicketRated</c>, <c>ET_TicketRemindWork</c>, <c>Cpn_SurveyTicketGen</c>.</summary>
public class EtTicketConfigRatedController(IEtTicketConfigRatedService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("EtTicketConfigRated"), HttpGet("EtTicketConfigRated/Index")]
    public async Task<IActionResult> Index(string? ticketId, string? keyword, int page = 1)
    {
        ViewBag.TicketId = ticketId;
        ViewBag.Keyword = keyword;
        ViewBag.ViewColumns = await svc.ListViewColumnsAsync(keyword: keyword);
        ViewBag.EmailNotis = await svc.ListEmailNotiConfigsAsync();
        var rated = await svc.SearchTicketRatedsAsync(ticketId: ticketId, keyword: keyword, page: page, pageSize: 10);
        ViewBag.RatedItems = rated.Items;
        ViewBag.RatedTotal = rated.Total;
        ViewBag.Page = rated.Page;
        ViewBag.PageSize = rated.PageSize;
        ViewBag.RemindWorks = await svc.ListRemindWorksAsync(ticketId: ticketId);
        ViewBag.SurveyGens = await svc.ListSurveyTicketGensAsync(ticketId: ticketId);
        return View();
    }

    [HttpPost("EtTicketConfigRated/UpsertColumn"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertColumn(ConfigViewETColumn model)
    {
        var res = await svc.UpsertViewColumnAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtTicketConfigRated/SaveRated"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveRated(EtTicketRated model)
    {
        var res = await svc.SaveTicketRatedAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtTicketConfigRated/AddRemind"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRemind(EtTicketRemindWork model)
    {
        var res = await svc.AddRemindWorkAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
