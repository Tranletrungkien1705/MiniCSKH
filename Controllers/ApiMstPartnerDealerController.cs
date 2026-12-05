using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Đối tác, Thương hiệu &amp; Đại lý — port 1:1 <c>Mst_PartnerType</c>, <c>Mst_Brand</c>, <c>Mst_Dealer</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiMstPartnerDealerController(IMstPartnerDealerService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-partner-type")]
    public async Task<IActionResult> SearchPartnerTypes([FromQuery] string? code, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchPartnerTypesAsync(code, name) });

    [HttpPost("api/v1/mst-partner-type")]
    public async Task<IActionResult> CreatePartnerType([FromBody] MstPartnerType? r)
    {
        var res = await svc.CreatePartnerTypeAsync(r ?? new MstPartnerType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-partner-type/{code}")]
    public async Task<IActionResult> UpdatePartnerType(string code, [FromBody] MstPartnerTypeUpdateReq? r)
    {
        var res = await svc.UpdatePartnerTypeAsync(code, r ?? new MstPartnerTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-partner-type/{code}")]
    public async Task<IActionResult> DeletePartnerType(string code)
    {
        var res = await svc.DeletePartnerTypeAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-brand")]
    public async Task<IActionResult> SearchBrands([FromQuery] string? code, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchBrandsAsync(code, name) });

    [HttpPost("api/v1/mst-brand")]
    public async Task<IActionResult> CreateBrand([FromBody] MstBrand? r)
    {
        var res = await svc.CreateBrandAsync(r ?? new MstBrand(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-brand/{code}")]
    public async Task<IActionResult> UpdateBrand(string code, [FromBody] MstBrandUpdateReq? r)
    {
        var res = await svc.UpdateBrandAsync(code, r ?? new MstBrandUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-brand/{code}")]
    public async Task<IActionResult> DeleteBrand(string code)
    {
        var res = await svc.DeleteBrandAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-dealer")]
    public async Task<IActionResult> SearchDealers([FromQuery] string? dlCode, [FromQuery] string? name, [FromQuery] string? provinceCode, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchDealersAsync(dlCode, name, provinceCode, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/mst-dealer/{dlCode}")]
    public async Task<IActionResult> GetDealer(string dlCode)
    {
        var item = await svc.GetDealerAsync(dlCode);
        return item == null ? NotFound(new { ok = false, errorCode = MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, error = $"Không tìm thấy đại lý '{dlCode}'." }) : Ok(item);
    }

    [HttpPost("api/v1/mst-dealer")]
    public async Task<IActionResult> CreateDealer([FromBody] MstDealer? r)
    {
        var res = await svc.CreateDealerAsync(r ?? new MstDealer(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-dealer/{dlCode}")]
    public async Task<IActionResult> UpdateDealer(string dlCode, [FromBody] MstDealerUpdateReq? r)
    {
        var res = await svc.UpdateDealerAsync(dlCode, r ?? new MstDealerUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-dealer/{dlCode}")]
    public async Task<IActionResult> DeleteDealer(string dlCode)
    {
        var res = await svc.DeleteDealerAsync(dlCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
