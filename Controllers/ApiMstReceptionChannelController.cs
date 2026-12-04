using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Kênh tiếp nhận đa kênh — port 1:1 <c>Mst_ReceptionChannel.cs</c>.</summary>
[ApiController]
[Route("api/v1/mst-reception-channel")]
[Produces("application/json")]
public class ApiMstReceptionChannelController(IMstReceptionChannelService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? receptionChannel,
        [FromQuery] string? name,
        [FromQuery] string? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(receptionChannel, name, flagActive, page, pageSize);
        return Ok(new { items = res.Items.Select(ToDto), res.Total, res.Page, res.PageSize });
    }

    [HttpGet("{channelCode}")]
    public async Task<IActionResult> GetByCode(string channelCode)
    {
        var item = await svc.GetByCodeAsync(channelCode);
        return item == null
            ? NotFound(new { ok = false, errorCode = MstReceptionChannelErr.Mst_ReceptionChannel_CheckDB_ReceptionChannelNotFound, error = $"Không tìm thấy kênh '{channelCode}'." })
            : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstReceptionChannelCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidReceptionChannel, error = "Body JSON rỗng." });

        var res = await svc.CreateAsync(new MstReceptionChannel
        {
            ReceptionChannel = r.ReceptionChannel ?? "",
            OrgID = r.OrgID,
            NetworkID = r.NetworkID,
            AgentReceptionChannelName = r.AgentReceptionChannelName ?? "",
            CustomerReceptionChannelName = r.CustomerReceptionChannelName ?? "",
            FlagUseType = r.FlagUseType ?? MstTicketConst.USE_TYPE1,
            FlagActive = r.FlagActive ?? MstTicketConst.FLAG_ACTIVE,
            Remark = r.Remark
        }, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{channelCode}")]
    public async Task<IActionResult> Update(string channelCode, [FromBody] MstReceptionChannelUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidReceptionChannel, error = "Body JSON rỗng." });
        var res = await svc.UpdateAsync(channelCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{channelCode}")]
    public async Task<IActionResult> Delete(string channelCode)
    {
        var res = await svc.DeleteAsync(channelCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstReceptionChannel c) => new
    {
        c.Id, c.OrgID, c.ReceptionChannel, c.NetworkID, c.AgentReceptionChannelName, c.CustomerReceptionChannelName,
        c.FlagUseType, c.FlagActive, activeText = c.ActiveText, c.Remark, c.LogLUDTimeUTC, c.LogLUBy
    };
}

public class MstReceptionChannelCreateDto
{
    public string? ReceptionChannel { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? AgentReceptionChannelName { get; set; }
    public string? CustomerReceptionChannelName { get; set; }
    public string? FlagUseType { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}
