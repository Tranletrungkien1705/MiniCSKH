using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Cấu hình hệ thống CSKH/SLA/Kênh/Auto-assign — port 1:1 SystemSettingController.cs — SystemSetting.
/// Route chính thức: /Setting/Index (và /Setting).
/// </summary>
public class SystemSettingController(ISystemSettingService svc, AppDbContext db) : Controller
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

    [HttpGet("Setting"), HttpGet("Setting/Index"), HttpGet("SystemSetting"), HttpGet("SystemSetting/Index")]
    public async Task<IActionResult> Index(string? category, string? q, bool? isActive)
    {
        ViewBag.Category = category;
        ViewBag.Q = q;
        ViewBag.IsActive = isActive;
        ViewBag.Agents = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();
        ViewBag.Slas = await db.Slas.Where(s => s.AvailableStatus == AvailableStatuses.Active).OrderBy(s => s.Level).ToListAsync();
        return View("~/Views/Setting/Index.cshtml", await svc.ListAsync(category, q, isActive));
    }

    [HttpPost("Setting/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SystemSetting model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Setting/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, SystemSettingUpdateReq req)
    {
        var res = await svc.UpdateAsync(id, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Setting/Toggle"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var res = await svc.ToggleActiveAsync(id, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Setting/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, bool force = false)
    {
        var res = await svc.DeleteAsync(id, force);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
