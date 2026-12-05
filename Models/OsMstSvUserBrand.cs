using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 1: OS_MstSvPrdCenter / OS_MstSvTVAN SysUser & OS_PrdCenter_Mst_Brand):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OS_MstSvPrdCenter_MstSv_Sys_User.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OS_MstSvTVAN_MstSv_Sys_User.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OS_PrdCenter_Mst_Brand.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/ProductCustomerCenter/Error.idN.OS.MstSvPrdCenter.Cloud.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVANMasterServer.Cloud.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/ProductCustomerCenter/Error.idN.OS.PrdCenter.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.OS.MstSvPrdCenter.Cloud.cs, Error.idN.TVANMasterServer.Cloud.cs &amp; Error.idN.OS.PrdCenter.Cloud.cs.</summary>
public static class OsMstSvUserBrandErr
{
    public const string OS_MstSvPrdCenter_MstSv_Sys_User_Login = "ErridnSkyCS.OS_MstSvPrdCenter_MstSv_Sys_User_Login";
    public const string WAS_OS_MstSvPrdCenter_MstSv_Sys_User_Login = "ErridnSkyCS.WAS_OS_MstSvPrdCenter_MstSv_Sys_User_Login";

    public const string MstSv_Sys_User_CheckDB_UserNotFound = "ErridnSkyCS.MstSv_Sys_User_CheckDB_UserNotFound";
    public const string MstSv_Sys_User_CheckDB_UserExist = "ErridnSkyCS.MstSv_Sys_User_CheckDB_UserExist";
    public const string MstSv_Sys_User_Add_InvalidUserCode = "ErridnSkyCS.MstSv_Sys_User_Add_InvalidUserCode";
    public const string MstSv_Sys_User_Add_InvalidUserName = "ErridnSkyCS.MstSv_Sys_User_Add_InvalidUserName";
    public const string MstSv_Sys_User_Update = "ErridnSkyCS.MstSv_Sys_User_Update";
    public const string MstSv_Sys_User_Delete = "ErridnSkyCS.MstSv_Sys_User_Delete";

    public const string OS_PrdCenter_Mst_Brand_Get = "ErridnSkyCS.OS_PrdCenter_Mst_Brand_Get";
    public const string OS_PrdCenter_Mst_Brand_Create = "ErridnSkyCS.OS_PrdCenter_Mst_Brand_Create";
    public const string OS_PrdCenter_Mst_Brand_Update = "ErridnSkyCS.OS_PrdCenter_Mst_Brand_Update";
    public const string OS_PrdCenter_Mst_Brand_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_Brand_Delete";
}

/// <summary>Người dùng Master Server ProductCenter. Port 1:1 <c>OS_MstSvPrdCenter_MstSv_Sys_User.cs</c>.</summary>
public class OsMstSvPrdCenterUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // OS_MstSvPrdCenter_MstSv_Sys_User.cs:11 — Mã người dùng
    public string UserName { get; set; } = "";                // OS_MstSvPrdCenter_MstSv_Sys_User.cs:13 — Tên người dùng
    [JsonIgnore]
    public string? UserPassword { get; set; }                 // OS_MstSvPrdCenter_MstSv_Sys_User.cs:15 — Mật khẩu (ẩn JSON)
    [JsonIgnore]
    public string? UserPasswordNew { get; set; }              // OS_MstSvPrdCenter_MstSv_Sys_User.cs:17 — Mật khẩu mới (ẩn JSON)
    public string? UserEmail { get; set; }                    // OS_MstSvPrdCenter_MstSv_Sys_User.cs:19 — Email
    public string? CreateDTimeUTC { get; set; }               // OS_MstSvPrdCenter_MstSv_Sys_User.cs:21
    public string? EffDTimeUTC { get; set; }                  // OS_MstSvPrdCenter_MstSv_Sys_User.cs:23
    public string FlagActive { get; set; } = "1";             // OS_MstSvPrdCenter_MstSv_Sys_User.cs:25
    public string? LogLUDTimeUTC { get; set; }                // OS_MstSvPrdCenter_MstSv_Sys_User.cs:27
    public string? LogLUBy { get; set; }                      // OS_MstSvPrdCenter_MstSv_Sys_User.cs:29

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Người dùng Master Server TVAN. Port 1:1 <c>OS_MstSvTVAN_MstSv_Sys_User.cs</c>.</summary>
public class OsMstSvTvanUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // OS_MstSvTVAN_MstSv_Sys_User.cs:11 — Mã người dùng
    public string UserName { get; set; } = "";                // OS_MstSvTVAN_MstSv_Sys_User.cs:13 — Tên người dùng
    public string? NetworkID { get; set; }                    // OS_MstSvTVAN_MstSv_Sys_User.cs:15 — Mã Network
    [JsonIgnore]
    public string? UserPassword { get; set; }                 // OS_MstSvTVAN_MstSv_Sys_User.cs:17 — Mật khẩu (ẩn JSON)
    [JsonIgnore]
    public string? UserPasswordNew { get; set; }              // OS_MstSvTVAN_MstSv_Sys_User.cs:19 — Mật khẩu mới (ẩn JSON)
    public string? UserEmail { get; set; }                    // OS_MstSvTVAN_MstSv_Sys_User.cs:21 — Email
    public string? CreateDTimeUTC { get; set; }               // OS_MstSvTVAN_MstSv_Sys_User.cs:23
    public string? EffDTimeUTC { get; set; }                  // OS_MstSvTVAN_MstSv_Sys_User.cs:25
    public string FlagActive { get; set; } = "1";             // OS_MstSvTVAN_MstSv_Sys_User.cs:27
    public string? LogLUDTimeUTC { get; set; }                // OS_MstSvTVAN_MstSv_Sys_User.cs:29
    public string? LogLUBy { get; set; }                      // OS_MstSvTVAN_MstSv_Sys_User.cs:31

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Thương hiệu OS ProductCenter. Port 1:1 <c>OS_PrdCenter_Mst_Brand.cs</c>.</summary>
public class OsPrdCenterMstBrand : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // OS_PrdCenter_Mst_Brand.cs:11 (OrgID -> SrcOrgID)
    public string BrandCode { get; set; } = "";               // OS_PrdCenter_Mst_Brand.cs:13 — Mã thương hiệu
    public string? NetworkID { get; set; }                    // OS_PrdCenter_Mst_Brand.cs:15
    public string BrandName { get; set; } = "";               // OS_PrdCenter_Mst_Brand.cs:17 — Tên thương hiệu
    public string? NetworkBrandCode { get; set; }             // OS_PrdCenter_Mst_Brand.cs:19
    public string? Remark { get; set; }                       // OS_PrdCenter_Mst_Brand.cs:21
    public string FlagActive { get; set; } = "1";             // OS_PrdCenter_Mst_Brand.cs:23
    public string? LogLUDTimeUTC { get; set; }                // OS_PrdCenter_Mst_Brand.cs:25
    public string? LogLUBy { get; set; }                      // OS_PrdCenter_Mst_Brand.cs:27

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}
