using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Nghiệp vụ OmniChannel, Kênh Email/SMS &amp; Tham số Biểu mẫu — port 1:1 <c>Mst_BizType</c>, <c>Mst_BizColumn</c>, <c>Mst_ChannelEmailConfig</c>, <c>Mst_ChannelSMS</c>, <c>Mst_SourceData</c>, <c>Mst_ParamSubmissForm*</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiOmniChannelBizController(IOmniChannelBizService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-biz-type")]
    public async Task<IActionResult> ListBizTypes([FromQuery] string? bizType) =>
        Ok(new { items = await svc.ListBizTypesAsync(bizType) });

    [HttpPost("api/v1/mst-biz-type")]
    public async Task<IActionResult> CreateBizType([FromBody] MstBizType? r)
    {
        var res = await svc.CreateBizTypeAsync(r ?? new MstBizType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-biz-type/{bizType}")]
    public async Task<IActionResult> UpdateBizType(string bizType, [FromBody] MstBizTypeUpdateReq? r)
    {
        var res = await svc.UpdateBizTypeAsync(bizType, r ?? new MstBizTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-biz-type/{bizType}")]
    public async Task<IActionResult> DeleteBizType(string bizType)
    {
        var res = await svc.DeleteBizTypeAsync(bizType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-biz-column")]
    public async Task<IActionResult> ListBizColumns([FromQuery] string? bizType, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListBizColumnsAsync(bizType, keyword) });

    [HttpPost("api/v1/mst-biz-column")]
    public async Task<IActionResult> CreateBizColumn([FromBody] MstBizColumn? r)
    {
        var res = await svc.CreateBizColumnAsync(r ?? new MstBizColumn(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-biz-column/{bizType}/{bizCol}")]
    public async Task<IActionResult> UpdateBizColumn(string bizType, string bizCol, [FromBody] MstBizColumnUpdateReq? r)
    {
        var res = await svc.UpdateBizColumnAsync(bizType, bizCol, r ?? new MstBizColumnUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-biz-column/{bizType}/{bizCol}")]
    public async Task<IActionResult> DeleteBizColumn(string bizType, string bizCol)
    {
        var res = await svc.DeleteBizColumnAsync(bizType, bizCol);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-channel-email-config")]
    public async Task<IActionResult> ListChannelEmailConfigs([FromQuery] string? mailFrom) =>
        Ok(new { items = await svc.ListChannelEmailConfigsAsync(mailFrom) });

    [HttpPost("api/v1/mst-channel-email-config")]
    public async Task<IActionResult> SaveChannelEmailConfig([FromBody] MstChannelEmailConfig? r)
    {
        var res = await svc.SaveChannelEmailConfigAsync(r ?? new MstChannelEmailConfig(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-channel-email-config/{id:int}")]
    public async Task<IActionResult> UpdateChannelEmailConfig(int id, [FromBody] MstChannelEmailConfigUpdateReq? r)
    {
        var res = await svc.UpdateChannelEmailConfigAsync(id, r ?? new MstChannelEmailConfigUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-channel-email-config/{id:int}")]
    public async Task<IActionResult> DeleteChannelEmailConfig(int id)
    {
        var res = await svc.DeleteChannelEmailConfigAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-channel-sms")]
    public async Task<IActionResult> ListChannelSms([FromQuery] string? code) =>
        Ok(new { items = await svc.ListChannelSmsAsync(code) });

    [HttpPost("api/v1/mst-channel-sms")]
    public async Task<IActionResult> CreateChannelSms([FromBody] MstChannelSms? r)
    {
        var res = await svc.CreateChannelSmsAsync(r ?? new MstChannelSms(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-channel-sms/{code}")]
    public async Task<IActionResult> UpdateChannelSms(string code, [FromBody] MstChannelSmsUpdateReq? r)
    {
        var res = await svc.UpdateChannelSmsAsync(code, r ?? new MstChannelSmsUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-channel-sms/{code}")]
    public async Task<IActionResult> DeleteChannelSms(string code)
    {
        var res = await svc.DeleteChannelSmsAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-source-data")]
    public async Task<IActionResult> ListSourceDatas([FromQuery] string? sourceDataType, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListSourceDatasAsync(sourceDataType, keyword) });

    [HttpPost("api/v1/mst-source-data")]
    public async Task<IActionResult> CreateSourceData([FromBody] MstSourceData? r)
    {
        var res = await svc.CreateSourceDataAsync(r ?? new MstSourceData(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-source-data/{code}")]
    public async Task<IActionResult> UpdateSourceData(string code, [FromBody] MstSourceDataUpdateReq? r)
    {
        var res = await svc.UpdateSourceDataAsync(code, r ?? new MstSourceDataUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-source-data/{code}")]
    public async Task<IActionResult> DeleteSourceData(string code)
    {
        var res = await svc.DeleteSourceDataAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-param-submiss-form-type")]
    public async Task<IActionResult> ListParamFormTypes([FromQuery] string? paramSfType) =>
        Ok(new { items = await svc.ListParamFormTypesAsync(paramSfType) });

    [HttpPost("api/v1/mst-param-submiss-form-type")]
    public async Task<IActionResult> CreateParamFormType([FromBody] MstParamSubmissFormType? r)
    {
        var res = await svc.CreateParamFormTypeAsync(r ?? new MstParamSubmissFormType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-param-submiss-form-type/{paramSfType}")]
    public async Task<IActionResult> UpdateParamFormType(string paramSfType, [FromBody] MstParamSubmissFormTypeUpdateReq? r)
    {
        var res = await svc.UpdateParamFormTypeAsync(paramSfType, r ?? new MstParamSubmissFormTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-param-submiss-form-type/{paramSfType}")]
    public async Task<IActionResult> DeleteParamFormType(string paramSfType)
    {
        var res = await svc.DeleteParamFormTypeAsync(paramSfType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-param-submiss-form")]
    public async Task<IActionResult> SearchParamForms([FromQuery] string? paramSfType, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchParamFormsAsync(paramSfType, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/mst-param-submiss-form")]
    public async Task<IActionResult> CreateParamForm([FromBody] MstParamSubmissForm? r)
    {
        var res = await svc.CreateParamFormAsync(r ?? new MstParamSubmissForm(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-param-submiss-form/{paramSfCode}")]
    public async Task<IActionResult> UpdateParamForm(string paramSfCode, [FromBody] MstParamSubmissFormUpdateReq? r)
    {
        var res = await svc.UpdateParamFormAsync(paramSfCode, r ?? new MstParamSubmissFormUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-param-submiss-form/{paramSfCode}")]
    public async Task<IActionResult> DeleteParamForm(string paramSfCode)
    {
        var res = await svc.DeleteParamFormAsync(paramSfCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
