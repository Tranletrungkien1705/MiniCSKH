using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC SLA &amp; Đặc tính sản phẩm — port 1:1 <c>Mst_SLACustomerGroupCN</c>, <c>Mst_SLATicketCustomType</c>, <c>Mst_SpecCustomField</c>, <c>Mst_SpecUnit</c>.</summary>
public class SlaSpecController(ISlaSpecService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("SlaSpec"), HttpGet("SlaSpec/Index")]
    public async Task<IActionResult> Index(string? slaid, string? specCode)
    {
        ViewBag.SlaId = slaid;
        ViewBag.SpecCode = specCode;
        ViewBag.SlaGroups = await svc.ListSlaCustomerGroupsAsync(slaid);
        ViewBag.SlaCustomTypes = await svc.ListSlaTicketCustomTypesAsync(slaid);
        ViewBag.SpecFields = await svc.ListSpecCustomFieldsAsync();
        ViewBag.SpecUnits = await svc.ListSpecUnitsAsync(specCode);
        return View();
    }

    [HttpPost("SlaSpec/AddSlaGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSlaGroup(MstSlaCustomerGroupCn model)
    {
        var res = await svc.AddSlaCustomerGroupAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SlaSpec/AddSlaCustomType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSlaCustomType(MstSlaTicketCustomType model)
    {
        var res = await svc.AddSlaTicketCustomTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SlaSpec/CreateSpecField"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSpecField(MstSpecCustomField model)
    {
        var res = await svc.CreateSpecCustomFieldAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SlaSpec/CreateSpecUnit"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSpecUnit(MstSpecUnit model)
    {
        var res = await svc.CreateSpecUnitAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SlaSpec/DeleteSpecUnit"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSpecUnit(int id)
    {
        var res = await svc.DeleteSpecUnitAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
