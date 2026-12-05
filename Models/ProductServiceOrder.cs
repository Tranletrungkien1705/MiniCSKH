using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 5: Sản phẩm, BOM, Thuộc tính SP & Lệnh sửa chữa VelocaDV):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Prd_ProductID.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Prd_BOM.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Product_CustomField.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ProductCentrer/Mst_ProductImages.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/VelocaDV/Ser_ROProductPart.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/VelocaDV/Ser_ROProductService.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/ProductCustomerCenter/Error.idN.OS.PrdCenter.Cloud.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.OS.PrdCenter.Cloud.cs / Error.idN.SkyCS.Master.cs.</summary>
public static class ProductServiceOrderErr
{
    public const string OS_PrdCenter_Prd_ProductID_Get = "ErridnSkyCS.OS_PrdCenter_Prd_ProductID_Get";
    public const string OS_PrdCenter_Prd_ProductID_Create = "ErridnSkyCS.OS_PrdCenter_Prd_ProductID_Create";
    public const string OS_PrdCenter_Prd_ProductID_Update = "ErridnSkyCS.OS_PrdCenter_Prd_ProductID_Update";
    public const string OS_PrdCenter_Prd_ProductID_Delete = "ErridnSkyCS.OS_PrdCenter_Prd_ProductID_Delete";
    public const string ET_MetaColGroupSpec_Create_Input_Prd_BOMTblNotFound = "ErridnSkyCS.ET_MetaColGroupSpec_Create_Input_Prd_BOMTblNotFound";
    public const string MstCustomerV20GetROByID_RONoSysInvalid = "ErridnSkyCS.MstCustomerV20GetROByID_RONoSysInvalid";
}

/// <summary>
/// Quản lý Serial / Số định danh Sản phẩm (ProductID). Port 1:1 <c>ProductCentrer/Prd_ProductID.cs</c>.
/// </summary>
public class PrdProductId : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Prd_ProductID.cs:11 (OrgID -> SrcOrgID)
    public string ProductID { get; set; } = "";               // Prd_ProductID.cs:12 — Số serial/ProductID
    public string SpecCode { get; set; } = "";                // Prd_ProductID.cs:13 — Mã đặc tính SP
    public string? PrdCustomFieldCode { get; set; }           // Prd_ProductID.cs:14
    public string? ProductionDate { get; set; }               // Prd_ProductID.cs:15
    public string? LOTNo { get; set; }                        // Prd_ProductID.cs:16
    public string? BuyDate { get; set; }                      // Prd_ProductID.cs:17
    [JsonIgnore]
    public string? SecretNo { get; set; }                     // Prd_ProductID.cs:18 — ẩn khỏi JSON GET
    public string? WarrantyStartDate { get; set; }            // Prd_ProductID.cs:19
    public string? WarrantyExpiredDate { get; set; }          // Prd_ProductID.cs:20
    public int WarrantyDuration { get; set; }                 // Prd_ProductID.cs:21 (tháng)
    public string? RefNo1 { get; set; }                       // Prd_ProductID.cs:22
    public string? RefBiz1 { get; set; }                      // Prd_ProductID.cs:23
    public string? RefNo2 { get; set; }                       // Prd_ProductID.cs:24
    public string? RefBiz2 { get; set; }                      // Prd_ProductID.cs:25
    public string? RefNo3 { get; set; }                       // Prd_ProductID.cs:26
    public string? RefBiz3 { get; set; }                      // Prd_ProductID.cs:27
    public string? Buyer { get; set; }                        // Prd_ProductID.cs:28
    public string? NetworkProductIDCode { get; set; }         // Prd_ProductID.cs:29
    public string ProductIDStatus { get; set; } = "ACTIVE";   // Prd_ProductID.cs:30
    public string? CustomField1 { get; set; }                 // Prd_ProductID.cs:31
    public string? CustomField2 { get; set; }                 // Prd_ProductID.cs:32
    public string? CustomField3 { get; set; }                 // Prd_ProductID.cs:33
    public string? CustomField4 { get; set; }                 // Prd_ProductID.cs:34
    public string? CustomField5 { get; set; }                 // Prd_ProductID.cs:35
    public string? LogLUDTimeUTC { get; set; }                // Prd_ProductID.cs:36
    public string? LogLUBy { get; set; }                      // Prd_ProductID.cs:37
    public string? FlagExist { get; set; }                    // Prd_ProductID.cs:38
    public string? ms_SpecCode { get; set; }                  // Prd_ProductID.cs:39
    public string? ms_SpecName { get; set; }                  // Prd_ProductID.cs:40
    public string? ms_SpecDesc { get; set; }                  // Prd_ProductID.cs:41
    public string? ppidc_PrdCustomFieldCode { get; set; }     // Prd_ProductID.cs:42
    public string? ppidc_PrdCustomFieldName { get; set; }     // Prd_ProductID.cs:43
    public string? mm_ModelCode { get; set; }                 // Prd_ProductID.cs:44
    public string? mb_BrandCode { get; set; }                 // Prd_ProductID.cs:45
    public string? mb_BrandName { get; set; }                 // Prd_ProductID.cs:46
    public string? msp_UnitCode { get; set; }                 // Prd_ProductID.cs:47
    public string? msp_UnitName { get; set; }                 // Prd_ProductID.cs:48
    public string? ms_CustomField1 { get; set; }              // Prd_ProductID.cs:49
}

