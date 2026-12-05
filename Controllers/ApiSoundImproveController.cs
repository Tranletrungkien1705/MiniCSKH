using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Cải thiện chất lượng &amp; Phân tích âm thanh cuộc gọi — port 1:1 <c>OrgCall</c>, <c>SvImp_SvImprv*</c>, <c>SvImp_AudioAnalysisDtl</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiSoundImproveController(ISoundImproveService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/org-call")]
    public async Task<IActionResult> ListOrgCalls() =>
        Ok(new { items = await svc.ListOrgCallsAsync() });

    [HttpPost("api/v1/org-call")]
    public async Task<IActionResult> CreateOrgCall([FromBody] OrgCallConfig? r)
    {
        var res = await svc.CreateOrgCallAsync(r ?? new OrgCallConfig());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/org-call/{id:int}")]
    public async Task<IActionResult> DeleteOrgCall(int id)
    {
        var res = await svc.DeleteOrgCallAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/svimp-svimprv")]
    public async Task<IActionResult> ListSvImprvs([FromQuery] string? svImprvCodeSys, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListSvImprvsAsync(svImprvCodeSys, keyword) });

    [HttpPost("api/v1/svimp-svimprv")]
    public async Task<IActionResult> CreateSvImprv([FromBody] SvImpSvImprv? r)
    {
        var res = await svc.CreateSvImprvAsync(r ?? new SvImpSvImprv(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/svimp-svimprv/{svImprvCodeSys}")]
    public async Task<IActionResult> UpdateSvImprv(string svImprvCodeSys, [FromBody] SvImpSvImprvUpdateReq? r)
    {
        var res = await svc.UpdateSvImprvAsync(svImprvCodeSys, r ?? new SvImpSvImprvUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/svimp-svimprv/{svImprvCodeSys}")]
    public async Task<IActionResult> DeleteSvImprv(string svImprvCodeSys)
    {
        var res = await svc.DeleteSvImprvAsync(svImprvCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/svimp-talktime")]
    public async Task<IActionResult> ListTalkTimes([FromQuery] string? svImprvCodeSys) =>
        Ok(new { items = await svc.ListTalkTimesAsync(svImprvCodeSys) });

    [HttpPost("api/v1/svimp-talktime")]
    public async Task<IActionResult> CreateTalkTime([FromBody] SvImpSvImprvCallTalkTime? r)
    {
        var res = await svc.CreateTalkTimeAsync(r ?? new SvImpSvImprvCallTalkTime(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/svimp-talktime/{id:int}")]
    public async Task<IActionResult> DeleteTalkTime(int id)
    {
        var res = await svc.DeleteTalkTimeAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/svimp-honorific")]
    public async Task<IActionResult> ListHonorifics([FromQuery] string? svImprvCodeSys) =>
        Ok(new { items = await svc.ListHonorificsAsync(svImprvCodeSys) });

    [HttpPost("api/v1/svimp-honorific")]
    public async Task<IActionResult> CreateHonorific([FromBody] SvImpSvImprvHonorific? r)
    {
        var res = await svc.CreateHonorificAsync(r ?? new SvImpSvImprvHonorific(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/svimp-honorific/{id:int}")]
    public async Task<IActionResult> DeleteHonorific(int id)
    {
        var res = await svc.DeleteHonorificAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/svimp-audio-analysis")]
    public async Task<IActionResult> ListAudioAnalyses([FromQuery] string? audioAnalysisCodeSys, [FromQuery] string? callId, [FromQuery] string? statusDtl) =>
        Ok(new { items = await svc.ListAudioAnalysesAsync(audioAnalysisCodeSys, callId, statusDtl) });

    [HttpPost("api/v1/svimp-audio-analysis")]
    public async Task<IActionResult> CreateAudioAnalysis([FromBody] SvImpAudioAnalysisDtl? r)
    {
        var res = await svc.CreateAudioAnalysisAsync(r ?? new SvImpAudioAnalysisDtl(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/svimp-audio-analysis/{id:int}")]
    public async Task<IActionResult> DeleteAudioAnalysis(int id)
    {
        var res = await svc.DeleteAudioAnalysisAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
