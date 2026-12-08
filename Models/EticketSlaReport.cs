using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 7: Bộ Báo cáo eTicket, SLA, Biến động & Tiêu chí QTD):
//   - Rpt_ET_Ticket_Synthesis.cs / Rpt_ET_Ticket_Volatility.cs / Rpt_ET_Ticket_ProcessingOverdue.cs
//   - Rpt_ET_Ticket_KPIAgent.cs / Rpt_ET_TicketKPI_SLA.cs / Rpt_ET_TicketSLA_ByOrg.cs
//   - Rpt_ET_Ticket_CustomType.cs / Rpt_ETByTicketTypeHO.cs / Rpt_TicketReceptionStatus.cs
//   - Rpt_CriteriaETicket_OrgNotRelateTK.cs / Rpt_CriteriaETicket_OrgViolated.cs
//   - Rpt_CriteriaCreditFund_Call.cs / Rpt_CriteriaCreditFund_eTicket.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class EticketSlaReportErr
{
    public const string Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCFrom = "ErridnSkyCS.Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCFrom";
    public const string Rpt_ET_Ticket_Volatility_InvalidCreateDTimeUTCFrom = "ErridnSkyCS.Rpt_ET_Ticket_Volatility_InvalidCreateDTimeUTCFrom";
    public const string Rpt_ETTicketKPI_SLA = "ErridnSkyCs.Rpt_ETTicketKPI_SLA";
    public const string Rpt_ET_TicketSLA_ByOrg = "ErridnSkyCS.Rpt_ET_TicketSLA_ByOrg";
    public const string Rpt_CriteriaCreditFund = "ErridnSkyCS.Rpt_CriteriaCreditFund";
    public const string Rpt_TicketReceptionStatus = "ErridnSkyCS.Rpt_TicketReceptionStatus";
}

/// <summary>Báo cáo Tổng hợp eTicket. Port 1:1 <c>Rpt_ET_Ticket_Synthesis.cs</c>.</summary>
public class RptEtTicketSynthesis : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PeriodLabel { get; set; } = "";
    public decimal AvgFirstResponse { get; set; }             // Rpt_ET_Ticket_Synthesis.cs:11
    public decimal MinProcessTime { get; set; }               // Rpt_ET_Ticket_Synthesis.cs:12
    public decimal MaxProcessTime { get; set; }               // Rpt_ET_Ticket_Synthesis.cs:13
    public decimal AvgProcessTime { get; set; }               // Rpt_ET_Ticket_Synthesis.cs:14
    public decimal SLAResponseRate { get; set; }              // Rpt_ET_Ticket_Synthesis.cs:15
}

