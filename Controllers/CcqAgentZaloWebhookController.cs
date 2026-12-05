using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Tổng đài iGoss (Agent/Member/Number), Zalo Chat/Webhook, Ser_RO &amp; Seq_MsgID — port 1:1 <c>CCQAgent</c>, <c>CCQMember</c>, <c>CCQNumber</c>, <c>Zalo_User</c>, <c>Zalo_ChatMessage</c>, <c>ZaloWH_Event</c>, <c>Ser_RO</c>, <c>Seq_MsgID</c>.</summary>
public class CcqAgentZaloWebhookController(ICcqAgentZaloWebhookService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CcqAgentZaloWebhook"), HttpGet("CcqAgentZaloWebhook/Index")]
    public async Task<IActionResult> Index(string? eventName, string? keyword, int page = 1)
    {
        ViewBag.EventName = eventName;
        ViewBag.Keyword = keyword;
        ViewBag.CcqAgents = await svc.ListCcqAgentsAsync(keyword);
        ViewBag.CcqMembers = await svc.ListCcqMembersAsync();
        ViewBag.CcqNumbers = await svc.ListCcqNumbersAsync();
        ViewBag.ZaloUsers = await svc.ListZaloUsersAsync(keyword);
        var msgs = await svc.SearchZaloMessagesAsync(keyword, page, 10);
        ViewBag.ZaloMessages = msgs.Items;
        ViewBag.MsgTotal = msgs.Total;
        ViewBag.Page = msgs.Page;
        ViewBag.PageSize = msgs.PageSize;
        ViewBag.WhEvents = await svc.ListZaloWhEventsAsync(eventName);
        ViewBag.SerRos = await svc.ListSerRosAsync();
        ViewBag.SeqMsgIds = await svc.ListSeqMsgIdsAsync();
        return View();
    }

    [HttpPost("CcqAgentZaloWebhook/CreateAgent"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAgent(CcqAgent model)
    {
        var res = await svc.CreateCcqAgentAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CcqAgentZaloWebhook/NextMsgId"), ValidateAntiForgeryToken]
    public async Task<IActionResult> NextMsgId(string msgPrefix)
    {
        var res = await svc.NextMsgIdAsync(msgPrefix);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
