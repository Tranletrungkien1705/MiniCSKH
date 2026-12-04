using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Màn hình MVC eTicket V20 — port 1:1 ETTicketController.cs — ET_Ticket.
/// Gồm Index (bộ lọc ET_TicketSearch + KPI), Create (tạo mới + 7 chốt kiểm),
/// Detail (chi tiết đủ cột, tin nhắn/ghim, follower, tệp đính kèm, KH, gộp/tách phiếu, tính SLA).
/// </summary>
public class EtTicketController(IEtTicketService svc, AppDbContext db) : Controller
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

    private async Task LoadLookupsAsync()
    {
        ViewBag.Agents = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();
        ViewBag.Teams = await db.Teams.OrderBy(t => t.Name).ToListAsync();
        ViewBag.Slas = await db.Slas.Where(s => s.AvailableStatus == AvailableStatuses.Active).OrderBy(s => s.Level).ToListAsync();
        ViewBag.Customers = await db.CsCustomers.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<IActionResult> Index([FromQuery] EtTicketSearchFilter filter)
    {
        await LoadLookupsAsync();
        ViewBag.Filter = filter;
        ViewBag.Summary = await svc.SummaryAsync();
        return View(await svc.SearchAsync(filter));
    }

    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        var defaultAgent = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).FirstOrDefaultAsync();
        var defaultSla = await db.Slas.Where(s => s.AvailableStatus == AvailableStatuses.Active).OrderBy(s => s.Id).FirstOrDefaultAsync();
        var m = new EtTicket
        {
            TicketStatus = EtTicketConst.STATUS_OPEN,
            TicketPriority = EtTicketConst.PRIORITY_NORMAL,
            TicketType = "SUPPORT",
            TicketSource = "AGENT",
            ReceptionChannel = "CALL",
            ContactChannel = "CALL",
            DepartmentCode = "CSKH",
            DepartmentName = "Tổng đài",
            AgentCode = defaultAgent?.Email ?? "",
            AgentName = defaultAgent?.Name ?? "",
            SLAID = defaultSla?.Id,
            TicketDeadline = DateTime.Now.AddHours(4).ToString(SkyCsService.DangThoiGian)
        };
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EtTicket model, string? followerCodes)
    {
        List<EtTicketFollower>? flws = null;
        if (!string.IsNullOrWhiteSpace(followerCodes))
        {
            flws = followerCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(c => new EtTicketFollower { AgentCode = c, FollowType = EtTicketConst.FOLLOW_AGENT }).ToList();
        }
        var res = await svc.CreateAsync(model, flws, null, null, await CurrentUserAsync());
        if (!res.Ok)
        {
            TempData["Error"] = $"[{res.ErrorCode}] {res.Message}";
            await LoadLookupsAsync();
            return View(model);
        }
        TempData["Success"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = res.Data!.TicketID });
    }

    [HttpGet("EtTicket/Detail/{id}")]
    public async Task<IActionResult> Detail(string id)
    {
        var t = await svc.GetByTicketIdAsync(id);
        if (t == null) return NotFound();
        await LoadLookupsAsync();
        ViewBag.OtherTickets = (await db.EtTickets.Where(x => x.TicketID != t.TicketID && x.TicketStatus != EtTicketConst.STATUS_CLOSED)
            .OrderByDescending(x => x.Id).Take(30).ToListAsync());
        return View(t);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string ticketId, EtTicketUpdateReq req)
    {
        var res = await svc.UpdateAsync(ticketId, req, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(string ticketId, string newStatus, string? evaluate)
    {
        var res = await svc.ChangeStatusAsync(ticketId, newStatus, evaluate, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CalcProcessTime(string ticketId, int? slaId)
    {
        var res = await svc.CalcProcessTimeAsync(ticketId, slaId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"{res.Message} (Xử lý: {res.ProcessTime} phút / SLA: {res.ResolutionTime} phút)"
            : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMessage(string ticketId, string convMessageType, string channelId, string detail, bool isIncoming = false, bool isPin = false)
    {
        var res = await svc.AddMessageAsync(ticketId, new EtTicketMessage
        {
            ConvMessageType = convMessageType,
            ChannelId = channelId,
            Detail = detail,
            IsIncoming = isIncoming,
            IsPin = isPin
        }, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePin(string ticketId, int messageId)
    {
        var res = await svc.TogglePinMessageAsync(ticketId, messageId);
        TempData[res.Ok ? "Success" : "Error"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFollower(string ticketId, string agentCode, string? followType)
    {
        var res = await svc.AddFollowerAsync(ticketId, agentCode, null, followType ?? EtTicketConst.FOLLOW_AGENT, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFollower(string ticketId, int followerId)
    {
        var res = await svc.RemoveFollowerAsync(ticketId, followerId);
        TempData[res.Ok ? "Success" : "Error"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAttachment(string ticketId, string fileName, string? filePath, string? fileType, long fileSize = 0)
    {
        var res = await svc.AddAttachFileAsync(ticketId, new EtTicketAttachFile
        {
            FileName = fileName, FilePath = filePath ?? "", FileType = fileType, FileSize = fileSize
        }, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAttachment(string ticketId, int fileId)
    {
        var res = await svc.RemoveAttachFileAsync(ticketId, fileId);
        TempData[res.Ok ? "Success" : "Error"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCustomer(string ticketId, EtTicketCustomer cust)
    {
        var res = await svc.UpdateCustomerAsync(ticketId, cust, await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Merge(string ticketId, string sourceTicketId)
    {
        var res = await svc.MergeAsync(ticketId, string.IsNullOrWhiteSpace(sourceTicketId) ? [] : [sourceTicketId], await CurrentUserAsync());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? res.Message : $"[{res.ErrorCode}] {res.Message}";
        return RedirectToAction(nameof(Detail), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Split(string ticketId, int[] messageIds, string? newTicketName)
    {
        var res = await svc.SplitAsync(ticketId, messageIds?.ToList() ?? [], newTicketName, await CurrentUserAsync());
        if (!res.Ok)
        {
            TempData["Error"] = $"[{res.ErrorCode}] {res.Message}";
            return RedirectToAction(nameof(Detail), new { id = ticketId });
        }
        TempData["Success"] = res.Message;
        return RedirectToAction(nameof(Detail), new { id = res.Data!.TicketID });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string ticketId, bool force = false)
    {
        var res = await svc.DeleteAsync(ticketId, force);
        if (!res.Ok)
        {
            TempData["Error"] = $"[{res.ErrorCode}] {res.Message}";
            return RedirectToAction(nameof(Detail), new { id = ticketId });
        }
        TempData["Success"] = res.Message;
        return RedirectToAction(nameof(Index));
    }
}
