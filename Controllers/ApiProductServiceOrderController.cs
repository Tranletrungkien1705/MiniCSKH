using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Sản phẩm, BOM, Thuộc tính &amp; Lệnh sửa chữa VelocaDV — port 1:1 <c>Prd_ProductID</c>, <c>Prd_BOM</c>, <c>Product_CustomField</c>, <c>Mst_ProductImages</c>, <c>Ser_ROProductPart</c>, <c>Ser_ROProductService</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiProductServiceOrderController(IProductServiceOrderService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/prd-product-id")]
    public async Task<IActionResult> SearchProductIds([FromQuery] string? productId, [FromQuery] string? specCode, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchProductIdsAsync(productId, specCode, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpGet("api/v1/prd-product-id/{productId}")]
    public async Task<IActionResult> GetProductId(string productId)
    {
        var item = await svc.GetProductIdAsync(productId);
        return item == null ? NotFound(new { ok = false, errorCode = ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Get, error = $"Không tìm thấy ProductID '{productId}'." }) : Ok(item);
    }

    [HttpPost("api/v1/prd-product-id")]
    public async Task<IActionResult> CreateProductId([FromBody] PrdProductIdCreateDto? r)
    {
        var model = r == null ? new PrdProductId() : new PrdProductId
        {
            SrcOrgID = r.SrcOrgID, ProductID = r.ProductID ?? "", SpecCode = r.SpecCode ?? "",
            PrdCustomFieldCode = r.PrdCustomFieldCode, ProductionDate = r.ProductionDate, LOTNo = r.LOTNo,
            BuyDate = r.BuyDate, SecretNo = r.SecretNo, WarrantyStartDate = r.WarrantyStartDate,
            WarrantyExpiredDate = r.WarrantyExpiredDate, WarrantyDuration = r.WarrantyDuration,
            RefNo1 = r.RefNo1, RefBiz1 = r.RefBiz1, RefNo2 = r.RefNo2, RefBiz2 = r.RefBiz2,
            RefNo3 = r.RefNo3, RefBiz3 = r.RefBiz3, Buyer = r.Buyer, NetworkProductIDCode = r.NetworkProductIDCode,
            ProductIDStatus = r.ProductIDStatus ?? "ACTIVE",
            CustomField1 = r.CustomField1, CustomField2 = r.CustomField2, CustomField3 = r.CustomField3,
            CustomField4 = r.CustomField4, CustomField5 = r.CustomField5, FlagExist = r.FlagExist,
            ms_SpecCode = r.ms_SpecCode, ms_SpecName = r.ms_SpecName, ms_SpecDesc = r.ms_SpecDesc,
            ppidc_PrdCustomFieldCode = r.ppidc_PrdCustomFieldCode, ppidc_PrdCustomFieldName = r.ppidc_PrdCustomFieldName,
            mm_ModelCode = r.mm_ModelCode, mb_BrandCode = r.mb_BrandCode, mb_BrandName = r.mb_BrandName,
            msp_UnitCode = r.msp_UnitCode, msp_UnitName = r.msp_UnitName, ms_CustomField1 = r.ms_CustomField1
        };
        var res = await svc.CreateProductIdAsync(model, CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/prd-product-id/{productId}")]
    public async Task<IActionResult> UpdateProductId(string productId, [FromBody] PrdProductIdUpdateReq? r)
    {
        var res = await svc.UpdateProductIdAsync(productId, r ?? new PrdProductIdUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/prd-product-id/{productId}")]
    public async Task<IActionResult> DeleteProductId(string productId)
    {
        var res = await svc.DeleteProductIdAsync(productId);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/prd-bom")]
    public async Task<IActionResult> ListBoms([FromQuery] string? productCodeParent, [FromQuery] string? productCode) =>
        Ok(new { items = await svc.ListBomsAsync(productCodeParent, productCode) });

    [HttpPost("api/v1/prd-bom")]
    public async Task<IActionResult> CreateBom([FromBody] PrdBom? r)
    {
        var res = await svc.CreateBomAsync(r ?? new PrdBom(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/prd-bom/{id:int}")]
    public async Task<IActionResult> UpdateBom(int id, [FromBody] PrdBomUpdateReq? r)
    {
        var res = await svc.UpdateBomAsync(id, r ?? new PrdBomUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/prd-bom/{id:int}")]
    public async Task<IActionResult> DeleteBom(int id)
    {
        var res = await svc.DeleteBomAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/product-custom-field")]
    public async Task<IActionResult> ListCustomFields([FromQuery] string? code) =>
        Ok(new { items = await svc.ListCustomFieldsAsync(code) });

    [HttpPost("api/v1/product-custom-field")]
    public async Task<IActionResult> CreateCustomField([FromBody] ProductCustomField? r)
    {
        var res = await svc.CreateCustomFieldAsync(r ?? new ProductCustomField(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/product-custom-field/{code}")]
    public async Task<IActionResult> UpdateCustomField(string code, [FromBody] ProductCustomFieldUpdateReq? r)
    {
        var res = await svc.UpdateCustomFieldAsync(code, r ?? new ProductCustomFieldUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/product-custom-field/{code}")]
    public async Task<IActionResult> DeleteCustomField(string code)
    {
        var res = await svc.DeleteCustomFieldAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-product-images")]
    public async Task<IActionResult> ListProductImages([FromQuery] string? productCode) =>
        Ok(new { items = await svc.ListProductImagesAsync(productCode) });

    [HttpPost("api/v1/mst-product-images")]
    public async Task<IActionResult> AddProductImage([FromBody] MstProductImage? r)
    {
        var res = await svc.AddProductImageAsync(r ?? new MstProductImage(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-product-images/{id:int}")]
    public async Task<IActionResult> DeleteProductImage(int id)
    {
        var res = await svc.DeleteProductImageAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/ser-ro-part")]
    public async Task<IActionResult> ListRoParts([FromQuery] string? roNoSys) =>
        Ok(new { items = await svc.ListRoPartsAsync(roNoSys) });

    [HttpPost("api/v1/ser-ro-part")]
    public async Task<IActionResult> AddRoPart([FromBody] SerRoProductPart? r)
    {
        var res = await svc.AddRoPartAsync(r ?? new SerRoProductPart());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/ser-ro-part/{id:int}")]
    public async Task<IActionResult> DeleteRoPart(int id)
    {
        var res = await svc.DeleteRoPartAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/ser-ro-service")]
    public async Task<IActionResult> ListRoServices([FromQuery] string? roNoSys) =>
        Ok(new { items = await svc.ListRoServicesAsync(roNoSys) });

    [HttpPost("api/v1/ser-ro-service")]
    public async Task<IActionResult> AddRoService([FromBody] SerRoProductService? r)
    {
        var res = await svc.AddRoServiceAsync(r ?? new SerRoProductService());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/ser-ro-service/{id:int}")]
    public async Task<IActionResult> DeleteRoService(int id)
    {
        var res = await svc.DeleteRoServiceAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class PrdProductIdCreateDto
{
    public string? SrcOrgID { get; set; }
    public string? ProductID { get; set; }
    public string? SpecCode { get; set; }
    public string? PrdCustomFieldCode { get; set; }
    public string? ProductionDate { get; set; }
    public string? LOTNo { get; set; }
    public string? BuyDate { get; set; }
    public string? SecretNo { get; set; }
    public string? WarrantyStartDate { get; set; }
    public string? WarrantyExpiredDate { get; set; }
    public int WarrantyDuration { get; set; }
    public string? RefNo1 { get; set; }
    public string? RefBiz1 { get; set; }
    public string? RefNo2 { get; set; }
    public string? RefBiz2 { get; set; }
    public string? RefNo3 { get; set; }
    public string? RefBiz3 { get; set; }
    public string? Buyer { get; set; }
    public string? NetworkProductIDCode { get; set; }
    public string? ProductIDStatus { get; set; }
    public string? CustomField1 { get; set; }
    public string? CustomField2 { get; set; }
    public string? CustomField3 { get; set; }
    public string? CustomField4 { get; set; }
    public string? CustomField5 { get; set; }
    public string? FlagExist { get; set; }
    public string? ms_SpecCode { get; set; }
    public string? ms_SpecName { get; set; }
    public string? ms_SpecDesc { get; set; }
    public string? ppidc_PrdCustomFieldCode { get; set; }
    public string? ppidc_PrdCustomFieldName { get; set; }
    public string? mm_ModelCode { get; set; }
    public string? mb_BrandCode { get; set; }
    public string? mb_BrandName { get; set; }
    public string? msp_UnitCode { get; set; }
    public string? msp_UnitName { get; set; }
    public string? ms_CustomField1 { get; set; }
}
