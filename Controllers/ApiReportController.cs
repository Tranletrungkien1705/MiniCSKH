using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Báo cáo KPI/SLA tổng hợp CSKH — port 1:1 ReportController.cs (ET_Ticket & Conversation).
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Produces("application/json")]
public class ApiReportController(IReportService svc) : ControllerBase
{
    [HttpGet("kpi-sla")]
    public async Task<IActionResult> KpiSla([FromQuery] ReportFilter filter)
        => Ok(await svc.GetKpiSlaReportAsync(filter));

    [HttpGet("export-csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] ReportFilter filter, [FromQuery] string scope = "eticket")
    {
        var res = await svc.ExportCsvAsync(filter, scope);
        if (!res.Ok) return StatusCode(res.HttpStatus, new { ok = false, error = res.Error });
        return File(res.Bytes, "text/csv; charset=utf-8", res.FileName);
    }
}
