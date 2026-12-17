using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Tra cứu Danh mục Mã lỗi CSKH / SkyCS (<c>CskhErrorCodeRegistry</c>).
/// Phủ toàn bộ 493 mã lỗi nghiệp vụ từ <c>ERRCODE_KHONG_DAUVET.tsv</c> và toàn bộ hằng số <c>ErridnSkyCS.*</c>.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/error-codes")]
[Produces("application/json")]
public class ApiErrorCodeController(ICskhErrorCodeRegistry registry) : ControllerBase
{
    [HttpGet]
    public IActionResult List(
        [FromQuery] string? q = null,
        [FromQuery] string? category = null,
        [FromQuery] string? origin = "all",
        [FromQuery] int? httpStatus = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var res = registry.Search(q, category, origin, httpStatus, page, pageSize);
        return Ok(new
        {
            items = res.Items,
            total = res.Total,
            page = res.Page,
            pageSize = res.PageSize,
            totalAuditMapped = res.TotalAuditMapped,
            totalNativeSkyCs = res.TotalNativeSkyCs,
            categories = res.Categories
        });
    }

    [HttpGet("{code}")]
    public IActionResult GetByCode(string code)
    {
        var entry = registry.FindByCode(code);
        if (entry == null)
        {
            return NotFound(new
            {
                ok = false,
                errorCode = "ErridnSkyCS.ErrorCode_NotFound",
                error = $"Không tìm thấy mã lỗi '{code}' trong danh mục SkyCS."
            });
        }
        return Ok(new { ok = true, data = entry });
    }

    [HttpPost("resolve")]
    public IActionResult Resolve([FromBody] ErrorCodeResolveReq? req)
    {
        var raw = req?.ErrorCode?.Trim();
        if (string.IsNullOrWhiteSpace(raw))
        {
            return BadRequest(new
            {
                ok = false,
                errorCode = "ErridnSkyCS.ErrorCode_InvalidInput",
                error = "Vui lòng cung cấp errorCode cần tra cứu."
            });
        }

        var exact = registry.FindByCode(raw);
        if (exact != null) return Ok(new { ok = true, exact = true, data = exact });

        var fuzzy = registry.Search(q: raw, page: 1, pageSize: 10);
        return Ok(new { ok = true, exact = false, matches = fuzzy.Items, total = fuzzy.Total });
    }
}

public sealed record ErrorCodeResolveReq(string? ErrorCode);
