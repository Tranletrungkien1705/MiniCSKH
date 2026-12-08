using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record PublicSurveyView(
    string Token,
    string TicketID,
    string? TicketName,
    string? CustomerName,
    string? AgentName,
    string Status,
    int CsatScore,
    int NpsScore,
    string? Comment,
    string? RecoveryTicketID,
    string CreatedAtUtc,
    string? RespondedAtUtc);

public record PublicSurveySubmitReq(int CsatScore, int NpsScore, string? Comment);

public record PublicSurveySubmitResult(
    bool Ok,
    int HttpStatus,
    string? Error,
    PublicSurveyView? Survey,
    string? RecoveryTicketID = null);

public record BiTicketKpis(
    int TotalTickets,
    int OpenTickets,
    int SolvedTickets,
    int ClosedTickets,
    int OverdueTickets,
    int SlaBreachedTickets,
    double SlaComplianceRate,
    double AvgFirstResMinutes,
    double AvgProcessMinutes,
    double FcrRate,
    double ReopenRate);

public record BiSlaBreakdown(int Normal, int Warn75, int Escalated90, int Breached100, int Paused);

public record BiSurveySummary(
    int TotalSurveys,
    int RespondedSurveys,
    double ResponseRate,
    double AvgCsat,
    double NpsScore,
    int Promoters,
    int Passives,
    int Detractors,
    int DetractorRecoveryCount);

public record BiAgentPerformanceRow(
    string AgentCode,
    string AgentName,
    int TotalTickets,
    int SolvedOrClosed,
    int OverdueCount,
    double SlaComplianceRate,
    double AvgFirstResMinutes,
    double AvgCsat,
    int EscalatedCount);

public record BiDeptPerformanceRow(
    string DepartmentCode,
    string DepartmentName,
    int TotalTickets,
    int SolvedOrClosed,
    int OverdueCount,
    double SlaComplianceRate);

public record BiRiskTicketRow(
    string TicketID,
    string TicketName,
    string CustomerName,
    string AgentName,
    string DepartmentCode,
    string TicketStatus,
    string TicketDeadline,
    int ProcessTime,
    int ResolutionTime,
    string SlaWarningLevel,
    int SlaPausedMinutes);

public record BiOverviewDto(
    BiTicketKpis TicketKpis,
    BiSlaBreakdown SlaBreakdown,
    BiSurveySummary SurveySummary,
    List<BiAgentPerformanceRow> AgentPerformance,
    List<BiDeptPerformanceRow> DepartmentPerformance,
    List<BiRiskTicketRow> RiskTickets,
    List<PublicSurveyView> RecentSurveys,
    int CallsToday,
    int MissedCalls,
    int TotalConversations);

public interface ISurveyAnalyticsService
{
    Task<PublicSurveyView?> GetPublicSurveyAsync(string token, CancellationToken ct = default);
    Task<PublicSurveySubmitResult> SubmitPublicSurveyAsync(string token, PublicSurveySubmitReq req, CancellationToken ct = default);
    Task<CpnSurveyToken> EnsureSurveyTokenForTicketAsync(EtTicket ticket, CancellationToken ct = default);
    Task<BiOverviewDto> GetLiveBiOverviewAsync(ReportFilter? filter = null, CancellationToken ct = default);
}

public sealed class SurveyAnalyticsService(AppDbContext db) : ISurveyAnalyticsService
{
    public async Task<CpnSurveyToken> EnsureSurveyTokenForTicketAsync(EtTicket ticket, CancellationToken ct = default)
    {
        var existing = await db.CpnSurveyTokens.FirstOrDefaultAsync(s => s.TicketID == ticket.TicketID, ct);
        if (existing != null) return existing;

        var tok = "SV_" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
        var item = new CpnSurveyToken
        {
            Token = tok,
            TicketID = ticket.TicketID,
            CustomerCodeSys = ticket.CustomerCodeSys,
            CustomerName = ticket.CustomerName,
            CustomerPhone = ticket.CustomerPhoneNo,
            CustomerEmail = ticket.CustomerEmail,
            AgentCode = ticket.AgentCode,
            AgentName = ticket.AgentName,
            Status = "PENDING",
            CreatedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
        };
        ticket.SurveyToken = tok;
        db.CpnSurveyTokens.Add(item);
        await db.SaveChangesAsync(ct);
        return item;
    }

    public async Task<PublicSurveyView?> GetPublicSurveyAsync(string token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var clean = token.Trim();
        var item = await db.CpnSurveyTokens.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(s => s.Token == clean, ct);
        if (item == null) return null;

        var t = await db.EtTickets.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(x => x.TicketID == item.TicketID, ct);
        return MapSurveyView(item, t?.TicketName);
    }

