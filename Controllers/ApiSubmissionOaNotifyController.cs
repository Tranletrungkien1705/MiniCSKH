using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Biểu mẫu &amp; OA/ZNS — port 1:1 <c>Mst_SubmissionFormMessage</c>, <c>Mst_SubmissionFormZNS</c>, <c>Mst_OA</c>, <c>Mst_ManageNotify</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiSubmissionOaNotifyController(ISubmissionOaNotifyService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/submission-form-message")]
    public async Task<IActionResult> ListFormMessages([FromQuery] string? subFormCode, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListFormMessagesAsync(subFormCode, flagActive) });

    [HttpGet("api/v1/submission-form-message/{subFormCode}")]
    public async Task<IActionResult> GetFormMessage(string subFormCode)
    {
        var item = await svc.GetFormMessageAsync(subFormCode);
        if (item == null) return NotFound(new { ok = false, errorCode = SubmissionOaNotifyErr.Mst_SubmissionForm_CheckDB_SubFormCodeNotFound, error = $"Không tìm thấy biểu mẫu '{subFormCode}'." });
        var znsParams = await svc.ListFormZnsAsync(subFormCode);
        return Ok(new { form = item, znsParams });
    }

    [HttpPost("api/v1/submission-form-message")]
    public async Task<IActionResult> CreateFormMessage([FromBody] SubmissionFormMessageCreateDto? r)
    {
        if (r == null) return BadRequest(new { ok = false, errorCode = SubmissionOaNotifyErr.Mst_SubmissionForm_Save_InvalidInput, error = "Body JSON rỗng." });
        var model = new MstSubmissionFormMessage
        {
            SubFormCode = r.SubFormCode ?? "",
            Message = r.Message ?? "",
            SubTitle = r.SubTitle,
            FlagActive = r.FlagActive ?? "1",
            SubTitleSend = r.SubTitleSend,
            MessageSend = r.MessageSend,
            EmailFrom = r.EmailFrom,
            EmailTo = r.EmailTo
        };
        var res = await svc.CreateFormMessageAsync(model, r.Lst_Mst_SubmissionFormZNS, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/submission-form-message/{subFormCode}")]
    public async Task<IActionResult> UpdateFormMessage(string subFormCode, [FromBody] MstSubmissionFormMessageUpdateReq? r)
    {
        var res = await svc.UpdateFormMessageAsync(subFormCode, r ?? new MstSubmissionFormMessageUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/submission-form-message/{subFormCode}")]
    public async Task<IActionResult> DeleteFormMessage(string subFormCode)
    {
        var res = await svc.DeleteFormMessageAsync(subFormCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/submission-form-zns")]
    public async Task<IActionResult> ListFormZns([FromQuery] string? subFormCode) =>
        Ok(new { items = await svc.ListFormZnsAsync(subFormCode) });

    [HttpPost("api/v1/submission-form-zns")]
    public async Task<IActionResult> AddFormZns([FromBody] MstSubmissionFormZns? r)
    {
        var res = await svc.AddFormZnsAsync(r ?? new MstSubmissionFormZns(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/submission-form-zns/{id:int}")]
    public async Task<IActionResult> DeleteFormZns(int id)
    {
        var res = await svc.DeleteFormZnsAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-oa")]
    public async Task<IActionResult> ListOas([FromQuery] string? oaid, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListOasAsync(oaid, flagActive) });

    [HttpPost("api/v1/mst-oa")]
    public async Task<IActionResult> CreateOa([FromBody] MstOa? r)
    {
        var res = await svc.CreateOaAsync(r ?? new MstOa(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-oa/{oaid}")]
    public async Task<IActionResult> UpdateOa(string oaid, [FromBody] MstOaUpdateReq? r)
    {
        var res = await svc.UpdateOaAsync(oaid, r ?? new MstOaUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-oa/{oaid}")]
    public async Task<IActionResult> DeleteOa(string oaid)
    {
        var res = await svc.DeleteOaAsync(oaid);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/manage-notify")]
    public async Task<IActionResult> ListManageNotifies([FromQuery] string? userCode) =>
        Ok(new { items = await svc.ListManageNotifiesAsync(userCode) });

    [HttpPost("api/v1/manage-notify")]
    public async Task<IActionResult> AddManageNotify([FromBody] MstManageNotify? r)
    {
        var res = await svc.AddManageNotifyAsync(r ?? new MstManageNotify(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/manage-notify/{userCode}")]
    public async Task<IActionResult> DeleteManageNotify(string userCode)
    {
        var res = await svc.DeleteManageNotifyAsync(userCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class SubmissionFormMessageCreateDto
{
    public string? SubFormCode { get; set; }
    public string? Message { get; set; }
    public string? SubTitle { get; set; }
    public string? FlagActive { get; set; }
    public string? SubTitleSend { get; set; }
    public string? MessageSend { get; set; }
    public string? EmailFrom { get; set; }
    public string? EmailTo { get; set; }
    public List<MstSubmissionFormZns>? Lst_Mst_SubmissionFormZNS { get; set; }
}
