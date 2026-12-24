using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON cho SPA React (agent). DTO phẳng. Dashboard cache Redis 15s theo tenant (X-Cache).
/// CSKH đa kênh: eTicket (New→InProgress→WaitingCustomer→Resolved→Closed), gán agent, comment, SLA; call center; KB. Portal SPA /portal.
/// </summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
public class ApiV1Controller(ITicketService svc, ICache cache, ITenantContext tenant, AppDbContext db, IConfiguration cfg) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var key = $"cskh:dash:{tenant.OrgId}";
        var hit = await cache.GetAsync<DashDto>(key);
        if (hit != null) { Response.Headers["X-Cache"] = "HIT"; return Ok(hit); }
        var d = await svc.DashboardAsync();
        var dto = new DashDto(d.Open, d.Overdue, d.UnassignedOpen, d.ResolvedToday,
            d.ByStatus.Select(kv => new StatusCountDto((int)kv.Key, kv.Value)).ToList(),
            d.ByAgent.Select(x => new AgentCountDto(x.Agent, x.Open)).ToList());
        await cache.SetAsync(key, dto, TimeSpan.FromSeconds(15));
        Response.Headers["X-Cache"] = "MISS";
        return Ok(dto);
    }

    [HttpGet("agents")]
    public async Task<IActionResult> Agents() => Ok((await svc.AgentsAsync()).Select(a => new { a.Id, a.Name }));

    [HttpGet("categories")]
    public async Task<IActionResult> Categories() => Ok((await svc.CategoriesAsync()).Select(c => new { c.Id, c.Name }));

    [HttpGet("tickets")]
    public async Task<IActionResult> Tickets([FromQuery] TicketStatus? status, [FromQuery] int? agentId, [FromQuery] TicketPriority? priority, [FromQuery] string? q)
        => Ok((await svc.ListAsync(status, agentId, priority, q)).Select(ToListDto));

    [HttpGet("tickets/{id:int}")]
    public async Task<IActionResult> Ticket(int id)
    {
        var t = await svc.GetAsync(id);
        if (t == null) return NotFound(new { error = "Không tìm thấy ticket." });
        return Ok(new
        {
            t.Id, t.Code, t.Subject, t.Description, t.CustomerName, t.CustomerPhone, t.CustomerEmail,
            channel = (int)t.Channel, channelText = t.Channel.ToString(), priority = (int)t.Priority, status = (int)t.Status,
            category = t.Category?.Name, agent = t.AssignedAgent?.Name, agentId = t.AssignedAgentId,
            t.CreatedAt, t.DueAt, t.ResolvedAt, overdue = t.IsOverdue, isOpen = t.IsOpen,
            comments = t.Comments.OrderBy(c => c.Id).Select(c => new { c.Author, c.Body, c.IsInternal, c.CreatedAt })
        });
    }

    [HttpPost("tickets")]
    public async Task<IActionResult> Create([FromBody] TicketReq r)
    {
        if (string.IsNullOrWhiteSpace(r.Subject) || string.IsNullOrWhiteSpace(r.CustomerName))
            return BadRequest(new { error = "Cần tiêu đề và tên khách." });
        var id = await svc.CreateAsync(new Ticket
        {
            Subject = r.Subject.Trim(), Description = r.Description, CustomerName = r.CustomerName.Trim(), CustomerPhone = r.CustomerPhone, CustomerEmail = r.CustomerEmail,
            Channel = (Channel)r.Channel, Priority = (TicketPriority)r.Priority, CategoryId = r.CategoryId
        });
        return Ok(new { id });
    }

    [HttpPost("tickets/{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] StatusReq r)
    {
        if (!Enum.IsDefined((TicketStatus)r.Status)) return BadRequest(new { error = "Trạng thái không hợp lệ." });
        if (!await db.Tickets.AnyAsync(t => t.Id == id)) return NotFound(new { error = "Không tìm thấy ticket." });
        await svc.ChangeStatusAsync(id, (TicketStatus)r.Status);
        return Ok(new { ok = true });
    }

    [HttpPost("tickets/{id:int}/priority")]
    public async Task<IActionResult> ChangePriority(int id, [FromBody] PriorityReq r)
    {
        if (!Enum.IsDefined((TicketPriority)r.Priority)) return BadRequest(new { error = "Mức ưu tiên không hợp lệ." });
        if (!await db.Tickets.AnyAsync(t => t.Id == id)) return NotFound(new { error = "Không tìm thấy ticket." });
        await svc.ChangePriorityAsync(id, (TicketPriority)r.Priority);
        return Ok(new { ok = true });
    }

    [HttpPost("tickets/{id:int}/assign")]
    public async Task<IActionResult> Assign(int id, [FromBody] AssignReq r)
    {
        if (!await db.Tickets.AnyAsync(t => t.Id == id)) return NotFound(new { error = "Không tìm thấy ticket." });
        if (r.AgentId is { } aid && !await db.Agents.AnyAsync(a => a.Id == aid)) return BadRequest(new { error = "Không tìm thấy nhân viên." });
        await svc.AssignAsync(id, r.AgentId);
        return Ok(new { ok = true });
    }

    [HttpPost("tickets/{id:int}/comments")]
    public async Task<IActionResult> Comment(int id, [FromBody] CommentReq r)
    {
        if (string.IsNullOrWhiteSpace(r.Body)) return BadRequest(new { error = "Cần nội dung trao đổi." });
        if (!await db.Tickets.AnyAsync(t => t.Id == id)) return NotFound(new { error = "Không tìm thấy ticket." });
        await svc.AddCommentAsync(id, r.Author ?? "Agent", r.Body ?? "", r.IsInternal);
        return Ok(new { ok = true });
    }

    [HttpGet("kb")]
    public async Task<IActionResult> Kb([FromQuery] string? q, [FromQuery] string? category)
        => Ok((await svc.KbListAsync(q, category)).Select(a => new { a.Id, a.Title, a.Category, a.Views }));

    [HttpGet("kb/{id:int}")]
    public async Task<IActionResult> KbArticle(int id)
    {
        var a = await svc.KbGetAsync(id, true);
        return a == null ? NotFound(new { error = "Không tìm thấy bài viết." }) : Ok(new { a.Id, a.Title, a.Category, a.Body, a.Views });
    }

    [HttpGet("calls")]
    public async Task<IActionResult> Calls([FromQuery] CallDirection? dir, [FromQuery] CallOutcome? outcome, [FromQuery] string? q)
        => Ok((await svc.CallsAsync(dir, outcome, q)).Select(c => new { c.Id, dir = (int)c.Direction, dirText = c.Direction.ToString(), outcome = (int)c.Outcome, outcomeText = c.Outcome.ToString(), c.PhoneNumber, c.CustomerName, c.DurationSeconds, c.Note, c.StartedAt }));

    [HttpGet("call-stats")]
    public async Task<IActionResult> CallStats()
    {
        var (todayTotal, missed, avgSeconds) = await svc.CallStatsAsync();
        return Ok(new { todayTotal, missed, avgSeconds });
    }

    [HttpPost("calls")]
    public async Task<IActionResult> LogCall([FromBody] CallReq r)
    {
        var id = await svc.LogCallAsync(new CallLog { Direction = (CallDirection)r.Direction, Outcome = (CallOutcome)r.Outcome, PhoneNumber = r.PhoneNumber ?? "", CustomerName = r.CustomerName ?? "", DurationSeconds = r.DurationSeconds, Note = r.Note });
        return Ok(new { id });
    }

    // ── Khảo sát hài lòng (CSAT) ──
    [HttpGet("surveys")]
    public async Task<IActionResult> Surveys()
        => Ok((await svc.SurveysAsync()).Select(s => new { s.Id, s.Code, s.TicketId, s.CustomerName, s.CustomerPhone, s.Score, s.Comment, s.CreatedAt, s.RespondedAt, responded = s.Responded }));

    [HttpGet("csat")]
    public async Task<IActionResult> Csat()
    { var (sent, responded, avg) = await svc.CsatAsync(); return Ok(new { sent, responded, avgScore = avg }); }

    /// <summary>Công khai: khách mở link khảo sát theo mã.</summary>
    [HttpGet("survey/{code}")]
    public async Task<IActionResult> GetSurvey(string code)
    {
        var s = await svc.GetSurveyByCodeAsync(code);
        return s == null ? NotFound(new { found = false }) : Ok(new { found = true, s.Code, s.TicketId, s.CustomerName, s.Score, responded = s.Responded });
    }

    /// <summary>Công khai: khách gửi đánh giá (1-5 sao).</summary>
    [HttpPost("survey/{code}/submit")]
    public async Task<IActionResult> SubmitSurvey(string code, [FromBody] SurveySubmitReq r)
    {
        var (ok, msg) = await svc.SubmitSurveyAsync(code, r.Score, r.Comment);
        await cache.RemoveByPrefixAsync("cskh:");
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok, error = msg });
    }

    // ── Chiến dịch outbound (HCC Campaign) ──
    [HttpGet("campaigns")]
    public async Task<IActionResult> Campaigns()
        => Ok((await svc.CampaignsAsync()).Select(c => new { c.Id, c.Name, channel = (int)c.Channel, c.Message, status = (int)c.Status, c.CreatedAt, total = c.Total, reached = c.Reached }));

    [HttpPost("campaigns")]
    public async Task<IActionResult> CreateCampaign([FromBody] CampaignReq r)
    {
        if (string.IsNullOrWhiteSpace(r.Name)) return BadRequest(new { error = "Cần tên chiến dịch." });
        var targets = (r.Targets ?? []).Where(t => !string.IsNullOrWhiteSpace(t.Phone))
            .Select(t => new CampaignTarget { Phone = t.Phone!.Trim(), Name = t.Name }).ToList();
        var id = await svc.CreateCampaignAsync(new Campaign { Name = r.Name.Trim(), Channel = (Channel)r.Channel, Message = r.Message }, targets);
        return Ok(new { id });
    }

    [HttpPost("campaigns/{id:int}/run")]
    public async Task<IActionResult> RunCampaign(int id)
    {
        var (ok, msg) = await svc.RunCampaignAsync(id);
        await cache.RemoveByPrefixAsync("cskh:");
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok, error = msg });
    }

    /// <summary>CTI: cuộc gọi ĐẾN → screen-pop lịch sử KH + tự tạo/nối ticket + ghi call.</summary>
    [HttpPost("calls/inbound")]
    [HttpPost("cti/inbound-call")]
    public async Task<IActionResult> InboundCall([FromBody] InboundReq? r)
    {
        if (r == null || string.IsNullOrWhiteSpace(r.Phone)) return BadRequest(new { error = "Cần số điện thoại." });
        var res = await svc.HandleInboundCallAsync(r.Phone, r.Name, r.AgentId);
        await cache.RemoveByPrefixAsync("cskh:");
        return Ok(res);
    }

    [HttpPost("import/tickets")]
    public async Task<IActionResult> ImportTickets([FromBody] List<ImportTicketDto> rows)
    {
        if (rows == null || rows.Count == 0) return BadRequest(new { error = "Không có dữ liệu import." });
        int added = 0, skipped = 0;
        var orgId = tenant.OrgId;
        var existCodes = db.Tickets.Where(t => t.OrgId == orgId).Select(t => t.Code).ToHashSet();
        foreach (var row in rows)
        {
            var code = row.Code?.Trim() ?? ("SKY-" + Guid.NewGuid().ToString("N")[..8].ToUpper());
            if (existCodes.Contains(code)) { skipped++; continue; }
            db.Tickets.Add(new Ticket
            {
                OrgId = orgId, Code = code,
                Subject = row.Subject?.Trim() ?? "(không tiêu đề)",
                Description = row.Description,
                CustomerName = row.CustomerName?.Trim() ?? "Khách hàng",
                CustomerPhone = row.CustomerPhone,
                Status = (TicketStatus)Math.Clamp(row.Status, 0, 5),
                Priority = (TicketPriority)Math.Clamp(row.Priority, 0, 3),
                Channel = (Channel)Math.Clamp(row.Channel, 0, 4),
                CreatedAt = row.CreatedAt ?? DateTime.Now
            });
            existCodes.Add(code);
            added++;
        }
        await db.SaveChangesAsync();
        return Ok(new { added, skipped, total = added + skipped });
    }

    /// <summary>Sinh access-token StringeeX cho Web SDK gọi VoIP thật trong trình duyệt.</summary>
    [HttpGet("calls/voip-token")]
    public IActionResult VoipToken(string? userId)
    {
        var sid = cfg["STRINGEE_SID"]; var key = cfg["STRINGEE_KEY"]; var secret = cfg["STRINGEE_SECRET"];
        if (string.IsNullOrWhiteSpace(sid) || string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(secret))
            return StatusCode(503, new { error = "Chưa cấu hình StringeeX (thiếu ENV STRINGEE_SID/STRINGEE_KEY/STRINGEE_SECRET). Đăng ký tài khoản tại stringee.com rồi set ENV để bật gọi VoIP thật." });

        var uid = string.IsNullOrWhiteSpace(userId) ? "agent-" + (User.Identity?.Name ?? "demo") : userId;
        var now = DateTimeOffset.UtcNow;
        var header = new { typ = "JWT", alg = "HS256", cty = "stringee-api;v=1" };
        var payload = new { jti = $"{key}-{now.ToUnixTimeSeconds()}", iss = key, exp = now.AddHours(1).ToUnixTimeSeconds(), userId = uid };
        string B64Url(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var h = B64Url(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(header)));
        var p = B64Url(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload)));
        var toSign = $"{h}.{p}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var sig = B64Url(hmac.ComputeHash(Encoding.UTF8.GetBytes(toSign)));
        return Ok(new { token = $"{toSign}.{sig}", projectId = sid, userId = uid, expiresAt = payload.exp });
    }

    private static object ToListDto(Ticket t) => new
    {
        t.Id, t.Code, t.Subject, t.CustomerName, channel = t.Channel.ToString(), priority = (int)t.Priority, status = (int)t.Status,
        category = t.Category?.Name, agent = t.AssignedAgent?.Name, t.CreatedAt, t.DueAt, overdue = t.IsOverdue
    };
}

