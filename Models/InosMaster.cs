using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 2: Tổ chức & Gói Inos MasterServer):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/MstSv_Inos_OrgInvite.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/MstSv_Inos_OrgUser.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/MstSv_Inos_Package.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/MstSv_Inos_User.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/MstSv_Mst_Network.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVANMasterServer.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.TVANMasterServer.Cloud.cs.</summary>
public static class InosMasterErr
{
    public const string MstSv_Inos_Org_CheckDB_OrgNotFound = "ErridnSkyCS.MstSv_Inos_Org_CheckDB_OrgNotFound";
    public const string MstSv_Inos_Org_CheckDB_OrgExist = "ErridnSkyCS.MstSv_Inos_Org_CheckDB_OrgExist";
    public const string MstSv_Inos_Org_Add_Input_MstSv_Inos_OrgInviteTblNotFound = "ErridnSkyCS.MstSv_Inos_Org_Add_Input_MstSv_Inos_OrgInviteTblNotFound";
    public const string MstSv_Inos_Org_Add_Input_MstSv_Inos_OrgUserTblNotFound = "ErridnSkyCS.MstSv_Inos_Org_Add_Input_MstSv_Inos_OrgUserTblNotFound";
    public const string MstSv_Inos_User_Add_Input_MstSv_Inos_PackageTblNotFound = "ErridnSkyCS.MstSv_Inos_User_Add_Input_MstSv_Inos_PackageTblNotFound";
    public const string MstSv_Inos_User_CheckDB_UserNotFound = "ErridnSkyCS.MstSv_Inos_User_CheckDB_UserNotFound";
    public const string MstSv_Inos_User_CheckDB_UserExist = "ErridnSkyCS.MstSv_Inos_User_CheckDB_UserExist";
    public const string MstSv_Inos_User_Create = "ErridnSkyCS.MstSv_Inos_User_Create";
    public const string MstSv_Inos_User_Update = "ErridnSkyCS.MstSv_Inos_User_Update";
    public const string MstSv_Inos_User_Delete = "ErridnSkyCS.MstSv_Inos_User_Delete";
    public const string OS_Inos_Package_Get = "ErridnSkyCS.OS_Inos_Package_Get";
    public const string MstSv_Mst_Network_CheckDB_NetworkNotFound = "ErridnSkyCS.MstSv_Mst_Network_CheckDB_NetworkNotFound";
    public const string MstSv_Mst_Network_CheckDB_NetworkExist = "ErridnSkyCS.MstSv_Mst_Network_CheckDB_NetworkExist";
    public const string MstSv_Mst_Network_Create_InvalidNetworkID = "ErridnSkyCS.MstSv_Mst_Network_Create_InvalidNetworkID";
    public const string MstSv_Mst_Network_Create_InvalidNetworkName = "ErridnSkyCS.MstSv_Mst_Network_Create_InvalidNetworkName";
    public const string MstSv_Mst_Network_Update_InvalidNetworkName = "ErridnSkyCS.MstSv_Mst_Network_Update_InvalidNetworkName";
}

/// <summary>
/// Lời mời tham gia tổ chức Inos MasterServer. Port 1:1 <c>MstSv_Inos_OrgInvite.cs</c>.
/// </summary>
public class MstSvInosOrgInvite : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoId { get; set; }                          // MstSv_Inos_OrgInvite.cs:12
    public string MST { get; set; } = "";                     // MstSv_Inos_OrgInvite.cs:14
    public string? UUID { get; set; }                         // MstSv_Inos_OrgInvite.cs:16
    public string? UserId { get; set; }                       // MstSv_Inos_OrgInvite.cs:18
    public string? SrcOrgID { get; set; }                     // MstSv_Inos_OrgInvite.cs:20 (OrgId -> SrcOrgID)
    public string Email { get; set; } = "";                   // MstSv_Inos_OrgInvite.cs:22
    public bool OrgAdmin { get; set; }                        // MstSv_Inos_OrgInvite.cs:24
    public bool Active { get; set; }                          // MstSv_Inos_OrgInvite.cs:26
    public string FlagActive { get; set; } = "1";             // MstSv_Inos_OrgInvite.cs:28
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Inos_OrgInvite.cs:30
    public string? LogLUBy { get; set; }                      // MstSv_Inos_OrgInvite.cs:32
}

