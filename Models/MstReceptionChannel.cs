namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 6 — Cụm 4: Mst_ReceptionChannel):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_ReceptionChannel.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_ReceptionChannel)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_ReceptionChannel_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_ReceptionChannel_*).</summary>
public static class MstReceptionChannelErr
{
    public const string Mst_ReceptionChannel_CheckDB_ReceptionChannelNotFound = "ErridnSkyCS.Mst_ReceptionChannel_CheckDB_ReceptionChannelNotFound";
    public const string Mst_ReceptionChannel_CheckDB_ReceptionChannelExist = "ErridnSkyCS.Mst_ReceptionChannel_CheckDB_ReceptionChannelExist";
    public const string Mst_ReceptionChannel_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_ReceptionChannel_CheckDB_FlagActiveNotMatched";
    public const string Mst_ReceptionChannel_Save_InvalidReceptionChannel = "ErridnSkyCS.Mst_ReceptionChannel_Save_InvalidReceptionChannel";
    public const string Mst_ReceptionChannel_Save_InvalidAgentReceptionChannelName = "ErridnSkyCS.Mst_ReceptionChannel_Save_InvalidAgentReceptionChannelName";
    public const string Mst_ReceptionChannel_Save_InvalidCustomerReceptionChannelName = "ErridnSkyCS.Mst_ReceptionChannel_Save_InvalidCustomerReceptionChannelName";
    public const string Mst_ReceptionChannel_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_ReceptionChannel_Save_InvalidFlagUseType";
}

/// <summary>Kênh tiếp nhận đa kênh. Port 1:1 <c>Mst_ReceptionChannel.cs</c> &amp; <c>TblMst_ReceptionChannel</c>.</summary>
public class MstReceptionChannel : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                              // Mst_ReceptionChannel.cs:11
    public string ReceptionChannel { get; set; } = "";              // Mst_ReceptionChannel.cs:12 (PK nghiệp vụ)
    public string? NetworkID { get; set; }                          // Mst_ReceptionChannel.cs:13
    public string AgentReceptionChannelName { get; set; } = "";     // Mst_ReceptionChannel.cs:14
    public string CustomerReceptionChannelName { get; set; } = "";  // Mst_ReceptionChannel.cs:15
    public string FlagUseType { get; set; } = MstTicketConst.USE_TYPE1; // Mst_ReceptionChannel.cs:16
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // Mst_ReceptionChannel.cs:17
    public string? Remark { get; set; }                             // Mst_ReceptionChannel.cs:18
    public string? LogLUDTimeUTC { get; set; }                      // Mst_ReceptionChannel.cs:19
    public string? LogLUBy { get; set; }                            // Mst_ReceptionChannel.cs:20

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}
