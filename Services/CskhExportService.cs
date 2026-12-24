using System.Globalization;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public sealed record ExportColumnDto(string Header, string Key, int Width = 20, string? Align = null);

public sealed record TableExportRequest(
    string? Title,
    string? Subtitle,
    string? SheetName,
    string? FileName,
    List<ExportColumnDto>? Columns,
    List<Dictionary<string, object?>>? Rows,
    string? Orientation = null);

public interface ICskhExportService
{
    Task<byte[]> ExportCskhXlsxAsync(CancellationToken ct = default);
    Task<byte[]> ExportCskhPdfAsync(CancellationToken ct = default);
    Task<byte[]?> ExportTicketSlipPdfAsync(string id, CancellationToken ct = default);
    Task<byte[]?> ExportCatalogReportXlsxAsync(string reportId, CancellationToken ct = default);
    Task<byte[]?> ExportCatalogReportPdfAsync(string reportId, CancellationToken ct = default);
    byte[] ExportTableXlsx(TableExportRequest req);
    byte[] ExportTablePdf(TableExportRequest req);
}

public sealed partial class CskhExportService(AppDbContext db) : ICskhExportService
{
    private static readonly XLColor TealBg = XLColor.FromHtml("#0F766E");
    private static readonly XLColor ZebraBg = XLColor.FromHtml("#F8FAFC");
    private static readonly XLColor BorderClr = XLColor.FromHtml("#CBD5E1");

