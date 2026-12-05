using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Sản phẩm, BOM &amp; Lệnh sửa chữa VelocaDV — port 1:1 <c>Prd_ProductID</c>, <c>Prd_BOM</c>, <c>Product_CustomField</c>, <c>Mst_ProductImages</c>, <c>Ser_ROProductPart</c>, <c>Ser_ROProductService</c>.</summary>
public class ProductServiceOrderController(IProductServiceOrderService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("ProductServiceOrder"), HttpGet("ProductServiceOrder/Index")]
    public async Task<IActionResult> Index(string? keyword, string? specCode, string? roNoSys, int page = 1, int pageSize = 20)
    {
        ViewBag.Keyword = keyword;
        ViewBag.SpecCode = specCode;
        ViewBag.RoNoSys = roNoSys;
        var prd = await svc.SearchProductIdsAsync(specCode: specCode, keyword: keyword, page: page, pageSize: pageSize);
        ViewBag.Total = prd.Total;
        ViewBag.Page = prd.Page;
        ViewBag.PageSize = prd.PageSize;
        ViewBag.Boms = await svc.ListBomsAsync();
        ViewBag.CustomFields = await svc.ListCustomFieldsAsync();
        ViewBag.ProductImages = await svc.ListProductImagesAsync();
        ViewBag.RoParts = await svc.ListRoPartsAsync(roNoSys);
        ViewBag.RoServices = await svc.ListRoServicesAsync(roNoSys);
        return View(prd.Items);
    }

    [HttpPost("ProductServiceOrder/CreateProductId"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProductId(PrdProductId model)
    {
        var res = await svc.CreateProductIdAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ProductServiceOrder/DeleteProductId"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProductId(string productId)
    {
        var res = await svc.DeleteProductIdAsync(productId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ProductServiceOrder/CreateBom"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBom(PrdBom model)
    {
        var res = await svc.CreateBomAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ProductServiceOrder/AddRoPart"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRoPart(SerRoProductPart model)
    {
        var res = await svc.AddRoPartAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
