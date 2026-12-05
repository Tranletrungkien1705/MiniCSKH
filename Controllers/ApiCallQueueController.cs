using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Tổng đài &amp; Hàng đợi — port 1:1 <c>Call_Call</c>, <c>Call_CallBizRef</c>, <c>CCQueue</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCallQueueController(ICallQueueService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/call-call")]
    public async Task<IActionResult> SearchCalls([FromQuery] string? callId, [FromQuery] string? remoteNumber, [FromQuery] string? callType, [FromQuery] string? state, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCallsAsync(callId, remoteNumber, callType, state, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/call-call/{callId}")]
    public async Task<IActionResult> GetCall(string callId)
    {
        var item = await svc.GetCallByIdAsync(callId);
        if (item == null) return NotFound(new { ok = false, errorCode = CallQueueErr.Call_Call_UpdateTag_InvalidCallID, error = $"Không tìm thấy cuộc gọi '{callId}'." });
        var refs = await svc.ListBizRefsAsync(callId);
        return Ok(new { call = item, bizRefs = refs });
    }

    [HttpPost("api/v1/call-call")]
    public async Task<IActionResult> CreateCall([FromBody] CallCallCreateDto? r)
    {
        if (r == null) return BadRequest(new { ok = false, errorCode = CallQueueErr.Call_Call_UpdateTag_InvalidCallID, error = "Body JSON rỗng." });
        var model = new CallCall
        {
            CallId = r.CallId ?? "",
            NetworkID = r.NetworkID,
            SrcOrgID = r.SrcOrgID,
            CustomerCodeSys = r.CustomerCodeSys,
            CallType = r.CallType,
            ExtId = r.ExtId,
            AgentUserId = r.AgentUserId,
            RemoteNumber = r.RemoteNumber,
            State = r.State,
            FromExtId = r.FromExtId,
            ToExtId = r.ToExtId,
            FromNumber = r.FromNumber,
            ToNumber = r.ToNumber,
            HoldTime = r.HoldTime,
            RingTime = r.RingTime,
            WaitTime = r.WaitTime,
            TalkTime = r.TalkTime,
            TalkDTime = r.TalkDTime,
            StartDTime = r.StartDTime,
            EndReason = r.EndReason,
            RecFilePath = r.RecFilePath,
            RecFilePathFull = r.RecFilePathFull,
            FromUserId = r.FromUserId,
            FromUserCode = r.FromUserCode,
            ToUserId = r.ToUserId,
            ToUserCode = r.ToUserCode,
            Json_Call_CallBizRef = r.Json_Call_CallBizRef,
            sut_UserCode = r.sut_UserCode,
            sut_UserName = r.sut_UserName,
            suf_UserCode = r.suf_UserCode,
            suf_UserName = r.suf_UserName,
            suag_UserCode = r.suag_UserCode,
            suag_UserName = r.suag_UserName,
            CustomerName = r.CustomerName,
            AudioId = r.AudioId,
            AudioName = r.AudioName,
            TalkTimeToMinutes = r.TalkTimeToMinutes,
            AudioAnalysisStatus = r.AudioAnalysisStatus,
            QueueNumber = r.QueueNumber
        };
        var res = await svc.CreateCallAsync(model, r.Lst_Call_CallBizRef, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/call-call/{callId}")]
    public async Task<IActionResult> UpdateCall(string callId, [FromBody] CallCallUpdateReq? r)
    {
        var res = await svc.UpdateCallAsync(callId, r ?? new CallCallUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/call-call/{callId}")]
    public async Task<IActionResult> DeleteCall(string callId)
    {
        var res = await svc.DeleteCallAsync(callId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/call-biz-ref")]
    public async Task<IActionResult> ListBizRefs([FromQuery] string? callId) =>
        Ok(new { items = await svc.ListBizRefsAsync(callId) });

    [HttpPost("api/v1/call-biz-ref")]
    public async Task<IActionResult> AddBizRef([FromBody] CallCallBizRef? r)
    {
        var res = await svc.AddBizRefAsync(r ?? new CallCallBizRef(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/call-biz-ref/{id:int}")]
    public async Task<IActionResult> DeleteBizRef(int id)
    {
        var res = await svc.DeleteBizRefAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/cc-queue")]
    public async Task<IActionResult> SearchQueues([FromQuery] long? queueId, [FromQuery] string? alias, [FromQuery] bool? isActive) =>
        Ok(new { items = await svc.SearchQueuesAsync(queueId, alias, isActive) });

    [HttpGet("api/v1/cc-queue/{queueId:long}")]
    public async Task<IActionResult> GetQueue(long queueId)
    {
        var item = await svc.GetQueueByIdAsync(queueId);
        return item == null ? NotFound(new { ok = false, errorCode = CallQueueErr.CCQueue_GetDetail, error = $"Không tìm thấy hàng đợi #{queueId}." }) : Ok(item);
    }

    [HttpPost("api/v1/cc-queue")]
    public async Task<IActionResult> CreateQueue([FromBody] CcQueue? r)
    {
        var res = await svc.CreateQueueAsync(r ?? new CcQueue(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/cc-queue/{queueId:long}")]
    public async Task<IActionResult> UpdateQueue(long queueId, [FromBody] CcQueueUpdateReq? r)
    {
        var res = await svc.UpdateQueueAsync(queueId, r ?? new CcQueueUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/cc-queue/{queueId:long}")]
    public async Task<IActionResult> DeleteQueue(long queueId)
    {
        var res = await svc.DeleteQueueAsync(queueId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class CallCallCreateDto
{
    public string? CallId { get; set; }
    public string? NetworkID { get; set; }
    public string? SrcOrgID { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CallType { get; set; }
    public string? ExtId { get; set; }
    public string? AgentUserId { get; set; }
    public string? RemoteNumber { get; set; }
    public string? State { get; set; }
    public string? FromExtId { get; set; }
    public string? ToExtId { get; set; }
    public string? FromNumber { get; set; }
    public string? ToNumber { get; set; }
    public int HoldTime { get; set; }
    public int RingTime { get; set; }
    public int WaitTime { get; set; }
    public int TalkTime { get; set; }
    public string? TalkDTime { get; set; }
    public string? StartDTime { get; set; }
    public string? EndReason { get; set; }
    public string? RecFilePath { get; set; }
    public string? RecFilePathFull { get; set; }
    public string? FromUserId { get; set; }
    public string? FromUserCode { get; set; }
    public string? ToUserId { get; set; }
    public string? ToUserCode { get; set; }
    public string? Json_Call_CallBizRef { get; set; }
    public string? sut_UserCode { get; set; }
    public string? sut_UserName { get; set; }
    public string? suf_UserCode { get; set; }
    public string? suf_UserName { get; set; }
    public string? suag_UserCode { get; set; }
    public string? suag_UserName { get; set; }
    public string? CustomerName { get; set; }
    public string? AudioId { get; set; }
    public string? AudioName { get; set; }
    public decimal TalkTimeToMinutes { get; set; }
    public string? AudioAnalysisStatus { get; set; }
    public string? QueueNumber { get; set; }
    public List<CallCallBizRef>? Lst_Call_CallBizRef { get; set; }
}
