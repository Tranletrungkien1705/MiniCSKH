using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 1: Config_ViewETColumn / Config_EmailNotiCallNoRecord / ET_TicketRated / ET_TicketRemindWork / Cpn_SurveyTicketGen):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RQ_Config_ViewETColumn.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RQ_Config_EmailNotiCallNoRecord.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RT_ET_TicketRated.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblET_TicketRated, TblCpn_SurveyTicketGen)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.ETicket.cs & Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.ETicket.cs &amp; Error.idN.SkyCS.Master.cs.</summary>
public static class EtTicketConfigRatedErr
{
    public const string Config_ViewETColumn_Get = "ErridnSkyCS.Config_ViewETColumn_Get";
    public const string Config_ViewETColumn_Update = "ErridnSkyCS.Config_ViewETColumn_Update";
    public const string Config_ViewETColumn_Update_Input_MetaColumnTblNotFound = "ErridnSkyCS.Config_ViewETColumn_Update_Input_MetaColumnTblNotFound";
    public const string ConfigViewETColumnUpdate_InvalidInput = "ErridnSkyCS.ConfigViewETColumnUpdate_InvalidInput";

    public const string Config_EmailNotiCallNoRecord_Get = "ErridnSkyCS.Config_EmailNotiCallNoRecord_Get";
    public const string Config_EmailNotiCallNoRecord_Update = "ErridnSkyCS.Config_EmailNotiCallNoRecord_Update";
    public const string Config_EmailNotiCallNoRecord_Update_EmailNotiCallNoRecordTblNotFound = "ErridnSkyCS.Config_EmailNotiCallNoRecord_Update_EmailNotiCallNoRecordTblNotFound";
    public const string ConfigEmailNotiCallNoRecordUpdate_InvalidInput = "ErridnSkyCS.ConfigEmailNotiCallNoRecordUpdate_InvalidInput";

    public const string ET_TicketRated_CheckDB_TicketRatedNotFound = "ErridnSkyCS.ET_TicketRated_CheckDB_TicketRatedNotFound";
    public const string ET_TicketRated_CheckDB_TicketRatedExist = "ErridnSkyCS.ET_TicketRated_CheckDB_TicketRatedExist";
    public const string ET_TicketRated_Save = "ErridnSkyCS.ET_TicketRated_Save";
    public const string ET_TicketRated_Save_InvalidTicketID = "ErridnSkyCS.ET_TicketRated_Save_InvalidTicketID";
    public const string ET_TicketRated_Save_InvalidOrgID = "ErridnSkyCS.ET_TicketRated_Save_InvalidOrgID";
    public const string ET_TicketRated_Save_InvalidFlagRated = "ErridnSkyCS.ET_TicketRated_Save_InvalidFlagRated";

    public const string ET_TicketRemindWork_Add = "ErridnSkyCS.ET_TicketRemindWork_Add";
    public const string ET_TicketRemindWork_Add_InvalidTicketID = "ErridnSkyCS.ET_TicketRemindWork_Add_InvalidTicketID";
    public const string ET_TicketRemindWork_Add_InvalidAgentCode = "ErridnSkyCS.ET_TicketRemindWork_Add_InvalidAgentCode";
    public const string ET_TicketRemindWork_Notify_InvalidTicketID = "ErridnSkyCS.ET_TicketRemindWork_Notify_InvalidTicketID";

    public const string Cpn_SurveyTicket_Save_Cpn_SurveyTicketGenTblNotFound = "ErridnSkyCS.Cpn_SurveyTicket_Save_Cpn_SurveyTicketGenTblNotFound";
    public const string Cpn_SurveyTicketGen_GetForGenTKAuto = "ErridnSkyCS.Cpn_SurveyTicketGen_GetForGenTKAuto";
}

