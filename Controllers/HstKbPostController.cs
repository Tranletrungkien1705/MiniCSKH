using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Lịch sử bài viết KB — port 1:1 <c>Hst_KBPost</c>, <c>Hst_KBPostCategory</c>, <c>Hst_KBPostTag</c>.</summary>
public class HstKbPostController(IHstKbPostService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("HstKbPost"), HttpGet("HstKbPost/Index")]
    public async Task<IActionResult> Index(string? hstPostNo, string? postCode, string? title, int page = 1, int pageSize = 20)
    {
        ViewBag.HstPostNo = hstPostNo;
        ViewBag.PostCode = postCode;
        ViewBag.TitleFilter = title;
        var list = await svc.SearchHistoryAsync(hstPostNo, postCode, title, page, pageSize);
        var sel = !string.IsNullOrWhiteSpace(hstPostNo) ? hstPostNo.Trim() : list.Items.FirstOrDefault()?.HstPostNo;
        ViewBag.SelectedDetail = string.IsNullOrWhiteSpace(sel) ? null : await svc.GetDetailAsync(sel);
        return View(list);
    }

    [HttpPost("HstKbPost/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HstKbPost model)
    {
        var cats = string.IsNullOrWhiteSpace(model.kbc_CategoryCode)
            ? null
            : new List<HstKbPostCategory> { new() { CategoryCode = model.kbc_CategoryCode.Trim(), kbc_CategoryName = model.kbc_CategoryName } };
        var res = await svc.CreateHistoryAsync(model, cats, null, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { hstPostNo = model.HstPostNo });
    }

    [HttpPost("HstKbPost/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string hstPostNo)
    {
        var res = await svc.DeleteHistoryAsync(hstPostNo);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
