using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Nghiệp vụ OmniChannel, Kênh Email/SMS &amp; Tham số Biểu mẫu — port 1:1 <c>Mst_BizType</c>, <c>Mst_BizColumn</c>, <c>Mst_ChannelEmailConfig</c>, <c>Mst_ChannelSMS</c>, <c>Mst_SourceData</c>, <c>Mst_ParamSubmissForm*</c>.</summary>
public class OmniChannelBizController(IOmniChannelBizService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("OmniChannelBiz"), HttpGet("OmniChannelBiz/Index")]
    public async Task<IActionResult> Index(string? bizType, string? paramSfType, string? keyword, int page = 1)
    {
        ViewBag.BizType = bizType;
        ViewBag.ParamSfType = paramSfType;
        ViewBag.Keyword = keyword;
        ViewBag.BizTypes = await svc.ListBizTypesAsync(bizType);
        ViewBag.BizColumns = await svc.ListBizColumnsAsync(bizType, keyword);
        ViewBag.EmailConfigs = await svc.ListChannelEmailConfigsAsync();
        ViewBag.SmsChannels = await svc.ListChannelSmsAsync();
        ViewBag.SourceDatas = await svc.ListSourceDatasAsync(keyword: keyword);
        ViewBag.ParamFormTypes = await svc.ListParamFormTypesAsync(paramSfType);
        var pf = await svc.SearchParamFormsAsync(paramSfType, keyword, page, 10);
        ViewBag.ParamForms = pf.Items;
        ViewBag.ParamTotal = pf.Total;
        ViewBag.Page = pf.Page;
        ViewBag.PageSize = pf.PageSize;
        return View();
    }

    [HttpPost("OmniChannelBiz/CreateBizType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBizType(MstBizType model)
    {
        var res = await svc.CreateBizTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("OmniChannelBiz/CreateParamForm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateParamForm(MstParamSubmissForm model)
    {
        var res = await svc.CreateParamFormAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
