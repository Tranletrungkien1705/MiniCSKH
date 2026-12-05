using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 6: Báo cáo Lịch sử Cuộc gọi, Tổng hợp Call & Chiến dịch Call):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_CallHistory.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_CallHistoryAgentDtl.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_CallSummary.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_CallAnalysis_ByContentHonorific.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_CallAnalysis_ByTime.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_CampaignAgent.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_Cpn_CampaignResultCall.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Rpt_Cpn_CampaignStatisticCall.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class CallCampaignReportErr
{
    public const string Rpt_CallHistory = "ErridnSkyCS.Rpt_CallHistory";
    public const string Rpt_CallHistory_InvalidFromDate = "ErridnSkyCS.Rpt_CallHistory_InvalidFromDate";
    public const string Rpt_CallHistory_InvalidToDate = "ErridnSkyCS.Rpt_CallHistory_InvalidToDate";
    public const string Rpt_CallHistory_InvalidOrgIDIP = "ErridnSkyCS.Rpt_CallHistory_InvalidOrgIDIP";
    public const string Rpt_CallHistoryAgent = "ErridnSkyCS.Rpt_CallHistoryAgent";
    public const string Rpt_CallSummary = "ErridnSkyCS.Rpt_CallSummary";
    public const string Cpn_Campaign_CheckDB_CampaignCodeNotFound = "ErridnSkyCS.Cpn_Campaign_CheckDB_CampaignCodeNotFound";
    public const string Cpn_Campaign_Get = "ErridnSkyCS.Cpn_Campaign_Get";
}

/// <summary>Báo cáo Lịch sử cuộc gọi. Port 1:1 <c>Rpt_CallHistory.cs</c>.</summary>
public class RptCallHistory : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcId { get; set; } = "";                   // Rpt_CallHistory.cs:11 (Id -> SrcId)
    public string? SrcOrgID { get; set; }                     // Rpt_CallHistory.cs:12 (OrgId -> SrcOrgID)
    public string? CallTypeCode { get; set; }                 // Rpt_CallHistory.cs:13
    public string? CallType { get; set; }                     // Rpt_CallHistory.cs:14
    public string? AgentUserId { get; set; }                  // Rpt_CallHistory.cs:15
    public string? RemoteNumber { get; set; }                 // Rpt_CallHistory.cs:16
    public string? CCNumber { get; set; }                     // Rpt_CallHistory.cs:17
    public string? Tag { get; set; }                          // Rpt_CallHistory.cs:18
    public string? Status { get; set; }                       // Rpt_CallHistory.cs:19
    public string? StartDTime { get; set; }                   // Rpt_CallHistory.cs:20
    public string? EndDTime { get; set; }                     // Rpt_CallHistory.cs:21
    public int WaitTime { get; set; }                         // Rpt_CallHistory.cs:22
    public int TalkTime { get; set; }                         // Rpt_CallHistory.cs:23
    public string? FirstAgent { get; set; }                   // Rpt_CallHistory.cs:24
    public string? LastAgent { get; set; }                    // Rpt_CallHistory.cs:25
    public int HoldTime { get; set; }                         // Rpt_CallHistory.cs:26
    public int TotalTime { get; set; }                        // Rpt_CallHistory.cs:27
    public string? RecFilePath { get; set; }                  // Rpt_CallHistory.cs:28
    public string? TicketID { get; set; }                     // Rpt_CallHistory.cs:29
    public string? CustomerName { get; set; }                 // Rpt_CallHistory.cs:30
    public string? FromAgentId { get; set; }                  // Rpt_CallHistory.cs:31
    public string? ToAgentId { get; set; }                    // Rpt_CallHistory.cs:32
    public string? acf_OrgID { get; set; }                    // Rpt_CallHistory.cs:33
    public string? acf_Alias { get; set; }                    // Rpt_CallHistory.cs:34
    public string? acf_Name { get; set; }                     // Rpt_CallHistory.cs:35
    public string? act_OrgId { get; set; }                    // Rpt_CallHistory.cs:36
    public string? act_Alias { get; set; }                    // Rpt_CallHistory.cs:37
    public string? act_Name { get; set; }                     // Rpt_CallHistory.cs:38
}