    public async Task<byte[]> ExportCskhXlsxAsync(CancellationToken ct = default)
    {
        var etickets = await db.EtTickets.AsNoTracking().OrderByDescending(t => t.Id).Take(5000).ToListAsync(ct);
        var legacyTickets = await db.Tickets.AsNoTracking().Include(t => t.Category).Include(t => t.AssignedAgent).OrderByDescending(t => t.Id).Take(2000).ToListAsync(ct);
        var mstSlas = await db.MstSlas.AsNoTracking().OrderBy(s => s.Id).ToListAsync(ct);
        var skySlas = await db.Slas.AsNoTracking().OrderBy(s => s.Id).ToListAsync(ct);
        var customers = await db.MstCustomers.AsNoTracking().OrderByDescending(c => c.Id).Take(5000).ToListAsync(ct);
        var csCustomers = await db.CsCustomers.AsNoTracking().OrderByDescending(c => c.Id).Take(2000).ToListAsync(ct);
        var contacts = await db.MstCustomerContacts.AsNoTracking().OrderByDescending(c => c.Id).Take(2000).ToListAsync(ct);

        using var wb = new XLWorkbook();

        // Sheet 1: Tickets
        var wsTickets = wb.Worksheets.Add("Phiếu eTicket CSKH");
        var tkHeaders = new (string Title, double Width)[]
        {
            ("Mã Ticket", 18), ("Tiêu đề yêu cầu", 36), ("Loại", 14), ("Ưu tiên", 12),
            ("Trạng thái", 14), ("Kênh tiếp nhận", 14), ("Mã KH", 16), ("Tên khách hàng", 26),
            ("SĐT KH", 15), ("Email KH", 24), ("Phòng ban", 16), ("Chuyên viên", 22),
            ("Mức SLA", 12), ("Hạn SLA", 19), ("Quá hạn", 11), ("Ngày tạo", 19)
        };
        WriteHeaderRow(wsTickets, tkHeaders);

        var rowIdx = 2;
        foreach (var t in etickets)
        {
            wsTickets.Cell(rowIdx, 1).Value = t.TicketID;
            wsTickets.Cell(rowIdx, 2).Value = t.TicketName;
            wsTickets.Cell(rowIdx, 3).Value = t.TicketType;
            wsTickets.Cell(rowIdx, 4).Value = t.TicketPriority;
            wsTickets.Cell(rowIdx, 5).Value = t.TicketStatus;
            wsTickets.Cell(rowIdx, 6).Value = t.ReceptionChannel ?? t.ContactChannel ?? "";
            wsTickets.Cell(rowIdx, 7).Value = t.CustomerCode ?? t.CustomerCodeSys;
            wsTickets.Cell(rowIdx, 8).Value = t.CustomerName ?? "";
            wsTickets.Cell(rowIdx, 9).Value = t.CustomerPhoneNo ?? t.TicketPhoneNo ?? "";
            wsTickets.Cell(rowIdx, 10).Value = t.CustomerEmail ?? "";
            wsTickets.Cell(rowIdx, 11).Value = t.DepartmentName ?? t.DepartmentCode;
            wsTickets.Cell(rowIdx, 12).Value = t.AgentName ?? t.AgentCode;
            wsTickets.Cell(rowIdx, 13).Value = t.SLALevel ?? "";
            wsTickets.Cell(rowIdx, 14).Value = t.TicketDeadline;
            wsTickets.Cell(rowIdx, 15).Value = t.FlagOutOfDate ? "Quá hạn" : "Trong hạn";
            wsTickets.Cell(rowIdx, 16).Value = t.CreateDTimeUTC;
            StyleDataRow(wsTickets, rowIdx, tkHeaders.Length, rowIdx % 2 == 1);
            rowIdx++;
        }
        foreach (var lt in legacyTickets)
        {
            wsTickets.Cell(rowIdx, 1).Value = lt.Code;
            wsTickets.Cell(rowIdx, 2).Value = lt.Subject;
            wsTickets.Cell(rowIdx, 3).Value = lt.Category?.Name ?? "Nhanh";
            wsTickets.Cell(rowIdx, 4).Value = lt.Priority.ToString();
            wsTickets.Cell(rowIdx, 5).Value = lt.Status.ToString();
            wsTickets.Cell(rowIdx, 6).Value = lt.Channel.ToString();
            wsTickets.Cell(rowIdx, 7).Value = $"TK-{lt.Id}";
            wsTickets.Cell(rowIdx, 8).Value = lt.CustomerName;
            wsTickets.Cell(rowIdx, 9).Value = lt.CustomerPhone ?? "";
            wsTickets.Cell(rowIdx, 10).Value = lt.CustomerEmail ?? "";
            wsTickets.Cell(rowIdx, 11).Value = lt.AssignedAgent?.DepartmentCode ?? "CSKH";
            wsTickets.Cell(rowIdx, 12).Value = lt.AssignedAgent?.Name ?? "Chưa gán";
            wsTickets.Cell(rowIdx, 13).Value = lt.Category != null ? $"{lt.Category.SlaHours}h" : "—";
            wsTickets.Cell(rowIdx, 14).Value = lt.DueAt?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "—";
            wsTickets.Cell(rowIdx, 15).Value = lt.IsOverdue ? "Quá hạn" : "Trong hạn";
            wsTickets.Cell(rowIdx, 16).Value = lt.CreatedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            StyleDataRow(wsTickets, rowIdx, tkHeaders.Length, rowIdx % 2 == 1);
            rowIdx++;
        }

        // Sheet 2: SLA
        var wsSla = wb.Worksheets.Add("Cấu hình SLA");
        var slaHeaders = new (string Title, double Width)[]
        {
            ("Nguồn SLA", 16), ("Mã SLA", 18), ("Mức SLA", 16), ("Mô tả", 36),
            ("Phản hồi đầu (phút)", 20), ("Phản hồi tiếp (phút)", 20), ("Cam kết xử lý (phút)", 22), ("Trạng thái", 15)
        };
        WriteHeaderRow(wsSla, slaHeaders);
        var sRow = 2;
        foreach (var s in mstSlas)
        {
            wsSla.Cell(sRow, 1).Value = "Mst_SLA";
            wsSla.Cell(sRow, 2).Value = s.SLAID;
            wsSla.Cell(sRow, 3).Value = s.SLALevel;
            wsSla.Cell(sRow, 4).Value = s.SLADesc ?? "";
            wsSla.Cell(sRow, 5).Value = s.FirstResTime;
            wsSla.Cell(sRow, 6).Value = s.EveryResTime;
            wsSla.Cell(sRow, 7).Value = s.ResolutionTime;
            wsSla.Cell(sRow, 8).Value = s.SLAStatus == "1" ? "Hoạt động" : "Ngưng";
            StyleDataRow(wsSla, sRow, slaHeaders.Length, sRow % 2 == 1);
            sRow++;
        }
        foreach (var s in skySlas)
        {
            wsSla.Cell(sRow, 1).Value = "SkyCS SLA";
            wsSla.Cell(sRow, 2).Value = $"SLA-{s.Id}";
            wsSla.Cell(sRow, 3).Value = s.Level;
            wsSla.Cell(sRow, 4).Value = s.Description;
            wsSla.Cell(sRow, 5).Value = s.FirstResponseTime;
            wsSla.Cell(sRow, 6).Value = s.EveryResponseTime;
            wsSla.Cell(sRow, 7).Value = s.ResolutionTime;
            wsSla.Cell(sRow, 8).Value = s.IsActive ? "Hoạt động" : "Ngưng";
            StyleDataRow(wsSla, sRow, slaHeaders.Length, sRow % 2 == 1);
            sRow++;
        }

        // Sheet 3: Customers & Contacts
        var wsCust = wb.Worksheets.Add("Khách hàng & Liên hệ");
        var custHeaders = new (string Title, double Width)[]
        {
            ("Phân loại", 16), ("Mã KH", 18), ("Tên khách hàng / Liên hệ", 28),
            ("SĐT", 16), ("Email", 24), ("Địa chỉ / KH chính", 34), ("Trạng thái", 16), ("Ngày tạo", 19)
        };
        WriteHeaderRow(wsCust, custHeaders);
        var cRow = 2;
        foreach (var c in customers)
        {
            wsCust.Cell(cRow, 1).Value = "Khách hàng 360";
            wsCust.Cell(cRow, 2).Value = c.CustomerCode;
            wsCust.Cell(cRow, 3).Value = c.CustomerName;
            wsCust.Cell(cRow, 4).Value = c.Phone ?? "";
            wsCust.Cell(cRow, 5).Value = c.Email ?? "";
            wsCust.Cell(cRow, 6).Value = c.Address ?? "";
            wsCust.Cell(cRow, 7).Value = c.StatusText;
            wsCust.Cell(cRow, 8).Value = c.CreatedDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            StyleDataRow(wsCust, cRow, custHeaders.Length, cRow % 2 == 1);
            cRow++;
        }
        foreach (var c in csCustomers)
        {
            wsCust.Cell(cRow, 1).Value = "KH Hội thoại";
            wsCust.Cell(cRow, 2).Value = c.Code ?? $"CS-{c.Id}";
            wsCust.Cell(cRow, 3).Value = c.Name;
            wsCust.Cell(cRow, 4).Value = c.PhoneNo ?? "";
            wsCust.Cell(cRow, 5).Value = c.Email ?? "";
            wsCust.Cell(cRow, 6).Value = c.Address ?? "";
            wsCust.Cell(cRow, 7).Value = "Hoạt động";
            wsCust.Cell(cRow, 8).Value = "—";
            StyleDataRow(wsCust, cRow, custHeaders.Length, cRow % 2 == 1);
            cRow++;
        }
        foreach (var ctRow in contacts)
        {
            wsCust.Cell(cRow, 1).Value = "Người liên hệ";
            wsCust.Cell(cRow, 2).Value = ctRow.mcc_CustomerCode ?? ctRow.CustomerCodeSysContact;
            wsCust.Cell(cRow, 3).Value = ctRow.mcc_CustomerName ?? ctRow.CustomerCodeSysContact;
            wsCust.Cell(cRow, 4).Value = "—";
            wsCust.Cell(cRow, 5).Value = "—";
            wsCust.Cell(cRow, 6).Value = $"Thuộc KH: {ctRow.CustomerCodeSys}";
            wsCust.Cell(cRow, 7).Value = ctRow.FlagActive == "1" ? "Hoạt động" : "Ngưng";
            wsCust.Cell(cRow, 8).Value = ctRow.LogLUDTimeUTC ?? "—";
            StyleDataRow(wsCust, cRow, custHeaders.Length, cRow % 2 == 1);
            cRow++;
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public async Task<byte[]> ExportCskhPdfAsync(CancellationToken ct = default)
    {
        var etickets = await db.EtTickets.AsNoTracking().OrderByDescending(t => t.Id).Take(300).ToListAsync(ct);
        var slas = await db.MstSlas.AsNoTracking().OrderBy(s => s.Id).ToListAsync(ct);
        var custCount = await db.MstCustomers.AsNoTracking().CountAsync(ct);
        var csatList = await db.Surveys.AsNoTracking().Where(s => s.RespondedAt != null).ToListAsync(ct);
        var tokenCsat = await db.CpnSurveyTokens.AsNoTracking().Where(s => s.Status == "RESPONDED" && s.CsatScore > 0).ToListAsync(ct);

        var totalEt = etickets.Count;
        var openEt = etickets.Count(t => !t.IsClosedOrCancelled);
        var solvedEt = etickets.Count(t => t.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED);
        var overdueEt = etickets.Count(t => t.FlagOutOfDate);
        var slaOkPct = totalEt > 0 ? Math.Round(((double)(totalEt - overdueEt) / totalEt) * 100.0, 1) : 100.0;
        var allScores = csatList.Select(s => (double)s.Score).Concat(tokenCsat.Select(s => (double)s.CsatScore)).ToList();
        var avgCsat = allScores.Count > 0 ? Math.Round(allScores.Average(), 2) : 0.0;

        using var pdf = new CskhLowMemPdfWriter(
            "VINACORE CSKH 360°",
            "BÁO CÁO TỔNG HỢP CSKH & GIÁM SÁT SLA",
            "Tình hình tiếp nhận, xử lý eTicket, tuân thủ SLA & chất lượng phục vụ khách hàng",
            $"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"VinaCore CSKH · Báo cáo Chăm sóc Khách hàng & SLA ({DateTime.Now:dd/MM/yyyy HH:mm:ss})",
            landscape: true);

        pdf.AddKpiRow(
        [
            ("Tổng phiếu eTicket", $"{totalEt:N0} (Mở: {openEt})"),
            ("Đã giải quyết / Đóng", solvedEt.ToString("N0", CultureInfo.InvariantCulture)),
            ("Quá hạn SLA", overdueEt.ToString("N0", CultureInfo.InvariantCulture)),
            ("Tỷ lệ đạt SLA", $"{slaOkPct:N1}%"),
            ("Khách hàng / CSAT", $"{custCount:N0} KH · {avgCsat:N1}/5★")
        ]);

        if (slas.Count > 0)
        {
            pdf.AddNoteBox(
                "Chính sách SLA đang áp dụng",
                string.Join("   |   ", slas.Take(6).Select(s => $"{s.SLALevel}: phản hồi đầu {s.FirstResTime}p, xử lý {s.ResolutionTime}p")));
        }

        pdf.AddSectionHeading("Danh sách Phiếu eTicket & Theo dõi SLA");
        var headers = new[] { "Mã Ticket", "Tiêu đề yêu cầu", "Khách hàng", "Ưu tiên", "Trạng thái", "Phụ trách", "Hạn SLA", "Đánh giá" };
        var weights = new[] { 1.1, 2.2, 1.4, 0.8, 1.0, 1.2, 1.1, 0.9 };
        var rows = etickets.Take(80).Select(t => (IReadOnlyList<string>)new[]
        {
            t.TicketID,
            Truncate(t.TicketName, 55),
            t.CustomerName ?? t.CustomerCodeSys,
            t.TicketPriority,
            t.TicketStatus,
            t.AgentName ?? t.AgentCode,
            t.TicketDeadline,
            t.FlagOutOfDate ? "Quá hạn" : "Đúng hạn"
        }).ToList();

        pdf.AddTable(headers, weights, rows, "Chưa có dữ liệu eTicket.");
        return pdf.Finish();
    }

    public async Task<byte[]?> ExportTicketSlipPdfAsync(string id, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        var key = id.Trim();

        var et = await db.EtTickets.AsNoTracking().FirstOrDefaultAsync(t => t.TicketID == key, ct);
        if (et == null && int.TryParse(key, out var etNumId))
            et = await db.EtTickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == etNumId, ct);

        if (et != null)
        {
            et.Messages = await db.EtTicketMessages.AsNoTracking()
                .Where(m => m.TicketID == et.TicketID).OrderBy(m => m.Id).ToListAsync(ct);
            et.Followers = await db.EtTicketFollowers.AsNoTracking()
                .Where(f => f.TicketID == et.TicketID).ToListAsync(ct);
            et.AttachFiles = await db.EtTicketAttachFiles.AsNoTracking()
                .Where(a => a.TicketID == et.TicketID).OrderBy(a => a.Idx).ToListAsync(ct);
            return RenderEticketSlipPdf(et);
        }

        Ticket? legacy = null;
        if (int.TryParse(key, out var legId))
        {
            legacy = await db.Tickets.AsNoTracking()
                .Include(t => t.Category).Include(t => t.AssignedAgent).Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == legId, ct);
        }
        legacy ??= await db.Tickets.AsNoTracking()
            .Include(t => t.Category).Include(t => t.AssignedAgent).Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Code == key, ct);

