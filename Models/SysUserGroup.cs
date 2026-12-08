namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 5 — Cụm 2: Sys_User & Sys_Group):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_User.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_Group.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_AbilityViewEticket.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_AbilityViewCustomer.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblSys_User, TblSys_Group, Sys_UserInGroup)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs:L112-180, L1447-1472, L1989-1996
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số chuẩn cho Sys_User &amp; Sys_Group.</summary>
public static class SysUserGroupConst
{
    public const string FLAG_ACTIVE = "1";
    public const string FLAG_INACTIVE = "0";

    public static readonly string[] ValidFlags = [FLAG_ACTIVE, FLAG_INACTIVE];

    public static readonly (string Code, string Name)[] Languages =
    [
        ("vi", "Tiếng Việt"),
        ("en", "English")
    ];

    public static string ActiveText(string? flag) => flag == FLAG_ACTIVE ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L112-180, L1447-1472, L1989-1996.</summary>
public static class SysUserGroupErr
{
    // Sys_User
    public const string Sys_User_Create_InvalidInput = "ErridnSkyCS.Sys_User_Create_InvalidInput";
    public const string Sys_User_Update_InvalidInput = "ErridnSkyCS.Sys_User_Update_InvalidInput";
    public const string Sys_User_EditProfile_InvalidUserName = "ErridnSkyCS.Sys_User_EditProfile_InvalidUserName";
    public const string Sys_User_UpdUserPassword_InvalidEmail = "ErridnSkyCS.Sys_User_UpdUserPassword_InvalidEmail";
    public const string Sys_User_UpdUserPassword_InvalidNewPassword = "ErridnSkyCS.Sys_User_UpdUserPassword_InvalidNewPassword";
    public const string Sys_User_Delete_UserCode_DtimeUsedExist = "ErridnSkyCS.Sys_User_Delete_UserCode_DtimeUsedExist";
    public const string Sys_UserMapDepartment_Save_InvalidDepartmentCode = "ErridnSkyCS.Sys_UserMapDepartment_Save_InvalidDepartmentCode";
    public const string Sys_UserMapDepartment_Save_InvalidUserCode = "ErridnSkyCS.Sys_UserMapDepartment_Save_InvalidUserCode";
    public const string Sys_User_CheckDB_UserCodeNotFound = "ErridnSkyCS.Sys_User_CheckDB_UserCodeNotFound";
    public const string MstSv_Sys_User_CheckDB_UserExist = "ErridnSkyCS.MstSv_Sys_User_CheckDB_UserExist";

    // Sys_Group & Ability
    public const string Sys_GroupViewAbCategory_Save_InvalidGroupCode = "ErridnSkyCS.Sys_GroupViewAbCategory_Save_InvalidGroupCode";
    public const string Sys_AbilityViewEticket_Save_InvalidGroupCode = "ErridnSkyCS.Sys_AbilityViewEticket_Save_InvalidGroupCode";
    public const string Sys_AbilityViewCustomer_Save_InvalidGroupCode = "ErridnSkyCS.Sys_AbilityViewCustomer_Save_InvalidGroupCode";
    public const string Sys_Access_Save_InvalidInput = "ErridnSkyCS.Sys_Access_Save_InvalidInput";
    public const string Sys_Group_NotFound = "ErridnSkyCS.Sys_Group_NotFound";
    public const string Sys_Group_Existed = "ErridnSkyCS.Sys_Group_Existed";
    public const string Sys_Group_HasMembers = "ErridnSkyCS.Sys_Group_HasMembers";
}

/// <summary>
/// Người dùng hệ thống CSKH. Port 1:1 <c>Sys_User.cs</c> &amp; <c>TblSys_User</c>.
/// </summary>
public class SysUser : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                 // Sys_User.cs:12 — Mã người dùng (PK nghiệp vụ)
    public string? NetworkID { get; set; }                     // Sys_User.cs:14
    public string UserName { get; set; } = "";                 // Sys_User.cs:16 — Tên người dùng
    public string? PhoneNo { get; set; }                       // Sys_User.cs:22 — SĐT
    public string EMail { get; set; } = "";                    // Sys_User.cs:24 — Email
    public string? MST { get; set; }                           // Sys_User.cs:26 — Mã số thuế / đơn vị
    public string? OrganCode { get; set; }                     // Sys_User.cs:28 — Mã cơ quan
    public string? DepartmentCode { get; set; }                // Sys_User.cs:30 — Mã phòng ban (Mst_Department)
    public string? Position { get; set; }                      // Sys_User.cs:32 — Chức vụ
    public string? Avatar { get; set; }                        // Sys_User.cs:36
    public string? UUID { get; set; }                          // Sys_User.cs:38
    public string FlagDLAdmin { get; set; } = SysUserGroupConst.FLAG_INACTIVE;  // Sys_User.cs:40
    public string FlagSysAdmin { get; set; } = SysUserGroupConst.FLAG_INACTIVE; // Sys_User.cs:42
    public string FlagNNTAdmin { get; set; } = SysUserGroupConst.FLAG_INACTIVE; // Sys_User.cs:44
    public string? CustomerCodeSys { get; set; }               // Sys_User.cs:46
    public string? CustomerCode { get; set; }                  // Sys_User.cs:47
    public string? CustomerName { get; set; }                  // Sys_User.cs:48
    public string FlagActive { get; set; } = SysUserGroupConst.FLAG_ACTIVE; // Sys_User.cs:49 — 1=Hoạt động, 0=Ngưng
    public string? LogLUDTimeUTC { get; set; }                 // Sys_User.cs:51
    public string? LogLUBy { get; set; }                       // Sys_User.cs:53
    public string? ACLanguage { get; set; } = "vi";            // Sys_User.cs:61
    public string? ACTimeZone { get; set; } = "+07:00";        // Sys_User.cs:67
    public string? ACId { get; set; }                          // Sys_User.cs:55 — AuthCenter ID
    public string? ACAvatar { get; set; }                      // Sys_User.cs:57
    public string? ACEmail { get; set; }                       // Sys_User.cs:59
    public string? ACName { get; set; }                        // Sys_User.cs:63
    public string? ACPhone { get; set; }                       // Sys_User.cs:65
    public string? AuthorizeDTimeStart { get; set; }           // Sys_User.cs:68
    public string? FlagBG { get; set; }                        // TblSys_User.FlagBG — Cờ background user
    public string? DepartmentName { get; set; }                // Sys_User.cs:81
    public string? GroupName { get; set; }                     // Sys_User.cs:82
    public string FlagCreditFund { get; set; } = SysUserGroupConst.FLAG_INACTIVE; // Sys_User.cs:85
    public string FlagBranch { get; set; } = SysUserGroupConst.FLAG_INACTIVE;     // Sys_User.cs:86
    public string? AgentId { get; set; }                       // Sys_User.cs:87 — CallCenter AgentId
    public string? ExtId { get; set; }                         // Sys_User.cs:88 — CallCenter ExtId
    public string? Alias { get; set; }                         // Sys_User.cs:89 — CallCenter Số máy lẻ
    [System.Text.Json.Serialization.JsonIgnore]
    public string? PasswordHash { get; set; }                  // Mật khẩu đã băm PBKDF2 (ẩn khỏi JSON)

