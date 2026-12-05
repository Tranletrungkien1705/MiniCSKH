using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Ánh xạ Thông báo &amp; Tích hợp ngoài — port 1:1 <c>Map_UserInNotifyType</c>, <c>Map_BizCol_CustomerCol</c>, <c>Map_Network_SysOutSide</c>.</summary>
[ApiController]
[Route("api/v1/notify-integration-map")]
[Produces("application/json")]
public class ApiNotifyIntegrationMapController(INotifyIntegrationMapService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("user-notify")]
    public async Task<IActionResult> ListUserNotifies([FromQuery] string? userCode, [FromQuery] string? notifyType) =>
        Ok(new { items = await svc.ListUserNotifiesAsync(userCode, notifyType) });

    [HttpPost("user-notify/batch")]
    public async Task<IActionResult> SaveUserNotifyBatch([FromBody] MapUserNotifyBatchReq? r)
    {
        var res = await svc.SaveUserNotifyBatchAsync(r?.UserCode ?? "", r?.SelectedNotifyTypes, r?.VisibleNotifyTypes, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, items = res.Items }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("user-notify/{userCode}")]
    public async Task<IActionResult> UpdateUserNotifyPartial(string userCode, [FromBody] MapUserNotifyBatchReq? r)
    {
        var res = await svc.UpdateUserNotifyPartialAsync(userCode, r ?? new MapUserNotifyBatchReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, items = res.Items }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("biz-col")]
    public async Task<IActionResult> ListBizColMaps([FromQuery] string? bizType, [FromQuery] string? bizCol, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListBizColMapsAsync(bizType, bizCol, flagActive) });

    [HttpPost("biz-col")]
    public async Task<IActionResult> CreateBizColMap([FromBody] MapBizColCustomerCol? r)
    {
        var res = await svc.CreateBizColMapAsync(r ?? new MapBizColCustomerCol(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("biz-col/{bizType}/{bizCol}")]
    public async Task<IActionResult> UpdateBizColMap(string bizType, string bizCol, [FromBody] MapBizColUpdateReq? r)
    {
        var res = await svc.UpdateBizColMapAsync(bizType, bizCol, r ?? new MapBizColUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("biz-col/{bizType}/{bizCol}")]
    public async Task<IActionResult> DeleteBizColMap(string bizType, string bizCol)
    {
        var res = await svc.DeleteBizColMapAsync(bizType, bizCol);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("network-sys-outside")]
    public async Task<IActionResult> ListNetworkSysOutSides([FromQuery] string? networkId, [FromQuery] string? sysOsCode) =>
        Ok(new { items = await svc.ListNetworkSysOutSidesAsync(networkId, sysOsCode) });

    [HttpPost("network-sys-outside")]
    public async Task<IActionResult> CreateNetworkSysOutSide([FromBody] MapNetworkSysOutSide? r)
    {
        var res = await svc.CreateNetworkSysOutSideAsync(r ?? new MapNetworkSysOutSide(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("network-sys-outside/{id:int}")]
    public async Task<IActionResult> DeleteNetworkSysOutSide(int id)
    {
        var res = await svc.DeleteNetworkSysOutSideAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
