using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Liên hệ KH (SĐT/Email/CCCD), Ảnh nhóm, NNT, Trường động, Doanh số &amp; MD_MetaColumn — port 1:1 <c>Mst_CustomerPhone</c>, <c>Mst_CustomerEmail</c>, <c>Mst_CustomerGovID</c>, <c>Mst_CustomerGroupImages</c>, <c>Mst_CustomerNNT</c>, <c>Customer_DynamicField</c>, <c>Customer_Sales</c>, <c>MD_MetaColumn</c>.</summary>
public class CustomerContactExtController(ICustomerContactExtService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CustomerContactExt"), HttpGet("CustomerContactExt/Index")]
    public async Task<IActionResult> Index(string? customerCodeSys, string? keyword, int page = 1)
    {
        ViewBag.CustomerCodeSys = customerCodeSys;
        ViewBag.Keyword = keyword;
        ViewBag.Phones = await svc.ListPhonesAsync(customerCodeSys);
        ViewBag.Emails = await svc.ListEmailsAsync(customerCodeSys);
        ViewBag.GovIds = await svc.ListGovIdsAsync(customerCodeSys);
        ViewBag.GroupImages = await svc.ListGroupImagesAsync();
        var nnts = await svc.SearchCustomerNntsAsync(keyword: keyword, page: page, pageSize: 10);
        ViewBag.CustomerNnts = nnts.Items;
        ViewBag.NntTotal = nnts.Total;
        ViewBag.Page = nnts.Page;
        ViewBag.PageSize = nnts.PageSize;
        ViewBag.DynamicFields = await svc.ListDynamicFieldsAsync();
        ViewBag.Saleses = await svc.ListCustomerSalesAsync(customerCodeSys: customerCodeSys);
        ViewBag.MdMetaCols = await svc.ListMdMetaColumnsAsync();
        return View();
    }

    [HttpPost("CustomerContactExt/AddPhone"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPhone(MstCustomerPhone model)
    {
        var res = await svc.AddPhoneAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerContactExt/CreateNnt"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNnt(MstCustomerNnt model)
    {
        var res = await svc.CreateCustomerNntAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
