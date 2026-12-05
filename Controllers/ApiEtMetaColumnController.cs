using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Cột động &amp; Kiểu dữ liệu eTicket — port 1:1 <c>ET_DynamicColumns</c>, <c>ET_MetaColumnDataType</c>, <c>ET_MetaColumnOperatorType</c>, <c>ET_OptionValue</c>.</summary>
[ApiController]
[Route("api/v1/et-meta-column")]
[Produces("application/json")]
public class ApiEtMetaColumnController(IEtMetaColumnService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("dynamic")]
    public async Task<IActionResult> ListDynamic([FromQuery] string? ticketId, [FromQuery] string? colCfgCode) =>
        Ok(new { items = await svc.ListDynamicColumnsAsync(ticketId, colCfgCode) });

    [HttpPost("dynamic")]
    public async Task<IActionResult> UpsertDynamic([FromBody] EtDynamicColumn? r)
    {
        var res = await svc.UpsertDynamicColumnAsync(r ?? new EtDynamicColumn(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("dynamic/batch")]
    public async Task<IActionResult> SaveDynamicBatch([FromBody] EtDynamicColBatchReq? r)
    {
        var res = await svc.SaveDynamicColumnsBatchAsync(r ?? new EtDynamicColBatchReq(""), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, items = res.Items }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("dynamic/{id:int}")]
    public async Task<IActionResult> DeleteDynamic(int id)
    {
        var res = await svc.DeleteDynamicColumnAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("data-types")]
    public async Task<IActionResult> ListDataTypes([FromQuery] string? colDataType, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListDataTypesAsync(colDataType, flagActive) });

    [HttpPost("data-types")]
    public async Task<IActionResult> CreateDataType([FromBody] EtMetaColumnDataType? r)
    {
        var res = await svc.CreateDataTypeAsync(r ?? new EtMetaColumnDataType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("data-types/{colDataType}")]
    public async Task<IActionResult> UpdateDataType(string colDataType, [FromBody] EtMetaDataTypeUpdateReq? r)
    {
        var res = await svc.UpdateDataTypeAsync(colDataType, r ?? new EtMetaDataTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("data-types/{colDataType}")]
    public async Task<IActionResult> DeleteDataType(string colDataType)
    {
        var res = await svc.DeleteDataTypeAsync(colDataType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("operator-types")]
    public async Task<IActionResult> ListOperatorTypes([FromQuery] string? colOperatorType, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListOperatorTypesAsync(colOperatorType, flagActive) });

    [HttpPost("operator-types")]
    public async Task<IActionResult> CreateOperatorType([FromBody] EtMetaColumnOperatorType? r)
    {
        var res = await svc.CreateOperatorTypeAsync(r ?? new EtMetaColumnOperatorType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("operator-types/{colOperatorType}")]
    public async Task<IActionResult> UpdateOperatorType(string colOperatorType, [FromBody] EtMetaOperatorTypeUpdateReq? r)
    {
        var res = await svc.UpdateOperatorTypeAsync(colOperatorType, r ?? new EtMetaOperatorTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("operator-types/{colOperatorType}")]
    public async Task<IActionResult> DeleteOperatorType(string colOperatorType)
    {
        var res = await svc.DeleteOperatorTypeAsync(colOperatorType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("options")]
    public async Task<IActionResult> ListOptions([FromQuery] string? colCfgCode) =>
        Ok(new { items = await svc.ListOptionValuesAsync(colCfgCode) });

    [HttpPost("options")]
    public async Task<IActionResult> CreateOption([FromBody] EtOptionValue? r)
    {
        var res = await svc.CreateOptionValueAsync(r ?? new EtOptionValue());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("options/{id:int}")]
    public async Task<IActionResult> DeleteOption(int id)
    {
        var res = await svc.DeleteOptionValueAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
