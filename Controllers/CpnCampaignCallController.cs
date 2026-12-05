using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Agent Chiến dịch &amp; Lịch sử gọi — port 1:1 <c>Cpn_CampaignAgent</c>, <c>Cpn_CampaignCustomerCallHist</c>.</summary>
public class CpnCampaignCallController(ICpnCampaignCallService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CpnCampaignCall"), HttpGet("CpnCampaignCall/Index")]
    public async Task<IActionResult> Index(string? campaignCode, string? agentCode, string? phone, string? status, int page = 1, int pageSize = 20)
    {
        ViewBag.CampaignCode = campaignCode;
        ViewBag.AgentCode = agentCode;
        ViewBag.Phone = phone;
        ViewBag.Status = status;
        ViewBag.Campaigns = await db.CpnCampaigns.OrderBy(c => c.CampaignCode).ToListAsync();
        ViewBag.Users = await db.SysUsers.OrderBy(u => u.UserCode).ToListAsync();
        ViewBag.CampaignAgents = await svc.ListAgentsAsync(campaignCode, agentCode);
        return View(await svc.SearchCallHistAsync(campaignCode, agentCode, phone, status, page, pageSize));
    }

    [HttpPost("CpnCampaignCall/AssignAgent"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignAgent(string campaignCode, string agentCode, string? agentName)
    {
        var res = await svc.AssignAgentAsync(campaignCode, agentCode, agentName, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnCampaignCall/RemoveAgent"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAgent(int id)
    {
        var res = await svc.RemoveAgentAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnCampaignCall/LogCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> LogCall(CpnCampaignCustomerCallHist model)
    {
        var res = await svc.LogCallHistAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnCampaignCall/DeleteCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCall(int id)
    {
        var res = await svc.DeleteCallHistAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
