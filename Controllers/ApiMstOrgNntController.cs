using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Tổ chức &amp; Đơn vị NNT — port 1:1 <c>Mst_Org</c>, <c>Mst_NNT</c>, <c>Mst_NNTType</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiMstOrgNntController(IMstOrgNntService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-org")]
    public async Task<IActionResult> SearchOrgs([FromQuery] string? orgId, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.SearchOrgsAsync(orgId, flagActive) });

    [HttpPost("api/v1/mst-org")]
    public async Task<IActionResult> CreateOrg([FromBody] MstOrg? r)
    {
        var res = await svc.CreateOrgAsync(r ?? new MstOrg(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-org/{orgId}")]
    public async Task<IActionResult> UpdateOrg(string orgId, [FromBody] MstOrgUpdateReq? r)
    {
        var res = await svc.UpdateOrgAsync(orgId, r ?? new MstOrgUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-org/{orgId}")]
    public async Task<IActionResult> DeleteOrg(string orgId)
    {
        var res = await svc.DeleteOrgAsync(orgId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-nnt")]
    public async Task<IActionResult> SearchNnts([FromQuery] string? mst, [FromQuery] string? name, [FromQuery] string? nntType, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchNntsAsync(mst, name, nntType, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/mst-nnt/{mst}")]
    public async Task<IActionResult> GetNnt(string mst)
    {
        var item = await svc.GetNntAsync(mst);
        return item == null ? NotFound(new { ok = false, errorCode = MstOrgNntErr.Mst_NNT_Update_InvalidInput, error = $"Không tìm thấy MST '{mst}'." }) : Ok(item);
    }

    [HttpPost("api/v1/mst-nnt")]
    public async Task<IActionResult> CreateNnt([FromBody] MstNnt? r)
    {
        var res = await svc.CreateNntAsync(r ?? new MstNnt(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-nnt/{mst}")]
    public async Task<IActionResult> UpdateNnt(string mst, [FromBody] MstNntUpdateReq? r)
    {
        var res = await svc.UpdateNntAsync(mst, r ?? new MstNntUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-nnt/{mst}")]
    public async Task<IActionResult> DeleteNnt(string mst)
    {
        var res = await svc.DeleteNntAsync(mst);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-nnt-type")]
    public async Task<IActionResult> ListNntTypes() => Ok(new { items = await svc.ListNntTypesAsync() });

    [HttpPost("api/v1/mst-nnt-type")]
    public async Task<IActionResult> CreateNntType([FromBody] MstNntType? r)
    {
        var res = await svc.CreateNntTypeAsync(r ?? new MstNntType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
