using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Quản lý Knowledge Base — port 1:1 <c>KbController.cs</c> — <c>KB_Post</c>.
/// </summary>
public class KbController(IKbPostService svc, AppDbContext db) : Controller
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

    public async Task<IActionResult> Index(string? title, string? categoryCode, bool? isPublished, string? q, string? category, int page = 1, int pageSize = 20)
    {
        var effCat = !string.IsNullOrWhiteSpace(categoryCode) ? categoryCode : category;
        ViewBag.Categories = await svc.GetCategoryCodesAsync();
        ViewBag.TitleFilter = title;
        ViewBag.CategoryCode = effCat;
        ViewBag.IsPublished = isPublished;
        ViewBag.Q = q;
        return View(await svc.SearchAsync(title, effCat, isPublished, q, page, pageSize));
    }

    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();
        var post = await svc.GetByPostIdAsync(id, countView: true);
        if (post == null && int.TryParse(id, out var numId))
            post = await svc.GetByIdAsync(numId, countView: true);
        return post == null ? NotFound() : View(post);
    }

    [HttpPost("Kb/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KbPost model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Kb/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string postId, KbPostUpdateReq req, string? returnUrl)
    {
        var res = await svc.UpdateAsync(postId, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Kb/TogglePublish"), ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublish(string postId)
    {
        var res = await svc.TogglePublishAsync(postId, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Kb/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string postId)
    {
        var res = await svc.DeleteAsync(postId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
