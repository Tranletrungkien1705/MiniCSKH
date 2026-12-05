using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Tổng đài &amp; Hàng đợi — port 1:1 <c>Call_Call</c>, <c>Call_CallBizRef</c>, <c>CCQueue</c>.</summary>
public class CallQueueController(ICallQueueService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CallQueue"), HttpGet("CallQueue/Index")]
    public async Task<IActionResult> Index(string? callId, string? remoteNumber, string? callType, string? state, int page = 1, int pageSize = 20)
    {
        ViewBag.CallId = callId;
        ViewBag.RemoteNumber = remoteNumber;
        ViewBag.CallType = callType;
        ViewBag.State = state;
        ViewBag.Queues = await svc.SearchQueuesAsync();
        ViewBag.BizRefs = await svc.ListBizRefsAsync(callId);
        return View(await svc.SearchCallsAsync(callId, remoteNumber, callType, state, page, pageSize));
    }

    [HttpPost("CallQueue/CreateCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCall(CallCall model)
    {
        var res = await svc.CreateCallAsync(model, null, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CallQueue/DeleteCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCall(string callId)
    {
        var res = await svc.DeleteCallAsync(callId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CallQueue/CreateQueue"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateQueue(CcQueue model)
    {
        var res = await svc.CreateQueueAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CallQueue/UpdateQueue"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQueue(long queueId, CcQueueUpdateReq req)
    {
        var res = await svc.UpdateQueueAsync(queueId, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CallQueue/DeleteQueue"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQueue(long queueId)
    {
        var res = await svc.DeleteQueueAsync(queueId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
