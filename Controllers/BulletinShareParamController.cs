using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Danh mục Tin tức &amp; Chia sẻ — port 1:1 <c>Mst_BulletinType</c>, <c>Mst_CateShareType</c>, <c>Mst_AudioAnalysisTypeSearch</c>, <c>Mst_ParamPrivate</c>.</summary>
public class BulletinShareParamController(IBulletinShareParamService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("BulletinShareParam"), HttpGet("BulletinShareParam/Index")]
    public async Task<IActionResult> Index(string? bulletinType, string? paramCode)
    {
        ViewBag.BulletinType = bulletinType;
        ViewBag.ParamCode = paramCode;
        ViewBag.BulletinTypes = await svc.ListBulletinTypesAsync(bulletinType);
        ViewBag.CateShareTypes = await svc.ListCateShareTypesAsync();
        ViewBag.AudioSearches = await svc.ListAudioAnalysisSearchesAsync();
        ViewBag.ParamsPrivate = await svc.ListParamsPrivateAsync(paramCode);
        return View();
    }

    [HttpPost("BulletinShareParam/CreateBulletinType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBulletinType(MstBulletinType model)
    {
        var res = await svc.CreateBulletinTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("BulletinShareParam/CreateCateShareType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCateShareType(MstCateShareType model)
    {
        var res = await svc.CreateCateShareTypeAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("BulletinShareParam/CreateAudioSearch"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAudioSearch(MstAudioAnalysisTypeSearch model)
    {
        var res = await svc.CreateAudioAnalysisSearchAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("BulletinShareParam/UpsertParamPrivate"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertParamPrivate(MstParamPrivate model)
    {
        var res = await svc.UpsertParamPrivateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("BulletinShareParam/DeleteParamPrivate"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteParamPrivate(string paramCode)
    {
        var res = await svc.DeleteParamPrivateAsync(paramCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
