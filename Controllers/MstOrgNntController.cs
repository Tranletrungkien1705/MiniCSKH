using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Tổ chức &amp; Đơn vị NNT — port 1:1 <c>Mst_Org</c>, <c>Mst_NNT</c>, <c>Mst_NNTType</c>.</summary>
public class MstOrgNntController(IMstOrgNntService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("MstOrgNnt"), HttpGet("MstOrgNnt/Index")]
    public async Task<IActionResult> Index(string? mst, string? name, string? nntType, string? flagActive, int page = 1, int pageSize = 20)
    {
        ViewBag.Mst = mst;
        ViewBag.Name = name;
        ViewBag.NntType = nntType;
        ViewBag.FlagActive = flagActive;
        ViewBag.Orgs = await svc.SearchOrgsAsync();
        ViewBag.NntTypes = await svc.ListNntTypesAsync();
        return View(await svc.SearchNntsAsync(mst, name, nntType, flagActive, page, pageSize));
    }

    [HttpPost("MstOrgNnt/CreateNnt"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNnt(MstNnt model)
    {
        var res = await svc.CreateNntAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstOrgNnt/UpdateNnt"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateNnt(string mst, MstNntUpdateReq req)
    {
        var res = await svc.UpdateNntAsync(mst, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstOrgNnt/DeleteNnt"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNnt(string mst)
    {
        var res = await svc.DeleteNntAsync(mst);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("MstOrgNnt/CreateOrg"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrg(MstOrg model)
    {
        var res = await svc.CreateOrgAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