/// <summary>Báo cáo Biến động eTicket. Port 1:1 <c>Rpt_ET_Ticket_Volatility.cs</c>.</summary>
public class RptEtTicketVolatility : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Rpt_ET_Ticket_Volatility.cs:11
    public string? SrcOrgID { get; set; }                     // Rpt_ET_Ticket_Volatility.cs:12 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Rpt_ET_Ticket_Volatility.cs:13
    public string? TicketStatus { get; set; }                 // Rpt_ET_Ticket_Volatility.cs:14
    public string? CustomerCodeSys { get; set; }              // Rpt_ET_Ticket_Volatility.cs:15
    public string? TicketName { get; set; }                   // Rpt_ET_Ticket_Volatility.cs:16
    public string? TicketDetail { get; set; }                 // Rpt_ET_Ticket_Volatility.cs:17
    public string? AgentCode { get; set; }                    // Rpt_ET_Ticket_Volatility.cs:18
    public string? DepartmentCode { get; set; }               // Rpt_ET_Ticket_Volatility.cs:19
    public string? TicketType { get; set; }                   // Rpt_ET_Ticket_Volatility.cs:20
    public string? TicketDeadline { get; set; }               // Rpt_ET_Ticket_Volatility.cs:21
    public string? TicketPriority { get; set; }               // Rpt_ET_Ticket_Volatility.cs:22
    public string? TicketJsonInfo { get; set; }               // Rpt_ET_Ticket_Volatility.cs:23
    public string? ReceptionDTimeUTC { get; set; }            // Rpt_ET_Ticket_Volatility.cs:24
    public string? TicketCustomType { get; set; }             // Rpt_ET_Ticket_Volatility.cs:25
    public string? TicketSource { get; set; }                 // Rpt_ET_Ticket_Volatility.cs:26
    public string? ReceptionChannel { get; set; }             // Rpt_ET_Ticket_Volatility.cs:27
    public string? ContactChannel { get; set; }               // Rpt_ET_Ticket_Volatility.cs:28
    public string? Tags { get; set; }                         // Rpt_ET_Ticket_Volatility.cs:29
    public string? SLAID { get; set; }                        // Rpt_ET_Ticket_Volatility.cs:30
    public string? RemindWork { get; set; }                   // Rpt_ET_Ticket_Volatility.cs:31
    public string? TicketEvaluate { get; set; }               // Rpt_ET_Ticket_Volatility.cs:32
    public string? RemindDTimeUTC { get; set; }               // Rpt_ET_Ticket_Volatility.cs:33
    public string? ChannelId { get; set; }                    // Rpt_ET_Ticket_Volatility.cs:34
    public string? MsgDTime { get; set; }                     // Rpt_ET_Ticket_Volatility.cs:35
    public string? Description { get; set; }                  // Rpt_ET_Ticket_Volatility.cs:36
    public string? CreateDTimeUTC { get; set; }               // Rpt_ET_Ticket_Volatility.cs:37
    public string? CreateBy { get; set; }                     // Rpt_ET_Ticket_Volatility.cs:38
    public string? LUDTimeUTC { get; set; }                   // Rpt_ET_Ticket_Volatility.cs:39
    public string? LUBy { get; set; }                         // Rpt_ET_Ticket_Volatility.cs:40
    public string? ProcessDTimeUTC { get; set; }              // Rpt_ET_Ticket_Volatility.cs:41
    public string? ProcessBy { get; set; }                    // Rpt_ET_Ticket_Volatility.cs:42
    public string? CloseDTimeUTC { get; set; }                // Rpt_ET_Ticket_Volatility.cs:43
    public string? CloseBy { get; set; }                      // Rpt_ET_Ticket_Volatility.cs:44
    public string? LogLUDTimeUTC { get; set; }                // Rpt_ET_Ticket_Volatility.cs:45
    public string? LogLUBy { get; set; }                      // Rpt_ET_Ticket_Volatility.cs:46
    public string? CustomerName { get; set; }                 // Rpt_ET_Ticket_Volatility.cs:47
    public string? AgentName { get; set; }                    // Rpt_ET_Ticket_Volatility.cs:48
    public string? AgentTicketStatusName { get; set; }        // Rpt_ET_Ticket_Volatility.cs:49
    public string? CustomerTicketStatusName { get; set; }     // Rpt_ET_Ticket_Volatility.cs:50
    public string? AgentTicketTypeName { get; set; }          // Rpt_ET_Ticket_Volatility.cs:51
    public string? CustomerTicketTypeName { get; set; }       // Rpt_ET_Ticket_Volatility.cs:52
    public string? FistTicketMessage { get; set; }            // Rpt_ET_Ticket_Volatility.cs:53
    public int FirstResTime { get; set; }                     // Rpt_ET_Ticket_Volatility.cs:54
    public int ResolutionTime { get; set; }                   // Rpt_ET_Ticket_Volatility.cs:55
    public int ProcessTime { get; set; }                      // Rpt_ET_Ticket_Volatility.cs:56
    public string? TicketWarning { get; set; }                // Rpt_ET_Ticket_Volatility.cs:57
    public string? FlagSLAResponding { get; set; }            // Rpt_ET_Ticket_Volatility.cs:58
    public string? FlagSLANotResponding { get; set; }         // Rpt_ET_Ticket_Volatility.cs:59
    public string? FlagTicketOutOfDate { get; set; }          // Rpt_ET_Ticket_Volatility.cs:60
}

