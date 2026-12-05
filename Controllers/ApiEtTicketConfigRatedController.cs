using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Cấu hình cột eTicket, Cảnh báo Email, Đánh giá &amp; Nhắc việc eTicket — port 1:1 <c>Config_ViewETColumn</c>, <c>Config_EmailNotiCallNoRecord</c>, <c>ET_TicketRated</c>, <c>ET_TicketRemindWork</c>, <c>Cpn_SurveyTicketGen</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiEtTicketConfigRatedController(IEtTicketConfigRatedService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/config-view-et-column")]
    public async Task<IActionResult> ListViewColumns([FromQuery] string? colCodeSys, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListViewColumnsAsync(colCodeSys, keyword) });

    [HttpPost("api/v1/config-view-et-column")]
    public async Task<IActionResult> UpsertViewColumn([FromBody] ConfigViewETColumn? r)
    {
        var res = await svc.UpsertViewColumnAsync(r ?? new ConfigViewETColumn(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/config-view-et-column/{colCodeSys}")]
    public async Task<IActionResult> UpdateViewColumn(string colCodeSys, [FromBody] ConfigViewETColumnUpdateReq? r)
    {
        var res = await svc.UpdateViewColumnAsync(colCodeSys, r ?? new ConfigViewETColumnUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/config-view-et-column/{colCodeSys}")]
    public async Task<IActionResult> DeleteViewColumn(string colCodeSys)
    {
        var res = await svc.DeleteViewColumnAsync(colCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/config-email-noti-call-norecord")]
    public async Task<IActionResult> ListEmailNotiConfigs([FromQuery] string? srcOrgId) =>
        Ok(new { items = await svc.ListEmailNotiConfigsAsync(srcOrgId) });

    [HttpPost("api/v1/config-email-noti-call-norecord")]
    public async Task<IActionResult> UpsertEmailNotiConfig([FromBody] ConfigEmailNotiCallNoRecord? r)
    {
        var res = await svc.UpsertEmailNotiConfigAsync(r ?? new ConfigEmailNotiCallNoRecord(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/config-email-noti-call-norecord/{srcOrgId}")]
    public async Task<IActionResult> UpdateEmailNotiConfig(string srcOrgId, [FromBody] ConfigEmailNotiCallNoRecordUpdateReq? r)
    {
        var res = await svc.UpdateEmailNotiConfigAsync(srcOrgId, r ?? new ConfigEmailNotiCallNoRecordUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/et-ticket-rated")]
    public async Task<IActionResult> SearchTicketRateds([FromQuery] string? ticketId, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchTicketRatedsAsync(ticketId, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/et-ticket-rated")]
    public async Task<IActionResult> SaveTicketRated([FromBody] EtTicketRated? r)
    {
        var res = await svc.SaveTicketRatedAsync(r ?? new EtTicketRated(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/et-ticket-rated/{id:int}")]
    public async Task<IActionResult> UpdateTicketRated(int id, [FromBody] EtTicketRatedUpdateReq? r)
    {
        var res = await svc.UpdateTicketRatedAsync(id, r ?? new EtTicketRatedUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/et-ticket-rated/{id:int}")]
    public async Task<IActionResult> DeleteTicketRated(int id)
    {
        var res = await svc.DeleteTicketRatedAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/et-ticket-remind-work")]
    public async Task<IActionResult> ListRemindWorks([FromQuery] string? ticketId, [FromQuery] string? agentCode) =>
        Ok(new { items = await svc.ListRemindWorksAsync(ticketId, agentCode) });

    [HttpPost("api/v1/et-ticket-remind-work")]
    public async Task<IActionResult> AddRemindWork([FromBody] EtTicketRemindWork? r)
    {
        var res = await svc.AddRemindWorkAsync(r ?? new EtTicketRemindWork(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/et-ticket-remind-work/{id:int}")]
    public async Task<IActionResult> UpdateRemindWork(int id, [FromBody] EtTicketRemindWorkUpdateReq? r)
    {
        var res = await svc.UpdateRemindWorkAsync(id, r ?? new EtTicketRemindWorkUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/et-ticket-remind-work/{id:int}")]
    public async Task<IActionResult> DeleteRemindWork(int id)
    {
        var res = await svc.DeleteRemindWorkAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/cpn-survey-ticket-gen")]
    public async Task<IActionResult> ListSurveyTicketGens([FromQuery] string? cpnSvTicketCode, [FromQuery] string? ticketId) =>
        Ok(new { items = await svc.ListSurveyTicketGensAsync(cpnSvTicketCode, ticketId) });

    [HttpPost("api/v1/cpn-survey-ticket-gen")]
    public async Task<IActionResult> CreateSurveyTicketGen([FromBody] CpnSurveyTicketGen? r)
    {
        var res = await svc.CreateSurveyTicketGenAsync(r ?? new CpnSurveyTicketGen());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
