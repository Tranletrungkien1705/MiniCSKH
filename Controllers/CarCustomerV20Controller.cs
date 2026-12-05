using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Màn hình MVC Xe &amp; Khách hàng V20 — port 1:1 <c>Car_Car</c>, <c>Mst_CustomerV20</c>, <c>Customer_InCustomerV20</c>.</summary>
public class CarCustomerV20Controller(ICarCustomerV20Service svc, AppDbContext db) : Controller
{
    private async Task<string> CurrentUserAsync() =>
        await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).Select(a => a.Email).FirstOrDefaultAsync() ?? "admin@cskh.vn";

    [HttpGet("CarCustomerV20"), HttpGet("CarCustomerV20/Index")]
    public async Task<IActionResult> Index(string? keyword, string? customerType, string? plateNo, int page = 1, int pageSize = 20)
    {
        ViewBag.Keyword = keyword;
        ViewBag.CustomerType = customerType;
        ViewBag.PlateNo = plateNo;
        ViewBag.Cars = await svc.SearchCarsAsync(plateNo: plateNo, page: 1, pageSize: 50);
        ViewBag.Links = await svc.ListLinksAsync();
        return View(await svc.SearchCustomersV20Async(keyword: keyword, customerType: customerType, page: page, pageSize: pageSize));
    }

    [HttpPost("CarCustomerV20/CreateCar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCar(CarCar model)
    {
        var res = await svc.CreateCarAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CarCustomerV20/DeleteCar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCar(string plateNoSys)
    {
        var res = await svc.DeleteCarAsync(plateNoSys);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CarCustomerV20/CreateCustomerV20"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCustomerV20(MstCustomerV20 model)
    {
        var res = await svc.CreateCustomerV20Async(model, null, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CarCustomerV20/DeleteCustomerV20"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCustomerV20(string customerCodeSys)
    {
        var res = await svc.DeleteCustomerV20Async(customerCodeSys);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("CarCustomerV20/AddLink"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLink(CustomerInCustomerV20 model)
    {
        var res = await svc.AddLinkAsync(model, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Index));
    }
}