/// <summary>Báo cáo Chi tiết thời gian từng Agent trên cuộc gọi. Port 1:1 <c>Rpt_CallHistoryAgentDtl.cs</c>.</summary>
public class RptCallHistoryAgentDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallId { get; set; } = "";                  // Rpt_CallHistoryAgentDtl.cs:11
    public string? ExtId { get; set; }                        // Rpt_CallHistoryAgentDtl.cs:12
    public string? AgentId { get; set; }                      // Rpt_CallHistoryAgentDtl.cs:13
    public string? Number { get; set; }                       // Rpt_CallHistoryAgentDtl.cs:14
    public string? Name { get; set; }                         // Rpt_CallHistoryAgentDtl.cs:15
    public string? RingDTime { get; set; }                    // Rpt_CallHistoryAgentDtl.cs:16
    public string? EndDTime { get; set; }                     // Rpt_CallHistoryAgentDtl.cs:17
    public string? TalkDTime { get; set; }                    // Rpt_CallHistoryAgentDtl.cs:18
    public int RingTime { get; set; }                         // Rpt_CallHistoryAgentDtl.cs:19
    public int TalkTime { get; set; }                         // Rpt_CallHistoryAgentDtl.cs:20
    public int HoldTime { get; set; }                         // Rpt_CallHistoryAgentDtl.cs:21
}

/// <summary>Báo cáo Tổng hợp Cuộc gọi theo kỳ. Port 1:1 <c>Rpt_CallSummary.cs</c>.</summary>
public class RptCallSummary : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PeriodLabel { get; set; } = "";             // Nhãn kỳ báo cáo
    public long Total { get; set; }                           // Rpt_CallSummary.cs:11
    public long Incoming { get; set; }                        // Rpt_CallSummary.cs:12
    public long Incoming_Succeed { get; set; }                // Rpt_CallSummary.cs:13
    public long Incoming_Missed { get; set; }                 // Rpt_CallSummary.cs:14
    public long Outgoing { get; set; }                        // Rpt_CallSummary.cs:15
    public long Outgoing_Succeed { get; set; }                // Rpt_CallSummary.cs:16
    public long Outgoing_Missed { get; set; }                 // Rpt_CallSummary.cs:17
    public long Outgoing_Cancel { get; set; }                 // Rpt_CallSummary.cs:18
    public long Outgoing_Rejected { get; set; }               // Rpt_CallSummary.cs:19
    public long Outgoing_Others { get; set; }                 // Rpt_CallSummary.cs:20
    public long Incoming_Cancel { get; set; }                 // Rpt_CallSummary.cs:21
    public long Incoming_Rejected { get; set; }               // Rpt_CallSummary.cs:22
    public long Incoming_Busy { get; set; }                   // Rpt_CallSummary.cs:23
    public long Incoming_NoAnswer { get; set; }               // Rpt_CallSummary.cs:24
    public long Incoming_Unavail { get; set; }                // Rpt_CallSummary.cs:25
    public long Incoming_Others { get; set; }                 // Rpt_CallSummary.cs:26
    public long Total_Internal { get; set; }                  // Rpt_CallSummary.cs:27
    public int TalkTime { get; set; }                         // Rpt_CallSummary.cs:28
    public int TalkTime_Incomming { get; set; }               // Rpt_CallSummary.cs:29
    public int TalkTime_Outgoing { get; set; }                // Rpt_CallSummary.cs:30
    public decimal TalkTime_Average { get; set; }             // Rpt_CallSummary.cs:31
    public decimal HoldTime_Average { get; set; }             // Rpt_CallSummary.cs:32
    public decimal WaitTime_Average { get; set; }             // Rpt_CallSummary.cs:33
}

