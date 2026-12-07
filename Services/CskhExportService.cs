using System.Globalization;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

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
    byte[] ExportTableXlsx(TableExportRequest req);
    byte[] ExportTablePdf(TableExportRequest req);
}

public sealed class CskhExportService(AppDbContext db) : ICskhExportService
{
    private static readonly string PdfFont = OperatingSystem.IsLinux() ? "DejaVu Sans" : "Arial";
    private static readonly XLColor TealBg = XLColor.FromHtml("#0F766E");
    private static readonly XLColor ZebraBg = XLColor.FromHtml("#F8FAFC");
    private static readonly XLColor BorderClr = XLColor.FromHtml("#CBD5E1");

    static CskhExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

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

        var totalEt = etickets.Count;
        var openEt = etickets.Count(t => !t.IsClosedOrCancelled);
        var solvedEt = etickets.Count(t => t.TicketStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED);
        var overdueEt = etickets.Count(t => t.FlagOutOfDate);
        var slaOkPct = totalEt > 0 ? Math.Round(((double)(totalEt - overdueEt) / totalEt) * 100.0, 1) : 100.0;
        var avgCsat = csatList.Count > 0 ? Math.Round(csatList.Average(s => s.Score), 2) : 0.0;

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(8.5f).FontColor(Color.FromHex("#0F172A")));

                page.Header().Element(c => BuildPdfHeader(c, "BÁO CÁO TỔNG HỢP CSKH & GIÁM SÁT SLA", "MiniCSKH Contact Center 360° · Tình hình tiếp nhận, xử lý eTicket, tuân thủ SLA & khách hàng"));

                page.Content().PaddingTop(10).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Row(row =>
                    {
                        row.Spacing(8);
                        KpiBox(row.RelativeItem(), "Tổng phiếu eTicket", $"{totalEt:N0} (Đang mở: {openEt})", "#0F766E");
                        KpiBox(row.RelativeItem(), "Đã giải quyết / Đóng", solvedEt.ToString("N0", CultureInfo.InvariantCulture), "#059669");
                        KpiBox(row.RelativeItem(), "Quá hạn SLA", overdueEt.ToString("N0", CultureInfo.InvariantCulture), overdueEt > 0 ? "#DC2626" : "#059669");
                        KpiBox(row.RelativeItem(), "Tỷ lệ đạt SLA", $"{slaOkPct:N1}%", "#0284C7");
                        KpiBox(row.RelativeItem(), "Khách hàng / CSAT", $"{custCount:N0} KH · {avgCsat:N1}/5★", "#B45309");
                    });

                    if (slas.Count > 0)
                    {
                        col.Item().Background(Color.FromHex("#F8FAFC")).Border(0.5f).BorderColor(Color.FromHex("#CBD5E1")).Padding(8).Text(t =>
                        {
                            t.Span("Chính sách SLA đang áp dụng: ").Bold().FontColor(Color.FromHex("#0F766E"));
                            t.Span(string.Join("   |   ", slas.Take(6).Select(s => $"{s.SLALevel}: phản hồi đầu {s.FirstResTime}p, xử lý {s.ResolutionTime}p")));
                        });
                    }

                    col.Item().Text("Danh sách Phiếu eTicket & Theo dõi SLA").Bold().FontSize(10).FontColor(Color.FromHex("#0F766E"));

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(80);
                            cols.RelativeColumn(1.8f);
                            cols.RelativeColumn(1.2f);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(72);
                            cols.RelativeColumn(1.0f);
                            cols.ConstantColumn(88);
                            cols.ConstantColumn(60);
                        });

                        table.Header(h =>
                        {
                            foreach (var hdr in new[] { "Mã Ticket", "Tiêu đề yêu cầu", "Khách hàng", "Ưu tiên", "Trạng thái", "Phụ trách", "Hạn SLA", "Đánh giá" })
                            {
                                h.Cell().Background(Color.FromHex("#0F766E")).Padding(5)
                                    .Text(hdr).FontColor(Colors.White).Bold().FontSize(8);
                            }
                        });

                        if (etickets.Count == 0)
                        {
                            table.Cell().ColumnSpan(8).Padding(12).AlignCenter().Text("Chưa có dữ liệu eTicket.").Italic().FontColor(Color.FromHex("#64748B"));
                        }

                        var topRows = etickets.Take(80).ToList();
                        for (var i = 0; i < topRows.Count; i++)
                        {
                            var t = topRows[i];
                            var bg = i % 2 == 1 ? Color.FromHex("#F8FAFC") : Colors.White;
                            foreach (var val in new[]
                            {
                                t.TicketID,
                                Truncate(t.TicketName, 60),
                                t.CustomerName ?? t.CustomerCodeSys,
                                t.TicketPriority,
                                t.TicketStatus,
                                t.AgentName ?? t.AgentCode,
                                t.TicketDeadline,
                                t.FlagOutOfDate ? "Quá hạn" : "Đúng hạn"
                            })
                            {
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Color.FromHex("#E2E8F0")).Padding(4).Text(val).FontSize(8);
                            }
                        }
                    });
                });

                page.Footer().Element(BuildPdfFooter);
            });
        });

        return doc.GeneratePdf();
    }

    public async Task<byte[]?> ExportTicketSlipPdfAsync(string id, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        var key = id.Trim();

        var et = await db.EtTickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.TicketID == key, ct);

        if (et == null && int.TryParse(key, out var etNumId))
        {
            et = await db.EtTickets.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == etNumId, ct);
        }

        if (et != null)
        {
            et.Messages = await db.EtTicketMessages.AsNoTracking()
                .Where(m => m.TicketID == et.TicketID)
                .OrderBy(m => m.Id)
                .ToListAsync(ct);
            et.Followers = await db.EtTicketFollowers.AsNoTracking()
                .Where(f => f.TicketID == et.TicketID)
                .ToListAsync(ct);
            et.AttachFiles = await db.EtTicketAttachFiles.AsNoTracking()
                .Where(a => a.TicketID == et.TicketID)
                .OrderBy(a => a.Idx)
                .ToListAsync(ct);
            return RenderEticketSlipPdf(et);
        }

        Ticket? legacy = null;
        if (int.TryParse(key, out var legId))
        {
            legacy = await db.Tickets.AsNoTracking()
                .Include(t => t.Category)
                .Include(t => t.AssignedAgent)
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == legId, ct);
        }
        legacy ??= await db.Tickets.AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Code == key, ct);

        if (legacy == null) return null;
        return RenderLegacyTicketSlipPdf(legacy);
    }

    private byte[] RenderEticketSlipPdf(EtTicket t)
    {
        var msgs = t.Messages.OrderBy(m => m.Id).Take(30).ToList();
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(9).FontColor(Color.FromHex("#0F172A")));

                page.Header().Element(c => BuildPdfHeader(c, "PHIẾU TIẾP NHẬN & XỬ LÝ eTICKET CSKH", $"Mã phiếu: {t.TicketID} · Trạng thái: {t.TicketStatus} · Ưu tiên: {t.TicketPriority}"));

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Border(0.75f).BorderColor(Color.FromHex("#CBD5E1")).Background(Color.FromHex("#F8FAFC")).Padding(10).Column(info =>
                    {
                        info.Spacing(4);
                        info.Item().Text(x => { x.Span("Tiêu đề yêu cầu: ").Bold(); x.Span(t.TicketName); });
                        info.Item().Text(x => { x.Span("Khách hàng: ").Bold(); x.Span($"{t.CustomerName ?? t.CustomerCodeSys} ({t.CustomerCode ?? t.CustomerCodeSys})"); });
                        info.Item().Text(x => { x.Span("Liên hệ: ").Bold(); x.Span($"SĐT: {t.CustomerPhoneNo ?? t.TicketPhoneNo ?? "—"}   |   Email: {t.CustomerEmail ?? "—"}"); });
                        info.Item().Text(x => { x.Span("Phân loại & Kênh: ").Bold(); x.Span($"{t.TicketType}   |   Tiếp nhận: {t.ReceptionChannel ?? "—"}   |   Nguồn: {t.TicketSource ?? "—"}"); });
                        info.Item().Text(x => { x.Span("Phòng ban & Chuyên viên: ").Bold(); x.Span($"{t.DepartmentName ?? t.DepartmentCode} · {t.AgentName ?? t.AgentCode}"); });
                        info.Item().Text(x => { x.Span("Cam kết SLA: ").Bold(); x.Span($"Mức {t.SLALevel ?? "—"}   |   Hạn xử lý: {t.TicketDeadline}   |   {(t.FlagOutOfDate ? "QUÁ HẠN SLA" : "Trong hạn")}"); });
                    });

                    if (!string.IsNullOrWhiteSpace(t.TicketDetail))
                    {
                        col.Item().Column(d =>
                        {
                            d.Item().Text("Nội dung tiếp nhận chi tiết").Bold().FontSize(10).FontColor(Color.FromHex("#0F766E"));
                            d.Item().PaddingTop(4).Border(0.5f).BorderColor(Color.FromHex("#E2E8F0")).Padding(8).Text(t.TicketDetail);
                        });
                    }

                    col.Item().Text($"Lịch sử Trao đổi & Xử lý ({msgs.Count})").Bold().FontSize(10).FontColor(Color.FromHex("#0F766E"));
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(85);
                            cols.ConstantColumn(95);
                            cols.ConstantColumn(60);
                            cols.RelativeColumn(2f);
                        });
                        table.Header(h =>
                        {
                            foreach (var hdr in new[] { "Thời gian", "Người thực hiện", "Loại", "Nội dung trao đổi" })
                                h.Cell().Background(Color.FromHex("#0F766E")).Padding(5).Text(hdr).FontColor(Colors.White).Bold().FontSize(8);
                        });
                        if (msgs.Count == 0)
                        {
                            table.Cell().ColumnSpan(4).Padding(10).AlignCenter().Text("Chưa có lịch sử trao đổi trên phiếu.").Italic().FontColor(Color.FromHex("#64748B"));
                        }
                        for (var i = 0; i < msgs.Count; i++)
                        {
                            var m = msgs[i];
                            var bg = i % 2 == 1 ? Color.FromHex("#F8FAFC") : Colors.White;
                            foreach (var val in new[] { m.CreateDTimeUTC, m.AgentName ?? m.UserId ?? "Hệ thống", m.ConvMessageType, Truncate(m.Detail, 240) })
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Color.FromHex("#E2E8F0")).Padding(4).Text(val).FontSize(8);
                        }
                    });

                    if (t.Followers.Count > 0 || t.AttachFiles.Count > 0)
                    {
                        col.Item().Background(Color.FromHex("#F8FAFC")).Border(0.5f).BorderColor(Color.FromHex("#CBD5E1")).Padding(8).Column(ext =>
                        {
                            if (t.Followers.Count > 0)
                                ext.Item().Text($"Người theo dõi: {string.Join(", ", t.Followers.Select(f => f.AgentName ?? f.AgentCode))}").FontSize(8);
                            if (t.AttachFiles.Count > 0)
                                ext.Item().Text($"Tệp đính kèm: {string.Join(", ", t.AttachFiles.Select(a => a.FileName))}").FontSize(8);
                        });
                    }

                    col.Item().PaddingTop(12).Row(sign =>
                    {
                        sign.RelativeItem().AlignCenter().Column(s =>
                        {
                            s.Item().AlignCenter().Text("CHUYÊN VIÊN TIẾP NHẬN").Bold().FontSize(8.5f);
                            s.Item().PaddingTop(24).AlignCenter().Text(t.AgentName ?? t.AgentCode).FontSize(8).FontColor(Color.FromHex("#475569"));
                        });
                        sign.RelativeItem().AlignCenter().Column(s =>
                        {
                            s.Item().AlignCenter().Text("KHÁCH HÀNG XÁC NHẬN").Bold().FontSize(8.5f);
                            s.Item().PaddingTop(24).AlignCenter().Text(t.CustomerName ?? "(Ký, ghi rõ họ tên)").FontSize(8).FontColor(Color.FromHex("#475569"));
                        });
                    });
                });

                page.Footer().Element(BuildPdfFooter);
            });
        });

        return doc.GeneratePdf();
    }

    private byte[] RenderLegacyTicketSlipPdf(Ticket t)
    {
        var comments = t.Comments.OrderBy(c => c.Id).Take(30).ToList();
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(9).FontColor(Color.FromHex("#0F172A")));

                page.Header().Element(c => BuildPdfHeader(c, "PHIẾU TIẾP NHẬN & XỬ LÝ CSKH", $"Mã phiếu: {t.Code} · Trạng thái: {t.Status} · Ưu tiên: {t.Priority}"));

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Border(0.75f).BorderColor(Color.FromHex("#CBD5E1")).Background(Color.FromHex("#F8FAFC")).Padding(10).Column(info =>
                    {
                        info.Spacing(4);
                        info.Item().Text(x => { x.Span("Tiêu đề: ").Bold(); x.Span(t.Subject); });
                        info.Item().Text(x => { x.Span("Khách hàng: ").Bold(); x.Span($"{t.CustomerName} · SĐT: {t.CustomerPhone ?? "—"} · Email: {t.CustomerEmail ?? "—"}"); });
                        info.Item().Text(x => { x.Span("Kênh / Danh mục: ").Bold(); x.Span($"{t.Channel} · {t.Category?.Name ?? "Chung"}"); });
                        info.Item().Text(x => { x.Span("Chuyên viên: ").Bold(); x.Span(t.AssignedAgent?.Name ?? "Chưa phân công"); x.Span("   |   Hạn SLA: ").Bold(); x.Span(t.DueAt?.ToString("dd/MM/yyyy HH:mm") ?? "—"); });
                    });

                    if (!string.IsNullOrWhiteSpace(t.Description))
                        col.Item().Border(0.5f).BorderColor(Color.FromHex("#E2E8F0")).Padding(8).Text(t.Description);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(95);
                            cols.ConstantColumn(95);
                            cols.RelativeColumn(2f);
                        });
                        table.Header(h =>
                        {
                            foreach (var hdr in new[] { "Thời gian", "Người ghi", "Nội dung xử lý" })
                                h.Cell().Background(Color.FromHex("#0F766E")).Padding(5).Text(hdr).FontColor(Colors.White).Bold().FontSize(8);
                        });
                        for (var i = 0; i < comments.Count; i++)
                        {
                            var cm = comments[i];
                            var bg = i % 2 == 1 ? Color.FromHex("#F8FAFC") : Colors.White;
                            foreach (var val in new[] { cm.CreatedAt.ToString("dd/MM/yyyy HH:mm"), cm.Author + (cm.IsInternal ? " (Nội bộ)" : ""), cm.Body })
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Color.FromHex("#E2E8F0")).Padding(4).Text(val).FontSize(8);
                        }
                    });
                });

                page.Footer().Element(BuildPdfFooter);
            });
        });

        return doc.GeneratePdf();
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
        var cols = ResolveColumns(req);
        var rows = req.Rows ?? [];
        var title = string.IsNullOrWhiteSpace(req.Title) ? "BÁO CÁO DỮ LIỆU MINICSKH" : req.Title.Trim();
        var subtitle = string.IsNullOrWhiteSpace(req.Subtitle) ? $"Tổng cộng {rows.Count} bản ghi" : req.Subtitle.Trim();
        var landscape = !string.Equals(req.Orientation, "portrait", StringComparison.OrdinalIgnoreCase);

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(8.5f).FontColor(Color.FromHex("#0F172A")));

                page.Header().Element(c => BuildPdfHeader(c, title, subtitle));

                page.Content().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(def =>
                    {
                        foreach (var col in cols) def.RelativeColumn(Math.Clamp(col.Width, 8, 50));
                    });

                    table.Header(h =>
                    {
                        foreach (var col in cols)
                        {
                            var txt = h.Cell().Background(Color.FromHex("#0F766E")).Padding(5).Text(col.Header).FontColor(Colors.White).Bold().FontSize(8);
                            if (string.Equals(col.Align, "right", StringComparison.OrdinalIgnoreCase)) txt.AlignRight();
                        }
                    });

                    if (rows.Count == 0)
                    {
                        table.Cell().ColumnSpan((uint)Math.Max(1, cols.Count)).Padding(14).AlignCenter()
                            .Text("Không có dữ liệu để xuất.").Italic().FontColor(Color.FromHex("#64748B"));
                    }

                    for (var i = 0; i < rows.Count; i++)
                    {
                        var bg = i % 2 == 1 ? Color.FromHex("#F8FAFC") : Colors.White;
                        for (var c = 0; c < cols.Count; c++)
                        {
                            var val = FormatVal(GetCellValue(rows[i], cols[c].Key));
                            var txt = table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Color.FromHex("#E2E8F0")).Padding(4).Text(Truncate(val, 140)).FontSize(8);
                            if (string.Equals(cols[c].Align, "right", StringComparison.OrdinalIgnoreCase)) txt.AlignRight();
                        }
                    }
                });

                page.Footer().Element(BuildPdfFooter);
            });
        });

        return doc.GeneratePdf();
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

    private static void BuildPdfHeader(IContainer container, string title, string subtitle)
    {
        container.Background(Color.FromHex("#0F766E")).Padding(10).Row(r =>
        {
            r.RelativeItem().Column(left =>
            {
                left.Item().Text(title).FontColor(Colors.White).Bold().FontSize(13);
                left.Item().PaddingTop(2).Text(subtitle).FontColor(Color.FromHex("#CCFBF1")).FontSize(8.5f);
            });
            r.ConstantItem(155).AlignRight().AlignMiddle().Column(right =>
            {
                right.Item().AlignRight().Text("MiniCSKH 360°").FontColor(Colors.White).Bold().FontSize(9);
                right.Item().AlignRight().Text($"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}").FontColor(Color.FromHex("#CCFBF1")).FontSize(7.5f);
            });
        });
    }

    private static void BuildPdfFooter(IContainer container)
    {
        container.PaddingTop(6).BorderTop(0.5f).BorderColor(Color.FromHex("#CBD5E1")).Row(row =>
        {
            row.RelativeItem().Text($"MiniCSKH · Báo cáo Chăm sóc Khách hàng & SLA ({DateTime.Now:dd/MM/yyyy HH:mm:ss})").FontSize(7.5f).FontColor(Color.FromHex("#64748B"));
            row.ConstantItem(90).AlignRight().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontSize(7.5f).FontColor(Color.FromHex("#64748B")));
                t.Span("Trang ");
                t.CurrentPageNumber();
                t.Span(" / ");
                t.TotalPages();
            });
        });
    }

    private static void KpiBox(IContainer container, string label, string value, string accentHex)
    {
        container.Border(0.75f).BorderColor(Color.FromHex("#CBD5E1")).Background(Color.FromHex("#FFFFFF")).Padding(7).Column(c =>
        {
            c.Item().Text(label).FontSize(7.5f).FontColor(Color.FromHex("#64748B"));
            c.Item().PaddingTop(2).Text(value).FontSize(11.5f).Bold().FontColor(Color.FromHex(accentHex));
        });
    }

    private static List<ExportColumnDto> ResolveColumns(TableExportRequest req)
    {
        if (req.Columns is { Count: > 0 }) return req.Columns;
        var first = req.Rows?.FirstOrDefault();
        if (first is null || first.Count == 0) return [new ExportColumnDto("Dữ liệu", "value", 25)];
        return first.Keys.Select(k => new ExportColumnDto(k, k, 22)).ToList();
    }

    private static object? GetCellValue(Dictionary<string, object?> row, string key)
    {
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
