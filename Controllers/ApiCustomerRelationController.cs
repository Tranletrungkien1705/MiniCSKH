using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Liên hệ &amp; Phân nhóm Khách hàng — port 1:1 <c>Mst_CustomerContact</c>, <c>Mst_CustomerHist</c>, <c>Mst_CustomerInArea</c>, <c>Mst_CustomerInCustomerGroup</c>, <c>Mst_CustomerInPartnerType</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCustomerRelationController(ICustomerRelationService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/customer-contact")]
    public async Task<IActionResult> ListContacts([FromQuery] string? customerCodeSys, [FromQuery] string? contactName) =>
        Ok(new { items = await svc.ListContactsAsync(customerCodeSys, contactName) });

    [HttpPost("api/v1/customer-contact")]
    public async Task<IActionResult> AddContact([FromBody] MstCustomerContact? r)
    {
        var res = await svc.AddContactAsync(r ?? new MstCustomerContact(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-contact/{id:int}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var res = await svc.DeleteContactAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-hist")]
    public async Task<IActionResult> ListHists([FromQuery] string? customerCodeSys) =>
        Ok(new { items = await svc.ListHistsAsync(customerCodeSys) });

    [HttpPost("api/v1/customer-hist")]
    public async Task<IActionResult> AddHist([FromBody] MstCustomerHist? r)
    {
        var res = await svc.AddHistAsync(r ?? new MstCustomerHist(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-in-area")]
    public async Task<IActionResult> ListInAreas([FromQuery] string? customerCodeSys, [FromQuery] string? areaCode) =>
        Ok(new { items = await svc.ListInAreasAsync(customerCodeSys, areaCode) });

    [HttpPost("api/v1/customer-in-area")]
    public async Task<IActionResult> AddInArea([FromBody] MstCustomerInArea? r)
    {
        var res = await svc.AddInAreaAsync(r ?? new MstCustomerInArea(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-in-area/{id:int}")]
    public async Task<IActionResult> DeleteInArea(int id)
    {
        var res = await svc.DeleteInAreaAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-in-group")]
    public async Task<IActionResult> ListInGroups([FromQuery] string? customerCodeSys, [FromQuery] string? customerGrpCode) =>
        Ok(new { items = await svc.ListInGroupsAsync(customerCodeSys, customerGrpCode) });

    [HttpPost("api/v1/customer-in-group")]
    public async Task<IActionResult> AddInGroup([FromBody] MstCustomerInCustomerGroup? r)
    {
        var res = await svc.AddInGroupAsync(r ?? new MstCustomerInCustomerGroup(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-in-group/{id:int}")]
    public async Task<IActionResult> DeleteInGroup(int id)
    {
        var res = await svc.DeleteInGroupAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-in-partner-type")]
    public async Task<IActionResult> ListInPartnerTypes([FromQuery] string? customerCodeSys, [FromQuery] string? partnerType) =>
        Ok(new { items = await svc.ListInPartnerTypesAsync(customerCodeSys, partnerType) });

    [HttpPost("api/v1/customer-in-partner-type")]
    public async Task<IActionResult> AddInPartnerType([FromBody] MstCustomerInPartnerType? r)
    {
        var res = await svc.AddInPartnerTypeAsync(r ?? new MstCustomerInPartnerType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-in-partner-type/{id:int}")]
    public async Task<IActionResult> DeleteInPartnerType(int id)
    {
        var res = await svc.DeleteInPartnerTypeAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
