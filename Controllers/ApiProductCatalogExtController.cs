using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Model, Loại SP, Đơn vị tính, Spec, Bảng giá &amp; Thuộc tính Serial — port 1:1 <c>Mst_Model</c>, <c>Mst_ProductType</c>, <c>Mst_Unit</c>, <c>Mst_Spec</c>, <c>Mst_SpecPrice</c>, <c>Prd_PrdIDCustomField</c>.</summary>
[ApiController]
[Produces("application/json")]
public class ApiProductCatalogExtController(IProductCatalogExtService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-model")]
    public async Task<IActionResult> ListModels([FromQuery] string? modelCode, [FromQuery] string? brandCode, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListModelsAsync(modelCode, brandCode, keyword) });

    [HttpPost("api/v1/mst-model")]
    public async Task<IActionResult> CreateModel([FromBody] MstModel? r)
    {
        var res = await svc.CreateModelAsync(r ?? new MstModel(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-model/{modelCode}")]
    public async Task<IActionResult> UpdateModel(string modelCode, [FromBody] MstModelUpdateReq? r)
    {
        var res = await svc.UpdateModelAsync(modelCode, r ?? new MstModelUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-model/{modelCode}")]
    public async Task<IActionResult> DeleteModel(string modelCode)
    {
        var res = await svc.DeleteModelAsync(modelCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-product-type")]
    public async Task<IActionResult> ListProductTypes([FromQuery] string? productType) =>
        Ok(new { items = await svc.ListProductTypesAsync(productType) });

    [HttpPost("api/v1/mst-product-type")]
    public async Task<IActionResult> CreateProductType([FromBody] MstProductType? r)
    {
        var res = await svc.CreateProductTypeAsync(r ?? new MstProductType());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-product-type/{productType}")]
    public async Task<IActionResult> UpdateProductType(string productType, [FromBody] MstProductTypeUpdateReq? r)
    {
        var res = await svc.UpdateProductTypeAsync(productType, r ?? new MstProductTypeUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-product-type/{productType}")]
    public async Task<IActionResult> DeleteProductType(string productType)
    {
        var res = await svc.DeleteProductTypeAsync(productType);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-unit")]
    public async Task<IActionResult> ListUnits([FromQuery] string? unitCode) =>
        Ok(new { items = await svc.ListUnitsAsync(unitCode) });

    [HttpPost("api/v1/mst-unit")]
    public async Task<IActionResult> CreateUnit([FromBody] MstUnit? r)
    {
        var res = await svc.CreateUnitAsync(r ?? new MstUnit(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-unit/{unitCode}")]
    public async Task<IActionResult> UpdateUnit(string unitCode, [FromBody] MstUnitUpdateReq? r)
    {
        var res = await svc.UpdateUnitAsync(unitCode, r ?? new MstUnitUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-unit/{unitCode}")]
    public async Task<IActionResult> DeleteUnit(string unitCode)
    {
        var res = await svc.DeleteUnitAsync(unitCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-spec")]
    public async Task<IActionResult> SearchSpecs([FromQuery] string? specCode, [FromQuery] string? modelCode, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchSpecsAsync(specCode, modelCode, keyword, page, pageSize);
        return Ok(new { items = res.Items, res.Total, res.Page, res.PageSize });
    }

    [HttpPost("api/v1/mst-spec")]
    public async Task<IActionResult> CreateSpec([FromBody] MstSpec? r)
    {
        var res = await svc.CreateSpecAsync(r ?? new MstSpec(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-spec/{specCode}")]
    public async Task<IActionResult> UpdateSpec(string specCode, [FromBody] MstSpecUpdateReq? r)
    {
        var res = await svc.UpdateSpecAsync(specCode, r ?? new MstSpecUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-spec/{specCode}")]
    public async Task<IActionResult> DeleteSpec(string specCode)
    {
        var res = await svc.DeleteSpecAsync(specCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-spec-price")]
    public async Task<IActionResult> ListSpecPrices([FromQuery] string? specCode, [FromQuery] string? unitCode) =>
        Ok(new { items = await svc.ListSpecPricesAsync(specCode, unitCode) });

    [HttpPost("api/v1/mst-spec-price")]
    public async Task<IActionResult> CreateSpecPrice([FromBody] MstSpecPrice? r)
    {
        var res = await svc.CreateSpecPriceAsync(r ?? new MstSpecPrice(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-spec-price/{id:int}")]
    public async Task<IActionResult> UpdateSpecPrice(int id, [FromBody] MstSpecPriceUpdateReq? r)
    {
        var res = await svc.UpdateSpecPriceAsync(id, r ?? new MstSpecPriceUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-spec-price/{id:int}")]
    public async Task<IActionResult> DeleteSpecPrice(int id)
    {
        var res = await svc.DeleteSpecPriceAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/prd-prdid-custom-field")]
    public async Task<IActionResult> ListPrdIdCustomFields([FromQuery] string? code) =>
        Ok(new { items = await svc.ListPrdIdCustomFieldsAsync(code) });

    [HttpPost("api/v1/prd-prdid-custom-field")]
    public async Task<IActionResult> CreatePrdIdCustomField([FromBody] PrdPrdIdCustomField? r)
    {
        var res = await svc.CreatePrdIdCustomFieldAsync(r ?? new PrdPrdIdCustomField(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/prd-prdid-custom-field/{code}")]
    public async Task<IActionResult> UpdatePrdIdCustomField(string code, [FromBody] PrdPrdIdCustomFieldUpdateReq? r)
    {
        var res = await svc.UpdatePrdIdCustomFieldAsync(code, r ?? new PrdPrdIdCustomFieldUpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/prd-prdid-custom-field/{code}")]
    public async Task<IActionResult> DeletePrdIdCustomField(string code)
    {
        var res = await svc.DeletePrdIdCustomFieldAsync(code);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
