using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Workflow Phân bổ eTicket tự động — port 1:1 <c>Mst_EstablishAllocateETicketController.cs</c> — <c>Mst_EstablishAllocateETicket</c>.
/// </summary>
public class EstablishAllocateController(IEstablishWorkflowService svc, AppDbContext db) : Controller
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

    [HttpGet("EstablishAllocate"), HttpGet("EstablishAllocate/Index"), HttpGet("Workflow"), HttpGet("Workflow/Index")]
    public async Task<IActionResult> Index(string? allocateEtCode, string? departmentCode, bool? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.AllocateETCode = allocateEtCode;
        ViewBag.DepartmentCode = departmentCode;
        ViewBag.FlagActive = flagActive;
        ViewBag.Departments = await db.MstDepartments.OrderBy(d => d.DepartmentCode).ToListAsync();
        ViewBag.Users = await db.SysUsers.Where(u => u.FlagActive == SysUserGroupConst.FLAG_ACTIVE).OrderBy(u => u.UserName).ToListAsync();
        ViewBag.AutoAssignUsers = await svc.ListAutoAssignUsersAsync(departmentCode);
        return View(await svc.SearchAllocateAsync(allocateEtCode, departmentCode, flagActive, page, pageSize));
    }

    [HttpPost("EstablishAllocate/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstEstablishAllocateETicket model)
    {
        var res = await svc.CreateAllocateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishAllocate/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, EstablishAllocateUpdateReq req)
    {
        var res = await svc.UpdateAllocateAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishAllocate/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteAllocateAsync(code);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishAllocate/AddAutoAssign"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAutoAssign(string departmentCode, string userCode)
    {
        var res = await svc.AddAutoAssignUserAsync(departmentCode, userCode, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishAllocate/RemoveAutoAssign"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAutoAssign(int id)
    {
        var res = await svc.RemoveAutoAssignUserAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
