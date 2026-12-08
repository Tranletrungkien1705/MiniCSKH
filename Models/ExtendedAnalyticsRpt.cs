using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 8: Báo cáo mở rộng Rpt_ET_Ticket_Detail / SendOrg / RiskCoordinateOrg / CallWithoutRecordFile / Cpn_CampaignResultCtmFeedback / SummaryResult / SurveyTicketResult / CriteriaETicket):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblRpt_*)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class ExtendedAnalyticsRptErr
{
    public const string Rpt_eTicketRiskCoordinateOrg = "ErridnSkyCS.Rpt_eTicketRiskCoordinateOrg";
    public const string Rpt_eTicketRiskCoordinateOrg_InvalidCreateDTimeFrom = "ErridnSkyCS.Rpt_eTicketRiskCoordinateOrg_InvalidCreateDTimeFrom";
    public const string Rpt_CallWithoutRecordFile = "ErridnSkyCS.Rpt_CallWithoutRecordFile";
    public const string Rpt_CallWithoutRecordFile_Add = "ErridnSkyCS.Rpt_CallWithoutRecordFile_Add";
    public const string Rpt_ETTicketByOrg_InvalidInput = "ErridnSkyCS.Rpt_ETTicketByOrg_InvalidInput";
    public const string Rpt_ET_TicketRated = "ErridnSkyCS.Rpt_ET_TicketRated";
}

/// <summary>Báo cáo chi tiết eTicket. Port 1:1 <c>TblRpt_ET_Ticket_Detail</c> (Const.Main.cs:5517).</summary>
public class RptEtTicketDetail : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Const.Main.cs:5519
    public string? CustomerCodeSys { get; set; }              // Const.Main.cs:5520
    public string? CustomerName { get; set; }                 // Const.Main.cs:5521
    public string TicketName { get; set; } = "";              // Const.Main.cs:5522
    public string? TicketDetail { get; set; }                 // Const.Main.cs:5523
    public string? AgentCode { get; set; }                    // Const.Main.cs:5524
    public string? AgentName { get; set; }                    // Const.Main.cs:5525
    public string TicketStatus { get; set; } = "OPEN";        // Const.Main.cs:5526
    public string? AgentTicketStatusName { get; set; }        // Const.Main.cs:5527
    public string? CustomerTicketStatusName { get; set; }     // Const.Main.cs:5528
    public string? TicketDeadline { get; set; }               // Const.Main.cs:5529
    public string? FistTicketMessage { get; set; }            // Const.Main.cs:5530
    public int FirstResTime { get; set; }                     // Const.Main.cs:5531
    public int ResolutionTime { get; set; }                   // Const.Main.cs:5532
    public string? CloseDTimeUTC { get; set; }                // Const.Main.cs:5533
    public string? ReceptionDTimeUTC { get; set; }            // Const.Main.cs:5534
    public int ProcessTime { get; set; }                      // Const.Main.cs:5535
    public string? TicketWarning { get; set; }                // Const.Main.cs:5536
}

/// <summary>Báo cáo eTicket theo đơn vị gửi. Port 1:1 <c>TblRpt_ET_Ticket_SendOrg</c> (Const.Main.cs:5650).</summary>
public class RptEtTicketSendOrg : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int Idx { get; set; } = 1;                         // Const.Main.cs:5652
    public string NNTFullName { get; set; } = "";             // Const.Main.cs:5653
    public int TotalTicketCreate { get; set; }                // Const.Main.cs:5654
    public int TotalTicketInvolved { get; set; }              // Const.Main.cs:5655
    public int TotalAll { get; set; }                         // Const.Main.cs:5656
    public decimal PercentChange { get; set; }                // Const.Main.cs:5657
}

/// <summary>Báo cáo rủi ro phối hợp nhiều vòng giữa các đơn vị. Port 1:1 <c>TblRpt_eTicketRiskCoordinateOrg</c> (Const.Main.cs:5682).</summary>
public class RptEticketRiskCoordinateOrg : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                // Const.Main.cs:5684
    public string TicketName { get; set; } = "";              // Const.Main.cs:5685
    public string? OrgIDCreate { get; set; }                  // Const.Main.cs:5686
    public string? OrgNameCreate { get; set; }                // Const.Main.cs:5687
    public string? TicketType { get; set; }                   // Const.Main.cs:5688
    public string? TicketTypeName { get; set; }               // Const.Main.cs:5689
    public int QtyCycle { get; set; }                         // Const.Main.cs:5690
    public string TicketStatus { get; set; } = "OPEN";        // Const.Main.cs:5691
    public string? CreateDTimeUTC { get; set; }               // Const.Main.cs:5692
    public string? CloseDTimeUTC { get; set; }                // Const.Main.cs:5693
    public string? ProcessPeriod { get; set; }                // Const.Main.cs:5694
    public string? ETDescription { get; set; }                // Const.Main.cs:5695
}

