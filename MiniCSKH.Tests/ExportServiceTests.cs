using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

public class ExportServiceTests
{
    private static (AppDbContext db, ICskhExportService svc, SqliteConnection conn) NewExportSvc()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new CskhExportService(db), conn);
    }

    [Fact]
    public async Task ExportCskhXlsx_ProducesValidWorkbook_WithThreeSheets()
    {
        var (db, svc, conn) = NewExportSvc();
        using (conn)
        {
            await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);
            var bytes = await svc.ExportCskhXlsxAsync();

            Assert.Equal(new byte[] { (byte)'P', (byte)'K', 0x03, 0x04 }, bytes[..4]);
            using var ms = new MemoryStream(bytes);
            using var wb = new XLWorkbook(ms);
            Assert.Equal(3, wb.Worksheets.Count);
            var ws1 = wb.Worksheet(1);
            Assert.Equal(1, ws1.SheetView.SplitRow);
            Assert.True(ws1.Cell(1, 1).Style.Font.Bold);
            Assert.True(ws1.RowsUsed().Count() > 1);
        }
    }

    [Fact]
    public async Task ExportCskhPdf_And_TicketSlipPdf_ProduceValidPdfs_And_ReturnNullIfNotFound()
    {
        var (db, svc, conn) = NewExportSvc();
        using (conn)
        {
            await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);

            var summaryPdf = await svc.ExportCskhPdfAsync();
            Assert.Equal("%PDF-", System.Text.Encoding.ASCII.GetString(summaryPdf, 0, 5));

            var ticketId = await db.EtTickets.Select(t => t.TicketID).FirstOrDefaultAsync()
                ?? (await db.Tickets.Select(t => t.Id.ToString()).FirstAsync());
            var slipPdf = await svc.ExportTicketSlipPdfAsync(ticketId);
            Assert.NotNull(slipPdf);
            Assert.Equal("%PDF-", System.Text.Encoding.ASCII.GetString(slipPdf!, 0, 5));

            var missing = await svc.ExportTicketSlipPdfAsync("ET-NOT-FOUND-999999");
            Assert.Null(missing);
        }
    }

    [Fact]
    public void ExportTable_UniversalEndpoints_ProduceValidXlsxAndPdf()
    {
        var (_, svc, conn) = NewExportSvc();
        using (conn)
        {
            var req = new TableExportRequest(
                "Bảng kiểm thử CSKH",
                "Phiếu SLA",
                "CSKHTest",
                "cskh-test.xlsx",
                [new ExportColumnDto("Mã phiếu", "code", 16), new ExportColumnDto("SL", "cnt", 12, "right")],
                [new() { ["code"] = "ET26120001", ["cnt"] = 5 }]
            );

            var xlsx = svc.ExportTableXlsx(req);
            Assert.Equal(new byte[] { (byte)'P', (byte)'K', 0x03, 0x04 }, xlsx[..4]);
            using var ms = new MemoryStream(xlsx);
            using var wb = new XLWorkbook(ms);
            Assert.Equal("ET26120001", wb.Worksheet(1).Cell(2, 1).GetString());

            var pdf = svc.ExportTablePdf(req);
            Assert.Equal("%PDF-", System.Text.Encoding.ASCII.GetString(pdf, 0, 5));
        }
    }
}
