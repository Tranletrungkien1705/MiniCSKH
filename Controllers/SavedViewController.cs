using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API quản lý Bộ lọc đã lưu (UserSavedView) và Preset lọc CRM (SavedFilterPreset) cho MiniCSKH.
/// Định tuyến tại <c>/api/v1/views</c> và <c>/api/v1/saved-views/presets</c> để đồng hành không xung đột
/// với nhóm endpoint nền tảng <c>VinaSavedViewsEndpoints</c> (<c>/api/v1/saved-views</c>).
/// </summary>
[ApiController]
[Route("api/v1/views")]
[Produces("application/json")]
public class SavedViewController(ISavedViewFilterService svc) : ControllerBase
{
    private string ResolveOwnerKey()
    {
        if (User?.Identity?.IsAuthenticated == true)
        {
            var uid = User.FindFirstValue("sub")
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("email")
                ?? User.FindFirstValue(ClaimTypes.Email);
            if (!string.IsNullOrWhiteSpace(uid))
                return uid.Trim().ToLowerInvariant();
        }
        return "anonymous";
    }

    private bool IsAdmin() =>
        User?.Identity?.IsAuthenticated == true &&
        (User.IsInRole("Admin") || User.IsInRole("SuperAdmin"));

    /// <summary>Lấy danh sách bộ lọc đã lưu của người dùng kèm preset CRM mặc định.</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? appCode,
        [FromQuery] string? screenKey,
        [FromQuery] bool includePresets = true,
        [FromQuery] bool pinnedOnly = false,
        [FromQuery] bool includeCounts = true,
        CancellationToken ct = default)
    {
        var items = await svc.ListViewsAsync(
            ResolveOwnerKey(),
            appCode,
            screenKey,
            includePresets,
            pinnedOnly,
            includeCounts,
            ct);

        return Ok(new { items, count = items.Count });
    }

    /// <summary>Lấy danh sách các Preset CRM mặc định (Ticket Quá hạn SLA, Khách VIP chưa phản hồi, Phiếu chờ duyệt hôm nay...).</summary>
    [HttpGet("presets")]
    [HttpGet("/api/v1/saved-views/presets")]
    public async Task<IActionResult> Presets(
        [FromQuery] string? screenKey,
        [FromQuery] bool includeCounts = true,
        CancellationToken ct = default)
    {
        var items = await svc.GetPresetsAsync(screenKey, includeCounts, ct);
        return Ok(new { items, count = items.Count });
    }

    /// <summary>Lấy chi tiết một bộ lọc đã lưu theo Id hoặc ViewKey.</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, [FromQuery] bool includeCount = true, CancellationToken ct = default)
    {
        var item = await svc.GetByIdOrKeyAsync(id, includeCount, ct);
        if (item is null)
            return NotFound(new { error = "NOT_FOUND", message = "Không tìm thấy bộ lọc đã lưu." });
        return Ok(item);
    }

    /// <summary>Tạo mới (hoặc cập nhật nếu trùng tên trong cùng màn hình) bộ lọc tùy biến.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SavedViewUpsertRequest? req, CancellationToken ct = default)
    {
        if (req is null)
            return BadRequest(new { error = "INVALID_BODY", message = "Dữ liệu yêu cầu không hợp lệ." });

        var res = await svc.CreateAsync(ResolveOwnerKey(), req, ct);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { error = res.ErrorCode, message = res.Message });

        return res.HttpStatus == 201
            ? Created($"/api/v1/views/{res.Data!.Id}", res.Data)
            : Ok(res.Data);
    }

    /// <summary>Cập nhật tên, điều kiện lọc, cột hiển thị hoặc trạng thái ghim của bộ lọc.</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] SavedViewUpsertRequest? req, CancellationToken ct = default)
    {
        if (req is null)
            return BadRequest(new { error = "INVALID_BODY", message = "Dữ liệu yêu cầu không hợp lệ." });

        var res = await svc.UpdateAsync(ResolveOwnerKey(), id, IsAdmin(), req, ct);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { error = res.ErrorCode, message = res.Message });
        return Ok(res.Data);
    }

    /// <summary>Ghim hoặc bỏ ghim bộ lọc lên đầu thanh Saved Views.</summary>
    [HttpPatch("{id}/pin")]
    public async Task<IActionResult> Pin(string id, [FromBody] SavedViewPinRequest? req, CancellationToken ct = default)
    {
        if (req is null)
            return BadRequest(new { error = "INVALID_BODY", message = "Thiếu trạng thái isPinned." });

        var res = await svc.SetPinnedAsync(ResolveOwnerKey(), id, req.IsPinned, IsAdmin(), ct);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { error = res.ErrorCode, message = res.Message });
        return Ok(res.Data);
    }

    /// <summary>Xóa bộ lọc tùy biến của người dùng (khóa xóa với preset hệ thống).</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct = default)
    {
        var res = await svc.DeleteAsync(ResolveOwnerKey(), id, IsAdmin(), ct);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { error = res.ErrorCode, message = res.Message });
        return Ok(new { id, deleted = true, message = res.Message });
    }

    /// <summary>Áp dụng một bộ lọc đã lưu / preset CRM và trả về danh sách bản ghi khớp từ CSDL.</summary>
    [HttpPost("{id}/apply")]
    public async Task<IActionResult> Apply(
        string id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var result = await svc.EvaluateViewAsync(id, page, pageSize, ct);
        if (result is null)
            return NotFound(new { error = "NOT_FOUND", message = "Không tìm thấy bộ lọc để áp dụng." });
        return Ok(result);
    }

    /// <summary>Đánh giá trực tiếp một bộ tiêu chí <see cref="SavedFilterPreset"/> trên dữ liệu thực tế.</summary>
    [HttpPost("evaluate")]
    public async Task<IActionResult> Evaluate([FromBody] SavedViewEvaluateRequest? req, CancellationToken ct = default)
    {
        if (req is null)
            return BadRequest(new { error = "INVALID_BODY", message = "Dữ liệu bộ lọc không hợp lệ." });

        var preset = req.Preset ?? SavedFilterPreset.Parse(req.FiltersJson);
        var result = await svc.EvaluatePresetAsync(
            req.ScreenKey ?? "etickets",
            preset,
            viewId: null,
            viewName: null,
            req.Page,
            req.PageSize,
            ct);
        return Ok(result);
    }
}
