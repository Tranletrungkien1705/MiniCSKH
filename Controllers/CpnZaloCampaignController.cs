using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Chiến dịch Zalo OA/ZNS — port 1:1 <c>Cpn_ZaloCampaignController.cs</c> — <c>Cpn_ZaloCampaign</c>.
/// </summary>
public class CpnZaloCampaignController(ICpnSurveyZaloService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "agent@cskh.vn";
    }

    [HttpGet("CpnZaloCampaign"), HttpGet("CpnZaloCampaign/Index")]
    public async Task<IActionResult> Index(string? zaloCpnCode, string? zaloCpnName, string? status, string? zaloSendType, int page = 1, int pageSize = 20)
    {
        ViewBag.ZaloCpnCode = zaloCpnCode;
        ViewBag.ZaloCpnName = zaloCpnName;
        ViewBag.Status = status;
        ViewBag.ZaloSendType = zaloSendType;
        return View(await svc.SearchZaloCampaignsAsync(zaloCpnCode, zaloCpnName, status, zaloSendType, page, pageSize));
    }

    [HttpGet("CpnZaloCampaign/Detail/{code}")]
    public async Task<IActionResult> Detail(string code)
    {
        var view = await svc.GetZaloCampaignDetailAsync(code);
        if (view == null) return NotFound();
        ViewBag.Customers = await db.MstCustomers.Where(c => c.Status == MstCustomerConst.STATUS_ACTIVE).OrderBy(c => c.CustomerName).ToListAsync();
        return View(view);
    }

    [HttpPost("CpnZaloCampaign/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CpnZaloCampaign model)
    {
        var res = await svc.CreateZaloCampaignAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnZaloCampaign/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, CpnZaloCampaignUpdateReq req)
    {
        var res = await svc.UpdateZaloCampaignAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnZaloCampaign/AddRecipient"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRecipient(string code, ZaloRecipientReq req)
    {
        var res = await svc.AddZaloRecipientAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code });
    }

    [HttpPost("CpnZaloCampaign/Send"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string code, string? returnUrl)
    {
        var res = await svc.ApproveAndSendZaloCampaignAsync(code, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnZaloCampaign/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteZaloCampaignAsync(code);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
