using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Chiáº¿n dá»‹ch Zalo OA/ZNS â€” port 1:1 <c>Cpn_ZaloCampaignController.cs</c> â€” <c>Cpn_ZaloCampaign</c>.
/// </summary>
[ApiController]
[Route("api/v1/cpn-zalo-campaigns")]
[Produces("application/json")]
public class ApiCpnZaloCampaignController(ICpnSurveyZaloService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? zaloCpnCode,
        [FromQuery] string? zaloCpnName,
        [FromQuery] string? status,
        [FromQuery] string? zaloSendType,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchZaloCampaignsAsync(zaloCpnCode, zaloCpnName, status, zaloSendType, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> Detail(string code)
    {
        var view = await svc.GetZaloCampaignDetailAsync(code);
        if (view == null)
            return NotFound(new { ok = false, errorCode = CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound, error = $"KhĂ´ng tĂ¬m tháº¥y chiáº¿n dá»‹ch Zalo '{code}'." });

        return Ok(new
        {
            campaign = ToDto(view.Campaign),
            details = view.Details.Select(ToDtlDto)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CpnZaloCampaignCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnSurveyZaloErr.CpnZaloCampaignAdd_InvalidInput, error = "Body JSON rá»—ng." });

        var entity = new CpnZaloCampaign
        {
            ZaloCpnCode = r.ZaloCpnCode ?? "",
            ZaloCpnName = r.ZaloCpnName ?? "",
            CampaignTypeCode = r.CampaignTypeCode,
            ZaloSendType = r.ZaloSendType ?? CpnSurveyZaloConst.ZALO_SEND_ZNS,
            SubFormCode = r.SubFormCode,
            SubFormName = r.SubFormName,
            IDZNS = r.IDZNS,
            ZaloCpnStatus = r.ZaloCpnStatus ?? CpnSurveyZaloConst.STATUS_PENDING
        };

        var res = await svc.CreateZaloCampaignAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, [FromBody] CpnZaloCampaignUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnSurveyZaloErr.CpnZaloCampaignAdd_InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateZaloCampaignAsync(code, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{code}/recipients")]
    public async Task<IActionResult> AddRecipient(string code, [FromBody] ZaloRecipientReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnSurveyZaloErr.CpnZaloCampaignAdd_InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.AddZaloRecipientAsync(code, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDtlDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{code}/send")]
    public async Task<IActionResult> ApproveAndSend(string code)
    {
        var res = await svc.ApproveAndSendZaloCampaignAsync(code, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteZaloCampaignAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(CpnZaloCampaign c) => new
    {
        c.Id,
        c.ZaloCpnCode,
        c.ZaloCpnName,
        c.CampaignTypeCode,
        c.ZaloSendType,
        c.SubFormCode,
        c.SubFormName,
        c.IDZNS,
        c.ZaloCpnStatus,
        statusText = c.StatusText,
        c.QtyMsg,
        c.QtySent,
        c.QtyNotSent,
        c.QtySuccess,
        c.QtyNotSuccess,
        c.CreateDTimeUTC,
        c.CreateBy,
        c.LUDTimeUTC,
        c.LUBy,
        c.ApproveDTimeUTC,
        c.AprroveBy,
        c.LogLUDTimeUTC,
        c.LogLUBy
    };

    private static object ToDtlDto(CpnZaloCampaignDtl d) => new
    {
        d.Id,
        d.ZaloCpnCode,
        d.Idx,
        d.CustomerCodeSys,
        d.CustomerCode,
        d.CustomerName,
        d.CustomerPhone,
        d.ZaloUserID,
        d.SendError,
        d.SendJson,
        d.FlagSentZalo,
        d.FlagSentSuccess,
        d.SentDTimeUTC,
        d.SentBy,
        d.ZaloCpnDtlStatus,
        d.TrackingId,
        d.LogLUDTimeUTC,
        d.LogLUBy
    };
}

public class CpnZaloCampaignCreateDto
{
    public string? ZaloCpnCode { get; set; }
    public string? ZaloCpnName { get; set; }
    public string? CampaignTypeCode { get; set; }
    public string? ZaloSendType { get; set; }
    public string? SubFormCode { get; set; }
    public string? SubFormName { get; set; }
    public string? IDZNS { get; set; }
    public string? ZaloCpnStatus { get; set; }
}
