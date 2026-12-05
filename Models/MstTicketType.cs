namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 6 — Cụm 2: Mst_TicketType / Mst_TicketCustomType / Map_TicketTypeDepartment):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_TicketType, TblMst_TicketCustomType)
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.BE.cs (FlagUseType, TicketType)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_TicketCustomType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_TicketTypeMapCustom.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Map_TicketTypeDepartment.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Mst_TicketType_*, Mst_TicketCustomType_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số chuẩn cho phân loại eTicket (Const.Main.BE.cs:304-338).</summary>
public static class MstTicketConst
{
    public const string FLAG_ACTIVE = "1";
    public const string FLAG_INACTIVE = "0";
    public static readonly string[] ValidFlags = [FLAG_ACTIVE, FLAG_INACTIVE];

    // Const.Main.BE.cs:333 FlagUseType
    public const string USE_TYPE1 = "TYPE1";
    public const string USE_TYPE2 = "TYPE2";
    public const string USE_TYPE3 = "TYPE3";
    public static readonly string[] ValidUseTypes = [USE_TYPE1, USE_TYPE2, USE_TYPE3];

    public static string ActiveText(string? flag) => flag == FLAG_ACTIVE ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Mst_TicketType_*, Mst_TicketCustomType_*).</summary>
public static class MstTicketTypeErr
{
    public const string Mst_TicketType_CheckDB_TicketTypeNotFound = "ErridnSkyCS.Mst_TicketType_CheckDB_TicketTypeNotFound";
    public const string Mst_TicketType_CheckDB_TicketTypeExist = "ErridnSkyCS.Mst_TicketType_CheckDB_TicketTypeExist";
    public const string Mst_TicketType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_TicketType_CheckDB_FlagActiveNotMatched";
    public const string Mst_TicketType_Save_InvalidTicketType = "ErridnSkyCS.Mst_TicketType_Save_InvalidTicketType";
    public const string Mst_TicketType_Save_InvalidAgentTicketSourceName = "ErridnSkyCS.Mst_TicketType_Save_InvalidAgentTicketSourceName";
    public const string Mst_TicketType_Save_InvalidCustomerTicketSourceName = "ErridnSkyCS.Mst_TicketType_Save_InvalidCustomerTicketSourceName";
    public const string Mst_TicketType_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_TicketType_Save_InvalidFlagUseType";
    public const string Mst_TicketType_SaveMulti_TicketCustomTypeInvalid = "ErridnSkyCS.Mst_TicketType_SaveMulti_TicketCustomTypeInvalid";
    public const string Mst_TicketType_Update_InvalidInput = "ErridnSkyCS.Mst_TicketType_Update_InvalidInput";

    public const string Mst_TicketCustomType_CheckDB_TicketCustomTypeNotFound = "ErridnSkyCS.Mst_TicketCustomType_CheckDB_TicketCustomTypeNotFound";
    public const string Mst_TicketCustomType_CheckDB_TicketCustomTypeExist = "ErridnSkyCS.Mst_TicketCustomType_CheckDB_TicketCustomTypeExist";
    public const string Mst_TicketCustomType_Save_InvalidTicketCustomType = "ErridnSkyCS.Mst_TicketCustomType_Save_InvalidTicketCustomType";
    public const string Mst_TicketCustomType_Save_InvalidAgentTicketCustomTypeName = "ErridnSkyCS.Mst_TicketCustomType_Save_InvalidAgentTicketCustomTypeName";
    public const string Mst_TicketCustomType_Save_InvalidCustomerTicketCustomTypeName = "ErridnSkyCS.Mst_TicketCustomType_Save_InvalidCustomerTicketCustomTypeName";
    public const string Mst_TicketCustomType_Save_InvalidFlagUseType = "ErridnSkyCS.Mst_TicketCustomType_Save_InvalidFlagUseType";
}

