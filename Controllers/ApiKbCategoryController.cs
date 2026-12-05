using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Danh mục KB &amp; Chia sẻ — port 1:1 <c>KB_Category</c>, <c>KB_PostCategory</c>, <c>KB_PostShareType</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiKbCategoryController(IKbCategoryService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/kb-category")]
    public async Task<IActionResult> SearchCategories([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCategoriesAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/kb-category/{code}")]
    public async Task<IActionResult> GetCategory(string code)
    {
        var item = await svc.GetCategoryAsync(code);
        return item == null ? NotFound(new { ok = false, errorCode = KbCategoryErr.KB_Category_CheckDB_CategoryCodeNotFound, error = $"Không tìm thấy danh mục '{code}'." }) : Ok(item);
    }

    [HttpPost("api/v1/kb-category")]
    public async Task<IActionResult> CreateCategory([FromBody] KbCategory? r)
    {
        var res = await svc.CreateCategoryAsync(r ?? new KbCategory(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/kb-category/{code}")]
    public async Task<IActionResult> UpdateCategory(string code, [FromBody] KbCategoryUpdateReq? r)
    {
        var res = await svc.UpdateCategoryAsync(code, r ?? new KbCategoryUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/kb-category/{code}")]
    public async Task<IActionResult> DeleteCategory(string code)
    {
        var res = await svc.DeleteCategoryAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/kb-post-category")]
    public async Task<IActionResult> ListPostCategories([FromQuery] string? postCode, [FromQuery] string? categoryCode) =>
        Ok(new { items = await svc.ListPostCategoriesAsync(postCode, categoryCode) });

    [HttpPost("api/v1/kb-post-category")]
    public async Task<IActionResult> AddPostCategory([FromBody] KbPostCategoryReq? r)
    {
        var res = await svc.AddPostCategoryAsync(r?.PostCode ?? "", r?.CategoryCode ?? "", CurrentUser(), r?.OrgID, r?.NetworkID);
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/kb-post-category/{id:int}")]
    public async Task<IActionResult> RemovePostCategory(int id)
    {
        var res = await svc.RemovePostCategoryAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/kb-post-share-type")]
    public async Task<IActionResult> ListPostShareTypes([FromQuery] string? postCode) =>
        Ok(new { items = await svc.ListPostShareTypesAsync(postCode) });

    [HttpPost("api/v1/kb-post-share-type")]
    public async Task<IActionResult> SetPostShareType([FromBody] KbPostShareTypeReq? r)
    {
        var res = await svc.SetPostShareTypeAsync(r?.PostCode ?? "", r?.CateShareType ?? "", r?.Remark, CurrentUser(), r?.OrgID, r?.NetworkID);
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/kb-post-share-type/{id:int}")]
    public async Task<IActionResult> RemovePostShareType(int id)
    {
        var res = await svc.RemovePostShareTypeAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public record KbPostCategoryReq(string? PostCode, string? CategoryCode, string? OrgID = null, string? NetworkID = null);
public record KbPostShareTypeReq(string? PostCode, string? CateShareType, string? Remark = null, string? OrgID = null, string? NetworkID = null);
