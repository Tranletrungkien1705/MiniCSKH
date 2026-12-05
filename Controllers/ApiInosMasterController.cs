using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Tổ chức &amp; Gói Inos MasterServer — port 1:1 <c>MstSv_Inos_OrgInvite</c>, <c>MstSv_Inos_OrgUser</c>, <c>MstSv_Inos_Package</c>, <c>MstSv_Inos_User</c>, <c>MstSv_Mst_Network</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiInosMasterController(IInosMasterService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/inos-org-invite")]
    public async Task<IActionResult> ListInvites([FromQuery] string? mst, [FromQuery] string? email, [FromQuery] bool? active) =>
        Ok(new { items = await svc.ListInvitesAsync(mst, email, active) });

    [HttpPost("api/v1/inos-org-invite")]
    public async Task<IActionResult> CreateInvite([FromBody] MstSvInosOrgInvite? r)
    {
        var res = await svc.CreateInviteAsync(r ?? new MstSvInosOrgInvite(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/inos-org-invite/{id:int}")]
    public async Task<IActionResult> DeleteInvite(int id)
    {
        var res = await svc.DeleteInviteAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/inos-org-user")]
    public async Task<IActionResult> ListOrgUsers([FromQuery] string? mst, [FromQuery] string? userId, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListOrgUsersAsync(mst, userId, flagActive) });

    [HttpPost("api/v1/inos-org-user")]
    public async Task<IActionResult> CreateOrgUser([FromBody] MstSvInosOrgUser? r)
    {
        var res = await svc.CreateOrgUserAsync(r ?? new MstSvInosOrgUser(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/inos-org-user/{id:int}")]
    public async Task<IActionResult> UpdateOrgUser(int id, [FromBody] MstSvInosOrgUserUpdateReq? r)
    {
        var res = await svc.UpdateOrgUserAsync(id, r ?? new MstSvInosOrgUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/inos-org-user/{id:int}")]
    public async Task<IActionResult> DeleteOrgUser(int id)
    {
        var res = await svc.DeleteOrgUserAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/inos-package")]
    public async Task<IActionResult> ListPackages([FromQuery] string? mst, [FromQuery] string? packageId) =>
        Ok(new { items = await svc.ListPackagesAsync(mst, packageId) });

    [HttpPost("api/v1/inos-package")]
    public async Task<IActionResult> CreatePackage([FromBody] MstSvInosPackage? r)
    {
        var res = await svc.CreatePackageAsync(r ?? new MstSvInosPackage(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/inos-package/{id:int}")]
    public async Task<IActionResult> DeletePackage(int id)
    {
        var res = await svc.DeletePackageAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/inos-user")]
    public async Task<IActionResult> ListUsers([FromQuery] string? mst, [FromQuery] string? email, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListUsersAsync(mst, email, flagActive) });

    [HttpGet("api/v1/inos-user/{email}")]
    public async Task<IActionResult> GetUser(string email)
    {
        var item = await svc.GetUserByEmailAsync(email);
        return item == null ? NotFound(new { ok = false, errorCode = InosMasterErr.MstSv_Inos_User_CheckDB_UserNotFound, error = $"Không tìm thấy tài khoản '{email}'." }) : Ok(item);
    }

    [HttpPost("api/v1/inos-user")]
    public async Task<IActionResult> CreateUser([FromBody] MstSvInosUserCreateDto? r)
    {
        var model = r == null ? new MstSvInosUser() : new MstSvInosUser
        {
            MST = r.MST,
            Email = r.Email ?? "",
            Name = r.Name ?? "",
            Password = r.Password,
            Language = r.Language ?? "vi",
            TimeZone = r.TimeZone ?? 7,
            UUID = r.UUID,
            InosUserId = r.InosUserId,
            FlagEmailActivate = r.FlagEmailActivate ?? "1",
            FlagAdmin = r.FlagAdmin ?? "0",
            FlagEmailSend = r.FlagEmailSend ?? "0",
            FlagActive = r.FlagActive ?? "1"
        };
        var res = await svc.CreateUserAsync(model, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/inos-user/{email}")]
    public async Task<IActionResult> UpdateUser(string email, [FromBody] MstSvInosUserUpdateReq? r)
    {
        var res = await svc.UpdateUserAsync(email, r ?? new MstSvInosUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/inos-user/{email}")]
    public async Task<IActionResult> DeleteUser(string email)
    {
        var res = await svc.DeleteUserAsync(email);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-network")]
    public async Task<IActionResult> ListNetworks([FromQuery] string? networkId, [FromQuery] string? mst, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListNetworksAsync(networkId, mst, flagActive) });

    [HttpGet("api/v1/mst-network/{networkId}")]
    public async Task<IActionResult> GetNetwork(string networkId)
    {
        var item = await svc.GetNetworkAsync(networkId);
        return item == null ? NotFound(new { ok = false, errorCode = InosMasterErr.MstSv_Mst_Network_CheckDB_NetworkNotFound, error = $"Không tìm thấy Network '{networkId}'." }) : Ok(item);
    }

    [HttpPost("api/v1/mst-network")]
    public async Task<IActionResult> CreateNetwork([FromBody] MstSvMstNetwork? r)
    {
        var res = await svc.CreateNetworkAsync(r ?? new MstSvMstNetwork(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-network/{networkId}")]
    public async Task<IActionResult> UpdateNetwork(string networkId, [FromBody] MstSvMstNetworkUpdateReq? r)
    {
        var res = await svc.UpdateNetworkAsync(networkId, r ?? new MstSvMstNetworkUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-network/{networkId}")]
    public async Task<IActionResult> DeleteNetwork(string networkId)
    {
        var res = await svc.DeleteNetworkAsync(networkId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class MstSvInosUserCreateDto
{
    public string? MST { get; set; }
    public string? Email { get; set; }
    public string? Name { get; set; }
    public string? Password { get; set; }
    public string? Language { get; set; }
    public int? TimeZone { get; set; }
    public string? UUID { get; set; }
    public string? InosUserId { get; set; }
    public string? FlagEmailActivate { get; set; }
    public string? FlagAdmin { get; set; }
    public string? FlagEmailSend { get; set; }
    public string? FlagActive { get; set; }
}
