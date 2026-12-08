using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 3: Liên hệ & Phân nhóm Khách hàng):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerContact.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerHist.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerInArea.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerInCustomerGroup.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerInPartnerType.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class CustomerRelationErr
{
    public const string Mst_CustomerGroup_CheckDB_CustomerGroupNotFound = "ErridnSkyCS.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound";
    public const string Mst_CustomerGroup_Create_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Create_InvalidInput";
    public const string Mst_Area_Save_InvalidAreaCode = "ErridnSkyCS.Mst_Area_Save_InvalidAreaCode";
    public const string Mst_PartnerType_CheckDB_PartnerTypeNotFound = "ErridnSkyCS.Mst_PartnerType_CheckDB_PartnerTypeNotFound";
    public const string Mst_CustomerDefaultTiket_Update_InvalidInput = "ErridnSkyCS.Mst_CustomerDefaultTiket_Update_InvalidInput";
}

/// <summary>
/// Người liên hệ của khách hàng. Port 1:1 <c>Mst_CustomerContact.cs</c>.
/// </summary>
public class MstCustomerContact : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Mst_CustomerContact.cs:11 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerContact.cs:12 — Mã KH chính
    public string CustomerCodeSysContact { get; set; } = "";  // Mst_CustomerContact.cs:13 — Mã KH người liên hệ
    public string? NetworkID { get; set; }                    // Mst_CustomerContact.cs:14
    public string FlagActive { get; set; } = "1";             // Mst_CustomerContact.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerContact.cs:16
    public string? LogLUBy { get; set; }                      // Mst_CustomerContact.cs:17
    public string? mcc_CustomerCodeSys { get; set; }          // Mst_CustomerContact.cs:19
    public string? mcc_CustomerCode { get; set; }             // Mst_CustomerContact.cs:20
    public string? mcc_CustomerName { get; set; }             // Mst_CustomerContact.cs:21
    public string? mcc_CustomerNameEN { get; set; }           // Mst_CustomerContact.cs:22
    public string? mcc_CustomerAvatarName { get; set; }       // Mst_CustomerContact.cs:23
    public string? mcc_CustomerAvatarPath { get; set; }       // Mst_CustomerContact.cs:24
    public string? mcc_JsonCustomerInfo { get; set; }         // Mst_CustomerContact.cs:25
    public string? mcc_CustomerPhoneJson { get; set; }        // Mst_CustomerContact.cs:27
    public string? mcc_CustomerEmailJson { get; set; }        // Mst_CustomerContact.cs:29
}

/// <summary>
/// Lịch sử thay đổi thông tin khách hàng. Port 1:1 <c>Mst_CustomerHist.cs</c>.
/// </summary>
public class MstCustomerHist : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoId { get; set; }                          // Mst_CustomerHist.cs:11
    public string? SrcOrgID { get; set; }                     // Mst_CustomerHist.cs:12 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerHist.cs:13
    public string? NetworkID { get; set; }                    // Mst_CustomerHist.cs:14
    public string? JsonCustomerInfoHist { get; set; }         // Mst_CustomerHist.cs:15
    public string? LUDTimeUTC { get; set; }                   // Mst_CustomerHist.cs:16
    public string? LUBy { get; set; }                         // Mst_CustomerHist.cs:17
    public string? LUByName { get; set; }                     // Mst_CustomerHist.cs:18
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerHist.cs:19
    public string? LogLUBy { get; set; }                      // Mst_CustomerHist.cs:20
}

/// <summary>
/// Gán khách hàng theo khu vực (<c>Mst_Area</c>). Port 1:1 <c>Mst_CustomerInArea.cs</c>.
/// </summary>
public class MstCustomerInArea : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerInArea.cs:11
    public string? SrcOrgID { get; set; }                     // Mst_CustomerInArea.cs:12 (OrgID -> SrcOrgID)
    public string AreaCode { get; set; } = "";                // Mst_CustomerInArea.cs:13
    public string? NetworkID { get; set; }                    // Mst_CustomerInArea.cs:14
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerInArea.cs:15
    public string? LogLUBy { get; set; }                      // Mst_CustomerInArea.cs:16
    public string? CustomerName { get; set; } // Tên khách hàng
    public string? AreaName { get; set; } // Tên khu vực / Vùng
    public string? ProvinceCode { get; set; } // Mã Tỉnh/TP
    public string? AssignedBranchCode { get; set; } // Chi nhánh phụ trách
    public string? ServiceTier { get; set; } // Phân hạng phục vụ
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>
/// Phân nhóm khách hàng (<c>Mst_CustomerGroup</c>). Port 1:1 <c>Mst_CustomerInCustomerGroup.cs</c>.
/// </summary>
public class MstCustomerInCustomerGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerGrpCode { get; set; } = "";         // Mst_CustomerInCustomerGroup.cs:11
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerInCustomerGroup.cs:12
    public string? SrcOrgID { get; set; }                     // Mst_CustomerInCustomerGroup.cs:13 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Mst_CustomerInCustomerGroup.cs:14
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerInCustomerGroup.cs:15
    public string? LogLUBy { get; set; }                      // Mst_CustomerInCustomerGroup.cs:16
    public string? mc_CustomerCodeSys { get; set; }           // Mst_CustomerInCustomerGroup.cs:17
    public string? mc_CustomerCode { get; set; }              // Mst_CustomerInCustomerGroup.cs:18
    public string? mc_CustomerName { get; set; }              // Mst_CustomerInCustomerGroup.cs:19
    public string? mcg_CustomerGrpCode { get; set; }          // Mst_CustomerInCustomerGroup.cs:20
    public string? mcg_CustomerGrpName { get; set; }          // Mst_CustomerInCustomerGroup.cs:21
    public string? mcg_FlagActive { get; set; }               // Mst_CustomerInCustomerGroup.cs:22
    public string? SolutionCode { get; set; }                 // Mst_CustomerInCustomerGroup.cs:23
    public string? FunctionActionType { get; set; }           // Mst_CustomerInCustomerGroup.cs:24
    public string? CodeGuid { get; set; }                     // Mst_CustomerInCustomerGroup.cs:26
}

/// <summary>
/// Phân loại đối tác cho khách hàng (<c>Mst_PartnerType</c>). Port 1:1 <c>Mst_CustomerInPartnerType.cs</c>.
/// </summary>
public class MstCustomerInPartnerType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerInPartnerType.cs:11
    public string? SrcOrgID { get; set; }                     // Mst_CustomerInPartnerType.cs:12 (OrgID -> SrcOrgID)
    public string PartnerType { get; set; } = "";             // Mst_CustomerInPartnerType.cs:13
    public string? NetworkID { get; set; }                    // Mst_CustomerInPartnerType.cs:14
    public string FlagActive { get; set; } = "1";             // Mst_CustomerInPartnerType.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerInPartnerType.cs:16
    public string? LogLUBy { get; set; }                      // Mst_CustomerInPartnerType.cs:17
    public string? mc_CustomerCodeSys { get; set; }           // Mst_CustomerInPartnerType.cs:19
    public string? mc_CustomerCode { get; set; }              // Mst_CustomerInPartnerType.cs:20
    public string? mc_CustomerName { get; set; }              // Mst_CustomerInPartnerType.cs:21
    public string? mpt_PartnerType { get; set; }              // Mst_CustomerInPartnerType.cs:22
    public string? mpt_PartnerTypeName { get; set; }          // Mst_CustomerInPartnerType.cs:23
    public string? mpt_FlagActive { get; set; }               // Mst_CustomerInPartnerType.cs:24
}
