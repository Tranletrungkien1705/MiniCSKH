using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Quản trị Network, MstSv User, Sequence, RptSv, Quốc gia, Đơn hàng &amp; Hóa đơn — port 1:1 <c>MstSv_OrgInNetwork</c>, <c>MstSv_Sys_User</c>, <c>Seq_Common</c>, <c>RptSv_Sys_*</c>, <c>Mst_Country</c>, <c>OS_Inos_Order</c>, <c>OS_Invoice_InvoiceTemp</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiNetworkSeqRptAdminController(INetworkSeqRptAdminService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mstsv-org-in-network")]
    public async Task<IActionResult> ListOrgInNetworks([FromQuery] string? networkId, [FromQuery] string? mst) =>
        Ok(new { items = await svc.ListOrgInNetworksAsync(networkId, mst) });

    [HttpPost("api/v1/mstsv-org-in-network")]
    public async Task<IActionResult> CreateOrgInNetwork([FromBody] MstSvOrgInNetwork? r)
    {
        var res = await svc.CreateOrgInNetworkAsync(r ?? new MstSvOrgInNetwork());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mstsv-org-in-network/{id:int}")]
    public async Task<IActionResult> DeleteOrgInNetwork(int id)
    {
        var res = await svc.DeleteOrgInNetworkAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mstsv-sys-user")]
    public async Task<IActionResult> ListMstSvUsers([FromQuery] string? userCode, [FromQuery] string? flagActive) =>
        Ok(new { items = await svc.ListMstSvUsersAsync(userCode, flagActive) });

    [HttpPost("api/v1/mstsv-sys-user")]
    public async Task<IActionResult> CreateMstSvUser([FromBody] MstSvSysUserCreateDto? r)
    {
        var model = r == null ? new MstSvSysUser() : new MstSvSysUser
        {
            UserCode = r.UserCode ?? "",
            UserName = r.UserName ?? "",
            UserPassword = r.UserPassword,
            UserEmail = r.UserEmail,
            EffDTimeUTC = r.EffDTimeUTC,
            FlagActive = r.FlagActive ?? "1"
        };
        var res = await svc.CreateMstSvUserAsync(model, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mstsv-sys-user/{userCode}")]
    public async Task<IActionResult> UpdateMstSvUser(string userCode, [FromBody] MstSvSysUserUpdateReq? r)
    {
        var res = await svc.UpdateMstSvUserAsync(userCode, r ?? new MstSvSysUserUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mstsv-sys-user/{userCode}")]
    public async Task<IActionResult> DeleteMstSvUser(string userCode)
    {
        var res = await svc.DeleteMstSvUserAsync(userCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/seq-common")]
    public async Task<IActionResult> ListSeqCommons([FromQuery] string? sequenceType) =>
        Ok(new { items = await svc.ListSeqCommonsAsync(sequenceType) });

    [HttpPost("api/v1/seq-common/next")]
    public async Task<IActionResult> NextSequence([FromBody] SeqNextDto? r)
    {
        var res = await svc.NextSequenceAsync(r?.SequenceType ?? "", r?.Param_Prefix, r?.Param_Postfix);
        return res.Ok ? Ok(new { ok = true, message = res.Message, nextCode = res.NextCode, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rptsv-sys-group")]
    public async Task<IActionResult> ListRptGroups([FromQuery] string? groupCode) =>
        Ok(new { items = await svc.ListRptGroupsAsync(groupCode) });

    [HttpPost("api/v1/rptsv-sys-group")]
    public async Task<IActionResult> CreateRptGroup([FromBody] RptSvSysGroup? r)
    {
        var res = await svc.CreateRptGroupAsync(r ?? new RptSvSysGroup(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/rptsv-sys-group/{groupCode}")]
    public async Task<IActionResult> DeleteRptGroup(string groupCode)
    {
        var res = await svc.DeleteRptGroupAsync(groupCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/rptsv-sys-object")]
    public async Task<IActionResult> ListRptObjects([FromQuery] string? objectCode) =>
        Ok(new { items = await svc.ListRptObjectsAsync(objectCode) });

    [HttpPost("api/v1/rptsv-sys-object")]
    public async Task<IActionResult> CreateRptObject([FromBody] RptSvSysObject? r)
    {
        var res = await svc.CreateRptObjectAsync(r ?? new RptSvSysObject(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/rptsv-sys-object/{objectCode}")]
    public async Task<IActionResult> DeleteRptObject(string objectCode)
    {
        var res = await svc.DeleteRptObjectAsync(objectCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-country")]
    public async Task<IActionResult> ListCountries([FromQuery] string? countryCode, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListCountriesAsync(countryCode, keyword) });

    [HttpPost("api/v1/mst-country")]
    public async Task<IActionResult> CreateCountry([FromBody] MstCountry? r)
    {
        var res = await svc.CreateCountryAsync(r ?? new MstCountry(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-country/{countryCode}")]
    public async Task<IActionResult> UpdateCountry(string countryCode, [FromBody] MstCountryUpdateReq? r)
    {
        var res = await svc.UpdateCountryAsync(countryCode, r ?? new MstCountryUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-country/{countryCode}")]
    public async Task<IActionResult> DeleteCountry(string countryCode)
    {
        var res = await svc.DeleteCountryAsync(countryCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-inos-order")]
    public async Task<IActionResult> ListInosOrders([FromQuery] string? paymentCode) =>
        Ok(new { items = await svc.ListInosOrdersAsync(paymentCode) });

    [HttpPost("api/v1/os-inos-order")]
    public async Task<IActionResult> CreateInosOrder([FromBody] OsInosOrder? r)
    {
        var res = await svc.CreateInosOrderAsync(r ?? new OsInosOrder(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-inos-order/{id:int}")]
    public async Task<IActionResult> UpdateInosOrder(int id, [FromBody] OsInosOrderUpdateReq? r)
    {
        var res = await svc.UpdateInosOrderAsync(id, r ?? new OsInosOrderUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/os-invoice-temp")]
    public async Task<IActionResult> ListInvoiceTemps([FromQuery] string? invoiceCode, [FromQuery] string? invoiceStatus) =>
        Ok(new { items = await svc.ListInvoiceTempsAsync(invoiceCode, invoiceStatus) });

    [HttpPost("api/v1/os-invoice-temp")]
    public async Task<IActionResult> CreateInvoiceTemp([FromBody] OsInvoiceInvoiceTemp? r)
    {
        var res = await svc.CreateInvoiceTempAsync(r ?? new OsInvoiceInvoiceTemp(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/os-invoice-temp/{invoiceCode}")]
    public async Task<IActionResult> UpdateInvoiceTemp(string invoiceCode, [FromBody] OsInvoiceTempUpdateReq? r)
    {
        var res = await svc.UpdateInvoiceTempAsync(invoiceCode, r ?? new OsInvoiceTempUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class MstSvSysUserCreateDto
{
    public string? UserCode { get; set; }
    public string? UserName { get; set; }
    public string? UserPassword { get; set; }
    public string? UserEmail { get; set; }
    public string? EffDTimeUTC { get; set; }
    public string? FlagActive { get; set; }
}

public class SeqNextDto
{
    public string? SequenceType { get; set; }
    public string? Param_Prefix { get; set; }
    public string? Param_Postfix { get; set; }
}
