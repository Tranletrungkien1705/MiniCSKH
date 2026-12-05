using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Đối tác, Thương hiệu &amp; Đại lý — port 1:1 <c>Mst_PartnerType</c>, <c>Mst_Brand</c>, <c>Mst_Dealer</c>.</summary>
public class MstPartnerDealerController(IMstPartnerDealerService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("MstPartnerDealer"), HttpGet("MstPartnerDealer/Index")]
    public async Task<IActionResult> Index(string? dlCode, string? name, string? provinceCode, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.DlCode = dlCode;
        ViewBag.Name = name;
        ViewBag.ProvinceCode = provinceCode;
        ViewBag.FlagActive = flagActive;
        ViewBag.PartnerTypes = await svc.SearchPartnerTypesAsync();
        ViewBag.Brands = await svc.SearchBrandsAsync();
        ViewBag.Provinces = await db.MstProvinces.OrderBy(p => p.ProvinceCode).ToListAsync();
        return View(await svc.SearchDealersAsync(dlCode, name, provinceCode, flagActive, page, pageSize));
    }

    [HttpPost("MstPartnerDealer/CreateDealer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDealer(MstDealer model)
    {
        var res = await svc.CreateDealerAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstPartnerDealer/UpdateDealer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDealer(string dlCode, MstDealerUpdateReq req)
    {
        var res = await svc.UpdateDealerAsync(dlCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstPartnerDealer/DeleteDealer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDealer(string dlCode)
    {
        var res = await svc.DeleteDealerAsync(dlCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstPartnerDealer/CreatePartnerType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePartnerType(MstPartnerType model)
    {
        var res = await svc.CreatePartnerTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstPartnerDealer/CreateBrand"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBrand(MstBrand model)
    {
        var res = await svc.CreateBrandAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