/// <summary>
/// Định mức cấu thành sản phẩm (Bill of Materials). Port 1:1 <c>ProductCentrer/Prd_BOM.cs</c>.
/// </summary>
public class PrdBom : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Prd_BOM.cs:11 (OrgID -> SrcOrgID)
    public string ProductCode { get; set; } = "";             // Prd_BOM.cs:12 — Mã TP/SP con
    public string? NetworkID { get; set; }                    // Prd_BOM.cs:13
    public string? OrgIDParent { get; set; }                  // Prd_BOM.cs:14
    public string ProductCodeParent { get; set; } = "";       // Prd_BOM.cs:15 — Mã SP cha
    public decimal Qty { get; set; } = 1m;                    // Prd_BOM.cs:16 — Số lượng định mức
    public string FlagActive { get; set; } = "1";             // Prd_BOM.cs:17
    public string? LogLUDTimeUTC { get; set; }                // Prd_BOM.cs:18
    public string? LogLUBy { get; set; }                      // Prd_BOM.cs:19
    public string? mp_ProductCode { get; set; }               // Prd_BOM.cs:20
    public string? mp_ProductName { get; set; }               // Prd_BOM.cs:21
    public decimal mp_UPBuy { get; set; }                     // Prd_BOM.cs:22
    public decimal mp_UPSell { get; set; }                    // Prd_BOM.cs:23
    public string? mp_ProductCodeUser { get; set; }           // Prd_BOM.cs:24
}

/// <summary>
/// Trường tùy chỉnh Sản phẩm. Port 1:1 <c>ProductCentrer/Product_CustomField.cs</c>.
/// </summary>
public class ProductCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Product_CustomField.cs:11 (OrgID -> SrcOrgID)
    public string ProductCustomFieldCode { get; set; } = "";  // Product_CustomField.cs:12
    public string? NetworkID { get; set; }                    // Product_CustomField.cs:13
    public string ProductCustomFieldName { get; set; } = "";  // Product_CustomField.cs:14
    public string DBPhysicalType { get; set; } = "nvarchar";  // Product_CustomField.cs:15
    public string FlagActive { get; set; } = "1";             // Product_CustomField.cs:16
    public string? LogLUDTimeUTC { get; set; }                // Product_CustomField.cs:17
    public string? LogLUBy { get; set; }                      // Product_CustomField.cs:18
}

