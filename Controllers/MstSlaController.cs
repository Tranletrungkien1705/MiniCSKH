using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Quản lý SLA V20 — port 1:1 <c>Mst_SLAController.cs</c> — <c>Mst_SLA</c>.</summary>
public class MstSlaController(IMstSlaService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";
    }

    [HttpGet("MstSla"), HttpGet("MstSla/Index")]
    public async Task<IActionResult> Index(string? slaId, string? slaLevel, string? slaStatus, string? selected, int page = 1, int pageSize = 20)
    {
        ViewBag.SlaId = slaId;
        ViewBag.SlaLevel = slaLevel;
        ViewBag.SlaStatus = slaStatus;
        var list = await svc.SearchAsync(slaId, slaLevel, slaStatus, page, pageSize);
        var selId = !string.IsNullOrWhiteSpace(selected) ? selected.Trim() : list.Items.FirstOrDefault()?.SLAID;
        ViewBag.SelectedDetail = string.IsNullOrEmpty(selId) ? null : await svc.GetDetailAsync(selId);
        ViewBag.TicketTypes = await db.MstTicketTypes.OrderBy(t => t.TicketType).ToListAsync();
        return View(list);
    }

    [HttpPost("MstSla/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSla model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { selected = model.SLAID });
    }

    [HttpPost("MstSla/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string slaId, MstSlaUpdateReq req)
    {
        var res = await svc.UpdateAsync(slaId, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { selected = slaId });
    }

    [HttpPost("MstSla/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string slaId)
    {
        var res = await svc.DeleteAsync(slaId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstSla/AddTicketType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTicketType(string slaId, string ticketType)
    {
        var res = await svc.AddTicketTypeAsync(slaId, ticketType, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { selected = slaId });
    }

    [HttpPost("MstSla/RemoveTicketType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveTicketType(int id, string slaId)
    {
        var res = await svc.RemoveTicketTypeAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { selected = slaId });
    }

    [HttpPost("MstSla/AddWorkingDay"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddWorkingDay(string slaId, MstSlaWorkingDay day)
    {
        var res = await svc.AddWorkingDayAsync(slaId, day, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { selected = slaId });
    }

    [HttpPost("MstSla/RemoveWorkingDay"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveWorkingDay(int id, string slaId)
    {
        var res = await svc.RemoveWorkingDayAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { selected = slaId });
    }
}
