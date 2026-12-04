using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Phân loại eTicket &amp; Ánh xạ Phòng ban — port 1:1 <c>Mst_TicketTypeController.cs</c> — <c>Mst_TicketType</c>.</summary>
public class MstTicketTypeController(IMstTicketTypeService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";
    }

    [HttpGet("MstTicketType"), HttpGet("MstTicketType/Index")]
    public async Task<IActionResult> Index(string? ticketType, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.TicketType = ticketType;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        ViewBag.CustomTypes = await svc.ListCustomTypesAsync();
        ViewBag.MapCustoms = await svc.ListMapCustomsAsync(ticketType);
        ViewBag.MapDepartments = await svc.ListMapDepartmentsAsync(ticketType);
        ViewBag.Departments = await db.MstDepartments.OrderBy(d => d.DepartmentCode).ToListAsync();
        return View(await svc.SearchTypesAsync(ticketType, name, flagActive, page, pageSize));
    }

    [HttpPost("MstTicketType/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTicketType model)
    {
        var res = await svc.CreateTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string ticketType, MstTicketTypeUpdateReq req)
    {
        var res = await svc.UpdateTypeAsync(ticketType, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string ticketType)
    {
        var res = await svc.DeleteTypeAsync(ticketType);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/CreateCustom"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCustom(MstTicketCustomType model)
    {
        var res = await svc.CreateCustomTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/AddMapCustom"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMapCustom(string ticketType, string ticketCustomType)
    {
        var res = await svc.AddMapCustomAsync(ticketType, ticketCustomType);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/RemoveMapCustom"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMapCustom(int id)
    {
        var res = await svc.RemoveMapCustomAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/AddMapDepartment"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMapDepartment(string departmentCode, string ticketType, string? scrTplCreateCodeSys, string? scrTplDetailCodeSys, int idx = 0)
    {
        var res = await svc.AddMapDepartmentAsync(departmentCode, ticketType, scrTplCreateCodeSys, scrTplDetailCodeSys, idx, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstTicketType/RemoveMapDepartment"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMapDepartment(int id)
    {
        var res = await svc.RemoveMapDepartmentAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
