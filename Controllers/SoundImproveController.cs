using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Cải thiện chất lượng &amp; Phân tích âm thanh — port 1:1 <c>OrgCall</c>, <c>SvImp_SvImprv*</c>, <c>SvImp_AudioAnalysisDtl</c>.</summary>
public class SoundImproveController(ISoundImproveService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("SoundImprove"), HttpGet("SoundImprove/Index")]
    public async Task<IActionResult> Index(string? keyword, string? statusDtl)
    {
        ViewBag.Keyword = keyword;
        ViewBag.StatusDtl = statusDtl;
        ViewBag.OrgCalls = await svc.ListOrgCallsAsync();
        ViewBag.SvImprvs = await svc.ListSvImprvsAsync(keyword: keyword);
        ViewBag.TalkTimes = await svc.ListTalkTimesAsync();
        ViewBag.Honorifics = await svc.ListHonorificsAsync();
        ViewBag.AudioAnalyses = await svc.ListAudioAnalysesAsync(statusDtl: statusDtl);
        return View();
    }

    [HttpPost("SoundImprove/CreateSvImprv"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSvImprv(SvImpSvImprv model)
    {
        var res = await svc.CreateSvImprvAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SoundImprove/CreateHonorific"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateHonorific(SvImpSvImprvHonorific model)
    {
        var res = await svc.CreateHonorificAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SoundImprove/CreateAudioAnalysis"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAudioAnalysis(SvImpAudioAnalysisDtl model)
    {
        var res = await svc.CreateAudioAnalysisAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
