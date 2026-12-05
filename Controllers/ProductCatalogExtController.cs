using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Danh mục Sản phẩm, Model, Đơn vị tính, Spec, Bảng giá &amp; Thuộc tính Serial — port 1:1 <c>Mst_Model</c>, <c>Mst_ProductType</c>, <c>Mst_Unit</c>, <c>Mst_Spec</c>, <c>Mst_SpecPrice</c>, <c>Prd_PrdIDCustomField</c>.</summary>
public class ProductCatalogExtController(IProductCatalogExtService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("ProductCatalogExt"), HttpGet("ProductCatalogExt/Index")]
    public async Task<IActionResult> Index(string? modelCode, string? specCode, string? keyword, int page = 1)
    {
        ViewBag.ModelCode = modelCode;
        ViewBag.SpecCode = specCode;
        ViewBag.Keyword = keyword;
        ViewBag.Models = await svc.ListModelsAsync(modelCode: modelCode, keyword: keyword);
        ViewBag.ProductTypes = await svc.ListProductTypesAsync();
        ViewBag.Units = await svc.ListUnitsAsync();
        var specs = await svc.SearchSpecsAsync(specCode, modelCode, keyword, page, 10);
        ViewBag.Specs = specs.Items;
        ViewBag.SpecTotal = specs.Total;
        ViewBag.Page = specs.Page;
        ViewBag.PageSize = specs.PageSize;
        ViewBag.SpecPrices = await svc.ListSpecPricesAsync(specCode: specCode);
        ViewBag.PrdCustomFields = await svc.ListPrdIdCustomFieldsAsync();
        return View();
    }

    [HttpPost("ProductCatalogExt/CreateModel"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateModel(MstModel model)
    {
        var res = await svc.CreateModelAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ProductCatalogExt/CreateSpec"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSpec(MstSpec model)
    {
        var res = await svc.CreateSpecAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
