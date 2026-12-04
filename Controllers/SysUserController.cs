using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Quản lý Người dùng — port 1:1 <c>Sys_UserController.cs</c> — <c>Sys_User</c>.
/// </summary>
public class SysUserController(ISysUserGroupService svc, AppDbContext db) : Controller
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

    [HttpGet("SysUser"), HttpGet("SysUser/Index")]
    public async Task<IActionResult> Index(string? userCode, string? userName, string? departmentCode, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.UserCode = userCode;
        ViewBag.UserName = userName;
        ViewBag.DepartmentCode = departmentCode;
        ViewBag.FlagActive = flagActive;
        ViewBag.Departments = await db.MstDepartments.OrderBy(d => d.DepartmentCode).ToListAsync();
        return View(await svc.SearchUsersAsync(userCode, userName, departmentCode, flagActive, page, pageSize));
    }

    [HttpPost("SysUser/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SysUser model)
    {
        var res = await svc.CreateUserAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SysUser/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string userCode, SysUserUpdateReq req)
    {
        var res = await svc.UpdateUserAsync(userCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SysUser/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string userCode)
    {
        var res = await svc.DeleteUserAsync(userCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