/// <summary>Báo cáo Phân tích âm thanh theo nội dung xưng hô. Port 1:1 <c>Rpt_CallAnalysis_ByContentHonorific.cs</c>.</summary>
public class RptCallAnalysisByContentHonorific : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string RptCallAnalysisCodeSys { get; set; } = "";  // Rpt_CallAnalysis_ByContentHonorific.cs:11
    public string UserCode { get; set; } = "";                // Rpt_CallAnalysis_ByContentHonorific.cs:12
    public string? ExtId { get; set; }                        // Rpt_CallAnalysis_ByContentHonorific.cs:13
    public string CallId { get; set; } = "";                  // Rpt_CallAnalysis_ByContentHonorific.cs:14
    public string? SvImprvCodeSys { get; set; }               // Rpt_CallAnalysis_ByContentHonorific.cs:15
    public int Idx { get; set; }                              // Rpt_CallAnalysis_ByContentHonorific.cs:16
    public string? NetworkID { get; set; }                    // Rpt_CallAnalysis_ByContentHonorific.cs:17
    public string? WordDesc { get; set; }                     // Rpt_CallAnalysis_ByContentHonorific.cs:18
    public int QtyMathCount { get; set; }                     // Rpt_CallAnalysis_ByContentHonorific.cs:19
    public int QtyStd { get; set; }                           // Rpt_CallAnalysis_ByContentHonorific.cs:20
    public string FlagIsRequire { get; set; } = "1";          // Rpt_CallAnalysis_ByContentHonorific.cs:21
    public string FlagActive { get; set; } = "1";             // Rpt_CallAnalysis_ByContentHonorific.cs:22
    public string FlagIsFail { get; set; } = "0";             // Rpt_CallAnalysis_ByContentHonorific.cs:23
    public string? LogLUDTimeUTC { get; set; }                // Rpt_CallAnalysis_ByContentHonorific.cs:24
    public string? LogLUBy { get; set; }                      // Rpt_CallAnalysis_ByContentHonorific.cs:25
}

/// <summary>Báo cáo Phân tích âm thanh theo thời lượng chờ. Port 1:1 <c>Rpt_CallAnalysis_ByTime.cs</c>.</summary>
public class RptCallAnalysisByTime : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string RptCallAnalysisCodeSys { get; set; } = "";  // Rpt_CallAnalysis_ByTime.cs:11
    public string UserCode { get; set; } = "";                // Rpt_CallAnalysis_ByTime.cs:12
    public string? ExtId { get; set; }                        // Rpt_CallAnalysis_ByTime.cs:13
    public string? NetworkID { get; set; }                    // Rpt_CallAnalysis_ByTime.cs:14
    public string? UserName { get; set; }                     // Rpt_CallAnalysis_ByTime.cs:15
    public int TimeMinValue { get; set; }                     // Rpt_CallAnalysis_ByTime.cs:16
    public int TimeMaxValue { get; set; }                     // Rpt_CallAnalysis_ByTime.cs:17
    public int TotalCall { get; set; }                        // Rpt_CallAnalysis_ByTime.cs:18
    public int TotalFail { get; set; }                        // Rpt_CallAnalysis_ByTime.cs:19
    public decimal FailPercent { get; set; }                  // Rpt_CallAnalysis_ByTime.cs:20
    public string? LogLUDTimeUTC { get; set; }                // Rpt_CallAnalysis_ByTime.cs:21
    public string? LogLUBy { get; set; }                      // Rpt_CallAnalysis_ByTime.cs:22
}

