using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Ma trận Phân quyền Nhóm người dùng — port 1:1 <c>Sys_AccessController.cs</c> — <c>Sys_Access</c>.</summary>
public class SysAccessController(ISysAccessService svc, AppDbContext db) : Controller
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

    [HttpGet("SysAccess"), HttpGet("SysAccess/Index")]
    public async Task<IActionResult> Index(string? groupCode, string? objectCode, string? objectName, string? serviceCode, int page = 1, int pageSize = 50)
    {
        var groups = await db.SysGroups.OrderBy(g => g.GroupCode).ToListAsync();
        var selGroup = !string.IsNullOrWhiteSpace(groupCode) ? groupCode.Trim() : (groups.FirstOrDefault()?.GroupCode ?? "");

        ViewBag.Groups = groups;
        ViewBag.SelectedGroup = selGroup;
        ViewBag.ObjectCode = objectCode;
        ViewBag.ObjectName = objectName;
        ViewBag.ServiceCode = serviceCode;
        ViewBag.Modules = await svc.ListModulesAsync();

        var assigned = string.IsNullOrEmpty(selGroup)
            ? []
            : (await svc.ListAccessAsync(selGroup)).Select(a => a.ObjectCode).ToHashSet();
        ViewBag.AssignedObjects = assigned;

        return View(await svc.SearchObjectsAsync(objectCode, objectName, serviceCode, page, pageSize));
    }

    [HttpPost("SysAccess/SaveBatch"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBatch(string groupCode, List<string>? objectCodes, List<string>? visibleObjectCodes, string? objectCode, string? objectName, string? serviceCode, int page = 1, bool scoped = false)
    {
        var res = await svc.SaveGroupAccessBatchAsync(groupCode, objectCodes ?? [], await CurrentUserAsync(), visibleObjectCodes, scoped);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { groupCode, objectCode, objectName, serviceCode, page });
    }

    [HttpPost("SysAccess/CreateObject"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateObject(SysObject model, string? groupCode)
    {
        var res = await svc.CreateObjectAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { groupCode });
    }

    [HttpPost("SysAccess/DeleteObject"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteObject(string objectCode, string? groupCode)
    {
        var res = await svc.DeleteObjectAsync(objectCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { groupCode });
    }
}
