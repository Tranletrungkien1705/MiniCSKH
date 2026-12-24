using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record DashStats(int Open, int Overdue, int UnassignedOpen, int ResolvedToday,
    Dictionary<TicketStatus, int> ByStatus, List<(string Agent, int Open)> ByAgent);

public interface ITicketService
{
    Task<List<Ticket>> ListAsync(TicketStatus? status, int? agentId, TicketPriority? priority, string? q);
    Task<Ticket?> GetAsync(int id);
    Task<int> CreateAsync(Ticket t);
    Task AddCommentAsync(int ticketId, string author, string body, bool isInternal);
    Task AssignAsync(int ticketId, int? agentId);
    Task ChangeStatusAsync(int ticketId, TicketStatus status);
    Task ChangePriorityAsync(int ticketId, TicketPriority priority);
    Task<List<Agent>> AgentsAsync();
    Task<List<TicketCategory>> CategoriesAsync();
    Task<DashStats> DashboardAsync();
    // Knowledge base
    Task<List<KbArticle>> KbListAsync(string? q, string? category);
    Task<KbArticle?> KbGetAsync(int id, bool countView = false);
    Task<List<string>> KbCategoriesAsync();
    // Call center
    Task<List<CallLog>> CallsAsync(CallDirection? dir, CallOutcome? outcome, string? q);
    Task<int> LogCallAsync(CallLog call);
    Task<(int todayTotal, int missed, int avgSeconds)> CallStatsAsync();
    // CTI: cuộc gọi đến → screen-pop lịch sử + tự tạo/nối ticket
    Task<InboundCallResult> HandleInboundCallAsync(string phone, string? name, int? agentId);
    // Khảo sát hài lòng (CSAT)
    Task<SurveyResponse?> GetSurveyByCodeAsync(string code);
    Task<(bool ok, string msg)> SubmitSurveyAsync(string code, int score, string? comment);
    Task<List<SurveyResponse>> SurveysAsync();
    Task<(int sent, int responded, double avgScore)> CsatAsync();
    // Chiến dịch outbound (HCC Campaign)
    Task<List<Campaign>> CampaignsAsync();
    Task<int> CreateCampaignAsync(Campaign c, List<CampaignTarget> targets);
    Task<(bool ok, string msg)> RunCampaignAsync(int id);
}

/// <summary>Kết quả xử lý cuộc gọi đến (CTI screen-pop).</summary>
public record InboundCallResult(int TicketId, string TicketCode, bool TicketIsNew, int CallId,
    string CustomerName, int HistoryCount, List<TicketBrief> OpenTickets, string? EtTicketId = null);
public record TicketBrief(int Id, string Code, string Subject, string StatusText);

