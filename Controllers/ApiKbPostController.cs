using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Knowledge Base â€” port 1:1 <c>KbController.cs</c> â€” <c>KB_Post</c>.
/// </summary>
[ApiController]
[Route("api/v1/kb-posts")]
[Produces("application/json")]
public class ApiKbPostController(IKbPostService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? title,
        [FromQuery] string? categoryCode,
        [FromQuery] bool? isPublished,
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(title, categoryCode, isPublished, q, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{postId}")]
    public async Task<IActionResult> GetByPostId(string postId, [FromQuery] bool countView = false)
    {
        var post = await svc.GetByPostIdAsync(postId, countView);
        if (post == null)
            return NotFound(new { ok = false, errorCode = KbPostErr.Kb_PostNotFound, error = $"KhĂ´ng tĂ¬m tháº¥y bĂ i viáº¿t '{postId}'." });
        return Ok(ToDto(post));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] KbPostCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = KbPostErr.InvalidInput, error = "Body JSON rá»—ng." });

        var entity = new KbPost
        {
            PostId = r.PostId ?? "",
            Title = r.Title ?? "",
            Summary = r.Summary,
            Content = r.Content ?? "",
            CategoryCode = r.CategoryCode ?? "CHUNG",
            IsPublished = r.IsPublished ?? true
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{postId}")]
    public async Task<IActionResult> Update(string postId, [FromBody] KbPostUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = KbPostErr.InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateAsync(postId, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPatch("{postId}/publish")]
    public async Task<IActionResult> TogglePublish(string postId)
    {
        var res = await svc.TogglePublishAsync(postId, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{postId}")]
    public async Task<IActionResult> Delete(string postId)
    {
        var res = await svc.DeleteAsync(postId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(KbPost p) => new
    {
        p.Id,
        p.PostId,
        p.Title,
        p.Summary,
        p.Content,
        p.CategoryCode,
        p.IsPublished,
        p.ViewCount,
        p.CreatedBy,
        p.CreatedDate,
        p.ModifiedBy,
        p.ModifiedDate
    };
}

public class KbPostCreateDto
{
    public string? PostId { get; set; }
    public string? Title { get; set; }
    public string? Summary { get; set; }
    public string? Content { get; set; }
    public string? CategoryCode { get; set; }
    public bool? IsPublished { get; set; }
}
