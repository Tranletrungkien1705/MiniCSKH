using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Giải pháp, Object-Module, License &amp; Inos OpenService — port 1:1 <c>Sys_Solution</c>, <c>Sys_ObjectInModules</c>, <c>Sys_UserLicense</c>, <c>Sys_AbilityViewCall</c>, <c>OS_Inos_*</c>.</summary>
public class SysSolutionInosOsController(ISysSolutionInosOsService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("SysSolutionInosOs"), HttpGet("SysSolutionInosOs/Index")]
    public async Task<IActionResult> Index(string? solutionCode, string? keyword, int page = 1)
    {
        ViewBag.SolutionCode = solutionCode;
        ViewBag.Keyword = keyword;
        ViewBag.Solutions = await svc.ListSolutionsAsync(solutionCode);
        ViewBag.ObjectInModules = await svc.ListObjectInModulesAsync();
        ViewBag.UserLicenses = await svc.ListUserLicensesAsync();
        ViewBag.AbilityViewCalls = await svc.ListAbilityViewCallsAsync();
        var orgs = await svc.SearchOsOrgsAsync(keyword, page, 10);
        ViewBag.OsOrgs = orgs.Items;
        ViewBag.OrgTotal = orgs.Total;
        ViewBag.Page = orgs.Page;
        ViewBag.PageSize = orgs.PageSize;
        ViewBag.OsUsers = await svc.ListOsUsersAsync();
        ViewBag.OsUserLicenses = await svc.ListOsUserLicensesAsync();
        ViewBag.OsOrgSolutions = await svc.ListOsOrgSolutionsAsync();
        return View();
    }

    [HttpPost("SysSolutionInosOs/CreateSolution"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSolution(SysSolution model)
    {
        var res = await svc.CreateSolutionAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SysSolutionInosOs/UpsertAbilityCall"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertAbilityCall(SysAbilityViewCall model)
    {
        var res = await svc.UpsertAbilityViewCallAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