/// <summary>
/// Loại eTicket. Port 1:1 <c>TblMst_TicketType</c> (Const.Main.cs:4978).
/// </summary>
public class MstTicketType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                          // TblMst_TicketType.OrgID
    public string TicketType { get; set; } = "";                // TblMst_TicketType.TicketType (PK nghiệp vụ)
    public string? NetworkID { get; set; }                      // TblMst_TicketType.NetworkID
    public string AgentTicketTypeName { get; set; } = "";       // TblMst_TicketType.AgentTicketTypeName
    public string CustomerTicketTypeName { get; set; } = "";    // TblMst_TicketType.CustomerTicketTypeName
    public string FlagUseType { get; set; } = MstTicketConst.USE_TYPE1; // TblMst_TicketType.FlagUseType
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // TblMst_TicketType.FlagActive
    public string? Remark { get; set; }                         // TblMst_TicketType.Remark
    public string? BusinessType { get; set; }                   // TblMst_TicketType.BusinessType
    public string? LogLUDTimeUTC { get; set; }                  // TblMst_TicketType.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                        // TblMst_TicketType.LogLUBy

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}

/// <summary>
/// Phân loại tùy biến eTicket. Port 1:1 <c>Mst_TicketCustomType.cs</c> &amp; <c>TblMst_TicketCustomType</c>.
/// </summary>
public class MstTicketCustomType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                          // Mst_TicketCustomType.cs:11
    public string TicketCustomType { get; set; } = "";          // Mst_TicketCustomType.cs:12
    public string? NetworkID { get; set; }                      // Mst_TicketCustomType.cs:13
    public string AgentTicketCustomTypeName { get; set; } = ""; // Mst_TicketCustomType.cs:14
    public string CustomerTicketCustomTypeName { get; set; } = ""; // Mst_TicketCustomType.cs:15
    public string FlagUseType { get; set; } = MstTicketConst.USE_TYPE1; // Mst_TicketCustomType.cs:16
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // Mst_TicketCustomType.cs:17
    public string? Remark { get; set; }                         // Mst_TicketCustomType.cs:18
    public string? LogLUDTimeUTC { get; set; }                  // Mst_TicketCustomType.cs:19
    public string? LogLUBy { get; set; }                        // Mst_TicketCustomType.cs:20

    public string ActiveText => MstTicketConst.ActiveText(FlagActive);
}

/// <summary>
/// Ánh xạ TicketType ↔ TicketCustomType. Port 1:1 <c>Mst_TicketTypeMapCustom.cs</c>.
/// </summary>
public class MstTicketTypeMapCustom : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketType { get; set; } = "";                // Mst_TicketTypeMapCustom.cs:11
    public string? OrgID { get; set; }                          // Mst_TicketTypeMapCustom.cs:12
    public string TicketCustomType { get; set; } = "";          // Mst_TicketTypeMapCustom.cs:13
    public string? AgentTicketCustomTypeName { get; set; }      // Mst_TicketTypeMapCustom.cs:14
    public string? CustomerTicketCustomTypeName { get; set; }   // Mst_TicketTypeMapCustom.cs:15
}

/// <summary>
/// Ánh xạ Loại eTicket với Phòng ban xử lý &amp; Template màn hình. Port 1:1 <c>Map_TicketTypeDepartment.cs</c>.
/// </summary>
public class MapTicketTypeDepartment : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                          // Map_TicketTypeDepartment.cs:11
    public string DepartmentCode { get; set; } = "";            // Map_TicketTypeDepartment.cs:12
    public string? DepartmentName { get; set; }                 // Map_TicketTypeDepartment.cs:13
    public string TicketType { get; set; } = "";                // Map_TicketTypeDepartment.cs:14
    public string? AgentTicketTypeName { get; set; }            // Map_TicketTypeDepartment.cs:15
    public string? CustomerTicketTypeName { get; set; }         // Map_TicketTypeDepartment.cs:16
    public string? ScrTplCreateCodeSys { get; set; }            // Map_TicketTypeDepartment.cs:17
    public string? ScrTplDetailCodeSys { get; set; }            // Map_TicketTypeDepartment.cs:18
    public int Idx { get; set; }                                // Map_TicketTypeDepartment.cs:19
    public string? NetworkID { get; set; }                      // Map_TicketTypeDepartment.cs:20
    public string FlagActive { get; set; } = MstTicketConst.FLAG_ACTIVE; // Map_TicketTypeDepartment.cs:21
    public string? LogLUDTimeUTC { get; set; }                  // Map_TicketTypeDepartment.cs:22
    public string? LogLUBy { get; set; }                        // Map_TicketTypeDepartment.cs:23
}
