using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Thiết lập Nhắc việc &amp; Nhận thông báo eTicket — port 1:1 <c>Mst_EstablishRemindETicket</c> &amp; <c>Mst_EstablishReceiveNotifyETicket</c>.
/// </summary>
[ApiController]
[Route("api/v1/establish-remind")]
[Produces("application/json")]
public class ApiEstablishRemindController(IEstablishWorkflowService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? establishId,
        [FromQuery] string? remark,
        [FromQuery] bool? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchRemindAsync(establishId, remark, flagActive, page, pageSize);
        var receivers = await svc.ListReceiveNotifyAsync();
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            receivers = receivers.Select(r => new { r.Id, r.AgentCode, r.su_UserName, r.Remark, r.LogLUDTimeUTC, r.LogLUBy }),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{establishId}")]
    public async Task<IActionResult> GetById(string establishId)
    {
        var item = await svc.GetRemindByIdAsync(establishId);
        if (item == null)
            return NotFound(new { ok = false, errorCode = EstablishErr.Mst_EstablishRemindETicket_CheckDB_EstablishIDNotFound, error = $"Không tìm thấy thiết lập '{establishId}'." });
        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EstablishRemindCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = EstablishErr.Mst_EstablishRemindETicket_Create_InvalidInput, error = "Body JSON rỗng." });

        var entity = new MstEstablishRemindETicket
        {
            EstablishID = r.EstablishID ?? "",
            FlagNotifySystem = r.FlagNotifySystem ?? true,
            FlagNotifyEmail = r.FlagNotifyEmail ?? false,
            FlagNotifySMS = r.FlagNotifySMS ?? false,
            FlagNotifyZalo = r.FlagNotifyZalo ?? false,
            SubFormCodeEmail = r.SubFormCodeEmail,
            SubFormCodeSMS = r.SubFormCodeSMS,
            SubFormCodeZalo = r.SubFormCodeZalo,
            FlagActive = r.FlagActive ?? true,
            Remark = r.Remark
        };

        var res = await svc.CreateRemindAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{establishId}")]
    public async Task<IActionResult> Update(string establishId, [FromBody] EstablishRemindUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = EstablishErr.Mst_EstablishRemindETicket_Create_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.UpdateRemindAsync(establishId, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{establishId}")]
    public async Task<IActionResult> Delete(string establishId)
    {
        var res = await svc.DeleteRemindAsync(establishId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("receivers")]
    public async Task<IActionResult> AddReceiver([FromBody] ReceiveNotifyDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = EstablishErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.AddReceiveNotifyAsync(r.AgentCode ?? "", r.Remark, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("receivers/{id:int}")]
    public async Task<IActionResult> RemoveReceiver(int id)
    {
        var res = await svc.RemoveReceiveNotifyAsync(id);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstEstablishRemindETicket e) => new
    {
        e.Id,
        e.EstablishID,
        e.NetworkID,
        e.FlagNotifySystem,
        e.FlagNotifyEmail,
        e.FlagNotifySMS,
        e.FlagNotifyZalo,
        e.SubFormCodeEmail,
        e.SubFormCodeSMS,
        e.SubFormCodeZalo,
        e.FlagActive,
        e.Remark,
        e.LogLUDTimeUTC,
        e.LogLUBy
    };
}

public class EstablishRemindCreateDto
{
    public string? EstablishID { get; set; }
    public bool? FlagNotifySystem { get; set; }
    public bool? FlagNotifyEmail { get; set; }
    public bool? FlagNotifySMS { get; set; }
    public bool? FlagNotifyZalo { get; set; }
    public string? SubFormCodeEmail { get; set; }
    public string? SubFormCodeSMS { get; set; }
    public string? SubFormCodeZalo { get; set; }
    public bool? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public class ReceiveNotifyDto
{
    public string? AgentCode { get; set; }
    public string? Remark { get; set; }
}
