using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Kênh gọi &amp; Cấu hình cột — port 1:1 <c>Mst_ChannelCall</c>, <c>Mst_ChannelType</c>, <c>Mst_ColumnConfig</c>, <c>MD_MetaColGroupSpec</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiChannelColumnConfigController(IChannelColumnConfigService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-channel-call")]
    public async Task<IActionResult> ListChannelCalls([FromQuery] string? srcOrgId) =>
        Ok(new { items = await svc.ListChannelCallsAsync(srcOrgId) });

    [HttpPut("api/v1/mst-channel-call")]
    [HttpPost("api/v1/mst-channel-call")]
    public async Task<IActionResult> UpsertChannelCall([FromBody] MstChannelCallSaveReq? r)
    {
        var res = await svc.UpsertChannelCallAsync(r ?? new MstChannelCallSaveReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-channel-type")]
    public async Task<IActionResult> ListChannelTypes([FromQuery] string? channelType, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListChannelTypesAsync(channelType, flagActive) });

    [HttpPost("api/v1/mst-channel-type")]
    public async Task<IActionResult> CreateChannelType([FromBody] MstChannelType? r)
    {
        var res = await svc.CreateChannelTypeAsync(r ?? new MstChannelType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-channel-type/{channelType}")]
    public async Task<IActionResult> UpdateChannelType(string channelType, [FromBody] MstChannelTypeUpdateReq? r)
    {
        var res = await svc.UpdateChannelTypeAsync(channelType, r ?? new MstChannelTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-channel-type/{channelType}")]
    public async Task<IActionResult> DeleteChannelType(string channelType)
    {
        var res = await svc.DeleteChannelTypeAsync(channelType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-column-config")]
    public async Task<IActionResult> ListColumnConfigs([FromQuery] string? tableName, [FromQuery] string? columnName) =>
        Ok(new { items = await svc.ListColumnConfigsAsync(tableName, columnName) });

    [HttpPost("api/v1/mst-column-config")]
    public async Task<IActionResult> CreateColumnConfig([FromBody] MstColumnConfig? r)
    {
        var res = await svc.CreateColumnConfigAsync(r ?? new MstColumnConfig(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-column-config/{id:int}")]
    public async Task<IActionResult> UpdateColumnConfig(int id, [FromBody] MstColumnConfigUpdateReq? r)
    {
        var res = await svc.UpdateColumnConfigAsync(id, r ?? new MstColumnConfigUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-column-config/{id:int}")]
    public async Task<IActionResult> DeleteColumnConfig(int id)
    {
        var res = await svc.DeleteColumnConfigAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/md-meta-col-group-spec")]
    public async Task<IActionResult> ListMetaColGroupSpecs([FromQuery] string? colGrpCodeSys, [FromQuery] string? colCodeSys) =>
        Ok(new { items = await svc.ListMetaColGroupSpecsAsync(colGrpCodeSys, colCodeSys) });

    [HttpPost("api/v1/md-meta-col-group-spec")]
    public async Task<IActionResult> CreateMetaColGroupSpec([FromBody] MdMetaColGroupSpec? r)
    {
        var res = await svc.CreateMetaColGroupSpecAsync(r ?? new MdMetaColGroupSpec(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/md-meta-col-group-spec/{id:int}")]
    public async Task<IActionResult> UpdateMetaColGroupSpec(int id, [FromBody] MdMetaColGroupSpecUpdateReq? r)
    {
        var res = await svc.UpdateMetaColGroupSpecAsync(id, r ?? new MdMetaColGroupSpecUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/md-meta-col-group-spec/{id:int}")]
    public async Task<IActionResult> DeleteMetaColGroupSpec(int id)
    {
        var res = await svc.DeleteMetaColGroupSpecAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