/// <summary>
/// Hình ảnh Sản phẩm. Port 1:1 <c>ProductCentrer/Mst_ProductImages.cs</c>.
/// </summary>
public class MstProductImage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoID { get; set; }                          // Mst_ProductImages.cs:11
    public int Idx { get; set; }                              // Mst_ProductImages.cs:12
    public string? SrcOrgID { get; set; }                     // Mst_ProductImages.cs:13 (OrgID -> SrcOrgID)
    public string ProductCode { get; set; } = "";             // Mst_ProductImages.cs:14
    public string? NetworkID { get; set; }                    // Mst_ProductImages.cs:15
    public string? ProductImagePath { get; set; }             // Mst_ProductImages.cs:16
    public string? ProductImageSpec { get; set; }             // Mst_ProductImages.cs:17
    public string FlagIsImagePath { get; set; } = "1";        // Mst_ProductImages.cs:18
    public string? ProductImageName { get; set; }             // Mst_ProductImages.cs:19
    public string? ProductImageDesc { get; set; }             // Mst_ProductImages.cs:20
    public string FlagPrimaryImage { get; set; } = "0";       // Mst_ProductImages.cs:21
    public string FlagActive { get; set; } = "1";             // Mst_ProductImages.cs:22
    public string? LogLUDTimeUTC { get; set; }                // Mst_ProductImages.cs:23
    public string? LogLUBy { get; set; }                      // Mst_ProductImages.cs:24
}

/// <summary>
/// Phụ tùng trong Lệnh sửa chữa (VelocaDV). Port 1:1 <c>VelocaDV/Ser_ROProductPart.cs</c>.
/// </summary>
public class SerRoProductPart : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string RONoSys { get; set; } = "";                 // Ser_ROProductPart.cs:11 — Số RO hệ thống
    public int IdxPrdPart { get; set; }                       // Ser_ROProductPart.cs:12
    public string? NetworkID { get; set; }                    // Ser_ROProductPart.cs:13
    public string? SrcOrgID { get; set; }                     // Ser_ROProductPart.cs:14 (OrgID -> SrcOrgID)
    public string ProductCodePart { get; set; } = "";         // Ser_ROProductPart.cs:15
    public string? ProductCodeUserPart { get; set; }          // Ser_ROProductPart.cs:16
    public string ProductNamePart { get; set; } = "";         // Ser_ROProductPart.cs:17
    public string? UnitCode { get; set; }                     // Ser_ROProductPart.cs:18
    public string? RepairType { get; set; }                   // Ser_ROProductPart.cs:19
    public string? ObjectType { get; set; }                   // Ser_ROProductPart.cs:20
    public decimal Qty { get; set; } = 1m;                    // Ser_ROProductPart.cs:21
    public string? Remark { get; set; }                       // Ser_ROProductPart.cs:22
    public string? motp_ObjectTypeName { get; set; }          // Ser_ROProductPart.cs:23
    public string? sro_RONo { get; set; }                     // Ser_ROProductPart.cs:24
    public string? GroupRepairType { get; set; }              // Ser_ROProductPart.cs:26
    public string? GroupRepairTypeName { get; set; }          // Ser_ROProductPart.cs:27
    public string? mu_UnitName { get; set; }                  // Ser_ROProductPart.cs:28
}

/// <summary>
/// Công việc dịch vụ trong Lệnh sửa chữa (VelocaDV). Port 1:1 <c>VelocaDV/Ser_ROProductService.cs</c>.
/// </summary>
public class SerRoProductService : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string RONoSys { get; set; } = "";                 // Ser_ROProductService.cs:11
    public int IdxPrdService { get; set; }                    // Ser_ROProductService.cs:12
    public string? NetworkID { get; set; }                    // Ser_ROProductService.cs:13
    public string? SrcOrgID { get; set; }                     // Ser_ROProductService.cs:14 (OrgID -> SrcOrgID)
    public string ProductCodeService { get; set; } = "";      // Ser_ROProductService.cs:15
    public string? ProductCodeUserService { get; set; }       // Ser_ROProductService.cs:16
    public string ProductNameService { get; set; } = "";      // Ser_ROProductService.cs:17
    public string? UnitCode { get; set; }                     // Ser_ROProductService.cs:18
    public string? RepairType { get; set; }                   // Ser_ROProductService.cs:19
    public string? ObjectType { get; set; }                   // Ser_ROProductService.cs:20
    public decimal Qty { get; set; } = 1m;                    // Ser_ROProductService.cs:21
    public string? Remark { get; set; }                       // Ser_ROProductService.cs:22
    public string? motp_ObjectTypeName { get; set; }          // Ser_ROProductService.cs:23
    public string? sropst_GroupRepairType { get; set; }       // Ser_ROProductService.cs:24
    public string? GroupRepairType { get; set; }              // Ser_ROProductService.cs:25
    public string? GroupRepairTypeName { get; set; }          // Ser_ROProductService.cs:26
}
