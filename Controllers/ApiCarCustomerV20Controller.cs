using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Xe &amp; Khách hàng V20 — port 1:1 <c>Car_Car</c>, <c>Mst_CustomerV20</c>, <c>Customer_InCustomerV20</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiCarCustomerV20Controller(ICarCustomerV20Service svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/car-car")]
    public async Task<IActionResult> SearchCars([FromQuery] string? plateNoSys, [FromQuery] string? plateNo, [FromQuery] string? vin, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCarsAsync(plateNoSys, plateNo, vin, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/car-car/{plateNoSys}")]
    public async Task<IActionResult> GetCar(string plateNoSys)
    {
        var item = await svc.GetCarByIdAsync(plateNoSys);
        return item == null ? NotFound(new { ok = false, errorCode = CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, error = $"Không tìm thấy xe '{plateNoSys}'." }) : Ok(item);
    }

    [HttpPost("api/v1/car-car")]
    public async Task<IActionResult> CreateCar([FromBody] CarCar? r)
    {
        var res = await svc.CreateCarAsync(r ?? new CarCar(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/car-car/{plateNoSys}")]
    public async Task<IActionResult> UpdateCar(string plateNoSys, [FromBody] CarCarUpdateReq? r)
    {
        var res = await svc.UpdateCarAsync(plateNoSys, r ?? new CarCarUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/car-car/{plateNoSys}")]
    public async Task<IActionResult> DeleteCar(string plateNoSys)
    {
        var res = await svc.DeleteCarAsync(plateNoSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-customer-v20")]
    public async Task<IActionResult> SearchCustomersV20([FromQuery] string? customerCodeSys, [FromQuery] string? keyword, [FromQuery] string? customerType, [FromQuery] string? flagActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchCustomersV20Async(customerCodeSys, keyword, customerType, flagActive, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/mst-customer-v20/{customerCodeSys}")]
    public async Task<IActionResult> GetCustomerV20(string customerCodeSys)
    {
        var item = await svc.GetCustomerV20Async(customerCodeSys);
        if (item == null) return NotFound(new { ok = false, errorCode = CarCustomerV20Err.Mst_CustomerDefaultTiket_Update_InvalidInput, error = $"Không tìm thấy khách hàng V20 '{customerCodeSys}'." });
        var links = await svc.ListLinksAsync(customerCodeSysOrg: customerCodeSys);
        return Ok(new { customer = item, links });
    }

    [HttpPost("api/v1/mst-customer-v20")]
    public async Task<IActionResult> CreateCustomerV20([FromBody] MstCustomerV20CreateDto? r)
    {
        if (r == null) return BadRequest(new { ok = false, errorCode = CarCustomerV20Err.Mst_CustomerGroup_Create_InvalidInput, error = "Body JSON rỗng." });
        var model = new MstCustomerV20
        {
            SrcOrgID = r.SrcOrgID,
            CustomerCodeSys = r.CustomerCodeSys ?? "",
            NetworkID = r.NetworkID,
            CustomerCode = r.CustomerCode ?? "",
            CustomerType = r.CustomerType,
            CustomerGrpCode = r.CustomerGrpCode,
            CustomerSourceCode = r.CustomerSourceCode,
            CustomerName = r.CustomerName ?? "",
            CustomerNameEN = r.CustomerNameEN,
            CustomerGender = r.CustomerGender,
            CustomerPhoneNo = r.CustomerPhoneNo,
            CustomerMobilePhone = r.CustomerMobilePhone,
            ProvinceCode = r.ProvinceCode,
            DistrictCode = r.DistrictCode,
            WardCode = r.WardCode,
            AreaCode = r.AreaCode,
            CustomerAvatarName = r.CustomerAvatarName,
            CustomerAvatarSpec = r.CustomerAvatarSpec,
            FlagCustomerAvatarPath = r.FlagCustomerAvatarPath,
            CustomerAvatarPath = r.CustomerAvatarPath,
            CustomerAddress = r.CustomerAddress,
            CustomerEmail = r.CustomerEmail,
            CustomerDateOfBirth = r.CustomerDateOfBirth,
            GovIDType = r.GovIDType,
            GovIDCardNo = r.GovIDCardNo,
            GovIDCardDate = r.GovIDCardDate,
            GovIDCardPlace = r.GovIDCardPlace,
            TaxCode = r.TaxCode,
            BankCode = r.BankCode,
            BankName = r.BankName,
            BankAccountNo = r.BankAccountNo,
            RepresentName = r.RepresentName,
            RepresentPosition = r.RepresentPosition,
            UserCodeOwner = r.UserCodeOwner,
            ContactName = r.ContactName,
            ContactPhone = r.ContactPhone,
            ContactEmail = r.ContactEmail,
            Fax = r.Fax,
            Facebook = r.Facebook,
            InvoiceCustomerName = r.InvoiceCustomerName,
            InvoiceCustomerAddress = r.InvoiceCustomerAddress,
            InvoiceOrgName = r.InvoiceOrgName,
            InvoiceEmailSend = r.InvoiceEmailSend,
            MST = r.MST,
            ListOfCustDynamicFieldValue = r.ListOfCustDynamicFieldValue,
            FlagDealer = r.FlagDealer,
            FlagSupplier = r.FlagSupplier,
            FlagEndUser = r.FlagEndUser,
            FlagShipper = r.FlagShipper,
            FlagBank = r.FlagBank,
            FlagInsurrance = r.FlagInsurrance,
            FlagActive = r.FlagActive ?? "1",
            Remark = r.Remark,
            Coordinates = r.Coordinates,
            Org_NNTFullName = r.Org_NNTFullName,
            Network_NNTFullName = r.Network_NNTFullName,
            mct_CustomerTypeName = r.mct_CustomerTypeName,
            mcg_CustomerGrpName = r.mcg_CustomerGrpName,
            mcs_CustomerSourceName = r.mcs_CustomerSourceName,
            mp_ProvinceName = r.mp_ProvinceName,
            md_DistrictName = r.md_DistrictName,
            mw_WardName = r.mw_WardName,
            ma_AreaName = r.ma_AreaName,
            mg_GovIDTypeName = r.mg_GovIDTypeName,
            SolutionCode = r.SolutionCode,
            FunctionActionType = r.FunctionActionType,
            CodeGuid = r.CodeGuid,
            GLN = r.GLN,
            CustomerSourceNameActual = r.CustomerSourceNameActual,
            OrgIDCTMInvoice = r.OrgIDCTMInvoice,
            CTMCodeSysInvoice = r.CTMCodeSysInvoice
        };
        var res = await svc.CreateCustomerV20Async(model, r.Lst_Customer_InCustomerV20, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-customer-v20/{customerCodeSys}")]
    public async Task<IActionResult> UpdateCustomerV20(string customerCodeSys, [FromBody] MstCustomerV20UpdateReq? r)
    {
        var res = await svc.UpdateCustomerV20Async(customerCodeSys, r ?? new MstCustomerV20UpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-customer-v20/{customerCodeSys}")]
    public async Task<IActionResult> DeleteCustomerV20(string customerCodeSys)
    {
        var res = await svc.DeleteCustomerV20Async(customerCodeSys);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/customer-in-customer-v20")]
    public async Task<IActionResult> ListLinks([FromQuery] string? customerCodeSysOrg, [FromQuery] string? customerCodeSysPerson) =>
        Ok(new { items = await svc.ListLinksAsync(customerCodeSysOrg, customerCodeSysPerson) });

    [HttpPost("api/v1/customer-in-customer-v20")]
    public async Task<IActionResult> AddLink([FromBody] CustomerInCustomerV20? r)
    {
        var res = await svc.AddLinkAsync(r ?? new CustomerInCustomerV20(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/customer-in-customer-v20/{id:int}")]
    public async Task<IActionResult> DeleteLink(int id)
    {
        var res = await svc.DeleteLinkAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class MstCustomerV20CreateDto
{
    public string? SrcOrgID { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? NetworkID { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerGrpCode { get; set; }
    public string? CustomerSourceCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerNameEN { get; set; }
    public string? CustomerGender { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerMobilePhone { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardCode { get; set; }
    public string? AreaCode { get; set; }
    public string? CustomerAvatarName { get; set; }
    public string? CustomerAvatarSpec { get; set; }
    public string? FlagCustomerAvatarPath { get; set; }
    public string? CustomerAvatarPath { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerDateOfBirth { get; set; }
    public string? GovIDType { get; set; }
    public string? GovIDCardNo { get; set; }
    public string? GovIDCardDate { get; set; }
    public string? GovIDCardPlace { get; set; }
    public string? TaxCode { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNo { get; set; }
    public string? RepresentName { get; set; }
    public string? RepresentPosition { get; set; }
    public string? UserCodeOwner { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? Fax { get; set; }
    public string? Facebook { get; set; }
    public string? InvoiceCustomerName { get; set; }
    public string? InvoiceCustomerAddress { get; set; }
    public string? InvoiceOrgName { get; set; }
    public string? InvoiceEmailSend { get; set; }
    public string? MST { get; set; }
    public string? ListOfCustDynamicFieldValue { get; set; }
    public string? FlagDealer { get; set; }
    public string? FlagSupplier { get; set; }
    public string? FlagEndUser { get; set; }
    public string? FlagShipper { get; set; }
    public string? FlagBank { get; set; }
    public string? FlagInsurrance { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public string? Coordinates { get; set; }
    public string? Org_NNTFullName { get; set; }
    public string? Network_NNTFullName { get; set; }
    public string? mct_CustomerTypeName { get; set; }
    public string? mcg_CustomerGrpName { get; set; }
    public string? mcs_CustomerSourceName { get; set; }
    public string? mp_ProvinceName { get; set; }
    public string? md_DistrictName { get; set; }
    public string? mw_WardName { get; set; }
    public string? ma_AreaName { get; set; }
    public string? mg_GovIDTypeName { get; set; }
    public string? SolutionCode { get; set; }
    public string? FunctionActionType { get; set; }
    public string? CodeGuid { get; set; }
    public string? GLN { get; set; }
    public string? CustomerSourceNameActual { get; set; }
    public string? OrgIDCTMInvoice { get; set; }
    public string? CTMCodeSysInvoice { get; set; }
    public List<CustomerInCustomerV20>? Lst_Customer_InCustomerV20 { get; set; }
}
