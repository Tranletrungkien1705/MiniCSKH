using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EtTicketTransitionReq(
    string TargetStatus,
    string? ResolutionCode = null,
    string? RootCauseCode = null,
    string? Reason = null,
    string? TargetAgentCode = null,
    string? TargetDepartmentCode = null);

public record EtTicketWorkflowInfo(
    string TicketID,
    string CurrentStatus,
    string[] AllowedNextStatuses,
    int EffectiveElapsedMinutes,
    int SlaPausedMinutes,
    bool IsPaused,
    string SlaWarningLevel,
    string? ResolutionCode,
    string? RootCauseCode,
    string? SurveyToken,
    List<EtTicketTransitionLog> TransitionLogs,
    List<EtTicketSlaLedger> SlaLedgers,
    List<MstTicketResolutionCode> ResolutionCodes);

public record SlaEvaluationSummary(
    int ScannedCount,
    int Warn75Count,
    int Escalated90Count,
    int Breached100Count,
    int PausedCount);

public interface IEtTicketStateMachine
{
    string[] GetAllowedNextStatuses(string currentStatus);
    Task<EtTicketResult> TransitionAsync(string ticketId, EtTicketTransitionReq req, string currentUser, CancellationToken ct = default);
    Task<EtTicketWorkflowInfo?> GetWorkflowInfoAsync(string ticketId, CancellationToken ct = default);
}

public interface ISlaEscalationEngine
{
    int CalculateBusinessMinutes(DateTime from, DateTime to, IReadOnlyList<MstSlaWorkingDay> workDays, IReadOnlyList<MstSlaHoliday> holidays);
    DateTime AddBusinessMinutes(DateTime start, int minutesToAdd, IReadOnlyList<MstSlaWorkingDay> workDays, IReadOnlyList<MstSlaHoliday> holidays);
    Task<(int EffectiveElapsedMinutes, int SlaTargetMinutes, string WarningLevel)> ComputeTicketSlaStateAsync(EtTicket ticket, DateTime? asOf = null, CancellationToken ct = default);
    Task<SlaEvaluationSummary> EvaluateAllOpenTicketsAsync(DateTime? asOf = null, CancellationToken ct = default);
}

public sealed class EtTicketWorkflowEngine(AppDbContext db) : IEtTicketStateMachine, ISlaEscalationEngine
{
    private const string Fmt = SkyCsService.DangThoiGian;
    private static string NowStr() => DateTime.Now.ToString(Fmt);
    private static string UtcStr() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    private static readonly Dictionary<string, string[]> TransitionMap = new(StringComparer.OrdinalIgnoreCase)
    {
        [EtTicketConst.STATUS_NEW] = [EtTicketConst.STATUS_OPEN, EtTicketConst.STATUS_ASSIGNED, EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_OPEN] = [EtTicketConst.STATUS_ASSIGNED, EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ONHOLD, EtTicketConst.STATUS_ONHOLD_CUSTOMER, EtTicketConst.STATUS_ONHOLD_3RD, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_ASSIGNED] = [EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ONHOLD, EtTicketConst.STATUS_ONHOLD_CUSTOMER, EtTicketConst.STATUS_ONHOLD_3RD, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_PROCESSING] = [EtTicketConst.STATUS_ONHOLD, EtTicketConst.STATUS_ONHOLD_CUSTOMER, EtTicketConst.STATUS_ONHOLD_3RD, EtTicketConst.STATUS_PENDING, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_ONHOLD] = [EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CLOSED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_ONHOLD_CUSTOMER] = [EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CLOSED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_ONHOLD_3RD] = [EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_PENDING] = [EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_ESCALATED] = [EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ONHOLD, EtTicketConst.STATUS_ONHOLD_CUSTOMER, EtTicketConst.STATUS_ONHOLD_3RD, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_REOPENED] = [EtTicketConst.STATUS_ASSIGNED, EtTicketConst.STATUS_PROCESSING, EtTicketConst.STATUS_ESCALATED, EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED],
        [EtTicketConst.STATUS_SOLVED] = [EtTicketConst.STATUS_CLOSED, EtTicketConst.STATUS_REOPENED],
        [EtTicketConst.STATUS_CLOSED] = [EtTicketConst.STATUS_REOPENED],
        [EtTicketConst.STATUS_CANCEL] = [EtTicketConst.STATUS_REOPENED],
        [EtTicketConst.STATUS_CANCELLED] = [EtTicketConst.STATUS_REOPENED],
    };

