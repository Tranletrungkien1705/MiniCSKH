using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/export")]
public class ExportController(ICskhExportService exportSvc) : ControllerBase
{
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string PdfMime = "application/pdf";

    [HttpGet("cskh.xlsx")]
    public async Task<IActionResult> CskhXlsx(CancellationToken ct)
    {
        var bytes = await exportSvc.ExportCskhXlsxAsync(ct);
        return File(bytes, XlsxMime, $"tong-hop-cskh-sla-{DateTime.Now:yyyyMMdd-HHmm}.xlsx");
    }

    [HttpGet("cskh.pdf")]
    public async Task<IActionResult> CskhPdf(CancellationToken ct)
    {
        var bytes = await exportSvc.ExportCskhPdfAsync(ct);
        return File(bytes, PdfMime, $"bao-cao-cskh-sla-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
    }

    [HttpGet("tickets/{id}/slip.pdf")]
    public async Task<IActionResult> TicketSlipPdf(string id, CancellationToken ct)
    {
        var bytes = await exportSvc.ExportTicketSlipPdfAsync(id, ct);
        if (bytes == null) return NotFound(new { error = $"Không tìm thấy phiếu eTicket '{id}'." });
        return File(bytes, PdfMime, $"phieu-eticket-{id}.pdf");
    }

    [HttpPost("table.xlsx")]
    public IActionResult TableXlsx([FromBody] TableExportRequest req)
    {
        var bytes = exportSvc.ExportTableXlsx(req);
        return File(bytes, XlsxMime, EnsureExt(req.FileName, "du-lieu-cskh", ".xlsx"));
    }

    [HttpPost("table.pdf")]
    public IActionResult TablePdf([FromBody] TableExportRequest req)
    {
        var bytes = exportSvc.ExportTablePdf(req);
        return File(bytes, PdfMime, EnsureExt(req.FileName, "bao-cao-cskh", ".pdf"));
    }

    private static string EnsureExt(string? raw, string fallback, string ext)
    {
        var baseName = string.IsNullOrWhiteSpace(raw) ? fallback : Path.GetFileNameWithoutExtension(raw.Trim());
        return string.IsNullOrWhiteSpace(baseName) ? fallback + ext : baseName + ext;
    }
}
