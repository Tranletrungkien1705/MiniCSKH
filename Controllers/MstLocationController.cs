using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Địa giới hành chính &amp; Khu vực — port 1:1 <c>Mst_Province</c>, <c>Mst_District</c>, <c>Mst_Ward</c>, <c>Mst_Area</c>.</summary>
public class MstLocationController(IMstLocationService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("MstLocation"), HttpGet("MstLocation/Index")]
    public async Task<IActionResult> Index(string? code, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.Code = code;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        ViewBag.Districts = await svc.SearchDistrictsAsync(code);
        ViewBag.Wards = await svc.SearchWardsAsync(code);
        ViewBag.Areas = await svc.SearchAreasAsync();
        return View(await svc.SearchProvincesAsync(code, name, flagActive, page, pageSize));
    }

    [HttpPost("MstLocation/CreateProvince"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProvince(MstProvince model)
    {
        var res = await svc.CreateProvinceAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstLocation/DeleteProvince"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProvince(string provinceCode)
    {
        var res = await svc.DeleteProvinceAsync(provinceCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstLocation/CreateDistrict"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDistrict(MstDistrict model)
    {
        var res = await svc.CreateDistrictAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstLocation/CreateWard"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateWard(MstWard model)
    {
        var res = await svc.CreateWardAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstLocation/CreateArea"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateArea(MstArea model)
    {
        var res = await svc.CreateAreaAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
