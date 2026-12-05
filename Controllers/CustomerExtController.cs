using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Mở rộng Khách hàng — port 1:1 <c>Mst_CustomerDefaultTiket</c>, <c>Mst_CustomerUserManager</c>, <c>UserOwner_Customer*</c>, <c>Mst_CustomerZaloUserFollower</c>, <c>Mst_CustomerSourceImages</c>, <c>Mst_CustomerTypeImages</c>.</summary>
public class CustomerExtController(ICustomerExtService svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CustomerExt"), HttpGet("CustomerExt/Index")]
    public async Task<IActionResult> Index(string? customerCodeSys, string? userCode)
    {
        ViewBag.CustomerCodeSys = customerCodeSys;
        ViewBag.UserCode = userCode;
        ViewBag.DefaultTikets = await svc.ListDefaultTiketsAsync();
        ViewBag.UserManagers = await svc.ListUserManagersAsync(customerCodeSys, userCode);
        ViewBag.OwnersV10 = await svc.ListOwnersV10Async(customerCodeSys, userCode);
        ViewBag.OwnersV20 = await svc.ListOwnersV20Async(customerCodeSys, userCode);
        ViewBag.ZaloFollowers = await svc.ListZaloFollowersAsync(customerCodeSys);
        ViewBag.SourceImages = await svc.ListSourceImagesAsync();
        ViewBag.TypeImages = await svc.ListTypeImagesAsync();
        return View();
    }

    [HttpPost("CustomerExt/SaveDefaultTiket"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveDefaultTiket(MstCustomerDefaultTiket model)
    {
        var res = await svc.UpsertDefaultTiketAsync(model);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerExt/AddUserManager"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUserManager(MstCustomerUserManager model)
    {
        var res = await svc.AddUserManagerAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerExt/AddOwnerV20"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOwnerV20(UserOwnerCustomerV20 model)
    {
        var res = await svc.AddOwnerV20Async(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CustomerExt/AddZaloFollower"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddZaloFollower(MstCustomerZaloUserFollower model)
    {
        var res = await svc.AddZaloFollowerAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
