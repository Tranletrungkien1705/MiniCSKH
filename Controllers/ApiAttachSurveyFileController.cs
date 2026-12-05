using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Đính kèm &amp; Trường khảo sát — port 1:1 <c>Cpn_SurveyTicketCustomField</c>, <c>Cpn_SurveyTicketETAttachFile</c>, <c>Biz_AttachFile</c>, <c>FileSv_File</c>.</summary>
[ApiController]
[Route("api/v1/attach-survey-file")]
[Produces("application/json")]
public class ApiAttachSurveyFileController(IAttachSurveyFileService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("custom-fields")]
    public async Task<IActionResult> ListCustomFields([FromQuery] string? cpnSvTicketCode) =>
        Ok(new { items = await svc.ListCustomFieldsAsync(cpnSvTicketCode) });

    [HttpPost("custom-fields")]
    public async Task<IActionResult> AddCustomField([FromBody] CpnSurveyTicketCustomField? r)
    {
        var res = await svc.AddCustomFieldAsync(r ?? new CpnSurveyTicketCustomField(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("custom-fields/{id:int}")]
    public async Task<IActionResult> DeleteCustomField(int id)
    {
        var res = await svc.DeleteCustomFieldAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("survey-attachments")]
    public async Task<IActionResult> ListSurveyAttachments([FromQuery] string? cpnSvTicketCode) =>
        Ok(new { items = await svc.ListSurveyAttachmentsAsync(cpnSvTicketCode) });

    [HttpPost("survey-attachments")]
    public async Task<IActionResult> AddSurveyAttachment([FromBody] CpnSurveyTicketETAttachFile? r)
    {
        var res = await svc.AddSurveyAttachmentAsync(r ?? new CpnSurveyTicketETAttachFile(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("survey-attachments/{id:int}")]
    public async Task<IActionResult> DeleteSurveyAttachment(int id)
    {
        var res = await svc.DeleteSurveyAttachmentAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("biz-files")]
    public async Task<IActionResult> ListBizFiles([FromQuery] string? bizAttachType, [FromQuery] string? bizAttachCode, [FromQuery] string? md5) =>
        Ok(new { items = await svc.ListBizFilesAsync(bizAttachType, bizAttachCode, md5) });

    [HttpPost("biz-files")]
    public async Task<IActionResult> AddBizFile([FromBody] BizAttachFile? r)
    {
        var res = await svc.AddBizFileAsync(r ?? new BizAttachFile(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("biz-files/{id:int}")]
    public async Task<IActionResult> DeleteBizFile(int id)
    {
        var res = await svc.DeleteBizFileAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("filesv")]
    public async Task<IActionResult> ListFileSv([FromQuery] string? fileId, [FromQuery] string? refNo, [FromQuery] string? md5) =>
        Ok(new { items = await svc.ListFileSvAsync(fileId, refNo, md5) });

    [HttpPost("filesv")]
    public async Task<IActionResult> CreateFileSv([FromBody] FileSvFile? r)
    {
        var res = await svc.CreateFileSvAsync(r ?? new FileSvFile(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("filesv/{fileId}")]
    public async Task<IActionResult> UpdateFileSv(string fileId, [FromBody] FileSvUpdateReq? r)
    {
        var res = await svc.UpdateFileSvAsync(fileId, r ?? new FileSvUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("filesv/{fileId}")]
    public async Task<IActionResult> DeleteFileSv(string fileId)
    {
        var res = await svc.DeleteFileSvAsync(fileId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
