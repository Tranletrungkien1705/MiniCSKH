namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (12.Dev.Common/idn.SkyCS.Common/Models):
//   - Mst_Sys_Config.cs
//   - Mst_EstablishAllocateETicket.cs
//   - Mst_EstablishRemindETicket.cs
//   - Mst_EstablishReceiveNotifyETicket.cs
//   - Sys_UserAutoAssignTicket.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

public static class SystemSettingConst
{
    public const string CAT_CSKH = "CSKH";
    public const string CAT_SLA = "SLA";
    public const string CAT_CHANNEL = "CHANNEL";
    public const string CAT_AUTO_ASSIGN = "AUTO_ASSIGN";
    public const string CAT_NOTIFY = "NOTIFY";

    public static readonly string[] ValidCategories =
        [CAT_CSKH, CAT_SLA, CAT_CHANNEL, CAT_AUTO_ASSIGN, CAT_NOTIFY];

    public const string ASSIGN_ROUND_ROBIN = "ROUND_ROBIN";
    public const string ASSIGN_LEAST_LOAD = "LEAST_LOAD";
    public const string ASSIGN_SPECIFIC_AGENT = "SPECIFIC_AGENT";
    public const string ASSIGN_MANUAL = "MANUAL";

    public static readonly string[] ValidAssignModes =
        [ASSIGN_ROUND_ROBIN, ASSIGN_LEAST_LOAD, ASSIGN_SPECIFIC_AGENT, ASSIGN_MANUAL];
}

public static class SystemSettingErr
{
    public const string NotFound = "ErridnSkyCS.SystemSetting_NotFound";
    public const string InvalidInput = "ErridnSkyCS.SystemSetting_InvalidInput";
    public const string DuplicateKey = "ErridnSkyCS.SystemSetting_DuplicateKey";
    public const string InvalidCategory = "ErridnSkyCS.SystemSetting_InvalidCategory";
    public const string InvalidAssignMode = "ErridnSkyCS.SystemSetting_InvalidAssignMode";
    public const string InvalidAgent = "ErridnSkyCS.SystemSetting_InvalidAgent";
    public const string InvalidSla = "ErridnSkyCS.SystemSetting_InvalidSLA";
    public const string InvalidJson = "ErridnSkyCS.SystemSetting_InvalidConfigJson";
    public const string CannotDeleteSystem = "ErridnSkyCS.SystemSetting_CannotDeleteSystem";
}

/// <summary>
/// Cấu hình hệ thống CSKH / SLA / Kênh / Auto-assign — port 1:1 Mst_Sys_Config + Mst_EstablishAllocateETicket + Mst_EstablishRemindETicket.
/// </summary>
public class SystemSetting : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string SettingKey { get; set; } = "";               // Mã khóa cấu hình duy nhất trong Org (vd AUTO_ASSIGN_CSKH)
    public string Category { get; set; } = SystemSettingConst.CAT_CSKH; // CSKH / SLA / CHANNEL / AUTO_ASSIGN / NOTIFY
    public string DisplayName { get; set; } = "";              // Tên hiển thị cấu hình
    public string? Description { get; set; }                   // Mô tả nghiệp vụ

    // ── Tham số SLA & Giới hạn xử lý ───────────────────────────────────────────────────────
    public int? DefaultSlaId { get; set; }                     // SLA mặc định cho phiếu/hội thoại mới
    public int WarnBeforeMinutes { get; set; } = 30;           // Cảnh báo trước hạn SLA (phút)
    public int MaxConcurrentTickets { get; set; } = 20;        // Số phiếu tối đa mỗi Agent xử lý đồng thời

    // ── Tham số Kênh & Phân bổ tự động (Mst_EstablishAllocateETicket) ────────────────────────
    public string? ChannelCode { get; set; }                   // Kênh áp dụng (CALL/EMAIL/ZALO/FACEBOOK/CHAT/PORTAL/SMS)
    public string? DepartmentCode { get; set; }                // Phòng ban áp dụng (Mst_EstablishAllocateETicket.DepartmentCode)
    public string? AgentCode { get; set; }                     // Agent chỉ định (Mst_EstablishAllocateETicket.AgentCode)
    public string AutoAssignMode { get; set; } = SystemSettingConst.ASSIGN_ROUND_ROBIN; // Chế độ tự động gán
    public bool FlagAllocateEven { get; set; }                 // Cờ phân bổ đều trong phòng ban
    public bool FlagAssignAgent { get; set; }                  // Cờ chỉ định Agent cố định
    public bool FlagAllMissedCall { get; set; }                // Cờ tự tạo/phân bổ phiếu từ cuộc gọi nhỡ

    // ── Tham số Nhắc việc & Thông báo (Mst_EstablishRemindETicket) ─────────────────────────
    public bool FlagNotifySystem { get; set; } = true;         // Cờ thông báo hệ thống
    public bool FlagNotifyEmail { get; set; }                  // Cờ thông báo Email
    public bool FlagNotifySMS { get; set; }                    // Cờ thông báo SMS
    public bool FlagNotifyZalo { get; set; }                   // Cờ thông báo Zalo

    public string? ConfigJson { get; set; }                    // Tham số mở rộng JSON (webhook/OA/giờ làm việc)
    public bool IsActive { get; set; } = true;                 // Trạng thái bật/tắt
    public bool IsSystem { get; set; }                         // Cấu hình lõi hệ thống (chặn xóa nhầm)
    public string? Remark { get; set; }                        // Ghi chú (Mst_EstablishAllocateETicket.Remark)

    public string CreateDTimeUTC { get; set; } = "";           // Thời điểm tạo
    public string? CreateBy { get; set; }                      // Người tạo
    public string? LogLUDTimeUTC { get; set; }                 // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                       // Người cập nhật cuối
}