/// <summary>Cấu hình cột hiển thị màn hình eTicket. Port 1:1 <c>Config_ViewETColumn</c> (<c>RQ_Config_ViewETColumn.cs</c>).</summary>
public class ConfigViewETColumn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                    // Mã Network
    public string ColCodeSys { get; set; } = "";              // Mã cột hệ thống
    public string ColCode { get; set; } = "";                 // Mã cột nghiệp vụ
    public string ColCaption { get; set; } = "";              // Nhãn cột hiển thị
    public int OrderIdx { get; set; }                         // Thứ tự hiển thị
    public bool FlagIsShow { get; set; } = true;              // Cờ hiển thị cột
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Cấu hình Email cảnh báo cuộc gọi không có file ghi âm. Port 1:1 <c>Config_EmailNotiCallNoRecord</c>.</summary>
public class ConfigEmailNotiCallNoRecord : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                    // Mã Network
    public string EmailList { get; set; } = "";               // Danh sách Email nhận cảnh báo (phân cách ;)
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt ("1"/"0")
    public string? Remark { get; set; }                       // Ghi chú
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
    public string? CcEmailList { get; set; } // Danh sách Email CC
    public int ThresholdSeconds { get; set; } = 15; // Ngưỡng tối thiểu (giây)
    public int AlertIntervalMinutes { get; set; } = 60; // Chu kỳ gửi cảnh báo (phút)
    public string? QueueFilter { get; set; } // Lọc hàng đợi tổng đài
    public string? NotifyChannel { get; set; } // Kênh cảnh báo

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Đánh giá mức độ hài lòng / kiểm soát chất lượng eTicket. Port 1:1 <c>TblET_TicketRated</c> &amp; <c>RT_ET_TicketRated.cs</c>.</summary>
public class EtTicketRated : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Const.Main.cs:5609 — Mã eTicket
    public string SrcOrgID { get; set; } = "";                // Const.Main.cs:5610 (OrgID -> SrcOrgID)
    public int HstIdx { get; set; } = 1;                      // Const.Main.cs:5611 — Chỉ số lịch sử đánh giá
    public string? RatedJsonInfo { get; set; }                // Const.Main.cs:5612 — Thông tin JSON đánh giá
    public string? FrmSurveyCode { get; set; }                // Mã mẫu đánh giá
    public string FlagRated { get; set; } = "1";              // Cờ đã đánh giá ("1"/"0")
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Nhắc việc xử lý eTicket. Port 1:1 <c>ET_TicketRemindWork</c> (<c>Error.idN.SkyCS.Master.cs</c>).</summary>
public class EtTicketRemindWork : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Mã eTicket cần nhắc việc
    public string SrcOrgID { get; set; } = "";                // OrgID -> SrcOrgID
    public string AgentCode { get; set; } = "";               // Mã Agent nhận nhắc việc
    public string? RemindWork { get; set; }                   // Nội dung nhắc việc
    public string? RemindDTimeUTC { get; set; }               // Thời điểm nhắc việc (UTC)
    public bool FlagNotify { get; set; } = true;              // Cờ đã gửi thông báo nhắc việc
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Dữ liệu sinh eTicket tự động từ chiến dịch khảo sát. Port 1:1 <c>TblCpn_SurveyTicketGen</c>.</summary>
public class CpnSurveyTicketGen : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CpnSvTicketCode { get; set; } = "";         // Const.Main.cs:5634 — Mã chiến dịch khảo sát
    public string? mn_NNTFullName { get; set; }               // Const.Main.cs:5635 — Tên đơn vị/NNT
    public string? md_DepartmentName { get; set; }            // Const.Main.cs:5636 — Tên phòng ban
    public string? su_UserName { get; set; }                  // Const.Main.cs:5637 — Tên người dùng/Agent
    public string TicketID { get; set; } = "";                // Const.Main.cs:5638 — Mã eTicket được sinh
    public string? RespondDTimeUTC { get; set; }              // Const.Main.cs:5639 — Thời điểm phản hồi UTC
}
