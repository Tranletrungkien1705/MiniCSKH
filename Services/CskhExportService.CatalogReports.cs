using System.Reflection;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public sealed partial class CskhExportService
{
    private AppDbContext Db => db;

    private sealed record CatalogReportMeta(
        string Id,
        string Code,
        string Title,
        List<ExportColumnDto> Columns,
        Func<CskhExportService, CancellationToken, Task<List<Dictionary<string, object?>>>> FetchRows);

    private static readonly Dictionary<string, CatalogReportMeta> CatalogReportsMap = BuildCatalogReportsMap();

    public async Task<byte[]?> ExportCatalogReportXlsxAsync(string reportId, CancellationToken ct = default)
    {
        var req = await BuildCatalogReportRequestAsync(reportId, ".xlsx", ct);
        return req == null ? null : ExportTableXlsx(req);
    }

    public async Task<byte[]?> ExportCatalogReportPdfAsync(string reportId, CancellationToken ct = default)
    {
        var req = await BuildCatalogReportRequestAsync(reportId, ".pdf", ct);
        return req == null ? null : ExportTablePdf(req);
    }

    private async Task<TableExportRequest?> BuildCatalogReportRequestAsync(string reportId, string ext, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(reportId)) return null;
        if (!CatalogReportsMap.TryGetValue(reportId.Trim(), out var meta)) return null;
        var rows = await meta.FetchRows(this, ct);
        return new TableExportRequest(
            meta.Title,
            $"Mã báo cáo: {meta.Code} · Tổng {rows.Count} dòng",
            meta.Code,
            $"{meta.Id}{ext}",
            meta.Columns,
            rows,
            "landscape");
    }

    private async Task<List<Dictionary<string, object?>>> ReadSetRowsAsync<T>(DbSet<T> set, List<ExportColumnDto> cols, CancellationToken ct) where T : class
    {
        var items = await set.AsNoTracking().Take(1000).ToListAsync(ct);
        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);
        var list = new List<Dictionary<string, object?>>(items.Count);
        foreach (var item in items)
        {
            var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var col in cols)
                dict[col.Key] = props.TryGetValue(col.Key, out var prop) ? prop.GetValue(item) : null;
            list.Add(dict);
        }
        return list;
    }

    private static Dictionary<string, CatalogReportMeta> BuildCatalogReportsMap()
    {
        var map = new Dictionary<string, CatalogReportMeta>(StringComparer.OrdinalIgnoreCase);
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã phân tích", "rptCallAnalysisCodeSys", 18),
                new ExportColumnDto("Mã cuộc gọi", "callId", 16),
                new ExportColumnDto("Chuyên viên", "userCode", 18),
                new ExportColumnDto("Máy nhánh", "extId", 10),
                new ExportColumnDto("Cụm từ / Tiêu chí chuẩn", "wordDesc", 30),
                new ExportColumnDto("Số lần đạt", "qtyMathCount", 12),
                new ExportColumnDto("Chỉ tiêu chuẩn", "qtyStd", 13),
                new ExportColumnDto("Vi phạm", "flagIsFail", 11),
                new ExportColumnDto("Thời gian cập nhật", "logLUDTimeUTC", 18)
            };
            map["rpt-call-analysis-honorific"] = new CatalogReportMeta(
                "rpt-call-analysis-honorific", "RPT_CALL_ANALYSIS_HONORIFIC", "Phân tích Kịch bản & Xưng hô Cuộc gọi", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCallAnalysisByContentHonorifics, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã phân tích", "rptCallAnalysisCodeSys", 16),
                new ExportColumnDto("Mã chuyên viên", "userCode", 18),
                new ExportColumnDto("Họ tên Chuyên viên", "userName", 22),
                new ExportColumnDto("Máy nhánh", "extId", 10),
                new ExportColumnDto("Ngưỡng min (s)", "timeMinValue", 13),
                new ExportColumnDto("Ngưỡng max (s)", "timeMaxValue", 13),
                new ExportColumnDto("Tổng cuộc gọi", "totalCall", 14),
                new ExportColumnDto("Không đạt", "totalFail", 12),
                new ExportColumnDto("Tỷ lệ lỗi (%)", "failPercent", 13)
            };
            map["rpt-call-analysis-time"] = new CatalogReportMeta(
                "rpt-call-analysis-time", "RPT_CALL_ANALYSIS_TIME", "Phân tích Thời lượng Cuộc gọi theo Chuyên viên", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCallAnalysisByTimes, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã cuộc gọi", "srcId", 16),
                new ExportColumnDto("Hướng gọi", "callType", 12),
                new ExportColumnDto("Trạng thái", "status", 13),
                new ExportColumnDto("SĐT Khách hàng", "remoteNumber", 15),
                new ExportColumnDto("Khách hàng", "customerName", 24),
                new ExportColumnDto("Chuyên viên", "acf_Name", 20),
                new ExportColumnDto("Chờ (s)", "waitTime", 10),
                new ExportColumnDto("Đàm thoại (s)", "talkTime", 13),
                new ExportColumnDto("Tổng (s)", "totalTime", 11),
                new ExportColumnDto("Bắt đầu", "startDTime", 18)
            };
            map["rpt-call-history"] = new CatalogReportMeta(
                "rpt-call-history", "RPT_CALL_HISTORY", "Lịch sử Cuộc gọi Tổng đài Chi tiết", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCallHistories, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã cuộc gọi", "callId", 16),
                new ExportColumnDto("Máy nhánh", "extId", 11),
                new ExportColumnDto("Mã Agent", "agentId", 13),
                new ExportColumnDto("Chuyên viên", "name", 22),
                new ExportColumnDto("Đổ chuông (s)", "ringTime", 13),
                new ExportColumnDto("Đàm thoại (s)", "talkTime", 13),
                new ExportColumnDto("Giữ máy (s)", "holdTime", 12),
                new ExportColumnDto("Thời điểm nghe máy", "talkDTime", 18)
            };
            map["rpt-call-history-agent"] = new CatalogReportMeta(
                "rpt-call-history-agent", "RPT_CALL_HISTORY_AGENT", "Chi tiết Đổ chuông & Xử lý theo Agent", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCallHistoryAgentDtls, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Kỳ báo cáo", "periodLabel", 13),
                new ExportColumnDto("Tổng cuộc gọi", "total", 13),
                new ExportColumnDto("Gọi vào", "incoming", 11),
                new ExportColumnDto("Vào thành công", "incoming_Succeed", 14),
                new ExportColumnDto("Vào nhỡ", "incoming_Missed", 11),
                new ExportColumnDto("Gọi ra", "outgoing", 11),
                new ExportColumnDto("Ra thành công", "outgoing_Succeed", 14),
                new ExportColumnDto("Đàm thoại TB (s)", "talkTime_Average", 15),
                new ExportColumnDto("Chờ TB (s)", "waitTime_Average", 12)
            };
            map["rpt-call-summary"] = new CatalogReportMeta(
                "rpt-call-summary", "RPT_CALL_SUMMARY", "Tổng hợp Lưu lượng Tổng đài theo Kỳ", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCallSummaries, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã cuộc gọi", "callId", 18),
                new ExportColumnDto("Chuyên viên", "agentCode", 18),
                new ExportColumnDto("SĐT Khách hàng", "remoteNumber", 15),
                new ExportColumnDto("Hướng gọi", "callType", 12),
                new ExportColumnDto("Đàm thoại (s)", "talkTime", 13),
                new ExportColumnDto("Thời điểm gọi", "startDTime", 18),
                new ExportColumnDto("Nguyên nhân thiếu file", "remark", 32)
            };
            map["rpt-call-without-record"] = new CatalogReportMeta(
                "rpt-call-without-record", "RPT_CALL_WITHOUT_RECORD", "Kiểm soát Cuộc gọi Thiếu File Ghi âm", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCallWithoutRecordFiles, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã cuộc gọi", "callId", 16),
                new ExportColumnDto("SĐT Khách hàng", "remoteNumber", 15),
                new ExportColumnDto("Chuyên viên tiếp nhận", "agentName", 22),
                new ExportColumnDto("Mã Agent", "agentCode", 18),
                new ExportColumnDto("Hướng gọi", "callType", 12),
                new ExportColumnDto("Thời gian chờ (s)", "waitTime", 15),
                new ExportColumnDto("Lý do kết thúc", "endReason", 14),
                new ExportColumnDto("Thời điểm gọi", "startDTime", 18)
            };
            map["rpt-missed-call"] = new CatalogReportMeta(
                "rpt-missed-call", "RPT_MISSED_CALL", "Báo cáo Cuộc gọi Nhỡ & Thời gian Chờ", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptMissedCalls, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã chiến dịch", "campaignCode", 15),
                new ExportColumnDto("Tên chiến dịch", "campaignName", 28),
                new ExportColumnDto("Trạng thái", "campaignStatus", 12),
                new ExportColumnDto("Chuyên viên", "userName", 22),
                new ExportColumnDto("Máy nhánh", "extension", 11),
                new ExportColumnDto("KH được giao", "qtyCustomer", 13),
                new ExportColumnDto("KH hoàn tất", "qtyCustomerSuccess", 13)
            };
            map["rpt-campaign-agent"] = new CatalogReportMeta(
                "rpt-campaign-agent", "RPT_CAMPAIGN_AGENT", "Hiệu suất Chuyên viên theo Chiến dịch", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCampaignAgents, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã chiến dịch", "campaignCode", 15),
                new ExportColumnDto("Tên chiến dịch", "campaignName", 28),
                new ExportColumnDto("Trạng thái", "campaignStatus", 12),
                new ExportColumnDto("Tổng KH", "qtySumCtm", 11),
                new ExportColumnDto("KH mới", "qtyCtmNew", 10),
                new ExportColumnDto("Đang chờ", "qtyPending", 10),
                new ExportColumnDto("Hoàn tất", "qtyDone", 11),
                new ExportColumnDto("Không nghe máy", "qtyNoAnswer", 14),
                new ExportColumnDto("Thất bại", "qtyFailed", 11)
            };
            map["rpt-campaign-result-call"] = new CatalogReportMeta(
                "rpt-campaign-result-call", "RPT_CAMPAIGN_RESULT_CALL", "Kết quả Liên hệ Khách hàng Chiến dịch Call", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCpnCampaignResultCalls, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã chiến dịch", "campaignCode", 15),
                new ExportColumnDto("Tên chiến dịch", "campaignName", 28),
                new ExportColumnDto("Trạng thái", "campaignStatus", 12),
                new ExportColumnDto("Tổng KH", "qtySumCtm", 10),
                new ExportColumnDto("Tổng lượt gọi", "qtySumCall", 13),
                new ExportColumnDto("Kết nối thành công", "qtyCallDone", 15),
                new ExportColumnDto("Không thành công", "qtyCallFailed", 14),
                new ExportColumnDto("Tổng đàm thoại (s)", "qtySumCallTime", 15),
                new ExportColumnDto("TB cuộc gọi (s)", "callTimeAverage", 14)
            };
            map["rpt-campaign-statistic-call"] = new CatalogReportMeta(
                "rpt-campaign-statistic-call", "RPT_CAMPAIGN_STATISTIC_CALL", "Thống kê Sản lượng & Thời lượng Gọi Chiến dịch", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCpnCampaignStatisticCalls, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã chiến dịch", "campaignCode", 15),
                new ExportColumnDto("Tên chiến dịch", "campaignName", 30),
                new ExportColumnDto("Trạng thái", "campaignStatus", 13),
                new ExportColumnDto("Tổng khách hàng", "qtySumCtm", 14),
                new ExportColumnDto("Chưa phản hồi", "qtyCtmNew", 14),
                new ExportColumnDto("Đã thu phản hồi", "qtyDone", 15),
                new ExportColumnDto("Ngày tạo", "createDTimeUTC", 18)
            };
            map["rpt-cpn-feedback"] = new CatalogReportMeta(
                "rpt-cpn-feedback", "RPT_CPN_FEEDBACK", "Tổng hợp Phản hồi Khách hàng Chiến dịch", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCpnCampaignResultCtmFeedbacks, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã chiến dịch", "campaignCode", 15),
                new ExportColumnDto("Loại chiến dịch", "campaignTypeCode", 14),
                new ExportColumnDto("Mã phản hồi", "cusFBCode", 15),
                new ExportColumnDto("Nhóm phản hồi KH", "cusFBName", 24),
                new ExportColumnDto("Số lượt", "qtyFeedback", 12),
                new ExportColumnDto("Tỷ trọng (%)", "valCusFeedback", 13)
            };
            map["rpt-cpn-summary-result"] = new CatalogReportMeta(
                "rpt-cpn-summary-result", "RPT_CPN_SUMMARY_RESULT", "Phân tích Nhóm Kết quả Phản hồi Chiến dịch", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCpnCampaignSummaryResults, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã chiến dịch", "campaignCode", 16),
                new ExportColumnDto("Đơn vị", "srcOrgID", 14),
                new ExportColumnDto("Trạng thái KH", "campaignCustomerStatus", 18),
                new ExportColumnDto("Số lượng KH", "qtyCCStatus", 14),
                new ExportColumnDto("Tỷ lệ (%)", "valRateCCStatus", 13)
            };
            map["rpt-cpn-summary-status"] = new CatalogReportMeta(
                "rpt-cpn-summary-status", "RPT_CPN_SUMMARY_STATUS", "Thống kê Trạng thái Khách hàng trong Chiến dịch", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCpnCampaignSummaryCampaignStatuses, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã khảo sát", "cpnSvTicketCode", 15),
                new ExportColumnDto("Mã eTicket", "ticketID", 15),
                new ExportColumnDto("Khách hàng", "customerName", 24),
                new ExportColumnDto("Chuyên viên", "agentName", 20),
                new ExportColumnDto("Điểm CSAT", "csatScore", 11),
                new ExportColumnDto("Điểm NPS", "npsScore", 11),
                new ExportColumnDto("Trạng thái", "surveyStatus", 13),
                new ExportColumnDto("Thời điểm phản hồi", "respondDTime", 18)
            };
            map["rpt-cpn-survey-result"] = new CatalogReportMeta(
                "rpt-cpn-survey-result", "RPT_CPN_SURVEY_RESULT", "Kết quả Phiếu Khảo sát CSAT / NPS", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCpnSurveyTicketResults, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã eTicket", "ticketID", 15),
                new ExportColumnDto("Tiêu đề yêu cầu", "ticketName", 28),
                new ExportColumnDto("Khách hàng", "customerName", 22),
                new ExportColumnDto("Chuyên viên", "agentName", 19),
                new ExportColumnDto("Trạng thái", "ticketStatus", 13),
                new ExportColumnDto("PH đầu (p)", "firstResTime", 11),
                new ExportColumnDto("Thực tế (p)", "processTime", 11),
                new ExportColumnDto("Cam kết (p)", "resolutionTime", 12),
                new ExportColumnDto("Cảnh báo SLA", "ticketWarning", 14)
            };
            map["rpt-et-detail"] = new CatalogReportMeta(
                "rpt-et-detail", "RPT_ET_DETAIL", "Báo cáo Chi tiết Phiếu Hỗ trợ eTicket", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketDetails, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("STT", "idx", 8),
                new ExportColumnDto("Chuyên viên", "agentName", 24),
                new ExportColumnDto("Phiếu tiếp nhận", "totalRecptTicket", 14),
                new ExportColumnDto("Phiếu đã xử lý", "totalProcessedTicket", 14),
                new ExportColumnDto("Tỷ lệ thành công (%)", "totalSuccess", 16),
                new ExportColumnDto("% Tiếp nhận", "percentRecptTicket", 13),
                new ExportColumnDto("% Đã xử lý", "percentProcessedTicket", 13)
            };
            map["rpt-et-kpi-agent"] = new CatalogReportMeta(
                "rpt-et-kpi-agent", "RPT_ET_KPI_AGENT", "KPI Tiếp nhận & Xử lý eTicket theo Chuyên viên", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketKpiAgents, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("STT", "idx", 8),
                new ExportColumnDto("Mã eTicket", "ticketID", 15),
                new ExportColumnDto("Tiêu đề phiếu", "ticketName", 28),
                new ExportColumnDto("Loại phiếu", "agentTicketTypeName", 16),
                new ExportColumnDto("Trạng thái", "ticketStatus", 13),
                new ExportColumnDto("Phòng ban / Đơn vị", "orgName", 18),
                new ExportColumnDto("Chuyên viên vi phạm", "violateAgentName", 20),
                new ExportColumnDto("Tiêu chí vi phạm", "violateCriteria", 16)
            };
            map["rpt-et-kpi-sla"] = new CatalogReportMeta(
                "rpt-et-kpi-sla", "RPT_ET_KPI_SLA", "Chi tiết Phiếu Vi phạm Cam kết KPI / SLA", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketKpiSlas, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã loại phiếu", "ticketType", 15),
                new ExportColumnDto("Tên loại phiếu", "agentTicketTypeName", 26),
                new ExportColumnDto("Số phiếu quá hạn", "qtyTicket", 15),
                new ExportColumnDto("Tổng phiếu cùng loại", "totalQtyTicket", 16),
                new ExportColumnDto("Tỷ trọng quá hạn (%)", "percent", 16)
            };
            map["rpt-et-overdue"] = new CatalogReportMeta(
                "rpt-et-overdue", "RPT_ET_OVERDUE", "Thống kê eTicket Quá hạn theo Loại Phiếu", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketProcessingOverdues, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã eTicket", "ticketID", 15),
                new ExportColumnDto("Tiêu đề phiếu", "ticketName", 26),
                new ExportColumnDto("Đơn vị tạo", "orgNameCreate", 18),
                new ExportColumnDto("Loại phiếu", "ticketTypeName", 16),
                new ExportColumnDto("Số vòng luân chuyển", "qtyCycle", 15),
                new ExportColumnDto("Trạng thái", "ticketStatus", 13),
                new ExportColumnDto("Thời gian treo", "processPeriod", 15),
                new ExportColumnDto("Ghi chú rủi ro", "etDescription", 26)
            };
            map["rpt-et-risk-coordinate"] = new CatalogReportMeta(
                "rpt-et-risk-coordinate", "RPT_ET_RISK_COORDINATE", "Cảnh báo Rủi ro Phối hợp Nhiều Vòng (Ping-Pong)", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEticketRiskCoordinateOrgs, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("STT", "idx", 8),
                new ExportColumnDto("Tên Đơn vị / Chi nhánh", "nntFullName", 28),
                new ExportColumnDto("Phiếu tự tạo", "totalTicketCreate", 14),
                new ExportColumnDto("Phiếu phối hợp", "totalTicketInvolved", 14),
                new ExportColumnDto("Tổng khối lượng", "totalAll", 14),
                new ExportColumnDto("Biến động (%)", "percentChange", 13)
            };
            map["rpt-et-send-org"] = new CatalogReportMeta(
                "rpt-et-send-org", "RPT_ET_SEND_ORG", "Thống kê Phiếu Khởi tạo & Liên đới theo Đơn vị", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketSendOrgs, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã Đơn vị", "srcOrgID", 13),
                new ExportColumnDto("Tên Trung tâm / Chi nhánh", "orgName", 26),
                new ExportColumnDto("Tiếp nhận", "qtyETReception", 12),
                new ExportColumnDto("Đã xử lý", "qtyETProcess", 12),
                new ExportColumnDto("Đạt SLA", "qtyETMeetSLA", 12),
                new ExportColumnDto("Tỷ lệ đạt SLA (%)", "rateETMeetSLA", 15),
                new ExportColumnDto("Chênh kỳ trước (%)", "rateETMeetSLAVsPrev", 15)
            };
            map["rpt-et-sla-org"] = new CatalogReportMeta(
                "rpt-et-sla-org", "RPT_ET_SLA_ORG", "Tỷ lệ Đạt SLA eTicket theo Đơn vị", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketSlaByOrgs, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Kỳ báo cáo", "periodLabel", 14),
                new ExportColumnDto("PH đầu TB (p)", "avgFirstResponse", 14),
                new ExportColumnDto("Xử lý nhanh nhất (p)", "minProcessTime", 16),
                new ExportColumnDto("Xử lý lâu nhất (p)", "maxProcessTime", 16),
                new ExportColumnDto("Xử lý TB (p)", "avgProcessTime", 14),
                new ExportColumnDto("Tỷ lệ đạt SLA (%)", "slaResponseRate", 15)
            };
            map["rpt-et-synthesis"] = new CatalogReportMeta(
                "rpt-et-synthesis", "RPT_ET_SYNTHESIS", "Tổng hợp Thời gian Phản hồi & Xử lý eTicket", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketSyntheses, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("STT", "idx", 8),
                new ExportColumnDto("Mã phân loại", "ticketCustomType", 16),
                new ExportColumnDto("Tên phân loại nghiệp vụ", "agentTicketCustomTypeName", 28),
                new ExportColumnDto("Tổng số phiếu", "totalETicket", 14),
                new ExportColumnDto("Tỷ trọng (%)", "percentTotal", 13)
            };
            map["rpt-et-custom-type"] = new CatalogReportMeta(
                "rpt-et-custom-type", "RPT_ET_CUSTOM_TYPE", "Cơ cấu eTicket theo Nhóm Nghiệp vụ Tùy chỉnh", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketCustomTypes, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã HO", "orgIDHO", 12),
                new ExportColumnDto("Mã loại phiếu", "ticketTypeHO", 14),
                new ExportColumnDto("Tên loại phiếu HO", "ticketTypeNameHO", 24),
                new ExportColumnDto("Tổng phiếu", "qtyTKTotal", 12),
                new ExportColumnDto("Đạt SLA", "qtyTKMeetSLA", 12),
                new ExportColumnDto("Tỷ lệ SLA (%)", "percentTKMeetSLA", 14),
                new ExportColumnDto("Đơn vị gửi", "qtyOrgCre", 12),
                new ExportColumnDto("Vòng PH TB", "qtyTKRespondRound", 12)
            };
            map["rpt-et-type-ho"] = new CatalogReportMeta(
                "rpt-et-type-ho", "RPT_ET_TYPE_HO", "Báo cáo eTicket Trụ sở chính (HO) theo Loại Phiếu", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtByTicketTypeHos, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã eTicket", "ticketID", 15),
                new ExportColumnDto("Tiêu đề phiếu", "ticketName", 28),
                new ExportColumnDto("Khách hàng", "customerName", 22),
                new ExportColumnDto("Chuyên viên", "agentName", 19),
                new ExportColumnDto("Trạng thái", "ticketStatus", 13),
                new ExportColumnDto("PH đầu (p)", "firstResTime", 11),
                new ExportColumnDto("Thực tế (p)", "processTime", 11),
                new ExportColumnDto("Cam kết (p)", "resolutionTime", 12),
                new ExportColumnDto("Mức cảnh báo", "ticketWarning", 14)
            };
            map["rpt-et-volatility"] = new CatalogReportMeta(
                "rpt-et-volatility", "RPT_ET_VOLATILITY", "Biến động Trạng thái & Tiến độ SLA eTicket", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptEtTicketVolatilities, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã eTicket", "ticketID", 15),
                new ExportColumnDto("Tiêu đề phiếu", "ticketName", 26),
                new ExportColumnDto("Đơn vị gửi", "orgNameCreate", 16),
                new ExportColumnDto("Phòng tiếp nhận", "departmentName", 16),
                new ExportColumnDto("Người xử lý", "userName", 19),
                new ExportColumnDto("Trạng thái", "ticketStatus", 12),
                new ExportColumnDto("Tình trạng nhận", "receptionStatus", 15),
                new ExportColumnDto("Thời điểm nhận", "receptionDTime", 18)
            };
            map["rpt-ticket-reception"] = new CatalogReportMeta(
                "rpt-ticket-reception", "RPT_TICKET_RECEPTION", "Theo dõi Tình trạng Tiếp nhận & Xem Phiếu", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptTicketReceptionStatuses, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã loại phiếu", "ticketType", 14),
                new ExportColumnDto("Tên loại yêu cầu", "ticketTypeName", 24),
                new ExportColumnDto("Tổng số", "qtyTotal", 11),
                new ExportColumnDto("Đang mở", "qtyOpen", 11),
                new ExportColumnDto("Đang xử lý", "qtyProcessing", 12),
                new ExportColumnDto("Đã đóng", "qtyClosed", 11),
                new ExportColumnDto("Quá hạn SLA", "qtyOverdue", 12)
            };
            map["rpt-ticket-type-synthesis"] = new CatalogReportMeta(
                "rpt-ticket-type-synthesis", "RPT_TICKET_TYPE_SYNTHESIS", "Tổng hợp Tồn đọng & Đóng Phiếu theo Loại", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptTicketTypeSyntheses, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("STT", "idx", 8),
                new ExportColumnDto("Tên chỉ tiêu chất lượng", "criteriaName", 34),
                new ExportColumnDto("Sản lượng đạt", "qtyCurrent", 14),
                new ExportColumnDto("Tỷ lệ kỳ này (%)", "rateCurrent", 15),
                new ExportColumnDto("So với kỳ trước (%)", "rateVsPrevPeriod", 16)
            };
            map["rpt-criteria-eticket"] = new CatalogReportMeta(
                "rpt-criteria-eticket", "RPT_CRITERIA_ETICKET", "Bảng Chỉ tiêu Chất lượng eTicket (KPI Scorecard)", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaEtickets, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Kỳ", "periodType", 10),
                new ExportColumnDto("Mã Đơn vị", "srcOrgID", 14),
                new ExportColumnDto("Tên Chi nhánh / Đơn vị", "orgName", 24),
                new ExportColumnDto("Khu vực", "regionName", 16),
                new ExportColumnDto("Số nhân sự", "activeAgentCount", 12),
                new ExportColumnDto("Cuộc gọi kỳ", "totalCallsMonth", 13),
                new ExportColumnDto("Nhận xét kiểm toán", "auditNote", 30)
            };
            map["rpt-criteria-org-not-relate"] = new CatalogReportMeta(
                "rpt-criteria-org-not-relate", "RPT_CRITERIA_ORG_NOT_RELATE", "Đơn vị Không Phát sinh eTicket Liên đới", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaEticketOrgNotRelateTks, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Kỳ", "periodType", 10),
                new ExportColumnDto("Mã Đơn vị", "srcOrgID", 13),
                new ExportColumnDto("Tên Đơn vị", "orgName", 24),
                new ExportColumnDto("Số phiếu vi phạm", "qtyET", 15),
                new ExportColumnDto("Tổng phiếu", "totalTickets", 12),
                new ExportColumnDto("Tỷ lệ vi phạm (%)", "violationRatePct", 15),
                new ExportColumnDto("Leo thang L2", "escalatedCount", 13),
                new ExportColumnDto("Nguyên nhân chính", "mainCause", 26)
            };
            map["rpt-criteria-org-violated"] = new CatalogReportMeta(
                "rpt-criteria-org-violated", "RPT_CRITERIA_ORG_VIOLATED", "Xếp hạng Đơn vị có Phiếu Vi phạm SLA", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaEticketOrgViolateds, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Kỳ", "periodType", 10),
                new ExportColumnDto("Chuyên viên", "userName", 22),
                new ExportColumnDto("Đơn vị / Nhóm", "departmentName", 24),
                new ExportColumnDto("Tổng cuộc gọi", "qty", 13),
                new ExportColumnDto("Thành công", "succeedQty", 12),
                new ExportColumnDto("Gọi nhỡ", "missedQty", 11),
                new ExportColumnDto("TB đàm thoại (s)", "avgTalkSeconds", 14),
                new ExportColumnDto("Tỷ lệ bắt máy (%)", "answerRatePct", 15)
            };
            map["rpt-criteria-credit-call"] = new CatalogReportMeta(
                "rpt-criteria-credit-call", "RPT_CRITERIA_CREDIT_CALL", "Chỉ tiêu Tổng đài Khối Tín dụng / Quỹ", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaCreditFundCalls, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Kỳ", "periodType", 10),
                new ExportColumnDto("Chuyên viên", "userName", 22),
                new ExportColumnDto("Phòng ban", "departmentName", 24),
                new ExportColumnDto("Tổng phiếu", "qty", 12),
                new ExportColumnDto("Đã giải quyết", "solvedQty", 13),
                new ExportColumnDto("Quá hạn", "overdueQty", 11),
                new ExportColumnDto("Đạt SLA (%)", "slaRatePct", 13),
                new ExportColumnDto("CSAT TB", "avgCsat", 11)
            };
            map["rpt-criteria-credit-eticket"] = new CatalogReportMeta(
                "rpt-criteria-credit-eticket", "RPT_CRITERIA_CREDIT_ETICKET", "Chỉ tiêu Xử lý eTicket Khối Tín dụng / Quỹ", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaCreditFundEtickets, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Đơn vị Quỹ Tín dụng", "userName", 24),
                new ExportColumnDto("Kỳ báo cáo", "periodLabel", 12),
                new ExportColumnDto("Cụm khu vực", "departmentCode", 13),
                new ExportColumnDto("Số phiếu thực tế", "qty", 14),
                new ExportColumnDto("Chỉ tiêu tháng", "targetQuota", 13),
                new ExportColumnDto("Đạt SLA (%)", "slaComplianceRate", 13),
                new ExportColumnDto("Xử lý TB (p)", "avgProcessMinutes", 13),
                new ExportColumnDto("Xếp loại", "status", 14)
            };
            map["rpt-credit-fund-ticket"] = new CatalogReportMeta(
                "rpt-credit-fund-ticket", "RPT_CREDIT_FUND_TICKET", "Thống kê eTicket theo Quỹ Tín dụng Nhân dân", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaCreditFundTickets, cols, ct));
        }
        {
            var cols = new List<ExportColumnDto>
            {
                new ExportColumnDto("Mã tài khoản", "userCode", 22),
                new ExportColumnDto("Tên tài khoản / QTDND", "userName", 24),
                new ExportColumnDto("Đơn vị chủ quản", "departmentName", 22),
                new ExportColumnDto("Phiếu đang giữ", "activeTickets", 13),
                new ExportColumnDto("CSAT TB", "avgCsat", 11),
                new ExportColumnDto("Trạng thái", "status", 12),
                new ExportColumnDto("Ngày cấp quyền", "authorizeDTimeStart", 18)
            };
            map["rpt-credit-fund-user"] = new CatalogReportMeta(
                "rpt-credit-fund-user", "RPT_CREDIT_FUND_USER", "Giám sát Tài khoản & Hiệu suất User QTDND", cols,
                (svc, ct) => svc.ReadSetRowsAsync(svc.Db.RptCriteriaCreditFundUsers, cols, ct));
        }
        return map;
    }
}