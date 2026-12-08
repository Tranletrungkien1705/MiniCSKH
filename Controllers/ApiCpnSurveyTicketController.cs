using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Chiáº¿n dá»‹ch kháº£o sĂ¡t eTicket â€” port 1:1 <c>Cpn_SurveyTicketController.cs</c> â€” <c>Cpn_SurveyTicket</c>.
/// </summary>
[ApiController]
[Route("api/v1/cpn-survey-tickets")]
[Produces("application/json")]
public class ApiCpnSurveyTicketController(ICpnSurveyZaloService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? cpnSvTicketCode,
        [FromQuery] string? cpnSvTicketName,
        [FromQuery] string? status,
        [FromQuery] string? ticketType,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchSurveyTicketsAsync(cpnSvTicketCode, cpnSvTicketName, status, ticketType, page, pageSize);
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
        var view = await svc.GetSurveyTicketDetailAsync(code);
        if (view == null)
            return NotFound(new { ok = false, errorCode = CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound, error = $"KhĂ´ng tĂ¬m tháº¥y chiáº¿n dá»‹ch kháº£o sĂ¡t '{code}'." });

        return Ok(new
        {
            campaign = ToDto(view.Campaign),
            responses = view.Responses.Select(ToSurveyRowDto)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CpnSurveyTicketCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnSurveyZaloErr.CpnSurveyTicketCreate_InvalidInput, error = "Body JSON rá»—ng." });

        var entity = new CpnSurveyTicket
        {
            CpnSvTicketCode = r.CpnSvTicketCode ?? "",
            CpnSvTicketName = r.CpnSvTicketName ?? "",
            SurveyScope = r.SurveyScope ?? CpnSurveyZaloConst.SCOPE_ALL,
            CompleteDate = r.CompleteDate,
            TicketType = r.TicketType,
            OrgIDCreate = r.OrgIDCreate,
            OrgNameCreate = r.OrgNameCreate,
            CpnSvTKStatus = r.CpnSvTKStatus ?? CpnSurveyZaloConst.STATUS_PENDING,
            AgentTicketTypeName = r.AgentTicketTypeName,
            CustomerTicketTypeName = r.CustomerTicketTypeName
        };

        var res = await svc.CreateSurveyTicketAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, [FromBody] CpnSurveyTicketUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnSurveyZaloErr.CpnSurveyTicketUpdate_InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateSurveyTicketAsync(code, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{code}/approve")]
    public async Task<IActionResult> Approve(string code)
    {
        var res = await svc.ApproveSurveyTicketAsync(code, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{code}/responses")]
    public async Task<IActionResult> RecordResponse(string code, [FromBody] EtTicketSurveyReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = CpnSurveyZaloErr.CpnSurveyTicketUpdate_InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.RecordTicketSurveyAsync(code, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToSurveyRowDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteSurveyTicketAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(CpnSurveyTicket c) => new
    {
        c.Id,
        c.CpnSvTicketCode,
        c.NetworkID,
        c.CpnSvTicketName,
        c.SurveyScope,
        c.CompleteDate,
        c.QtyTicket,
        c.QtySent,
        c.QtyRespond,
        c.DeploySuccessRate,
        c.SatisfactionRate,
        c.TicketType,
        c.OrgIDCreate,
        c.OrgNameCreate,
        c.AgentTicketTypeName,
        c.CustomerTicketTypeName,
        c.CpnSvTKStatus,
        statusText = c.StatusText,
        c.CreateDTimeUTC,
        c.CreateBy,
        c.CreateByName,
        c.LUDTimeUTC,
        c.LUBy,
        c.ApproveDTimeUTC,
        c.ApproveBy,
        c.ApproveByName,
        c.LogLUDTimeUTC,
        c.LogLUBy
    };

    private static object ToSurveyRowDto(EtTicketCpnSurvey r) => new
    {
        r.Id,
        r.TicketID,
        r.ColCode,
        r.CpnSvTicketCode,
        r.ColValue,
        r.ColCaption,
        r.ColDataType,
        r.OrderIdx,
        r.FlagIsColDynamic,
        r.FlagIsNotNull,
        r.JsonListOption,
        r.CreateDTimeUTC,
        r.CreateBy,
        r.RespondDTimeUTC,
        r.RespondBy,
        r.LogLUDTimeUTC,
        r.LogLUBy
    };
}

public class CpnSurveyTicketCreateDto
{
    public string? CpnSvTicketCode { get; set; }
    public string? CpnSvTicketName { get; set; }
    public string? SurveyScope { get; set; }
    public string? CompleteDate { get; set; }
    public string? TicketType { get; set; }
    public string? OrgIDCreate { get; set; }
    public string? OrgNameCreate { get; set; }
    public string? CpnSvTKStatus { get; set; }
    public string? AgentTicketTypeName { get; set; }
    public string? CustomerTicketTypeName { get; set; }
}
