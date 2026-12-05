using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Template màn hình động eTicket — port 1:1 <c>ET_MetaScreenTemplate</c>, <c>ET_MetaColGroup</c>, <c>ET_MetaColGroupSpec</c>.</summary>
public class EtMetaScreenController(IEtMetaScreenService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("EtMetaScreen"), HttpGet("EtMetaScreen/Index")]
    public async Task<IActionResult> Index(string? codeSys, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.CodeSys = codeSys;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        var list = await svc.SearchTemplatesAsync(codeSys, name, flagActive, page, pageSize);
        var first = !string.IsNullOrWhiteSpace(codeSys) ? codeSys.Trim() : list.Items.FirstOrDefault()?.ETScrTplCodeSys;
        ViewBag.SelectedDetail = string.IsNullOrWhiteSpace(first) ? null : await svc.GetDetailAsync(first);
        return View(list);
    }

    [HttpPost("EtMetaScreen/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EtMetaScreenTemplate model)
    {
        var res = await svc.CreateTemplateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtMetaScreen/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string etScrTplCodeSys, EtMetaScreenUpdateReq req)
    {
        var res = await svc.UpdateTemplateAsync(etScrTplCodeSys, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtMetaScreen/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string etScrTplCodeSys)
    {
        var res = await svc.DeleteTemplateAsync(etScrTplCodeSys);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtMetaScreen/AddGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGroup(EtMetaColGroup model)
    {
        var res = await svc.AddGroupAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { codeSys = model.ETScrTplCodeSys });
    }

    [HttpPost("EtMetaScreen/AddSpec"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSpec(EtMetaColGroupSpec model)
    {
        var res = await svc.AddSpecAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { codeSys = model.ETScrTplCodeSys });
    }
}
