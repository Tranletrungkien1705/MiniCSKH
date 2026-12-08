using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 8: Danh mục Tin tức & Chia sẻ):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Mst_BulletinType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_CateShareType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_AudioAnalysisTypeSearch.cs + ModelsUI/Mst_AudioAnalysisTypeSearch.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_ParamPrivate.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.BE.1.cs (AudioAnalysisType)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.OmniChannel.cs, Error.idN.SkyCS.Master.cs, Error.idN.SkyCS.Report.AudioAnalysis.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số AudioAnalysisType port 1:1 Const.Main.BE.1.cs:9-14.</summary>
public static class AudioAnalysisTypeConst
{
    public const string SpeechToText = "SPEECHTOTEXT";
    public const string AudioToSoundValue = "AUDIOTOSOUNDVALUE";
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.*.</summary>
public static class BulletinShareParamErr
{
    public const string Mst_BulletinType_CheckDB_BulletinTypeNotFound = "ErridnSkyCS.Mst_BulletinType_CheckDB_BulletinTypeNotFound";
    public const string Mst_BulletinType_CheckDB_BulletinTypeExist = "ErridnSkyCS.Mst_BulletinType_CheckDB_BulletinTypeExist";
    public const string Mst_BulletinType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_BulletinType_CheckDB_FlagActiveNotMatched";
    public const string Mst_BulletinType_Get = "ErridnSkyCS.Mst_BulletinType_Get";

    public const string Mst_CateShareType_Get = "ErridnSkyCS.Mst_CateShareType_Get";
    public const string Mst_CateShareType_CheckDB_CateShareTypeNotFound = "ErridnSkyCS.Mst_CateShareType_CheckDB_CateShareTypeNotFound";
    public const string Mst_CateShareType_CheckDB_CateShareTypeExist = "ErridnSkyCS.Mst_CateShareType_CheckDB_CateShareTypeExist";
    public const string Mst_CateShareType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_CateShareType_CheckDB_FlagActiveNotMatched";

    public const string Mst_ParamPrivate_CheckDB_ParamCodeNotFound = "ErridnSkyCS.Mst_ParamPrivate_CheckDB_ParamCodeNotFound";
    public const string Mst_ParamPrivate_CheckDB_ParamCodeExist = "ErridnSkyCS.Mst_ParamPrivate_CheckDB_ParamCodeExist";

    public const string Rpt_CallAnalysis_BySoundValue = "ErridnSkyCS.Rpt_CallAnalysis_BySoundValue";
    public const string Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound = "ErridnSkyCS.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound";
}

/// <summary>
/// Danh mục Loại bản tin (Bulletin). Port 1:1 <c>Mst_BulletinType.cs</c>.
/// </summary>
public class MstBulletinType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BulletinType { get; set; } = "";            // Mst_BulletinType.cs:11
    public string BulletinTypeName { get; set; } = "";        // Mst_BulletinType.cs:12
    public string FlagActive { get; set; } = "1";             // Mst_BulletinType.cs:13
    public string? LogLUDTimeUTC { get; set; }                // Mst_BulletinType.cs:14
    public string? LogLUBy { get; set; }                      // Mst_BulletinType.cs:15
    public string? PriorityLevel { get; set; } // Mức ưu tiên bản tin
    public string? TargetAudience { get; set; } // Đối tượng nhận tin
    public bool RequireAck { get; set; } = false; // Yêu cầu xác nhận đã đọc
    public int RetentionDays { get; set; } = 90; // Số ngày lưu bản tin
    public string? Description { get; set; } // Mô tả loại bản tin

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Danh mục Kiểu chia sẻ chuyên mục tri thức. Port 1:1 <c>Mst_CateShareType.cs</c>.
/// </summary>
public class MstCateShareType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CateShareType { get; set; } = "";           // Mst_CateShareType.cs:11
    public string CateShareTypeName { get; set; } = "";       // Mst_CateShareType.cs:12
    public string? Remark { get; set; }                       // Mst_CateShareType.cs:13
    public string FlagActive { get; set; } = "1";             // Mst_CateShareType.cs:14
    public int OrderIdx { get; set; }                         // Mst_CateShareType.cs:15

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Cấu hình tra cứu loại phân tích âm thanh cuộc gọi. Port 1:1 <c>Mst_AudioAnalysisTypeSearch.cs</c>.
/// </summary>
public class MstAudioAnalysisTypeSearch : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string AudioAnalysisType { get; set; } = AudioAnalysisTypeConst.SpeechToText; // ModelsUI/Mst_AudioAnalysisTypeSearch.cs:11
    public string? ListAudioAnalysisType { get; set; }        // ModelsUI/Mst_AudioAnalysisTypeSearch.cs:12
    public string? NetworkID { get; set; }                    // Cm_Search.cs:11
    public string? SrcOrgID { get; set; }                     // Cm_Search.cs:12 (OrgID -> SrcOrgID)
    public string? MST { get; set; }                          // Cm_Search.cs:13
    public string? KeyWord { get; set; }                      // Cm_Search.cs:14
    public string FlagActive { get; set; } = "1";             // Cm_Search.cs:15
    public string? FromDate { get; set; }                     // Cm_Search.cs:16
    public string? ToDate { get; set; }                       // Cm_Search.cs:17
    public int Ft_PageIndex { get; set; }                     // Cm_Search.cs:18
    public int Ft_PageSize { get; set; } = 20;                // Cm_Search.cs:19
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Tham số cấu hình riêng theo Network. Port 1:1 <c>Mst_ParamPrivate.cs</c>.
/// </summary>
public class MstParamPrivate : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ParamCode { get; set; } = "";               // Mst_ParamPrivate.cs:11
    public string? NetworkID { get; set; }                    // Mst_ParamPrivate.cs:13
    public string? ParamValue { get; set; }                   // Mst_ParamPrivate.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_ParamPrivate.cs:17
    public string? LogLUBy { get; set; }                      // Mst_ParamPrivate.cs:19
    public string? ParamGroup { get; set; } // Nhóm tham số
    public string? DataType { get; set; } // Kiểu dữ liệu
    public string? DefaultValue { get; set; } // Giá trị mặc định
    public bool IsSecret { get; set; } = false; // Tham số bảo mật
    public string? Description { get; set; } // Giải thích công dụng
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}
