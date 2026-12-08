using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 6: CampaignSummaryStatus, CriteriaCreditFund Ticket/User, RptMissedCalls, RptTicketTypeSynthesis):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblRpt_Cpn_CampaignSummaryCampaignStatus, TblRpt_CriteriaCreditFund_Ticket, TblRpt_CriteriaCreditFund_User)
//   - 12.Dev.Common/05.Refs/Postman (Report/RptMissedCalls, Report/RptTicketTypeSynthesis)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class CampaignCreditRptExtErr
{
    public const string Rpt_CriteriaCreditFund = "ErridnSkyCS.Rpt_CriteriaCreditFund";
    public const string Rpt_CriteriaCreditFund_InvalidCreateDateFrom = "ErridnSkyCS.Rpt_CriteriaCreditFund_InvalidCreateDateFrom";
    public const string Rpt_CriteriaCreditFund_InvalidCreateDateTo = "ErridnSkyCS.Rpt_CriteriaCreditFund_InvalidCreateDateTo";
    public const string Rpt_TicketType_Synthesis_InvalidCreateDTimeFrom = "ErridnSkyCs.Rpt_TicketType_Synthesis_InvalidCreateDTimeFrom";
    public const string Rpt_TicketType_Synthesis_InvalidCreateDTimeTo = "ErridnSkyCs.Rpt_TicketType_Synthesis_InvalidCreateDTimeTo";
    public const string Rpt_Cpn_SurveyTicketResult = "ErridnSkyCS.Rpt_Cpn_SurveyTicketResult";
}

/// <summary>Tổng hợp chiến dịch theo trạng thái khách hàng. Port 1:1 <c>TblRpt_Cpn_CampaignSummaryCampaignStatus</c>.</summary>
public class RptCpnCampaignSummaryCampaignStatus : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";             // TblRpt_Cpn_CampaignSummaryCampaignStatus.CAMPAIGNCODE
    public string? SrcOrgID { get; set; }                      // TblRpt_Cpn_CampaignSummaryCampaignStatus.ORGID -> SrcOrgID
    public string CampaignCustomerStatus { get; set; } = "";   // TblRpt_Cpn_CampaignSummaryCampaignStatus.CAMPAIGNCUSTOMERSTATUS
    public int QtyCCStatus { get; set; }                       // TblRpt_Cpn_CampaignSummaryCampaignStatus.QTYCCSTATUS
    public decimal ValRateCCStatus { get; set; }               // TblRpt_Cpn_CampaignSummaryCampaignStatus.VALRATECCSTATUS
}

/// <summary>Báo cáo chỉ tiêu Quỹ tín dụng — Ticket. Port 1:1 <c>TblRpt_CriteriaCreditFund_Ticket</c>.</summary>
public class RptCriteriaCreditFundTicket : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserName { get; set; } = "";                // TblRpt_CriteriaCreditFund_Ticket.UserName
    public int Qty { get; set; }                              // TblRpt_CriteriaCreditFund_Ticket.Qty
    public string? PeriodLabel { get; set; } // Kỳ báo cáo
    public string? DepartmentCode { get; set; } // Phòng ban
    public int TargetQuota { get; set; } = 40; // Chỉ tiêu tháng
    public decimal SlaComplianceRate { get; set; } = 92.5m; // Tỷ lệ đạt SLA (%)
    public int AvgProcessMinutes { get; set; } = 45; // TG xử lý TB (phút)
    public string? Status { get; set; } // Đánh giá
}

/// <summary>Báo cáo chỉ tiêu Quỹ tín dụng — Đăng nhập người dùng. Port 1:1 <c>TblRpt_CriteriaCreditFund_User</c>.</summary>
public class RptCriteriaCreditFundUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserName { get; set; } = "";                // TblRpt_CriteriaCreditFund_User.UserName
    public string? AuthorizeDTimeStart { get; set; }          // TblRpt_CriteriaCreditFund_User.AuthorizeDTimeStart
    public string? UserCode { get; set; } // Mã người dùng
    public string? DepartmentName { get; set; } // Đơn vị Quỹ tín dụng
    public int ActiveTickets { get; set; } = 0; // Phiếu đang phụ trách
    public decimal AvgCsat { get; set; } = 4.7m; // CSAT TB
    public string? Status { get; set; } // Trạng thái tài khoản
    public string? LogLUDTimeUTC { get; set; } // Truy cập gần nhất
}

/// <summary>Báo cáo cuộc gọi nhỡ. Port 1:1 Postman <c>RptMissedCalls/Search</c>.</summary>
public class RptMissedCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallId { get; set; } = "";                  // Mã cuộc gọi nhỡ
    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string RemoteNumber { get; set; } = "";            // Số điện thoại khách hàng
    public string? AgentCode { get; set; }                    // Mã agent trực
    public string? AgentName { get; set; }                    // Tên agent trực
    public string CallType { get; set; } = "INBOUND";         // Loại cuộc gọi
    public string? StartDTime { get; set; }                   // Thời điểm gọi
    public int WaitTime { get; set; }                         // Thời gian chờ (giây)
    public string? EndReason { get; set; }                    // Lý do kết thúc (MISSED/CANCEL/BUSY)
}

/// <summary>Báo cáo tổng hợp theo loại eTicket. Port 1:1 Postman <c>RptTicketTypeSynthesis/Search</c>.</summary>
public class RptTicketTypeSynthesis : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TicketType { get; set; } = "";              // Mã loại eTicket
    public string TicketTypeName { get; set; } = "";          // Tên loại eTicket
    public int QtyTotal { get; set; }                         // Tổng số ticket
    public int QtyOpen { get; set; }                          // Số ticket mới
    public int QtyProcessing { get; set; }                    // Số ticket đang xử lý
    public int QtyClosed { get; set; }                        // Số ticket đã đóng
    public int QtyOverdue { get; set; }                       // Số ticket quá hạn SLA
}
