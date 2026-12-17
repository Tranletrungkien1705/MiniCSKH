using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON WHCallSupplier, WHMailSupplier, ElasticSearch KB_Post &amp; ETTicketSend Omni — port 1:1.</summary>
[Authorize]
[ApiController]
[Produces("application/json")]
public class ApiWebhookOmniSendExtController(IWebhookOmniSendExtService svc) : ControllerBase
{
    [HttpGet("api/v1/wh-call-supplier")]
    public async Task<IActionResult> ListWhCallLogs([FromQuery] string? supplierCode, [FromQuery] string? callId) =>
        Ok(new { items = await svc.ListWhCallLogsAsync(supplierCode, callId) });

    [HttpPost("api/v1/wh-call-supplier")]
    public async Task<IActionResult> RecordWhCall([FromBody] WhCallSupplierLog? r)
    {
        var res = await svc.RecordWhCallAsync(r ?? new WhCallSupplierLog());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/wh-mail-supplier")]
    public async Task<IActionResult> ListWhMailLogs([FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListWhMailLogsAsync(ticketId) });

    [HttpPost("api/v1/wh-mail-supplier")]
    public async Task<IActionResult> RecordWhMail([FromBody] WhMailSupplierLog? r)
    {
        var res = await svc.RecordWhMailAsync(r ?? new WhMailSupplierLog());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/elts-kb-post")]
    public async Task<IActionResult> SearchEltsKbPosts([FromQuery] string? categoryCode, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchEltsKbPostsAsync(categoryCode, keyword, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/elts-kb-post")]
    public async Task<IActionResult> SyncEltsKbPost([FromBody] EltsKbPostIndex? r)
    {
        var res = await svc.SyncEltsKbPostAsync(r ?? new EltsKbPostIndex());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/elts-kb-post/{postCode}")]
    public async Task<IActionResult> UpdateEltsKbPost(string postCode, [FromBody] EltsKbPostIndexUpdateReq? r)
    {
        var res = await svc.UpdateEltsKbPostAsync(postCode, r ?? new EltsKbPostIndexUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/elts-kb-post/{postCode}")]
    public async Task<IActionResult> DeleteEltsKbPost(string postCode)
    {
        var res = await svc.DeleteEltsKbPostAsync(postCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/omni-send-log")]
    public async Task<IActionResult> ListOmniSendLogs([FromQuery] string? sendType, [FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListOmniSendLogsAsync(sendType, ticketId) });

    [HttpPost("api/v1/omni-send-log")]
    public async Task<IActionResult> SendOmni([FromBody] OmniSendLog? r)
    {
        var res = await svc.SendOmniAsync(r ?? new OmniSendLog());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
