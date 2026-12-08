namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 3: Mst_Org / Mst_NNT / Mst_NNTType):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Org.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_NNTType.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_Org, TblMst_NNT, TblMst_NNTType)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_NNT_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_NNT_*).</summary>
public static class MstOrgNntErr
{
    public const string Mst_NNT_Create_InvalidInput = "ErridnSkyCS.Mst_NNT_Create_InvalidInput";
    public const string Mst_NNT_Update_InvalidInput = "ErridnSkyCS.Mst_NNT_Update_InvalidInput";
    public const string Mst_NNT_GetAbilityViewEticket = "ErridnSkyCS.Mst_NNT_GetAbilityViewEticket";
}

/// <summary>
/// Tổ chức / Đơn vị trực thuộc. Port 1:1 <c>Mst_Org.cs</c> &amp; <c>TblMst_Org</c> (Const.Main.cs:3400).
/// </summary>
public class MstOrg : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string OrgID { get; set; } = "";                   // Mst_Org.cs:11 -> SrcOrgID
    public string? NetworkID { get; set; }                    // Mst_Org.cs:13
    public string? OrgParent { get; set; }                    // Mst_Org.cs:15
    public string? OrgBUCode { get; set; }                    // Mst_Org.cs:17
    public string? OrgBUPattern { get; set; }                 // Mst_Org.cs:19
    public string? OrgLevel { get; set; }                     // Mst_Org.cs:21
    public string? Remark { get; set; }                       // Mst_Org.cs:23
    public string FlagActive { get; set; } = "1";             // Mst_Org.cs:25
    public string? LogLUDTimeUTC { get; set; }                // Mst_Org.cs:27
    public string? LogLUBy { get; set; }                      // Mst_Org.cs:29
    public string? MST { get; set; }                          // Mst_Org.cs:31
    public string? mnnt_NNTFullName { get; set; }             // Mst_Org.cs:32

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Đơn vị / Người nộp thuế (NNT). Port 1:1 <c>TblMst_NNT</c> (Const.Main.cs:1975).
/// </summary>
public class MstNnt : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string MST { get; set; } = "";                     // TblMst_NNT.MST
    public string NNTFullName { get; set; } = "";             // TblMst_NNT.NNTFullName
    public string? NNTShortName { get; set; }                 // TblMst_NNT.NNTShortName
    public string? NetworkID { get; set; }                    // TblMst_NNT.NetworkID
    public string? MSTParent { get; set; }                    // TblMst_NNT.MSTParent
    public string? MSTBUCode { get; set; }                    // TblMst_NNT.MSTBUCode
    public string? MSTBUPattern { get; set; }                 // TblMst_NNT.MSTBUPattern
    public string? MSTLevel { get; set; }                     // TblMst_NNT.MSTLevel
    public string? ProvinceCode { get; set; }                 // TblMst_NNT.ProvinceCode
    public string? DistrictCode { get; set; }                 // TblMst_NNT.DistrictCode
    public string? NNTType { get; set; }                      // TblMst_NNT.NNTType
    public string? DLCode { get; set; }                       // TblMst_NNT.DLCode
    public string? NNTAddress { get; set; }                   // TblMst_NNT.NNTAddress
    public string? NNTMobile { get; set; }                    // TblMst_NNT.NNTMobile
    public string? NNTPhone { get; set; }                     // TblMst_NNT.NNTPhone
    public string? NNTFax { get; set; }                       // TblMst_NNT.NNTFax
    public string? PresentBy { get; set; }                    // TblMst_NNT.PresentBy
    public string? BusinessRegNo { get; set; }                // TblMst_NNT.BusinessRegNo
    public string? NNTPosition { get; set; }                  // TblMst_NNT.NNTPosition
    public string? PresentIDNo { get; set; }                  // TblMst_NNT.PresentIDNo (Const.Main.cs:1997)
    public string? PresentIDType { get; set; }                // TblMst_NNT.PresentIDType (Const.Main.cs:1998)
    public string? GovTaxID { get; set; }                     // TblMst_NNT.GovTaxID (Const.Main.cs:1999)
    public string? ContactName { get; set; }                  // TblMst_NNT.ContactName
    public string? ContactPhone { get; set; }                 // TblMst_NNT.ContactPhone
    public string? ContactEmail { get; set; }                 // TblMst_NNT.ContactEmail
    public string? Website { get; set; }                      // TblMst_NNT.Website
    public string? BizType { get; set; }                      // TblMst_NNT.BizType
    public string? BizFieldCode { get; set; }                 // TblMst_NNT.BizFieldCode
    public string? BizSizeCode { get; set; }                  // TblMst_NNT.BizSizeCode
    public string? CANumber { get; set; }                     // TblMst_NNT.CANumber (Const.Main.cs:2007)
    public string? CAOrg { get; set; }                        // TblMst_NNT.CAOrg (Const.Main.cs:2008)
    public string? CAEffDTimeUTCStart { get; set; }           // TblMst_NNT.CAEffDTimeUTCStart (Const.Main.cs:2009)
    public string? CAEffDTimeUTCEnd { get; set; }             // TblMst_NNT.CAEffDTimeUTCEnd (Const.Main.cs:2010)
    public string? PackageCode { get; set; }                  // TblMst_NNT.PackageCode (Const.Main.cs:2011)
    public string? AccNo { get; set; }                        // TblMst_NNT.AccNo
    public string? AccHolder { get; set; }                    // TblMst_NNT.AccHolder
    public string? BankName { get; set; }                     // TblMst_NNT.BankName
    public string? CreatedDate { get; set; }                  // TblMst_NNT.CreatedDate
    public string FlagActive { get; set; } = "1";             // TblMst_NNT.FlagActive
    public string? TCTStatus { get; set; }                    // TblMst_NNT.TCTStatus
    public string? RegisterStatus { get; set; }               // TblMst_NNT.RegisterStatus
    public string? Remark { get; set; }                       // TblMst_NNT.Remark
    public string? OrgID { get; set; }                        // TblMst_NNT.OrgID -> SrcOrgID
    public string? DealerType { get; set; }                   // TblMst_NNT.DealerType

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Loại hình NNT. Port 1:1 <c>Mst_NNTType.cs</c> &amp; <c>TblMst_NNTType</c> (Const.Main.cs:741).
/// </summary>
public class MstNntType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string NNTType { get; set; } = "";                 // Mst_NNTType.cs:11
    public string NNTTypeName { get; set; } = "";             // Mst_NNTType.cs:13
    public string FlagActive { get; set; } = "1";             // Mst_NNTType.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_NNTType.cs:17
    public string? LogLUBy { get; set; }                      // Mst_NNTType.cs:19
    public string? TaxScaleTier { get; set; } // Quy mô đơn vị
    public bool RequireTaxCode { get; set; } = true; // Bắt buộc Mã số thuế
    public bool SupportMultiBranch { get; set; } = false; // Hỗ trợ đa chi nhánh
    public string? DefaultSlaLevel { get; set; } // Hạng SLA mặc định
    public string? Description { get; set; } // Mô tả loại tổ chức
}
