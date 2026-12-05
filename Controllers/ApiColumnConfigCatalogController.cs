using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Cấu hình cột Chiến dịch/Ticket, Nhóm cột, Kênh liên hệ &amp; Mức hài lòng — port 1:1 <c>Mst_CampaignColumnConfig</c>, <c>Mst_TicketColumnConfig</c>, <c>Mst_ColumnConfigGroup</c>, <c>Mst_ContactChannel</c>, <c>Mst_SatisfactionRating</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiColumnConfigCatalogController(IColumnConfigCatalogService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-campaign-column-config")]
    public async Task<IActionResult> SearchCampaignCols([FromQuery] string? code, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCampaignColsAsync(code, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/mst-campaign-column-config")]
    public async Task<IActionResult> CreateCampaignCol([FromBody] MstCampaignColumnConfig? r)
    {
        var res = await svc.CreateCampaignColAsync(r ?? new MstCampaignColumnConfig(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-campaign-column-config/{codeSys}")]
    public async Task<IActionResult> UpdateCampaignCol(string codeSys, [FromBody] MstCampaignColCfgUpdateReq? r)
    {
        var res = await svc.UpdateCampaignColAsync(codeSys, r ?? new MstCampaignColCfgUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-campaign-column-config/{codeSys}")]
    public async Task<IActionResult> DeleteCampaignCol(string codeSys)
    {
        var res = await svc.DeleteCampaignColAsync(codeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-ticket-column-config")]
    public async Task<IActionResult> ListTicketCols([FromQuery] string? code, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListTicketColsAsync(code, keyword) });

    [HttpPost("api/v1/mst-ticket-column-config")]
    public async Task<IActionResult> CreateTicketCol([FromBody] MstTicketColumnConfig? r)
    {
        var res = await svc.CreateTicketColAsync(r ?? new MstTicketColumnConfig(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-ticket-column-config/{codeSys}")]
    public async Task<IActionResult> UpdateTicketCol(string codeSys, [FromBody] MstTicketColCfgUpdateReq? r)
    {
        var res = await svc.UpdateTicketColAsync(codeSys, r ?? new MstTicketColCfgUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-ticket-column-config/{codeSys}")]
    public async Task<IActionResult> DeleteTicketCol(string codeSys)
    {
        var res = await svc.DeleteTicketColAsync(codeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-column-config-group")]
    public async Task<IActionResult> ListColGroups([FromQuery] string? grpCode) =>
        Ok(new { items = await svc.ListColGroupsAsync(grpCode) });

    [HttpPost("api/v1/mst-column-config-group")]
    public async Task<IActionResult> CreateColGroup([FromBody] MstColumnConfigGroup? r)
    {
        var res = await svc.CreateColGroupAsync(r ?? new MstColumnConfigGroup());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-column-config-group/{grpCode}")]
    public async Task<IActionResult> UpdateColGroup(string grpCode, [FromBody] MstColCfgGrpUpdateReq? r)
    {
        var res = await svc.UpdateColGroupAsync(grpCode, r ?? new MstColCfgGrpUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-column-config-group/{grpCode}")]
    public async Task<IActionResult> DeleteColGroup(string grpCode)
    {
        var res = await svc.DeleteColGroupAsync(grpCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-contact-channel")]
    public async Task<IActionResult> ListContactChannels([FromQuery] string? channel) =>
        Ok(new { items = await svc.ListContactChannelsAsync(channel) });

    [HttpPost("api/v1/mst-contact-channel")]
    public async Task<IActionResult> CreateContactChannel([FromBody] MstContactChannel? r)
    {
        var res = await svc.CreateContactChannelAsync(r ?? new MstContactChannel(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-contact-channel/{channel}")]
    public async Task<IActionResult> UpdateContactChannel(string channel, [FromBody] MstContactChannelUpdateReq? r)
    {
        var res = await svc.UpdateContactChannelAsync(channel, r ?? new MstContactChannelUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-contact-channel/{channel}")]
    public async Task<IActionResult> DeleteContactChannel(string channel)
    {
        var res = await svc.DeleteContactChannelAsync(channel);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-satisfaction-rating")]
    public async Task<IActionResult> ListSatisfactionRatings([FromQuery] string? code) =>
        Ok(new { items = await svc.ListSatisfactionRatingsAsync(code) });

    [HttpPost("api/v1/mst-satisfaction-rating")]
    public async Task<IActionResult> CreateSatisfactionRating([FromBody] MstSatisfactionRating? r)
    {
        var res = await svc.CreateSatisfactionRatingAsync(r ?? new MstSatisfactionRating(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-satisfaction-rating/{code}")]
    public async Task<IActionResult> UpdateSatisfactionRating(string code, [FromBody] MstSatisfactionRatingUpdateReq? r)
    {
        var res = await svc.UpdateSatisfactionRatingAsync(code, r ?? new MstSatisfactionRatingUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-satisfaction-rating/{code}")]
    public async Task<IActionResult> DeleteSatisfactionRating(string code)
    {
        var res = await svc.DeleteSatisfactionRatingAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
