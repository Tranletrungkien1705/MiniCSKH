using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Danh mục Tài chính &amp; Giấy tờ — port 1:1 <c>Mst_CurrencyEx</c>, <c>Mst_Fund</c>, <c>Mst_GovIDType</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiFinanceGovCatalogController(IFinanceGovCatalogService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-currency-ex")]
    public async Task<IActionResult> ListCurrencyExes([FromQuery] string? currencyCode, [FromQuery] string? baseCurrencyCode) =>
        Ok(new { items = await svc.ListCurrencyExesAsync(currencyCode, baseCurrencyCode) });

    [HttpPost("api/v1/mst-currency-ex")]
    public async Task<IActionResult> CreateCurrencyEx([FromBody] MstCurrencyEx? r)
    {
        var res = await svc.CreateCurrencyExAsync(r ?? new MstCurrencyEx(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-currency-ex/{currencyCode}")]
    public async Task<IActionResult> UpdateCurrencyEx(string currencyCode, [FromBody] MstCurrencyExUpdateReq? r)
    {
        var res = await svc.UpdateCurrencyExAsync(currencyCode, r ?? new MstCurrencyExUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-currency-ex/{currencyCode}")]
    public async Task<IActionResult> DeleteCurrencyEx(string currencyCode)
    {
        var res = await svc.DeleteCurrencyExAsync(currencyCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-fund")]
    public async Task<IActionResult> ListFunds([FromQuery] string? fundCode, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListFundsAsync(fundCode, flagActive) });

    [HttpPost("api/v1/mst-fund")]
    public async Task<IActionResult> CreateFund([FromBody] MstFund? r)
    {
        var res = await svc.CreateFundAsync(r ?? new MstFund(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-fund/{fundCode}")]
    public async Task<IActionResult> UpdateFund(string fundCode, [FromBody] MstFundUpdateReq? r)
    {
        var res = await svc.UpdateFundAsync(fundCode, r ?? new MstFundUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-fund/{fundCode}")]
    public async Task<IActionResult> DeleteFund(string fundCode)
    {
        var res = await svc.DeleteFundAsync(fundCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-gov-id-type")]
    public async Task<IActionResult> ListGovIdTypes([FromQuery] string? govIdType, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListGovIdTypesAsync(govIdType, flagActive) });

    [HttpPost("api/v1/mst-gov-id-type")]
    public async Task<IActionResult> CreateGovIdType([FromBody] MstGovIdType? r)
    {
        var res = await svc.CreateGovIdTypeAsync(r ?? new MstGovIdType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-gov-id-type/{govIdType}")]
    public async Task<IActionResult> UpdateGovIdType(string govIdType, [FromBody] MstGovIdTypeUpdateReq? r)
    {
        var res = await svc.UpdateGovIdTypeAsync(govIdType, r ?? new MstGovIdTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-gov-id-type/{govIdType}")]
    public async Task<IActionResult> DeleteGovIdType(string govIdType)
    {
        var res = await svc.DeleteGovIdTypeAsync(govIdType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
