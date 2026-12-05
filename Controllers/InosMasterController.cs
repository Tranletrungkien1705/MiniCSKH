using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Tổ chức &amp; Gói Inos MasterServer — port 1:1 <c>MstSv_Inos_*</c>, <c>MstSv_Mst_Network</c>.</summary>
public class InosMasterController(IInosMasterService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("InosMaster"), HttpGet("InosMaster/Index")]
    public async Task<IActionResult> Index(string? mst, string? networkId)
    {
        ViewBag.Mst = mst;
        ViewBag.NetworkId = networkId;
        ViewBag.Invites = await svc.ListInvitesAsync(mst);
        ViewBag.OrgUsers = await svc.ListOrgUsersAsync(mst);
        ViewBag.Packages = await svc.ListPackagesAsync(mst);
        ViewBag.Users = await svc.ListUsersAsync(mst);
        ViewBag.Networks = await svc.ListNetworksAsync(networkId, mst);
        return View();
    }

    [HttpPost("InosMaster/CreateNetwork"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNetwork(MstSvMstNetwork model)
    {
        var res = await svc.CreateNetworkAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InosMaster/CreateUser"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(MstSvInosUser model)
    {
        var res = await svc.CreateUserAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InosMaster/CreateInvite"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvite(MstSvInosOrgInvite model)
    {
        var res = await svc.CreateInviteAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InosMaster/CreatePackage"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePackage(MstSvInosPackage model)
    {
        var res = await svc.CreatePackageAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InosMaster/DeleteInvite"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInvite(int id)
    {
        var res = await svc.DeleteInviteAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
