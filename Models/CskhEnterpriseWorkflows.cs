namespace MiniCSKH.Models;

/// <summary>Nhật ký dòng thời gian SLA (START / PAUSE / RESUME / WARN_75 / ESCALATE_90 / BREACH_100 / SOLVED / CLOSED).</summary>
public class EtTicketSlaLedger : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string TicketID { get; set; } = "";
    public string EventType { get; set; } = "START";
    public string OccurredAtUtc { get; set; } = "";
    public int EffectiveMinutesElapsed { get; set; }
    public int PausedMinutesAdded { get; set; }
    public string? Note { get; set; }
    public string? ActorCode { get; set; }
}

/// <summary>Nhật ký chuyển trạng thái qua State Machine kèm Guard &amp; Lý do.</summary>
public class EtTicketTransitionLog : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string TicketID { get; set; } = "";
    public string FromStatus { get; set; } = "";
    public string ToStatus { get; set; } = "";
    public string ActorCode { get; set; } = "";
    public string? ResolutionCode { get; set; }
    public string? RootCauseCode { get; set; }
    public string? Reason { get; set; }
    public string TransitionedAtUtc { get; set; } = "";
}

/// <summary>Danh mục Mã giải pháp &amp; Nguyên nhân gốc bắt buộc khi đóng phiếu (SOLVED).</summary>
public class MstTicketResolutionCode : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string ResolutionCode { get; set; } = "";
    public string ResolutionName { get; set; } = "";
    public string RootCauseCategory { get; set; } = "USER_GUIDE";
    public bool RequireAttachment { get; set; }
    public string FlagActive { get; set; } = "1";
}

/// <summary>Lịch ngày nghỉ lễ Việt Nam &amp; công ty (loại trừ khi tính hạn SLA giờ làm việc).</summary>
public class MstSlaHoliday : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string HolidayDate { get; set; } = "";   // yyyy-MM-dd
    public string HolidayName { get; set; } = "";
    public bool IsRecurringYearly { get; set; }
    public string FlagActive { get; set; } = "1";
}

/// <summary>Token khảo sát CSAT &amp; NPS tự động sinh khi giải quyết eTicket, hỗ trợ /survey/:token và Detractor Recovery.</summary>
public class CpnSurveyToken : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string Token { get; set; } = "";
    public string TicketID { get; set; } = "";
    public string? CustomerCodeSys { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? CustomerEmail { get; set; }
    public string? AgentCode { get; set; }
    public string? AgentName { get; set; }
    public int CsatScore { get; set; }          // 0 = chưa chấm, 1..5 sao
    public int NpsScore { get; set; } = -1;     // -1 = chưa chấm, 0..10
    public string? Comment { get; set; }
    public string? RecoveryTicketID { get; set; }
    public string Status { get; set; } = "PENDING"; // PENDING | RESPONDED | EXPIRED
    public string CreatedAtUtc { get; set; } = "";
    public string? RespondedAtUtc { get; set; }
}
