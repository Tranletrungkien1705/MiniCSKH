using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC WHCallSupplier, WHMailSupplier, ElasticSearch KB_Post &amp; ETTicketSend Omni — port 1:1.</summary>
public class WebhookOmniSendExtController(IWebhookOmniSendExtService svc) : Controller
{
    [HttpGet("WebhookOmniSendExt"), HttpGet("WebhookOmniSendExt/Index")]
    public async Task<IActionResult> Index(string? categoryCode, string? sendType, string? keyword, int page = 1)
    {
        ViewBag.CategoryCode = categoryCode;
        ViewBag.SendType = sendType;
        ViewBag.Keyword = keyword;
        ViewBag.WhCalls = await svc.ListWhCallLogsAsync();
        ViewBag.WhMails = await svc.ListWhMailLogsAsync();
        var elts = await svc.SearchEltsKbPostsAsync(categoryCode, keyword, page, 10);
        ViewBag.EltsPosts = elts.Items;
        ViewBag.EltsTotal = elts.Total;
        ViewBag.Page = elts.Page;
        ViewBag.PageSize = elts.PageSize;
        ViewBag.OmniSends = await svc.ListOmniSendLogsAsync(sendType);
        return View();
    }

    [HttpPost("WebhookOmniSendExt/SyncEltsKbPost"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncEltsKbPost(EltsKbPostIndex model)
    {
        var res = await svc.SyncEltsKbPostAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("WebhookOmniSendExt/SendOmni"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SendOmni(OmniSendLog model)
    {
        var res = await svc.SendOmniAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
