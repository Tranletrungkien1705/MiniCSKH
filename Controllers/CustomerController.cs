using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC Quản trị Khách hàng 360° — port 1:1 <c>CustomerController.cs</c> — <c>Mst_Customer</c>.
/// </summary>
public class CustomerController(IMstCustomerService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync()
    {
        if (Request.Cookies.TryGetValue("agent_id", out var s) && int.TryParse(s, out var id))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Id == id);
            if (ag != null) return ag.Email;
        }
        return await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "agent@cskh.vn";
    }

    [HttpGet("Customer"), HttpGet("Customer/Index")]
    public async Task<IActionResult> Index(string? customerCode, string? phone, int? status, string? q, int page = 1, int pageSize = 20)
    {
        ViewBag.CustomerCode = customerCode;
        ViewBag.Phone = phone;
        ViewBag.Status = status;
        ViewBag.Q = q;
        var res = await svc.SearchAsync(customerCode, phone, status, q, page, pageSize);
        return View(res);
    }

    [HttpGet("Customer/Details/{code}")]
    public async Task<IActionResult> Details(string code)
    {
        var view = await svc.Get360Async(code);
        if (view == null) return NotFound();
        return View(view);
    }

    [HttpPost("Customer/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCustomer model)
    {
        var res = await svc.CreateAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Customer/Update"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string customerCode, MstCustomerUpdateReq req, string? returnUrl)
    {
        var res = await svc.UpdateAsync(customerCode, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Customer/Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string customerCode)
    {
        var res = await svc.DeleteAsync(customerCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