    public async Task<PublicSurveySubmitResult> SubmitPublicSurveyAsync(string token, PublicSurveySubmitReq req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return new(false, 400, "Thiếu mã khảo sát.", null);
        if (req.CsatScore < 1 || req.CsatScore > 5)
            return new(false, 400, "Điểm hài lòng CSAT phải từ 1 đến 5 sao.", null);
        if (req.NpsScore < 0 || req.NpsScore > 10)
            return new(false, 400, "Điểm khuyến nghị NPS phải từ 0 đến 10.", null);

        var clean = token.Trim();
        var item = await db.CpnSurveyTokens.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Token == clean, ct);
        if (item == null)
            return new(false, 404, "Không tìm thấy phiếu khảo sát.", null);
        if (item.Status == "RESPONDED")
            return new(false, 409, "Phiếu khảo sát này đã được ghi nhận trước đó.", MapSurveyView(item, null));

        var utcNow = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        item.CsatScore = req.CsatScore;
        item.NpsScore = req.NpsScore;
        item.Comment = req.Comment?.Trim();
        item.Status = "RESPONDED";
        item.RespondedAtUtc = utcNow;

        var origTicket = await db.EtTickets.IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.TicketID == item.TicketID, ct);
        if (origTicket != null)
        {
            origTicket.TicketEvaluate = $"CSAT {req.CsatScore}/5 · NPS {req.NpsScore}/10";
        }

        // Detractor Recovery: CSAT <= 2 hoặc NPS <= 6 -> tự động tạo phiếu khiếu nại URGENT
        string? recoveryId = null;
        if (req.CsatScore <= 2 || req.NpsScore <= 6)
        {
            var sup = await db.SysUsers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.OrgId == item.OrgId && u.FlagSysAdmin == "1" && u.FlagActive == "1", ct);
            var recCode = $"REC-{item.TicketID}";
            var exists = await db.EtTickets.IgnoreQueryFilters().AnyAsync(x => x.OrgId == item.OrgId && x.TicketID == recCode, ct);
            if (exists) recCode = $"REC-{item.TicketID}-{DateTime.UtcNow:HHmmss}";

            var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);
            var deadlineStr = DateTime.Now.AddMinutes(120).ToString(SkyCsService.DangThoiGian);
            var recTicket = new EtTicket
            {
                OrgId = item.OrgId,
                TicketID = recCode,
                TicketName = $"[Cứu hộ Detractor] Phản hồi {req.CsatScore}★/NPS {req.NpsScore} từ {item.TicketID}",
                TicketDetail = $"Khách hàng {item.CustomerName ?? item.CustomerCodeSys} đánh giá thấp (CSAT={req.CsatScore}, NPS={req.NpsScore}). Nhận xét: {item.Comment ?? "(không có)"}. Agent xử lý trước: {item.AgentName ?? item.AgentCode}.",
                TicketStatus = EtTicketConst.STATUS_OPEN,
                TicketType = "COMPLAINT",
                TicketPriority = EtTicketConst.PRIORITY_URGENT,
                TicketSource = "SURVEY_DETRACTOR",
                ReceptionChannel = "PORTAL",
                ContactChannel = "CALL",
                CustomerCodeSys = string.IsNullOrWhiteSpace(item.CustomerCodeSys) ? "CUS_SURVEY" : item.CustomerCodeSys,
                CustomerName = item.CustomerName,
                CustomerPhoneNo = item.CustomerPhone,
                CustomerEmail = item.CustomerEmail,
                DepartmentCode = "CSKH",
                DepartmentName = "Giám sát CSKH",
                AgentCode = sup?.UserCode ?? "ha@cskh.vn",
                AgentName = sup?.UserName ?? "Trưởng nhóm CSKH",
                AgentCodePrevious = item.AgentCode,
                ResolutionTime = 120,
                TicketDeadline = deadlineStr,
                FirstResponseDueUtc = DateTime.UtcNow.AddMinutes(30).ToString("yyyy-MM-dd HH:mm:ss"),
                ResolutionDueUtc = DateTime.UtcNow.AddMinutes(120).ToString("yyyy-MM-dd HH:mm:ss"),
                CreateDTimeUTC = nowStr,
                CreateBy = "DETRACTOR_RECOVERY",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "DETRACTOR_RECOVERY"
            };
            db.EtTickets.Add(recTicket);
            item.RecoveryTicketID = recCode;
            recoveryId = recCode;
        }

        await db.SaveChangesAsync(ct);
        return new(true, 200, null, MapSurveyView(item, origTicket?.TicketName), recoveryId);
    }

    public async Task<BiOverviewDto> GetLiveBiOverviewAsync(ReportFilter? filter = null, CancellationToken ct = default)
    {
        filter ??= new ReportFilter();
        var tickets = await db.EtTickets.AsNoTracking().ToListAsync(ct);
        if (!string.IsNullOrWhiteSpace(filter.DepartmentCode))
        {
            var dep = filter.DepartmentCode.Trim();
            tickets = tickets.Where(t => string.Equals(t.DepartmentCode, dep, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(filter.AgentCode))
        {
            var ag = filter.AgentCode.Trim();
            tickets = tickets.Where(t => string.Equals(t.AgentCode, ag, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(filter.TicketStatus))
        {
            var st = filter.TicketStatus.Trim().ToUpperInvariant();
            tickets = tickets.Where(t => string.Equals(t.TicketStatus, st, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (DateTime.TryParse(filter.FromDate, out var fDt))
            tickets = tickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var c) || c.Date >= fDt.Date).ToList();
        if (DateTime.TryParse(filter.ToDate, out var tDt))
            tickets = tickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var c) || c.Date <= tDt.Date).ToList();

        int total = tickets.Count;
        int open = tickets.Count(t => !t.IsClosedOrCancelled);
        int solved = tickets.Count(t => t.TicketStatus == EtTicketConst.STATUS_SOLVED);
        int closed = tickets.Count(t => t.TicketStatus == EtTicketConst.STATUS_CLOSED);
        int overdue = tickets.Count(t => t.FlagOutOfDate);
        int breached = tickets.Count(t => t.FlagNotRespondingSLA || t.SlaWarningLevel == "BREACH_100");
        double slaCompliance = total > 0 ? Math.Round((total - breached) * 100.0 / total, 1) : 100.0;

        var firstRes = tickets.Where(t => t.FirstResTime > 0).Select(t => (double)t.FirstResTime).ToList();
        var procTimes = tickets.Where(t => t.ProcessTime > 0).Select(t => (double)t.ProcessTime).ToList();
        double avgFirstRes = firstRes.Count > 0 ? Math.Round(firstRes.Average(), 1) : 0;
        double avgProc = procTimes.Count > 0 ? Math.Round(procTimes.Average(), 1) : 0;

        var doneTickets = tickets.Where(t => t.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED).ToList();
        double fcrRate = doneTickets.Count > 0
            ? Math.Round(doneTickets.Count(t => t.FirstContactResolved && t.ReopenCount == 0) * 100.0 / doneTickets.Count, 1)
            : 100.0;
        double reopenRate = total > 0
            ? Math.Round(tickets.Count(t => t.ReopenCount > 0) * 100.0 / total, 1)
            : 0.0;

        var kpis = new BiTicketKpis(total, open, solved, closed, overdue, breached, slaCompliance, avgFirstRes, avgProc, fcrRate, reopenRate);

        int pausedCnt = tickets.Count(t => t.IsPausedSla);
        int breachCnt = tickets.Count(t => !t.IsPausedSla && (t.SlaWarningLevel == "BREACH_100" || t.FlagNotRespondingSLA));
        int esc90Cnt = tickets.Count(t => !t.IsPausedSla && t.SlaWarningLevel == "ESCALATED_90");
        int warn75Cnt = tickets.Count(t => !t.IsPausedSla && t.SlaWarningLevel == "WARN_75");
        int normalCnt = Math.Max(0, total - pausedCnt - breachCnt - esc90Cnt - warn75Cnt);
        var slaBreak = new BiSlaBreakdown(normalCnt, warn75Cnt, esc90Cnt, breachCnt, pausedCnt);

        // Survey / CSAT / NPS Analytics (combining CpnSurveyTokens & legacy Surveys)
        var tokens = await db.CpnSurveyTokens.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync(ct);
        var legacySurveys = await db.Surveys.AsNoTracking().ToListAsync(ct);

        var respondedTokens = tokens.Where(x => x.Status == "RESPONDED").ToList();
        int totalSv = tokens.Count + legacySurveys.Count;
        var respondedLegacy = legacySurveys.Where(s => s.RespondedAt != null).ToList();
        int respondedSv = respondedTokens.Count + respondedLegacy.Count;
        double respRate = totalSv > 0 ? Math.Round(respondedSv * 100.0 / totalSv, 1) : 0;

        var allCsat = respondedTokens.Where(x => x.CsatScore > 0).Select(x => (double)x.CsatScore)
            .Concat(respondedLegacy.Where(s => s.Score > 0).Select(s => (double)s.Score)).ToList();
        double avgCsat = allCsat.Count > 0 ? Math.Round(allCsat.Average(), 2) : 0;

        var npsItems = respondedTokens.Where(x => x.NpsScore >= 0).ToList();
        int promoters = npsItems.Count(x => x.NpsScore >= 9);
        int passives = npsItems.Count(x => x.NpsScore is 7 or 8);
        int detractors = npsItems.Count(x => x.NpsScore <= 6);
        double npsScore = npsItems.Count > 0
            ? Math.Round(((double)(promoters - detractors) / npsItems.Count) * 100.0, 1)
            : 0;
        int recoveryCount = tokens.Count(x => !string.IsNullOrWhiteSpace(x.RecoveryTicketID));

        var svSummary = new BiSurveySummary(totalSv, respondedSv, respRate, avgCsat, npsScore, promoters, passives, detractors, recoveryCount);

        var csatByAgent = respondedTokens
            .Where(x => !string.IsNullOrWhiteSpace(x.AgentCode) && x.CsatScore > 0)
            .GroupBy(x => x.AgentCode!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => Math.Round(g.Average(x => (double)x.CsatScore), 2), StringComparer.OrdinalIgnoreCase);

        var agentPerf = tickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.AgentCode) ? "UNASSIGNED" : t.AgentCode)
            .Select(g =>
            {
                int cnt = g.Count();
                int done = g.Count(x => x.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED);
                int ov = g.Count(x => x.FlagOutOfDate);
                int ok = g.Count(x => !x.FlagNotRespondingSLA);
                var fr = g.Where(x => x.FirstResTime > 0).Select(x => (double)x.FirstResTime).ToList();
                var agName = g.Select(x => x.AgentName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? g.Key;
                var agCsat = csatByAgent.TryGetValue(g.Key, out var cs) ? cs : 0;
                return new BiAgentPerformanceRow(
                    g.Key,
                    agName,
                    cnt,
                    done,
                    ov,
                    cnt > 0 ? Math.Round(ok * 100.0 / cnt, 1) : 100.0,
                    fr.Count > 0 ? Math.Round(fr.Average(), 1) : 0,
                    agCsat,
                    g.Count(x => x.EscalationLevel > 0));
            })
            .OrderByDescending(a => a.TotalTickets)
            .ToList();

        var deptPerf = tickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.DepartmentCode) ? "UNASSIGNED" : t.DepartmentCode)
            .Select(g =>
            {
                int cnt = g.Count();
                int ok = g.Count(x => !x.FlagNotRespondingSLA);
                var dName = g.Select(x => x.DepartmentName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? g.Key;
                return new BiDeptPerformanceRow(
                    g.Key,
                    dName,
                    cnt,
                    g.Count(x => x.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED),
                    g.Count(x => x.FlagOutOfDate),
                    cnt > 0 ? Math.Round(ok * 100.0 / cnt, 1) : 100.0);
            })
            .OrderByDescending(d => d.TotalTickets)
            .ToList();

        var riskTickets = tickets
            .Where(t => t.FlagOutOfDate || t.FlagNotRespondingSLA || t.SlaWarningLevel is "WARN_75" or "ESCALATED_90" or "BREACH_100" || t.IsPausedSla)
            .OrderByDescending(t => t.FlagOutOfDate)
            .ThenByDescending(t => t.ProcessTime)
            .Select(t => new BiRiskTicketRow(
                t.TicketID,
                t.TicketName,
                t.CustomerName ?? t.CustomerCodeSys,
                t.AgentName ?? t.AgentCode,
                t.DepartmentCode,
                t.TicketStatus,
                t.TicketDeadline,
                t.ProcessTime,
                t.ResolutionTime,
                t.SlaWarningLevel ?? (t.FlagOutOfDate ? "BREACH_100" : "NONE"),
                t.SlaPausedMinutes))
            .ToList();

        var ticketTitles = tickets.ToDictionary(t => t.TicketID, t => t.TicketName, StringComparer.OrdinalIgnoreCase);
        var recentSurveys = tokens.Take(50).Select(s => MapSurveyView(s, ticketTitles.GetValueOrDefault(s.TicketID))).ToList();

        var todayStart = DateTime.Today;
        var callsToday = await db.Calls.AsNoTracking().CountAsync(c => c.StartedAt >= todayStart, ct);
        var missedCalls = await db.Calls.AsNoTracking().CountAsync(c => c.Outcome == CallOutcome.Missed, ct);
        var totalConvs = await db.Conversations.AsNoTracking().CountAsync(ct);

        return new BiOverviewDto(kpis, slaBreak, svSummary, agentPerf, deptPerf, riskTickets, recentSurveys, callsToday, missedCalls, totalConvs);
    }

    private static PublicSurveyView MapSurveyView(CpnSurveyToken s, string? ticketName) => new(
        s.Token,
        s.TicketID,
        ticketName,
        s.CustomerName,
        s.AgentName ?? s.AgentCode,
        s.Status,
        s.CsatScore,
        s.NpsScore,
        s.Comment,
        s.RecoveryTicketID,
        s.CreatedAtUtc,
        s.RespondedAtUtc);
}