    public string ActiveText => SysUserGroupConst.ActiveText(FlagActive);
}

/// <summary>
/// Nhóm người dùng &amp; phân quyền. Port 1:1 <c>Sys_Group.cs</c> &amp; <c>TblSys_Group</c>.
/// </summary>
public class SysGroup : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";                // Sys_Group.cs:11 — Mã nhóm (PK nghiệp vụ)
    public string? NetworkID { get; set; }                     // Sys_Group.cs:13
    public string GroupName { get; set; } = "";                // Sys_Group.cs:16 — Tên nhóm
    public string? GroupDesc { get; set; }                     // Sys_Group.cs:17 — Mô tả nhóm
    public string FlagActive { get; set; } = SysUserGroupConst.FLAG_ACTIVE; // Sys_Group.cs:19
    public string? LogLUDTimeUTC { get; set; }                 // Sys_Group.cs:21
    public string? LogLUBy { get; set; }                       // Sys_Group.cs:23
    public int QtyUser { get; set; }                           // Sys_Group.cs:24 — Số thành viên
    public string? GroupType { get; set; } // Loại nhóm phân quyền
    public string? DepartmentCode { get; set; } // Phòng ban chủ quản
    public string? ScopeLevel { get; set; } // Phạm vi dữ liệu
    public int PermissionCount { get; set; } = 12; // Số quyền chức năng

    public string ActiveText => SysUserGroupConst.ActiveText(FlagActive);
}

/// <summary>
/// Bảng gán người dùng vào nhóm phân quyền. Port 1:1 <c>Const.Main.cs:Sys_UserInGroup</c> &amp; <c>RT_Sys_Group.cs:13</c>.
/// </summary>
public class SysUserInGroup : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";
    public string UserCode { get; set; } = "";
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Phân quyền phạm vi xem eTicket của nhóm. Port 1:1 <c>Sys_AbilityViewEticket.cs</c>.
/// </summary>
public class SysAbilityViewEticket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";                // Sys_AbilityViewEticket.cs:11
    public string? NetworkID { get; set; }                     // Sys_AbilityViewEticket.cs:12
    public bool FlagViewUserAction { get; set; } = true;       // Sys_AbilityViewEticket.cs:13
    public bool FlagViewDepartment { get; set; }               // Sys_AbilityViewEticket.cs:14
    public bool FlagViewCompany { get; set; }                  // Sys_AbilityViewEticket.cs:15
    public bool FlagViewAll { get; set; }                      // Sys_AbilityViewEticket.cs:16
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Phân quyền phạm vi xem khách hàng của nhóm. Port 1:1 <c>Sys_AbilityViewCustomer.cs</c>.
/// </summary>
public class SysAbilityViewCustomer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";                // Sys_AbilityViewCustomer.cs:11
    public string? NetworkID { get; set; }                     // Sys_AbilityViewCustomer.cs:12
    public bool FlagCtmViewOwner { get; set; } = true;         // Sys_AbilityViewCustomer.cs:13
    public bool FlagCtmViewDepartment { get; set; }            // Sys_AbilityViewCustomer.cs:14
    public bool FlagCtmViewCompany { get; set; }               // Sys_AbilityViewCustomer.cs:15
    public bool FlagCtmViewAll { get; set; }                   // Sys_AbilityViewCustomer.cs:16
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class RQ_Sys_User
{
    public SysUser? Sys_User { get; set; }
}

public class RT_Sys_User
{
    public List<SysUser> Lst_Sys_User { get; set; } = [];
}

public class RQ_Sys_Group
{
    public SysGroup? Sys_Group { get; set; }
}

public class RT_Sys_Group
{
    public List<SysGroup> Lst_Sys_Group { get; set; } = [];
    public List<SysUserInGroup> Lst_Sys_UserInGroup { get; set; } = [];
}