/// <summary>
/// Người dùng thuộc tổ chức Inos MasterServer. Port 1:1 <c>MstSv_Inos_OrgUser.cs</c>.
/// </summary>
public class MstSvInosOrgUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string MST { get; set; } = "";                     // MstSv_Inos_OrgUser.cs:14
    public string UserId { get; set; } = "";                  // MstSv_Inos_OrgUser.cs:16
    public string? SrcOrgID { get; set; }                     // MstSv_Inos_OrgUser.cs:18 (OrgId -> SrcOrgID)
    public string? Name { get; set; }                         // MstSv_Inos_OrgUser.cs:20
    public string Email { get; set; } = "";                   // MstSv_Inos_OrgUser.cs:22
    public string? Status { get; set; } = "ACTIVE";           // MstSv_Inos_OrgUser.cs:24
    public string? Role { get; set; } = "MEMBER";             // MstSv_Inos_OrgUser.cs:26
    public string FlagActive { get; set; } = "1";             // MstSv_Inos_OrgUser.cs:28
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Inos_OrgUser.cs:30
    public string? LogLUBy { get; set; }                      // MstSv_Inos_OrgUser.cs:32
}

/// <summary>
/// Gói dịch vụ Inos gắn MST trên MasterServer. Port 1:1 <c>MstSv_Inos_Package.cs</c>.
/// </summary>
public class MstSvInosPackage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string MST { get; set; } = "";                     // MstSv_Inos_Package.cs:11
    public string PackageId { get; set; } = "";               // MstSv_Inos_Package.cs:13
    public string FlagActive { get; set; } = "1";             // MstSv_Inos_Package.cs:15
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Inos_Package.cs:17
    public string? LogLUBy { get; set; }                      // MstSv_Inos_Package.cs:19
    public string? PackageName { get; set; } // Tên gói dịch vụ
    public int MaxAgents { get; set; } = 20; // Số Agent tối đa
    public decimal MonthlyFeeVnd { get; set; } = 0; // Phí thuê bao/tháng (VNĐ)
    public string? EffectiveDate { get; set; } // Ngày hiệu lực
    public string? ExpiredDate { get; set; } // Ngày hết hạn
}

/// <summary>
/// Tài khoản Inos trên MasterServer. Port 1:1 <c>MstSv_Inos_User.cs</c>.
/// </summary>
public class MstSvInosUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? MST { get; set; }                          // MstSv_Inos_User.cs:11
    public string Email { get; set; } = "";                   // MstSv_Inos_User.cs:13
    public string Name { get; set; } = "";                    // MstSv_Inos_User.cs:15
    [JsonIgnore]
    public string? Password { get; set; }                     // MstSv_Inos_User.cs:17 — ẩn khỏi JSON GET tránh lộ plaintext
    public string? Language { get; set; } = "vi";             // MstSv_Inos_User.cs:19
    public int TimeZone { get; set; } = 7;                    // MstSv_Inos_User.cs:21
    public string? UUID { get; set; }                         // MstSv_Inos_User.cs:23
    public string? InosUserId { get; set; }                   // MstSv_Inos_User.cs:25 (Id -> InosUserId tránh đụng PK Id)
    public string FlagEmailActivate { get; set; } = "1";      // MstSv_Inos_User.cs:27
    public string FlagAdmin { get; set; } = "0";              // MstSv_Inos_User.cs:29
    public string FlagEmailSend { get; set; } = "0";          // MstSv_Inos_User.cs:31
    public string FlagActive { get; set; } = "1";             // MstSv_Inos_User.cs:33
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Inos_User.cs:35
    public string? LogLUBy { get; set; }                      // MstSv_Inos_User.cs:37
}

/// <summary>
/// Cấu hình Network trên MasterServer. Port 1:1 <c>MstSv_Mst_Network.cs</c>.
/// </summary>
public class MstSvMstNetwork : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string NetworkID { get; set; } = "";               // MstSv_Mst_Network.cs:11
    public string NetworkName { get; set; } = "";             // MstSv_Mst_Network.cs:13
    public string? GroupNetworkID { get; set; }               // MstSv_Mst_Network.cs:15
    public string? CoreAddr { get; set; }                     // MstSv_Mst_Network.cs:17
    public string? PingAddr { get; set; }                     // MstSv_Mst_Network.cs:19
    public string? XSysAddr { get; set; }                     // MstSv_Mst_Network.cs:21
    public string? WSUrlAddr { get; set; }                    // MstSv_Mst_Network.cs:23
    public string? DBUrlAddr { get; set; }                    // MstSv_Mst_Network.cs:25
    public string FlagActive { get; set; } = "1";             // MstSv_Mst_Network.cs:27
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Mst_Network.cs:29
    public string? LogLUBy { get; set; }                      // MstSv_Mst_Network.cs:31
    public string? MST { get; set; }                          // MstSv_Mst_Network.cs:34
    public string? OrgIDSln { get; set; }                     // MstSv_Mst_Network.cs:35

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}
