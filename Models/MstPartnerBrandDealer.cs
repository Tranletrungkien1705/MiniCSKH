namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 6: Mst_PartnerType / Mst_Brand / Mst_Dealer):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_PartnerType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Brand.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Dealer.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_PartnerType_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_PartnerType_*).</summary>
public static class MstPartnerDealerErr
{
    public const string Mst_PartnerType_CheckDB_PartnerTypeNotFound = "ErridnSkyCS.Mst_PartnerType_CheckDB_PartnerTypeNotFound";
    public const string Mst_PartnerType_CheckDB_PartnerTypeExist = "ErridnSkyCS.Mst_PartnerType_CheckDB_PartnerTypeExist";
    public const string Mst_PartnerType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_PartnerType_CheckDB_FlagActiveNotMatched";
    public const string Mst_PartnerType_Get = "ErridnSkyCS.Mst_PartnerType_Get";
}

/// <summary>
/// Loại đối tác. Port 1:1 <c>Mst_PartnerType.cs</c> &amp; <c>TblMst_PartnerType</c> (Const.Main.cs:5061).
/// </summary>
public class MstPartnerType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string PartnerType { get; set; } = "";             // Mst_PartnerType.cs:11
    public string? NetworkID { get; set; }                    // Mst_PartnerType.cs:12
    public string PartnerTypeName { get; set; } = "";         // Mst_PartnerType.cs:13
    public string FlagActive { get; set; } = "1";             // Mst_PartnerType.cs:14
    public string? LogLUDTimeUTC { get; set; }                // Mst_PartnerType.cs:15
    public string? LogLUBy { get; set; }                      // Mst_PartnerType.cs:16
    public string? TierCode { get; set; } // Phân hạng đối tác
    public string? SlaSupportPriority { get; set; } // Mức ưu tiên SLA
    public decimal CommissionRatePct { get; set; } = 0; // Tỷ lệ chiết khấu (%)
    public string? WarrantyScope { get; set; } // Phạm vi bảo hành
    public string? Description { get; set; } // Mô tả nhóm đối tác

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Thương hiệu. Port 1:1 <c>Mst_Brand.cs</c> &amp; <c>TblMst_Brand</c> (Const.Main.cs:2243).
/// </summary>
public class MstBrand : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // Mst_Brand.cs:11 -> SrcOrgID
    public string BrandCode { get; set; } = "";               // Mst_Brand.cs:13
    public string? NetworkID { get; set; }                    // Mst_Brand.cs:15
    public string BrandName { get; set; } = "";               // Mst_Brand.cs:17
    public string? NetworkBrandCode { get; set; }             // Mst_Brand.cs:19
    public string? Remark { get; set; }                       // Mst_Brand.cs:21
    public string FlagActive { get; set; } = "1";             // Mst_Brand.cs:23
    public string? LogLUDTimeUTC { get; set; }                // Mst_Brand.cs:25
    public string? LogLUBy { get; set; }                      // Mst_Brand.cs:27

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Đại lý / Nhà phân phối. Port 1:1 <c>Mst_Dealer.cs</c> &amp; <c>TblMst_Dealer</c> (Const.Main.cs:2168).
/// </summary>
public class MstDealer : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string DLCode { get; set; } = "";                  // Mst_Dealer.cs:11
    public string? DLCodeParent { get; set; }                 // Mst_Dealer.cs:13
    public string? NetworkID { get; set; }                    // Mst_Dealer.cs:15
    public string? DLBUCode { get; set; }                     // Mst_Dealer.cs:17
    public string? DLBUPattern { get; set; }                  // Mst_Dealer.cs:19
    public string? DLLevel { get; set; }                      // Mst_Dealer.cs:21
    public string? ProvinceCode { get; set; }                 // Mst_Dealer.cs:23
    public string DLName { get; set; } = "";                  // Mst_Dealer.cs:25
    public string? DLType { get; set; }                       // Mst_Dealer.cs:27
    public string? DLAddress { get; set; }                    // Mst_Dealer.cs:29
    public string? DLPresentBy { get; set; }                  // Mst_Dealer.cs:31
    public string? DLGovIDNumber { get; set; }                // Mst_Dealer.cs:33
    public string? DLEmail { get; set; }                      // Mst_Dealer.cs:35
    public string? DLPhoneNo { get; set; }                    // Mst_Dealer.cs:37
    public string FlagActive { get; set; } = "1";             // Mst_Dealer.cs:39
    public string? FlagRoot { get; set; }                     // TblMst_Dealer.FlagRoot
    public string? InvCode { get; set; }                      // TblMst_Dealer.InvCode
    public string? PMType { get; set; }                       // TblMst_Dealer.PMType
    public string? Remark { get; set; }                       // Mst_Dealer.cs:53
    public string? LogLUDTimeUTC { get; set; }                // Mst_Dealer.cs:41
    public string? LogLUBy { get; set; }                      // Mst_Dealer.cs:43

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}
