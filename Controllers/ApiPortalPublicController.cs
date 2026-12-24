using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// Chỉ cần 4 số cuối điện thoại để mở phiếu nên phải chặn dò số: 10 lần sai mỗi phiếu trong 15 phút.
/// shortcut: đếm trong bộ nhớ của một tiến trình, chạy nhiều máy chủ thì chuyển sang bảng chung.
/// </summary>
public sealed class PortalWrongVerifyLimit : IDisposable
{
    public PartitionedRateLimiter<string> Tries { get; } = PartitionedRateLimiter.Create<string, string>(ticketId =>
        RateLimitPartition.GetFixedWindowLimiter(ticketId, _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(15) }));
    public void Dispose() => Tries.Dispose();
}

/// <summary>
/// API công khai cho Cổng Tự phục vụ Khách hàng (React SPA /portal, /portal/new-ticket, /portal/track)
/// và Trang Khảo sát hài lòng CSAT/NPS (/survey/:token).
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
public class ApiPortalPublicController(
    AppDbContext db,
    IEtTicketService etSvc,
    IEtTicketStateMachine stateMachine,
    ISlaEscalationEngine slaEngine,
    ISurveyAnalyticsService surveySvc,
    PortalWrongVerifyLimit wrongVerify) : ControllerBase
{
    /// <summary>Khách chỉ đọc bài đã xuất bản và không bị đặt phạm vi nội bộ/đối tác.</summary>
    private IQueryable<KbPost> PublicPosts() => db.KbPosts.Where(p => p.IsPublished
        && !db.KbCategories.Any(c => c.CategoryCode == p.CategoryCode && c.CateShareType != null && c.CateShareType != "PUBLIC")
        && (!db.KbPostShareTypes.Any(s => s.PostCode == p.PostId && s.FlagActive == "1" && s.CateShareType != "PUBLIC")
            || db.KbPostShareTypes.Any(s => s.PostCode == p.PostId && s.FlagActive == "1" && s.CateShareType == "PUBLIC")));

    private static object PublicPost(KbPost p) => new { p.PostId, p.Title, p.Summary, p.Content, p.CategoryCode, p.ViewCount, p.CreatedDate, p.ModifiedDate };

    // ── Public Portal KB ─────────────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("portal/kb")]
    public async Task<IActionResult> PortalKb([FromQuery] string? q, [FromQuery] string? category)
    {
        var query = PublicPosts().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim();
            query = query.Where(p => p.CategoryCode == cat);
        }
        var list = await query.OrderByDescending(p => p.ViewCount).ThenByDescending(p => p.Id).AsNoTracking().ToListAsync();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim().ToLowerInvariant();
            list = list.Where(p =>
                p.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (p.Summary ?? "").Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                p.Content.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return Ok(new { items = list.Select(PublicPost), total = list.Count });
    }

    [AllowAnonymous]
    [HttpGet("portal/kb/{postId}")]
    public async Task<IActionResult> PortalKbDetail(string postId)
    {
        var p = await PublicPosts().FirstOrDefaultAsync(x => x.PostId == postId.Trim());
        if (p == null) return NotFound(new { error = "Không tìm thấy bài viết hướng dẫn." });
        p.ViewCount++;
        await db.SaveChangesAsync();
        return Ok(PublicPost(p));
    }

    // ── Public Portal New Ticket ─────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpPost("portal/tickets")]
    public async Task<IActionResult> PortalCreateTicket([FromBody] PortalCreateTicketReq? req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.CustomerName) || string.IsNullOrWhiteSpace(req.Subject))
            return BadRequest(new { ok = false, error = "Vui lòng nhập đầy đủ họ tên và tiêu đề yêu cầu." });

        var phone = req.CustomerPhone?.Trim();
        var email = req.CustomerEmail?.Trim();
        var cust = await db.MstCustomers.FirstOrDefaultAsync(c =>
            (!string.IsNullOrEmpty(phone) && c.Phone == phone) ||
            (!string.IsNullOrEmpty(email) && c.Email == email));

        var ticketType = string.IsNullOrWhiteSpace(req.TicketType) ? "SUPPORT" : req.TicketType.Trim().ToUpperInvariant();
        var priority = string.IsNullOrWhiteSpace(req.Priority) ? EtTicketConst.PRIORITY_NORMAL : req.Priority.Trim().ToUpperInvariant();
        if (!EtTicketConst.ValidPriorities.Contains(priority)) priority = EtTicketConst.PRIORITY_NORMAL;

        var deptCode = ticketType is "INCIDENT" or "WARRANTY" ? "TECH" : "CSKH";
        var allocRule = await db.MstEstablishAllocateETickets.AsNoTracking()
            .FirstOrDefaultAsync(r => r.FlagActive && r.DepartmentCode == deptCode)
            ?? await db.MstEstablishAllocateETickets.AsNoTracking().FirstOrDefaultAsync(r => r.FlagActive);
        if (allocRule != null && !string.IsNullOrWhiteSpace(allocRule.DepartmentCode))
            deptCode = allocRule.DepartmentCode;

        string? agentCode = allocRule?.FlagAssignAgent == true ? allocRule.AgentCode : null;
        if (string.IsNullOrWhiteSpace(agentCode))
        {
            var pool = await db.SysUserAutoAssignTickets.AsNoTracking()
                .Where(u => u.DepartmentCode == deptCode)
                .Select(u => u.UserCode)
                .ToListAsync();
            if (pool.Count > 0)
            {
                agentCode = await db.EtTickets.AsNoTracking()
                    .Where(t => pool.Contains(t.AgentCode) && t.TicketStatus != EtTicketConst.STATUS_CLOSED && t.TicketStatus != EtTicketConst.STATUS_SOLVED)
                    .GroupBy(t => t.AgentCode)
                    .OrderBy(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefaultAsync() ?? pool[0];
            }
        }
        var agent = !string.IsNullOrWhiteSpace(agentCode)
            ? await db.Agents.AsNoTracking().FirstOrDefaultAsync(a => a.Email == agentCode && a.IsActive)
            : await db.Agents.AsNoTracking().Where(a => a.IsActive && a.DepartmentCode == deptCode).OrderBy(a => a.Id).FirstOrDefaultAsync()
              ?? await db.Agents.AsNoTracking().Where(a => a.IsActive).OrderBy(a => a.Id).FirstOrDefaultAsync();

        var sla = await db.MstSlas.AsNoTracking().Where(s => s.SLAStatus == "1").OrderBy(s => s.Id).FirstOrDefaultAsync();
        var resMinutes = sla?.ResolutionTime > 0 ? sla.ResolutionTime : 480;
        var workDays = sla != null
            ? await db.MstSlaWorkingDays.AsNoTracking().Where(w => w.SLAID == sla.SLAID).ToListAsync()
            : [];
        var holidays = await db.MstSlaHolidays.AsNoTracking().Where(h => h.FlagActive == "1").ToListAsync();
        var deadline = slaEngine.AddBusinessMinutes(DateTime.Now, resMinutes, workDays, holidays);

        var custCodeSys = cust?.CustomerCode ?? $"KH_PORTAL_{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var entity = new EtTicket
        {
            TicketName = req.Subject.Trim(),
            TicketDetail = req.Description?.Trim(),
            TicketStatus = EtTicketConst.STATUS_NEW,
            TicketType = ticketType,
            TicketPriority = priority,
            TicketSource = "WEB_PORTAL",
            ReceptionChannel = "PORTAL",
            ContactChannel = "PORTAL",
            CustomerCodeSys = custCodeSys,
            CustomerCode = cust?.CustomerCode ?? "PORTAL",
            CustomerName = req.CustomerName.Trim(),
            CustomerPhoneNo = phone,
            CustomerEmail = email,
            TicketPhoneNo = phone,
            DepartmentCode = deptCode,
            DepartmentName = deptCode == "TECH" ? "Phòng Kỹ thuật" : "Phòng Tiếp nhận & Tổng đài",
            AgentCode = agent?.Email ?? "ha@cskh.vn",
            AgentName = agent?.Name ?? "Nguyễn Thu Hà",
            SLAID = int.TryParse(sla?.SLAID, out var sid) ? sid : 1,
            SLALevel = sla?.SLALevel ?? "B",
            ResolutionTime = resMinutes,
            TicketDeadline = deadline.ToString(SkyCsService.DangThoiGian),
            FirstResponseDueUtc = DateTime.UtcNow.AddMinutes(sla?.FirstResTime > 0 ? sla.FirstResTime : 120).ToString("yyyy-MM-dd HH:mm:ss"),
            ResolutionDueUtc = deadline.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")
        };

        var res = await etSvc.CreateAsync(entity, null, null, new EtTicketCustomer
        {
            CustomerCodeSys = custCodeSys,
            CustomerCode = cust?.CustomerCode,
            CustomerName = req.CustomerName.Trim(),
            CustomerPhoneNo = phone,
            CustomerEmail = email
        }, $"PORTAL:{req.CustomerName.Trim()}");

        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { ok = false, error = res.Message });

        return Ok(new
        {
            ok = true,
            ticketID = res.Data!.TicketID,
            ticketStatus = res.Data.TicketStatus,
            ticketDeadline = res.Data.TicketDeadline,
            departmentName = res.Data.DepartmentName,
            agentName = res.Data.AgentName
        });
    }

    /// <summary>Mã phiếu đoán được theo ngày và số thứ tự, nên mọi thao tác công khai trên phiếu phải kèm SĐT/Email của chủ phiếu.</summary>
    private static bool IsTicketOwner(EtTicket t, string? verifyPhoneOrEmail)
    {
        var verify = (verifyPhoneOrEmail ?? "").Trim();
        if (verify.Length < 4) return false;
        var phone = (t.CustomerPhoneNo ?? t.TicketPhoneNo ?? "").Trim();
        var email = (t.CustomerEmail ?? "").Trim();
        return (phone.Length > 0 && phone.EndsWith(verify, StringComparison.OrdinalIgnoreCase))
            || (email.Length > 0 && email.Equals(verify, StringComparison.OrdinalIgnoreCase));
    }

    private ObjectResult? DenyUnlessOwner(EtTicket t, string? verifyPhoneOrEmail)
    {
        using var quota = wrongVerify.Tries.AttemptAcquire(t.TicketID, 0);
        if (!quota.IsAcquired)
            return StatusCode(429, new { ok = false, error = "Phiếu này bị nhập sai thông tin xác thực quá nhiều lần. Vui lòng thử lại sau 15 phút." });
        if (IsTicketOwner(t, verifyPhoneOrEmail)) return null;
        wrongVerify.Tries.AttemptAcquire(t.TicketID).Dispose();
        return StatusCode(403, new { ok = false, error = "Thông tin SĐT hoặc Email xác thực chưa khớp với phiếu." });
    }

    // ── Public Portal Track / Customer Reply / Confirm Closed ────────────────────────
    [AllowAnonymous]
    [HttpPost("portal/tickets/track")]
    public async Task<IActionResult> PortalTrackTicket([FromBody] PortalTrackReq? req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.TicketID) || string.IsNullOrWhiteSpace(req.VerifyPhoneOrEmail))
            return BadRequest(new { ok = false, error = "Vui lòng nhập Mã phiếu (TicketID) và SĐT/Email xác thực." });

        var tid = req.TicketID.Trim();
        var verify = req.VerifyPhoneOrEmail;
        var t = await etSvc.GetByTicketIdAsync(tid);
        if (t == null) return NotFound(new { ok = false, error = $"Không tìm thấy phiếu '{tid}'." });

        if (DenyUnlessOwner(t, verify) is { } denied) return denied;

        var publicMessages = t.Messages
            .Where(m => m.ConvMessageType != EtTicketConst.MSG_NOTE)
            .Select(m => new { m.Id, m.ConvMessageType, m.AgentName, m.Detail, m.IsIncoming, m.CreateDTimeUTC })
            .ToList();

        return Ok(new
        {
            ok = true,
            ticket = new
            {
                t.TicketID,
                t.TicketName,
                t.TicketDetail,
                t.TicketStatus,
                t.TicketPriority,
                t.TicketType,
                t.CustomerName,
                t.DepartmentName,
                t.AgentName,
                t.TicketDeadline,
                t.CreateDTimeUTC,
                t.ResolutionCode,
                t.SurveyToken
            },
            messages = publicMessages
        });
    }

    [AllowAnonymous]
    [HttpPost("portal/tickets/{ticketId}/reply")]
    public async Task<IActionResult> PortalCustomerReply(string ticketId, [FromBody] PortalReplyReq? req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Message))
            return BadRequest(new { ok = false, error = "Vui lòng nhập nội dung phản hồi." });

        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null) return NotFound(new { ok = false, error = $"Không tìm thấy phiếu '{ticketId}'." });

        if (DenyUnlessOwner(t, req.VerifyPhoneOrEmail) is { } denied) return denied;

        await etSvc.AddMessageAsync(t.TicketID, new EtTicketMessage
        {
            ConvMessageType = EtTicketConst.MSG_CHAT,
            ChannelId = "PORTAL",
            Detail = req.Message.Trim(),
            IsIncoming = true,
            ObjectSenderId = t.CustomerName ?? "Khách hàng"
        }, t.CustomerName ?? "Khách hàng");

        if (t.IsPausedSla)
        {
            await stateMachine.TransitionAsync(t.TicketID, new EtTicketTransitionReq(
                EtTicketConst.STATUS_PROCESSING, Reason: "Khách hàng phản hồi qua Cổng Hỗ trợ"), "PORTAL_CUSTOMER");
        }

        return Ok(new { ok = true, message = "Đã gửi phản hồi tới chuyên viên xử lý." });
    }

    [AllowAnonymous]
    [HttpPost("portal/tickets/{ticketId}/confirm-closed")]
    public async Task<IActionResult> PortalConfirmClosed(string ticketId, [FromBody] PortalConfirmReq? req)
    {
        var t = await db.EtTickets.AsNoTracking().FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null) return NotFound(new { ok = false, error = $"Không tìm thấy phiếu '{ticketId}'." });
        if (DenyUnlessOwner(t, req?.VerifyPhoneOrEmail) is { } denied) return denied;

        var res = await stateMachine.TransitionAsync(ticketId.Trim(), new EtTicketTransitionReq(
            EtTicketConst.STATUS_CLOSED, Reason: "Khách hàng xác nhận đã giải quyết xong trên Portal"), "PORTAL_CUSTOMER");
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, error = res.Message });
    }

    // ── Public Survey (/survey/:token) ───────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("public/surveys/{token}")]
    public async Task<IActionResult> GetPublicSurvey(string token, CancellationToken ct)
    {
        var sv = await surveySvc.GetPublicSurveyAsync(token, ct);
        return sv == null ? NotFound(new { ok = false, error = "Không tìm thấy liên kết khảo sát." }) : Ok(sv);
    }

    [AllowAnonymous]
    [HttpPost("public/surveys/{token}")]
    public async Task<IActionResult> SubmitPublicSurvey(string token, [FromBody] PublicSurveySubmitReq? req, CancellationToken ct)
    {
        if (req == null) return BadRequest(new { ok = false, error = "Dữ liệu đánh giá rỗng." });
        var res = await surveySvc.SubmitPublicSurveyAsync(token, req, ct);
        return res.Ok
            ? Ok(new { ok = true, survey = res.Survey, recoveryTicketID = res.RecoveryTicketID })
            : StatusCode(res.HttpStatus, new { ok = false, error = res.Error, survey = res.Survey });
    }

    // ── SLA Evaluation, Holidays & Resolution Codes ──────────────────────────────────
    [HttpPost("sla/evaluate")]
    public async Task<IActionResult> EvaluateSla(CancellationToken ct)
        => Ok(await slaEngine.EvaluateAllOpenTicketsAsync(null, ct));

    [HttpGet("sla/holidays")]
    public async Task<IActionResult> ListHolidays(CancellationToken ct)
        => Ok(new { items = await db.MstSlaHolidays.AsNoTracking().OrderBy(h => h.HolidayDate).ToListAsync(ct) });

    [HttpPost("sla/holidays")]
    public async Task<IActionResult> CreateHoliday([FromBody] MstSlaHoliday req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.HolidayDate) || string.IsNullOrWhiteSpace(req.HolidayName))
            return BadRequest(new { error = "Cần ngày nghỉ (yyyy-MM-dd) và tên ngày lễ." });
        db.MstSlaHolidays.Add(new MstSlaHoliday
        {
            HolidayDate = req.HolidayDate.Trim(),
            HolidayName = req.HolidayName.Trim(),
            IsRecurringYearly = req.IsRecurringYearly,
            FlagActive = "1"
        });
        await db.SaveChangesAsync(ct);
        return Ok(new { ok = true });
    }

    [HttpGet("sla/resolution-codes")]
    public async Task<IActionResult> ListResolutionCodes(CancellationToken ct)
        => Ok(new { items = await db.MstTicketResolutionCodes.AsNoTracking().Where(r => r.FlagActive == "1").OrderBy(r => r.Id).ToListAsync(ct) });

    public record PortalCreateTicketReq(string CustomerName, string Subject, string? Description, string? CustomerPhone, string? CustomerEmail, string? TicketType, string? Priority);
    public record PortalTrackReq(string TicketID, string VerifyPhoneOrEmail);
    public record PortalReplyReq(string Message, string? VerifyPhoneOrEmail = null);
    public record PortalConfirmReq(string? VerifyPhoneOrEmail);
}
