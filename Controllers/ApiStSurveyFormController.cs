using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Mẫu khảo sát &amp; Khảo sát cuộc gọi — port 1:1 <c>St_SurveyForm</c>, <c>Config_SurveyFormET</c>, <c>Sv_CallSurvey</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiStSurveyFormController(IStSurveyFormService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/st-survey-form")]
    public async Task<IActionResult> SearchForms([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchFormsAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/st-survey-form/{code}")]
    public async Task<IActionResult> GetForm(string code)
    {
        var item = await svc.GetFormAsync(code);
        return item == null ? NotFound(new { ok = false, errorCode = StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyNotFound, error = $"Không tìm thấy mẫu '{code}'." }) : Ok(item);
    }

    [HttpPost("api/v1/st-survey-form")]
    public async Task<IActionResult> CreateForm([FromBody] StSurveyForm? r)
    {
        var res = await svc.CreateFormAsync(r ?? new StSurveyForm(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/st-survey-form/{code}")]
    public async Task<IActionResult> UpdateForm(string code, [FromBody] StSurveyFormUpdateReq? r)
    {
        var res = await svc.UpdateFormAsync(code, r ?? new StSurveyFormUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/st-survey-form/{code}")]
    public async Task<IActionResult> DeleteForm(string code)
    {
        var res = await svc.DeleteFormAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/config-survey-form-et")]
    public async Task<IActionResult> ListConfigs() => Ok(new { items = await svc.ListConfigsAsync() });

    [HttpPost("api/v1/config-survey-form-et")]
    public async Task<IActionResult> SetConfigEt([FromBody] ConfigSurveyFormReq? r)
    {
        var res = await svc.SetConfigEtAsync(r?.FrmSurveyCode ?? "", CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/sv-call-survey")]
    public async Task<IActionResult> SearchCallSurveys([FromQuery] string? status, [FromQuery] string? agentCode) =>
        Ok(new { items = await svc.SearchCallSurveysAsync(status, agentCode) });

    [HttpPost("api/v1/sv-call-survey")]
    public async Task<IActionResult> CreateCallSurvey([FromBody] SvCallSurvey? r)
    {
        var res = await svc.CreateCallSurveyAsync(r ?? new SvCallSurvey(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/sv-call-survey/{code}")]
    public async Task<IActionResult> UpdateCallSurvey(string code, [FromBody] SvCallSurveyUpdateReq? r)
    {
        var res = await svc.UpdateCallSurveyAsync(code, r ?? new SvCallSurveyUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/sv-call-survey/{code}/respond")]
    public async Task<IActionResult> RespondCallSurvey(string code, [FromBody] SvCallSurveyUpdateReq? r)
    {
        var res = await svc.RespondCallSurveyAsync(code, r ?? new SvCallSurveyUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public record ConfigSurveyFormReq(string? FrmSurveyCode);
