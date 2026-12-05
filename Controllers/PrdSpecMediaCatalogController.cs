using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Phân loại Spec 1/2, Ảnh/Tệp Spec, Nhóm SP &amp; Thuộc tính SP — port 1:1.</summary>
public class PrdSpecMediaCatalogController(IPrdSpecMediaCatalogService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("PrdSpecMediaCatalog"), HttpGet("PrdSpecMediaCatalog/Index")]
    public async Task<IActionResult> Index(string? specCode, string? parentCode, string? keyword, int page = 1)
    {
        ViewBag.SpecCode = specCode;
        ViewBag.ParentCode = parentCode;
        ViewBag.Keyword = keyword;
        ViewBag.SpecType1s = await svc.ListSpecType1sAsync(keyword: keyword);
        ViewBag.SpecType2s = await svc.ListSpecType2sAsync(keyword: keyword);
        ViewBag.SpecImages = await svc.ListSpecImagesAsync(specCode);
        ViewBag.SpecFiles = await svc.ListSpecFilesAsync(specCode);
        var grp = await svc.SearchProductGroupsAsync(keyword, parentCode, page, 10);
        ViewBag.ProductGroups = grp.Items;
        ViewBag.GrpTotal = grp.Total;
        ViewBag.Page = grp.Page;
        ViewBag.PageSize = grp.PageSize;
        ViewBag.Attributes = await svc.ListAttributesAsync();
        ViewBag.PrdAttributes = await svc.ListPrdAttributesAsync(specCode);
        return View();
    }

    [HttpPost("PrdSpecMediaCatalog/CreateSpecType1"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSpecType1(MstSpecType1 model)
    {
        var res = await svc.CreateSpecType1Async(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("PrdSpecMediaCatalog/CreateProductGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProductGroup(MstProductGroup model)
    {
        var res = await svc.CreateProductGroupAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