public class TicketService(AppDbContext db) : ITicketService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    public async Task<List<Ticket>> ListAsync(TicketStatus? status, int? agentId, TicketPriority? priority, string? q)
    {
        var query = db.Tickets.Include(t => t.AssignedAgent).Include(t => t.Category).AsQueryable();
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (agentId.HasValue) query = query.Where(t => t.AssignedAgentId == agentId.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var m = MauLike(q);
            if (db.Database.IsNpgsql())
                query = query.Where(t => EF.Functions.ILike(t.Subject, m, "\\") || EF.Functions.ILike(t.Code, m, "\\") || EF.Functions.ILike(t.CustomerName, m, "\\"));
            else
                query = query.Where(t => EF.Functions.Like(t.Subject, m, "\\") || EF.Functions.Like(t.Code, m, "\\") || EF.Functions.Like(t.CustomerName, m, "\\"));
        }
        var list = await query.AsNoTracking().ToListAsync();
        return list.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public Task<Ticket?> GetAsync(int id) =>
        db.Tickets.Include(t => t.AssignedAgent).Include(t => t.Category).Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<int> CreateAsync(Ticket t)
    {
        var count = await db.Tickets.CountAsync();
        t.Code = $"TK{DateTime.Now:yyMM}{count + 1:D4}";
        if (t.CategoryId is { } cid)
        {
            var cat = await db.Categories.FirstOrDefaultAsync(x => x.Id == cid);
            if (cat != null) t.DueAt = t.CreatedAt.AddHours(cat.SlaHours);
        }
        t.Comments.Add(new TicketComment { Author = "Hệ thống", Body = $"Phiếu tạo qua kênh {t.Channel}.", CreatedAt = DateTime.Now });
        db.Tickets.Add(t);
        await db.SaveChangesAsync();
        return t.Id;
    }

    public async Task AddCommentAsync(int ticketId, string author, string body, bool isInternal)
    {
        var t = await db.Tickets.FirstOrDefaultAsync(x => x.Id == ticketId) ?? throw new KeyNotFoundException();
        db.Comments.Add(new TicketComment { TicketId = ticketId, Author = author, Body = body, IsInternal = isInternal });
        if (!isInternal) t.FirstResponseAt ??= DateTime.Now; // ghi chú nội bộ không phải là đã trả lời khách
        await db.SaveChangesAsync();
    }

    public async Task AssignAsync(int ticketId, int? agentId)
    {
        var t = await db.Tickets.FirstOrDefaultAsync(x => x.Id == ticketId) ?? throw new KeyNotFoundException();
        t.AssignedAgentId = agentId;
        if (agentId != null && t.Status == TicketStatus.New) t.Status = TicketStatus.InProgress;
        await db.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int ticketId, TicketStatus status)
    {
        var t = await db.Tickets.FirstOrDefaultAsync(x => x.Id == ticketId) ?? throw new KeyNotFoundException();
        t.Status = status;
        if (t.IsOpen) { t.ResolvedAt = null; t.ClosedAt = null; } // mở lại: lần xử lý xong sau mới là mốc thật
        if (status == TicketStatus.Resolved) t.ResolvedAt ??= DateTime.Now;
        if (status == TicketStatus.Closed) t.ClosedAt ??= DateTime.Now;
        // Xử lý xong (Resolved) → gửi phiếu khảo sát hài lòng (CSAT), 1 phiếu/ticket.
        if (status == TicketStatus.Resolved && !await db.Surveys.AnyAsync(s => s.TicketId == ticketId))
            db.Surveys.Add(new SurveyResponse
            {
                TicketId = ticketId, Code = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
                CustomerName = t.CustomerName, CustomerPhone = t.CustomerPhone
            });
        await db.SaveChangesAsync();
    }

    public Task<SurveyResponse?> GetSurveyByCodeAsync(string code) =>
        db.Surveys.IgnoreQueryFilters().FirstOrDefaultAsync(s => s.Code == code.Trim());

    public async Task<(bool ok, string msg)> SubmitSurveyAsync(string code, int score, string? comment)
    {
        var s = await db.Surveys.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Code == code.Trim());
        if (s == null) return (false, "Không tìm thấy phiếu khảo sát.");
        if (s.Responded) return (false, $"Bạn đã đánh giá {s.Score}★ rồi. Cảm ơn!");
        if (score < 1 || score > 5) return (false, "Điểm phải từ 1 đến 5.");
        s.Score = score; s.Comment = comment; s.RespondedAt = DateTime.Now;
        await db.SaveChangesAsync();
        return (true, "Cảm ơn bạn đã đánh giá! 🌟");
    }

    public Task<List<SurveyResponse>> SurveysAsync() =>
        db.Surveys.OrderByDescending(s => s.CreatedAt).Take(200).AsNoTracking().ToListAsync();

    public async Task<(int sent, int responded, double avgScore)> CsatAsync()
    {
        var all = await db.Surveys.AsNoTracking().ToListAsync();
        var done = all.Where(s => s.Responded).ToList();
        return (all.Count, done.Count, done.Count > 0 ? Math.Round(done.Average(s => s.Score), 2) : 0);
    }

    public Task<List<Campaign>> CampaignsAsync() =>
        db.Campaigns.Include(c => c.Targets).OrderByDescending(c => c.CreatedAt).AsNoTracking().ToListAsync();

    public async Task<int> CreateCampaignAsync(Campaign c, List<CampaignTarget> targets)
    {
        c.Targets = targets;
        db.Campaigns.Add(c);
        await db.SaveChangesAsync();
        return c.Id;
    }

    // "Chạy" chiến dịch: đánh dấu đã gửi + ghi 1 outbound call/target (mô phỏng gọi ra).
    public async Task<(bool ok, string msg)> RunCampaignAsync(int id)
    {
        var c = await db.Campaigns.Include(x => x.Targets).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return (false, "Không tìm thấy chiến dịch.");
        if (c.Status == CampaignStatus.Done) return (false, "Chiến dịch đã chạy xong.");
        var now = DateTime.Now;
        foreach (var t in c.Targets.Where(t => t.SentAt == null))
        {
            t.SentAt = now;
            if (c.Channel == Channel.Phone)
                db.Calls.Add(new CallLog { Direction = CallDirection.Outbound, PhoneNumber = t.Phone, CustomerName = t.Name, Outcome = CallOutcome.Answered, Note = $"Chiến dịch: {c.Name}" });
        }
        c.Status = CampaignStatus.Done;
        await db.SaveChangesAsync();
        return (true, $"Đã chạy chiến dịch '{c.Name}' — tiếp cận {c.Targets.Count} khách.");
    }

    public async Task ChangePriorityAsync(int ticketId, TicketPriority priority)
    {
        var t = await db.Tickets.FirstOrDefaultAsync(x => x.Id == ticketId) ?? throw new KeyNotFoundException();
        t.Priority = priority;
        await db.SaveChangesAsync();
    }

    public Task<List<Agent>> AgentsAsync() => db.Agents.Where(a => a.IsActive).OrderBy(a => a.Name).AsNoTracking().ToListAsync();
    public Task<List<TicketCategory>> CategoriesAsync() => db.Categories.OrderBy(c => c.Name).AsNoTracking().ToListAsync();

    public async Task<DashStats> DashboardAsync()
    {
        var all = await db.Tickets.Include(t => t.AssignedAgent).AsNoTracking().ToListAsync();
        var open = all.Where(t => t.IsOpen).ToList();
        var byStatus = all.GroupBy(t => t.Status).ToDictionary(g => g.Key, g => g.Count());
        var byAgent = open.Where(t => t.AssignedAgent != null)
            .GroupBy(t => t.AssignedAgent!.Name)
            .Select(g => (g.Key, g.Count())).OrderByDescending(x => x.Item2).ToList();
        var today = DateTime.Today;
        return new DashStats(
            open.Count,
            open.Count(t => t.IsOverdue),
            open.Count(t => t.AssignedAgentId == null),
            all.Count(t => t.ResolvedAt?.Date == today),
            byStatus, byAgent);
    }

    public async Task<List<KbArticle>> KbListAsync(string? q, string? category)
    {
        var query = db.KbArticles.Where(a => a.IsPublished);
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(a => a.Category == category);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var m = MauLike(q);
            if (db.Database.IsNpgsql())
                query = query.Where(a => EF.Functions.ILike(a.Title, m, "\\") || EF.Functions.ILike(a.Body, m, "\\"));
            else
                query = query.Where(a => EF.Functions.Like(a.Title, m, "\\") || EF.Functions.Like(a.Body, m, "\\"));
        }
        var list = await query.AsNoTracking().ToListAsync();
        return list.OrderByDescending(a => a.Views).ToList();
    }

    public async Task<KbArticle?> KbGetAsync(int id, bool countView = false)
    {
        var a = await db.KbArticles.FirstOrDefaultAsync(x => x.Id == id);
        if (a != null && countView) { a.Views++; await db.SaveChangesAsync(); }
        return a;
    }

    public async Task<List<string>> KbCategoriesAsync() =>
        (await db.KbArticles.Where(a => a.IsPublished).Select(a => a.Category).ToListAsync())
        .Distinct().OrderBy(c => c).ToList();

    public async Task<List<CallLog>> CallsAsync(CallDirection? dir, CallOutcome? outcome, string? q)
    {
        var query = db.Calls.Include(c => c.Agent).Include(c => c.Ticket).AsQueryable();
        if (dir.HasValue) query = query.Where(c => c.Direction == dir.Value);
        if (outcome.HasValue) query = query.Where(c => c.Outcome == outcome.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var m = MauLike(q);
            if (db.Database.IsNpgsql())
                query = query.Where(c => EF.Functions.ILike(c.PhoneNumber, m, "\\") || (c.CustomerName != null && EF.Functions.ILike(c.CustomerName, m, "\\")));
            else
                query = query.Where(c => EF.Functions.Like(c.PhoneNumber, m, "\\") || (c.CustomerName != null && EF.Functions.Like(c.CustomerName, m, "\\")));
        }
        var list = await query.AsNoTracking().ToListAsync();
        return list.OrderByDescending(c => c.StartedAt).ToList();
    }

    public async Task<int> LogCallAsync(CallLog call)
    {
        db.Calls.Add(call);
        await db.SaveChangesAsync();
        return call.Id;
    }

    public async Task<(int todayTotal, int missed, int avgSeconds)> CallStatsAsync()
    {
        var calls = await db.Calls.AsNoTracking().ToListAsync();
        var today = calls.Where(c => c.StartedAt.Date == DateTime.Today).ToList();
        var answered = today.Where(c => c.Outcome == CallOutcome.Answered && c.DurationSeconds > 0).ToList();
        var avg = answered.Count > 0 ? (int)answered.Average(c => c.DurationSeconds) : 0;
        return (today.Count, today.Count(c => c.Outcome == CallOutcome.Missed), avg);
    }

    // CTI: cuộc gọi đến → tra lịch sử theo SĐT (screen-pop), nối phiếu đang mở hoặc tạo phiếu mới, ghi call.
    public async Task<InboundCallResult> HandleInboundCallAsync(string phone, string? name, int? agentId)
    {
        phone = (phone ?? "").Trim();
        var history = await db.Tickets.AsNoTracking().Where(t => t.CustomerPhone == phone).OrderByDescending(t => t.CreatedAt).ToListAsync();
        var open = history.Where(t => t.IsOpen).ToList();
        var known = history.FirstOrDefault()?.CustomerName;
        var custName = string.IsNullOrWhiteSpace(name) ? (known ?? "Khách gọi đến") : name.Trim();

        Ticket ticket; bool isNew;
        if (open.Count > 0) { ticket = open[0]; isNew = false; }   // nối vào phiếu đang mở gần nhất
        else
        {
            var id = await CreateAsync(new Ticket
            {
                Subject = $"Cuộc gọi đến từ {phone}", CustomerName = custName, CustomerPhone = phone,
                Channel = Channel.Phone, Priority = TicketPriority.Normal, AssignedAgentId = agentId,
                Description = "Phiếu tạo tự động từ cuộc gọi đến (CTI)."
            });
            ticket = (await GetAsync(id))!; isNew = true;
        }
        var callId = await LogCallAsync(new CallLog
        {
            Direction = CallDirection.Inbound, PhoneNumber = phone, CustomerName = custName,
            AgentId = agentId, Outcome = CallOutcome.Answered, TicketId = ticket.Id,
            Note = isNew ? "Tự tạo phiếu từ cuộc gọi" : $"Nối vào phiếu {ticket.Code}"
        });

        // Đồng bộ hộp thư eTicket V20 (#/etickets) để chuyên viên mở và xử lý trực tiếp từ CTI Screen-pop
        string? etTicketId = null;
        if (!string.IsNullOrWhiteSpace(phone))
        {
            var existingEt = await db.EtTickets
                .Where(x => x.CustomerPhoneNo == phone && x.TicketStatus != "SOLVED" && x.TicketStatus != "CLOSED" && x.TicketStatus != "CANCEL")
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
            if (existingEt != null)
            {
                etTicketId = existingEt.TicketID;
            }
            else
            {
                var cust = await db.MstCustomers.FirstOrDefaultAsync(c => c.Phone == phone);
                var now = DateTime.Now;
                var candidateId = ticket.Code;
                if (string.IsNullOrWhiteSpace(candidateId) || await db.EtTickets.AnyAsync(x => x.TicketID == candidateId))
                {
                    var cnt = await db.EtTickets.CountAsync() + 1;
                    candidateId = $"ET{now:yyMMdd}{cnt:D4}";
                    while (await db.EtTickets.AnyAsync(x => x.TicketID == candidateId))
                    {
                        cnt++;
                        candidateId = $"ET{now:yyMMdd}{cnt:D4}";
                    }
                }
                var et = new EtTicket
                {
                    TicketID = candidateId,
                    TicketName = ticket.Subject,
                    TicketDetail = ticket.Description,
                    TicketStatus = EtTicketConst.STATUS_OPEN,
                    TicketType = "SUPPORT",
                    TicketPriority = "NORMAL",
                    TicketSource = "HOTLINE",
                    ReceptionChannel = "CALL",
                    ContactChannel = "CALL",
                    CustomerCodeSys = cust?.CustomerCode ?? $"KH_CALL_{phone}",
                    CustomerCode = cust?.CustomerCode,
                    CustomerName = custName,
                    CustomerPhoneNo = phone,
                    DepartmentCode = "CSKH",
                    DepartmentName = "Phòng Tiếp nhận & Tổng đài",
                    AgentCode = "ha@cskh.vn",
                    AgentName = "Nguyễn Thu Hà",
                    TicketDeadline = now.AddHours(24).ToString("yyyy-MM-dd HH:mm:ss"),
                    CreateDTimeUTC = now.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreateBy = "cti-inbound"
                };
                db.EtTickets.Add(et);
                await db.SaveChangesAsync();
                etTicketId = et.TicketID;
            }
        }

        return new InboundCallResult(ticket.Id, ticket.Code, isNew, callId, custName, history.Count,
            open.Select(t => new TicketBrief(t.Id, t.Code, t.Subject, Ui.StatusName(t.Status))).ToList(), etTicketId);
    }
}
