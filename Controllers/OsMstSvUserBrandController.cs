using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC OS_MstSvPrdCenter/TVAN SysUser &amp; OS_PrdCenter_Mst_Brand — port 1:1.</summary>
public class OsMstSvUserBrandController(IOsMstSvUserBrandService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("OsMstSvUserBrand"), HttpGet("OsMstSvUserBrand/Index")]
    public async Task<IActionResult> Index(string? keyword, string? flagActive, string? brandCode, int page = 1)
    {
        ViewBag.Keyword = keyword;
        ViewBag.FlagActive = flagActive;
        ViewBag.BrandCode = brandCode;
        var prd = await svc.SearchPrdCenterUsersAsync(keyword, flagActive, page, 10);
        ViewBag.PrdUsers = prd.Items;
        ViewBag.PrdTotal = prd.Total;
        ViewBag.Page = prd.Page;
        ViewBag.PageSize = prd.PageSize;
        ViewBag.TvanUsers = await svc.ListTvanUsersAsync(keyword: keyword);
        ViewBag.Brands = await svc.ListBrandsAsync(brandCode, keyword);
        return View();
    }

    [HttpPost("OsMstSvUserBrand/CreatePrdCenterUser"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePrdCenterUser(OsMstSvPrdCenterUserCreateReq model)
    {
        var res = await svc.CreatePrdCenterUserAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("OsMstSvUserBrand/CreateBrand"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBrand(OsPrdCenterMstBrand model)
    {
        var res = await svc.CreateBrandAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
