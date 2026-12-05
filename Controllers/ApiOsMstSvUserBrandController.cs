using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON OS_MstSvPrdCenter_MstSv_Sys_User, OS_MstSvTVAN_MstSv_Sys_User &amp; OS_PrdCenter_Mst_Brand — port 1:1.</summary>
[ApiController]
[Produces("application/json")]
public class ApiOsMstSvUserBrandController(IOsMstSvUserBrandService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/os-prdcenter-user")]
    public async Task<IActionResult> SearchPrdCenterUsers([FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchPrdCenterUsersAsync(keyword, flagActive, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/os-prdcenter-user")]
    public async Task<IActionResult> CreatePrdCenterUser([FromBody] OsMstSvPrdCenterUserCreateReq? r)
    {
        var res = await svc.CreatePrdCenterUserAsync(r ?? new OsMstSvPrdCenterUserCreateReq("", ""), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-prdcenter-user/{userCode}")]
    public async Task<IActionResult> UpdatePrdCenterUser(string userCode, [FromBody] OsMstSvPrdCenterUserUpdateReq? r)
    {
        var res = await svc.UpdatePrdCenterUserAsync(userCode, r ?? new OsMstSvPrdCenterUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/os-prdcenter-user/{userCode}")]
    public async Task<IActionResult> DeletePrdCenterUser(string userCode)
    {
        var res = await svc.DeletePrdCenterUserAsync(userCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-tvan-user")]
    public async Task<IActionResult> ListTvanUsers([FromQuery] string? networkId, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListTvanUsersAsync(networkId, keyword) });

    [HttpPost("api/v1/os-tvan-user")]
    public async Task<IActionResult> CreateTvanUser([FromBody] OsMstSvTvanUserCreateReq? r)
    {
        var res = await svc.CreateTvanUserAsync(r ?? new OsMstSvTvanUserCreateReq("", ""), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-tvan-user/{userCode}")]
    public async Task<IActionResult> UpdateTvanUser(string userCode, [FromBody] OsMstSvTvanUserUpdateReq? r)
    {
        var res = await svc.UpdateTvanUserAsync(userCode, r ?? new OsMstSvTvanUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/os-tvan-user/{userCode}")]
    public async Task<IActionResult> DeleteTvanUser(string userCode)
    {
        var res = await svc.DeleteTvanUserAsync(userCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-prdcenter-brand")]
    public async Task<IActionResult> ListBrands([FromQuery] string? brandCode, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListBrandsAsync(brandCode, keyword) });

    [HttpPost("api/v1/os-prdcenter-brand")]
    public async Task<IActionResult> CreateBrand([FromBody] OsPrdCenterMstBrand? r)
    {
        var res = await svc.CreateBrandAsync(r ?? new OsPrdCenterMstBrand(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-prdcenter-brand/{brandCode}")]
    public async Task<IActionResult> UpdateBrand(string brandCode, [FromBody] OsPrdCenterMstBrandUpdateReq? r)
    {
        var res = await svc.UpdateBrandAsync(brandCode, r ?? new OsPrdCenterMstBrandUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/os-prdcenter-brand/{brandCode}")]
    public async Task<IActionResult> DeleteBrand(string brandCode)
    {
        var res = await svc.DeleteBrandAsync(brandCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
