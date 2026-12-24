namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 6 — Cụm 1: Mst_SLA / Mst_SLATicketType / Mst_SLAWorkingDay):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_SLA.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_SLATicketType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_SLAWorkingDay.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_SLA)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_SLA_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số chuẩn cho Mst_SLA V20.</summary>
public static class MstSlaConst
{
    public const string STATUS_ACTIVE = "1";
    public const string STATUS_INACTIVE = "0";
    public static readonly string[] ValidStatuses = [STATUS_ACTIVE, STATUS_INACTIVE];

    public static string StatusText(string? status) => status == STATUS_ACTIVE ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_SLA_*).</summary>
public static class MstSlaErr
{
    public const string Mst_SLA_CheckDB_Mst_SLANotFound = "ErridnSkyCS.Mst_SLA_CheckDB_Mst_SLANotFound";
    public const string Mst_SLA_CheckDB_Mst_SLAExist = "ErridnSkyCS.Mst_SLA_CheckDB_Mst_SLAExist";
    public const string Mst_SLA_CheckDB_SLAStatusNotMatched = "ErridnSkyCS.Mst_SLA_CheckDB_SLAStatusNotMatched";
    public const string Mst_SLA_Save_InvalidSLAIDCode = "ErridnSkyCS.Mst_SLA_Save_InvalidSLAIDCode";
    public const string Mst_SLA_Save_InvalidOrgID = "ErridnSkyCS.Mst_SLA_Save_InvalidOrgID";
    public const string Mst_SLA_Save_InvalidSLAStatus = "ErridnSkyCS.Mst_SLA_Save_InvalidSLAStatus";
    public const string Mst_SLA_Save_InvalidSLALevel = "ErridnSkyCS.Mst_SLA_Save_InvalidSLALevel";
    public const string Mst_SLA_Save_SLAID_DTimeUsedExist = "ErridnSkyCS.Mst_SLA_Save_SLAID_DTimeUsedExist";
    public const string Mst_SLA_Save_InvalidTicketType = "ErridnSkyCS.Mst_SLA_Save_InvalidTicketType";
    public const string Mst_SLA_Save_DataDetail_Duplicate = "ErridnSkyCS.Mst_SLA_Save_DataDetail_Duplicate";
    public const string Mst_SLA_Save_InvalidFirstResTime = "ErridnSkyCS.Mst_SLA_Save_InvalidFirstResTime";
    public const string Mst_SLA_Save_InvalidResolutionTime = "ErridnSkyCS.Mst_SLA_Save_InvalidResolutionTime";
    public const string Mst_SLA_Create_InvalidInput = "ErridnSkyCS.Mst_SLA_Create_InvalidInput";
    public const string Mst_SLA_Update_InvalidInput = "ErridnSkyCS.Mst_SLA_Update_InvalidInput";
    public const string Mst_SLA_Delete_InvalidInput = "ErridnSkyCS.Mst_SLA_Delete_InvalidInput";
}

/// <summary>
/// Cấu hình SLA V20 cho eTicket. Port 1:1 <c>Mst_SLA.cs</c> &amp; <c>TblMst_SLA</c>.
/// </summary>
public class MstSla : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string SLAID { get; set; } = "";                     // Mst_SLA.cs:11 — Mã SLA (PK nghiệp vụ)
    public string? OrgID { get; set; }                          // Mst_SLA.cs:12 — Mã tổ chức nguồn
    public string? NetworkID { get; set; }                      // Mst_SLA.cs:13
    public string SLALevel { get; set; } = "";                  // Mst_SLA.cs:14 — Mức SLA (VD: GOLD, SILVER, VIP)
    public string? SLADesc { get; set; }                        // Mst_SLA.cs:15 — Mô tả SLA
    public int FirstResTime { get; set; }                       // Mst_SLA.cs:16 — Thời gian phản hồi đầu tiên (phút)
    public int EveryResTime { get; set; }                       // Mst_SLA.cs:17 — Thời gian phản hồi tiếp theo (phút)
    public int ResolutionTime { get; set; }                     // Mst_SLA.cs:18 — Thời gian xử lý (phút)
    public string SLAStatus { get; set; } = MstSlaConst.STATUS_ACTIVE; // Mst_SLA.cs:19 — Trạng thái (1=Hoạt động, 0=Ngưng)
    public string? ANDConditionDetails { get; set; }            // Mst_SLA.cs:20 — Điều kiện AND (JSON)
    public string? ORConditionDetails { get; set; }             // Mst_SLA.cs:21 — Điều kiện OR (JSON)
    public bool FlagAllTicketCustomType { get; set; }           // Mst_SLA.cs:22 — Áp dụng mọi phân loại tùy biến
    public bool FlagAllTicketType { get; set; } = true;         // Mst_SLA.cs:23 — Áp dụng mọi loại ticket
    public bool FlagAllCustomerCN { get; set; } = true;         // Mst_SLA.cs:24 — Áp dụng mọi KH cá nhân
    public bool FlagAllCustomerGrpCN { get; set; } = true;      // Mst_SLA.cs:25 — Áp dụng mọi nhóm KH cá nhân
    public bool FlagAllCustomerDN { get; set; } = true;         // Mst_SLA.cs:26 — Áp dụng mọi KH doanh nghiệp
    public bool FlagAllCustomerGrpDN { get; set; } = true;      // Mst_SLA.cs:27 — Áp dụng mọi nhóm KH doanh nghiệp
    public string? DTimeUsed { get; set; }                      // Mst_SLA.cs:28 — Thời gian đã phát sinh sử dụng
    public string? LogLUDTimeUTC { get; set; }                  // Mst_SLA.cs:29
    public string? LogLUBy { get; set; }                        // Mst_SLA.cs:30

    public string StatusText => MstSlaConst.StatusText(SLAStatus);
}

/// <summary>
/// Loại eTicket áp dụng cho SLA. Port 1:1 <c>Mst_SLATicketType.cs</c>.
/// </summary>
public class MstSlaTicketType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string SLAID { get; set; } = "";                     // Mst_SLATicketType.cs:11
    public string? OrgID { get; set; }                          // Mst_SLATicketType.cs:12
    public string TicketType { get; set; } = "";                // Mst_SLATicketType.cs:13
    public string? LogLUDTimeUTC { get; set; }                  // Mst_SLATicketType.cs:14
    public string? LogLUBy { get; set; }                        // Mst_SLATicketType.cs:15
}

/// <summary>
/// Lịch ngày làm việc tính SLA. Port 1:1 <c>Mst_SLAWorkingDay.cs</c>.
/// </summary>
public class MstSlaWorkingDay : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string SLAID { get; set; } = "";                     // Mst_SLAWorkingDay.cs:11
    public string? OrgID { get; set; }                          // Mst_SLAWorkingDay.cs:12
    public string SLAWorkingDayCode { get; set; } = "";         // Mst_SLAWorkingDay.cs:13 — MON..SUN
    public int Idx { get; set; }                                // Mst_SLAWorkingDay.cs:14
    public string SLAWorkingDayName { get; set; } = "";         // Mst_SLAWorkingDay.cs:15
    public string WorkingDTimeFrom { get; set; } = "08:00";     // Mst_SLAWorkingDay.cs:16
    public string WorkingDTimeTo { get; set; } = "17:30";       // Mst_SLAWorkingDay.cs:17
    public string? LogLUDTimeUTC { get; set; }                  // Mst_SLAWorkingDay.cs:18
    public string? LogLUBy { get; set; }                        // Mst_SLAWorkingDay.cs:19
}
