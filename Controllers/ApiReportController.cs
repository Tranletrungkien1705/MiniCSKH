using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Báo cáo KPI/SLA tổng hợp &amp; BI trực tuyến CSKH.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Produces("application/json")]
public class ApiReportController(IReportService svc, ISurveyAnalyticsService biSvc, ICskhExportService exportSvc) : ControllerBase
{
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string PdfMime = "application/pdf";

    [HttpGet("kpi-sla")]
    public async Task<IActionResult> KpiSla([FromQuery] ReportFilter filter)
        => Ok(await svc.GetKpiSlaReportAsync(filter));

    [HttpGet("bi-overview")]
    public async Task<IActionResult> BiOverview([FromQuery] ReportFilter filter, CancellationToken ct)
        => Ok(await biSvc.GetLiveBiOverviewAsync(filter, ct));

    [HttpGet("catalog/{reportId}/export.xlsx")]
    public async Task<IActionResult> ExportCatalogXlsx(string reportId, CancellationToken ct)
    {
        var bytes = await exportSvc.ExportCatalogReportXlsxAsync(reportId, ct);
        if (bytes == null) return NotFound(new { ok = false, error = $"Không tìm thấy báo cáo '{reportId}'." });
        return File(bytes, XlsxMime, $"{reportId}.xlsx");
    }

    [HttpGet("catalog/{reportId}/export.pdf")]
    public async Task<IActionResult> ExportCatalogPdf(string reportId, CancellationToken ct)
    {
        var bytes = await exportSvc.ExportCatalogReportPdfAsync(reportId, ct);
        if (bytes == null) return NotFound(new { ok = false, error = $"Không tìm thấy báo cáo '{reportId}'." });
        return File(bytes, PdfMime, $"{reportId}.pdf");
    }

    [HttpGet("export-csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] ReportFilter filter, [FromQuery] string scope = "eticket")
    {
        var res = await svc.ExportCsvAsync(filter, scope);
        if (!res.Ok) return StatusCode(res.HttpStatus, new { ok = false, error = res.Error });
        return File(res.Bytes, "text/csv; charset=utf-8", res.FileName);
    }
}
