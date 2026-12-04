namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 5 — Cụm 3: Workflow Phân bổ & Thiết lập Nhắc việc eTicket):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_EstablishAllocateETicket.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_UserAutoAssignTicket.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_EstablishRemindETicket.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_EstablishReceiveNotifyETicket.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_EstablishAllocateETicket, TblMst_EstablishRemindETicket, TblMst_EstablishReceiveNotifyETicket)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs:L123-133, L1474-1491, L1508-1529, L1556-1577
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L123-133, L1474-1491, L1508-1529, L1556-1577.</summary>
public static class EstablishErr
{
    // Mst_EstablishAllocateETicket
    public const string Mst_EstablishAllocateETicket_CheckDB_OrgIDNotFound = "ErridnSkyCS.Mst_EstablishAllocateETicket_CheckDB_OrgIDNotFound";
    public const string Mst_EstablishAllocateETicket_CheckDB_OrgIDExist = "ErridnSkyCS.Mst_EstablishAllocateETicket_CheckDB_OrgIDExist";
    public const string Mst_EstablishAllocateETicket_Save_InvalidAllocateETCode = "ErridnSkyCS.Mst_EstablishAllocateETicket_Save_InvalidAllocateETCode";
    public const string Mst_EstablishAllocateETicket_Save_InvalidAgentCode = "ErridnSkyCS.Mst_EstablishAllocateETicket_Save_InvalidAgentCode";
    public const string Mst_EstablishAllocateETicket_Save_InvalidInput = "ErridnSkyCS.Mst_EstablishAllocateETicket_Save_InvalidInput";

    // Sys_UserAutoAssignTicket
    public const string Sys_UserAutoAssignTicket_Save_InvalidUserCode = "ErridnSkyCS.Sys_UserAutoAssignTicket_Save_InvalidUserCode";
    public const string Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode = "ErridnSkyCS.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode";

    // Mst_EstablishRemindETicket
    public const string Mst_EstablishRemindETicket_CheckDB_EstablishIDNotFound = "ErridnSkyCS.Mst_EstablishRemindETicket_CheckDB_EstablishIDNotFound";
    public const string Mst_EstablishRemindETicket_CheckDB_EstablishIDExist = "ErridnSkyCS.Mst_EstablishRemindETicket_CheckDB_EstablishIDExist";
    public const string Mst_EstablishRemindETicket_Create_InvalidEstablishID = "ErridnSkyCS.Mst_EstablishRemindETicket_Create_InvalidEstablishID";
    public const string Mst_EstablishRemindETicket_Create_InvalidInput = "ErridnSkyCS.Mst_EstablishRemindETicket_Create_InvalidInput";

    // Mst_EstablishReceiveNotifyETicket
    public const string Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode = "ErridnSkyCS.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode";
    public const string Mst_EstablishReceiveNotifyETicket_Save_InvalidInput = "ErridnSkyCS.Mst_EstablishReceiveNotifyETicket_Save_InvalidInput";
}

/// <summary>
/// Quy trình phân bổ eTicket tự động theo phòng ban (Workflow phân công).
/// Port 1:1 <c>Mst_EstablishAllocateETicket.cs</c> &amp; <c>TblMst_EstablishAllocateETicket</c>.
/// </summary>
public class MstEstablishAllocateETicket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string AllocateETCode { get; set; } = "";           // TblMst_EstablishAllocateETicket.AllocateETCode (PK nghiệp vụ)
    public string? NetworkID { get; set; }                     // Mst_EstablishAllocateETicket.cs:12
    public string DepartmentCode { get; set; } = "";           // Mst_EstablishAllocateETicket.cs:13 — Mã phòng ban
    public bool FlagAllocateEven { get; set; }                 // Mst_EstablishAllocateETicket.cs:14 — Phân bổ đều trong phòng ban
    public bool FlagAssignAgent { get; set; }                  // Mst_EstablishAllocateETicket.cs:15 — Chỉ định Agent cố định
    public bool FlagAllMissedCall { get; set; }                // Mst_EstablishAllocateETicket.cs:16 — Phân bổ tất cả cuộc gọi nhỡ
    public bool FlagActive { get; set; } = true;               // Mst_EstablishAllocateETicket.cs:17 — Trạng thái bật/tắt
    public string? Remark { get; set; }                        // Mst_EstablishAllocateETicket.cs:18 — Ghi chú
    public string? LogLUDTimeUTC { get; set; }                 // Mst_EstablishAllocateETicket.cs:19
    public string? LogLUBy { get; set; }                       // Mst_EstablishAllocateETicket.cs:20
    public string? AgentCode { get; set; }                     // Mst_EstablishAllocateETicket.cs:21 — Agent chỉ định
}

