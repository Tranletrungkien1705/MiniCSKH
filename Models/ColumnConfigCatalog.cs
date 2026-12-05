using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 3: Mst_CampaignColumnConfig / Mst_TicketColumnConfig / Mst_ColumnConfigGroup / Mst_ContactChannel / Mst_SatisfactionRating):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_CampaignColumnConfig, TblMst_TicketColumnConfig, TblMst_ColumnConfigGroup)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RT_Mst_ColumnConfigGroup.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class ColumnConfigCatalogErr
{
    public const string Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound = "ErridnSkyCS.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound";
    public const string Mst_CampaignColumnConfig_CheckDB_CampaignColCfgExist = "ErridnSkyCS.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgExist";
    public const string Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgCode = "ErridnSkyCS.Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgCode";
    public const string Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgName = "ErridnSkyCS.Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgName";

    public const string Mst_ContactChannel_Save_InvalidContactChannel = "ErridnSkyCS.Mst_ContactChannel_Save_InvalidContactChannel";
    public const string Mst_ContactChannel_Save_InvalidAgentContactChannelName = "ErridnSkyCS.Mst_ContactChannel_Save_InvalidAgentContactChannelName";
    public const string Mst_ContactChannel_Save_InvalidCustomerContactChannelName = "ErridnSkyCS.Mst_ContactChannel_Save_InvalidCustomerContactChannelName";
    public const string Mst_ContactChannel_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_ContactChannel_Save_InvalidFlagUseType";
    public const string Mst_ContactChannel_Get = "ErridnSkyCS.Mst_ContactChannel_Get";

    public const string Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingNotFound = "ErridnSkyCS.Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingNotFound";
    public const string Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingExist = "ErridnSkyCS.Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingExist";
    public const string Mst_SatisfactionRating_Get = "ErridnSkyCS.Mst_SatisfactionRating_Get";
}

/// <summary>Cấu hình cột dữ liệu chiến dịch. Port 1:1 <c>TblMst_CampaignColumnConfig</c> (Const.Main.cs:4396).</summary>
public class MstCampaignColumnConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignColCfgCodeSys { get; set; } = "";   // Const.Main.cs:4398
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4399 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Const.Main.cs:4400
    public string CampaignColCfgCode { get; set; } = "";      // Const.Main.cs:4401
    public string? CampaignColCfgDataType { get; set; }       // Const.Main.cs:4402
    public string CampaignColCfgName { get; set; } = "";      // Const.Main.cs:4403
    public string? CampaignColCfgDateUse { get; set; }        // Const.Main.cs:4404
    public string? JsonListOption { get; set; }               // Const.Main.cs:4405
    public string FlagIsDynamic { get; set; } = "1";          // Const.Main.cs:4406
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4407
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4408
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4409

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Cấu hình cột dữ liệu eTicket. Port 1:1 <c>TblMst_TicketColumnConfig</c> (Const.Main.cs:4929).</summary>
public class MstTicketColumnConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketColCfgCodeSys { get; set; } = "";     // Const.Main.cs:4931
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4932 (OrgID -> SrcOrgID)
    public string TicketColCfgCode { get; set; } = "";        // Const.Main.cs:4933
    public string? NetworkID { get; set; }                    // Const.Main.cs:4934
    public string? TicketColCfgDataType { get; set; }         // Const.Main.cs:4935
    public string TicketColCfgName { get; set; } = "";        // Const.Main.cs:4936
    public string? TicketColCfgDateUse { get; set; }          // Const.Main.cs:4937
    public string? JsonListOption { get; set; }               // Const.Main.cs:4938
    public string FlagCheckDuplicate { get; set; } = "0";     // Const.Main.cs:4939
    public string FlagCheckRequire { get; set; } = "0";       // Const.Main.cs:4940
    public string FlagIsDynamic { get; set; } = "1";          // Const.Main.cs:4941
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4942
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4943
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4944
}

/// <summary>Nhóm cấu hình cột dữ liệu. Port 1:1 <c>TblMst_ColumnConfigGroup</c> (Const.Main.cs:4097).</summary>
public class MstColumnConfigGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ColumnConfigGrpCode { get; set; } = "";     // Const.Main.cs:4099
    public string ColumnGrpName { get; set; } = "";           // Const.Main.cs:4100
    public string? ColumnGrpFormat { get; set; }              // Const.Main.cs:4101
    public string? ColumnGrpDesc { get; set; }                // Const.Main.cs:4102
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4103
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4104 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Const.Main.cs:4105
}

/// <summary>Kênh liên hệ khách hàng. Port 1:1 <c>Mst_ContactChannel</c> (Error.idN.SkyCS.Master.cs).</summary>
public class MstContactChannel : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string ContactChannel { get; set; } = "";          // Mã kênh liên hệ
    public string? NetworkID { get; set; }                    // Mã Network
    public string AgentContactChannelName { get; set; } = ""; // Tên hiển thị cho Agent
    public string CustomerContactChannelName { get; set; } = ""; // Tên hiển thị cho Khách hàng
    public string FlagUseType { get; set; } = "ALL";          // Loại sử dụng (ALL/USETYPE1/USETYPE2)
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? Remark { get; set; }                       // Ghi chú
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Danh mục mức đánh giá hài lòng. Port 1:1 <c>Mst_SatisfactionRating</c> (Error.idN.SkyCS.Master.cs).</summary>
public class MstSatisfactionRating : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SatisfactionRatingCode { get; set; } = "";  // Mã mức đánh giá (VD: VERY_GOOD)
    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                    // Mã Network
    public string SatisfactionRatingName { get; set; } = "";  // Tên mức đánh giá
    public int RatingScore { get; set; } = 5;                 // Điểm đánh giá (1..5)
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}
