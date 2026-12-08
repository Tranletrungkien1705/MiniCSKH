using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 6: Sys_Solution / Sys_ObjectInModules / Sys_UserLicense / Sys_AbilityViewCall / OS_Inos_*):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblSys_Solution, TblSys_ObjectInModules)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OS_Inos_Org.cs, OS_Inos_User.cs, OS_Inos_UserLicense.cs, RQ_OS_Inos_OrgSolution.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs & Error.idN.TVANMasterServer.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.idN.TVANMasterServer.Cloud.cs.</summary>
public static class SysSolutionInosOsErr
{
    public const string Sys_Access_Save_InvalidInput = "ErridnSkyCS.Sys_Access_Save_InvalidInput";
    public const string Sys_AbilityViewCall_Save = "ErridnSkyCS.Sys_AbilityViewCall_Save";
    public const string Sys_AbilityViewCall_Save_InvalidGroupCode = "ErridnSkyCS.Sys_AbilityViewCall_Save_InvalidGroupCode";

    public const string Inos_AccountService_Register = "ErridnSkyCS.Inos_AccountService_Register";
    public const string Inos_AccountService_EditProfile = "ErridnSkyCS.Inos_AccountService_EditProfile";
    public const string Inos_AccountService_GetUser = "ErridnSkyCS.Inos_AccountService_GetUser";
    public const string Inos_OrgService_GetMyOrgList = "ErridnSkyCS.Inos_OrgService_GetMyOrgList";
    public const string Inos_LicService_GetOrgSolutionModules = "ErridnSkyCS.Inos_LicService_GetOrgSolutionModules";
    public const string Inos_LicService_GetCurrentUserLicense = "ErridnSkyCS.Inos_LicService_GetCurrentUserLicense";
    public const string Inos_LicService_AddOrgSolutionUsers = "ErridnSkyCS.Inos_LicService_AddOrgSolutionUsers";
}

/// <summary>Danh mục Giải pháp hệ thống. Port 1:1 <c>TblSys_Solution</c> (Const.Main.cs:2059).</summary>
public class SysSolution : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SolutionCode { get; set; } = "";            // Const.Main.cs:2061
    public string SolutionName { get; set; } = "";            // Const.Main.cs:2062
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2063
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2064
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2065
    public string? VersionTag { get; set; } // Phiên bản phát hành
    public string? CategoryGroup { get; set; } // Nhóm giải pháp
    public string? BaseUrl { get; set; } // Đường dẫn truy cập
    public string? SupportEmail { get; set; } // Email hỗ trợ kỹ thuật
    public string? Description { get; set; } // Mô tả giải pháp

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Ánh xạ Đối tượng chức năng thuộc Module. Port 1:1 <c>TblSys_ObjectInModules</c> (Const.Main.cs:2052).</summary>
public class SysObjectInModules : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ModuleCode { get; set; } = "";              // Const.Main.cs:2054
    public string ObjectCode { get; set; } = "";              // Const.Main.cs:2055
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2056
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2057
    public string? ModuleName { get; set; } // Tên phân hệ chức năng
    public string? ObjectName { get; set; } // Tên đối tượng chức năng
    public int OrderIdx { get; set; } = 1; // Thứ tự menu
    public bool IsMenuVisible { get; set; } = true; // Hiển thị trên Menu
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>License sử dụng theo User. Port 1:1 <c>Sys_UserLicense</c> (<c>RT_Sys_UserLicense.cs</c>).</summary>
public class SysUserLicense : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string UserCode { get; set; } = "";                // Mã người dùng
    public string SolutionCode { get; set; } = "SKYCS";       // Mã giải pháp
    [JsonIgnore]
    public string? LicenseKey { get; set; }                   // Khóa bản quyền — ẩn khỏi JSON GET
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>Phạm vi xem cuộc gọi theo Nhóm. Port 1:1 <c>Sys_AbilityViewCall</c> (Error.idN.SkyCS.Master.cs).</summary>
public class SysAbilityViewCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";               // Mã nhóm quyền
    public string? NetworkID { get; set; }                    // Mã Network
    public bool FlagViewUserAction { get; set; } = true;      // Xem cuộc gọi của chính mình
    public bool FlagViewDepartment { get; set; }              // Xem cuộc gọi trong phòng ban
    public bool FlagViewCompany { get; set; }                 // Xem cuộc gọi trong công ty
    public bool FlagViewAll { get; set; }                     // Xem toàn bộ cuộc gọi
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? GroupName { get; set; } // Tên nhóm quyền tổng đài
    public bool CanListenRecording { get; set; } = true; // Nghe lại file ghi âm
    public bool CanDownloadRecording { get; set; } = false; // Tải file ghi âm (.wav)
    public bool CanMonitorLive { get; set; } = false; // Giám sát cuộc gọi trực tiếp
}

