namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 6 — Cụm 6: Sys_Access / Sys_Object / Sys_Modules):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblSys_Access, TblSys_Object, TblSys_Modules)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_Modules.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sys_Object.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RT_Sys_Access.cs
//   - 12.Dev.Common/idn.SkyCS.Common/ModelsUI/Sys_AccessUI.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Sys_Access_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Sys_Access_*).</summary>
public static class SysAccessErr
{
    public const string Sys_Access_Save_InvalidInput = "ErridnSkyCS.Sys_Access_Save_InvalidInput";
    public const string Sys_Access_Update_InvalidInput = "ErridnSkyCS.Sys_Access_Update_InvalidInput";
    public const string Sys_Access_Delete_InvalidInput = "ErridnSkyCS.Sys_Access_Delete_InvalidInput";
    public const string Sys_Group_NotFound = SysUserGroupErr.Sys_Group_NotFound;
}

/// <summary>Module chức năng hệ thống. Port 1:1 <c>Sys_Modules.cs</c>.</summary>
public class SysModule : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string ModuleCode { get; set; } = "";                // Sys_Modules.cs:11
    public string? NetworkID { get; set; }                      // Sys_Modules.cs:13
    public string? SolutionCode { get; set; }                   // Sys_Modules.cs:15
    public string ModuleName { get; set; } = "";                // Sys_Modules.cs:17
    public string? Description { get; set; }                    // Sys_Modules.cs:19
    public int QtyInvoice { get; set; }                         // Sys_Modules.cs:21
    public int ValCapacity { get; set; }                        // Sys_Modules.cs:23
    public string FlagActive { get; set; } = SysUserGroupConst.FLAG_ACTIVE; // Sys_Modules.cs:25
    public string? LogLUDTimeUTC { get; set; }                  // Sys_Modules.cs:27
    public string? LogLUBy { get; set; }                        // Sys_Modules.cs:29
    public string? ss_SolutionCode { get; set; }                // Sys_Modules.cs:31
    public string? ss_SolutionName { get; set; }                // Sys_Modules.cs:33
}

/// <summary>Đối tượng / Màn hình / Quyền thao tác hệ thống. Port 1:1 <c>Sys_Object.cs</c>.</summary>
public class SysObject : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string ObjectCode { get; set; } = "";                // Sys_Object.cs:11
    public string ObjectName { get; set; } = "";                // Sys_Object.cs:13
    public string? ServiceCode { get; set; }                    // Sys_Object.cs:15
    public string ObjectType { get; set; } = "MENU";            // Sys_Object.cs:17 — MENU / BUTTON
    public string FlagExecModal { get; set; } = "0";            // Sys_Object.cs:19
    public string FlagActive { get; set; } = SysUserGroupConst.FLAG_ACTIVE; // Sys_Object.cs:21
    public string? LogLUDTimeUTC { get; set; }                  // Sys_Object.cs:23
    public string? LogLUBy { get; set; }                        // Sys_Object.cs:25
}

/// <summary>Phân quyền GroupCode ↔ ObjectCode. Port 1:1 <c>TblSys_Access</c> &amp; <c>RT_Sys_Access.cs</c>.</summary>
public class SysAccess : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";                 // TblSys_Access.GroupCode
    public string ObjectCode { get; set; } = "";                // TblSys_Access.ObjectCode
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? GroupName { get; set; } // Tên nhóm người dùng
    public string? ObjectName { get; set; } // Tên chức năng / Màn hình
    public string? ModuleCode { get; set; } // Mã phân hệ
    public bool CanView { get; set; } = true; // Quyền xem
    public bool CanCreate { get; set; } = true; // Quyền thêm mới
    public bool CanUpdate { get; set; } = true; // Quyền cập nhật
    public bool CanExport { get; set; } = true; // Quyền xuất Excel/PDF
}