/// <summary>Báo cáo eTicket Quá hạn xử lý theo loại. Port 1:1 <c>Rpt_ET_Ticket_ProcessingOverdue.cs</c>.</summary>
public class RptEtTicketProcessingOverdue : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketType { get; set; } = "";              // Rpt_ET_Ticket_ProcessingOverdue.cs:11
    public int QtyTicket { get; set; }                        // Rpt_ET_Ticket_ProcessingOverdue.cs:12
    public decimal Percent { get; set; }                      // Rpt_ET_Ticket_ProcessingOverdue.cs:13
    public int TotalQtyTicket { get; set; }                   // Rpt_ET_Ticket_ProcessingOverdue.cs:14
    public string? AgentTicketTypeName { get; set; }          // Rpt_ET_Ticket_ProcessingOverdue.cs:15
    public string? CustomerTicketTypeName { get; set; }       // Rpt_ET_Ticket_ProcessingOverdue.cs:16
}

/// <summary>Báo cáo KPI Agent xử lý eTicket. Port 1:1 <c>Rpt_ET_Ticket_KPIAgent.cs</c>.</summary>
public class RptEtTicketKpiAgent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int Idx { get; set; }                              // Rpt_ET_Ticket_KPIAgent.cs:11
    public string AgentName { get; set; } = "";               // Rpt_ET_Ticket_KPIAgent.cs:12
    public int TotalRecptTicket { get; set; }                 // Rpt_ET_Ticket_KPIAgent.cs:13
    public int TotalProcessedTicket { get; set; }             // Rpt_ET_Ticket_KPIAgent.cs:14
    public decimal TotalSuccess { get; set; }                 // Rpt_ET_Ticket_KPIAgent.cs:15
    public decimal PercentRecptTicket { get; set; }           // Rpt_ET_Ticket_KPIAgent.cs:16
    public decimal PercentProcessedTicket { get; set; }       // Rpt_ET_Ticket_KPIAgent.cs:17
    public decimal PercentSuccess { get; set; }               // Rpt_ET_Ticket_KPIAgent.cs:18
}

/// <summary>Báo cáo Chi tiết eTicket vi phạm SLA. Port 1:1 <c>Rpt_ET_TicketKPI_SLA.cs</c>.</summary>
public class RptEtTicketKpiSla : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int Idx { get; set; }                              // Rpt_ET_TicketKPI_SLA.cs:11
    public string TicketID { get; set; } = "";                // Rpt_ET_TicketKPI_SLA.cs:12
    public string? TicketName { get; set; }                   // Rpt_ET_TicketKPI_SLA.cs:13
    public string? NNTFullName { get; set; }                  // Rpt_ET_TicketKPI_SLA.cs:14
    public string? AgentTicketTypeName { get; set; }          // Rpt_ET_TicketKPI_SLA.cs:15
    public string? TicketStatus { get; set; }                 // Rpt_ET_TicketKPI_SLA.cs:16
    public string? OrgName { get; set; }                      // Rpt_ET_TicketKPI_SLA.cs:17
    public string? ViolateAgentName { get; set; }             // Rpt_ET_TicketKPI_SLA.cs:18
    public string? ViolateCriteria { get; set; }              // Rpt_ET_TicketKPI_SLA.cs:19
    public string? AgentCode { get; set; }                    // Rpt_ET_TicketKPI_SLA.cs:20
    public string? AgentName { get; set; }                    // Rpt_ET_TicketKPI_SLA.cs:21
}

/// <summary>Báo cáo SLA eTicket theo Đơn vị. Port 1:1 <c>Rpt_ET_TicketSLA_ByOrg.cs</c>.</summary>
public class RptEtTicketSlaByOrg : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // Rpt_ET_TicketSLA_ByOrg.cs:11 (OrgID -> SrcOrgID)
    public string OrgName { get; set; } = "";                 // Rpt_ET_TicketSLA_ByOrg.cs:12
    public int QtyETReception { get; set; }                   // Rpt_ET_TicketSLA_ByOrg.cs:13
    public int QtyETProcess { get; set; }                     // Rpt_ET_TicketSLA_ByOrg.cs:14
    public int QtyETMeetSLA { get; set; }                     // Rpt_ET_TicketSLA_ByOrg.cs:15
    public decimal RateETMeetSLA { get; set; }                // Rpt_ET_TicketSLA_ByOrg.cs:16
    public decimal RateETReceptionVsPrev { get; set; }        // Rpt_ET_TicketSLA_ByOrg.cs:17
    public decimal RateETProcessVsPrev { get; set; }          // Rpt_ET_TicketSLA_ByOrg.cs:18
    public decimal RateETMeetSLAVsPrev { get; set; }          // Rpt_ET_TicketSLA_ByOrg.cs:19
}

