using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 1: Mst_VATRate / Mst_PaymentTerm / iNOS_Mst_BizField / Mst_Sys_Config):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_VATRate.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_PaymentTerm)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/iNOS_Mst_BizField.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Sys_Config.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.OS.PrdCenter.Cloud.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVAN.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.OS.PrdCenter.Cloud.cs / Error.idN.SkyCS.Master.cs / Error.idN.TVAN.Cloud.cs.</summary>
public static class TaxPaymentConfigErr
{
    public const string OS_PrdCenter_Mst_VATRate_Get = "ErridnSkyCS.OS_PrdCenter_Mst_VATRate_Get";
    public const string OS_PrdCenter_Mst_VATRate_Create = "ErridnSkyCS.OS_PrdCenter_Mst_VATRate_Create";
    public const string OS_PrdCenter_Mst_VATRate_Update = "ErridnSkyCS.OS_PrdCenter_Mst_VATRate_Update";
    public const string OS_PrdCenter_Mst_VATRate_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_VATRate_Delete";

    public const string Mst_PaymentTerm_CheckDB_PaymentTermNotFound = "ErridnSkyCS.Mst_PaymentTerm_CheckDB_PaymentTermNotFound";
    public const string Mst_PaymentTerm_CheckDB_PaymentTermExist = "ErridnSkyCS.Mst_PaymentTerm_CheckDB_PaymentTermExist";
    public const string Mst_PaymentTerm_Create_InvalidInput = "ErridnSkyCS.Mst_PaymentTerm_Create_InvalidInput";
    public const string Mst_PaymentTerm_Update_InvalidInput = "ErridnSkyCS.Mst_PaymentTerm_Update_InvalidInput";
    public const string Mst_PaymentTerm_Delete_InvalidInput = "ErridnSkyCS.Mst_PaymentTerm_Delete_InvalidInput";
    public const string Mst_PaymentTerm_Save_InvalidPaymentTermCode = "ErridnSkyCS.Mst_PaymentTerm_Save_InvalidPaymentTermCode";
    public const string Mst_PaymentTerm_Save_InvalidPaymentTermName = "ErridnSkyCS.Mst_PaymentTerm_Save_InvalidPaymentTermName";

    public const string iNOS_Mst_BizField_Get = "ErridnSkyCS.iNOS_Mst_BizField_Get";
    public const string Mst_Sys_Config_Save_InvalidInput = "ErridnSkyCS.Mst_PaymentTerm_Save_InvalidInput";
}

/// <summary>
/// Danh mục Thuế suất GTGT. Port 1:1 <c>Mst_VATRate.cs</c>.
/// </summary>
public class MstVatRate : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string VATRateCode { get; set; } = "";             // Mst_VATRate.cs:11 — Mã thuế suất
    public string? NetworkID { get; set; }                    // Mst_VATRate.cs:13
    public decimal VATRate { get; set; }                      // Mst_VATRate.cs:15 — Tỷ lệ % VAT
    public string? VATDesc { get; set; }                      // Mst_VATRate.cs:17 — Mô tả thuế suất
    public string? Remark { get; set; }                       // Mst_VATRate.cs:19 — Ghi chú
    public string FlagActive { get; set; } = "1";             // Mst_VATRate.cs:21
    public string? LogLUDTimeUTC { get; set; }                // Mst_VATRate.cs:23
    public string? LogLUBy { get; set; }                      // Mst_VATRate.cs:25

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngừng";
}

/// <summary>
/// Danh mục Điều khoản thanh toán. Port 1:1 <c>Const.Main.cs (TblMst_PaymentTerm)</c> &amp; <c>RT_Mst_PaymentTerm.cs</c>.
/// </summary>
public class MstPaymentTerm : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PaymentTermCode { get; set; } = "";         // Const.Main.cs:4851 — Mã ĐK thanh toán
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4852 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Const.Main.cs:4853
    public string PaymentTermName { get; set; } = "";         // Const.Main.cs:4854 — Tên ĐK thanh toán
    public string? PTType { get; set; }                       // Const.Main.cs:4855 — Loại ĐK thanh toán
    public string? PTDesc { get; set; }                       // Const.Main.cs:4856 — Mô tả
    public int OwedDay { get; set; }                          // Const.Main.cs:4857 — Số ngày công nợ
    public decimal CreditLimit { get; set; }                  // Const.Main.cs:4858 — Hạn mức tín dụng
    public decimal DepositPercent { get; set; }               // Const.Main.cs:4859 — Tỷ lệ đặt cọc (%)
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4860
    public string? Remark { get; set; }                       // Const.Main.cs:4861
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4862
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4863

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngừng";
}

/// <summary>
/// Danh mục Ngành nghề / Lĩnh vực kinh doanh iNOS. Port 1:1 <c>iNOS_Mst_BizField.cs</c>.
/// </summary>
public class InosMstBizField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BizFieldCode { get; set; } = "";            // iNOS_Mst_BizField.cs:11 — Mã lĩnh vực
    public string? NetworkID { get; set; }                    // iNOS_Mst_BizField.cs:13
    public string BizFieldName { get; set; } = "";            // iNOS_Mst_BizField.cs:15 — Tên lĩnh vực
    public string FlagActive { get; set; } = "1";             // iNOS_Mst_BizField.cs:17
    public string? LogLUDTimeUTC { get; set; }                // iNOS_Mst_BizField.cs:19
    public string? LogLUBy { get; set; }                      // iNOS_Mst_BizField.cs:21
    public string? IndustryGroup { get; set; } // Nhóm ngành nghề
    public string? DefaultSlaTier { get; set; } // Hạng SLA khuyến nghị
    public int PriorityWeight { get; set; } = 1; // Trọng số ưu tiên
    public string? Description { get; set; } // Mô tả ngành nghề

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngừng";
}

/// <summary>
/// Cấu hình cờ hệ thống gốc (Network). Port 1:1 <c>Mst_Sys_Config.cs</c>.
/// </summary>
public class MstSysConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string NetworkID { get; set; } = "NW_DEFAULT";     // Mst_Sys_Config.cs:11 — Mã Network
    public string FlagCurrency { get; set; } = "0";           // Mst_Sys_Config.cs:12 — Cờ đa tiền tệ
    public string FlagSupportUPDiffer { get; set; } = "0";    // Mst_Sys_Config.cs:13 — Cho phép lệch đơn giá
    public string FlagUPVAT { get; set; } = "0";              // Mst_Sys_Config.cs:14 — Đơn giá gồm VAT
    public string FlagColmnConfig { get; set; } = "1";        // Mst_Sys_Config.cs:15 — Cấu hình cột hiển thị
    public string FlagOrderInvBalanceZero { get; set; } = "0";// Mst_Sys_Config.cs:16 — Cho phép xuất kho tồn 0
    public string FlagInventoryIntergration { get; set; } = "0"; // Mst_Sys_Config.cs:17 — Tích hợp kho
    public string? LogLUDTimeUTC { get; set; }                // Mst_Sys_Config.cs:18
    public string? LogLUBy { get; set; }                      // Mst_Sys_Config.cs:19
    public string? DefaultLanguage { get; set; } // Ngôn ngữ hệ thống
    public string? SlaTimeZone { get; set; } // Múi giờ tính SLA
    public int MaxAttachSizeMb { get; set; } = 20; // Giới hạn tệp đính kèm (MB)
    public bool AutoCreateTicketFromCall { get; set; } = true; // Tự tạo phiếu từ cuộc gọi
    public bool AutoSendCsatOnSolved { get; set; } = true; // Tự gửi CSAT khi SOLVED
}
