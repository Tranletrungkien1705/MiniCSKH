using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC RptSv_Sys_User/Access, Sys_UserCKS, Mst_Agent &amp; Mst_CustomerNNTType — port 1:1.</summary>
public class RptSvUserCksAgentController(IRptSvUserCksAgentService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("RptSvUserCksAgent"), HttpGet("RptSvUserCksAgent/Index")]
    public async Task<IActionResult> Index(string? keyword, string? flagActive, string? agentCode, int page = 1)
    {
        ViewBag.Keyword = keyword;
        ViewBag.FlagActive = flagActive;
        ViewBag.AgentCode = agentCode;
        var u = await svc.SearchRptSvUsersAsync(keyword, flagActive, page, 10);
        ViewBag.RptSvUsers = u.Items;
        ViewBag.UserTotal = u.Total;
        ViewBag.Page = u.Page;
        ViewBag.PageSize = u.PageSize;
        ViewBag.RptSvAccesses = await svc.ListRptSvAccessesAsync();
        ViewBag.UserCks = await svc.ListUserCksAsync();
        ViewBag.Agents = await svc.ListAgentsAsync(agentCode, keyword);
        ViewBag.CustomerNntTypes = await svc.ListCustomerNntTypesAsync();
        return View();
    }

    [HttpPost("RptSvUserCksAgent/CreateRptSvUser"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRptSvUser(RptSvSysUserCreateReq model)
    {
        var res = await svc.CreateRptSvUserAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("RptSvUserCksAgent/CreateAgent"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAgent(MstAgent model)
    {
        var res = await svc.CreateAgentAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
