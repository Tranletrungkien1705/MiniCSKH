using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Zalo OA, NSGate, Mẫu ZNS &amp; Ảnh riêng — port 1:1 <c>MstSv_Mst_OA</c>, <c>Zalo_Account</c>, <c>ZaloOA</c>, <c>ZaloTemplateDtl</c>, <c>Mst_ImagePrivateConfig</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiZaloOaChannelController(IZaloOaChannelService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mstsv-mst-oa")]
    public async Task<IActionResult> ListMstSvOas([FromQuery] string? oaId, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListMstSvOasAsync(oaId, flagActive) });

    [HttpPost("api/v1/mstsv-mst-oa")]
    public async Task<IActionResult> CreateMstSvOa([FromBody] MstSvMstOa? r)
    {
        var res = await svc.CreateMstSvOaAsync(r ?? new MstSvMstOa(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mstsv-mst-oa/{oaId}")]
    public async Task<IActionResult> UpdateMstSvOa(string oaId, [FromBody] MstSvMstOaUpdateReq? r)
    {
        var res = await svc.UpdateMstSvOaAsync(oaId, r ?? new MstSvMstOaUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mstsv-mst-oa/{oaId}")]
    public async Task<IActionResult> DeleteMstSvOa(string oaId)
    {
        var res = await svc.DeleteMstSvOaAsync(oaId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/zalo-account")]
    public async Task<IActionResult> ListZaloAccounts([FromQuery] string? userId, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListZaloAccountsAsync(userId, keyword) });

    [HttpPost("api/v1/zalo-account")]
    public async Task<IActionResult> CreateZaloAccount([FromBody] ZaloAccount? r)
    {
        var res = await svc.CreateZaloAccountAsync(r ?? new ZaloAccount(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/zalo-account/{userId}")]
    public async Task<IActionResult> DeleteZaloAccount(string userId)
    {
        var res = await svc.DeleteZaloAccountAsync(userId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/zalo-oa")]
    public async Task<IActionResult> ListZaloOaConfigs([FromQuery] string? zaloId) =>
        Ok(new { items = await svc.ListZaloOaConfigsAsync(zaloId) });

    [HttpPost("api/v1/zalo-oa")]
    public async Task<IActionResult> CreateZaloOaConfig([FromBody] ZaloOaConfigCreateDto? r)
    {
        var model = r == null ? new ZaloOaConfig() : new ZaloOaConfig
        {
            SrcZaloOaId = r.SrcZaloOaId,
            SrcOrgID = r.SrcOrgID,
            ZaloId = r.ZaloId ?? "",
            AccessToken = r.AccessToken,
            Name = r.Name ?? "",
            Image = r.Image,
            Detail = r.Detail,
            IsActive = r.IsActive
        };
        var res = await svc.CreateZaloOaConfigAsync(model);
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/zalo-oa/{zaloId}")]
    public async Task<IActionResult> UpdateZaloOaConfig(string zaloId, [FromBody] ZaloOaConfigUpdateReq? r)
    {
        var res = await svc.UpdateZaloOaConfigAsync(zaloId, r ?? new ZaloOaConfigUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/zalo-oa/{zaloId}")]
    public async Task<IActionResult> DeleteZaloOaConfig(string zaloId)
    {
        var res = await svc.DeleteZaloOaConfigAsync(zaloId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/zalo-template-dtl")]
    public async Task<IActionResult> ListTemplates([FromQuery] string? templateId, [FromQuery] string? status) =>
        Ok(new { items = await svc.ListTemplatesAsync(templateId, status) });

    [HttpPost("api/v1/zalo-template-dtl")]
    public async Task<IActionResult> CreateTemplate([FromBody] ZaloTemplateDtlRec? r)
    {
        var res = await svc.CreateTemplateAsync(r ?? new ZaloTemplateDtlRec());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/zalo-template-dtl/{templateId}")]
    public async Task<IActionResult> UpdateTemplate(string templateId, [FromBody] ZaloTemplateDtlUpdateReq? r)
    {
        var res = await svc.UpdateTemplateAsync(templateId, r ?? new ZaloTemplateDtlUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/zalo-template-dtl/{templateId}")]
    public async Task<IActionResult> DeleteTemplate(string templateId)
    {
        var res = await svc.DeleteTemplateAsync(templateId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/image-private-config")]
    public async Task<IActionResult> ListImageConfigs([FromQuery] string? networkId) =>
        Ok(new { items = await svc.ListImageConfigsAsync(networkId) });

    [HttpPut("api/v1/image-private-config"), HttpPost("api/v1/image-private-config")]
    public async Task<IActionResult> UpsertImageConfig([FromBody] MstImagePrivateConfig? r)
    {
        var res = await svc.UpsertImageConfigAsync(r ?? new MstImagePrivateConfig());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class ZaloOaConfigCreateDto
{
    public long SrcZaloOaId { get; set; }
    public long SrcOrgID { get; set; }
    public string? ZaloId { get; set; }
    public string? AccessToken { get; set; }
    public string? Name { get; set; }
    public string? Image { get; set; }
    public string? Detail { get; set; }
    public bool IsActive { get; set; } = true;
}
