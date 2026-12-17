using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public class ReportFilter
{
    public string? FromDate { get; set; }
    public string? ToDate { get; set; }
    public string? DepartmentCode { get; set; }
    public string? AgentCode { get; set; }
    public string? TicketStatus { get; set; }
    public int? ChannelId { get; set; }
    public int? TeamId { get; set; }
}

public record StatusKpiRow(string Status, int Count, double Percent);

public record DepartmentKpiRow(
    string DepartmentCode, string DepartmentName, int Total, int SolvedOrClosed,
    int Overdue, int SlaBreached, double AvgProcessMinutes);

public record AgentKpiRow(
    int Idx, string AgentCode, string AgentName, int TotalRecptTicket,
    int TotalProcessedTicket, int OverdueCount, double SlaSuccessRatePercent, double AvgFirstResMinutes);

public record OverdueByTypeRow(string TicketType, int QtyTicket, double Percent, int TotalQtyTicket);

public record SlaViolationRow(
    int Idx, string TicketID, string TicketName, string TicketStatus,
    string DepartmentCode, string AgentCode, string AgentName,
    string TicketDeadline, int ProcessTime, int ResolutionTime, string ViolateCriteria);

public record ConvChannelKpiRow(
    int ChannelId, string ChannelName, int Total, int Open, int Closed, double AvgFirstResponseMinutes);

public record ConvTeamKpiRow(
    int TeamId, string TeamName, int Total, int Open, int Closed, double SlaSatisfiedRatePercent);

public record EtTicketSynthesisKpi(
    int TotalTickets, int OpenCount, int ProcessingCount, int SolvedCount, int ClosedCount,
    int OverdueCount, int SlaBreachedCount,
    double AvgFirstResponseMinutes, int MinProcessMinutes, int MaxProcessMinutes,
    double AvgProcessMinutes, double SlaResponseRatePercent);

public record ConversationSynthesisKpi(
    int TotalConvs, int OpenConvs, int ResolvedOrClosedConvs, int UnreadTotal,
    double AvgFirstResponseMinutes, double AvgMaxResponseMinutes,
    int SlaSatisfiedCount, double SlaSatisfiedRatePercent);

public record KpiSlaReportDto(
    EtTicketSynthesisKpi EtTicket,
    List<StatusKpiRow> ByStatus,
    List<DepartmentKpiRow> ByDepartment,
    List<AgentKpiRow> ByAgent,
    List<OverdueByTypeRow> OverdueByType,
    List<SlaViolationRow> SlaViolations,
    ConversationSynthesisKpi Conversation,
    List<ConvChannelKpiRow> ByChannel,
    List<ConvTeamKpiRow> ByTeam);

public interface IReportService
{
    Task<KpiSlaReportDto> GetKpiSlaReportAsync(ReportFilter filter);
    Task<(bool Ok, int HttpStatus, string? Error, byte[] Bytes, string FileName)> ExportCsvAsync(ReportFilter filter, string scope = "eticket");
}

