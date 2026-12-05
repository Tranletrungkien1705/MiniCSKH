using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Cột động &amp; Kiểu dữ liệu eTicket — port 1:1 <c>ET_DynamicColumns</c>, <c>ET_MetaColumnDataType</c>, <c>ET_MetaColumnOperatorType</c>, <c>ET_OptionValue</c>.</summary>
public class EtMetaColumnController(IEtMetaColumnService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("EtMetaColumn"), HttpGet("EtMetaColumn/Index")]
    public async Task<IActionResult> Index(string? ticketId, string? colCfgCode)
    {
        ViewBag.TicketId = ticketId;
        ViewBag.ColCfgCode = colCfgCode;
        ViewBag.DynamicColumns = await svc.ListDynamicColumnsAsync(ticketId, colCfgCode);
        ViewBag.DataTypes = await svc.ListDataTypesAsync();
        ViewBag.OperatorTypes = await svc.ListOperatorTypesAsync();
        ViewBag.OptionValues = await svc.ListOptionValuesAsync(colCfgCode);
        return View();
    }

    [HttpPost("EtMetaColumn/UpsertDynamic"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertDynamic(EtDynamicColumn model)
    {
        var res = await svc.UpsertDynamicColumnAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { ticketId = model.TicketID });
    }

    [HttpPost("EtMetaColumn/CreateDataType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDataType(EtMetaColumnDataType model)
    {
        var res = await svc.CreateDataTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtMetaColumn/CreateOperatorType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOperatorType(EtMetaColumnOperatorType model)
    {
        var res = await svc.CreateOperatorTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("EtMetaColumn/CreateOption"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOption(EtOptionValue model)
    {
        var res = await svc.CreateOptionValueAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { colCfgCode = model.TicketColCfgCodeSys });
    }
}