/// <summary>Báo cáo Agent tham gia Chiến dịch. Port 1:1 <c>Rpt_CampaignAgent.cs</c>.</summary>
public class RptCampaignAgent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";            // Rpt_CampaignAgent.cs:11
    public string? SrcOrgID { get; set; }                     // Rpt_CampaignAgent.cs:12 (OrgID -> SrcOrgID)
    public string? CampaignName { get; set; }                 // Rpt_CampaignAgent.cs:13
    public string? CampaignStatus { get; set; }               // Rpt_CampaignAgent.cs:14
    public string UserName { get; set; } = "";                // Rpt_CampaignAgent.cs:15
    public string? Extension { get; set; }                    // Rpt_CampaignAgent.cs:16
    public int QtyCustomer { get; set; }                      // Rpt_CampaignAgent.cs:17
    public int QtyCustomerSuccess { get; set; }               // Rpt_CampaignAgent.cs:18
}

/// <summary>Báo cáo Kết quả gọi Chiến dịch. Port 1:1 <c>Rpt_Cpn_CampaignResultCall.cs</c>.</summary>
public class RptCpnCampaignResultCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";            // Rpt_Cpn_CampaignResultCall.cs:11
    public string? SrcOrgID { get; set; }                     // Rpt_Cpn_CampaignResultCall.cs:12 (OrgID -> SrcOrgID)
    public string? CampaignName { get; set; }                 // Rpt_Cpn_CampaignResultCall.cs:13
    public string? CreateDTimeUTC { get; set; }               // Rpt_Cpn_CampaignResultCall.cs:14
    public string? CampaignStatus { get; set; }               // Rpt_Cpn_CampaignResultCall.cs:15
    public int QtySumCtm { get; set; }                        // Rpt_Cpn_CampaignResultCall.cs:16
    public int QtyCtmNew { get; set; }                        // Rpt_Cpn_CampaignResultCall.cs:17
    public int QtyPending { get; set; }                       // Rpt_Cpn_CampaignResultCall.cs:18
    public int QtyDone { get; set; }                          // Rpt_Cpn_CampaignResultCall.cs:19
    public int QtyFailed { get; set; }                        // Rpt_Cpn_CampaignResultCall.cs:20
    public int QtyNoAnswer { get; set; }                      // Rpt_Cpn_CampaignResultCall.cs:21
    public int QtyCallAgain { get; set; }                     // Rpt_Cpn_CampaignResultCall.cs:22
    public int QtyNoAnswerRetry { get; set; }                 // Rpt_Cpn_CampaignResultCall.cs:23
    public int QtyDoNotCall { get; set; }                     // Rpt_Cpn_CampaignResultCall.cs:24
    public int QtyFailedRetry { get; set; }                   // Rpt_Cpn_CampaignResultCall.cs:25
}

/// <summary>Báo cáo Thống kê cuộc gọi Chiến dịch. Port 1:1 <c>Rpt_Cpn_CampaignStatisticCall.cs</c>.</summary>
public class RptCpnCampaignStatisticCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";            // Rpt_Cpn_CampaignStatisticCall.cs:11
    public string? SrcOrgID { get; set; }                     // Rpt_Cpn_CampaignStatisticCall.cs:12 (OrgID -> SrcOrgID)
    public string? CampaignName { get; set; }                 // Rpt_Cpn_CampaignStatisticCall.cs:13
    public string? CreateDTimeUTC { get; set; }               // Rpt_Cpn_CampaignStatisticCall.cs:14
    public string? CampaignStatus { get; set; }               // Rpt_Cpn_CampaignStatisticCall.cs:15
    public int QtySumCtm { get; set; }                        // Rpt_Cpn_CampaignStatisticCall.cs:16
    public int QtyCtmNew { get; set; }                        // Rpt_Cpn_CampaignStatisticCall.cs:17
    public int QtySumCall { get; set; }                       // Rpt_Cpn_CampaignStatisticCall.cs:18
    public int QtyCallDone { get; set; }                      // Rpt_Cpn_CampaignStatisticCall.cs:19
    public int QtyCallFailed { get; set; }                    // Rpt_Cpn_CampaignStatisticCall.cs:20
    public int QtySumCallTime { get; set; }                   // Rpt_Cpn_CampaignStatisticCall.cs:21
    public decimal CallTimeAverage { get; set; }              // Rpt_Cpn_CampaignStatisticCall.cs:22
}