/// <summary>Báo cáo eTicket theo Phân loại tùy chọn. Port 1:1 <c>Rpt_ET_Ticket_CustomType.cs</c>.</summary>
public class RptEtTicketCustomType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int Idx { get; set; }                              // Rpt_ET_Ticket_CustomType.cs:11
    public string TicketCustomType { get; set; } = "";        // Rpt_ET_Ticket_CustomType.cs:12
    public string? AgentTicketCustomTypeName { get; set; }    // Rpt_ET_Ticket_CustomType.cs:13
    public int TotalETicket { get; set; }                     // Rpt_ET_Ticket_CustomType.cs:14
    public decimal PercentTotal { get; set; }                 // Rpt_ET_Ticket_CustomType.cs:15
}

/// <summary>Báo cáo eTicket theo Phân loại nghiệp vụ HO. Port 1:1 <c>Rpt_ETByTicketTypeHO.cs</c>.</summary>
public class RptEtByTicketTypeHo : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgIDHO { get; set; }                      // Rpt_ETByTicketTypeHO.cs:11
    public string TicketTypeHO { get; set; } = "";            // Rpt_ETByTicketTypeHO.cs:12
    public string? TicketTypeNameHO { get; set; }             // Rpt_ETByTicketTypeHO.cs:13
    public int QtyTKTotal { get; set; }                       // Rpt_ETByTicketTypeHO.cs:14
    public int QtyTKMeetSLA { get; set; }                     // Rpt_ETByTicketTypeHO.cs:15
    public decimal PercentTKMeetSLA { get; set; }             // Rpt_ETByTicketTypeHO.cs:16
    public int QtyOrgCre { get; set; }                        // Rpt_ETByTicketTypeHO.cs:17
    public int QtyTKRespondRound { get; set; }                // Rpt_ETByTicketTypeHO.cs:18
}

/// <summary>Báo cáo Tình hình tiếp nhận eTicket. Port 1:1 <c>Rpt_TicketReceptionStatus.cs</c>.</summary>
public class RptTicketReceptionStatus : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Rpt_TicketReceptionStatus.cs:11
    public string? TicketName { get; set; }                   // Rpt_TicketReceptionStatus.cs:12
    public string? OrgNameCreate { get; set; }                // Rpt_TicketReceptionStatus.cs:13
    public string? DepartmentNameCreate { get; set; }         // Rpt_TicketReceptionStatus.cs:14
    public string? UserNameCrate { get; set; }                // Rpt_TicketReceptionStatus.cs:15 (giữ đúng chính tả nguồn)
    public string? TicketStatus { get; set; }                 // Rpt_TicketReceptionStatus.cs:16
    public string? NNTFullName { get; set; }                  // Rpt_TicketReceptionStatus.cs:17
    public string? DepartmentName { get; set; }               // Rpt_TicketReceptionStatus.cs:18
    public string? UserName { get; set; }                     // Rpt_TicketReceptionStatus.cs:19
    public string? ReceptionStatus { get; set; }              // Rpt_TicketReceptionStatus.cs:20
    public string? ReceptionDTime { get; set; }               // Rpt_TicketReceptionStatus.cs:21
    public string? SeenDTime { get; set; }                    // Rpt_TicketReceptionStatus.cs:22
    public string? RespondDTime { get; set; }                 // Rpt_TicketReceptionStatus.cs:23
}