/// <summary>Báo cáo cuộc gọi không có file ghi âm. Port 1:1 <c>Rpt_CallWithoutRecordFile</c>.</summary>
public class RptCallWithoutRecordFile : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallId { get; set; } = "";                  // Mã cuộc gọi
    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string? AgentCode { get; set; }                    // Mã Agent
    public string? RemoteNumber { get; set; }                 // SĐT khách hàng
    public string? CallType { get; set; }                     // Loại cuộc gọi
    public string? StartDTime { get; set; }                   // Thời điểm bắt đầu
    public int TalkTime { get; set; }                         // Thời gian đàm thoại (giây)
    public string? Remark { get; set; }                       // Lý do thiếu file ghi âm
    public string? LogLUDTimeUTC { get; set; }
}

/// <summary>Báo cáo kết quả phản hồi khách hàng theo chiến dịch. Port 1:1 <c>TblRpt_Cpn_CampaignResultCtmFeedback</c> (Const.Main.cs:4901).</summary>
public class RptCpnCampaignResultCtmFeedback : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";            // Const.Main.cs:4903
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4904 (OrgID -> SrcOrgID)
    public string CampaignName { get; set; } = "";            // Const.Main.cs:4905
    public string? CreateDTimeUTC { get; set; }               // Const.Main.cs:4906
    public string CampaignStatus { get; set; } = "RUNNING";   // Const.Main.cs:4907
    public int QtySumCtm { get; set; }                        // Const.Main.cs:4908
    public int QtyCtmNew { get; set; }                        // Const.Main.cs:4909
    public int QtyDone { get; set; }                          // Const.Main.cs:4910
}

/// <summary>Báo cáo tổng hợp đánh giá phản hồi chiến dịch. Port 1:1 <c>TblRpt_Cpn_CampaignSummaryResult</c> (Const.Main.cs:5070).</summary>
public class RptCpnCampaignSummaryResult : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";            // Const.Main.cs:5072
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:5073 (OrgID -> SrcOrgID)
    public string? CampaignTypeCode { get; set; }             // Const.Main.cs:5074
    public string CusFBCode { get; set; } = "";               // Const.Main.cs:5075
    public string CusFBName { get; set; } = "";               // Const.Main.cs:5076
    public int QtyFeedback { get; set; }                      // Const.Main.cs:5077
    public decimal ValCusFeedback { get; set; }               // Const.Main.cs:5078
}

/// <summary>Báo cáo kết quả khảo sát eTicket theo Agent. Port 1:1 <c>TblRpt_Cpn_SurveyTicketResult</c> (Const.Main.cs:5795).</summary>
public class RptCpnSurveyTicketResult : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CpnSvTicketCode { get; set; } = "";         // Const.Main.cs:5797
    public string AgentCode { get; set; } = "";               // Const.Main.cs:5798
    public string AgentName { get; set; } = "";               // Const.Main.cs:5799
    public string? RespondDTime { get; set; }                 // Const.Main.cs:5800
    public string? CustomerName { get; set; } // Khách hàng
    public string? TicketID { get; set; } // Mã eTicket
    public int CsatScore { get; set; } = 5; // Điểm CSAT
    public int NpsScore { get; set; } = 9; // Điểm NPS
    public string? SurveyStatus { get; set; } // Trạng thái khảo sát
}

/// <summary>Bảng tiêu chí tổng hợp eTicket theo kỳ. Port 1:1 <c>TblRpt_CriteriaETicket</c> (Const.Main.cs:5708).</summary>
public class RptCriteriaEticket : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int Idx { get; set; } = 1;                         // Const.Main.cs:5710
    public string CriteriaName { get; set; } = "";            // Const.Main.cs:5711
    public int QtyCurrent { get; set; }                       // Const.Main.cs:5712
    public decimal RateCurrent { get; set; }                  // Const.Main.cs:5713
    public decimal RateVsPrevPeriod { get; set; }             // Const.Main.cs:5714
}
