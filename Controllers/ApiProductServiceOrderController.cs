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
    public async Task<IActionResult> CreateProductId([FromBody] PrdProductId? r)
    {
        var res = await svc.CreateProductIdAsync(r ?? new PrdProductId(), CurrentUser());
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
