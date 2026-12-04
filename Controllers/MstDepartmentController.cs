using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Quản lý Phòng ban / Đơn vị — port 1:1 <c>Mst_DepartmentController.cs</c> — <c>Mst_Department</c>.
/// </summary>
public class MstDepartmentController(IMstDepartmentService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "agent@cskh.vn";
    }

    [HttpGet("MstDepartment"), HttpGet("MstDepartment/Index")]
    public async Task<IActionResult> Index(string? departmentCode, string? departmentName, string? parentCode, int? status, int page = 1, int pageSize = 20)
    {
        ViewBag.DepartmentCode = departmentCode;
        ViewBag.DepartmentName = departmentName;
        ViewBag.ParentCode = parentCode;
        ViewBag.Status = status;
        ViewBag.AllDepartments = await svc.ListAllAsync();
        var res = await svc.SearchAsync(departmentCode, departmentName, parentCode, status, page, pageSize);
        return View(res);
    }

    [HttpPost("MstDepartment/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDepartment model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstDepartment/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string departmentCode, MstDepartmentUpdateReq req)
    {
        var res = await svc.UpdateAsync(departmentCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstDepartment/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string departmentCode)
    {
        var res = await svc.DeleteAsync(departmentCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
