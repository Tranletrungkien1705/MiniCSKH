using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 4: Cấu hình Call Org & Cải thiện chất lượng/Phân tích âm thanh):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/iGoss/OrgCall.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/SvImp_SvImprv.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/SvImp_SvImprvCallTalkTime.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/SvImp_SvImprvHonorific.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/SvImp_AudioAnalysisDtl.cs (+ Call_Call base)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Report.AudioAnalysis.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Report.AudioAnalysis.cs / Error.idN.SkyCS.Master.cs.</summary>
public static class SoundImproveErr
{
    public const string Rpt_CallAnalysis_BySoundValue = "ErridnSkyCS.Rpt_CallAnalysis_BySoundValue";
    public const string Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound = "ErridnSkyCS.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound";
    public const string Call_Call_UpdateTag_InvalidCallID = "ErridnSkyCS.Call_Call_UpdateTag_InvalidCallID";
    public const string Sys_User_Update_InvalidInput = "ErridnSkyCS.Sys_User_Update_InvalidInput";
}

/// <summary>
/// Cấu hình Tổng đài Tổ chức (iGoss). Port 1:1 <c>iGoss/OrgCall.cs</c>.
/// </summary>
public class OrgCallConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long SrcOrgCallId { get; set; }                    // OrgCall.cs:11 (Id -> SrcOrgCallId)
    public string Name { get; set; } = "";                    // OrgCall.cs:12 — Tên đơn vị/network tổng đài
    public bool IsNetwork { get; set; }                       // OrgCall.cs:13 — Có phải cấp Network không
    public string? SipServerHost { get; set; } // Máy chủ SIP/WebRTC
    public string? HotlineOut { get; set; } // Số gọi ra mặc định
    public bool AutoRecord { get; set; } = true; // Tự động ghi âm 100%
    public bool AutoPopupTicket { get; set; } = true; // Tự bật Screen-pop Ticket
    public int MaxWaitSeconds { get; set; } = 45; // Thời gian chờ tối đa (s)
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>
/// Bộ tiêu chí Cải thiện chất lượng cuộc gọi (Service Improvement). Port 1:1 <c>SvImp_SvImprv.cs</c>.
/// </summary>
public class SvImpSvImprv : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SvImprvCodeSys { get; set; } = "";          // SvImp_SvImprv.cs:11 — Mã hệ thống
    public string? NetworkID { get; set; }                    // SvImp_SvImprv.cs:12
    public string? SrcOrgID { get; set; }                     // SvImp_SvImprv.cs:13 (OrgID -> SrcOrgID)
    public string SvImprvCode { get; set; } = "";             // SvImp_SvImprv.cs:14 — Mã bộ tiêu chí
    public string? SvImprvItType { get; set; }                // SvImp_SvImprv.cs:15 — Loại tiêu chí
    public string SvImprvName { get; set; } = "";             // SvImp_SvImprv.cs:16 — Tên bộ tiêu chí
    public string? CreateDTimeUTC { get; set; }               // SvImp_SvImprv.cs:17
    public string? CreateBy { get; set; }                     // SvImp_SvImprv.cs:18
    public string? LUDTimeUTC { get; set; }                   // SvImp_SvImprv.cs:19
    public string? LUBy { get; set; }                         // SvImp_SvImprv.cs:20
    public string? DtimeUsed { get; set; }                    // SvImp_SvImprv.cs:21
    public string FlagActive { get; set; } = "1";             // SvImp_SvImprv.cs:22
    public string? Remark { get; set; }                       // SvImp_SvImprv.cs:23
    public string? LogLUDTimeUTC { get; set; }                // SvImp_SvImprv.cs:24
    public string? LogLUBy { get; set; }                      // SvImp_SvImprv.cs:25
    public string? msiitp_SvImprvItType { get; set; }         // SvImp_SvImprv.cs:27
    public string? msiitp_SvImprvItTypeName { get; set; }     // SvImp_SvImprv.cs:29
}

