namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 1: Mst_CustomerGroup / Mst_CustomerSource / Mst_CustomerType):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_CustomerGroup, TblMst_CustomerSource, TblMst_CustomerType)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerSource.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerType.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_CustomerGroup_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_CustomerGroup_*).</summary>
public static class MstCustomerCatalogErr
{
    public const string Mst_CustomerGroup_CheckDB_CustomerGroupNotFound = "ErridnSkyCS.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound";
    public const string Mst_CustomerGroup_CheckDB_CustomerGroupExist = "ErridnSkyCS.Mst_CustomerGroup_CheckDB_CustomerGroupExist";
    public const string Mst_CustomerGroup_Create_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Create_InvalidInput";
    public const string Mst_CustomerGroup_Update_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Update_InvalidInput";
    public const string Mst_CustomerGroup_Delete_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Delete_InvalidInput";
    public const string Mst_CustomerGroup_Save_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Save_InvalidInput";
}

/// <summary>
/// Nhóm khách hàng. Port 1:1 <c>TblMst_CustomerGroup</c> (Const.Main.cs:4181).
/// </summary>
public class MstCustomerGroup : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // TblMst_CustomerGroup.OrgID -> SrcOrgID
    public string CustomerGrpCode { get; set; } = "";         // TblMst_CustomerGroup.CustomerGrpCode
    public string? NetworkID { get; set; }                    // TblMst_CustomerGroup.NetworkID
    public string? CustomerGrpCodeParent { get; set; }        // TblMst_CustomerGroup.CustomerGrpCodeParent
    public string? CustomerGrpBUCode { get; set; }            // TblMst_CustomerGroup.CustomerGrpBUCode
    public string? CustomerGrpBUPattern { get; set; }         // TblMst_CustomerGroup.CustomerGrpBUPattern
    public string? CustomerGrpLevel { get; set; }             // TblMst_CustomerGroup.CustomerGrpLevel
    public string CustomerGrpName { get; set; } = "";         // TblMst_CustomerGroup.CustomerGrpName
    public string? CustomerGrpDesc { get; set; }              // TblMst_CustomerGroup.CustomerGrpDesc
    public string FlagActive { get; set; } = "1";             // TblMst_CustomerGroup.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_CustomerGroup.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_CustomerGroup.LogLUBy

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Nguồn khách hàng. Port 1:1 <c>Mst_CustomerSource.cs</c> &amp; <c>TblMst_CustomerSource</c> (Const.Main.cs:4212).
/// </summary>
public class MstCustomerSource : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // Mst_CustomerSource.cs:11 -> SrcOrgID
    public string CustomerSourceCode { get; set; } = "";      // Mst_CustomerSource.cs:12
    public string? NetworkID { get; set; }                    // Mst_CustomerSource.cs:13
    public string? CustomerSourceCodeParent { get; set; }     // Mst_CustomerSource.cs:14
    public string? CustomerSourceBUCode { get; set; }         // Mst_CustomerSource.cs:15
    public string? CustomerSourceBUPattern { get; set; }      // Mst_CustomerSource.cs:16
    public string? CustomerSourceLevel { get; set; }          // Mst_CustomerSource.cs:17
    public string CustomerSourceName { get; set; } = "";      // Mst_CustomerSource.cs:18
    public string? CustomerSourceDesc { get; set; }           // Mst_CustomerSource.cs:19
    public string FlagActive { get; set; } = "1";             // Mst_CustomerSource.cs:20
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerSource.cs:21
    public string? LogLUBy { get; set; }                      // Mst_CustomerSource.cs:22
    public string? SolutionCode { get; set; }                 // Mst_CustomerSource.cs:23
    public string? FunctionActionType { get; set; }           // Mst_CustomerSource.cs:24

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Loại khách hàng. Port 1:1 <c>Mst_CustomerType.cs</c> &amp; <c>TblMst_CustomerType</c> (Const.Main.cs:4156).
/// </summary>
public class MstCustomerType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerType { get; set; } = "";            // Mst_CustomerType.cs:11
    public string? NetworkID { get; set; }                    // Mst_CustomerType.cs:12
    public string CustomerTypeName { get; set; } = "";        // Mst_CustomerType.cs:13
    public string? CustomerTypeDesc { get; set; }             // Mst_CustomerType.cs:14
    public string FlagActive { get; set; } = "1";             // Mst_CustomerType.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerType.cs:16
    public string? LogLUBy { get; set; }                      // Mst_CustomerType.cs:17
    public string? SolutionCode { get; set; }                 // Mst_CustomerType.cs:18
    public string? FunctionActionType { get; set; }           // Mst_CustomerType.cs:19

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}
