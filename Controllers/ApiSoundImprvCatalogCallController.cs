using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Mst_SLAWorkDay, Mst_SvImprvItemType, Mst_SvImprvItem &amp; iGoss/OrgCall — port 1:1.</summary>
[Authorize]
[ApiController]
[Produces("application/json")]
public class ApiSoundImprvCatalogCallController(ISoundImprvCatalogCallService svc) : ControllerBase
{
    [HttpGet("api/v1/mst-sla-workday")]
    public async Task<IActionResult> ListSlaWorkDays() =>
        Ok(new { items = await svc.ListSlaWorkDaysAsync() });

    [HttpPost("api/v1/mst-sla-workday")]
    public async Task<IActionResult> UpsertSlaWorkDay([FromBody] MstSlaWorkDay? r)
    {
        var res = await svc.UpsertSlaWorkDayAsync(r ?? new MstSlaWorkDay { WeekDay = -1 });
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-sla-workday/{weekDay:int}")]
    public async Task<IActionResult> UpdateSlaWorkDay(int weekDay, [FromBody] MstSlaWorkDayUpdateReq? r)
    {
        var res = await svc.UpdateSlaWorkDayAsync(weekDay, r ?? new MstSlaWorkDayUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-sla-workday/{weekDay:int}")]
    public async Task<IActionResult> DeleteSlaWorkDay(int weekDay)
    {
        var res = await svc.DeleteSlaWorkDayAsync(weekDay);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-svimprv-item-type")]
    public async Task<IActionResult> ListSvImprvItemTypes([FromQuery] string? typeCode) =>
        Ok(new { items = await svc.ListSvImprvItemTypesAsync(typeCode) });

    [HttpPost("api/v1/mst-svimprv-item-type")]
    public async Task<IActionResult> CreateSvImprvItemType([FromBody] MstSvImprvItemType? r)
    {
        var res = await svc.CreateSvImprvItemTypeAsync(r ?? new MstSvImprvItemType());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-svimprv-item-type/{typeCode}")]
    public async Task<IActionResult> DeleteSvImprvItemType(string typeCode)
    {
        var res = await svc.DeleteSvImprvItemTypeAsync(typeCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-svimprv-item")]
    public async Task<IActionResult> SearchSvImprvItems([FromQuery] string? typeCode, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchSvImprvItemsAsync(typeCode, keyword, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/mst-svimprv-item")]
    public async Task<IActionResult> CreateSvImprvItem([FromBody] MstSvImprvItem? r)
    {
        var res = await svc.CreateSvImprvItemAsync(r ?? new MstSvImprvItem());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-svimprv-item/{itemCode}")]
    public async Task<IActionResult> UpdateSvImprvItem(string itemCode, [FromBody] MstSvImprvItemUpdateReq? r)
    {
        var res = await svc.UpdateSvImprvItemAsync(itemCode, r ?? new MstSvImprvItemUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-svimprv-item/{itemCode}")]
    public async Task<IActionResult> DeleteSvImprvItem(string itemCode)
    {
        var res = await svc.DeleteSvImprvItemAsync(itemCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/igoss-org-call")]
    public async Task<IActionResult> ListIGossOrgCalls([FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListIGossOrgCallsAsync(keyword) });

    [HttpPost("api/v1/igoss-org-call")]
    public async Task<IActionResult> CreateIGossOrgCall([FromBody] IGossOrgCall? r)
    {
        var res = await svc.CreateIGossOrgCallAsync(r ?? new IGossOrgCall());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/igoss-org-call/{id:int}")]
    public async Task<IActionResult> DeleteIGossOrgCall(int id)
    {
        var res = await svc.DeleteIGossOrgCallAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