/// <summary>
/// Tiêu chí Thời lượng đàm thoại (Service Improvement). Port 1:1 <c>SvImp_SvImprvCallTalkTime.cs</c>.
/// </summary>
public class SvImpSvImprvCallTalkTime : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SvImprvCodeSys { get; set; } = "";          // SvImp_SvImprvCallTalkTime.cs:11
    public string SvImprvItCode { get; set; } = "";           // SvImp_SvImprvCallTalkTime.cs:12
    public string? NetworkID { get; set; }                    // SvImp_SvImprvCallTalkTime.cs:13
    public int TalkTimeMinValue { get; set; }                 // SvImp_SvImprvCallTalkTime.cs:14 (giây)
    public int TalkTimeMaxValue { get; set; }                 // SvImp_SvImprvCallTalkTime.cs:15 (giây)
    public string FlagActive { get; set; } = "1";             // SvImp_SvImprvCallTalkTime.cs:16
    public string? LogLUDTimeUTC { get; set; }                // SvImp_SvImprvCallTalkTime.cs:17
    public string? LogLUBy { get; set; }                      // SvImp_SvImprvCallTalkTime.cs:18
    public string? TalkTimeMinValueToTime { get; set; }       // SvImp_SvImprvCallTalkTime.cs:20
    public string? TalkTimeMaxValueToTime { get; set; }       // SvImp_SvImprvCallTalkTime.cs:21
    public string? msii_SvImprvItCode { get; set; }           // SvImp_SvImprvCallTalkTime.cs:23
    public string? msii_SvImprvItName { get; set; }           // SvImp_SvImprvCallTalkTime.cs:24
    public string? msii_SvImprvItDesc { get; set; }           // SvImp_SvImprvCallTalkTime.cs:25
}

/// <summary>
/// Tiêu chí Từ khóa xưng hô / từ ngữ chuẩn (Honorific). Port 1:1 <c>SvImp_SvImprvHonorific.cs</c>.
/// </summary>
public class SvImpSvImprvHonorific : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SvImprvCodeSys { get; set; } = "";          // SvImp_SvImprvHonorific.cs:11
    public int Idx { get; set; }                              // SvImp_SvImprvHonorific.cs:12
    public string? NetworkID { get; set; }                    // SvImp_SvImprvHonorific.cs:13
    public string WordDesc { get; set; } = "";                // SvImp_SvImprvHonorific.cs:14 — Cụm từ xưng hô
    public int QtyStd { get; set; }                           // SvImp_SvImprvHonorific.cs:15 — Số lần chuẩn
    public string FlagIsRequire { get; set; } = "1";          // SvImp_SvImprvHonorific.cs:16 — Bắt buộc
    public string FlagActive { get; set; } = "1";             // SvImp_SvImprvHonorific.cs:17
    public string? LogLUDTimeUTC { get; set; }                // SvImp_SvImprvHonorific.cs:18
    public string? LogLUBy { get; set; }                      // SvImp_SvImprvHonorific.cs:19
}

/// <summary>
/// Chi tiết phân tích âm thanh cuộc gọi (kế thừa các cột Call_Call). Port 1:1 <c>SvImp_AudioAnalysisDtl.cs</c>.
/// </summary>
public class SvImpAudioAnalysisDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string AudioAnalysisCodeSys { get; set; } = "";    // SvImp_AudioAnalysisDtl.cs:11
    public string CallId { get; set; } = "";                  // Call_Call.cs:11
    public string? NetworkID { get; set; }                    // Call_Call.cs:12
    public string? SrcOrgID { get; set; }                     // Call_Call.cs:13 (OrgID -> SrcOrgID)
    public string? CustomerCodeSys { get; set; }              // Call_Call.cs:14
    public string? CallType { get; set; }                     // Call_Call.cs:15
    public string? ExtId { get; set; }                        // Call_Call.cs:16
    public string? RemoteNumber { get; set; }                 // Call_Call.cs:22
    public string? CustomerName { get; set; }                 // Call_Call.cs:65
    public string? AudioId { get; set; }                      // Call_Call.cs:67
    public string? AudioName { get; set; }                    // Call_Call.cs:68
    public int TalkTime { get; set; }                         // Call_Call.cs:34
    public decimal TalkTimeToMinutes { get; set; }            // Call_Call.cs:71
    public string? AudioAnalysisStatus { get; set; }          // Call_Call.cs:72
    public string? ProcessDTimeUTC { get; set; }              // SvImp_AudioAnalysisDtl.cs:16
    public string? ProcessBy { get; set; }                    // SvImp_AudioAnalysisDtl.cs:17
    public string? AnalysisDTimeUTC { get; set; }             // SvImp_AudioAnalysisDtl.cs:18
    public string? AnalysisBy { get; set; }                   // SvImp_AudioAnalysisDtl.cs:19
    public string? AnalysisError { get; set; }                // SvImp_AudioAnalysisDtl.cs:20
    public string? AnalysisResult { get; set; }               // SvImp_AudioAnalysisDtl.cs:21
    public string? AnalysisResultClient { get; set; }         // SvImp_AudioAnalysisDtl.cs:22
    public string? AudioAnalysisStatusDtl { get; set; }       // SvImp_AudioAnalysisDtl.cs:23
    public string? LogLUDTimeUTC { get; set; }                // Call_Call.cs:51
    public string? LogLUBy { get; set; }                      // Call_Call.cs:52
}
