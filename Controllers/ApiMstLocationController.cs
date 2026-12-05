using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Địa giới hành chính — port 1:1 <c>Mst_Province</c>, <c>Mst_District</c>, <c>Mst_Ward</c>, <c>Mst_Area</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiMstLocationController(IMstLocationService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-province")]
    public async Task<IActionResult> SearchProvinces([FromQuery] string? code, [FromQuery] string? name, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchProvincesAsync(code, name, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/mst-province/{code}")]
    public async Task<IActionResult> GetProvince(string code)
    {
        var item = await svc.GetProvinceAsync(code);
        return item == null ? NotFound(new { ok = false, errorCode = MstLocationErr.Mst_Province_CheckDB_PaymentTermNotFound, error = $"Không tìm thấy '{code}'." }) : Ok(item);
    }

    [HttpPost("api/v1/mst-province")]
    public async Task<IActionResult> CreateProvince([FromBody] MstProvince? r)
    {
        var res = await svc.CreateProvinceAsync(r ?? new MstProvince(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-province/{code}")]
    public async Task<IActionResult> UpdateProvince(string code, [FromBody] MstProvinceUpdateReq? r)
    {
        var res = await svc.UpdateProvinceAsync(code, r ?? new MstProvinceUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-province/{code}")]
    public async Task<IActionResult> DeleteProvince(string code)
    {
        var res = await svc.DeleteProvinceAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-district")]
    public async Task<IActionResult> SearchDistricts([FromQuery] string? provinceCode, [FromQuery] string? districtCode, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchDistrictsAsync(provinceCode, districtCode, name) });

    [HttpPost("api/v1/mst-district")]
    public async Task<IActionResult> CreateDistrict([FromBody] MstDistrict? r)
    {
        var res = await svc.CreateDistrictAsync(r ?? new MstDistrict(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-district/{code}")]
    public async Task<IActionResult> UpdateDistrict(string code, [FromBody] MstDistrictUpdateReq? r)
    {
        var res = await svc.UpdateDistrictAsync(code, r ?? new MstDistrictUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-district/{code}")]
    public async Task<IActionResult> DeleteDistrict(string code)
    {
        var res = await svc.DeleteDistrictAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-ward")]
    public async Task<IActionResult> SearchWards([FromQuery] string? provinceCode, [FromQuery] string? districtCode, [FromQuery] string? wardCode, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchWardsAsync(provinceCode, districtCode, wardCode, name) });

    [HttpPost("api/v1/mst-ward")]
    public async Task<IActionResult> CreateWard([FromBody] MstWard? r)
    {
        var res = await svc.CreateWardAsync(r ?? new MstWard(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-ward/{code}")]
    public async Task<IActionResult> UpdateWard(string code, [FromBody] MstWardUpdateReq? r)
    {
        var res = await svc.UpdateWardAsync(code, r ?? new MstWardUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-ward/{code}")]
    public async Task<IActionResult> DeleteWard(string code)
    {
        var res = await svc.DeleteWardAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-area")]
    public async Task<IActionResult> SearchAreas([FromQuery] string? areaCode, [FromQuery] string? name) =>
        Ok(new { items = await svc.SearchAreasAsync(areaCode, name) });

    [HttpPost("api/v1/mst-area")]
    public async Task<IActionResult> CreateArea([FromBody] MstArea? r)
    {
        var res = await svc.CreateAreaAsync(r ?? new MstArea(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-area/{code}")]
    public async Task<IActionResult> UpdateArea(string code, [FromBody] MstAreaUpdateReq? r)
    {
        var res = await svc.UpdateAreaAsync(code, r ?? new MstAreaUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-area/{code}")]
    public async Task<IActionResult> DeleteArea(string code)
    {
        var res = await svc.DeleteAreaAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
