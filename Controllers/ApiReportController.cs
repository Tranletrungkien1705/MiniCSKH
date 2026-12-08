using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Báo cáo KPI/SLA tổng hợp &amp; BI trực tuyến CSKH.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Produces("application/json")]
public class ApiReportController(IReportService svc, ISurveyAnalyticsService biSvc) : ControllerBase
{
    [HttpGet("kpi-sla")]
    public async Task<IActionResult> KpiSla([FromQuery] ReportFilter filter)
        => Ok(await svc.GetKpiSlaReportAsync(filter));

    [HttpGet("bi-overview")]
    public async Task<IActionResult> BiOverview([FromQuery] ReportFilter filter, CancellationToken ct)
        => Ok(await biSvc.GetLiveBiOverviewAsync(filter, ct));

    [HttpGet("export-csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] ReportFilter filter, [FromQuery] string scope = "eticket")
    {
        var res = await svc.ExportCsvAsync(filter, scope);
        if (!res.Ok) return StatusCode(res.HttpStatus, new { ok = false, error = res.Error });
        return File(res.Bytes, "text/csv; charset=utf-8", res.FileName);
    }
}
