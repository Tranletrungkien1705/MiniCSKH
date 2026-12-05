using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Quản trị Network, MstSv User, Sequence, RptSv, Quốc gia, Đơn hàng &amp; Hóa đơn — port 1:1 <c>MstSv_OrgInNetwork</c>, <c>MstSv_Sys_User</c>, <c>Seq_Common</c>, <c>RptSv_Sys_*</c>, <c>Mst_Country</c>, <c>OS_Inos_Order</c>, <c>OS_Invoice_InvoiceTemp</c>.</summary>
public class NetworkSeqRptAdminController(INetworkSeqRptAdminService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("NetworkSeqRptAdmin"), HttpGet("NetworkSeqRptAdmin/Index")]
    public async Task<IActionResult> Index(string? networkId, string? keyword, string? invoiceStatus)
    {
        ViewBag.NetworkId = networkId;
        ViewBag.Keyword = keyword;
        ViewBag.InvoiceStatus = invoiceStatus;
        ViewBag.OrgInNetworks = await svc.ListOrgInNetworksAsync(networkId);
        ViewBag.MstSvUsers = await svc.ListMstSvUsersAsync();
        ViewBag.SeqCommons = await svc.ListSeqCommonsAsync();
        ViewBag.RptGroups = await svc.ListRptGroupsAsync();
        ViewBag.RptObjects = await svc.ListRptObjectsAsync();
        ViewBag.Countries = await svc.ListCountriesAsync(keyword: keyword);
        ViewBag.Orders = await svc.ListInosOrdersAsync();
        ViewBag.Invoices = await svc.ListInvoiceTempsAsync(invoiceStatus: invoiceStatus);
        return View();
    }

    [HttpPost("NetworkSeqRptAdmin/NextSequence"), ValidateAntiForgeryToken]
    public async Task<IActionResult> NextSequence(string sequenceType, string? param_Prefix)
    {
        var res = await svc.NextSequenceAsync(sequenceType, param_Prefix);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("NetworkSeqRptAdmin/CreateCountry"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCountry(MstCountry model)
    {
        var res = await svc.CreateCountryAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("NetworkSeqRptAdmin/CreateMstSvUser"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMstSvUser(MstSvSysUser model)
    {
        var res = await svc.CreateMstSvUserAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("NetworkSeqRptAdmin/CreateInvoiceTemp"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvoiceTemp(OsInvoiceInvoiceTemp model)
    {
        var res = await svc.CreateInvoiceTempAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
