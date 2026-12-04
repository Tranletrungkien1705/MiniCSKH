using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Kênh tiếp nhận đa kênh — port 1:1 <c>Mst_ReceptionChannelController.cs</c> — <c>Mst_ReceptionChannel</c>.</summary>
public class MstReceptionChannelController(IMstReceptionChannelService svc, AppDbContext db) : Controller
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

    [HttpGet("MstReceptionChannel"), HttpGet("MstReceptionChannel/Index")]
    public async Task<IActionResult> Index(string? receptionChannel, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.ReceptionChannel = receptionChannel;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        return View(await svc.SearchAsync(receptionChannel, name, flagActive, page, pageSize));
    }

    [HttpPost("MstReceptionChannel/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstReceptionChannel model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstReceptionChannel/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string receptionChannel, MstReceptionChannelUpdateReq req)
    {
        var res = await svc.UpdateAsync(receptionChannel, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstReceptionChannel/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string receptionChannel)
    {
        var res = await svc.DeleteAsync(receptionChannel);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
