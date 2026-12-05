using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Agent &amp; Lịch sử gọi chiến dịch — port 1:1 <c>Cpn_CampaignAgent</c>, <c>Cpn_CampaignCustomerCallHist</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCpnCampaignCallController(ICpnCampaignCallService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/cpn-campaign-agent")]
    public async Task<IActionResult> ListAgents([FromQuery] string? campaignCode, [FromQuery] string? agentCode) =>
        Ok(new { items = await svc.ListAgentsAsync(campaignCode, agentCode) });

    [HttpPost("api/v1/cpn-campaign-agent")]
    public async Task<IActionResult> AssignAgent([FromBody] CpnAgentAssignDto? r)
    {
        var res = await svc.AssignAgentAsync(r?.CampaignCode ?? "", r?.AgentCode ?? "", r?.AgentName, CurrentUser(), r?.OrgID);
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/cpn-campaign-agent/{id:int}")]
    public async Task<IActionResult> RemoveAgent(int id)
    {
        var res = await svc.RemoveAgentAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/cpn-campaign-call-hist")]
    public async Task<IActionResult> SearchCallHist([FromQuery] string? campaignCode, [FromQuery] string? agentCode, [FromQuery] string? phone, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCallHistAsync(campaignCode, agentCode, phone, status, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/cpn-campaign-call-hist")]
    public async Task<IActionResult> LogCallHist([FromBody] CpnCampaignCustomerCallHist? r)
    {
        var res = await svc.LogCallHistAsync(r ?? new CpnCampaignCustomerCallHist(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/cpn-campaign-call-hist/{id:int}")]
    public async Task<IActionResult> UpdateCallHist(int id, [FromBody] CpnCallHistUpdateReq? r)
    {
        var res = await svc.UpdateCallHistAsync(id, r ?? new CpnCallHistUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/cpn-campaign-call-hist/{id:int}")]
    public async Task<IActionResult> DeleteCallHist(int id)
    {
        var res = await svc.DeleteCallHistAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public record CpnAgentAssignDto(string? CampaignCode, string? AgentCode, string? AgentName = null, string? OrgID = null);
