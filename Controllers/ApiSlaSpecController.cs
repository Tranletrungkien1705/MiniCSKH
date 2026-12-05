using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON SLA &amp; Đặc tính sản phẩm — port 1:1 <c>Mst_SLACustomerGroupCN</c>, <c>Mst_SLATicketCustomType</c>, <c>Mst_SpecCustomField</c>, <c>Mst_SpecUnit</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiSlaSpecController(ISlaSpecService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/sla-customer-group-cn")]
    public async Task<IActionResult> ListSlaCustomerGroups([FromQuery] string? slaid, [FromQuery] string? customerGrpCode) =>
        Ok(new { items = await svc.ListSlaCustomerGroupsAsync(slaid, customerGrpCode) });

    [HttpPost("api/v1/sla-customer-group-cn")]
    public async Task<IActionResult> AddSlaCustomerGroup([FromBody] MstSlaCustomerGroupCn? r)
    {
        var res = await svc.AddSlaCustomerGroupAsync(r ?? new MstSlaCustomerGroupCn(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/sla-customer-group-cn/{id:int}")]
    public async Task<IActionResult> DeleteSlaCustomerGroup(int id)
    {
        var res = await svc.DeleteSlaCustomerGroupAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/sla-ticket-custom-type")]
    public async Task<IActionResult> ListSlaTicketCustomTypes([FromQuery] string? slaid, [FromQuery] string? ticketCustomType) =>
        Ok(new { items = await svc.ListSlaTicketCustomTypesAsync(slaid, ticketCustomType) });

    [HttpPost("api/v1/sla-ticket-custom-type")]
    public async Task<IActionResult> AddSlaTicketCustomType([FromBody] MstSlaTicketCustomType? r)
    {
        var res = await svc.AddSlaTicketCustomTypeAsync(r ?? new MstSlaTicketCustomType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/sla-ticket-custom-type/{id:int}")]
    public async Task<IActionResult> DeleteSlaTicketCustomType(int id)
    {
        var res = await svc.DeleteSlaTicketCustomTypeAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/spec-custom-field")]
    public async Task<IActionResult> ListSpecCustomFields([FromQuery] string? code, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListSpecCustomFieldsAsync(code, flagActive) });

    [HttpPost("api/v1/spec-custom-field")]
    public async Task<IActionResult> CreateSpecCustomField([FromBody] MstSpecCustomField? r)
    {
        var res = await svc.CreateSpecCustomFieldAsync(r ?? new MstSpecCustomField(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/spec-custom-field/{code}")]
    public async Task<IActionResult> UpdateSpecCustomField(string code, [FromBody] MstSpecCustomFieldUpdateReq? r)
    {
        var res = await svc.UpdateSpecCustomFieldAsync(code, r ?? new MstSpecCustomFieldUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/spec-custom-field/{code}")]
    public async Task<IActionResult> DeleteSpecCustomField(string code)
    {
        var res = await svc.DeleteSpecCustomFieldAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/spec-unit")]
    public async Task<IActionResult> ListSpecUnits([FromQuery] string? specCode, [FromQuery] string? unitCode) =>
        Ok(new { items = await svc.ListSpecUnitsAsync(specCode, unitCode) });

    [HttpPost("api/v1/spec-unit")]
    public async Task<IActionResult> CreateSpecUnit([FromBody] MstSpecUnit? r)
    {
        var res = await svc.CreateSpecUnitAsync(r ?? new MstSpecUnit(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/spec-unit/{id:int}")]
    public async Task<IActionResult> UpdateSpecUnit(int id, [FromBody] MstSpecUnitUpdateReq? r)
    {
        var res = await svc.UpdateSpecUnitAsync(id, r ?? new MstSpecUnitUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/spec-unit/{id:int}")]
    public async Task<IActionResult> DeleteSpecUnit(int id)
    {
        var res = await svc.DeleteSpecUnitAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
