using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Hệ thống Thông báo — port 1:1 <c>NotificationController.cs</c> — <c>Notification</c>.
/// </summary>
public class NotificationController(INotificationService svc, AppDbContext db) : Controller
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

    [HttpGet("Notification"), HttpGet("Notification/Index")]
    public async Task<IActionResult> Index(string? title, bool? isRead, DateTime? fromDate, DateTime? toDate, string? receiverCode, int page = 1, int pageSize = 20)
    {
        ViewBag.TitleFilter = title;
        ViewBag.IsRead = isRead;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        ViewBag.ReceiverCode = receiverCode;
        ViewBag.Agents = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();
        ViewBag.Customers = await db.MstCustomers.Where(c => c.Status == MstCustomerConst.STATUS_ACTIVE).OrderBy(c => c.CustomerName).ToListAsync();
        var res = await svc.SearchAsync(title, isRead, fromDate, toDate, receiverCode, page, pageSize);
        return View(res);
    }

    [HttpPost("Notification/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Notification model)
    {
        var user = await CurrentUserAsync();
        if (string.IsNullOrWhiteSpace(model.SenderCode)) model.SenderCode = user;
        var res = await svc.CreateAsync(model, user);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Notification/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string notifyId, NotificationUpdateReq req)
    {
        var res = await svc.UpdateAsync(notifyId, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Notification/MarkRead"), ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(string notifyId, bool isRead = true)
    {
        var res = await svc.MarkAsReadAsync(notifyId, await CurrentUserAsync(), isAdmin: true, isRead: isRead);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Notification/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string notifyId)
    {
        var res = await svc.DeleteAsync(notifyId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
