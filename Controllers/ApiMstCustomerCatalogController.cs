using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Phân loại Khách hàng — port 1:1 <c>Mst_CustomerGroup</c>, <c>Mst_CustomerSource</c>, <c>Mst_CustomerType</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiMstCustomerCatalogController(IMstCustomerCatalogService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-customer-group")]
    public async Task<IActionResult> SearchGroups([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchGroupsAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/mst-customer-group/{code}")]
    public async Task<IActionResult> GetGroup(string code)
    {
        var item = await svc.GetGroupAsync(code);
        return item == null
            ? NotFound(new { ok = false, errorCode = MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, error = $"Không tìm thấy nhóm '{code}'." })
            : Ok(item);
    }

    [HttpPost("api/v1/mst-customer-group")]
    public async Task<IActionResult> CreateGroup([FromBody] MstCustomerGroup? r)
    {
        var res = await svc.CreateGroupAsync(r ?? new MstCustomerGroup(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-customer-group/{code}")]
    public async Task<IActionResult> UpdateGroup(string code, [FromBody] MstCustomerGroupUpdateReq? r)
    {
        var res = await svc.UpdateGroupAsync(code, r ?? new MstCustomerGroupUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-group/{code}")]
    public async Task<IActionResult> DeleteGroup(string code)
    {
        var res = await svc.DeleteGroupAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-source")]
    public async Task<IActionResult> SearchSources([FromQuery] string? code, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchSourcesAsync(code, name) });

    [HttpPost("api/v1/mst-customer-source")]
    public async Task<IActionResult> CreateSource([FromBody] MstCustomerSource? r)
    {
        var res = await svc.CreateSourceAsync(r ?? new MstCustomerSource(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-customer-source/{code}")]
    public async Task<IActionResult> UpdateSource(string code, [FromBody] MstCustomerSourceUpdateReq? r)
    {
        var res = await svc.UpdateSourceAsync(code, r ?? new MstCustomerSourceUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-source/{code}")]
    public async Task<IActionResult> DeleteSource(string code)
    {
        var res = await svc.DeleteSourceAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-type")]
    public async Task<IActionResult> SearchTypes([FromQuery] string? code, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchTypesAsync(code, name) });

    [HttpPost("api/v1/mst-customer-type")]
    public async Task<IActionResult> CreateType([FromBody] MstCustomerType? r)
    {
        var res = await svc.CreateTypeAsync(r ?? new MstCustomerType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-customer-type/{code}")]
    public async Task<IActionResult> UpdateType(string code, [FromBody] MstCustomerTypeUpdateReq? r)
    {
        var res = await svc.UpdateTypeAsync(code, r ?? new MstCustomerTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-type/{code}")]
    public async Task<IActionResult> DeleteType(string code)
    {
        var res = await svc.DeleteTypeAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