/// <summary>
/// Tầng nghiệp vụ báo cáo KPI/SLA tổng hợp CSKH — port 1:1 ReportController.cs (Rpt_ET_Ticket_Synthesis,
/// Rpt_ET_TicketKPI_SLA, Rpt_ET_Ticket_ProcessingOverdue, Rpt_ET_Ticket_KPIAgent) + thống kê Conversation.
/// </summary>
public class ReportService(AppDbContext db) : IReportService
{
    public async Task<KpiSlaReportDto> GetKpiSlaReportAsync(ReportFilter filter)
    {
        filter ??= new ReportFilter();

        var tickets = await db.EtTickets.AsNoTracking().ToListAsync();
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
            tickets = tickets.Where(t => t.TicketStatus == st).ToList();
        }
        if (DateTime.TryParse(filter.FromDate, out var fromDt))
        {
            var fDate = fromDt.Date;
            tickets = tickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var c) || c.Date >= fDate).ToList();
        }
        if (DateTime.TryParse(filter.ToDate, out var toDt))
        {
            var tDate = toDt.Date;
            tickets = tickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var c) || c.Date <= tDate).ToList();
        }

        int totalT = tickets.Count;
        int openC = tickets.Count(t => t.TicketStatus is EtTicketConst.STATUS_NEW or EtTicketConst.STATUS_OPEN);
        int procC = tickets.Count(t => t.TicketStatus is EtTicketConst.STATUS_PROCESSING or EtTicketConst.STATUS_ONHOLD or EtTicketConst.STATUS_PENDING);
        int solvedC = tickets.Count(t => t.TicketStatus == EtTicketConst.STATUS_SOLVED);
        int closedC = tickets.Count(t => t.TicketStatus == EtTicketConst.STATUS_CLOSED);
        int overdueC = tickets.Count(t => t.FlagOutOfDate);
        int breachedC = tickets.Count(t => t.FlagNotRespondingSLA);

        var firstResList = tickets.Where(t => t.FirstResTime > 0).Select(t => (double)t.FirstResTime).ToList();
        var procTimeList = tickets.Where(t => t.ProcessTime > 0).Select(t => t.ProcessTime).ToList();
        double avgFirstRes = firstResList.Count > 0 ? Math.Round(firstResList.Average(), 1) : 0;
        int minProc = procTimeList.Count > 0 ? procTimeList.Min() : 0;
        int maxProc = procTimeList.Count > 0 ? procTimeList.Max() : 0;
        double avgProc = procTimeList.Count > 0 ? Math.Round(procTimeList.Average(), 1) : 0;
        double slaRate = totalT > 0 ? Math.Round((totalT - breachedC) * 100.0 / totalT, 1) : 100.0;

        var etSynthesis = new EtTicketSynthesisKpi(
            totalT, openC, procC, solvedC, closedC, overdueC, breachedC,
            avgFirstRes, minProc, maxProc, avgProc, slaRate);

        var byStatus = tickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.TicketStatus) ? "UNKNOWN" : t.TicketStatus)
            .Select(g => new StatusKpiRow(g.Key, g.Count(), totalT > 0 ? Math.Round(g.Count() * 100.0 / totalT, 1) : 0))
            .OrderByDescending(x => x.Count)
            .ToList();

        var byDept = tickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.DepartmentCode) ? "UNASSIGNED" : t.DepartmentCode)
            .Select(g =>
            {
                var pTimes = g.Where(x => x.ProcessTime > 0).Select(x => (double)x.ProcessTime).ToList();
                var dName = g.Select(x => x.DepartmentName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? g.Key;
                return new DepartmentKpiRow(
                    g.Key,
                    dName,
                    g.Count(),
                    g.Count(x => x.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED),
                    g.Count(x => x.FlagOutOfDate),
                    g.Count(x => x.FlagNotRespondingSLA),
                    pTimes.Count > 0 ? Math.Round(pTimes.Average(), 1) : 0);
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        var byAgent = tickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.AgentCode) ? "UNASSIGNED" : t.AgentCode)
            .OrderByDescending(g => g.Count())
            .Select((g, i) =>
            {
                int recpt = g.Count();
                int processed = g.Count(x => x.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED);
                int over = g.Count(x => x.FlagOutOfDate);
                int okSla = g.Count(x => !x.FlagNotRespondingSLA);
                var fr = g.Where(x => x.FirstResTime > 0).Select(x => (double)x.FirstResTime).ToList();
                var agName = g.Select(x => x.AgentName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? g.Key;
                return new AgentKpiRow(
                    i + 1,
                    g.Key,
                    agName,
                    recpt,
                    processed,
                    over,
                    recpt > 0 ? Math.Round(okSla * 100.0 / recpt, 1) : 100.0,
                    fr.Count > 0 ? Math.Round(fr.Average(), 1) : 0);
            })
            .ToList();

        var overdueTickets = tickets.Where(t => t.FlagOutOfDate).ToList();
        int totalOver = overdueTickets.Count;
        var overdueByType = overdueTickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.TicketType) ? "OTHER" : t.TicketType)
            .Select(g => new OverdueByTypeRow(
                g.Key,
                g.Count(),
                totalOver > 0 ? Math.Round(g.Count() * 100.0 / totalOver, 1) : 0,
                totalOver))
            .OrderByDescending(x => x.QtyTicket)
            .ToList();

        var violations = tickets
            .Where(t => t.FlagNotRespondingSLA)
            .OrderByDescending(t => t.ProcessTime)
            .Select((t, i) =>
            {
                var criteria = t.FlagOutOfDate && t.ResolutionTime > 0 && t.ProcessTime > t.ResolutionTime
                    ? "Quá hạn Deadline & Vượt SLA"
                    : (t.FlagOutOfDate ? "Quá hạn Deadline" : "Vượt thời gian cam kết SLA");
                return new SlaViolationRow(
                    i + 1, t.TicketID, t.TicketName, t.TicketStatus,
                    t.DepartmentCode, t.AgentCode, t.AgentName ?? t.AgentCode,
                    t.TicketDeadline, t.ProcessTime, t.ResolutionTime, criteria);
            })
            .ToList();

        // ── Thống kê Conversation / Chat ────────────────────────────────────────────
        var convs = await db.Conversations.AsNoTracking().ToListAsync();
        var slas = await db.Slas.ToDictionaryAsync(s => s.Id);
        var channels = await db.ConvLookups.Where(l => l.Kind == ConvLookupKind.Channel).ToDictionaryAsync(l => l.Code, l => l.Name);
        var teams = await db.Teams.ToDictionaryAsync(t => t.Id, t => t.Name);

        foreach (var c in convs)
        {
            if (slas.TryGetValue(c.SLAId, out var sl)) c.SLA = sl;
            c.CalcSlaSatisfaction();
        }

        if (filter.ChannelId is > 0)
            convs = convs.Where(c => c.ChannelId == filter.ChannelId.Value).ToList();
        if (filter.TeamId is > 0)
            convs = convs.Where(c => c.TeamId == filter.TeamId.Value).ToList();

        int totalConv = convs.Count;
        int openConv = convs.Count(c => c.StatusId is ConvConst.STATUS_NEW or ConvConst.STATUS_OPEN or ConvConst.STATUS_PROCESSING or ConvConst.STATUS_WAITING_ON_CUSTOMER or ConvConst.STATUS_WAITING_ON_3RD);
        int closedConv = convs.Count(c => c.StatusId is ConvConst.STATUS_RESOLVED or ConvConst.STATUS_CLOSED);
        int unreadConv = convs.Sum(c => c.UnreadCount);
        int slaOkConv = convs.Count(c => c.IsSlaSatisfied);
        var convFr = convs.Where(c => c.FirstResponseTime > 0).Select(c => (double)c.FirstResponseTime).ToList();
        var convMr = convs.Where(c => c.MaxResponseTime > 0).Select(c => (double)c.MaxResponseTime).ToList();

        var convSynthesis = new ConversationSynthesisKpi(
            totalConv, openConv, closedConv, unreadConv,
            convFr.Count > 0 ? Math.Round(convFr.Average(), 1) : 0,
            convMr.Count > 0 ? Math.Round(convMr.Average(), 1) : 0,
            slaOkConv,
            totalConv > 0 ? Math.Round(slaOkConv * 100.0 / totalConv, 1) : 100.0);

        var byChannel = convs
            .GroupBy(c => c.ChannelId)
            .Select(g =>
            {
                var frList = g.Where(x => x.FirstResponseTime > 0).Select(x => (double)x.FirstResponseTime).ToList();
                var chName = channels.TryGetValue(g.Key, out var n) ? n : (g.Key == 0 ? "Không xác định" : $"Kênh #{g.Key}");
                return new ConvChannelKpiRow(
                    g.Key, chName, g.Count(),
                    g.Count(x => x.StatusId is not (ConvConst.STATUS_RESOLVED or ConvConst.STATUS_CLOSED)),
                    g.Count(x => x.StatusId is ConvConst.STATUS_RESOLVED or ConvConst.STATUS_CLOSED),
                    frList.Count > 0 ? Math.Round(frList.Average(), 1) : 0);
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        var byTeam = convs
            .GroupBy(c => c.TeamId)
            .Select(g =>
            {
                var tmName = teams.TryGetValue(g.Key, out var n) ? n : (g.Key == 0 ? "Chưa phân nhóm" : $"Nhóm #{g.Key}");
                int cnt = g.Count();
                int sat = g.Count(x => x.IsSlaSatisfied);
                return new ConvTeamKpiRow(
                    g.Key, tmName, cnt,
                    g.Count(x => x.StatusId is not (ConvConst.STATUS_RESOLVED or ConvConst.STATUS_CLOSED)),
                    g.Count(x => x.StatusId is ConvConst.STATUS_RESOLVED or ConvConst.STATUS_CLOSED),
                    cnt > 0 ? Math.Round(sat * 100.0 / cnt, 1) : 100.0);
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        return new KpiSlaReportDto(
            etSynthesis, byStatus, byDept, byAgent, overdueByType, violations,
            convSynthesis, byChannel, byTeam);
    }

    public async Task<(bool Ok, int HttpStatus, string? Error, byte[] Bytes, string FileName)> ExportCsvAsync(
        ReportFilter filter, string scope = "eticket")
    {
        var sc = (scope ?? "eticket").Trim().ToLowerInvariant();
        if (sc is not ("eticket" or "conversation" or "all"))
            return (false, 400, $"Scope '{scope}' không hợp lệ (eticket / conversation / all).", [], "");

        var report = await GetKpiSlaReportAsync(filter);
        var sb = new StringBuilder();

        static string Esc(object? v)
        {
            var s = v?.ToString() ?? "";
            if (s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        if (sc is "eticket" or "all")
        {
            sb.AppendLine("Section,Key,Name,Total,ProcessedOrClosed,Overdue,SlaBreached,AvgMinutes,RatePercent");
            foreach (var r in report.ByDepartment)
                sb.AppendLine(string.Join(",", Esc("ET_Department"), Esc(r.DepartmentCode), Esc(r.DepartmentName), r.Total, r.SolvedOrClosed, r.Overdue, r.SlaBreached, r.AvgProcessMinutes, ""));
            foreach (var a in report.ByAgent)
                sb.AppendLine(string.Join(",", Esc("ET_Agent"), Esc(a.AgentCode), Esc(a.AgentName), a.TotalRecptTicket, a.TotalProcessedTicket, a.OverdueCount, "", a.AvgFirstResMinutes, a.SlaSuccessRatePercent));
            foreach (var v in report.SlaViolations)
                sb.AppendLine(string.Join(",", Esc("ET_SLA_Violation"), Esc(v.TicketID), Esc(v.TicketName), Esc(v.TicketStatus), Esc(v.DepartmentCode), Esc(v.AgentCode), Esc(v.ViolateCriteria), v.ProcessTime, v.ResolutionTime));
        }

        if (sc is "conversation" or "all")
        {
            if (sc == "conversation")
                sb.AppendLine("Section,Key,Name,Total,Open,Closed,AvgFirstResponseMin,SlaSatisfiedRatePercent");
            foreach (var ch in report.ByChannel)
                sb.AppendLine(string.Join(",", Esc("Conv_Channel"), ch.ChannelId, Esc(ch.ChannelName), ch.Total, ch.Open, ch.Closed, ch.AvgFirstResponseMinutes, ""));
            foreach (var tm in report.ByTeam)
                sb.AppendLine(string.Join(",", Esc("Conv_Team"), tm.TeamId, Esc(tm.TeamName), tm.Total, tm.Open, tm.Closed, "", tm.SlaSatisfiedRatePercent));
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var bodyBytes = Encoding.UTF8.GetBytes(sb.ToString());
        var result = new byte[preamble.Length + bodyBytes.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(bodyBytes, 0, result, preamble.Length, bodyBytes.Length);

        var fileName = $"cskh-kpi-sla-{sc}-{DateTime.Now:yyyyMMdd-HHmm}.csv";
        return (true, 200, null, result, fileName);
    }
}
