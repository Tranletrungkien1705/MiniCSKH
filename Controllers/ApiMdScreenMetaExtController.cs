using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON MD_MetaScreenTemplate, MD_MetaColGroup, ET_MetaColumn, CtmMap &amp; View_* — port 1:1.</summary>
[ApiController]
[Produces("application/json")]
public class ApiMdScreenMetaExtController(IMdScreenMetaExtService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/md-meta-screen-template")]
    public async Task<IActionResult> ListScreenTemplates([FromQuery] string? scrTplCodeSys, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListScreenTemplatesAsync(scrTplCodeSys, keyword) });

    [HttpPost("api/v1/md-meta-screen-template")]
    public async Task<IActionResult> CreateScreenTemplate([FromBody] MdMetaScreenTemplate? r)
    {
        var res = await svc.CreateScreenTemplateAsync(r ?? new MdMetaScreenTemplate(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/md-meta-screen-template/{scrTplCodeSys}")]
    public async Task<IActionResult> UpdateScreenTemplate(string scrTplCodeSys, [FromBody] MdMetaScreenTemplateUpdateReq? r)
    {
        var res = await svc.UpdateScreenTemplateAsync(scrTplCodeSys, r ?? new MdMetaScreenTemplateUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/md-meta-screen-template/{scrTplCodeSys}")]
    public async Task<IActionResult> DeleteScreenTemplate(string scrTplCodeSys)
    {
        var res = await svc.DeleteScreenTemplateAsync(scrTplCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/md-meta-col-group")]
    public async Task<IActionResult> ListColGroups([FromQuery] string? scrTplCodeSys) =>
        Ok(new { items = await svc.ListColGroupsAsync(scrTplCodeSys) });

    [HttpPost("api/v1/md-meta-col-group")]
    public async Task<IActionResult> CreateColGroup([FromBody] MdMetaColGroup? r)
    {
        var res = await svc.CreateColGroupAsync(r ?? new MdMetaColGroup(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/md-meta-col-group/{colGrpCodeSys}")]
    public async Task<IActionResult> UpdateColGroup(string colGrpCodeSys, [FromBody] MdMetaColGroupUpdateReq? r)
    {
        var res = await svc.UpdateColGroupAsync(colGrpCodeSys, r ?? new MdMetaColGroupUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/md-meta-col-group/{colGrpCodeSys}")]
    public async Task<IActionResult> DeleteColGroup(string colGrpCodeSys)
    {
        var res = await svc.DeleteColGroupAsync(colGrpCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/et-meta-column-ext")]
    public async Task<IActionResult> SearchEtMetaColumns([FromQuery] string? colDataType, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchEtMetaColumnsAsync(colDataType, keyword, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/et-meta-column-ext")]
    public async Task<IActionResult> CreateEtMetaColumn([FromBody] EtMetaColumn? r)
    {
        var res = await svc.CreateEtMetaColumnAsync(r ?? new EtMetaColumn(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/et-meta-column-ext/{ticketColCfgCodeSys}")]
    public async Task<IActionResult> UpdateEtMetaColumn(string ticketColCfgCodeSys, [FromBody] EtMetaColumnUpdateReq? r)
    {
        var res = await svc.UpdateEtMetaColumnAsync(ticketColCfgCodeSys, r ?? new EtMetaColumnUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/et-meta-column-ext/{ticketColCfgCodeSys}")]
    public async Task<IActionResult> DeleteEtMetaColumn(string ticketColCfgCodeSys)
    {
        var res = await svc.DeleteEtMetaColumnAsync(ticketColCfgCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/ctm-map-meta-column")]
    public async Task<IActionResult> ListCtmMaps([FromQuery] string? colCodeSys) =>
        Ok(new { items = await svc.ListCtmMapsAsync(colCodeSys) });

    [HttpPost("api/v1/ctm-map-meta-column")]
    public async Task<IActionResult> CreateCtmMap([FromBody] CtmMapMetaColumnCtmColumn? r)
    {
        var res = await svc.CreateCtmMapAsync(r ?? new CtmMapMetaColumnCtmColumn(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/ctm-map-meta-column/{id:int}")]
    public async Task<IActionResult> DeleteCtmMap(int id)
    {
        var res = await svc.DeleteCtmMapAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/view-group-view")]
    public async Task<IActionResult> ListGroupViews([FromQuery] string? groupViewCode) =>
        Ok(new { items = await svc.ListGroupViewsAsync(groupViewCode) });

    [HttpPost("api/v1/view-group-view")]
    public async Task<IActionResult> CreateGroupView([FromBody] ViewGroupView? r)
    {
        var res = await svc.CreateGroupViewAsync(r ?? new ViewGroupView());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/view-group-view/{groupViewCode}")]
    public async Task<IActionResult> DeleteGroupView(string groupViewCode)
    {
        var res = await svc.DeleteGroupViewAsync(groupViewCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/view-column-view")]
    public async Task<IActionResult> ListColumnViews([FromQuery] string? columnViewCode) =>
        Ok(new { items = await svc.ListColumnViewsAsync(columnViewCode) });

    [HttpPost("api/v1/view-column-view")]
    public async Task<IActionResult> CreateColumnView([FromBody] ViewColumnView? r)
    {
        var res = await svc.CreateColumnViewAsync(r ?? new ViewColumnView());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/view-column-in-group")]
    public async Task<IActionResult> ListColumnInGroups([FromQuery] string? groupViewCode) =>
        Ok(new { items = await svc.ListColumnInGroupsAsync(groupViewCode) });

    [HttpPost("api/v1/view-column-in-group")]
    public async Task<IActionResult> AddColumnInGroup([FromBody] ViewColumnInGroup? r)
    {
        var res = await svc.AddColumnInGroupAsync(r ?? new ViewColumnInGroup());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/view-column-in-group/{id:int}")]
    public async Task<IActionResult> DeleteColumnInGroup(int id)
    {
        var res = await svc.DeleteColumnInGroupAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
