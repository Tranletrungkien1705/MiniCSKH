using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Liên hệ &amp; Phân nhóm Khách hàng — port 1:1 <c>Mst_CustomerContact</c>, <c>Mst_CustomerHist</c>, <c>Mst_CustomerInArea</c>, <c>Mst_CustomerInCustomerGroup</c>, <c>Mst_CustomerInPartnerType</c>.</summary>
public class CustomerRelationController(ICustomerRelationService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CustomerRelation"), HttpGet("CustomerRelation/Index")]
    public async Task<IActionResult> Index(string? customerCodeSys, string? contactName)
    {
        ViewBag.CustomerCodeSys = customerCodeSys;
        ViewBag.ContactName = contactName;
        ViewBag.Contacts = await svc.ListContactsAsync(customerCodeSys, contactName);
        ViewBag.Hists = await svc.ListHistsAsync(customerCodeSys);
        ViewBag.InAreas = await svc.ListInAreasAsync(customerCodeSys);
        ViewBag.InGroups = await svc.ListInGroupsAsync(customerCodeSys);
        ViewBag.InPartnerTypes = await svc.ListInPartnerTypesAsync(customerCodeSys);
        return View();
    }

    [HttpPost("CustomerRelation/AddContact"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddContact(MstCustomerContact model)
    {
        var res = await svc.AddContactAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerRelation/DeleteContact"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var res = await svc.DeleteContactAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerRelation/AddInGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInGroup(MstCustomerInCustomerGroup model)
    {
        var res = await svc.AddInGroupAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerRelation/AddInArea"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInArea(MstCustomerInArea model)
    {
        var res = await svc.AddInAreaAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerRelation/AddInPartnerType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInPartnerType(MstCustomerInPartnerType model)
    {
        var res = await svc.AddInPartnerTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
