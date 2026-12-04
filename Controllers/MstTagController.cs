using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Quản lý Nhãn/Tag — port 1:1 <c>Mst_TagController.cs</c> — <c>Mst_Tag</c>.
/// </summary>
public class MstTagController(IMstTagService svc, AppDbContext db) : Controller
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

    [HttpGet("MstTag"), HttpGet("MstTag/Index")]
    public async Task<IActionResult> Index(string? tagCode, string? tagName, string? tagType, int? status, int page = 1, int pageSize = 20)
    {
        ViewBag.TagCode = tagCode;
        ViewBag.TagName = tagName;
        ViewBag.TagType = tagType;
        ViewBag.Status = status;
        var res = await svc.SearchAsync(tagCode, tagName, tagType, status, page, pageSize);
        return View(res);
    }

    [HttpPost("MstTag/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTag model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTag/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string tagCode, MstTagUpdateReq req)
    {
        var res = await svc.UpdateAsync(tagCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTag/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string tagCode)
    {
        var res = await svc.DeleteAsync(tagCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
