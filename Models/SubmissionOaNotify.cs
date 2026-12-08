using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 6: Biểu mẫu & OA/ZNS):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Mst_SubmissionFormMessage.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Mst_SubmissionFormZNS.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/NSGate/Mst_OA.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_ManageNotify.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.OmniChannel.cs & Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.OmniChannel.cs &amp; Error.idN.SkyCS.Master.cs.</summary>
public static class SubmissionOaNotifyErr
{
    public const string Mst_SubmissionForm_CheckDB_SubFormCodeNotFound = "ErridnSkyCS.Mst_SubmissionForm_CheckDB_SubFormCodeNotFound";
    public const string Mst_SubmissionForm_CheckDB_SubFormCodeExist = "ErridnSkyCS.Mst_SubmissionForm_CheckDB_SubFormCodeExist";
    public const string Mst_SubmissionForm_SaveX_InvalidSubFormCode = "ErridnSkyCS.Mst_SubmissionForm_SaveX_InvalidSubFormCode";
    public const string Mst_SubmissionFormZNS_Save_Mst_SubmissionFormNotFound = "ErridnSkyCS.Mst_SubmissionFormZNS_Save_Mst_SubmissionFormNotFound";
    public const string Mst_SubmissionForm_Save_Mst_SubmissionFormMessageNotFound = "ErridnSkyCS.Mst_SubmissionForm_Save_Mst_SubmissionFormMessageNotFound";
    public const string Mst_SubmissionForm_Save_InvalidInput = "ErridnSkyCS.Mst_SubmissionForm_Save_InvalidInput";

    public const string MstSv_Mst_OA_GetByOAIDX = "ErridnSkyCS.MstSv_Mst_OA_GetByOAIDX";
    public const string Mst_Channel_Save_Mst_OANotFound = "ErridQContract.Mst_Channel_Save_Mst_OANotFound";

    public const string Mst_EstablishReceiveNotifyETicket_Save_InvalidInput = "ErridnSkyCS.Mst_EstablishReceiveNotifyETicket_Save_InvalidInput";
    public const string Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode = "ErridnSkyCS.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode";
}

/// <summary>
/// Mẫu nội dung thông điệp gửi (Email/SMS/Zalo). Port 1:1 <c>Mst_SubmissionFormMessage.cs</c>.
/// </summary>
public class MstSubmissionFormMessage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SubFormCode { get; set; } = "";             // Mst_SubmissionFormMessage.cs:11 — Mã mẫu
    public string Message { get; set; } = "";                 // Mst_SubmissionFormMessage.cs:12 — Nội dung mẫu
    public string? SubTitle { get; set; }                     // Mst_SubmissionFormMessage.cs:13 — Tiêu đề mẫu
    public string FlagActive { get; set; } = "1";             // Mst_SubmissionFormMessage.cs:14
    public string? LogLUDTimeUTC { get; set; }                // Mst_SubmissionFormMessage.cs:15
    public string? LogLUBy { get; set; }                      // Mst_SubmissionFormMessage.cs:16
    public string? SubTitleSend { get; set; }                 // Mst_SubmissionFormMessage.cs:19 — Tiêu đề gửi
    public string? MessageSend { get; set; }                  // Mst_SubmissionFormMessage.cs:20 — Nội dung gửi
    public string? EmailFrom { get; set; }                    // Mst_SubmissionFormMessage.cs:22 — Email từ
    public string? EmailTo { get; set; }                      // Mst_SubmissionFormMessage.cs:23 — Email đến
}

/// <summary>
/// Tham số ánh xạ biểu mẫu Zalo ZNS. Port 1:1 <c>Mst_SubmissionFormZNS.cs</c>.
/// </summary>
public class MstSubmissionFormZns : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SubFormCode { get; set; } = "";             // Mst_SubmissionFormZNS.cs:11 — Mã mẫu
    public string ParamSFCodeZNS { get; set; } = "";          // Mst_SubmissionFormZNS.cs:12 — Tham số Zalo ZNS
    public string? SourceDataType { get; set; }               // Mst_SubmissionFormZNS.cs:13 — Nguồn dữ liệu
    public string? ParamSFCode { get; set; }                  // Mst_SubmissionFormZNS.cs:14 — Mã tham số hệ thống
    public string? ParamValue { get; set; }                   // Mst_SubmissionFormZNS.cs:15 — Giá trị mặc định
    public string? ParamSFName { get; set; }                  // Mst_SubmissionFormZNS.cs:16
    public string? ParamSFType { get; set; }                  // Mst_SubmissionFormZNS.cs:17
    public string FlagActive { get; set; } = "1";             // Mst_SubmissionFormZNS.cs:18
    public string? LogLUDTimeUTC { get; set; }                // Mst_SubmissionFormZNS.cs:19
    public string? LogLUBy { get; set; }                      // Mst_SubmissionFormZNS.cs:20
}

/// <summary>
/// Tài khoản Zalo Official Account (NSGate). Port 1:1 <c>Mst_OA.cs</c>.
/// </summary>
public class MstOa : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string OAID { get; set; } = "";                    // Mst_OA.cs:11
    public string OAName { get; set; } = "";                  // Mst_OA.cs:12
    public string? OAAvatar { get; set; }                     // Mst_OA.cs:13
    public string FlagActive { get; set; } = "1";             // Mst_OA.cs:14
    public string? LogLUDTimeUTC { get; set; }                // Mst_OA.cs:15
    public string? LogLUBy { get; set; }                      // Mst_OA.cs:16
    public string? OaType { get; set; } // Loại tài khoản OA
    public string? AppId { get; set; } // Mã ứng dụng tích hợp
    public int FollowerCount { get; set; } = 0; // Số người theo dõi
    public int ZnsTemplateCount { get; set; } = 0; // Số mẫu ZNS đã duyệt
    public string? WebhookStatus { get; set; } // Trạng thái Webhook

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Người quản trị nhận thông báo hệ thống. Port 1:1 <c>Mst_ManageNotify.cs</c>.
/// </summary>
public class MstManageNotify : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // Mst_ManageNotify.cs:11
    public string UserName { get; set; } = "";                // Mst_ManageNotify.cs:12
    public string? LogLUDTimeUTC { get; set; }                // Mst_ManageNotify.cs:13
    public string? LogLUBy { get; set; }                      // Mst_ManageNotify.cs:14
    public string? UserEmail { get; set; } // Email nhận thông báo
    public string? DepartmentCode { get; set; } // Phòng ban
    public string? NotifyChannels { get; set; } // Kênh nhận cảnh báo
    public bool ReceiveSlaBreach { get; set; } = true; // Cảnh báo vi phạm SLA
    public bool ReceiveMissedCall { get; set; } = true; // Cảnh báo cuộc gọi nhỡ
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}