public record DashDto(int Open, int Overdue, int UnassignedOpen, int ResolvedToday, List<StatusCountDto> ByStatus, List<AgentCountDto> ByAgent);
public record StatusCountDto(int Status, int Count);
public record AgentCountDto(string Agent, int Open);

public class TicketReq { public string Subject { get; set; } = ""; public string? Description { get; set; } public string CustomerName { get; set; } = ""; public string? CustomerPhone { get; set; } public string? CustomerEmail { get; set; } public int Channel { get; set; } public int Priority { get; set; } public int? CategoryId { get; set; } }
public class StatusReq { public int Status { get; set; } }
public class PriorityReq { public int Priority { get; set; } }
public class AssignReq { public int? AgentId { get; set; } }
public class CommentReq { public string? Author { get; set; } public string? Body { get; set; } public bool IsInternal { get; set; } }
public class CallReq { public int Direction { get; set; } public int Outcome { get; set; } public string? PhoneNumber { get; set; } public string? CustomerName { get; set; } public int DurationSeconds { get; set; } public string? Note { get; set; } }
public class InboundReq { public string Phone { get; set; } = ""; public string? Name { get; set; } public int? AgentId { get; set; } }
public class SurveySubmitReq { public int Score { get; set; } public string? Comment { get; set; } }
public class CampaignReq { public string Name { get; set; } = ""; public int Channel { get; set; } = 3; public string? Message { get; set; } public List<CampaignTargetReq>? Targets { get; set; } }
public class CampaignTargetReq { public string? Phone { get; set; } public string? Name { get; set; } }
public class ImportTicketDto { public string? Code { get; set; } public string? Subject { get; set; } public string? Description { get; set; } public string? CustomerName { get; set; } public string? CustomerPhone { get; set; } public int Status { get; set; } public int Priority { get; set; } public int Channel { get; set; } public DateTime? CreatedAt { get; set; } }
