using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Danh mục Tin tức &amp; Chia sẻ — port 1:1 <c>Mst_BulletinType</c>, <c>Mst_CateShareType</c>, <c>Mst_AudioAnalysisTypeSearch</c>, <c>Mst_ParamPrivate</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiBulletinShareParamController(IBulletinShareParamService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-bulletin-type")]
    public async Task<IActionResult> ListBulletinTypes([FromQuery] string? bulletinType, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListBulletinTypesAsync(bulletinType, flagActive) });

    [HttpPost("api/v1/mst-bulletin-type")]
    public async Task<IActionResult> CreateBulletinType([FromBody] MstBulletinType? r)
    {
        var res = await svc.CreateBulletinTypeAsync(r ?? new MstBulletinType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-bulletin-type/{bulletinType}")]
    public async Task<IActionResult> UpdateBulletinType(string bulletinType, [FromBody] MstBulletinTypeUpdateReq? r)
    {
        var res = await svc.UpdateBulletinTypeAsync(bulletinType, r ?? new MstBulletinTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-bulletin-type/{bulletinType}")]
    public async Task<IActionResult> DeleteBulletinType(string bulletinType)
    {
        var res = await svc.DeleteBulletinTypeAsync(bulletinType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-cate-share-type")]
    public async Task<IActionResult> ListCateShareTypes([FromQuery] string? cateShareType, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListCateShareTypesAsync(cateShareType, flagActive) });

    [HttpPost("api/v1/mst-cate-share-type")]
    public async Task<IActionResult> CreateCateShareType([FromBody] MstCateShareType? r)
    {
        var res = await svc.CreateCateShareTypeAsync(r ?? new MstCateShareType());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-cate-share-type/{cateShareType}")]
    public async Task<IActionResult> UpdateCateShareType(string cateShareType, [FromBody] MstCateShareTypeUpdateReq? r)
    {
        var res = await svc.UpdateCateShareTypeAsync(cateShareType, r ?? new MstCateShareTypeUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-cate-share-type/{cateShareType}")]
    public async Task<IActionResult> DeleteCateShareType(string cateShareType)
    {
        var res = await svc.DeleteCateShareTypeAsync(cateShareType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/audio-analysis-type-search")]
    public async Task<IActionResult> ListAudioAnalysisSearches([FromQuery] string? audioAnalysisType, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListAudioAnalysisSearchesAsync(audioAnalysisType, keyword) });

    [HttpPost("api/v1/audio-analysis-type-search")]
    public async Task<IActionResult> CreateAudioAnalysisSearch([FromBody] MstAudioAnalysisTypeSearch? r)
    {
        var res = await svc.CreateAudioAnalysisSearchAsync(r ?? new MstAudioAnalysisTypeSearch(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/audio-analysis-type-search/{id:int}")]
    public async Task<IActionResult> DeleteAudioAnalysisSearch(int id)
    {
        var res = await svc.DeleteAudioAnalysisSearchAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-param-private")]
    public async Task<IActionResult> ListParamsPrivate([FromQuery] string? paramCode, [FromQuery] string? networkId) =>
        Ok(new { items = await svc.ListParamsPrivateAsync(paramCode, networkId) });

    [HttpPost("api/v1/mst-param-private")]
    [HttpPut("api/v1/mst-param-private")]
    public async Task<IActionResult> UpsertParamPrivate([FromBody] MstParamPrivate? r)
    {
        var res = await svc.UpsertParamPrivateAsync(r ?? new MstParamPrivate(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-param-private/{paramCode}")]
    public async Task<IActionResult> DeleteParamPrivate(string paramCode)
    {
        var res = await svc.DeleteParamPrivateAsync(paramCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
