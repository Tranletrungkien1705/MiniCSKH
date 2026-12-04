using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Báo cáo KPI/SLA tổng hợp CSKH — port 1:1 ReportController.cs — ET_Ticket / Conversation.
/// </summary>
public class ReportController(IReportService svc, AppDbContext db) : Controller
{
    public async Task<IActionResult> Index([FromQuery] ReportFilter filter)
    {
        ViewBag.Filter = filter;
        ViewBag.Agents = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();
        ViewBag.Teams = await db.Teams.OrderBy(t => t.Name).ToListAsync();
        ViewBag.Channels = await db.ConvLookups.Where(l => l.Kind == ConvLookupKind.Channel && l.IsActive).OrderBy(l => l.Code).ToListAsync();
        return View(await svc.GetKpiSlaReportAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv([FromQuery] ReportFilter filter, string scope = "eticket")
    {
        var res = await svc.ExportCsvAsync(filter, scope);
        if (!res.Ok) return BadRequest(res.Error);
        return File(res.Bytes, "text/csv; charset=utf-8", res.FileName);
    }
}