        return legacy == null ? null : RenderLegacyTicketSlipPdf(legacy);
    }

    private static byte[] RenderEticketSlipPdf(EtTicket t)
    {
        var msgs = t.Messages.OrderBy(m => m.Id).Take(30).ToList();
        using var pdf = new CskhLowMemPdfWriter(
            "VINACORE CSKH 360°",
            "PHIẾU TIẾP NHẬN & XỬ LÝ eTICKET CSKH",
            $"Mã phiếu: {t.TicketID} · Trạng thái: {t.TicketStatus} · Ưu tiên: {t.TicketPriority}",
            $"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"VinaCore CSKH · Phiếu {t.TicketID} ({DateTime.Now:dd/MM/yyyy HH:mm:ss})",
            landscape: false);

        pdf.AddKeyValueGrid(
        [
            ("Tiêu đề yêu cầu", t.TicketName),
            ("Khách hàng", $"{t.CustomerName ?? t.CustomerCodeSys} ({t.CustomerCode ?? t.CustomerCodeSys})"),
            ("Liên hệ", $"SĐT: {t.CustomerPhoneNo ?? t.TicketPhoneNo ?? "—"} | Email: {t.CustomerEmail ?? "—"}"),
            ("Phân loại & Kênh", $"{t.TicketType} | Kênh: {t.ReceptionChannel ?? "—"} | Nguồn: {t.TicketSource ?? "—"}"),
            ("Phòng ban & Chuyên viên", $"{t.DepartmentName ?? t.DepartmentCode} · {t.AgentName ?? t.AgentCode}"),
            ("Cam kết SLA", $"Mức {t.SLALevel ?? "—"} | Hạn: {t.TicketDeadline} | {(t.FlagOutOfDate ? "QUÁ HẠN SLA" : "Trong hạn")}"),
            ("Mã giải pháp / Nguyên nhân", $"{t.ResolutionCode ?? "—"} / {t.RootCauseCode ?? "—"}"),
            ("Tạm dừng SLA / Mở lại", $"Pause: {t.SlaPausedMinutes}p | Reopen: {t.ReopenCount} | Escalate: L{t.EscalationLevel}")
        ]);

        if (!string.IsNullOrWhiteSpace(t.TicketDetail))
            pdf.AddNoteBox("Nội dung tiếp nhận chi tiết", t.TicketDetail);

        pdf.AddSectionHeading($"Lịch sử Trao đổi & Xử lý ({msgs.Count})");
        var headers = new[] { "Thời gian", "Người thực hiện", "Loại", "Nội dung trao đổi" };
        var weights = new[] { 1.1, 1.2, 0.7, 2.5 };
        var rows = msgs.Select(m => (IReadOnlyList<string>)new[]
        {
            m.CreateDTimeUTC,
            m.AgentName ?? m.UserId ?? "Hệ thống",
            m.ConvMessageType,
            Truncate(m.Detail, 200)
        }).ToList();
        pdf.AddTable(headers, weights, rows, "Chưa có lịch sử trao đổi trên phiếu.");

        if (t.Followers.Count > 0 || t.AttachFiles.Count > 0)
        {
            var extra = string.Join("  |  ", new[]
            {
                t.Followers.Count > 0 ? $"Người theo dõi: {string.Join(", ", t.Followers.Select(f => f.AgentName ?? f.AgentCode))}" : "",
                t.AttachFiles.Count > 0 ? $"Tệp đính kèm: {string.Join(", ", t.AttachFiles.Select(a => a.FileName))}" : ""
            }.Where(x => !string.IsNullOrEmpty(x)));
            pdf.AddNoteBox("Thông tin bổ sung", extra);
        }

        pdf.AddSignatureRow("CHUYÊN VIÊN TIẾP NHẬN", t.AgentName ?? t.AgentCode, "KHÁCH HÀNG XÁC NHẬN", t.CustomerName ?? "(Khách hàng)");
        return pdf.Finish();
    }

    private static byte[] RenderLegacyTicketSlipPdf(Ticket t)
    {
        var comments = t.Comments.OrderBy(c => c.Id).Take(30).ToList();
        using var pdf = new CskhLowMemPdfWriter(
            "VINACORE CSKH 360°",
            "PHIẾU TIẾP NHẬN & XỬ LÝ CSKH",
            $"Mã phiếu: {t.Code} · Trạng thái: {t.Status} · Ưu tiên: {t.Priority}",
            $"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"VinaCore CSKH · Phiếu {t.Code}",
            landscape: false);

        pdf.AddKeyValueGrid(
        [
            ("Tiêu đề", t.Subject),
            ("Khách hàng", $"{t.CustomerName} · SĐT: {t.CustomerPhone ?? "—"} · Email: {t.CustomerEmail ?? "—"}"),
            ("Kênh / Danh mục", $"{t.Channel} · {t.Category?.Name ?? "Chung"}"),
            ("Chuyên viên / Hạn SLA", $"{t.AssignedAgent?.Name ?? "Chưa phân công"} | {t.DueAt?.ToString("dd/MM/yyyy HH:mm") ?? "—"}")
        ]);

        if (!string.IsNullOrWhiteSpace(t.Description))
            pdf.AddNoteBox("Mô tả", t.Description);

        pdf.AddSectionHeading($"Lịch sử xử lý ({comments.Count})");
        var rows = comments.Select(cm => (IReadOnlyList<string>)new[]
        {
            cm.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
            cm.Author + (cm.IsInternal ? " (Nội bộ)" : ""),
            cm.Body
        }).ToList();
        pdf.AddTable(["Thời gian", "Người ghi", "Nội dung xử lý"], [1.0, 1.1, 2.4], rows, "Chưa có ghi chú.");
        return pdf.Finish();
    }

    public byte[] ExportTableXlsx(TableExportRequest req)
    {
        var cols = ResolveColumns(req);
        var rows = req.Rows ?? [];
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(SanitizeSheetName(string.IsNullOrWhiteSpace(req.SheetName) ? "Dữ liệu" : req.SheetName));
        var headers = cols.Select(c => (c.Header, (double)Math.Clamp(c.Width, 10, 65))).ToArray();
        WriteHeaderRow(ws, headers);

        for (var i = 0; i < rows.Count; i++)
        {
            var r = i + 2;
            for (var c = 0; c < cols.Count; c++)
                SetCellValue(ws.Cell(r, c + 1), GetCellValue(rows[i], cols[c].Key));
            StyleDataRow(ws, r, cols.Count, i % 2 == 1);
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportTablePdf(TableExportRequest req)
    {
        var cols = ResolveColumns(req).Take(12).ToList();
        var rows = req.Rows ?? [];
        var title = string.IsNullOrWhiteSpace(req.Title) ? "BÁO CÁO DỮ LIỆU CSKH" : req.Title.Trim();
        var subtitle = string.IsNullOrWhiteSpace(req.Subtitle) ? $"Tổng cộng {rows.Count} bản ghi" : req.Subtitle.Trim();
        var landscape = !string.Equals(req.Orientation, "portrait", StringComparison.OrdinalIgnoreCase);

        using var pdf = new CskhLowMemPdfWriter(
            "VINACORE CSKH 360°",
            title,
            subtitle,
            $"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"VinaCore CSKH · {title}",
            landscape);

        var headers = cols.Select(c => c.Header).ToList();
        var weights = cols.Select(c => (double)Math.Clamp(c.Width, 8, 45)).ToList();
        var data = rows.Select(r => (IReadOnlyList<string>)cols.Select(c => Truncate(FormatVal(GetCellValue(r, c.Key)), 120)).ToList()).ToList();

        pdf.AddTable(headers, weights, data, "Không có dữ liệu để xuất.");
        return pdf.Finish();
    }

    private static void WriteHeaderRow(IXLWorksheet ws, (string Title, double Width)[] headers)
    {
        ws.SheetView.FreezeRows(1);
        ws.Row(1).Height = 24;
        for (var i = 0; i < headers.Length; i++)
        {
            var colIdx = i + 1;
            ws.Column(colIdx).Width = headers[i].Width;
            var cell = ws.Cell(1, colIdx);
            cell.Value = headers[i].Title;
            cell.Style.Fill.BackgroundColor = TealBg;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.OutsideBorderColor = BorderClr;
        }
    }

    private static void StyleDataRow(IXLWorksheet ws, int row, int colCount, bool zebra)
    {
        for (var c = 1; c <= colCount; c++)
        {
            var cell = ws.Cell(row, c);
            if (zebra) cell.Style.Fill.BackgroundColor = ZebraBg;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.BottomBorderColor = BorderClr;
        }
    }

    private static List<ExportColumnDto> ResolveColumns(TableExportRequest req)
    {
        if (req.Columns is { Count: > 0 }) return req.Columns;
        var first = req.Rows?.FirstOrDefault();
        if (first is null || first.Count == 0) return [new ExportColumnDto("Dữ liệu", "value", 25)];
        return first.Keys
            .Where(k => !k.Contains("Json", StringComparison.OrdinalIgnoreCase) && !string.Equals(k, "orgId", StringComparison.OrdinalIgnoreCase))
            .Select(k => new ExportColumnDto(k, k, 22))
            .ToList();
    }

    private static object? GetCellValue(Dictionary<string, object?>? row, string key)
    {
        if (row is null) return null;
        if (row.TryGetValue(key, out var val)) return val;
        foreach (var kv in row)
            if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase)) return kv.Value;
        return null;
    }

    private static void SetCellValue(IXLCell cell, object? raw)
    {
        if (raw is null) { cell.Value = ""; return; }
        if (raw is System.Text.Json.JsonElement je)
        {
            switch (je.ValueKind)
            {
                case System.Text.Json.JsonValueKind.Number when je.TryGetDouble(out var d): cell.Value = d; return;
                case System.Text.Json.JsonValueKind.True: cell.Value = "Có"; return;
                case System.Text.Json.JsonValueKind.False: cell.Value = "Không"; return;
                case System.Text.Json.JsonValueKind.Null:
                case System.Text.Json.JsonValueKind.Undefined: cell.Value = ""; return;
                default: cell.Value = Truncate(je.ToString(), 500); return;
            }
        }
        if (raw is int iv) { cell.Value = iv; return; }
        if (raw is long lv) { cell.Value = lv; return; }
        if (raw is decimal mv) { cell.Value = mv; return; }
        if (raw is double dv) { cell.Value = dv; return; }
        if (raw is bool bv) { cell.Value = bv ? "Có" : "Không"; return; }
        cell.Value = Truncate(raw.ToString() ?? "", 500);
    }

    private static string FormatVal(object? raw)
    {
        if (raw is null) return "—";
        if (raw is System.Text.Json.JsonElement je)
        {
            return je.ValueKind switch
            {
                System.Text.Json.JsonValueKind.Null or System.Text.Json.JsonValueKind.Undefined => "—",
                System.Text.Json.JsonValueKind.True => "Có",
                System.Text.Json.JsonValueKind.False => "Không",
                _ => je.ToString()
            };
        }
        if (raw is bool b) return b ? "Có" : "Không";
        return raw.ToString() ?? "—";
    }

    private static string Truncate(string? s, int max) => string.IsNullOrEmpty(s) ? "" : (s.Length <= max ? s : s[..max] + "…");
    private static string SanitizeSheetName(string name)
    {
        foreach (var ch in new[] { ':', '\\', '/', '?', '*', '[', ']' }) name = name.Replace(ch, '_');
        return name.Length > 31 ? name[..31] : name;
    }
}
