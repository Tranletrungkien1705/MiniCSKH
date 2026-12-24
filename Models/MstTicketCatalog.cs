namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 6 — Cụm 3: Mst_TicketStatus / Mst_TicketPriority / Mst_TicketSource):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_TicketStatus.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_TicketStatus, TblMst_TicketPriority, TblMst_TicketSource)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_TicketStatus_*, Mst_TicketPriority_*, Mst_TicketSource_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs cho Status/Priority/Source.</summary>
public static class MstTicketCatalogErr
{
    // Mst_TicketStatus
    public const string Mst_TicketStatus_CheckDB_TicketStatusNotFound = "ErridnSkyCS.Mst_TicketStatus_CheckDB_TicketStatusNotFound";
    public const string Mst_TicketStatus_CheckDB_TicketStatusExist = "ErridnSkyCS.Mst_TicketStatus_CheckDB_TicketStatusExist";
    public const string Mst_TicketStatus_Save_InvalidTicketStatus = "ErridnSkyCS.Mst_TicketStatus_Save_InvalidTicketStatus";
    public const string Mst_TicketStatus_Save_InvalidAgentTicketStatusName = "ErridnSkyCS.Mst_TicketStatus_Save_InvalidAgentTicketStatusName";
    public const string Mst_TicketStatus_Save_InvalidCustomerTicketStatusName = "ErridnSkyCS.Mst_TicketStatus_Save_InvalidCustomerTicketStatusName";
    public const string Mst_TicketStatus_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_TicketStatus_Save_InvalidFlagUseType";

    // Mst_TicketPriority
    public const string Mst_TicketPriority_CheckDB_TicketPriorityNotFound = "ErridnSkyCS.Mst_TicketPriority_CheckDB_TicketPriorityNotFound";
    public const string Mst_TicketPriority_CheckDB_TicketPriorityExist = "ErridnSkyCS.Mst_TicketPriority_CheckDB_TicketPriorityExist";
    public const string Mst_TicketPriority_Save_InvalidTicketPriority = "ErridnSkyCS.Mst_TicketPriority_Save_InvalidTicketPriority";
    public const string Mst_TicketPriority_Save_InvalidAgentTicketPriorityName = "ErridnSkyCS.Mst_TicketPriority_Save_InvalidAgentTicketPriorityName";
    public const string Mst_TicketPriority_Save_InvalidCustomerTicketPriorityName = "ErridnSkyCS.Mst_TicketPriority_Save_InvalidCustomerTicketPriorityName";
    public const string Mst_TicketPriority_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_TicketPriority_Save_InvalidFlagUseType";

    // Mst_TicketSource
    public const string Mst_TicketSource_CheckDB_TicketSourceNotFound = "ErridnSkyCS.Mst_TicketSource_CheckDB_TicketSourceNotFound";
    public const string Mst_TicketSource_CheckDB_TicketSourceExist = "ErridnSkyCS.Mst_TicketSource_CheckDB_TicketSourceExist";
    public const string Mst_TicketSource_Save_InvalidTicketSource = "ErridnSkyCS.Mst_TicketSource_Save_InvalidTicketSource";
    public const string Mst_TicketSource_Save_InvalidAgentTicketSourceName = "ErridnSkyCS.Mst_TicketSource_Save_InvalidAgentTicketSourceName";
    public const string Mst_TicketSource_Save_InvalidCustomerTicketSourceName = "ErridnSkyCS.Mst_TicketSource_Save_InvalidCustomerTicketSourceName";
    public const string Mst_TicketSource_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_TicketSource_Save_InvalidFlagUseType";
}

/// <summary>Trạng thái eTicket. Port 1:1 <c>Mst_TicketStatus.cs</c> &amp; <c>TblMst_TicketStatus</c>.</summary>
public class MstTicketStatus : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                          // Mst_TicketStatus.cs:11
    public string TicketStatus { get; set; } = "";              // Mst_TicketStatus.cs:12 (PK nghiệp vụ)
    public string? NetworkID { get; set; }                      // Mst_TicketStatus.cs:13
    public string AgentTicketStatusName { get; set; } = "";     // Mst_TicketStatus.cs:14
    public string CustomerTicketStatusName { get; set; } = "";  // Mst_TicketStatus.cs:15
    public string FlagUseType { get; set; } = MstTicketConst.USE_TYPE1; // Mst_TicketStatus.cs:16
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // Mst_TicketStatus.cs:17
    public string? Remark { get; set; }                         // Mst_TicketStatus.cs:18
    public string? LogLUDTimeUTC { get; set; }                  // Mst_TicketStatus.cs:19
    public string? LogLUBy { get; set; }                        // Mst_TicketStatus.cs:20

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}

/// <summary>Mức độ ưu tiên eTicket. Port 1:1 <c>TblMst_TicketPriority</c> (Const.Main.cs:5033).</summary>
public class MstTicketPriority : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                          // TblMst_TicketPriority.OrgID
    public string TicketPriority { get; set; } = "";            // TblMst_TicketPriority.TicketPriority (PK nghiệp vụ)
    public string? NetworkID { get; set; }                      // TblMst_TicketPriority.NetworkID
    public string AgentTicketPriorityName { get; set; } = "";   // TblMst_TicketPriority.AgentTicketPriorityName
    public string CustomerTicketPriorityName { get; set; } = ""; // TblMst_TicketPriority.CustomerTicketPriorityName
    public string FlagUseType { get; set; } = MstTicketConst.USE_TYPE1; // TblMst_TicketPriority.FlagUseType
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // TblMst_TicketPriority.FlagActive
    public string? Remark { get; set; }                         // TblMst_TicketPriority.Remark
    public string? LogLUDTimeUTC { get; set; }                  // TblMst_TicketPriority.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                        // TblMst_TicketPriority.LogLUBy

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}

/// <summary>Nguồn tiếp nhận eTicket. Port 1:1 <c>TblMst_TicketSource</c> (Const.Main.cs:5005).</summary>
public class MstTicketSource : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                          // TblMst_TicketSource.OrgID
    public string TicketSource { get; set; } = "";              // TblMst_TicketSource.TicketSource (PK nghiệp vụ)
    public string? NetworkID { get; set; }                      // TblMst_TicketSource.NetworkID
    public string AgentTicketSourceName { get; set; } = "";     // TblMst_TicketSource.AgentTicketSourceName
    public string CustomerTicketSourceName { get; set; } = "";  // TblMst_TicketSource.CustomerTicketSourceName
    public string FlagUseType { get; set; } = MstTicketConst.USE_TYPE1; // TblMst_TicketSource.FlagUseType
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // TblMst_TicketSource.FlagActive
    public string? Remark { get; set; }                         // TblMst_TicketSource.Remark
    public string? LogLUDTimeUTC { get; set; }                  // TblMst_TicketSource.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                        // TblMst_TicketSource.LogLUBy

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}
