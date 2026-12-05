using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Mst_SLAWorkDay, Mst_SvImprvItemType, Mst_SvImprvItem &amp; iGoss/OrgCall — port 1:1.</summary>
public class SoundImprvCatalogCallController(ISoundImprvCatalogCallService svc) : Controller
{
    [HttpGet("SoundImprvCatalogCall"), HttpGet("SoundImprvCatalogCall/Index")]
    public async Task<IActionResult> Index(string? typeCode, string? keyword, int page = 1)
    {
        ViewBag.TypeCode = typeCode;
        ViewBag.Keyword = keyword;
        ViewBag.WorkDays = await svc.ListSlaWorkDaysAsync();
        ViewBag.ItemTypes = await svc.ListSvImprvItemTypesAsync(typeCode);
        var items = await svc.SearchSvImprvItemsAsync(typeCode, keyword, page, 10);
        ViewBag.Items = items.Items;
        ViewBag.ItemTotal = items.Total;
        ViewBag.Page = items.Page;
        ViewBag.PageSize = items.PageSize;
        ViewBag.OrgCalls = await svc.ListIGossOrgCallsAsync(keyword);
        return View();
    }

    [HttpPost("SoundImprvCatalogCall/UpsertWorkDay"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertWorkDay(MstSlaWorkDay model)
    {
        var res = await svc.UpsertSlaWorkDayAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SoundImprvCatalogCall/CreateImprvItem"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateImprvItem(MstSvImprvItem model)
    {
        var res = await svc.CreateSvImprvItemAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SoundImprvCatalogCall/CreateOrgCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrgCall(IGossOrgCall model)
    {
        var res = await svc.CreateIGossOrgCallAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
