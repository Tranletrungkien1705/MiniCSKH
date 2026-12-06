using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>Cổng tự phục vụ cho khách hàng: tra cứu KB + tự tạo phiếu đồng bộ vào hộp thư eTicket.</summary>
public class PortalController(ITicketService svc, IEtTicketService etSvc, AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Q = q;
        ViewBag.Articles = await svc.KbListAsync(q, null);
        return View();
    }

    public async Task<IActionResult> Article(int id)
    {
        var a = await svc.KbGetAsync(id, countView: true);
        return a == null ? NotFound() : View(a);
    }

    [HttpGet]
    public IActionResult NewTicket() => View(new Ticket());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> NewTicket(Ticket model)
    {
        if (string.IsNullOrWhiteSpace(model.Subject) || string.IsNullOrWhiteSpace(model.CustomerName))
        {
            TempData["Error"] = "Vui lòng nhập tiêu đề và họ tên.";
            return View(model);
        }

        model.Channel = Channel.Web;
        var id = await svc.CreateAsync(model);
        var t = await svc.GetAsync(id);

        // Đồng bộ tạo phiếu trong bảng ET_Ticket để chuyên viên thấy ngay ở hộp thư chính #/etickets
        var phone = model.CustomerPhone?.Trim();
        var email = model.CustomerEmail?.Trim();
        var cust = await db.MstCustomers.FirstOrDefaultAsync(c =>
            (!string.IsNullOrEmpty(phone) && c.Phone == phone) ||
            (!string.IsNullOrEmpty(email) && c.Email == email));

        var custCodeSys = cust?.CustomerCode ?? $"KH_PORTAL_{t?.Code ?? id.ToString()}";
        await etSvc.CreateAsync(new EtTicket
        {
            TicketID = t?.Code ?? "",
            TicketName = model.Subject.Trim(),
            TicketDetail = model.Description?.Trim(),
            TicketStatus = EtTicketConst.STATUS_NEW,
            TicketType = "SUPPORT",
            TicketPriority = "NORMAL",
            TicketSource = "WEB_PORTAL",
            ReceptionChannel = "PORTAL",
            ContactChannel = "PORTAL",
            CustomerCodeSys = custCodeSys,
            CustomerCode = cust?.CustomerCode ?? "PORTAL",
            CustomerName = model.CustomerName.Trim(),
            CustomerPhoneNo = phone,
            CustomerEmail = email,
            DepartmentCode = "CSKH",
            DepartmentName = "Phòng Tiếp nhận & Tổng đài",
            AgentCode = "ha@cskh.vn",
            AgentName = "Nguyễn Thu Hà",
            TicketDeadline = DateTime.Now.AddHours(24).ToString("yyyy-MM-dd HH:mm:ss")
        }, null, null, null, "portal@khachhang");

        return View("TicketCreated", t);
    }
}
