using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC MD_MetaScreenTemplate, MD_MetaColGroup, ET_MetaColumn, CtmMap &amp; View_* — port 1:1.</summary>
public class MdScreenMetaExtController(IMdScreenMetaExtService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("MdScreenMetaExt"), HttpGet("MdScreenMetaExt/Index")]
    public async Task<IActionResult> Index(string? colDataType, string? scrTplCodeSys, string? keyword, int page = 1)
    {
        ViewBag.ColDataType = colDataType;
        ViewBag.ScrTplCodeSys = scrTplCodeSys;
        ViewBag.Keyword = keyword;
        ViewBag.ScreenTemplates = await svc.ListScreenTemplatesAsync(scrTplCodeSys, keyword);
        ViewBag.ColGroups = await svc.ListColGroupsAsync(scrTplCodeSys);
        var cols = await svc.SearchEtMetaColumnsAsync(colDataType, keyword, page, 10);
        ViewBag.EtMetaColumns = cols.Items;
        ViewBag.ColTotal = cols.Total;
        ViewBag.Page = cols.Page;
        ViewBag.PageSize = cols.PageSize;
        ViewBag.CtmMaps = await svc.ListCtmMapsAsync();
        ViewBag.GroupViews = await svc.ListGroupViewsAsync();
        ViewBag.ColumnViews = await svc.ListColumnViewsAsync();
        ViewBag.ColumnInGroups = await svc.ListColumnInGroupsAsync();
        return View();
    }

    [HttpPost("MdScreenMetaExt/CreateScreenTemplate"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateScreenTemplate(MdMetaScreenTemplate model)
    {
        var res = await svc.CreateScreenTemplateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MdScreenMetaExt/CreateEtMetaColumn"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEtMetaColumn(EtMetaColumn model)
    {
        var res = await svc.CreateEtMetaColumnAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
