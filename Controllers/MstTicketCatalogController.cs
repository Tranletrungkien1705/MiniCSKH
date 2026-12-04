using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Danh mục Trạng thái / Ưu tiên / Nguồn eTicket — port 1:1 <c>Mst_TicketStatus</c>, <c>Mst_TicketPriority</c>, <c>Mst_TicketSource</c>.</summary>
public class MstTicketCatalogController(IMstTicketCatalogService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";
    }

    [HttpGet("MstTicketCatalog"), HttpGet("MstTicketCatalog/Index")]
    public async Task<IActionResult> Index(string? tab, string? code, string? name, string? flagActive, int page = 1, int pageSize = 20)
    {
        var activeTab = string.IsNullOrWhiteSpace(tab) ? "status" : tab.Trim().ToLowerInvariant();
        ViewBag.Tab = activeTab;
        ViewBag.Code = code;
        ViewBag.Name = name;
        ViewBag.FlagActive = flagActive;
        ViewBag.Page = Math.Max(1, page);
        ViewBag.PageSize = Math.Clamp(pageSize, 1, 200);

        var st = await svc.SearchStatusAsync(activeTab == "status" ? code : null, activeTab == "status" ? name : null, activeTab == "status" ? flagActive : null, activeTab == "status" ? page : 1, pageSize);
        var pr = await svc.SearchPriorityAsync(activeTab == "priority" ? code : null, activeTab == "priority" ? name : null, activeTab == "priority" ? flagActive : null, activeTab == "priority" ? page : 1, pageSize);
        var sr = await svc.SearchSourceAsync(activeTab == "source" ? code : null, activeTab == "source" ? name : null, activeTab == "source" ? flagActive : null, activeTab == "source" ? page : 1, pageSize);

        ViewBag.Statuses = st.Items; ViewBag.StatusTotal = st.Total;
        ViewBag.Priorities = pr.Items; ViewBag.PriorityTotal = pr.Total;
        ViewBag.Sources = sr.Items; ViewBag.SourceTotal = sr.Total;
        return View();
    }

    [HttpPost("MstTicketCatalog/CreateStatus"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStatus(MstTicketStatus model)
    {
        var res = await svc.CreateStatusAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "status" });
    }

    [HttpPost("MstTicketCatalog/UpdateStatus"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(string code, CatalogUpdateReq req)
    {
        var res = await svc.UpdateStatusAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "status" });
    }

    [HttpPost("MstTicketCatalog/DeleteStatus"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteStatus(string code)
    {
        var res = await svc.DeleteStatusAsync(code);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "status" });
    }

    [HttpPost("MstTicketCatalog/CreatePriority"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePriority(MstTicketPriority model)
    {
        var res = await svc.CreatePriorityAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "priority" });
    }

    [HttpPost("MstTicketCatalog/UpdatePriority"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePriority(string code, CatalogUpdateReq req)
    {
        var res = await svc.UpdatePriorityAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "priority" });
    }

    [HttpPost("MstTicketCatalog/DeletePriority"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePriority(string code)
    {
        var res = await svc.DeletePriorityAsync(code);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "priority" });
    }

    [HttpPost("MstTicketCatalog/CreateSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSource(MstTicketSource model)
    {
        var res = await svc.CreateSourceAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "source" });
    }

    [HttpPost("MstTicketCatalog/UpdateSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSource(string code, CatalogUpdateReq req)
    {
        var res = await svc.UpdateSourceAsync(code, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "source" });
    }

    [HttpPost("MstTicketCatalog/DeleteSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSource(string code)
    {
        var res = await svc.DeleteSourceAsync(code);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index), new { tab = "source" });
    }
}