/// <summary>Đơn vị chưa sử dụng eTicket. Port 1:1 <c>Rpt_CriteriaETicket_OrgNotRelateTK.cs</c>.</summary>
public class RptCriteriaEticketOrgNotRelateTk : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PeriodType { get; set; } = "CUR";           // Rpt_CriteriaETicket_OrgNotRelateTK.cs:11
    public string SrcOrgID { get; set; } = "";                // Rpt_CriteriaETicket_OrgNotRelateTK.cs:12 (OrgID -> SrcOrgID)
    public string OrgName { get; set; } = "";                 // Rpt_CriteriaETicket_OrgNotRelateTK.cs:13
    public string? RegionName { get; set; } // Khu vực
    public int ActiveAgentCount { get; set; } = 0; // Số chuyên viên hoạt động
    public int TotalCallsMonth { get; set; } = 0; // Cuộc gọi ghi nhận trong kỳ
    public string? LastAuditDTime { get; set; } // Thời điểm rà soát
    public string? AuditNote { get; set; } // Nhận xét kiểm toán
}

/// <summary>Đơn vị có eTicket vi phạm tiêu chí. Port 1:1 <c>Rpt_CriteriaETicket_OrgViolated.cs</c>.</summary>
public class RptCriteriaEticketOrgViolated : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PeriodType { get; set; } = "CUR";           // Rpt_CriteriaETicket_OrgViolated.cs:11
    public string SrcOrgID { get; set; } = "";                // Rpt_CriteriaETicket_OrgViolated.cs:12 (OrgID -> SrcOrgID)
    public string OrgName { get; set; } = "";                 // Rpt_CriteriaETicket_OrgViolated.cs:13
    public int QtyET { get; set; }                            // Rpt_CriteriaETicket_OrgViolated.cs:14
    public int TotalTickets { get; set; } = 0; // Tổng số phiếu tiếp nhận
    public decimal ViolationRatePct { get; set; } = 5.0m; // Tỷ lệ vi phạm SLA (%)
    public string? MainCause { get; set; } // Nguyên nhân chính
    public int EscalatedCount { get; set; } = 0; // Số phiếu leo thang L2
    public string? LastIncidentDTime { get; set; } // Vi phạm gần nhất
}

/// <summary>Tiêu chí Quỹ Tín dụng — Cuộc gọi. Port 1:1 <c>Rpt_CriteriaCreditFund_Call.cs</c>.</summary>
public class RptCriteriaCreditFundCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PeriodType { get; set; } = "CUR";           // Rpt_CriteriaCreditFund_Call.cs:11
    public string UserName { get; set; } = "";                // Rpt_CriteriaCreditFund_Call.cs:13
    public int Qty { get; set; }                              // Rpt_CriteriaCreditFund_Call.cs:14
    public string? DepartmentName { get; set; } // Đơn vị / Nhóm
    public int SucceedQty { get; set; } = 0; // Cuộc gọi kết nối thành công
    public int MissedQty { get; set; } = 0; // Cuộc gọi nhỡ
    public int AvgTalkSeconds { get; set; } = 150; // Thời lượng TB (giây)
    public decimal AnswerRatePct { get; set; } = 95.0m; // Tỷ lệ bắt máy (%)
}

/// <summary>Tiêu chí Quỹ Tín dụng — eTicket. Port 1:1 <c>Rpt_CriteriaCreditFund_eTicket.cs</c>.</summary>
public class RptCriteriaCreditFundEticket : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PeriodType { get; set; } = "CUR";           // Rpt_CriteriaCreditFund_eTicket.cs:11
    public string UserName { get; set; } = "";                // Rpt_CriteriaCreditFund_eTicket.cs:13
    public int Qty { get; set; }                              // Rpt_CriteriaCreditFund_eTicket.cs:14
    public string? DepartmentName { get; set; } // Phòng ban xử lý
    public int SolvedQty { get; set; } = 0; // Đã giải quyết xong
    public int OverdueQty { get; set; } = 0; // Phiếu quá hạn SLA
    public decimal SlaRatePct { get; set; } = 94.0m; // Tỷ lệ đạt SLA (%)
    public decimal AvgCsat { get; set; } = 4.8m; // CSAT TB
}
