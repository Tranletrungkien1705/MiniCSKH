using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Tổng đài iGoss (Agent/Member/Number), Zalo User/Chat/Webhook, Ser_RO &amp; Seq_MsgID — port 1:1 <c>CCQAgent</c>, <c>CCQMember</c>, <c>CCQNumber</c>, <c>Zalo_User</c>, <c>Zalo_ChatMessage</c>, <c>ZaloWH_Event</c>, <c>Ser_RO</c>, <c>Seq_MsgID</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCcqAgentZaloWebhookController(ICcqAgentZaloWebhookService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/ccq-agent")]
    public async Task<IActionResult> ListCcqAgents([FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListCcqAgentsAsync(keyword) });

    [HttpPost("api/v1/ccq-agent")]
    public async Task<IActionResult> CreateCcqAgent([FromBody] CcqAgent? r)
    {
        var res = await svc.CreateCcqAgentAsync(r ?? new CcqAgent());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/ccq-agent/{id:int}")]
    public async Task<IActionResult> UpdateCcqAgent(int id, [FromBody] CcqAgentUpdateReq? r)
    {
        var res = await svc.UpdateCcqAgentAsync(id, r ?? new CcqAgentUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/ccq-agent/{id:int}")]
    public async Task<IActionResult> DeleteCcqAgent(int id)
    {
        var res = await svc.DeleteCcqAgentAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/ccq-member")]
    public async Task<IActionResult> ListCcqMembers([FromQuery] long? queueId) =>
        Ok(new { items = await svc.ListCcqMembersAsync(queueId) });

    [HttpPost("api/v1/ccq-member")]
    public async Task<IActionResult> AddCcqMember([FromBody] CcqMember? r)
    {
        var res = await svc.AddCcqMemberAsync(r ?? new CcqMember());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/ccq-member/{id:int}")]
    public async Task<IActionResult> DeleteCcqMember(int id)
    {
        var res = await svc.DeleteCcqMemberAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/ccq-number")]
    public async Task<IActionResult> ListCcqNumbers([FromQuery] string? numberId) =>
        Ok(new { items = await svc.ListCcqNumbersAsync(numberId) });

    [HttpPost("api/v1/ccq-number")]
    public async Task<IActionResult> CreateCcqNumber([FromBody] CcqNumber? r)
    {
        var res = await svc.CreateCcqNumberAsync(r ?? new CcqNumber());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/ccq-number/{numberId}")]
    public async Task<IActionResult> UpdateCcqNumber(string numberId, [FromBody] CcqNumberUpdateReq? r)
    {
        var res = await svc.UpdateCcqNumberAsync(numberId, r ?? new CcqNumberUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/zalo-user")]
    public async Task<IActionResult> ListZaloUsers([FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListZaloUsersAsync(keyword) });

    [HttpPost("api/v1/zalo-user")]
    public async Task<IActionResult> UpsertZaloUser([FromBody] ZaloUser? r)
    {
        var res = await svc.UpsertZaloUserAsync(r ?? new ZaloUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/zalo-chat-message")]
    public async Task<IActionResult> SearchZaloMessages([FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchZaloMessagesAsync(keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/zalo-chat-message")]
    public async Task<IActionResult> AddZaloMessage([FromBody] ZaloChatMessage? r)
    {
        var res = await svc.AddZaloMessageAsync(r ?? new ZaloChatMessage());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/zalo-wh-event")]
    public async Task<IActionResult> ListZaloWhEvents([FromQuery] string? eventName) =>
        Ok(new { items = await svc.ListZaloWhEventsAsync(eventName) });

    [HttpPost("api/v1/zalo-wh-event")]
    public async Task<IActionResult> RecordZaloWhEvent([FromBody] ZaloWhEvent? r)
    {
        var res = await svc.RecordZaloWhEventAsync(r ?? new ZaloWhEvent());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/ser-ro")]
    public async Task<IActionResult> ListSerRos([FromQuery] string? roNoSys) =>
        Ok(new { items = await svc.ListSerRosAsync(roNoSys) });

    [HttpPost("api/v1/ser-ro")]
    public async Task<IActionResult> CreateSerRo([FromBody] SerRo? r)
    {
        var res = await svc.CreateSerRoAsync(r ?? new SerRo(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/ser-ro/{roNoSys}")]
    public async Task<IActionResult> UpdateSerRo(string roNoSys, [FromBody] SerRoUpdateReq? r)
    {
        var res = await svc.UpdateSerRoAsync(roNoSys, r ?? new SerRoUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/seq-msg-id")]
    public async Task<IActionResult> ListSeqMsgIds() =>
        Ok(new { items = await svc.ListSeqMsgIdsAsync() });

    [HttpPost("api/v1/seq-msg-id/next")]
    public async Task<IActionResult> NextMsgId([FromBody] SeqMsgIdNextDto? r)
    {
        var res = await svc.NextMsgIdAsync(r?.MsgPrefix ?? "");
        return res.Ok ? Ok(new { ok = true, message = res.Message, msgId = res.MsgId, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class SeqMsgIdNextDto
{
    public string? MsgPrefix { get; set; }
}
