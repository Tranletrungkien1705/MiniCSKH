using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON RptSv_Sys_User/Access, Sys_UserCKS, Mst_Agent &amp; Mst_CustomerNNTType — port 1:1.</summary>
[ApiController]
[Produces("application/json")]
public class ApiRptSvUserCksAgentController(IRptSvUserCksAgentService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/rptsv-sys-user")]
    public async Task<IActionResult> SearchRptSvUsers([FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchRptSvUsersAsync(keyword, flagActive, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/rptsv-sys-user")]
    public async Task<IActionResult> CreateRptSvUser([FromBody] RptSvSysUserCreateReq? r)
    {
        var res = await svc.CreateRptSvUserAsync(r ?? new RptSvSysUserCreateReq("", ""), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/rptsv-sys-user/{userCode}")]
    public async Task<IActionResult> UpdateRptSvUser(string userCode, [FromBody] RptSvSysUserUpdateReq? r)
    {
        var res = await svc.UpdateRptSvUserAsync(userCode, r ?? new RptSvSysUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/rptsv-sys-user/{userCode}")]
    public async Task<IActionResult> DeleteRptSvUser(string userCode)
    {
        var res = await svc.DeleteRptSvUserAsync(userCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rptsv-sys-access")]
    public async Task<IActionResult> ListRptSvAccesses([FromQuery] string? groupCode) =>
        Ok(new { items = await svc.ListRptSvAccessesAsync(groupCode) });

    [HttpPost("api/v1/rptsv-sys-access")]
    public async Task<IActionResult> SaveRptSvAccess([FromBody] RptSvSysAccess? r)
    {
        var res = await svc.SaveRptSvAccessAsync(r ?? new RptSvSysAccess());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/rptsv-sys-access/{id:int}")]
    public async Task<IActionResult> DeleteRptSvAccess(int id)
    {
        var res = await svc.DeleteRptSvAccessAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/sys-user-cks")]
    public async Task<IActionResult> ListUserCks([FromQuery] string? userCode) =>
        Ok(new { items = await svc.ListUserCksAsync(userCode) });

    [HttpPost("api/v1/sys-user-cks")]
    public async Task<IActionResult> CreateUserCks([FromBody] SysUserCks? r)
    {
        var res = await svc.CreateUserCksAsync(r ?? new SysUserCks());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/sys-user-cks/{id:int}")]
    public async Task<IActionResult> DeleteUserCks(int id)
    {
        var res = await svc.DeleteUserCksAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-agent")]
    public async Task<IActionResult> ListAgents([FromQuery] string? agentCode, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListAgentsAsync(agentCode, keyword) });

    [HttpPost("api/v1/mst-agent")]
    public async Task<IActionResult> CreateAgent([FromBody] MstAgent? r)
    {
        var res = await svc.CreateAgentAsync(r ?? new MstAgent());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-agent/{agentCode}")]
    public async Task<IActionResult> UpdateAgent(string agentCode, [FromBody] MstAgentUpdateReq? r)
    {
        var res = await svc.UpdateAgentAsync(agentCode, r ?? new MstAgentUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-agent/{agentCode}")]
    public async Task<IActionResult> DeleteAgent(string agentCode)
    {
        var res = await svc.DeleteAgentAsync(agentCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-nnt-type")]
    public async Task<IActionResult> ListCustomerNntTypes([FromQuery] string? typeCode) =>
        Ok(new { items = await svc.ListCustomerNntTypesAsync(typeCode) });

    [HttpPost("api/v1/mst-customer-nnt-type")]
    public async Task<IActionResult> CreateCustomerNntType([FromBody] MstCustomerNntType? r)
    {
        var res = await svc.CreateCustomerNntTypeAsync(r ?? new MstCustomerNntType(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-customer-nnt-type/{typeCode}")]
    public async Task<IActionResult> UpdateCustomerNntType(string typeCode, [FromBody] MstCustomerNntTypeUpdateReq? r)
    {
        var res = await svc.UpdateCustomerNntTypeAsync(typeCode, r ?? new MstCustomerNntTypeUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-nnt-type/{typeCode}")]
    public async Task<IActionResult> DeleteCustomerNntType(string typeCode)
    {
        var res = await svc.DeleteCustomerNntTypeAsync(typeCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
