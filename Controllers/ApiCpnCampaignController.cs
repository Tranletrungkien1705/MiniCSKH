using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Quáº£n lĂ½ Chiáº¿n dá»‹ch CSKH â€” port 1:1 <c>CpnCampaignController.cs</c> / <c>CpnCampaignCustomerController.cs</c> / <c>CpnSurveyTicketController.cs</c> â€” <c>CpnCampaign</c>.
/// </summary>
[ApiController]
[Route("api/v1/cpn-campaigns")]
[Produces("application/json")]
public class ApiCpnCampaignController(ICpnCampaignService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? campaignCode,
        [FromQuery] string? campaignName,
        [FromQuery] int? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(campaignCode, campaignName, status, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{campaignCode}")]
    public async Task<IActionResult> Detail(string campaignCode)
    {
        var view = await svc.GetDetailAsync(campaignCode);
        if (view == null)
            return NotFound(new { ok = false, errorCode = CpnCampaignErr.Campaign_NotFound, error = $"KhĂ´ng tĂ¬m tháº¥y chiáº¿n dá»‹ch '{campaignCode}'." });

        return Ok(new
        {
            campaign = ToDto(view.Campaign),
            stats = view.Stats,
            customers = view.Customers.Select(ToCustomerDto)
        });
    }

    [HttpGet("{campaignCode}/stats")]
    public async Task<IActionResult> Stats(string campaignCode)
    {
        var res = await svc.GetStatsAsync(campaignCode);
        return res.Ok
            ? Ok(res.Data)
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CpnCampaignCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnCampaignErr.InvalidInput, error = "Body JSON rá»—ng." });

        var entity = new CpnCampaign
        {
            CampaignCode = r.CampaignCode ?? "",
            CampaignName = r.CampaignName ?? "",
            CampaignType = r.CampaignType ?? "CALL",
            StartDate = r.StartDate ?? DateTime.Today,
            EndDate = r.EndDate ?? DateTime.Today.AddDays(7),
            Status = r.Status ?? CpnCampaignConst.STATUS_DRAFT,
            Description = r.Description
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{campaignCode}")]
    public async Task<IActionResult> Update(string campaignCode, [FromBody] CpnCampaignUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnCampaignErr.InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateAsync(campaignCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{campaignCode}")]
    public async Task<IActionResult> Delete(string campaignCode)
    {
        var res = await svc.DeleteAsync(campaignCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{campaignCode}/assign")]
    public async Task<IActionResult> AssignCustomer(string campaignCode, [FromBody] CpnAssignCustomerReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnCampaignErr.InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.AssignCustomerAsync(campaignCode, r);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToCustomerDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{campaignCode}/customers/{customerCode}/survey")]
    public async Task<IActionResult> RecordSurvey(string campaignCode, string customerCode, [FromBody] CpnSurveyReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnCampaignErr.InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.RecordSurveyAsync(campaignCode, customerCode, r);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToCustomerDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(CpnCampaign c) => new
    {
        c.Id,
        c.CampaignCode,
        c.CampaignName,
        c.CampaignType,
        c.StartDate,
        c.EndDate,
        c.Status,
        statusText = c.StatusText,
        c.Description,
        c.CreatedBy,
        c.CreatedDate,
        c.ModifiedBy,
        c.ModifiedDate
    };

    private static object ToCustomerDto(CpnCampaignCustomer x) => new
    {
        x.Id,
        x.CampaignCode,
        x.CustomerCode,
        x.CustomerName,
        x.Phone,
        x.Email,
        x.AgentCode,
        x.AgentName,
        x.CallStatus,
        callStatusText = x.CallStatusText,
        x.SurveyScore,
        x.SurveyComment,
        x.AssignedDate,
        x.SurveyedDate
    };
}

public class CpnCampaignCreateDto
{
    public string? CampaignCode { get; set; }
    public string? CampaignName { get; set; }
    public string? CampaignType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? Status { get; set; }
    public string? Description { get; set; }
}
