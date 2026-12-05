using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Đính kèm &amp; Trường khảo sát — port 1:1 <c>Cpn_SurveyTicketCustomField</c>, <c>Cpn_SurveyTicketETAttachFile</c>, <c>Biz_AttachFile</c>, <c>FileSv_File</c>.</summary>
public class AttachSurveyFileController(IAttachSurveyFileService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("AttachSurveyFile"), HttpGet("AttachSurveyFile/Index")]
    public async Task<IActionResult> Index(string? cpnSvTicketCode, string? refNo)
    {
        ViewBag.CpnSvTicketCode = cpnSvTicketCode;
        ViewBag.RefNo = refNo;
        ViewBag.CustomFields = await svc.ListCustomFieldsAsync(cpnSvTicketCode);
        ViewBag.SurveyAttachments = await svc.ListSurveyAttachmentsAsync(cpnSvTicketCode);
        ViewBag.BizFiles = await svc.ListBizFilesAsync(null, refNo);
        ViewBag.FileSvFiles = await svc.ListFileSvAsync(null, refNo);
        return View();
    }

    [HttpPost("AttachSurveyFile/AddCustomField"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCustomField(CpnSurveyTicketCustomField model)
    {
        var res = await svc.AddCustomFieldAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { cpnSvTicketCode = model.CpnSvTicketCode });
    }

    [HttpPost("AttachSurveyFile/AddSurveyAttachment"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSurveyAttachment(CpnSurveyTicketETAttachFile model)
    {
        var res = await svc.AddSurveyAttachmentAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { cpnSvTicketCode = model.CpnSvTicketCode });
    }

    [HttpPost("AttachSurveyFile/AddBizFile"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBizFile(BizAttachFile model)
    {
        var res = await svc.AddBizFileAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { refNo = model.BizAttachCode });
    }

    [HttpPost("AttachSurveyFile/CreateFileSv"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFileSv(FileSvFile model)
    {
        var res = await svc.CreateFileSvAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { refNo = model.RefNo });
    }
}
