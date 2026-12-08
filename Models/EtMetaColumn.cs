using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 3: ET_DynamicColumns / ET_MetaColumnDataType / ET_MetaColumnOperatorType / ET_OptionValue):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_DynamicColumns.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_MetaColumnDataType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_MetaColumnOperatorType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_OptionValue.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (ET_MetaColumn*, ET_MetaColumnDataType*, ET_MetaColumnOperatorType*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (ET_MetaColumn*).</summary>
public static class EtMetaColumnErr
{
    public const string ET_MetaColumn_CheckDB_MetaColumnNotFound = "ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnNotFound";
    public const string ET_MetaColumn_Save = "ErridnSkyCS.ET_MetaColumn_Save";
    public const string ET_MetaColumn_Save_Input_MetaColumnTblNotFound = "ErridnSkyCS.ET_MetaColumn_Save_Input_MetaColumnTblNotFound";

    public const string ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeNotFound = "ErridnSkyCS.ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeNotFound";
    public const string ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeExist = "ErridnSkyCS.ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeExist";
    public const string ET_MetaColumnDataType_Get = "ErridnSkyCS.ET_MetaColumnDataType_Get";
    public const string ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeCode = "ErridnSkyCS.ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeCode";
    public const string ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeName = "ErridnSkyCS.ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeName";
    public const string ET_MetaColumnDataType_Update_InvalidMetaColumnDataTypeName = "ErridnSkyCS.ET_MetaColumnDataType_Update_InvalidMetaColumnDataTypeName";
    public const string ET_MetaColumnDataType_Delete = "ErridnSkyCS.ET_MetaColumnDataType_Delete";

    public const string ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeNotFound = "ErridnSkyCS.ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeNotFound";
    public const string ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeExist = "ErridnSkyCS.ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeExist";
    public const string ET_MetaColumnOperatorType_Get = "ErridnSkyCS.ET_MetaColumnOperatorType_Get";
    public const string ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeCode = "ErridnSkyCS.ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeCode";
    public const string ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeName = "ErridnSkyCS.ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeName";
    public const string ET_MetaColumnOperatorType_Update_InvalidMetaColumnOperatorTypeName = "ErridnSkyCS.ET_MetaColumnOperatorType_Update_InvalidMetaColumnOperatorTypeName";
    public const string ET_MetaColumnOperatorType_Delete = "ErridnSkyCS.ET_MetaColumnOperatorType_Delete";
}

/// <summary>
/// Giá trị cột động eTicket. Port 1:1 <c>ET_DynamicColumns.cs</c>.
/// </summary>
public class EtDynamicColumn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Mã eTicket sở hữu giá trị cột động
    public string TicketColCfgCodeSys { get; set; } = "";     // ET_DynamicColumns.cs:11 — Mã cấu hình cột
    public string? ColValue { get; set; }                     // ET_DynamicColumns.cs:12 — Giá trị cột động
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? ColCode { get; set; } // Mã cột động
    public string? ColCaption { get; set; } // Tên trường dữ liệu
    public string? ColDataType { get; set; } // Kiểu dữ liệu
    public string? CustomerName { get; set; } // Khách hàng trên phiếu
    public string? TicketStatus { get; set; } // Trạng thái eTicket
}

/// <summary>
/// Danh mục kiểu dữ liệu cột động eTicket. Port 1:1 <c>ET_MetaColumnDataType.cs</c>.
/// </summary>
public class EtMetaColumnDataType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ColDataType { get; set; } = "";             // ET_MetaColumnDataType.cs:11 — TEXT/INT/DATE/SELECTONE...
    public string? NetworkID { get; set; }                    // ET_MetaColumnDataType.cs:12
    public string ColDataTypeDesc { get; set; } = "";         // ET_MetaColumnDataType.cs:13 — Mô tả kiểu dữ liệu
    public string? SqlDataType { get; set; }                  // ET_MetaColumnDataType.cs:14 — Kiểu SQL tương ứng
    public string FlagActive { get; set; } = "1";             // ET_MetaColumnDataType.cs:15
    public string? LogLUDTimeUTC { get; set; }                // ET_MetaColumnDataType.cs:16
    public string? LogLUBy { get; set; }                      // ET_MetaColumnDataType.cs:17
    public string? DisplayFormat { get; set; } // Định dạng hiển thị
    public int MaxLength { get; set; } = 255; // Độ dài tối đa
    public bool SupportsFilter { get; set; } = true; // Hỗ trợ lọc tìm kiếm
    public string? SampleValue { get; set; } // Giá trị mẫu

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Danh mục toán tử lọc cột động eTicket. Port 1:1 <c>ET_MetaColumnOperatorType.cs</c>.
/// </summary>
public class EtMetaColumnOperatorType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ColOperatorType { get; set; } = "";         // ET_MetaColumnOperatorType.cs:11 — EQUAL/LIKE/RANGE
    public string? NetworkID { get; set; }                    // ET_MetaColumnOperatorType.cs:12
    public string ColOperatorTypeDesc { get; set; } = "";     // ET_MetaColumnOperatorType.cs:13
    public string? SqlOperatorType { get; set; }              // ET_MetaColumnOperatorType.cs:14 — = / LIKE / BETWEEN
    public string FlagActive { get; set; } = "1";             // ET_MetaColumnOperatorType.cs:15
    public string? LogLUDTimeUTC { get; set; }                // ET_MetaColumnOperatorType.cs:16
    public string? LogLUBy { get; set; }                      // ET_MetaColumnOperatorType.cs:17
    public string? Symbol { get; set; } // Ký hiệu toán tử
    public string? AppliesToTypes { get; set; } // Áp dụng cho kiểu
    public bool RequiresSecondValue { get; set; } = false; // Cần giá trị thứ hai
    public string? ExampleExpr { get; set; } // Ví dụ điều kiện

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Giá trị lựa chọn cho cột động dạng danh sách (SELECTONE/SELECTMULTIPLE). Port 1:1 <c>ET_OptionValue.cs</c>.
/// </summary>
public class EtOptionValue : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketColCfgCodeSys { get; set; } = "";     // Mã cột động liên kết
    public string Key { get; set; } = "";                     // ET_OptionValue.cs:11 — Khóa lựa chọn
    public string Value { get; set; } = "";                   // ET_OptionValue.cs:12 — Nhãn hiển thị
    public int OrderIdx { get; set; }                         // ET_OptionValue.cs:13 — Thứ tự hiển thị
    public string? ColCode { get; set; } // Mã cột danh mục
    public string? ColorHex { get; set; } // Mã màu hiển thị
    public bool IsDefault { get; set; } = false; // Giá trị mặc định
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? LogLUDTimeUTC { get; set; } // Ngày cập nhật
    public string? LogLUBy { get; set; } // Người cập nhật
}