/// <summary>
/// Danh sách Agent tham gia tự động nhận phân bổ eTicket theo phòng ban.
/// Port 1:1 <c>Sys_UserAutoAssignTicket.cs</c>.
/// </summary>
public class SysUserAutoAssignTicket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string DepartmentCode { get; set; } = "";           // Sys_UserAutoAssignTicket.cs:11
    public string UserCode { get; set; } = "";                 // Sys_UserAutoAssignTicket.cs:12
    public string? NetworkID { get; set; }                     // Sys_UserAutoAssignTicket.cs:14
    public string? LogLUDTimeUTC { get; set; }                 // Sys_UserAutoAssignTicket.cs:15
    public string? LogLUBy { get; set; }                       // Sys_UserAutoAssignTicket.cs:16
    public string? su_UserName { get; set; }                   // Sys_UserAutoAssignTicket.cs:17 — Tên user
}

/// <summary>
/// Thiết lập nhắc việc &amp; kênh cảnh báo eTicket (WorkSetting).
/// Port 1:1 <c>Mst_EstablishRemindETicket.cs</c> &amp; <c>TblMst_EstablishRemindETicket</c>.
/// </summary>
public class MstEstablishRemindETicket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string EstablishID { get; set; } = "";              // Mst_EstablishRemindETicket.cs:11 — Mã thiết lập nhắc việc
    public string? NetworkID { get; set; }                     // Mst_EstablishRemindETicket.cs:13
    public bool FlagNotifySystem { get; set; } = true;         // Mst_EstablishRemindETicket.cs:14 — Thông báo hệ thống
    public bool FlagNotifyEmail { get; set; }                  // Mst_EstablishRemindETicket.cs:15 — Thông báo Email
    public bool FlagNotifySMS { get; set; }                    // Mst_EstablishRemindETicket.cs:16 — Thông báo SMS
    public bool FlagNotifyZalo { get; set; }                   // Mst_EstablishRemindETicket.cs:17 — Thông báo Zalo
    public string? SubFormCodeEmail { get; set; }              // Mst_EstablishRemindETicket.cs:18 — Mẫu email
    public string? SubFormCodeSMS { get; set; }                // Mst_EstablishRemindETicket.cs:19 — Mẫu SMS
    public string? SubFormCodeZalo { get; set; }               // Mst_EstablishRemindETicket.cs:20 — Mẫu Zalo
    public bool FlagActive { get; set; } = true;               // Mst_EstablishRemindETicket.cs:21
    public string? Remark { get; set; }                        // Mst_EstablishRemindETicket.cs:22
    public string? LogLUDTimeUTC { get; set; }                 // Mst_EstablishRemindETicket.cs:23
    public string? LogLUBy { get; set; }                       // Mst_EstablishRemindETicket.cs:24
}

/// <summary>
/// Danh sách Agent nhận thông báo nhắc việc eTicket.
/// Port 1:1 <c>Mst_EstablishReceiveNotifyETicket.cs</c>.
/// </summary>
public class MstEstablishReceiveNotifyETicket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string AgentCode { get; set; } = "";                // Mst_EstablishReceiveNotifyETicket.cs:12
    public string? su_UserName { get; set; }                   // Mst_EstablishReceiveNotifyETicket.cs:13
    public string? NetworkID { get; set; }                     // Mst_EstablishReceiveNotifyETicket.cs:14
    public string? Remark { get; set; }                        // Mst_EstablishReceiveNotifyETicket.cs:15
    public string? LogLUDTimeUTC { get; set; }                 // Mst_EstablishReceiveNotifyETicket.cs:16
    public string? LogLUBy { get; set; }                       // Mst_EstablishReceiveNotifyETicket.cs:17
}

public class RQ_Mst_EstablishAllocateETicket
{
    public MstEstablishAllocateETicket? Mst_EstablishAllocateETicket { get; set; }
    public List<SysUserAutoAssignTicket>? Lst_Sys_UserAutoAssignTicket { get; set; }
}

public class RT_Mst_EstablishAllocateETicket
{
    public List<MstEstablishAllocateETicket> Lst_Mst_EstablishAllocateETicket { get; set; } = [];
    public List<SysUserAutoAssignTicket> Lst_Sys_UserAutoAssignTicket { get; set; } = [];
}

public class RQ_Mst_EstablishRemindETicket
{
    public MstEstablishRemindETicket? Mst_EstablishRemindETicket { get; set; }
    public List<MstEstablishReceiveNotifyETicket>? Lst_Mst_EstablishReceiveNotifyETicket { get; set; }
}

public class RT_Mst_EstablishRemindETicket
{
    public List<MstEstablishRemindETicket> Lst_Mst_EstablishRemindETicket { get; set; } = [];
    public List<MstEstablishReceiveNotifyETicket> Lst_Mst_EstablishReceiveNotifyETicket { get; set; } = [];
}