    public string[] GetAllowedNextStatuses(string currentStatus)
    {
        var key = (currentStatus ?? EtTicketConst.STATUS_NEW).Trim().ToUpperInvariant();
        return TransitionMap.TryGetValue(key, out var next) ? next : [EtTicketConst.STATUS_OPEN, EtTicketConst.STATUS_PROCESSING];
    }

    public async Task<EtTicketResult> TransitionAsync(string ticketId, EtTicketTransitionReq req, string currentUser, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(ticketId) || req == null || string.IsNullOrWhiteSpace(req.TargetStatus))
            return new(false, 400, EtTicketErr.InvalidInput, "Thiếu mã phiếu hoặc trạng thái đích.");

        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim(), ct);
        if (t == null)
            return new(false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");

        var from = (t.TicketStatus ?? EtTicketConst.STATUS_NEW).Trim().ToUpperInvariant();
        var to = req.TargetStatus.Trim().ToUpperInvariant();

        if (!EtTicketConst.ValidStatuses.Contains(to))
            return new(false, 400, EtTicketErr.ET_Ticket_UpdateStatus_CheckValidStatus_InvalidTicketStatus, $"Trạng thái '{to}' không hợp lệ.");

        if (from == to)
            return new(false, 400, EtTicketErr.ET_Ticket_CheckDB_TicketStatusNotMatched, $"Phiếu đã ở trạng thái '{to}'.");

        var allowed = GetAllowedNextStatuses(from);
        if (!allowed.Contains(to))
        {
            return new(false, 409, EtTicketErr.ET_Ticket_UpdateStatus_CheckValidStatus_InvalidTicketStatus,
                $"Không thể chuyển trực tiếp từ {from} sang {to}. Trạng thái hợp lệ tiếp theo: {string.Join(", ", allowed)}.");
        }

        // Guard 1: SOLVED bắt buộc ResolutionCode & RootCauseCode
        if (to == EtTicketConst.STATUS_SOLVED)
        {
            if (string.IsNullOrWhiteSpace(req.ResolutionCode) || string.IsNullOrWhiteSpace(req.RootCauseCode))
            {
                return new(false, 400, EtTicketErr.InvalidInput,
                    "Khi chuyển sang Đã giải quyết (SOLVED), bắt buộc nhập Mã giải pháp (ResolutionCode) và Nguyên nhân gốc (RootCauseCode).");
            }
            var resDef = await db.MstTicketResolutionCodes.FirstOrDefaultAsync(r => r.ResolutionCode == req.ResolutionCode.Trim(), ct);
            if (resDef is { RequireAttachment: true })
            {
                var hasAttach = await db.EtTicketAttachFiles.AnyAsync(a => a.TicketID == t.TicketID, ct);
                if (!hasAttach)
                    return new(false, 400, EtTicketErr.InvalidInput, $"Mã giải pháp '{resDef.ResolutionName}' yêu cầu đính kèm tối thiểu 1 tệp biên bản trên phiếu.");
            }
        }

        // Guard 2: REOPENED từ CLOSED/CANCEL hoặc CANCEL bắt buộc Reason
        if (to == EtTicketConst.STATUS_REOPENED && string.IsNullOrWhiteSpace(req.Reason))
            return new(false, 400, EtTicketErr.InvalidInput, "Khi mở lại phiếu (REOPENED), bắt buộc nhập lý do mở lại.");

        if (to is EtTicketConst.STATUS_CANCEL or EtTicketConst.STATUS_CANCELLED && string.IsNullOrWhiteSpace(req.Reason))
            return new(false, 400, EtTicketErr.InvalidInput, "Khi hủy phiếu, bắt buộc nhập lý do hủy.");

        var now = DateTime.Now;
        var nowStr = now.ToString(Fmt);
        var utcStr = UtcStr();
        var actor = string.IsNullOrWhiteSpace(currentUser) ? "system" : currentUser.Trim();

        // Cập nhật phòng ban / Agent nếu chuyển cấp hoặc phân công
        if (!string.IsNullOrWhiteSpace(req.TargetDepartmentCode) && !req.TargetDepartmentCode.Equals(t.DepartmentCode, StringComparison.OrdinalIgnoreCase))
        {
            t.DepartmentCodePrevious = t.DepartmentCode;
            t.DepartmentCode = req.TargetDepartmentCode.Trim();
            t.DepartmentName = t.DepartmentCode;
            t.TransferCount++;
        }
        if (!string.IsNullOrWhiteSpace(req.TargetAgentCode) && !req.TargetAgentCode.Equals(t.AgentCode, StringComparison.OrdinalIgnoreCase))
        {
            t.AgentCodePrevious = t.AgentCode;
            t.AgentCode = req.TargetAgentCode.Trim();
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Email == t.AgentCode || a.Name == t.AgentCode, ct);
            if (ag != null) t.AgentName = ag.Name;
        }

        var (workDays, holidays) = await LoadCalendarAsync(t.SLAID, ct);

        // SLA Pause when entering ONHOLD/PENDING
        var enteringPause = to is EtTicketConst.STATUS_ONHOLD or EtTicketConst.STATUS_ONHOLD_CUSTOMER or EtTicketConst.STATUS_ONHOLD_3RD or EtTicketConst.STATUS_PENDING;
        var leavingPause = from is EtTicketConst.STATUS_ONHOLD or EtTicketConst.STATUS_ONHOLD_CUSTOMER or EtTicketConst.STATUS_ONHOLD_3RD or EtTicketConst.STATUS_PENDING;

        if (enteringPause && string.IsNullOrWhiteSpace(t.SlaPauseStartedUtc))
        {
            t.SlaPauseStartedUtc = utcStr;
            db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
            {
                TicketID = t.TicketID,
                EventType = "PAUSE",
                OccurredAtUtc = utcStr,
                Note = $"Tạm dừng SLA ({to}): {req.Reason ?? "Chờ phản hồi"}",
                ActorCode = actor
            });
        }
        else if (leavingPause && !enteringPause && !string.IsNullOrWhiteSpace(t.SlaPauseStartedUtc))
        {
            if (DateTime.TryParse(t.SlaPauseStartedUtc, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var pauseStart))
            {
                var pausedMins = Math.Max(0, (int)Math.Round((DateTime.UtcNow - pauseStart.ToUniversalTime()).TotalMinutes));
                t.SlaPausedMinutes += pausedMins;
                if (DateTime.TryParse(t.TicketDeadline, out var oldDl))
                    t.TicketDeadline = AddBusinessMinutes(oldDl, pausedMins, workDays, holidays).ToString(Fmt);

                db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
                {
                    TicketID = t.TicketID,
                    EventType = "RESUME",
                    OccurredAtUtc = utcStr,
                    PausedMinutesAdded = pausedMins,
                    Note = $"Tiếp tục SLA sau {pausedMins} phút tạm dừng.",
                    ActorCode = actor
                });
            }
            t.SlaPauseStartedUtc = null;
        }

        if (to == EtTicketConst.STATUS_ESCALATED)
        {
            t.EscalationLevel++;
            t.FirstContactResolved = false;
            db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
            {
                TicketID = t.TicketID,
                EventType = $"ESCALATE_L{t.EscalationLevel}",
                OccurredAtUtc = utcStr,
                Note = req.Reason ?? "Leo thang xử lý cấp cao hơn",
                ActorCode = actor
            });
        }

        if (to == EtTicketConst.STATUS_PROCESSING && string.IsNullOrWhiteSpace(t.ProcessDTimeUTC))
        {
            t.ProcessDTimeUTC = nowStr;
            t.ProcessBy = actor;
        }

        if (to == EtTicketConst.STATUS_SOLVED)
        {
            t.ResolutionCode = req.ResolutionCode!.Trim();
            t.RootCauseCode = req.RootCauseCode!.Trim();
            t.CloseDTimeUTC = nowStr;
            t.CloseBy = actor;

            var (elapsed, _, _) = await ComputeTicketSlaStateAsync(t, now, ct);
            t.ProcessTime = elapsed;
            if (t.ReopenCount > 0 || t.TransferCount > 1 || t.EscalationLevel > 0)
                t.FirstContactResolved = false;

            // Tự động sinh token khảo sát CSAT / NPS nếu chưa có
            var existingToken = await db.CpnSurveyTokens.FirstOrDefaultAsync(s => s.TicketID == t.TicketID, ct);
            if (existingToken == null)
            {
                var tok = "SV_" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
                t.SurveyToken = tok;
                db.CpnSurveyTokens.Add(new CpnSurveyToken
                {
                    Token = tok,
                    TicketID = t.TicketID,
                    CustomerCodeSys = t.CustomerCodeSys,
                    CustomerName = t.CustomerName,
                    CustomerPhone = t.CustomerPhoneNo,
                    CustomerEmail = t.CustomerEmail,
                    AgentCode = t.AgentCode,
                    AgentName = t.AgentName,
                    Status = "PENDING",
                    CreatedAtUtc = utcStr
                });
            }
            else
            {
                t.SurveyToken = existingToken.Token;
            }

            db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
            {
                TicketID = t.TicketID,
                EventType = "SOLVED",
                OccurredAtUtc = utcStr,
                EffectiveMinutesElapsed = elapsed,
                Note = $"Giải quyết phiếu: {t.ResolutionCode} / {t.RootCauseCode}",
                ActorCode = actor
            });
        }

        if (to == EtTicketConst.STATUS_CLOSED)
        {
            t.CloseDTimeUTC ??= nowStr;
            t.CloseBy ??= actor;
            db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
            {
                TicketID = t.TicketID,
                EventType = "CLOSED",
                OccurredAtUtc = utcStr,
                EffectiveMinutesElapsed = t.ProcessTime,
                Note = req.Reason ?? "Đóng phiếu hoàn tất",
                ActorCode = actor
            });
        }

        if (to == EtTicketConst.STATUS_REOPENED)
        {
            t.ReopenCount++;
            t.FirstContactResolved = false;
            t.CloseDTimeUTC = null;
            t.CloseBy = null;
            t.SlaPauseStartedUtc = null;
            db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
            {
                TicketID = t.TicketID,
                EventType = "REOPENED",
                OccurredAtUtc = utcStr,
                Note = $"Mở lại lần {t.ReopenCount}: {req.Reason}",
                ActorCode = actor
            });
        }

        t.TicketStatus = to;
        t.LUDTimeUTC = nowStr;
        t.LUBy = actor;
        t.LogLUDTimeUTC = nowStr;
        t.LogLUBy = actor;
        t.Description = $"Chuyển trạng thái {from} → {to}" + (string.IsNullOrWhiteSpace(req.Reason) ? "" : $" ({req.Reason.Trim()})");
        t.MsgDTime = nowStr;

        db.EtTicketTransitionLogs.Add(new EtTicketTransitionLog
        {
            TicketID = t.TicketID,
            FromStatus = from,
            ToStatus = to,
            ActorCode = actor,
            ResolutionCode = req.ResolutionCode?.Trim(),
            RootCauseCode = req.RootCauseCode?.Trim(),
            Reason = req.Reason?.Trim(),
            TransitionedAtUtc = utcStr
        });

        db.EtTicketMessages.Add(new EtTicketMessage
        {
            TicketID = t.TicketID,
            ConvMessageType = EtTicketConst.MSG_SYSTEM,
            ChannelId = "SYSTEM",
            ObjectSenderId = actor,
            AgentName = actor,
            Description = $"Chuyển {from} → {to}",
            Detail = t.Description + (to == EtTicketConst.STATUS_SOLVED ? $" · Giải pháp: {t.ResolutionCode} · Khảo sát: /survey/{t.SurveyToken}" : ""),
            IsIncoming = false,
            Status = "SENT",
            MsgDTime = nowStr,
            CreateDTimeUTC = nowStr,
            CreateBy = actor,
            LogLUDTimeUTC = nowStr,
            LogLUBy = actor
        });

        await db.SaveChangesAsync(ct);

        // Hydrate children
        t.Messages = await db.EtTicketMessages.Where(m => m.TicketID == t.TicketID).OrderByDescending(m => m.IsPin).ThenBy(m => m.Id).AsNoTracking().ToListAsync(ct);
        t.Followers = await db.EtTicketFollowers.Where(f => f.TicketID == t.TicketID).OrderBy(f => f.Id).AsNoTracking().ToListAsync(ct);
        t.AttachFiles = await db.EtTicketAttachFiles.Where(a => a.TicketID == t.TicketID).OrderBy(a => a.Idx).AsNoTracking().ToListAsync(ct);
        t.Customers = await db.EtTicketCustomers.Where(c => c.TicketID == t.TicketID).OrderBy(c => c.Id).AsNoTracking().ToListAsync(ct);

        return new(true, 200, null, $"Đã chuyển phiếu {t.TicketID} từ {from} sang {to}.", t);
    }

    public async Task<EtTicketWorkflowInfo?> GetWorkflowInfoAsync(string ticketId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(ticketId)) return null;
        var key = ticketId.Trim();
        var t = await db.EtTickets.AsNoTracking().FirstOrDefaultAsync(x => x.TicketID == key, ct);
        if (t == null) return null;

        var (elapsed, _, warn) = await ComputeTicketSlaStateAsync(t, null, ct);
        var logs = await db.EtTicketTransitionLogs.AsNoTracking()
            .Where(l => l.TicketID == key).OrderByDescending(l => l.Id).Take(30).ToListAsync(ct);
        var ledgers = await db.EtTicketSlaLedgers.AsNoTracking()
            .Where(l => l.TicketID == key).OrderByDescending(l => l.Id).Take(30).ToListAsync(ct);
        var resCodes = await db.MstTicketResolutionCodes.AsNoTracking()
            .Where(r => r.FlagActive == "1").OrderBy(r => r.Id).ToListAsync(ct);

        return new EtTicketWorkflowInfo(
            t.TicketID,
            t.TicketStatus,
            GetAllowedNextStatuses(t.TicketStatus),
            elapsed,
            t.SlaPausedMinutes,
            t.IsPausedSla,
            t.SlaWarningLevel ?? warn,
            t.ResolutionCode,
            t.RootCauseCode,
            t.SurveyToken,
            logs,
            ledgers,
            resCodes);
    }

    public int CalculateBusinessMinutes(DateTime from, DateTime to, IReadOnlyList<MstSlaWorkingDay> workDays, IReadOnlyList<MstSlaHoliday> holidays)
    {
        if (to <= from) return 0;

        var holidayDates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var recurringMmDd = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var h in holidays.Where(x => x.FlagActive == "1"))
        {
            if (DateTime.TryParse(h.HolidayDate, out var hd))
            {
                holidayDates.Add(hd.ToString("yyyy-MM-dd"));
                if (h.IsRecurringYearly) recurringMmDd.Add(hd.ToString("MM-dd"));
            }
        }

        double totalMinutes = 0;
        var curDate = from.Date;
        var endDate = to.Date;
        while (curDate <= endDate)
        {
            if (!holidayDates.Contains(curDate.ToString("yyyy-MM-dd")) && !recurringMmDd.Contains(curDate.ToString("MM-dd")))
            {
                if (TryGetWorkingWindow(curDate, workDays, out var wStart, out var wEnd))
                {
                    var segStart = from > wStart ? from : wStart;
                    var segEnd = to < wEnd ? to : wEnd;
                    if (segEnd > segStart)
                        totalMinutes += (segEnd - segStart).TotalMinutes;
                }
            }
            curDate = curDate.AddDays(1);
        }
        return (int)Math.Round(totalMinutes);
    }

    public DateTime AddBusinessMinutes(DateTime start, int minutesToAdd, IReadOnlyList<MstSlaWorkingDay> workDays, IReadOnlyList<MstSlaHoliday> holidays)
    {
        if (minutesToAdd <= 0) return start;

        var holidayDates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var recurringMmDd = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var h in holidays.Where(x => x.FlagActive == "1"))
        {
            if (DateTime.TryParse(h.HolidayDate, out var hd))
            {
                holidayDates.Add(hd.ToString("yyyy-MM-dd"));
                if (h.IsRecurringYearly) recurringMmDd.Add(hd.ToString("MM-dd"));
            }
        }

        double remaining = minutesToAdd;
        var cursor = start;
        for (int guard = 0; guard < 365 && remaining > 0; guard++)
        {
            var day = cursor.Date;
            if (!holidayDates.Contains(day.ToString("yyyy-MM-dd")) && !recurringMmDd.Contains(day.ToString("MM-dd"))
                && TryGetWorkingWindow(day, workDays, out var wStart, out var wEnd))
            {
                var effStart = cursor > wStart ? cursor : wStart;
                if (effStart < wEnd)
                {
                    var avail = (wEnd - effStart).TotalMinutes;
                    if (remaining <= avail) return effStart.AddMinutes(remaining);
                    remaining -= avail;
                }
            }
            cursor = day.AddDays(1);
        }
        return cursor;
    }

    private static bool TryGetWorkingWindow(DateTime date, IReadOnlyList<MstSlaWorkingDay> workDays, out DateTime start, out DateTime end)
    {
        start = default;
        end = default;
        var code = date.DayOfWeek switch
        {
            DayOfWeek.Monday => "MON",
            DayOfWeek.Tuesday => "TUE",
            DayOfWeek.Wednesday => "WED",
            DayOfWeek.Thursday => "THU",
            DayOfWeek.Friday => "FRI",
            DayOfWeek.Saturday => "SAT",
            _ => "SUN"
        };

        if (workDays.Count > 0)
        {
            var match = workDays.FirstOrDefault(w => string.Equals(w.SLAWorkingDayCode, code, StringComparison.OrdinalIgnoreCase));
            if (match == null) return false;
            if (!TimeSpan.TryParse(match.WorkingDTimeFrom, out var tsFrom)) tsFrom = new TimeSpan(8, 0, 0);
            if (!TimeSpan.TryParse(match.WorkingDTimeTo, out var tsTo)) tsTo = new TimeSpan(17, 30, 0);
            if (tsTo <= tsFrom) return false;
            start = date.Add(tsFrom);
            end = date.Add(tsTo);
            return true;
        }

        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) return false;
        start = date.AddHours(8);
        end = date.AddHours(17.5);
        return true;
    }

    private async Task<(List<MstSlaWorkingDay> WorkDays, List<MstSlaHoliday> Holidays)> LoadCalendarAsync(int? slaId, CancellationToken ct)
    {
        var holidays = await db.MstSlaHolidays.AsNoTracking().Where(h => h.FlagActive == "1").ToListAsync(ct);
        List<MstSlaWorkingDay> workDays = [];
        if (slaId is > 0)
        {
            var slaKey = slaId.Value.ToString(CultureInfo.InvariantCulture);
            workDays = await db.MstSlaWorkingDays.AsNoTracking()
                .Where(w => w.SLAID == slaKey || w.SLAID == $"SLA{slaKey}")
                .ToListAsync(ct);
        }
        if (workDays.Count == 0)
        {
            var firstSlaId = await db.MstSlaWorkingDays.AsNoTracking().Select(w => w.SLAID).FirstOrDefaultAsync(ct);
            if (!string.IsNullOrEmpty(firstSlaId))
                workDays = await db.MstSlaWorkingDays.AsNoTracking().Where(w => w.SLAID == firstSlaId).ToListAsync(ct);
        }
        return (workDays, holidays);
    }

    public async Task<(int EffectiveElapsedMinutes, int SlaTargetMinutes, string WarningLevel)> ComputeTicketSlaStateAsync(
        EtTicket ticket, DateTime? asOf = null, CancellationToken ct = default)
    {
        var refTime = asOf ?? DateTime.Now;
        var (workDays, holidays) = await LoadCalendarAsync(ticket.SLAID, ct);

        var createdAt = DateTime.TryParse(ticket.CreateDTimeUTC, out var c) ? c : refTime;
        var endAt = ticket.IsClosedOrCancelled && DateTime.TryParse(ticket.CloseDTimeUTC, out var cl) ? cl : refTime;
        var bizMins = CalculateBusinessMinutes(createdAt, endAt, workDays, holidays);

        var activePause = 0;
        if (ticket.IsPausedSla && DateTime.TryParse(ticket.SlaPauseStartedUtc, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var pStart))
            activePause = Math.Max(0, (int)Math.Round((DateTime.UtcNow - pStart.ToUniversalTime()).TotalMinutes));

        var effective = Math.Max(0, bizMins - ticket.SlaPausedMinutes - activePause);
        var target = ticket.ResolutionTime > 0 ? ticket.ResolutionTime : 480;

        var pct = target > 0 ? (double)effective * 100.0 / target : 0;
        var level = "NONE";
        if (pct >= 100 || ticket.FlagOutOfDate) level = "BREACH_100";
        else if (pct >= 90) level = "ESCALATED_90";
        else if (pct >= 75) level = "WARN_75";

        return (effective, target, level);
    }

    public async Task<SlaEvaluationSummary> EvaluateAllOpenTicketsAsync(DateTime? asOf = null, CancellationToken ct = default)
    {
        var refTime = asOf ?? DateTime.Now;
        var openTickets = await db.EtTickets
            .Where(t => t.TicketStatus != EtTicketConst.STATUS_CLOSED
                     && t.TicketStatus != EtTicketConst.STATUS_SOLVED
                     && t.TicketStatus != EtTicketConst.STATUS_CANCEL
                     && t.TicketStatus != EtTicketConst.STATUS_CANCELLED)
            .ToListAsync(ct);

        int warn75 = 0, esc90 = 0, breach100 = 0, paused = 0;
        var utcStr = UtcStr();
        var existingLedgers = await db.EtTicketSlaLedgers.AsNoTracking()
            .Select(l => l.TicketID + "|" + l.EventType)
            .ToListAsync(ct);
        var ledgerKeys = existingLedgers.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var t in openTickets)
        {
            if (t.IsPausedSla)
            {
                paused++;
                continue;
            }
            var (elapsed, _, level) = await ComputeTicketSlaStateAsync(t, refTime, ct);
            t.ProcessTime = elapsed;
            t.SlaWarningLevel = level;

            if (level == "WARN_75")
            {
                warn75++;
                t.TicketWarning = "CẢNH BÁO 75% SLA";
                if (ledgerKeys.Add($"{t.TicketID}|WARN_75"))
                {
                    db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
                    {
                        TicketID = t.TicketID,
                        EventType = "WARN_75",
                        OccurredAtUtc = utcStr,
                        EffectiveMinutesElapsed = elapsed,
                        Note = "Đã tiêu thụ >= 75% quỹ thời gian SLA.",
                        ActorCode = "SLA_ENGINE"
                    });
                }
            }
            else if (level == "ESCALATED_90")
            {
                esc90++;
                t.EscalationLevel = Math.Max(1, t.EscalationLevel);
                t.TicketWarning = "LEO THANG 90% SLA";
                if (ledgerKeys.Add($"{t.TicketID}|ESCALATE_90"))
                {
                    db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
                    {
                        TicketID = t.TicketID,
                        EventType = "ESCALATE_90",
                        OccurredAtUtc = utcStr,
                        EffectiveMinutesElapsed = elapsed,
                        Note = "Tự động cảnh báo leo thang Supervisor (>= 90% SLA).",
                        ActorCode = "SLA_ENGINE"
                    });
                }
            }
            else if (level == "BREACH_100")
            {
                breach100++;
                t.TicketWarning = "VI PHẠM SLA";
                if (ledgerKeys.Add($"{t.TicketID}|BREACH_100"))
                {
                    db.EtTicketSlaLedgers.Add(new EtTicketSlaLedger
                    {
                        TicketID = t.TicketID,
                        EventType = "BREACH_100",
                        OccurredAtUtc = utcStr,
                        EffectiveMinutesElapsed = elapsed,
                        Note = "Vượt 100% thời gian cam kết SLA.",
                        ActorCode = "SLA_ENGINE"
                    });
                }
            }
            else
            {
                t.TicketWarning = "BÌNH THƯỜNG";
            }
        }

        if (openTickets.Count > 0)
            await db.SaveChangesAsync(ct);

        return new SlaEvaluationSummary(openTickets.Count, warn75, esc90, breach100, paused);
    }
}

/// <summary>HostedService chạy nền định kỳ 60s để đánh giá SLA &amp; cảnh báo leo thang.</summary>
public sealed class SlaEscalationHostedService(IServiceScopeFactory scopeFactory, ILogger<SlaEscalationHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(60));
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var orgIds = await db.Orgs.IgnoreQueryFilters().Select(o => o.Id).ToListAsync(stoppingToken);
                foreach (var orgId in orgIds)
                {
                    using var orgScope = scopeFactory.CreateScope();
                    orgScope.ServiceProvider.GetRequiredService<ITenantContext>().OrgId = orgId;
                    var engine = orgScope.ServiceProvider.GetRequiredService<ISlaEscalationEngine>();
                    await engine.EvaluateAllOpenTicketsAsync(null, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogDebug(ex, "SlaEscalationHostedService tick skipped.");
            }

            if (!await timer.WaitForNextTickAsync(stoppingToken))
                break;
        }
    }
}
