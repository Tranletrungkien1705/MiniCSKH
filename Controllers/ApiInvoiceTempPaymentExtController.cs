using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON OS_Invoice_InvoiceTempDtl, Invoice_TempGroup, Invoice_*CustomField, Mst_Template &amp; Payment* — port 1:1.</summary>
[ApiController]
[Produces("application/json")]
public class ApiInvoiceTempPaymentExtController(IInvoiceTempPaymentExtService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/os-invoice-temp-dtl")]
    public async Task<IActionResult> ListInvoiceTempDtls([FromQuery] string? invoiceCode) =>
        Ok(new { items = await svc.ListInvoiceTempDtlsAsync(invoiceCode) });

    [HttpPost("api/v1/os-invoice-temp-dtl")]
    public async Task<IActionResult> CreateInvoiceTempDtl([FromBody] OsInvoiceInvoiceTempDtl? r)
    {
        var res = await svc.CreateInvoiceTempDtlAsync(r ?? new OsInvoiceInvoiceTempDtl(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-invoice-temp-dtl/{id:int}")]
    public async Task<IActionResult> UpdateInvoiceTempDtl(int id, [FromBody] OsInvoiceTempDtlUpdateReq? r)
    {
        var res = await svc.UpdateInvoiceTempDtlAsync(id, r ?? new OsInvoiceTempDtlUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/os-invoice-temp-dtl/{id:int}")]
    public async Task<IActionResult> DeleteInvoiceTempDtl(int id)
    {
        var res = await svc.DeleteInvoiceTempDtlAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/invoice-temp-group")]
    public async Task<IActionResult> ListTempGroups([FromQuery] string? grpCode) =>
        Ok(new { items = await svc.ListTempGroupsAsync(grpCode) });

    [HttpPost("api/v1/invoice-temp-group")]
    public async Task<IActionResult> CreateTempGroup([FromBody] InvoiceTempGroup? r)
    {
        var res = await svc.CreateTempGroupAsync(r ?? new InvoiceTempGroup());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/invoice-temp-group/{grpCode}")]
    public async Task<IActionResult> UpdateTempGroup(string grpCode, [FromBody] InvoiceTempGroupUpdateReq? r)
    {
        var res = await svc.UpdateTempGroupAsync(grpCode, r ?? new InvoiceTempGroupUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/invoice-temp-group/{grpCode}")]
    public async Task<IActionResult> DeleteTempGroup(string grpCode)
    {
        var res = await svc.DeleteTempGroupAsync(grpCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/invoice-custom-field")]
    public async Task<IActionResult> ListInvoiceCustomFields() =>
        Ok(new { items = await svc.ListInvoiceCustomFieldsAsync() });

    [HttpPost("api/v1/invoice-custom-field")]
    public async Task<IActionResult> CreateInvoiceCustomField([FromBody] InvoiceCustomField? r)
    {
        var res = await svc.CreateInvoiceCustomFieldAsync(r ?? new InvoiceCustomField());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/invoice-dtl-custom-field")]
    public async Task<IActionResult> ListInvoiceDtlCustomFields() =>
        Ok(new { items = await svc.ListInvoiceDtlCustomFieldsAsync() });

    [HttpPost("api/v1/invoice-dtl-custom-field")]
    public async Task<IActionResult> CreateInvoiceDtlCustomField([FromBody] InvoiceDtlCustomField? r)
    {
        var res = await svc.CreateInvoiceDtlCustomFieldAsync(r ?? new InvoiceDtlCustomField());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-template")]
    public async Task<IActionResult> ListTemplates([FromQuery] string? catTplType, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListTemplatesAsync(catTplType, keyword) });

    [HttpPost("api/v1/mst-template")]
    public async Task<IActionResult> CreateTemplate([FromBody] MstTemplate? r)
    {
        var res = await svc.CreateTemplateAsync(r ?? new MstTemplate(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-template/{tplCodeSys}")]
    public async Task<IActionResult> UpdateTemplate(string tplCodeSys, [FromBody] MstTemplateUpdateReq? r)
    {
        var res = await svc.UpdateTemplateAsync(tplCodeSys, r ?? new MstTemplateUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-template/{tplCodeSys}")]
    public async Task<IActionResult> DeleteTemplate(string tplCodeSys)
    {
        var res = await svc.DeleteTemplateAsync(tplCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-payment-method")]
    public async Task<IActionResult> ListPaymentMethods([FromQuery] string? code) =>
        Ok(new { items = await svc.ListPaymentMethodsAsync(code) });

    [HttpPost("api/v1/mst-payment-method")]
    public async Task<IActionResult> CreatePaymentMethod([FromBody] MstPaymentMethod? r)
    {
        var res = await svc.CreatePaymentMethodAsync(r ?? new MstPaymentMethod(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-payment-method/{code}")]
    public async Task<IActionResult> UpdatePaymentMethod(string code, [FromBody] MstPaymentMethodUpdateReq? r)
    {
        var res = await svc.UpdatePaymentMethodAsync(code, r ?? new MstPaymentMethodUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-payment-method/{code}")]
    public async Task<IActionResult> DeletePaymentMethod(string code)
    {
        var res = await svc.DeletePaymentMethodAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-pmt-method-type")]
    public async Task<IActionResult> ListPmtMethodTypes() =>
        Ok(new { items = await svc.ListPmtMethodTypesAsync() });

    [HttpPost("api/v1/mst-pmt-method-type")]
    public async Task<IActionResult> CreatePmtMethodType([FromBody] MstPmtMethodType? r)
    {
        var res = await svc.CreatePmtMethodTypeAsync(r ?? new MstPmtMethodType());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/pmt-payment-order")]
    public async Task<IActionResult> SearchPaymentOrders([FromQuery] string? pmtStatus, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchPaymentOrdersAsync(pmtStatus, keyword, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/pmt-payment-order")]
    public async Task<IActionResult> CreatePaymentOrder([FromBody] PmtPaymentOrder? r)
    {
        var res = await svc.CreatePaymentOrderAsync(r ?? new PmtPaymentOrder(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/pmt-payment-order/{pmtOrdNoSys}")]
    public async Task<IActionResult> UpdatePaymentOrder(string pmtOrdNoSys, [FromBody] PmtPaymentOrderUpdateReq? r)
    {
        var res = await svc.UpdatePaymentOrderAsync(pmtOrdNoSys, r ?? new PmtPaymentOrderUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/pmt-payment-order/{pmtOrdNoSys}")]
    public async Task<IActionResult> DeletePaymentOrder(string pmtOrdNoSys)
    {
        var res = await svc.DeletePaymentOrderAsync(pmtOrdNoSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
