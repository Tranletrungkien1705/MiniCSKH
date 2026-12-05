using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Phân loại Khách hàng — port 1:1 <c>Mst_CustomerGroup</c>, <c>Mst_CustomerSource</c>, <c>Mst_CustomerType</c>.</summary>
public class MstCustomerCatalogController(IMstCustomerCatalogService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("MstCustomerCatalog"), HttpGet("MstCustomerCatalog/Index")]
    public async Task<IActionResult> Index(string? code, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.Code = code;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        ViewBag.Sources = await svc.SearchSourcesAsync();
        ViewBag.Types = await svc.SearchTypesAsync();
        return View(await svc.SearchGroupsAsync(code, name, flagActive, page, pageSize));
    }

    [HttpPost("MstCustomerCatalog/CreateGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGroup(MstCustomerGroup model)
    {
        var res = await svc.CreateGroupAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstCustomerCatalog/UpdateGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateGroup(string customerGrpCode, MstCustomerGroupUpdateReq req)
    {
        var res = await svc.UpdateGroupAsync(customerGrpCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstCustomerCatalog/DeleteGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGroup(string customerGrpCode)
    {
        var res = await svc.DeleteGroupAsync(customerGrpCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstCustomerCatalog/CreateSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSource(MstCustomerSource model)
    {
        var res = await svc.CreateSourceAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstCustomerCatalog/CreateType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateType(MstCustomerType model)
    {
        var res = await svc.CreateTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
