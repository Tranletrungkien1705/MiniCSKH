using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Gửi Email hàng loạt — port 1:1 <c>Email_BatchSendEmail</c>, <c>Email_BatchSendEmailTo</c>, <c>Email_BatchSendEmailBCC</c>.</summary>
[ApiController]
[Route("api/v1/email-batch")]
[Produces("application/json")]
public class ApiEmailBatchController(IEmailBatchService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? batchCode, [FromQuery] string? subject, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchBatchesAsync(batchCode, subject, status, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("{batchCode}")]
    public async Task<IActionResult> GetDetail(string batchCode)
    {
        var d = await svc.GetDetailAsync(batchCode);
        return d == null ? NotFound(new { ok = false, errorCode = EmailBatchErr.Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound, error = $"Không tìm thấy lô email '{batchCode}'." }) : Ok(d);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmailBatchCreateDto? r)
    {
        if (r == null) return BadRequest(new { ok = false, errorCode = EmailBatchErr.Email_BatchSendEmail_SaveAndSend, error = "Body JSON rỗng." });
        var model = new EmailBatchSendEmail { BatchCode = r.BatchCode ?? "", Subject = r.Subject ?? "", BodyText = r.BodyText, BodyHTML = r.BodyHTML, Status = r.Status ?? "PENDING" };
        var res = await svc.CreateBatchAsync(model, r.Lst_Email_BatchSendEmailTo, r.Lst_Email_BatchSendEmailBCC, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{batchCode}")]
    public async Task<IActionResult> Update(string batchCode, [FromBody] EmailBatchUpdateReq? r)
    {
        var res = await svc.UpdateBatchAsync(batchCode, r ?? new EmailBatchUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{batchCode}/send")]
    public async Task<IActionResult> Send(string batchCode)
    {
        var res = await svc.SendBatchAsync(batchCode, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{batchCode}")]
    public async Task<IActionResult> Delete(string batchCode)
    {
        var res = await svc.DeleteBatchAsync(batchCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class EmailBatchCreateDto
{
    public string? BatchCode { get; set; }
    public string? Subject { get; set; }
    public string? BodyText { get; set; }
    public string? BodyHTML { get; set; }
    public string? Status { get; set; }
    public List<string>? Lst_Email_BatchSendEmailTo { get; set; }
    public List<string>? Lst_Email_BatchSendEmailBCC { get; set; }
}
