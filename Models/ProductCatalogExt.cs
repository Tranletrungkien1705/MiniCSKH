using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 5: Mst_Model / Mst_ProductType / Mst_Unit / Mst_Spec / Mst_SpecPrice / Prd_PrdIDCustomField):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_Model, TblMst_ProductType, TblMst_Unit, TblMst_Spec, TblMst_SpecPrice, TblPrd_PrdIDCustomField)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OS_PrdCenter_Mst_Model.cs & OS_PrdCenter_Prd_PrdIDCustomField.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/ProductCustomerCenter/Error.idN.OS.PrdCenter.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.OS.PrdCenter.Cloud.cs.</summary>
public static class ProductCatalogExtErr
{
    public const string OS_PrdCenter_Mst_Model_Get = "ErridnSkyCS.OS_PrdCenter_Mst_Model_Get";
    public const string OS_PrdCenter_Mst_Model_Create = "ErridnSkyCS.OS_PrdCenter_Mst_Model_Create";
    public const string OS_PrdCenter_Mst_Model_Update = "ErridnSkyCS.OS_PrdCenter_Mst_Model_Update";
    public const string OS_PrdCenter_Mst_Model_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_Model_Delete";

    public const string OS_PrdCenter_Mst_Unit_Get = "ErridnSkyCS.OS_PrdCenter_Mst_Unit_Get";
    public const string OS_PrdCenter_Mst_Unit_Create = "ErridnSkyCS.OS_PrdCenter_Mst_Unit_Create";
    public const string OS_PrdCenter_Mst_Unit_Update = "ErridnSkyCS.OS_PrdCenter_Mst_Unit_Update";
    public const string OS_PrdCenter_Mst_Unit_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_Unit_Delete";

    public const string OS_PrdCenter_Mst_Spec_Get = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Get";
    public const string OS_PrdCenter_Mst_Spec_Add = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Add";
    public const string OS_PrdCenter_Mst_Spec_Upd = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Upd";
    public const string OS_PrdCenter_Mst_Spec_Del = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Del";

    public const string OS_PrdCenter_Mst_SpecPrice_Get = "ErridnSkyCS.Mst_SpecPrice_Get";
    public const string OS_PrdCenter_Mst_SpecPrice_Create = "ErridnSkyCS.OS_PrdCenter_Mst_SpecPrice_Create";
    public const string OS_PrdCenter_Mst_SpecPrice_Update = "ErridnSkyCS.OS_PrdCenter_Mst_SpecPrice_Update";
    public const string OS_PrdCenter_Mst_SpecPrice_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_SpecPrice_Delete";

    public const string OS_PrdCenter_Mst_SpecType1_Get = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Get";
    public const string OS_PrdCenter_Mst_SpecType1_Create = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Create";
    public const string OS_PrdCenter_Mst_SpecType1_Update = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Update";
    public const string OS_PrdCenter_Mst_SpecType1_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Delete";
    public const string OS_PrdCenter_Prd_PrdIDCustomField_Create = "ErridnSkyCS.OS_PrdCenter_Prd_PrdIDCustomField_Create";
}

/// <summary>Model / Dòng sản phẩm. Port 1:1 <c>TblMst_Model</c> &amp; <c>OS_PrdCenter_Mst_Model.cs</c>.</summary>
public class MstModel : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:2258 (OrgID -> SrcOrgID)
    public string ModelCode { get; set; } = "";               // Const.Main.cs:2259
    public string? NetworkModelCode { get; set; }             // Const.Main.cs:2260
    public string? NetworkID { get; set; }                    // Const.Main.cs:2261
    public string ModelName { get; set; } = "";               // Const.Main.cs:2262
    public string? OrgModelCode { get; set; }                 // Const.Main.cs:2263
    public string? BrandCode { get; set; }                    // Const.Main.cs:2264
    public string? Remark { get; set; }                       // Const.Main.cs:2265
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2266
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2267
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2268
    public string? mb_BrandCode { get; set; }                 // Const.Main.cs:2269
    public string? mb_BrandName { get; set; }                 // Const.Main.cs:2270

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Loại sản phẩm. Port 1:1 <c>TblMst_ProductType</c> (Const.Main.cs:4726).</summary>
public class MstProductType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ProductType { get; set; } = "";             // Const.Main.cs:4728
    public string ProductTypeName { get; set; } = "";         // Const.Main.cs:4729
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4730
    public string? CategoryGroup { get; set; } // Nhóm hàng hóa/dịch vụ
    public bool TrackSerialNo { get; set; } = false; // Quản lý theo Serial/IMEI
    public int DefaultWarrantyMonths { get; set; } = 12; // Bảo hành mặc định (tháng)
    public decimal DefaultVatRate { get; set; } = 8; // Thuế suất VAT (%)
    public string? Description { get; set; } // Mô tả loại sản phẩm
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Đơn vị tính. Port 1:1 <c>TblMst_Unit</c> (Const.Main.cs:2273).</summary>
public class MstUnit : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UnitCode { get; set; } = "";                // Const.Main.cs:2275
    public string? NetworkID { get; set; }                    // Const.Main.cs:2276
    public string UnitName { get; set; } = "";                // Const.Main.cs:2277
    public string? Remark { get; set; }                       // Const.Main.cs:2278
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2279
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2280
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2281
    public string? UnitGroup { get; set; } // Nhóm đơn vị tính
    public decimal ConversionFactor { get; set; } = 1; // Hệ số quy đổi chuẩn
    public int DecimalPlaces { get; set; } = 0; // Số lẻ thập phân
    public bool IsBaseUnit { get; set; } = true; // Đơn vị gốc
}

