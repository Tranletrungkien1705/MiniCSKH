using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Liên hệ KH (SĐT/Email/CCCD), Ảnh nhóm, NNT, Trường động, Doanh số &amp; MD_MetaColumn — port 1:1 <c>Mst_CustomerPhone</c>, <c>Mst_CustomerEmail</c>, <c>Mst_CustomerGovID</c>, <c>Mst_CustomerGroupImages</c>, <c>Mst_CustomerNNT</c>, <c>Customer_DynamicField</c>, <c>Customer_Sales</c>, <c>MD_MetaColumn</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCustomerContactExtController(ICustomerContactExtService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-customer-phone")]
    public async Task<IActionResult> ListPhones([FromQuery] string? customerCodeSys) =>
        Ok(new { items = await svc.ListPhonesAsync(customerCodeSys) });

    [HttpPost("api/v1/mst-customer-phone")]
    public async Task<IActionResult> AddPhone([FromBody] MstCustomerPhone? r)
    {
        var res = await svc.AddPhoneAsync(r ?? new MstCustomerPhone(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-phone/{id:int}")]
    public async Task<IActionResult> DeletePhone(int id)
    {
        var res = await svc.DeletePhoneAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-email")]
    public async Task<IActionResult> ListEmails([FromQuery] string? customerCodeSys) =>
        Ok(new { items = await svc.ListEmailsAsync(customerCodeSys) });

    [HttpPost("api/v1/mst-customer-email")]
    public async Task<IActionResult> AddEmail([FromBody] MstCustomerEmail? r)
    {
        var res = await svc.AddEmailAsync(r ?? new MstCustomerEmail(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-email/{id:int}")]
    public async Task<IActionResult> DeleteEmail(int id)
    {
        var res = await svc.DeleteEmailAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-gov-id")]
    public async Task<IActionResult> ListGovIds([FromQuery] string? customerCodeSys) =>
        Ok(new { items = await svc.ListGovIdsAsync(customerCodeSys) });

    [HttpPost("api/v1/mst-customer-gov-id")]
    public async Task<IActionResult> AddGovId([FromBody] MstCustomerGovId? r)
    {
        var res = await svc.AddGovIdAsync(r ?? new MstCustomerGovId(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-gov-id/{id:int}")]
    public async Task<IActionResult> DeleteGovId(int id)
    {
        var res = await svc.DeleteGovIdAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-group-images")]
    public async Task<IActionResult> ListGroupImages([FromQuery] string? grpCode) =>
        Ok(new { items = await svc.ListGroupImagesAsync(grpCode) });

    [HttpPost("api/v1/mst-customer-group-images")]
    public async Task<IActionResult> AddGroupImage([FromBody] MstCustomerGroupImage? r)
    {
        var res = await svc.AddGroupImageAsync(r ?? new MstCustomerGroupImage(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-group-images/{id:int}")]
    public async Task<IActionResult> DeleteGroupImage(int id)
    {
        var res = await svc.DeleteGroupImageAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-nnt")]
    public async Task<IActionResult> SearchCustomerNnts([FromQuery] string? code, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCustomerNntsAsync(code, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/mst-customer-nnt")]
    public async Task<IActionResult> CreateCustomerNnt([FromBody] MstCustomerNnt? r)
    {
        var res = await svc.CreateCustomerNntAsync(r ?? new MstCustomerNnt(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-customer-nnt/{code}")]
    public async Task<IActionResult> UpdateCustomerNnt(string code, [FromBody] MstCustomerNntUpdateReq? r)
    {
        var res = await svc.UpdateCustomerNntAsync(code, r ?? new MstCustomerNntUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-nnt/{code}")]
    public async Task<IActionResult> DeleteCustomerNnt(string code)
    {
        var res = await svc.DeleteCustomerNntAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-dynamic-field")]
    public async Task<IActionResult> ListDynamicFields([FromQuery] string? srcOrgId) =>
        Ok(new { items = await svc.ListDynamicFieldsAsync(srcOrgId) });

    [HttpPost("api/v1/customer-dynamic-field"), HttpPut("api/v1/customer-dynamic-field")]
    public async Task<IActionResult> UpsertDynamicField([FromBody] CustomerDynamicField? r)
    {
        var res = await svc.UpsertDynamicFieldAsync(r ?? new CustomerDynamicField(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-sales")]
    public async Task<IActionResult> ListCustomerSales([FromQuery] string? month, [FromQuery] string? customerCodeSys) =>
        Ok(new { items = await svc.ListCustomerSalesAsync(month, customerCodeSys) });

    [HttpPost("api/v1/customer-sales")]
    public async Task<IActionResult> CreateCustomerSales([FromBody] CustomerSales? r)
    {
        var res = await svc.CreateCustomerSalesAsync(r ?? new CustomerSales(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/md-meta-column")]
    public async Task<IActionResult> ListMdMetaColumns([FromQuery] string? colCodeSys) =>
        Ok(new { items = await svc.ListMdMetaColumnsAsync(colCodeSys) });

    [HttpPost("api/v1/md-meta-column")]
    public async Task<IActionResult> CreateMdMetaColumn([FromBody] MdMetaColumn? r)
    {
        var res = await svc.CreateMdMetaColumnAsync(r ?? new MdMetaColumn());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/md-meta-column/{colCodeSys}")]
    public async Task<IActionResult> UpdateMdMetaColumn(string colCodeSys, [FromBody] MdMetaColumnUpdateReq? r)
    {
        var res = await svc.UpdateMdMetaColumnAsync(colCodeSys, r ?? new MdMetaColumnUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/md-meta-column/{colCodeSys}")]
    public async Task<IActionResult> DeleteMdMetaColumn(string colCodeSys)
    {
        var res = await svc.DeleteMdMetaColumnAsync(colCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
