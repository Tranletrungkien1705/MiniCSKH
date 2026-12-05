using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Lịch sử bài viết KB — port 1:1 <c>Hst_KBPost</c>, <c>Hst_KBPostCategory</c>, <c>Hst_KBPostTag</c>.</summary>
[ApiController]
[Route("api/v1/hst-kb-post")]
[Produces("application/json")]
public class ApiHstKbPostController(IHstKbPostService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? hstPostNo, [FromQuery] string? postCode, [FromQuery] string? title, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchHistoryAsync(hstPostNo, postCode, title, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("{hstPostNo}")]
    public async Task<IActionResult> GetDetail(string hstPostNo)
    {
        var d = await svc.GetDetailAsync(hstPostNo);
        return d == null ? NotFound(new { ok = false, errorCode = HstKbPostErr.Hst_KBPost_Get, error = $"Không tìm thấy lịch sử '{hstPostNo}'." }) : Ok(d);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] HstKbPostCreateDto? r)
    {
        if (r == null) return BadRequest(new { ok = false, errorCode = HstKbPostErr.KB_Post_Create_InvalidInput, error = "Body JSON rỗng." });
        var model = new HstKbPost
        {
            HstPostNo = r.HstPostNo ?? "",
            PostCode = r.PostCode ?? "",
            SrcOrgID = r.SrcOrgID,
            NetworkID = r.NetworkID,
            Title = r.Title ?? "",
            Detail = r.Detail,
            DetailText = r.DetailText,
            Synopsis = r.Synopsis,
            PostStatus = r.PostStatus,
            ShareType = r.ShareType,
            FlagEdit = r.FlagEdit,
            FlagShare = r.FlagShare,
            TotalView = r.TotalView,
            kbc_CategoryCode = r.kbc_CategoryCode,
            kbc_CategoryName = r.kbc_CategoryName,
            EffectiveDateFrom = r.EffectiveDateFrom,
            EffectiveDateTo = r.EffectiveDateTo,
            PublishDTime = r.PublishDTime,
            HstActionType = r.HstActionType
        };
        var res = await svc.CreateHistoryAsync(model, r.Lst_Hst_KBPostCategory, r.Lst_Hst_KBPostTag, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{hstPostNo}")]
    public async Task<IActionResult> Update(string hstPostNo, [FromBody] HstKbPostUpdateReq? r)
    {
        var res = await svc.UpdateHistoryAsync(hstPostNo, r ?? new HstKbPostUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{hstPostNo}")]
    public async Task<IActionResult> Delete(string hstPostNo)
    {
        var res = await svc.DeleteHistoryAsync(hstPostNo);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class HstKbPostCreateDto
{
    public string? HstPostNo { get; set; }
    public string? PostCode { get; set; }
    public string? SrcOrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? Title { get; set; }
    public string? Detail { get; set; }
    public string? DetailText { get; set; }
    public string? Synopsis { get; set; }
    public string? PostStatus { get; set; }
    public string? ShareType { get; set; }
    public bool FlagEdit { get; set; }
    public bool FlagShare { get; set; }
    public int TotalView { get; set; }
    public string? kbc_CategoryCode { get; set; }
    public string? kbc_CategoryName { get; set; }
    public string? EffectiveDateFrom { get; set; }
    public string? EffectiveDateTo { get; set; }
    public string? PublishDTime { get; set; }
    public string? HstActionType { get; set; }
    public List<HstKbPostCategory>? Lst_Hst_KBPostCategory { get; set; }
    public List<HstKbPostTag>? Lst_Hst_KBPostTag { get; set; }
}
