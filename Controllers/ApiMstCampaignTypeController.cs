using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Loại chiến dịch CSKH — port 1:1 <c>TblMst_CampaignType</c>.</summary>
[ApiController]
[Route("api/v1/mst-campaign-type")]
[Produces("application/json")]
public class ApiMstCampaignTypeController(IMstCampaignTypeService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? campaignTypeCode,
        [FromQuery] string? campaignTypeName,
        [FromQuery] string? flagActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(campaignTypeCode, campaignTypeName, flagActive, page, pageSize);
        return Ok(new { items = res.Items.Select(ToDto), res.Total, res.Page, res.PageSize });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var item = await svc.GetByCodeAsync(code);
        return item == null
            ? NotFound(new { ok = false, errorCode = MstCampaignTypeErr.Mst_CampaignType_CheckDB_CampaignTypeCodeNotFound, error = $"Không tìm thấy loại chiến dịch '{code}'." })
            : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstCampaignTypeCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstCampaignTypeErr.Mst_CampaignType_Create_InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.CreateAsync(new MstCampaignType
        {
            CampaignTypeCode = r.CampaignTypeCode ?? "",
            OrgID = r.OrgID,
            NetworkID = r.NetworkID,
            CampaignTypeName = r.CampaignTypeName ?? "",
            CampaignTypeDesc = r.CampaignTypeDesc,
            Remark = r.Remark,
            FlagActive = r.FlagActive ?? MstTicketConst.FLAG_ACTIVE
        }, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, [FromBody] MstCampaignTypeUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstCampaignTypeErr.Mst_CampaignType_Update_InvalidInput, error = "Body JSON rỗng." });
        var res = await svc.UpdateAsync(code, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await svc.DeleteAsync(code);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstCampaignType c) => new
    {
        c.Id, c.CampaignTypeCode, c.OrgID, c.NetworkID, c.CampaignTypeName, c.CampaignTypeDesc,
        c.Remark, c.FlagActive, activeText = c.ActiveText, c.LogLUDTimeUTC, c.LogLUBy
    };
}

public class MstCampaignTypeCreateDto
{
    public string? CampaignTypeCode { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? CampaignTypeName { get; set; }
    public string? CampaignTypeDesc { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}
