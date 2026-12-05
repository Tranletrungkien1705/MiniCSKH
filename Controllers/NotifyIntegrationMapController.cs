using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Ánh xạ Thông báo &amp; Tích hợp ngoài — port 1:1 <c>Map_UserInNotifyType</c>, <c>Map_BizCol_CustomerCol</c>, <c>Map_Network_SysOutSide</c>.</summary>
public class NotifyIntegrationMapController(INotifyIntegrationMapService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("NotifyIntegrationMap"), HttpGet("NotifyIntegrationMap/Index")]
    public async Task<IActionResult> Index(string? userCode, string? filterNotify, string? bizType)
    {
        var users = await db.SysUsers.OrderBy(u => u.UserCode).ToListAsync();
        var selUser = !string.IsNullOrWhiteSpace(userCode) ? userCode.Trim() : (users.FirstOrDefault()?.UserCode ?? "ha@cskh.vn");

        var visibleTypes = string.IsNullOrWhiteSpace(filterNotify)
            ? NotifyTypeConst.AllNotifyTypes
            : NotifyTypeConst.AllNotifyTypes
                .Where(t => t.Code.Contains(filterNotify.Trim(), StringComparison.OrdinalIgnoreCase)
                         || t.Name.Contains(filterNotify.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToArray();

        var activeNotifies = (await svc.ListUserNotifiesAsync(selUser))
            .Where(x => x.FlagNotify)
            .Select(x => x.NotifyType)
            .ToHashSet();

        ViewBag.Users = users;
        ViewBag.SelectedUser = selUser;
        ViewBag.FilterNotify = filterNotify;
        ViewBag.VisibleNotifyTypes = visibleTypes;
        ViewBag.ActiveNotifies = activeNotifies;
        ViewBag.BizType = bizType;
        ViewBag.BizColMaps = await svc.ListBizColMapsAsync(bizType);
        ViewBag.NetworkMaps = await svc.ListNetworkSysOutSidesAsync();
        return View();
    }

    [HttpPost("NotifyIntegrationMap/SaveNotifyBatch"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveNotifyBatch(string userCode, List<string>? selectedNotifyTypes, List<string>? visibleNotifyTypes, string? filterNotify, bool scoped = false)
    {
        var res = await svc.SaveUserNotifyBatchAsync(userCode, selectedNotifyTypes ?? [], visibleNotifyTypes, await CurrentUserAsync(), scoped);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { userCode, filterNotify });
    }

    [HttpPost("NotifyIntegrationMap/CreateBizColMap"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBizColMap(MapBizColCustomerCol model)
    {
        var res = await svc.CreateBizColMapAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("NotifyIntegrationMap/DeleteBizColMap"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBizColMap(string bizType, string bizCol)
    {
        var res = await svc.DeleteBizColMapAsync(bizType, bizCol);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("NotifyIntegrationMap/CreateNetworkMap"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNetworkMap(MapNetworkSysOutSide model)
    {
        var res = await svc.CreateNetworkSysOutSideAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("NotifyIntegrationMap/DeleteNetworkMap"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNetworkMap(int id)
    {
        var res = await svc.DeleteNetworkSysOutSideAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
