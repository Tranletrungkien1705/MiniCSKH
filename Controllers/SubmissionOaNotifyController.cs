using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Biểu mẫu &amp; OA/ZNS — port 1:1 <c>Mst_SubmissionFormMessage</c>, <c>Mst_SubmissionFormZNS</c>, <c>Mst_OA</c>, <c>Mst_ManageNotify</c>.</summary>
public class SubmissionOaNotifyController(ISubmissionOaNotifyService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("SubmissionOaNotify"), HttpGet("SubmissionOaNotify/Index")]
    public async Task<IActionResult> Index(string? subFormCode)
    {
        ViewBag.SubFormCode = subFormCode;
        ViewBag.FormMessages = await svc.ListFormMessagesAsync(subFormCode);
        ViewBag.FormZnses = await svc.ListFormZnsAsync(subFormCode);
        ViewBag.Oas = await svc.ListOasAsync();
        ViewBag.ManageNotifies = await svc.ListManageNotifiesAsync();
        return View();
    }

    [HttpPost("SubmissionOaNotify/CreateFormMessage"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFormMessage(MstSubmissionFormMessage model)
    {
        var res = await svc.CreateFormMessageAsync(model, null, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SubmissionOaNotify/AddFormZns"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFormZns(MstSubmissionFormZns model)
    {
        var res = await svc.AddFormZnsAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SubmissionOaNotify/CreateOa"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOa(MstOa model)
    {
        var res = await svc.CreateOaAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SubmissionOaNotify/AddManageNotify"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddManageNotify(MstManageNotify model)
    {
        var res = await svc.AddManageNotifyAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SubmissionOaNotify/DeleteManageNotify"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteManageNotify(string userCode)
    {
        var res = await svc.DeleteManageNotifyAsync(userCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
