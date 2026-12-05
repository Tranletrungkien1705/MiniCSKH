using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Mẫu khảo sát &amp; Khảo sát cuộc gọi — port 1:1 <c>St_SurveyForm</c>, <c>Config_SurveyFormET</c>, <c>Sv_CallSurvey</c>.</summary>
public class StSurveyFormController(IStSurveyFormService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("StSurveyForm"), HttpGet("StSurveyForm/Index")]
    public async Task<IActionResult> Index(string? code, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.Code = code;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        ViewBag.Configs = await svc.ListConfigsAsync();
        ViewBag.CallSurveys = await svc.SearchCallSurveysAsync();
        return View(await svc.SearchFormsAsync(code, name, flagActive, page, pageSize));
    }

    [HttpPost("StSurveyForm/CreateForm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateForm(StSurveyForm model)
    {
        var res = await svc.CreateFormAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("StSurveyForm/UpdateForm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateForm(string frmSurveyCode, StSurveyFormUpdateReq req)
    {
        var res = await svc.UpdateFormAsync(frmSurveyCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("StSurveyForm/DeleteForm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteForm(string frmSurveyCode)
    {
        var res = await svc.DeleteFormAsync(frmSurveyCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("StSurveyForm/SetConfigEt"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SetConfigEt(string frmSurveyCode)
    {
        var res = await svc.SetConfigEtAsync(frmSurveyCode, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("StSurveyForm/CreateCallSurvey"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCallSurvey(SvCallSurvey model)
    {
        var res = await svc.CreateCallSurveyAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
