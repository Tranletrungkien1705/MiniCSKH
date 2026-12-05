using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Kênh gọi &amp; Cấu hình cột — port 1:1 <c>Mst_ChannelCall</c>, <c>Mst_ChannelType</c>, <c>Mst_ColumnConfig</c>, <c>MD_MetaColGroupSpec</c>.</summary>
public class ChannelColumnConfigController(IChannelColumnConfigService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("ChannelColumnConfig"), HttpGet("ChannelColumnConfig/Index")]
    public async Task<IActionResult> Index(string? tableName, string? colGrpCodeSys)
    {
        ViewBag.TableName = tableName;
        ViewBag.ColGrpCodeSys = colGrpCodeSys;
        ViewBag.ChannelCalls = await svc.ListChannelCallsAsync();
        ViewBag.ChannelTypes = await svc.ListChannelTypesAsync();
        ViewBag.ColumnConfigs = await svc.ListColumnConfigsAsync(tableName);
        ViewBag.MetaSpecs = await svc.ListMetaColGroupSpecsAsync(colGrpCodeSys);
        return View();
    }

    [HttpPost("ChannelColumnConfig/SaveChannelCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveChannelCall(MstChannelCallSaveReq req)
    {
        var res = await svc.UpsertChannelCallAsync(req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ChannelColumnConfig/CreateChannelType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateChannelType(MstChannelType model)
    {
        var res = await svc.CreateChannelTypeAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ChannelColumnConfig/CreateColumnConfig"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateColumnConfig(MstColumnConfig model)
    {
        var res = await svc.CreateColumnConfigAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ChannelColumnConfig/CreateMetaSpec"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMetaSpec(MdMetaColGroupSpec model)
    {
        var res = await svc.CreateMetaColGroupSpecAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("ChannelColumnConfig/DeleteMetaSpec"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMetaSpec(int id)
    {
        var res = await svc.DeleteMetaColGroupSpecAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
