using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC License &amp; Lịch sử cấp phát — port 1:1 <c>Inos_OrgLicense</c>, <c>Inos_LicOrderStatuses</c>, <c>Inos_LicOrderTypes</c>, <c>Inos_LicenseStatuses</c>, <c>Invoice_licenseCreHist</c>.</summary>
public class InosLicenseController(IInosLicenseService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("InosLicense"), HttpGet("InosLicense/Index")]
    public async Task<IActionResult> Index(string? srcOrgId, string? licenseCode, InosLicenseStatuses? status)
    {
        ViewBag.SrcOrgId = srcOrgId;
        ViewBag.LicenseCode = licenseCode;
        ViewBag.Status = status;
        ViewBag.Licenses = await svc.SearchLicensesAsync(srcOrgId, licenseCode, status);
        ViewBag.History = await svc.ListHistoryAsync(srcOrgId);
        return View();
    }

    [HttpPost("InosLicense/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InosOrgLicense model)
    {
        var res = await svc.CreateLicenseAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InosLicense/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string licenseCode, InosLicenseUpdateReq req)
    {
        var res = await svc.UpdateLicenseAsync(licenseCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("InosLicense/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string licenseCode)
    {
        var res = await svc.DeleteLicenseAsync(licenseCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
