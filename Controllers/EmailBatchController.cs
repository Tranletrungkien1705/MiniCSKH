using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Gửi Email hàng loạt — port 1:1 <c>Email_BatchSendEmail</c>, <c>Email_BatchSendEmailTo</c>, <c>Email_BatchSendEmailBCC</c>.</summary>
public class EmailBatchController(IEmailBatchService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("EmailBatch"), HttpGet("EmailBatch/Index")]
    public async Task<IActionResult> Index(string? batchCode, string? subject, string? status, int page = 1, int pageSize = 20)
    {
        ViewBag.BatchCode = batchCode;
        ViewBag.Subject = subject;
        ViewBag.Status = status;
        var list = await svc.SearchBatchesAsync(batchCode, subject, status, page, pageSize);
        var sel = !string.IsNullOrWhiteSpace(batchCode) ? batchCode.Trim() : list.Items.FirstOrDefault()?.BatchCode;
        ViewBag.SelectedDetail = string.IsNullOrWhiteSpace(sel) ? null : await svc.GetDetailAsync(sel);
        return View(list);
    }

    [HttpPost("EmailBatch/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmailBatchSendEmail model, string? toEmailsCsv, string? bccEmailsCsv)
    {
        var tos = (toEmailsCsv ?? "").Split([',', ';', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var bccs = (bccEmailsCsv ?? "").Split([',', ';', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var res = await svc.CreateBatchAsync(model, tos, bccs, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { batchCode = model.BatchCode });
    }

    [HttpPost("EmailBatch/Send"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string batchCode)
    {
        var res = await svc.SendBatchAsync(batchCode, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { batchCode });
    }

    [HttpPost("EmailBatch/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string batchCode)
    {
        var res = await svc.DeleteBatchAsync(batchCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
