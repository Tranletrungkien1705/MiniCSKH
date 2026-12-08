using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 2: SpecType1/2, SpecImage/Files, Mst_ProductGroup, Mst_Attribute, Prd_Attribute):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_SpecType1, TblMst_SpecType2, TblMst_SpecImage, TblMst_SpecFiles, TblMst_ProductGroup, TblMst_Attribute, TblPrd_Attribute)
//   - 12.Dev.Common/idn.SkyCS.Constants/ProductCustomerCenter/Error.idN.OS.PrdCenter.Cloud.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVAN.VN.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.OS.PrdCenter.Cloud.cs &amp; Error.idN.TVAN.VN.Cloud.cs.</summary>
public static class PrdSpecMediaCatalogErr
{
    public const string OS_PrdCenter_Mst_SpecType1_Get = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Get";
    public const string OS_PrdCenter_Mst_SpecType1_Create = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Create";
    public const string OS_PrdCenter_Mst_SpecType1_Update = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Update";
    public const string OS_PrdCenter_Mst_SpecType1_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Delete";

    public const string OS_PrdCenter_Mst_SpecType2_Get = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType2_Get";
    public const string OS_PrdCenter_Mst_SpecType2_Create = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType2_Create";
    public const string OS_PrdCenter_Mst_SpecType2_Update = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType2_Update";
    public const string OS_PrdCenter_Mst_SpecType2_Delete = "ErridnSkyCS.OS_PrdCenter_Mst_SpecType2_Delete";

    public const string OS_PrdCenter_Mst_Spec_Get = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Get";
    public const string OS_PrdCenter_Mst_Spec_Add = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Add";
    public const string OS_PrdCenter_Mst_Spec_Upd = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Upd";
    public const string OS_PrdCenter_Mst_Spec_Del = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Del";
    public const string Mst_Spec_Add_Input_Mst_SpecImageTblNotFound = "ErrProductCenter.Mst_Spec_Add_Input_Mst_SpecImageTblNotFound";
    public const string Mst_Spec_Add_Input_Mst_SpecFilesTblNotFound = "ErrProductCenter.Mst_Spec_Add_Input_Mst_SpecFilesTblNotFound";
}

/// <summary>Phân loại Spec cấp 1. Port 1:1 <c>TblMst_SpecType1</c>.</summary>
public class MstSpecType1 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // TblMst_SpecType1.OrgID -> SrcOrgID
    public string SpecType1 { get; set; } = "";               // TblMst_SpecType1.SpecType1 — Mã phân loại 1
    public string? NetworkID { get; set; }                    // TblMst_SpecType1.NetworkID
    public string SpecType1Name { get; set; } = "";           // TblMst_SpecType1.SpecType1Name — Tên phân loại 1
    public string? Remark { get; set; }                       // TblMst_SpecType1.Remark
    public string FlagActive { get; set; } = "1";             // TblMst_SpecType1.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_SpecType1.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_SpecType1.LogLUBy
}

/// <summary>Phân loại Spec cấp 2. Port 1:1 <c>TblMst_SpecType2</c>.</summary>
public class MstSpecType2 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // TblMst_SpecType2.OrgID -> SrcOrgID
    public string SpecType2 { get; set; } = "";               // TblMst_SpecType2.SpecType2 — Mã phân loại 2
    public string? NetworkID { get; set; }                    // TblMst_SpecType2.NetworkID
    public string SpecType2Name { get; set; } = "";           // TblMst_SpecType2.SpecType2Name — Tên phân loại 2
    public string? Remark { get; set; }                       // TblMst_SpecType2.Remark
    public string FlagActive { get; set; } = "1";             // TblMst_SpecType2.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_SpecType2.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_SpecType2.LogLUBy
}

/// <summary>Ảnh sản phẩm / Spec. Port 1:1 <c>TblMst_SpecImage</c>.</summary>
public class MstSpecImage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoID { get; set; }                          // TblMst_SpecImage.AutoID
    public string? NetworkID { get; set; }                    // TblMst_SpecImage.NetworkID
    public string SpecCode { get; set; } = "";                // TblMst_SpecImage.SpecCode — Mã Spec
    public string? SpecImagePath { get; set; }                // TblMst_SpecImage.SpecImagePath
    public string SpecImageName { get; set; } = "";           // TblMst_SpecImage.SpecImageName
    public string? SpecImageDesc { get; set; }                // TblMst_SpecImage.SpecImageDesc
    public string FlagPrimaryImage { get; set; } = "0";       // TblMst_SpecImage.FlagPrimaryImage
    public string? LogLUDTimeUTC { get; set; }                // TblMst_SpecImage.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_SpecImage.LogLUBy
}

