using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Zalo OA, NSGate, Mẫu ZNS &amp; Ảnh riêng — port 1:1 <c>MstSv_Mst_OA</c>, <c>Zalo_Account</c>, <c>ZaloOA</c>, <c>ZaloTemplateDtl</c>, <c>Mst_ImagePrivateConfig</c>.</summary>
public class ZaloOaChannelController(IZaloOaChannelService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("ZaloOaChannel"), HttpGet("ZaloOaChannel/Index")]
    public async Task<IActionResult> Index(string? oaId, string? keyword)
    {
        ViewBag.OaId = oaId;
        ViewBag.Keyword = keyword;
        ViewBag.MstSvOas = await svc.ListMstSvOasAsync(oaId);
        ViewBag.ZaloAccounts = await svc.ListZaloAccountsAsync(keyword: keyword);
        ViewBag.ZaloOas = await svc.ListZaloOaConfigsAsync();
        ViewBag.Templates = await svc.ListTemplatesAsync();
        ViewBag.ImageConfigs = await svc.ListImageConfigsAsync();
        return View();
    }

    [HttpPost("ZaloOaChannel/CreateMstSvOa"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMstSvOa(MstSvMstOa model)
    {
        var res = await svc.CreateMstSvOaAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ZaloOaChannel/CreateZaloAccount"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateZaloAccount(ZaloAccount model)
    {
        var res = await svc.CreateZaloAccountAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ZaloOaChannel/CreateTemplate"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTemplate(ZaloTemplateDtlRec model)
    {
        var res = await svc.CreateTemplateAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ZaloOaChannel/SaveImageConfig"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveImageConfig(MstImagePrivateConfig model)
    {
        var res = await svc.UpsertImageConfigAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
