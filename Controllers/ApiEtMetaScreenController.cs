using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Template màn hình động eTicket — port 1:1 <c>ET_MetaScreenTemplate</c>, <c>ET_MetaColGroup</c>, <c>ET_MetaColGroupSpec</c>.</summary>
[ApiController]
[Route("api/v1/et-meta-screen")]
[Produces("application/json")]
public class ApiEtMetaScreenController(IEtMetaScreenService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? codeSys, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchTemplatesAsync(codeSys, name, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("{codeSys}")]
    public async Task<IActionResult> GetDetail(string codeSys)
    {
        var d = await svc.GetDetailAsync(codeSys);
        return d == null ? NotFound(new { ok = false, errorCode = EtMetaScreenErr.ET_MetaScreenTemplate_Get, error = $"Không tìm thấy template '{codeSys}'." }) : Ok(d);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EtMetaScreenTemplate? r)
    {
        var res = await svc.CreateTemplateAsync(r ?? new EtMetaScreenTemplate(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{codeSys}")]
    public async Task<IActionResult> Update(string codeSys, [FromBody] EtMetaScreenUpdateReq? r)
    {
        var res = await svc.UpdateTemplateAsync(codeSys, r ?? new EtMetaScreenUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{codeSys}")]
    public async Task<IActionResult> Delete(string codeSys)
    {
        var res = await svc.DeleteTemplateAsync(codeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("groups")]
    public async Task<IActionResult> AddGroup([FromBody] EtMetaColGroup? r)
    {
        var res = await svc.AddGroupAsync(r ?? new EtMetaColGroup(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("groups/{id:int}")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        var res = await svc.DeleteGroupAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("specs")]
    public async Task<IActionResult> AddSpec([FromBody] EtMetaColGroupSpec? r)
    {
        var res = await svc.AddSpecAsync(r ?? new EtMetaColGroupSpec(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("specs/{id:int}")]
    public async Task<IActionResult> DeleteSpec(int id)
    {
        var res = await svc.DeleteSpecAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