/// <summary>Tổ chức OpenService Inos. Port 1:1 <c>OS_Inos_Org.cs</c>.</summary>
public class OsInosOrg : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcInosOrgId { get; set; } = "";            // OS_Inos_Org.cs:11 (Id -> SrcInosOrgId)
    public string? ParentId { get; set; }                     // OS_Inos_Org.cs:13
    public string Name { get; set; } = "";                    // OS_Inos_Org.cs:15
    public string? BizType { get; set; }                      // OS_Inos_Org.cs:17
    public string? BizField { get; set; }                     // OS_Inos_Org.cs:19
    public string? OrgSize { get; set; }                      // OS_Inos_Org.cs:21
    public string? ContactName { get; set; }                  // OS_Inos_Org.cs:23
    public string? Email { get; set; }                        // OS_Inos_Org.cs:25
    public string? PhoneNo { get; set; }                      // OS_Inos_Org.cs:27
    public string? Description { get; set; }                  // OS_Inos_Org.cs:29
    public bool Enable { get; set; } = true;                  // OS_Inos_Org.cs:31
    public string? CurrentUserRole { get; set; }              // OS_Inos_Org.cs:33
    public string FlagActive { get; set; } = "1";             // OS_Inos_Org.cs:35
    public string? LogLUDTimeUTC { get; set; }                // OS_Inos_Org.cs:37
    public string? LogLUBy { get; set; }                      // OS_Inos_Org.cs:39
    public string? FlagNetworkExist { get; set; }             // OS_Inos_Org.cs:41
}

/// <summary>Người dùng OpenService Inos. Port 1:1 <c>OS_Inos_User.cs</c>.</summary>
public class OsInosUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcUserId { get; set; } = "";               // OS_Inos_User.cs:11 (Id -> SrcUserId)
    public string Name { get; set; } = "";                    // OS_Inos_User.cs:12
    public string Email { get; set; } = "";                   // OS_Inos_User.cs:13
    public string? Phone { get; set; }                        // Postman Acc_InosAccountUI.ACPhone
    public string? Language { get; set; } = "vi";             // OS_Inos_User.cs:14
    public int TimeZone { get; set; } = 7;                    // OS_Inos_User.cs:15
    public string? Avatar { get; set; }                       // OS_Inos_User.cs:16
    public string? ThirdPartyInfoJson { get; set; }           // Postman Acc_InosAccountUI.ThirdPartyInfoJson
    public string? LogLUDTimeUTC { get; set; }                // OS_Inos_User.cs:17
    public string? LogLUBy { get; set; }                      // OS_Inos_User.cs:18

    [JsonIgnore]
    public string? Password { get; set; }                     // OS_Inos_User.cs:22 — ẩn khỏi JSON GET
    [JsonIgnore]
    public string? VerificationCode { get; set; }             // OS_Inos_User.cs:23 — ẩn khỏi JSON GET
}

/// <summary>Bản quyền Module của User Inos. Port 1:1 <c>OS_Inos_UserLicense.cs</c>.</summary>
public class OsInosUserLicense : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // OS_Inos_UserLicense.cs:11 (OrgId -> SrcOrgID)
    public string UserId { get; set; } = "";                  // OS_Inos_UserLicense.cs:12
    public string SolutionCode { get; set; } = "SKYCS";       // OS_Inos_UserLicense.cs:13
    public string? ModulesJson { get; set; }                  // OS_Inos_UserLicense.cs:14 (List<string> Modules JSON)
    public string? UserName { get; set; } // Tên người dùng
    public string? RoleLevel { get; set; } // Vai trò cấp phép
    public int AssignedModulesCount { get; set; } = 5; // Số phân hệ được cấp
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? GrantedDTimeUTC { get; set; } // Ngày cấp phép
    public string? ExpiredDTimeUTC { get; set; } // Ngày hết hạn
}

/// <summary>Giải pháp gán cho Tổ chức Inos. Port 1:1 <c>OS_Inos_OrgSolution</c> (<c>RQ_OS_Inos_OrgSolution.cs</c>).</summary>
public class OsInosOrgSolution : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // OrgID -> SrcOrgID
    public string SolutionCode { get; set; } = "";            // Mã giải pháp
    public string? NetworkID { get; set; }                    // Mã Network
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? SolutionName { get; set; } // Tên giải pháp phần mềm
    public string? LicenseTier { get; set; } // Gói bản quyền
    public int SeatQuota { get; set; } = 25; // Số chỗ ngồi cấp phép
    public string? ExpiredDTimeUTC { get; set; } // Ngày hết hạn bản quyền
}
