using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 2: ET_TicketOrg / ET_TicketOrgFollow / ET_Ticket_TalkTime / ET_TicketMessageCall):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_TicketOrg.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_TicketOrgFollow.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_Ticket_TalkTime.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_TicketMessageCall.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (ET_Ticket_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (ET_Ticket_*).</summary>
public static class EtTicketOrgErr
{
    public const string ET_Ticket_Get = "ErridnSkyCS.ET_Ticket_Get";
    public const string ET_Ticket_Save_InvalidTicketIDCode = "ErridnSkyCS.ET_Ticket_Save_InvalidTicketIDCode";
    public const string ET_Ticket_Save_InvalidOrgID = "ErridnSkyCS.ET_Ticket_Save_InvalidOrgID";
    public const string ET_Ticket_Save_Input_ETTicketOrgFollowTblNotFound = "ErridnSkyCS.ET_Ticket_Save_Input_ETTicketOrgFollowTblNotFound";
    public const string ET_Ticket_Save_InvalidOrgIDFollow = "ErridnSkyCS.ET_Ticket_Save_InvalidOrgIDFollow";
    public const string ET_Ticket_GetTalkTime = "ErridnSkyCS.ET_Ticket_GetTalkTime";
    public const string ET_Ticket_Create_InvalidInput = "ErridnSkyCS.ET_Ticket_Create_InvalidInput";
    public const string ET_Ticket_Update_InvalidInput = "ErridnSkyCS.ET_Ticket_Update_InvalidInput";
}

/// <summary>
/// Đơn vị/Tổ chức xử lý eTicket. Port 1:1 <c>ET_TicketOrg.cs</c>.
/// </summary>
public class EtTicketOrg : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // ET_TicketOrg.cs:11 — Mã eTicket
    public string SrcOrgID { get; set; } = "";                // ET_TicketOrg.cs:12 (OrgID -> SrcOrgID)
    public string? NNTFullName { get; set; }                  // ET_TicketOrg.cs:13 — Tên đơn vị NNT
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? TicketName { get; set; } // Tiêu đề eTicket
    public string? OrgRole { get; set; } // Vai trò phối hợp
    public string? DepartmentCode { get; set; } // Phòng ban xử lý
    public string? HandlerAgentCode { get; set; } // Chuyên viên đầu mối
    public string? CoordStatus { get; set; } // Trạng thái phối hợp
    public string? Remark { get; set; } // Ghi chú phối hợp
}

/// <summary>
/// Đơn vị theo dõi eTicket. Port 1:1 <c>ET_TicketOrgFollow.cs</c>.
/// </summary>
public class EtTicketOrgFollow : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Mã eTicket liên kết
    public string SrcOrgID { get; set; } = "";                // ET_TicketOrgFollow.cs:11 (OrgID -> SrcOrgID)
    public string? NNTFullName { get; set; }                  // Tên đơn vị hiển thị
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Tổng thời gian đàm thoại (giây) gắn với eTicket. Port 1:1 <c>ET_Ticket_TalkTime.cs</c>.
/// </summary>
public class EtTicketTalkTime : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // ET_Ticket_TalkTime.cs:11 — Mã eTicket
    public int TalkTime { get; set; }                         // ET_Ticket_TalkTime.cs:12 — Thời gian đàm thoại (giây)
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Chi tiết cuộc gọi phát sinh trong luồng xử lý eTicket. Port 1:1 <c>ET_TicketMessageCall.cs</c>.
/// </summary>
public class EtTicketMessageCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Mã eTicket liên kết
    public string CallID { get; set; } = "";                  // ET_TicketMessageCall.cs:11
    public string? CallType { get; set; }                     // ET_TicketMessageCall.cs:12
    public string? State { get; set; }                        // ET_TicketMessageCall.cs:13
    public string? FromNumber { get; set; }                   // ET_TicketMessageCall.cs:14
    public string? ToNumber { get; set; }                     // ET_TicketMessageCall.cs:15
    public int TalkTime { get; set; }                         // ET_TicketMessageCall.cs:16
    public string? TalkDTime { get; set; }                    // ET_TicketMessageCall.cs:17
    public string? TalkLocalDTimeFrom { get; set; }           // ET_TicketMessageCall.cs:18
    public string? TalkLocalDTimeTo { get; set; }             // ET_TicketMessageCall.cs:19
    public string? AgentName { get; set; }                    // ET_TicketMessageCall.cs:20
    public string? RecFilePath { get; set; }                  // ET_TicketMessageCall.cs:21
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}
