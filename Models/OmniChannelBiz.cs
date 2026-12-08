using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 2: OmniChannel Biz & Channels & Submission Params):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Map_BizCol_CustomerCol.cs
//   - 12.Dev.Common/idn.SkyCS.Common/ModelsUI/Mst_BizColumnSearch.cs, Mst_SourceDataSearch.cs, Mst_ParamSubmissFormTypeSearch.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.OmniChannel.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.OmniChannel.cs.</summary>
public static class OmniChannelBizErr
{
    public const string Mst_BizType_CheckDB_BizTypeNotFound = "ErridnSkyCS.Mst_BizType_CheckDB_BizTypeNotFound";
    public const string Mst_BizType_CheckDB_BizTypeExist = "ErridnSkyCS.Mst_BizType_CheckDB_BizTypeExist";
    public const string Mst_BizType_Get = "ErridnSkyCS.Mst_BizType_Get";

    public const string Mst_BizColumn_CheckDB_BizColumnNotFound = "ErridnSkyCS.Mst_BizColumn_CheckDB_BizColumnNotFound";
    public const string Mst_BizColumn_CheckDB_BizColumnExist = "ErridnSkyCS.Mst_BizColumn_CheckDB_BizColumnExist";
    public const string Mst_BizColumn_Get = "ErridnSkyCS.Mst_BizColumn_Get";

    public const string Mst_ChannelEmailConfig_CheckDB_ChannelEmailConfigNotFound = "ErridnSkyCS.Mst_ChannelEmailConfig_CheckDB_ChannelEmailConfigNotFound";
    public const string Mst_ChannelEmailConfig_Save_InvalidInput = "ErridnSkyCS.Mst_ChannelEmailConfig_Save_InvalidInput";

    public const string Mst_ChannelSMS_Get = "ErridQContract.Mst_ChannelSMS_Get";
    public const string Mst_Channel_Save_Mst_ChannelSMSNotFound = "ErridQContract.Mst_Channel_Save_Mst_ChannelSMSNotFound";

    public const string Mst_SourceData_CheckDB_SourceDataNotFound = "ErridnSkyCS.Mst_SourceData_CheckDB_SourceDataNotFound";
    public const string Mst_SourceData_CheckDB_SourceDataExist = "ErridnSkyCS.Mst_SourceData_CheckDB_SourceDataExist";
    public const string Mst_SourceData_Create_InvalidSourceDataCode = "ErridnSkyCS.Mst_SourceData_Create_InvalidSourceDataCode";
    public const string Mst_SourceData_Create_InvalidSourceDataName = "ErridnSkyCS.Mst_SourceData_Create_InvalidSourceDataName";

    public const string Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeNotFound = "ErridnSkyCS.Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeNotFound";
    public const string Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeExist = "ErridnSkyCS.Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeExist";
    public const string Mst_ParamSubmissFormType_Create_InvalidParamSubmissFormTypeCode = "ErridnSkyCS.Mst_ParamSubmissFormType_Create_InvalidParamSubmissFormTypeCode";
    public const string Mst_ParamSubmissFormType_Create_InvalidParamSubmissFormTypeName = "ErridnSkyCS.Mst_ParamSubmissFormType_Create_InvalidParamSubmissFormTypeName";

    public const string Mst_ParamSubmissForm_CheckDB_ParamSubmissFormNotFound = "ErridnSkyCS.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormNotFound";
    public const string Mst_ParamSubmissForm_CheckDB_ParamSubmissFormExist = "ErridnSkyCS.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormExist";
    public const string Mst_ParamSubmissForm_Save_InvalidParamSubmissFormCode = "ErridnSkyCS.Mst_ParamSubmissForm_Save_InvalidParamSubmissFormCode";
    public const string Mst_ParamSubmissForm_Save_InvalidParamSubmissFormName = "ErridnSkyCS.Mst_ParamSubmissForm_Save_InvalidParamSubmissFormName";
}

