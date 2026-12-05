using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Danh mục Tài chính &amp; Giấy tờ — port 1:1 <c>Mst_CurrencyEx</c>, <c>Mst_Fund</c>, <c>Mst_GovIDType</c>.</summary>
public class FinanceGovCatalogController(IFinanceGovCatalogService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("FinanceGovCatalog"), HttpGet("FinanceGovCatalog/Index")]
    public async Task<IActionResult> Index(string? currencyCode, string? fundCode, string? govIdType)
    {
        ViewBag.CurrencyCode = currencyCode;
        ViewBag.FundCode = fundCode;
        ViewBag.GovIdType = govIdType;
        ViewBag.Currencies = await svc.ListCurrencyExesAsync(currencyCode);
        ViewBag.Funds = await svc.ListFundsAsync(fundCode);
        ViewBag.GovIdTypes = await svc.ListGovIdTypesAsync(govIdType);
        return View();
    }

    [HttpPost("FinanceGovCatalog/CreateCurrency"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCurrency(MstCurrencyEx model)
    {
        var res = await svc.CreateCurrencyExAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("FinanceGovCatalog/DeleteCurrency"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCurrency(string currencyCode)
    {
        var res = await svc.DeleteCurrencyExAsync(currencyCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("FinanceGovCatalog/CreateFund"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFund(MstFund model)
    {
        var res = await svc.CreateFundAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("FinanceGovCatalog/CreateGovIdType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGovIdType(MstGovIdType model)
    {
        var res = await svc.CreateGovIdTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("FinanceGovCatalog/DeleteGovIdType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGovIdType(string govIdType)
    {
        var res = await svc.DeleteGovIdTypeAsync(govIdType);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
