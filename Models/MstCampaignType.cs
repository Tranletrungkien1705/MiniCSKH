namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 6 — Cụm 5: Mst_CampaignType):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_CampaignType)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RT_Mst_CampaignType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/ModelsUI/Mst_CampaignTypeSearch.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_CampaignType_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_CampaignType_*).</summary>
public static class MstCampaignTypeErr
{
    public const string Mst_CampaignType_CheckDB_CampaignTypeCodeNotFound = "ErridnSkyCS.Mst_CampaignType_CheckDB_CampaignTypeCodeNotFound";
    public const string Mst_CampaignType_CheckDB_CampaignTypeCodeExist = "ErridnSkyCS.Mst_CampaignType_CheckDB_CampaignTypeCodeExist";
    public const string Mst_CampaignType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_CampaignType_CheckDB_FlagActiveNotMatched";
    public const string Mst_CampaignType_Save_InvalidCampaignTypeCode = "ErridnSkyCS.Mst_CampaignType_Save_InvalidCampaignTypeCodeCode";
    public const string Mst_CampaignType_Save_InvalidCampaignTypeName = "ErridnSkyCS.Mst_CampaignType_Save_InvalidCampaignTypeName";
    public const string Mst_CampaignType_Save_Input_CampaignTypeCodeUsedInCampaign = "ErridnSkyCS.Mst_CampaignType_Save_Input_CampaignTypeCodeUsedInCampaign";
    public const string Mst_CampaignType_Create_InvalidInput = "ErridnSkyCS.Mst_CampaignType_Create_InvalidInput";
    public const string Mst_CampaignType_Update_InvalidInput = "ErridnSkyCS.Mst_CampaignType_Update_InvalidInput";
    public const string Mst_CampaignType_Delete_InvalidInput = "ErridnSkyCS.Mst_CampaignType_Delete_InvalidInput";
}

/// <summary>Loại chiến dịch CSKH. Port 1:1 <c>TblMst_CampaignType</c> (Const.Main.cs:4412).</summary>
public class MstCampaignType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignTypeCode { get; set; } = "";          // TblMst_CampaignType.CampaignTypeCode (PK nghiệp vụ)
    public string? OrgID { get; set; }                          // TblMst_CampaignType.OrgID
    public string? NetworkID { get; set; }                      // TblMst_CampaignType.NetworkID
    public string CampaignTypeName { get; set; } = "";          // TblMst_CampaignType.CampaignTypeName
    public string? CampaignTypeDesc { get; set; }               // TblMst_CampaignType.CampaignTypeDesc
    public string? Remark { get; set; }                         // TblMst_CampaignType.Remark
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // TblMst_CampaignType.FlagActive
    public string? LogLUDTimeUTC { get; set; }                  // TblMst_CampaignType.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                        // TblMst_CampaignType.LogLUBy

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}
