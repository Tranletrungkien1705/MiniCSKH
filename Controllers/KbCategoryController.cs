using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Danh mục Tri thức &amp; Chia sẻ — port 1:1 <c>KB_Category</c>, <c>KB_PostCategory</c>, <c>KB_PostShareType</c>.</summary>
public class KbCategoryController(IKbCategoryService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("KbCategory"), HttpGet("KbCategory/Index")]
    public async Task<IActionResult> Index(string? code, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.Code = code;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        ViewBag.Posts = await db.KbPosts.OrderBy(p => p.PostId).ToListAsync();
        ViewBag.PostCategories = await svc.ListPostCategoriesAsync();
        ViewBag.PostShareTypes = await svc.ListPostShareTypesAsync();
        return View(await svc.SearchCategoriesAsync(code, name, flagActive, page, pageSize));
    }

    [HttpPost("KbCategory/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KbCategory model)
    {
        var res = await svc.CreateCategoryAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("KbCategory/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string categoryCode, KbCategoryUpdateReq req)
    {
        var res = await svc.UpdateCategoryAsync(categoryCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("KbCategory/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string categoryCode)
    {
        var res = await svc.DeleteCategoryAsync(categoryCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("KbCategory/AddPostCategory"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPostCategory(string postCode, string categoryCode)
    {
        var res = await svc.AddPostCategoryAsync(postCode, categoryCode, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("KbCategory/SetPostShare"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPostShare(string postCode, string cateShareType, string? remark)
    {
        var res = await svc.SetPostShareTypeAsync(postCode, cateShareType, remark, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
