using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Mở rộng Khách hàng — port 1:1 <c>Mst_CustomerDefaultTiket</c>, <c>Mst_CustomerUserManager</c>, <c>UserOwner_Customer*</c>, <c>Mst_CustomerZaloUserFollower</c>, <c>Mst_CustomerSourceImages</c>, <c>Mst_CustomerTypeImages</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCustomerExtController(ICustomerExtService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/customer-default-tiket")]
    public async Task<IActionResult> ListDefaultTikets([FromQuery] string? srcOrgId) =>
        Ok(new { items = await svc.ListDefaultTiketsAsync(srcOrgId) });

    [HttpPost("api/v1/customer-default-tiket")]
    public async Task<IActionResult> UpsertDefaultTiket([FromBody] MstCustomerDefaultTiket? r)
    {
        var res = await svc.UpsertDefaultTiketAsync(r ?? new MstCustomerDefaultTiket());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/customer-default-tiket/{srcOrgId}")]
    public async Task<IActionResult> UpdateDefaultTiket(string srcOrgId, [FromBody] MstCustomerDefaultTiketUpdateReq? r)
    {
        var res = await svc.UpdateDefaultTiketAsync(srcOrgId, r ?? new MstCustomerDefaultTiketUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-default-tiket/{srcOrgId}")]
    public async Task<IActionResult> DeleteDefaultTiket(string srcOrgId)
    {
        var res = await svc.DeleteDefaultTiketAsync(srcOrgId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-user-manager")]
    public async Task<IActionResult> ListUserManagers([FromQuery] string? customerCodeSys, [FromQuery] string? userCodeMng) =>
        Ok(new { items = await svc.ListUserManagersAsync(customerCodeSys, userCodeMng) });

    [HttpPost("api/v1/customer-user-manager")]
    public async Task<IActionResult> AddUserManager([FromBody] MstCustomerUserManager? r)
    {
        var res = await svc.AddUserManagerAsync(r ?? new MstCustomerUserManager(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-user-manager/{id:int}")]
    public async Task<IActionResult> DeleteUserManager(int id)
    {
        var res = await svc.DeleteUserManagerAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/user-owner-customer")]
    public async Task<IActionResult> ListOwnersV10([FromQuery] string? customerCodeSys, [FromQuery] string? userCode) =>
        Ok(new { items = await svc.ListOwnersV10Async(customerCodeSys, userCode) });

    [HttpPost("api/v1/user-owner-customer")]
    public async Task<IActionResult> AddOwnerV10([FromBody] UserOwnerCustomer? r)
    {
        var res = await svc.AddOwnerV10Async(r ?? new UserOwnerCustomer(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/user-owner-customer/{id:int}")]
    public async Task<IActionResult> DeleteOwnerV10(int id)
    {
        var res = await svc.DeleteOwnerV10Async(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/user-owner-customer-v20")]
    public async Task<IActionResult> ListOwnersV20([FromQuery] string? customerCodeSys, [FromQuery] string? userCode) =>
        Ok(new { items = await svc.ListOwnersV20Async(customerCodeSys, userCode) });

    [HttpPost("api/v1/user-owner-customer-v20")]
    public async Task<IActionResult> AddOwnerV20([FromBody] UserOwnerCustomerV20? r)
    {
        var res = await svc.AddOwnerV20Async(r ?? new UserOwnerCustomerV20(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/user-owner-customer-v20/{id:int}")]
    public async Task<IActionResult> DeleteOwnerV20(int id)
    {
        var res = await svc.DeleteOwnerV20Async(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-zalo-follower")]
    public async Task<IActionResult> ListZaloFollowers([FromQuery] string? customerCodeSys, [FromQuery] string? followerId) =>
        Ok(new { items = await svc.ListZaloFollowersAsync(customerCodeSys, followerId) });

    [HttpPost("api/v1/customer-zalo-follower")]
    public async Task<IActionResult> AddZaloFollower([FromBody] MstCustomerZaloUserFollower? r)
    {
        var res = await svc.AddZaloFollowerAsync(r ?? new MstCustomerZaloUserFollower(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-zalo-follower/{id:int}")]
    public async Task<IActionResult> DeleteZaloFollower(int id)
    {
        var res = await svc.DeleteZaloFollowerAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-source-images")]
    public async Task<IActionResult> ListSourceImages([FromQuery] string? customerSourceCode) =>
        Ok(new { items = await svc.ListSourceImagesAsync(customerSourceCode) });

    [HttpPost("api/v1/customer-source-images")]
    public async Task<IActionResult> AddSourceImage([FromBody] MstCustomerSourceImage? r)
    {
        var res = await svc.AddSourceImageAsync(r ?? new MstCustomerSourceImage(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-source-images/{id:int}")]
    public async Task<IActionResult> DeleteSourceImage(int id)
    {
        var res = await svc.DeleteSourceImageAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-type-images")]
    public async Task<IActionResult> ListTypeImages([FromQuery] string? customerType) =>
        Ok(new { items = await svc.ListTypeImagesAsync(customerType) });

    [HttpPost("api/v1/customer-type-images")]
    public async Task<IActionResult> AddTypeImage([FromBody] MstCustomerTypeImage? r)
    {
        var res = await svc.AddTypeImageAsync(r ?? new MstCustomerTypeImage(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-type-images/{id:int}")]
    public async Task<IActionResult> DeleteTypeImage(int id)
    {
        var res = await svc.DeleteTypeImageAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
