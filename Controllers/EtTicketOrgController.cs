using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Đơn vị xử lý &amp; TalkTime eTicket — port 1:1 <c>ET_TicketOrg</c>, <c>ET_TicketOrgFollow</c>, <c>ET_Ticket_TalkTime</c>, <c>ET_TicketMessageCall</c>.</summary>
public class EtTicketOrgController(IEtTicketOrgService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("EtTicketOrg"), HttpGet("EtTicketOrg/Index")]
    public async Task<IActionResult> Index(string? ticketId, string? srcOrgId, int page = 1, int pageSize = 20)
    {
        ViewBag.TicketId = ticketId;
        ViewBag.SrcOrgId = srcOrgId;
        ViewBag.Follows = await svc.ListOrgFollowsAsync(ticketId);
        ViewBag.TalkTimes = await svc.ListTalkTimesAsync(ticketId);
        ViewBag.MessageCalls = await svc.ListMessageCallsAsync(ticketId);
        return View(await svc.SearchTicketOrgsAsync(ticketId, srcOrgId, page, pageSize));
    }

    [HttpPost("EtTicketOrg/UpsertOrg"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertOrg(EtTicketOrg model)
    {
        var res = await svc.UpsertTicketOrgAsync(model, null, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { ticketId = model.TicketID });
    }

    [HttpPost("EtTicketOrg/AddFollow"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFollow(EtTicketOrgFollow model)
    {
        var res = await svc.AddOrgFollowAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { ticketId = model.TicketID });
    }

    [HttpPost("EtTicketOrg/AddMessageCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMessageCall(EtTicketMessageCall model)
    {
        var res = await svc.AddMessageCallAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { ticketId = model.TicketID });
    }

    [HttpPost("EtTicketOrg/DeleteOrg"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOrg(int id)
    {
        var res = await svc.DeleteTicketOrgAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
