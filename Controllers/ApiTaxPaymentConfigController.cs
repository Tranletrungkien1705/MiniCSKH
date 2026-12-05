using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Thuế suất, ĐK thanh toán, Ngành nghề &amp; Cấu hình hệ thống — port 1:1 <c>Mst_VATRate</c>, <c>Mst_PaymentTerm</c>, <c>iNOS_Mst_BizField</c>, <c>Mst_Sys_Config</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiTaxPaymentConfigController(ITaxPaymentConfigService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-vat-rate")]
    public async Task<IActionResult> ListVatRates([FromQuery] string? vatRateCode, [FromQuery] string? keyword, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListVatRatesAsync(vatRateCode, keyword, flagActive) });

    [HttpGet("api/v1/mst-vat-rate/{vatRateCode}")]
    public async Task<IActionResult> GetVatRate(string vatRateCode)
    {
        var item = await svc.GetVatRateAsync(vatRateCode);
        return item == null ? NotFound(new { ok = false, errorCode = TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Get, error = $"Không tìm thấy thuế suất '{vatRateCode}'." }) : Ok(item);
    }

    [HttpPost("api/v1/mst-vat-rate")]
    public async Task<IActionResult> CreateVatRate([FromBody] MstVatRate? r)
    {
        var res = await svc.CreateVatRateAsync(r ?? new MstVatRate(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-vat-rate/{vatRateCode}")]
    public async Task<IActionResult> UpdateVatRate(string vatRateCode, [FromBody] MstVatRateUpdateReq? r)
    {
        var res = await svc.UpdateVatRateAsync(vatRateCode, r ?? new MstVatRateUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-vat-rate/{vatRateCode}")]
    public async Task<IActionResult> DeleteVatRate(string vatRateCode)
    {
        var res = await svc.DeleteVatRateAsync(vatRateCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-payment-term")]
    public async Task<IActionResult> SearchPaymentTerms([FromQuery] string? paymentTermCode, [FromQuery] string? keyword, [FromQuery] string? ptType, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchPaymentTermsAsync(paymentTermCode, keyword, ptType, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/mst-payment-term/{paymentTermCode}")]
    public async Task<IActionResult> GetPaymentTerm(string paymentTermCode)
    {
        var item = await svc.GetPaymentTermAsync(paymentTermCode);
        return item == null ? NotFound(new { ok = false, errorCode = TaxPaymentConfigErr.Mst_PaymentTerm_CheckDB_PaymentTermNotFound, error = $"Không tìm thấy ĐK thanh toán '{paymentTermCode}'." }) : Ok(item);
    }

    [HttpPost("api/v1/mst-payment-term")]
    public async Task<IActionResult> CreatePaymentTerm([FromBody] MstPaymentTerm? r)
    {
        var res = await svc.CreatePaymentTermAsync(r ?? new MstPaymentTerm(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-payment-term/{paymentTermCode}")]
    public async Task<IActionResult> UpdatePaymentTerm(string paymentTermCode, [FromBody] MstPaymentTermUpdateReq? r)
    {
        var res = await svc.UpdatePaymentTermAsync(paymentTermCode, r ?? new MstPaymentTermUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-payment-term/{paymentTermCode}")]
    public async Task<IActionResult> DeletePaymentTerm(string paymentTermCode)
    {
        var res = await svc.DeletePaymentTermAsync(paymentTermCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/inos-biz-field")]
    public async Task<IActionResult> ListBizFields([FromQuery] string? bizFieldCode, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListBizFieldsAsync(bizFieldCode, keyword) });

    [HttpPost("api/v1/inos-biz-field")]
    public async Task<IActionResult> CreateBizField([FromBody] InosMstBizField? r)
    {
        var res = await svc.CreateBizFieldAsync(r ?? new InosMstBizField(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/inos-biz-field/{bizFieldCode}")]
    public async Task<IActionResult> UpdateBizField(string bizFieldCode, [FromBody] InosMstBizFieldUpdateReq? r)
    {
        var res = await svc.UpdateBizFieldAsync(bizFieldCode, r ?? new InosMstBizFieldUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/inos-biz-field/{bizFieldCode}")]
    public async Task<IActionResult> DeleteBizField(string bizFieldCode)
    {
        var res = await svc.DeleteBizFieldAsync(bizFieldCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-sys-config")]
    public async Task<IActionResult> ListSysConfigs([FromQuery] string? networkId) =>
        Ok(new { items = await svc.ListSysConfigsAsync(networkId) });

    [HttpPut("api/v1/mst-sys-config"), HttpPost("api/v1/mst-sys-config")]
    public async Task<IActionResult> UpsertSysConfig([FromBody] MstSysConfig? r)
    {
        var res = await svc.UpsertSysConfigAsync(r ?? new MstSysConfig(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
