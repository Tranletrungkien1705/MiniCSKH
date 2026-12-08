using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 7: Danh mục Tài chính & Giấy tờ):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Mst_CurrencyEx.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Fund.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_GovIDType.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/ProductCustomerCenter/Error.idN.OS.PrdCenter.Cloud.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVAN.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.OS.PrdCenter.Cloud.cs &amp; Error.idN.TVAN.Cloud.cs.</summary>
public static class FinanceGovCatalogErr
{
    public const string OS_PrdCenter_Mst_CurrencyEx_Get = "ErridnSkyCS.OS_PrdCenter_Mst_CurrencyEx_Get";
    public const string OS_PrdCenter_Mst_CurrencyEx_Create = "ErridnSkyCS.OS_PrdCenter_Mst_CurrencyEx_Create";
    public const string OS_PrdCenter_Mst_CurrencyEx_Update = "ErridnSkyCS.OS_PrdCenter_Mst_CurrencyEx_Update";
    public const string OS_PrdCenter_Mst_CurrencyEx_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_CurrencyEx_Delete";

    public const string Mst_GovIDType_CheckDB_GovIDTypeNotFound = "ErridnSkyCS.Mst_GovIDType_CheckDB_GovIDTypeNotFound";
    public const string Mst_GovIDType_CheckDB_GovIDTypeExist = "ErridnSkyCS.Mst_GovIDType_CheckDB_GovIDTypeExist";
    public const string Mst_GovIDType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_GovIDType_CheckDB_FlagActiveNotMatched";
    public const string Mst_GovIDType_Get = "ErridnSkyCS.Mst_GovIDType_Get";
}

/// <summary>
/// Tỷ giá ngoại tệ. Port 1:1 <c>Mst_CurrencyEx.cs</c>.
/// </summary>
public class MstCurrencyEx : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CurrencyCode { get; set; } = "";            // Mst_CurrencyEx.cs:11 — Mã tiền tệ (USD, EUR...)
    public string? NetworkID { get; set; }                    // Mst_CurrencyEx.cs:13
    public string CurrencyName { get; set; } = "";            // Mst_CurrencyEx.cs:15 — Tên tiền tệ
    public string BaseCurrencyCode { get; set; } = "VND";     // Mst_CurrencyEx.cs:17 — Tiền tệ gốc
    public decimal BuyRate { get; set; }                      // Mst_CurrencyEx.cs:19 — Tỷ giá mua
    public decimal SellRate { get; set; }                     // Mst_CurrencyEx.cs:21 — Tỷ giá bán
    public string? UpdatedTime { get; set; }                  // Mst_CurrencyEx.cs:23 — Thời điểm cập nhật tỷ giá
    public decimal InterEx { get; set; }                      // Mst_CurrencyEx.cs:25 — Tỷ giá quy đổi trung gian
    public string? Remark { get; set; }                       // Mst_CurrencyEx.cs:27
    public string? LogLUDTimeUTC { get; set; }                // Mst_CurrencyEx.cs:29
    public string? LogLUBy { get; set; }                      // Mst_CurrencyEx.cs:31
}

/// <summary>
/// Danh mục Quỹ tín dụng / Quỹ nội bộ. Port 1:1 <c>Mst_Fund.cs</c>.
/// </summary>
public class MstFund : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string FundCode { get; set; } = "";                // Mst_Fund.cs:11 — Mã quỹ
    public string? OrganCode { get; set; }                    // Mst_Fund.cs:13 — Mã đơn vị
    public string FundName { get; set; } = "";                // Mst_Fund.cs:15 — Tên quỹ
    public string FlagActive { get; set; } = "1";             // Mst_Fund.cs:17
    public string? LogLUDTimeUTC { get; set; }                // Mst_Fund.cs:19
    public string? LogLUBy { get; set; }                      // Mst_Fund.cs:21
    public string? OrganName { get; set; } // Tên đơn vị quản lý quỹ
    public string? CurrencyCode { get; set; } // Loại tiền tệ
    public string? BankName { get; set; } // Ngân hàng mở tài khoản
    public string? BankAccountNo { get; set; } // Số tài khoản quỹ
    public decimal DailyQuotaVnd { get; set; } = 0; // Hạn mức chi ngày (VNĐ)

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Danh mục Loại giấy tờ tùy thân (CCCD/CMND/Hộ chiếu). Port 1:1 <c>Mst_GovIDType.cs</c>.
/// </summary>
public class MstGovIdType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string GovIDType { get; set; } = "";               // Mst_GovIDType.cs:11 — Mã loại giấy tờ
    public string? NetworkID { get; set; }                    // Mst_GovIDType.cs:13
    public string GovIDTypeName { get; set; } = "";           // Mst_GovIDType.cs:15 — Tên loại giấy tờ
    public string? Remark { get; set; }                       // Mst_GovIDType.cs:17
    public string FlagActive { get; set; } = "1";             // Mst_GovIDType.cs:19
    public string? LogLUDTimeUTC { get; set; }                // Mst_GovIDType.cs:21
    public string? LogLUBy { get; set; }                      // Mst_GovIDType.cs:23
    public string? CountryCode { get; set; } // Quốc gia cấp
    public int MinLength { get; set; } = 9; // Độ dài tối thiểu
    public int MaxLength { get; set; } = 15; // Độ dài tối đa
    public string? RegexPattern { get; set; } // Mẫu kiểm tra định dạng

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}
