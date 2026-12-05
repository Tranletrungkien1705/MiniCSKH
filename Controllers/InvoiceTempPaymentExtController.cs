using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC OS_Invoice_InvoiceTempDtl, Invoice_TempGroup, Invoice_*CustomField, Mst_Template &amp; Payment* — port 1:1.</summary>
public class InvoiceTempPaymentExtController(IInvoiceTempPaymentExtService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("InvoiceTempPaymentExt"), HttpGet("InvoiceTempPaymentExt/Index")]
    public async Task<IActionResult> Index(string? pmtStatus, string? invoiceCode, string? keyword, int page = 1)
    {
        ViewBag.PmtStatus = pmtStatus;
        ViewBag.InvoiceCode = invoiceCode;
        ViewBag.Keyword = keyword;
        ViewBag.TempDtls = await svc.ListInvoiceTempDtlsAsync(invoiceCode);
        ViewBag.TempGroups = await svc.ListTempGroupsAsync();
        ViewBag.InvoiceCustomFields = await svc.ListInvoiceCustomFieldsAsync();
        ViewBag.InvoiceDtlCustomFields = await svc.ListInvoiceDtlCustomFieldsAsync();
        ViewBag.Templates = await svc.ListTemplatesAsync(keyword: keyword);
        ViewBag.PaymentMethods = await svc.ListPaymentMethodsAsync();
        ViewBag.PmtMethodTypes = await svc.ListPmtMethodTypesAsync();
        var po = await svc.SearchPaymentOrdersAsync(pmtStatus, keyword, page, 10);
        ViewBag.PaymentOrders = po.Items;
        ViewBag.PoTotal = po.Total;
        ViewBag.Page = po.Page;
        ViewBag.PageSize = po.PageSize;
        return View();
    }

    [HttpPost("InvoiceTempPaymentExt/CreateTempGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTempGroup(InvoiceTempGroup model)
    {
        var res = await svc.CreateTempGroupAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InvoiceTempPaymentExt/CreatePaymentOrder"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePaymentOrder(PmtPaymentOrder model)
    {
        var res = await svc.CreatePaymentOrderAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
