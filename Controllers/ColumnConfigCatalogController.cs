using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Cấu hình cột Chiến dịch/Ticket, Nhóm cột, Kênh liên hệ &amp; Mức hài lòng — port 1:1 <c>Mst_CampaignColumnConfig</c>, <c>Mst_TicketColumnConfig</c>, <c>Mst_ColumnConfigGroup</c>, <c>Mst_ContactChannel</c>, <c>Mst_SatisfactionRating</c>.</summary>
public class ColumnConfigCatalogController(IColumnConfigCatalogService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("ColumnConfigCatalog"), HttpGet("ColumnConfigCatalog/Index")]
    public async Task<IActionResult> Index(string? code, string? keyword, int page = 1)
    {
        ViewBag.Code = code;
        ViewBag.Keyword = keyword;
        var camp = await svc.SearchCampaignColsAsync(code, keyword, page, 10);
        ViewBag.CampaignCols = camp.Items;
        ViewBag.CampaignTotal = camp.Total;
        ViewBag.Page = camp.Page;
        ViewBag.PageSize = camp.PageSize;
        ViewBag.TicketCols = await svc.ListTicketColsAsync(code, keyword);
        ViewBag.ColGroups = await svc.ListColGroupsAsync();
        ViewBag.ContactChannels = await svc.ListContactChannelsAsync();
        ViewBag.Ratings = await svc.ListSatisfactionRatingsAsync();
        return View();
    }

    [HttpPost("ColumnConfigCatalog/CreateCampaignCol"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCampaignCol(MstCampaignColumnConfig model)
    {
        var res = await svc.CreateCampaignColAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ColumnConfigCatalog/CreateRating"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRating(MstSatisfactionRating model)
    {
        var res = await svc.CreateSatisfactionRatingAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
