using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 5: SLA & Đặc tính sản phẩm):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_SLACustomerGroupCN.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_SLATicketCustomType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Mst_SpecCustomField.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Mst_SpecUnit.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs & Error.idN.OS.PrdCenter.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.idN.OS.PrdCenter.Cloud.cs.</summary>
public static class SlaSpecErr
{
    public const string Mst_SLA_Save_InvalidSLAIDCode = "ErridnSkyCS.Mst_SLA_Save_InvalidSLAIDCode";
    public const string Mst_SLA_Save_InvalidOrgID = "ErridnSkyCS.Mst_SLA_Save_InvalidOrgID";
    public const string Mst_SLA_Save_Input_Mst_SLACustomerGroupCNTblNotFound = "ErridnSkyCS.Mst_SLA_Save_Input_Mst_SLACustomerGroupCNTblNotFound";
    public const string Mst_SLA_Save_Input_Mst_SLATicketCustomTypeTblNotFound = "ErridnSkyCS.Mst_SLA_Save_Input_Mst_SLATicketCustomTypeTblNotFound";
    public const string Mst_SLA_Save_DataDetail_Duplicate = "ErridnSkyCS.Mst_SLA_Save_DataDetail_Duplicate";

    public const string OS_PrdCenter_Mst_SpecCustomField_Get = "ErridnSkyCS.OS_PrdCenter_Mst_SpecCustomField_Get";
    public const string OS_PrdCenter_Mst_SpecCustomField_Update = "ErridnSkyCS.OS_PrdCenter_Mst_SpecCustomField_Update";

    public const string OS_PrdCenter_Mst_SpecUnit_Get = "ErridnSkyCS.OS_PrdCenter_Mst_SpecUnit_Get";
    public const string OS_PrdCenter_Mst_SpecUnit_Create = "ErridnSkyCS.OS_PrdCenter_Mst_SpecUnit_Create";
    public const string OS_PrdCenter_Mst_SpecUnit_Update = "ErridnSkyCS.OS_PrdCenter_Mst_SpecUnit_Update";
    public const string OS_PrdCenter_Mst_SpecUnit_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_SpecUnit_Delete";
}

/// <summary>
/// Áp dụng SLA cho nhóm khách hàng cá nhân. Port 1:1 <c>Mst_SLACustomerGroupCN.cs</c>.
/// </summary>
public class MstSlaCustomerGroupCn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerGrpCode { get; set; } = "";         // Mst_SLACustomerGroupCN.cs:11
    public string SLAID { get; set; } = "";                   // Mst_SLACustomerGroupCN.cs:12
    public string? SrcOrgID { get; set; }                     // Mst_SLACustomerGroupCN.cs:13 (OrgID -> SrcOrgID)
    public string? LogLUDTimeUTC { get; set; }                // Mst_SLACustomerGroupCN.cs:14
    public string? LogLUBy { get; set; }                      // Mst_SLACustomerGroupCN.cs:15
    public string? CustomerGrpName { get; set; } // Tên nhóm khách hàng
    public string? SLALevel { get; set; } // Hạng cam kết SLA
    public int FirstResponseMin { get; set; } = 30; // Phản hồi đầu (phút)
    public int ResolutionMin { get; set; } = 240; // Giải quyết tối đa (phút)
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? Remark { get; set; } // Ghi chú chính sách
}

/// <summary>
/// Áp dụng SLA cho loại ticket tùy biến. Port 1:1 <c>Mst_SLATicketCustomType.cs</c>.
/// </summary>
public class MstSlaTicketCustomType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SLAID { get; set; } = "";                   // Mst_SLATicketCustomType.cs:11
    public string? SrcOrgID { get; set; }                     // Mst_SLATicketCustomType.cs:12 (OrgID -> SrcOrgID)
    public string TicketCustomType { get; set; } = "";        // Mst_SLATicketCustomType.cs:13
    public string? LogLUDTimeUTC { get; set; }                // Mst_SLATicketCustomType.cs:14
    public string? LogLUBy { get; set; }                      // Mst_SLATicketCustomType.cs:15
    public string? TicketCustomTypeName { get; set; } // Tên phân loại phiếu
    public string? SLALevel { get; set; } // Hạng SLA áp dụng
    public int FirstResponseMin { get; set; } = 30; // Phản hồi đầu (phút)
    public int ResolutionMin { get; set; } = 240; // Giải quyết tối đa (phút)
    public string? BusinessHourMode { get; set; } // Lịch làm việc tính SLA
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>
/// Trường tùy biến đặc tính sản phẩm (ProductCenter). Port 1:1 <c>Mst_SpecCustomField.cs</c>.
/// </summary>
public class MstSpecCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SpecCustomFieldCode { get; set; } = "";     // Mst_SpecCustomField.cs:11
    public string? SrcOrgID { get; set; }                     // Mst_SpecCustomField.cs:13 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Mst_SpecCustomField.cs:15
    public string SpecCustomFieldName { get; set; } = "";     // Mst_SpecCustomField.cs:17
    public string? DBPhysicalType { get; set; } = "NVARCHAR"; // Mst_SpecCustomField.cs:19
    public string? Remark { get; set; }                       // Mst_SpecCustomField.cs:21
    public string FlagActive { get; set; } = "1";             // Mst_SpecCustomField.cs:23
    public string? LogLUDTimeUTC { get; set; }                // Mst_SpecCustomField.cs:25
    public string? LogLUBy { get; set; }                      // Mst_SpecCustomField.cs:27

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Quy đổi đơn vị tính &amp; kích thước đặc tính sản phẩm. Port 1:1 <c>Mst_SpecUnit.cs</c>.
/// </summary>
public class MstSpecUnit : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Mst_SpecUnit.cs:11 (OrgID -> SrcOrgID)
    public string SpecCode { get; set; } = "";                // Mst_SpecUnit.cs:13
    public string UnitCode { get; set; } = "";                // Mst_SpecUnit.cs:15
    public string? NetworkID { get; set; }                    // Mst_SpecUnit.cs:17
    public string? StandardUnitCode { get; set; }             // Mst_SpecUnit.cs:19
    public string? SpecUnitDesc { get; set; }                 // Mst_SpecUnit.cs:21
    public decimal Qty { get; set; } = 1m;                    // Mst_SpecUnit.cs:23
    public decimal Length { get; set; }                       // Mst_SpecUnit.cs:25
    public decimal Width { get; set; }                        // Mst_SpecUnit.cs:27
    public decimal Height { get; set; }                       // Mst_SpecUnit.cs:29
    public decimal Volume { get; set; }                       // Mst_SpecUnit.cs:31
    public decimal Weight { get; set; }                       // Mst_SpecUnit.cs:33
    public string? Remark { get; set; }                       // Mst_SpecUnit.cs:35
    public string FlagActive { get; set; } = "1";             // Mst_SpecUnit.cs:37
    public string? LogLUDTimeUTC { get; set; }                // Mst_SpecUnit.cs:39
    public string? LogLUBy { get; set; }                      // Mst_SpecUnit.cs:41
}
