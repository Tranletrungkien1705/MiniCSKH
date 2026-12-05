using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON License &amp; Lịch sử cấp phát — port 1:1 <c>Inos_OrgLicense</c>, <c>Invoice_licenseCreHist</c>, enums <c>Inos_*</c>.</summary>
[ApiController]
[Route("api/v1/inos-license")]
[Produces("application/json")]
public class ApiInosLicenseController(IInosLicenseService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("enums")]
    public IActionResult GetEnums() => Ok(new
    {
        orderStatuses = Enum.GetValues<InosLicOrderStatuses>().Select(x => new { name = x.ToString(), value = (int)x }),
        orderTypes = Enum.GetValues<InosLicOrderTypes>().Select(x => new { name = x.ToString(), value = (int)x }),
        licenseStatuses = Enum.GetValues<InosLicenseStatuses>().Select(x => new { name = x.ToString(), value = (int)x })
    });

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? srcOrgId, [FromQuery] string? licenseCode, [FromQuery] InosLicenseStatuses? status) =>
        Ok(new { items = await svc.SearchLicensesAsync(srcOrgId, licenseCode, status) });

    [HttpGet("{licenseCode}")]
    public async Task<IActionResult> GetByCode(string licenseCode)
    {
        var item = await svc.GetLicenseByCodeAsync(licenseCode);
        return item == null ? NotFound(new { ok = false, errorCode = InosLicenseErr.OS_Inos_OrgLicense_GetAndSave, error = $"Không tìm thấy License '{licenseCode}'." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InosOrgLicense? r)
    {
        var res = await svc.CreateLicenseAsync(r ?? new InosOrgLicense(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{licenseCode}")]
    public async Task<IActionResult> Update(string licenseCode, [FromBody] InosLicenseUpdateReq? r)
    {
        var res = await svc.UpdateLicenseAsync(licenseCode, r ?? new InosLicenseUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{licenseCode}")]
    public async Task<IActionResult> Delete(string licenseCode)
    {
        var res = await svc.DeleteLicenseAsync(licenseCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("history")]
    public async Task<IActionResult> ListHistory([FromQuery] string? srcOrgId, [FromQuery] string? packageId) =>
        Ok(new { items = await svc.ListHistoryAsync(srcOrgId, packageId) });

    [HttpPost("history")]
    public async Task<IActionResult> AddHistory([FromBody] InvoiceLicenseCreHist? r)
    {
        var res = await svc.AddHistoryAsync(r ?? new InvoiceLicenseCreHist(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("history/{id:int}")]
    public async Task<IActionResult> DeleteHistory(int id)
    {
        var res = await svc.DeleteHistoryAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
