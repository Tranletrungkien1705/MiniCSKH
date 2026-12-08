using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 8: Map_UserInNotifyType / Map_BizCol_CustomerCol / Map_Network_SysOutSide):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Map_UserInNotifyType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Map_BizCol_CustomerCol.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Map_Network_SysOutSide.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.BE.cs (NotifyType)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs, Error.idN.SkyCS.OmniChannel.cs, Error.idN.TVANMasterServer.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số NotifyType chuẩn Const.Main.BE.cs:1541-1572.</summary>
public static class NotifyTypeConst
{
    public static readonly (string Code, string Name)[] AllNotifyTypes =
    [
        ("ETicketCreated", "Tạo mới eTicket"),
        ("ETicketClosed", "Đóng eTicket"),
        ("ETicketTransfer", "Chuyển xử lý eTicket"),
        ("ETicketRemindWork", "Nhắc việc eTicket"),
        ("ETTicketSLARemind", "Cảnh báo SLA eTicket"),
        ("CpnSurveyTicketRemind", "Nhắc khảo sát eTicket"),
        ("CallSurvey", "Khảo sát cuộc gọi"),
        ("InvoiceIssued", "Phát hành hóa đơn"),
        ("ContractSent", "Gửi hợp đồng"),
        ("ApprovalsCreated", "Yêu cầu phê duyệt")
    ];
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs, OmniChannel.cs, TVANMasterServer.Cloud.cs.</summary>
public static class NotifyIntegrationMapErr
{
    public const string Sys_User_Create_InvalidInput = "ErridnSkyCS.Sys_User_Create_InvalidInput";
    public const string Sys_User_Update_InvalidInput = "ErridnSkyCS.Sys_User_Update_InvalidInput";

    public const string Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColNotFound = "ErridnSkyCS.Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColNotFound";
    public const string Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColExist = "ErridnSkyCS.Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColExist";
    public const string Map_BizCol_CustomerCol_Save_InvalidInput = "ErridnSkyCS.Map_BizCol_CustomerCol_Save_InvalidInput";
    public const string Map_BizCol_CustomerCol_Create_InvalidInput = "ErridnSkyCS.Map_BizCol_CustomerCol_Create_InvalidInput";
    public const string Map_BizCol_CustomerCol_Update_InvalidInput = "ErridnSkyCS.Map_BizCol_CustomerCol_Update_InvalidInput";
    public const string Map_BizCol_CustomerCol_Delete_InvalidInput = "ErridnSkyCS.Map_BizCol_CustomerCol_Delete_InvalidInput";

    public const string Map_Network_SysOutSide_CheckDB_NetworkSysOutSideNotFound = "ErridnSkyCS.Map_Network_SysOutSide_CheckDB_NetworkSysOutSideNotFound";
    public const string Map_Network_SysOutSide_CheckDB_NetworkSysOutSideExist = "ErridnSkyCS.Map_Network_SysOutSide_CheckDB_NetworkSysOutSideExist";
    public const string Map_Network_SysOutSide_GetBySysOS = "ErridnSkyCS.Map_Network_SysOutSide_GetBySysOS";
}

/// <summary>
/// Ma trận phân quyền nhận thông báo theo User và Loại thông báo. Port 1:1 <c>Map_UserInNotifyType.cs</c>.
/// </summary>
public class MapUserInNotifyType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // Map_UserInNotifyType.cs:11
    public string NotifyType { get; set; } = "";              // Map_UserInNotifyType.cs:12
    public bool FlagNotify { get; set; } = true;              // Map_UserInNotifyType.cs:13
    public string? LogLUDTimeUTC { get; set; }                // Map_UserInNotifyType.cs:14
    public string? LogLUBy { get; set; }                      // Map_UserInNotifyType.cs:15
    public string? UserName { get; set; } // Họ tên chuyên viên
    public string? DepartmentCode { get; set; } // Phòng ban
    public bool ChannelEmail { get; set; } = true; // Gửi qua Email
    public bool ChannelZalo { get; set; } = true; // Gửi qua Zalo OA
    public bool ChannelWebPush { get; set; } = true; // Thông báo trên Web SPA
    public string? PriorityFilter { get; set; } // Ngưỡng ưu tiên nhận tin
}

/// <summary>
/// Ánh xạ cột nghiệp vụ (OmniChannel/BizCol) ↔ cột khách hàng động. Port 1:1 <c>Map_BizCol_CustomerCol.cs</c>.
/// </summary>
public class MapBizColCustomerCol : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BizType { get; set; } = "";                 // Map_BizCol_CustomerCol.cs:11
    public string BizCol { get; set; } = "";                  // Map_BizCol_CustomerCol.cs:12
    public string? SrcOrgID { get; set; }                     // Map_BizCol_CustomerCol.cs:13 (OrgID -> SrcOrgID)
    public string ColCodeSys { get; set; } = "";              // Map_BizCol_CustomerCol.cs:14
    public string? NetworkID { get; set; }                    // Map_BizCol_CustomerCol.cs:15
    public string FlagActive { get; set; } = "1";             // Map_BizCol_CustomerCol.cs:16
    public string? LogLUDTimeUTC { get; set; }                // Map_BizCol_CustomerCol.cs:17
    public string? LogLUBy { get; set; }                      // Map_BizCol_CustomerCol.cs:18
    public string? mbt_BizType { get; set; }                  // Map_BizCol_CustomerCol.cs:20
    public string? mbt_BizTypeName { get; set; }              // Map_BizCol_CustomerCol.cs:21
    public string? mbc_BizType { get; set; }                  // Map_BizCol_CustomerCol.cs:22
    public string? mbc_BizCol { get; set; }                   // Map_BizCol_CustomerCol.cs:23
    public string? mbc_BizColType { get; set; }               // Map_BizCol_CustomerCol.cs:24
    public string? mbc_BizColName { get; set; }               // Map_BizCol_CustomerCol.cs:25
    public string? mdmc_OrgID { get; set; }                   // Map_BizCol_CustomerCol.cs:26
    public string? mdmc_ColCodeSys { get; set; }              // Map_BizCol_CustomerCol.cs:27
    public string? mdmc_ColCaption { get; set; }              // Map_BizCol_CustomerCol.cs:28

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Ánh xạ Network ↔ Hệ thống tích hợp ngoài (SysOutSide). Port 1:1 <c>Map_Network_SysOutSide.cs</c>.
/// </summary>
public class MapNetworkSysOutSide : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string NetworkID { get; set; } = "";               // Map_Network_SysOutSide.cs:11
    public string SysOSCode { get; set; } = "";               // Map_Network_SysOutSide.cs:13
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? SysOSName { get; set; } // Tên hệ thống tích hợp ngoài
    public string? IntegrationType { get; set; } // Giao thức kết nối
    public string? BaseEndpointUrl { get; set; } // Địa chỉ Endpoint API
    public string? SyncDirection { get; set; } // Chiều đồng bộ
    public int RetryMaxCount { get; set; } = 3; // Số lần thử lại tối đa
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}
