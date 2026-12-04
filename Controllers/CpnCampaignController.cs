using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Quản lý Chiến dịch CSKH — port 1:1 <c>CpnCampaignController.cs</c> — <c>CpnCampaign</c>.
/// </summary>
public class CpnCampaignController(ICpnCampaignService svc, AppDbContext db) : Controller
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

    [HttpGet("CpnCampaign"), HttpGet("CpnCampaign/Index")]
    public async Task<IActionResult> Index(string? campaignCode, string? campaignName, int? status, int page = 1, int pageSize = 20)
    {
        ViewBag.CampaignCode = campaignCode;
        ViewBag.CampaignName = campaignName;
        ViewBag.Status = status;
        return View(await svc.SearchAsync(campaignCode, campaignName, status, page, pageSize));
    }

    [HttpGet("CpnCampaign/Detail/{code}")]
    public async Task<IActionResult> Detail(string code)
    {
        var view = await svc.GetDetailAsync(code);
        if (view == null) return NotFound();
        ViewBag.Agents = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();
        ViewBag.Customers = await db.MstCustomers.Where(c => c.Status == MstCustomerConst.STATUS_ACTIVE).OrderBy(c => c.CustomerName).ToListAsync();
        return View(view);
    }

    [HttpPost("CpnCampaign/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CpnCampaign model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnCampaign/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string campaignCode, CpnCampaignUpdateReq req, string? returnUrl)
    {
        var res = await svc.UpdateAsync(campaignCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnCampaign/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string campaignCode)
    {
        var res = await svc.DeleteAsync(campaignCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CpnCampaign/AssignCustomer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignCustomer(string campaignCode, CpnAssignCustomerReq req)
    {
        var res = await svc.AssignCustomerAsync(campaignCode, req);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code = campaignCode });
    }

    [HttpPost("CpnCampaign/RecordSurvey"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordSurvey(string campaignCode, string customerCode, CpnSurveyReq req)
    {
        var res = await svc.RecordSurveyAsync(campaignCode, customerCode, req);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { code = campaignCode });
    }
}
