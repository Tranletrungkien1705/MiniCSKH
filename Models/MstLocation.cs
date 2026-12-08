namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 2: Mst_Province / Mst_District / Mst_Ward / Mst_Area):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Province.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_Province, TblMst_District, TblMst_Ward, TblMst_Area)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_Province_*, Mst_Area_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_Province_*, Mst_Area_*).</summary>
public static class MstLocationErr
{
    public const string Mst_Province_CheckDB_PaymentTermNotFound = "ErridnSkyCS.Mst_Province_CheckDB_PaymentTermNotFound";
    public const string Mst_Province_CheckDB_PaymentTermExist = "ErridnSkyCS.Mst_Province_CheckDB_PaymentTermExist";
    public const string Mst_Area_Save_InvalidInput = "ErridnSkyCS.Mst_Area_Save_InvalidInput";
    public const string Mst_Area_Save_InvalidAreaCode = "ErridnSkyCS.Mst_Area_Save_InvalidAreaCode";
    public const string Mst_Area_Save_AreaCode_DtimeUsedExist = "ErridnSkyCS.Mst_Area_Save_AreaCode_DtimeUsedExist";
    public const string Mst_Area_Create_InvalidInput = "ErridnSkyCS.Mst_Area_Create_InvalidInput";
    public const string Mst_Area_Update_InvalidInput = "ErridnSkyCS.Mst_Area_Update_InvalidInput";
    public const string Mst_Area_Delete_InvalidInput = "ErridnSkyCS.Mst_Area_Delete_InvalidInput";
}

/// <summary>
/// Tỉnh / Thành phố. Port 1:1 <c>Mst_Province.cs</c> &amp; <c>TblMst_Province</c> (Const.Main.cs:4116).
/// </summary>
public class MstProvince : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string ProvinceCode { get; set; } = "";            // Mst_Province.cs:11
    public string ProvinceName { get; set; } = "";            // Mst_Province.cs:13
    public string? PostCode { get; set; }                     // Mst_Province.cs:17
    public string? CountryCode { get; set; }                  // Mst_Province.cs:18
    public string FlagActive { get; set; } = "1";             // Mst_Province.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_Province.cs:20
    public string? LogLUBy { get; set; }                      // Mst_Province.cs:22

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Quận / Huyện. Port 1:1 <c>TblMst_District</c> (Const.Main.cs:4126).
/// </summary>
public class MstDistrict : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string DistrictCode { get; set; } = "";            // TblMst_District.DistrictCode
    public string ProvinceCode { get; set; } = "";            // TblMst_District.ProvinceCode
    public string DistrictName { get; set; } = "";            // TblMst_District.DistrictName
    public string FlagActive { get; set; } = "1";             // TblMst_District.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_District.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_District.LogLUBy
    public string? ProvinceName { get; set; } // Tên Tỉnh / Thành phố
    public string? PostalCode { get; set; } // Mã bưu chính
    public string? RegionCode { get; set; } // Vùng miền CSKH
    public string? SlaZoneTier { get; set; } // Phân vùng SLA hiện trường
    public string? ServiceHubCode { get; set; } // Trạm hỗ trợ phụ trách

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Phường / Xã. Port 1:1 <c>TblMst_Ward</c> (Const.Main.cs:4135).
/// </summary>
public class MstWard : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string WardCode { get; set; } = "";                // TblMst_Ward.WardCode
    public string? NetworkID { get; set; }                    // TblMst_Ward.NetworkID
    public string ProvinceCode { get; set; } = "";            // TblMst_Ward.ProvinceCode
    public string DistrictCode { get; set; } = "";            // TblMst_Ward.DistrictCode
    public string WardName { get; set; } = "";                // TblMst_Ward.WardName
    public string FlagActive { get; set; } = "1";             // TblMst_Ward.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_Ward.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_Ward.LogLUBy

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Khu vực địa lý. Port 1:1 <c>TblMst_Area</c> (Const.Main.cs:4253).
/// </summary>
public class MstArea : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // TblMst_Area.OrgID -> SrcOrgID
    public string AreaCode { get; set; } = "";                // TblMst_Area.AreaCode
    public string? NetworkID { get; set; }                    // TblMst_Area.NetworkID
    public string? AreaCodeParent { get; set; }               // TblMst_Area.AreaCodeParent
    public string? AreaBUCode { get; set; }                   // TblMst_Area.AreaBUCode
    public string? AreaBUPattern { get; set; }                // TblMst_Area.AreaBUPattern
    public string? AreaLevel { get; set; }                    // TblMst_Area.AreaLevel
    public string AreaName { get; set; } = "";                // TblMst_Area.AreaName
    public string? AreaDesc { get; set; }                     // TblMst_Area.AreaDesc
    public string FlagActive { get; set; } = "1";             // TblMst_Area.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_Area.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_Area.LogLUBy

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}
