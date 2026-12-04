using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Loại chiến dịch CSKH — port 1:1 <c>Mst_CampaignTypeController.cs</c> — <c>Mst_CampaignType</c>.</summary>
public class MstCampaignTypeController(IMstCampaignTypeService svc, AppDbContext db) : Controller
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

    [HttpGet("MstCampaignType"), HttpGet("MstCampaignType/Index")]
    public async Task<IActionResult> Index(string? campaignTypeCode, string? campaignTypeName, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.CampaignTypeCode = campaignTypeCode;
        ViewBag.CampaignTypeName = campaignTypeName;
        ViewBag.FlagActive = flagActive;
        return View(await svc.SearchAsync(campaignTypeCode, campaignTypeName, flagActive, page, pageSize));
    }

    [HttpPost("MstCampaignType/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCampaignType model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstCampaignType/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string campaignTypeCode, MstCampaignTypeUpdateReq req)
    {
        var res = await svc.UpdateAsync(campaignTypeCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstCampaignType/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string campaignTypeCode)
    {
        var res = await svc.DeleteAsync(campaignTypeCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