/// <summary>Loại nghiệp vụ OmniChannel. Port 1:1 <c>Mst_BizType</c>.</summary>
public class MstBizType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BizType { get; set; } = "";                 // Mã loại nghiệp vụ (ETICKET/CAMPAIGN/CUSTOMER)
    public string BizTypeName { get; set; } = "";             // Tên loại nghiệp vụ
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt ("1"/"0")
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
    public string? ModuleScope { get; set; } // Phân hệ áp dụng
    public string? DefaultWorkflowCode { get; set; } // Quy trình mặc định
    public bool SlaEnabled { get; set; } = true; // Áp dụng SLA
    public int SortOrder { get; set; } = 1; // Thứ tự hiển thị
    public string? Description { get; set; } // Mô tả nghiệp vụ

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Cột nghiệp vụ OmniChannel. Port 1:1 <c>Mst_BizColumn</c> &amp; <c>Mst_BizColumnSearch.cs</c>.</summary>
public class MstBizColumn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BizType { get; set; } = "";                 // Loại nghiệp vụ (PK nhóm)
    public string BizCol { get; set; } = "";                  // Mã cột nghiệp vụ
    public string? BizColType { get; set; }                   // Kiểu cột (TEXT/NUMBER/DATE)
    public string BizColName { get; set; } = "";              // Tên hiển thị cột nghiệp vụ
    public string? CountryCode { get; set; } = "VN";          // Mã quốc gia
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Cấu hình Email gửi/nhận kênh OmniChannel. Port 1:1 <c>Mst_ChannelEmailConfig</c>.</summary>
public class MstChannelEmailConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                    // Mã Network
    public string MailFrom { get; set; } = "";                // Địa chỉ Email gửi
    public string MailTo { get; set; } = "";                  // Địa chỉ Email nhận
    public string FlagIsDelete { get; set; } = "0";           // Cờ xóa ("1"/"0")
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Cấu hình Kênh SMS BrandName. Port 1:1 <c>Mst_ChannelSMS</c>.</summary>
public class MstChannelSms : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ChannelSMSCode { get; set; } = "";          // Mã cấu hình kênh SMS
    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                    // Mã Network
    public string BrandName { get; set; } = "";               // BrandName SMS
    public string? Provider { get; set; }                     // Nhà cung cấp SMS (VIETTEL/VNPT/FPT)
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Nguồn dữ liệu đổ tham số biểu mẫu. Port 1:1 <c>Mst_SourceData</c> &amp; <c>Mst_SourceDataSearch.cs</c>.</summary>
public class MstSourceData : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SourceDataType { get; set; } = "";          // Loại nguồn dữ liệu
    public string SourceDataCode { get; set; } = "";          // Mã nguồn dữ liệu
    public string SourceDataName { get; set; } = "";          // Tên nguồn dữ liệu
    public string? CountryCode { get; set; } = "VN";          // Mã quốc gia
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}

/// <summary>Loại tham số biểu mẫu thông báo. Port 1:1 <c>Mst_ParamSubmissFormType</c> &amp; <c>Mst_ParamSubmissFormTypeSearch.cs</c>.</summary>
public class MstParamSubmissFormType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ParamSFType { get; set; } = "";             // Mã loại tham số biểu mẫu
    public string ParamSFTypeName { get; set; } = "";         // Tên loại tham số biểu mẫu
    public string? CountryCode { get; set; } = "VN";          // Mã quốc gia
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
    public string? ChannelScope { get; set; } // Kênh biểu mẫu áp dụng
    public bool SupportDynamicToken { get; set; } = true; // Hỗ trợ biến {{...}}
    public int MaxVariables { get; set; } = 10; // Số biến tối đa
    public string? Description { get; set; } // Mô tả nhóm tham số
}

/// <summary>Tham số biểu mẫu thông báo hệ thống. Port 1:1 <c>Mst_ParamSubmissForm</c>.</summary>
public class MstParamSubmissForm : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ParamSFCode { get; set; } = "";             // Mã tham số biểu mẫu
    public string ParamSFType { get; set; } = "";             // Loại tham số
    public string ParamSFName { get; set; } = "";             // Tên tham số
    public string? ParamSFValue { get; set; }                 // Giá trị / Placeholder mẫu
    public string? SourceDataType { get; set; }               // Nguồn dữ liệu liên kết
    public string? CountryCode { get; set; } = "VN";          // Mã quốc gia
    public string FlagActive { get; set; } = "1";             // Cờ kích hoạt
    public string? LogLUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối
    public string? LogLUBy { get; set; }                      // Người cập nhật cuối
}