/// <summary>Đặc tính / Hàng hóa chi tiết (Spec). Port 1:1 <c>TblMst_Spec</c> (Const.Main.cs:2284).</summary>
public class MstSpec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:2286 (OrgID -> SrcOrgID)
    public string SpecCode { get; set; } = "";                // Const.Main.cs:2287
    public string? NetworkSpecCode { get; set; }              // Const.Main.cs:2288
    public string? NetworkID { get; set; }                    // Const.Main.cs:2289
    public string SpecName { get; set; } = "";                // Const.Main.cs:2290
    public string? SpecDesc { get; set; }                     // Const.Main.cs:2291
    public string? ModelCode { get; set; }                    // Const.Main.cs:2292
    public string? SpecType1 { get; set; }                    // Const.Main.cs:2293
    public string? SpecType2 { get; set; }                    // Const.Main.cs:2294
    public string? Color { get; set; }                        // Const.Main.cs:2295
    public string FlagHasSerial { get; set; } = "0";          // Const.Main.cs:2296
    public string FlagHasLOT { get; set; } = "0";             // Const.Main.cs:2297
    public string? DefaultUnitCode { get; set; }              // Const.Main.cs:2298
    public string? StandardUnitCode { get; set; }             // Const.Main.cs:2299
    public string? Remark { get; set; }                       // Const.Main.cs:2300
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2301
    public string? CustomField1 { get; set; }                 // Const.Main.cs:2302
    public string? CustomField2 { get; set; }                 // Const.Main.cs:2303
    public string? CustomField3 { get; set; }                 // Const.Main.cs:2304
    public string? CustomField4 { get; set; }                 // Const.Main.cs:2305
    public string? CustomField5 { get; set; }                 // Const.Main.cs:2306
    public string? CustomField6 { get; set; }                 // Const.Main.cs:2307
    public string? CustomField7 { get; set; }                 // Const.Main.cs:2308
    public string? CustomField8 { get; set; }                 // Const.Main.cs:2309
    public string? CustomField9 { get; set; }                 // Const.Main.cs:2310
    public string? CustomField10 { get; set; }                // Const.Main.cs:2311
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2312
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2313
}

/// <summary>Bảng giá theo Spec &amp; Đơn vị tính. Port 1:1 <c>TblMst_SpecPrice</c> (Const.Main.cs:2400).</summary>
public class MstSpecPrice : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:2402 (OrgID -> SrcOrgID)
    public string SpecCode { get; set; } = "";                // Const.Main.cs:2403
    public string UnitCode { get; set; } = "";                // Const.Main.cs:2404
    public string? NetworkID { get; set; }                    // Const.Main.cs:2405
    public decimal BuyPrice { get; set; }                     // Const.Main.cs:2406
    public decimal SellPrice { get; set; }                    // Const.Main.cs:2407
    public string CurrencyCode { get; set; } = "VND";         // Const.Main.cs:2408
    public decimal DiscountVND { get; set; }                  // Const.Main.cs:2409
    public string? VATRateCode { get; set; }                  // Const.Main.cs:2410
    public string? EffectDTimeStart { get; set; }             // Const.Main.cs:2411
    public string? EffectDTimeEnd { get; set; }               // Const.Main.cs:2412
    public string? Remark { get; set; }                       // Const.Main.cs:2413
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2414
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2415
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2416
}

/// <summary>Trường tùy biến Serial/ProductID. Port 1:1 <c>TblPrd_PrdIDCustomField</c> &amp; <c>OS_PrdCenter_Prd_PrdIDCustomField.cs</c>.</summary>
public class PrdPrdIdCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:2355 (OrgID -> SrcOrgID)
    public string PrdCustomFieldCode { get; set; } = "";      // Const.Main.cs:2356
    public string? NetworkID { get; set; }                    // Const.Main.cs:2357
    public string PrdCustomFieldName { get; set; } = "";      // Const.Main.cs:2358
    public string DBPhysicalType { get; set; } = "nvarchar";  // Const.Main.cs:2359
    public string? Remark { get; set; }                       // Const.Main.cs:2360
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2361
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2362
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2363
}