/// <summary>Tệp tài liệu sản phẩm / Spec. Port 1:1 <c>TblMst_SpecFiles</c>.</summary>
public class MstSpecFile : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoID { get; set; }                          // TblMst_SpecFiles.AutoID
    public string? NetworkID { get; set; }                    // TblMst_SpecFiles.NetworkID
    public string SpecCode { get; set; } = "";                // TblMst_SpecFiles.SpecCode — Mã Spec
    public string? SpecFilePath { get; set; }                 // TblMst_SpecFiles.SpecFilePath
    public string SpecFileName { get; set; } = "";            // TblMst_SpecFiles.SpecFileName
    public string? SpecFileDesc { get; set; }                 // TblMst_SpecFiles.SpecFileDesc
    public string? LogLUDTimeUTC { get; set; }                // TblMst_SpecFiles.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_SpecFiles.LogLUBy
}

/// <summary>Nhóm sản phẩm phân cấp. Port 1:1 <c>TblMst_ProductGroup</c>.</summary>
public class MstProductGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // TblMst_ProductGroup.OrgID -> SrcOrgID
    public string ProductGrpCode { get; set; } = "";          // TblMst_ProductGroup.ProductGrpCode — Mã nhóm SP
    public string? NetworkID { get; set; }                    // TblMst_ProductGroup.NetworkID
    public string? ProductGrpCodeParent { get; set; }         // TblMst_ProductGroup.ProductGrpCodeParent
    public string? ProductGrpBUCode { get; set; }             // TblMst_ProductGroup.ProductGrpBUCode
    public string? ProductGrpBUPattern { get; set; }          // TblMst_ProductGroup.ProductGrpBUPattern
    public string ProductGrpName { get; set; } = "";          // TblMst_ProductGroup.ProductGrpName — Tên nhóm SP
    public int ProductGrpLevel { get; set; } = 1;             // TblMst_ProductGroup.ProductGrpLevel — Cấp nhóm
    public string FlagActive { get; set; } = "1";             // TblMst_ProductGroup.FlagActive
}

/// <summary>Danh mục thuộc tính sản phẩm. Port 1:1 <c>TblMst_Attribute</c>.</summary>
public class MstAttribute : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? NetworkID { get; set; }                    // TblMst_Attribute.NetworkID
    public string AttributeCode { get; set; } = "";           // TblMst_Attribute.AttributeCode — Mã thuộc tính
    public string AttributeName { get; set; } = "";           // TblMst_Attribute.AttributeName — Tên thuộc tính
    public string FlagActive { get; set; } = "1";             // TblMst_Attribute.FlagActive
    public string? DataType { get; set; } // Kiểu dữ liệu
    public string? UnitOfMeasure { get; set; } // Đơn vị đo
    public bool IsVariantAxis { get; set; } = false; // Trục phân loại biến thể
    public bool IsWarrantyRelevant { get; set; } = false; // Ảnh hưởng bảo hành
    public string? Description { get; set; } // Mô tả thuộc tính
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Giá trị thuộc tính gắn với sản phẩm. Port 1:1 <c>TblPrd_Attribute</c>.</summary>
public class PrdAttribute : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ProductCode { get; set; } = "";             // Mã sản phẩm / SpecCode liên kết
    public string AttributeCode { get; set; } = "";           // TblPrd_Attribute.AttributeCode
    public string AttributeValue { get; set; } = "";          // TblPrd_Attribute.AttributeValue
    public string? ProductName { get; set; } // Tên sản phẩm / Gói dịch vụ
    public string? AttributeName { get; set; } // Tên thuộc tính
    public string? UnitOfMeasure { get; set; } // Đơn vị
    public int OrderIdx { get; set; } = 1; // Thứ tự hiển thị
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}
