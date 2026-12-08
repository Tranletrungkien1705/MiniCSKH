using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Quáº£n lĂ½ NhĂ£n/Tag â€” port 1:1 <c>Mst_TagController.cs</c> â€” <c>Mst_Tag</c>.
/// </summary>
[ApiController]
[Route("api/v1/tags")]
[Produces("application/json")]
public class ApiMstTagController(IMstTagService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? tagCode,
        [FromQuery] string? tagName,
        [FromQuery] string? tagType,
        [FromQuery] int? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(tagCode, tagName, tagType, status, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{tagCode}")]
    public async Task<IActionResult> GetByCode(string tagCode)
    {
        var item = await svc.GetByCodeAsync(tagCode);
        if (item == null)
            return NotFound(new { ok = false, errorCode = MstTagErr.Mst_Tag_CheckDB_TagIDNotFound, error = $"KhĂ´ng tĂ¬m tháº¥y nhĂ£n '{tagCode}'." });
        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstTagCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstTagErr.Mst_Tag_Create_InvalidInput, error = "Body JSON rá»—ng." });

        var entity = new MstTag
        {
            TagCode = r.TagCode ?? "",
            TagName = r.TagName ?? "",
            TagType = r.TagType ?? "GENERAL",
            Color = r.Color ?? "#6d28d9",
            Desc = r.Desc,
            Status = r.Status ?? MstTagConst.STATUS_ACTIVE,
            NNTCode = r.NNTCode
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{tagCode}")]
    public async Task<IActionResult> Update(string tagCode, [FromBody] MstTagUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstTagErr.Mst_Tag_Create_InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateAsync(tagCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{tagCode}")]
    public async Task<IActionResult> Delete(string tagCode)
    {
        var res = await svc.DeleteAsync(tagCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstTag t) => new
    {
        t.Id,
        t.TagCode,
        t.TagName,
        t.TagType,
        t.Color,
        t.Desc,
        t.Status,
        statusText = t.StatusText,
        t.NNTCode,
        t.CreatedBy,
        t.CreatedDate,
        t.ModifiedBy,
        t.ModifiedDate
    };
}

public class MstTagCreateDto
{
    public string? TagCode { get; set; }
    public string? TagName { get; set; }
    public string? TagType { get; set; }
    public string? Color { get; set; }
    public string? Desc { get; set; }
    public int? Status { get; set; }
    public string? NNTCode { get; set; }
}
