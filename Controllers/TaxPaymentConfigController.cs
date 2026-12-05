using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Thuế suất, ĐK thanh toán, Ngành nghề &amp; Cấu hình gốc — port 1:1 <c>Mst_VATRate</c>, <c>Mst_PaymentTerm</c>, <c>iNOS_Mst_BizField</c>, <c>Mst_Sys_Config</c>.</summary>
public class TaxPaymentConfigController(ITaxPaymentConfigService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("TaxPaymentConfig"), HttpGet("TaxPaymentConfig/Index")]
    public async Task<IActionResult> Index(string? keyword, string? ptType, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.Keyword = keyword;
        ViewBag.PtType = ptType;
        ViewBag.FlagActive = flagActive;
        ViewBag.VatRates = await svc.ListVatRatesAsync(keyword: keyword, flagActive: flagActive);
        ViewBag.BizFields = await svc.ListBizFieldsAsync(keyword: keyword);
        ViewBag.SysConfigs = await svc.ListSysConfigsAsync();
        var pt = await svc.SearchPaymentTermsAsync(keyword: keyword, ptType: ptType, flagActive: flagActive, page: page, pageSize: pageSize);
        ViewBag.Total = pt.Total;
        ViewBag.Page = pt.Page;
        ViewBag.PageSize = pt.PageSize;
        return View(pt.Items);
    }

    [HttpPost("TaxPaymentConfig/CreateVatRate"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVatRate(MstVatRate model)
    {
        var res = await svc.CreateVatRateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("TaxPaymentConfig/DeleteVatRate"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVatRate(string vatRateCode)
    {
        var res = await svc.DeleteVatRateAsync(vatRateCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("TaxPaymentConfig/CreatePaymentTerm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePaymentTerm(MstPaymentTerm model)
    {
        var res = await svc.CreatePaymentTermAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("TaxPaymentConfig/DeletePaymentTerm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePaymentTerm(string paymentTermCode)
    {
        var res = await svc.DeletePaymentTermAsync(paymentTermCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("TaxPaymentConfig/CreateBizField"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBizField(InosMstBizField model)
    {
        var res = await svc.CreateBizFieldAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("TaxPaymentConfig/SaveSysConfig"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSysConfig(string networkID, bool flagCurrency, bool flagSupportUPDiffer, bool flagUPVAT, bool flagColmnConfig, bool flagOrderInvBalanceZero, bool flagInventoryIntergration)
    {
        var res = await svc.UpsertSysConfigAsync(new MstSysConfig
        {
            NetworkID = networkID,
            FlagCurrency = flagCurrency ? "1" : "0",
            FlagSupportUPDiffer = flagSupportUPDiffer ? "1" : "0",
            FlagUPVAT = flagUPVAT ? "1" : "0",
            FlagColmnConfig = flagColmnConfig ? "1" : "0",
            FlagOrderInvBalanceZero = flagOrderInvBalanceZero ? "1" : "0",
            FlagInventoryIntergration = flagInventoryIntergration ? "1" : "0"
        }, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
