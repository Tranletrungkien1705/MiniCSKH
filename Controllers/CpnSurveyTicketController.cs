using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Chiến dịch khảo sát eTicket — port 1:1 <c>Cpn_SurveyTicketController.cs</c> — <c>Cpn_SurveyTicket</c>.
/// </summary>
public class CpnSurveyTicketController(ICpnSurveyZaloService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "agent@cskh.vn";
    }

    [HttpGet("CpnSurveyTicket"), HttpGet("CpnSurveyTicket/Index")]
    public async Task<IActionResult> Index(string? cpnSvTicketCode, string? cpnSvTicketName, string? status, string? ticketType, int page = 1, int pageSize = 20)
    {
        ViewBag.CpnSvTicketCode = cpnSvTicketCode;
        ViewBag.CpnSvTicketName = cpnSvTicketName;
        ViewBag.Status = status;
        ViewBag.TicketType = ticketType;
        return View(await svc.SearchSurveyTicketsAsync(cpnSvTicketCode, cpnSvTicketName, status, ticketType, page, pageSize));
    }

    [HttpGet("CpnSurveyTicket/Detail/{code}")]
    public async Task<IActionResult> Detail(string code)
    {
        var view = await svc.GetSurveyTicketDetailAsync(code);
        if (view == null) return NotFound();
        ViewBag.Tickets = await db.EtTickets.OrderByDescending(t => t.Id).Take(50).ToListAsync();
        return View(view);
    }

    [HttpPost("CpnSurveyTicket/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CpnSurveyTicket model)
    {
        var res = await svc.CreateSurveyTicketAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnSurveyTicket/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, CpnSurveyTicketUpdateReq req)
    {
        var res = await svc.UpdateSurveyTicketAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnSurveyTicket/Approve"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(string code)
    {
        var res = await svc.ApproveSurveyTicketAsync(code, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnSurveyTicket/RecordResponse"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordResponse(string code, EtTicketSurveyReq req)
    {
        var res = await svc.RecordTicketSurveyAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code });
    }

    [HttpPost("CpnSurveyTicket/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteSurveyTicketAsync(code);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
