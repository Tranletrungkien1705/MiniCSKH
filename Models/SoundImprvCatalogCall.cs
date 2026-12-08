using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 7: Mst_SLAWorkDay, Mst_SvImprvItemType, Mst_SvImprvItem, iGoss/OrgCall):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_SLAWorkingDay.cs (Mst_SLAWorkDay)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/iGoss/OrgCall.cs
//   - 12.Dev.Common/05.Refs/Postman (MstSvImprvItemType/GetAllActive, MstSvImprvItem/GetAllActive)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs & Error.idN.SkyCS.Report.AudioAnalysis.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.idN.SkyCS.Report.AudioAnalysis.cs.</summary>
public static class SoundImprvCatalogCallErr
{
    public const string Mst_SLA_CheckDB_Mst_SLANotFound = "ErridnSkyCS.Mst_SLA_CheckDB_Mst_SLANotFound";
    public const string Mst_SLA_Get = "ErridnSkyCS.Mst_SLA_Get";
    public const string Rpt_CallAnalysis_BySoundValue = "ErridnSkyCS.Rpt_CallAnalysis_BySoundValue";
    public const string Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound = "ErridnSkyCS.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound";
    public const string CallCenterQueueGetById_InvalidInput = "ErridnSkyCS.CallCenterQueueGetById_InvalidInput";
}

/// <summary>Cấu hình giờ làm việc theo ngày trong tuần cho SLA. Port 1:1 <c>Mst_SLAWorkDay</c> (<c>Mst_SLAWorkingDay.cs</c>).</summary>
public class MstSlaWorkDay : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int WeekDay { get; set; } = 1;                     // Mst_SLAWorkDay.WeekDay (0=Sunday..6=Saturday)
    public int TotalWorkHours { get; set; } = 8;              // Mst_SLAWorkDay.TotalWorkHours
    public int WorkHoursMorning { get; set; } = 4;            // Mst_SLAWorkDay.WorkHoursMorning
    public int WorkHoursAfternoon { get; set; } = 4;          // Mst_SLAWorkDay.WorkHoursAfternoon
    public int MorningStart { get; set; } = 8;                // Mst_SLAWorkDay.MorningStart
    public int MorningEnd { get; set; } = 12;                 // Mst_SLAWorkDay.MorningEnd
    public int AfternoonStart { get; set; } = 13;             // Mst_SLAWorkDay.AfternoonStart
    public int AfternoonEnd { get; set; } = 17;               // Mst_SLAWorkDay.AfternoonEnd
}

/// <summary>Loại hạng mục cải thiện âm thanh cuộc gọi. Port 1:1 Postman <c>MstSvImprvItemType/GetAllActive</c>.</summary>
public class MstSvImprvItemType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SvImprvItemTypeCode { get; set; } = "";     // Mã loại tiêu chí âm thanh
    public string SvImprvItemTypeName { get; set; } = "";     // Tên loại tiêu chí âm thanh
    public string? NetworkID { get; set; }                    // Mã Network
    public string FlagActive { get; set; } = "1";             // Trạng thái hoạt động
    public decimal WeightPercent { get; set; } = 25; // Trọng số chấm điểm (%)
    public decimal MaxScore { get; set; } = 10; // Điểm tối đa nhóm
    public string? EvaluationScope { get; set; } // Phạm vi đánh giá
    public decimal AutoAlertThreshold { get; set; } = 6; // Ngưỡng cảnh báo QA
    public string? Description { get; set; } // Tiêu chuẩn QA giọng nói
}

/// <summary>Hạng mục cải thiện âm thanh cuộc gọi. Port 1:1 Postman <c>MstSvImprvItem/GetAllActive</c>.</summary>
public class MstSvImprvItem : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SvImprvItemCode { get; set; } = "";         // Mã tiêu chí
    public string SvImprvItemTypeCode { get; set; } = "";     // Mã loại tiêu chí
    public string SvImprvItemName { get; set; } = "";         // Tên tiêu chí
    public string? NetworkID { get; set; }                    // Mã Network
    public decimal Score { get; set; }                        // Điểm đánh giá tiêu chí
    public string FlagActive { get; set; } = "1";             // Trạng thái hoạt động
}

/// <summary>Đơn vị tổng đài iGoss Call Center. Port 1:1 <c>iGoss/OrgCall.cs</c>.</summary>
public class IGossOrgCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long SrcOrgCallId { get; set; }                    // iGoss/OrgCall.cs:11 (Id -> SrcOrgCallId)
    public string Name { get; set; } = "";                    // iGoss/OrgCall.cs:12 — Tên đơn vị tổng đài
    public bool IsNetwork { get; set; }                       // iGoss/OrgCall.cs:13 — Có phải cấp Network
    public string? SipDomain { get; set; } // Tên miền SIP PBX
    public string? TrunkCode { get; set; } // Mã đường truyền Trunk
    public string? HotlineNumber { get; set; } // Đầu số Hotline
    public int MaxConcurrentCalls { get; set; } = 30; // Số cuộc gọi đồng thời
    public int RecordingRetentionDays { get; set; } = 180; // Lưu ghi âm (ngày)
    public string? RegionCode { get; set; } // Khu vực tổng đài
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}
