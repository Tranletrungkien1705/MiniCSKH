using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Nhóm người dùng &amp; Phân quyền — port 1:1 <c>Sys_GroupController.cs</c> — <c>Sys_Group</c>.
/// </summary>
public class SysGroupController(ISysUserGroupService svc, AppDbContext db) : Controller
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

    [HttpGet("SysGroup"), HttpGet("SysGroup/Index")]
    public async Task<IActionResult> Index(string? groupCode, string? groupName, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.GroupCode = groupCode;
        ViewBag.GroupName = groupName;
        ViewBag.FlagActive = flagActive;
        return View(await svc.SearchGroupsAsync(groupCode, groupName, flagActive, page, pageSize));
    }

    [HttpGet("SysGroup/Detail/{code}")]
    public async Task<IActionResult> Detail(string code)
    {
        var view = await svc.GetGroupDetailAsync(code);
        if (view == null) return NotFound();
        ViewBag.AllUsers = await db.SysUsers.Where(u => u.FlagActive == SysUserGroupConst.FLAG_ACTIVE).OrderBy(u => u.UserName).ToListAsync();
        return View(view);
    }

    [HttpPost("SysGroup/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SysGroup model)
    {
        var res = await svc.CreateGroupAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SysGroup/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string groupCode, SysGroupUpdateReq req)
    {
        var res = await svc.UpdateGroupAsync(groupCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SysGroup/SavePermissions"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePermissions(string groupCode, GroupPermissionReq req)
    {
        var res = await svc.SaveGroupPermissionsAsync(groupCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code = groupCode });
    }

    [HttpPost("SysGroup/AddMember"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(string groupCode, string userCode)
    {
        var res = await svc.AddUserToGroupAsync(groupCode, userCode, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code = groupCode });
    }

    [HttpPost("SysGroup/RemoveMember"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMember(string groupCode, string userCode)
    {
        var res = await svc.RemoveUserFromGroupAsync(groupCode, userCode, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code = groupCode });
    }

    [HttpPost("SysGroup/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string groupCode)
    {
        var res = await svc.DeleteGroupAsync(groupCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
