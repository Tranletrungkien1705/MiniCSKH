using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Thiết lập Nhắc việc &amp; Nhận thông báo eTicket — port 1:1 <c>Mst_EstablishRemindETicketController.cs</c> — <c>Mst_EstablishRemindETicket</c>.
/// </summary>
public class EstablishRemindController(IEstablishWorkflowService svc, AppDbContext db) : Controller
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

    [HttpGet("EstablishRemind"), HttpGet("EstablishRemind/Index"), HttpGet("WorkSetting"), HttpGet("WorkSetting/Index")]
    public async Task<IActionResult> Index(string? establishId, string? remark, bool? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.EstablishID = establishId;
        ViewBag.Remark = remark;
        ViewBag.FlagActive = flagActive;
        ViewBag.Users = await db.SysUsers.Where(u => u.FlagActive == SysUserGroupConst.FLAG_ACTIVE).OrderBy(u => u.UserName).ToListAsync();
        ViewBag.Receivers = await svc.ListReceiveNotifyAsync();
        return View(await svc.SearchRemindAsync(establishId, remark, flagActive, page, pageSize));
    }

    [HttpPost("EstablishRemind/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstEstablishRemindETicket model)
    {
        var res = await svc.CreateRemindAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishRemind/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string establishId, EstablishRemindUpdateReq req)
    {
        var res = await svc.UpdateRemindAsync(establishId, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishRemind/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string establishId)
    {
        var res = await svc.DeleteRemindAsync(establishId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishRemind/AddReceiver"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReceiver(string agentCode, string? remark)
    {
        var res = await svc.AddReceiveNotifyAsync(agentCode, remark, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EstablishRemind/RemoveReceiver"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveReceiver(int id)
    {
        var res = await svc.RemoveReceiveNotifyAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
