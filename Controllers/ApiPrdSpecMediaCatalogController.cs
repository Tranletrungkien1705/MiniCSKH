using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>API JSON Mst_SpecType1/2, Mst_SpecImage/Files, Mst_ProductGroup &amp; Mst_Attribute/Prd_Attribute — port 1:1.</summary>
[ApiController]
[Produces("application/json")]
public class ApiPrdSpecMediaCatalogController(IPrdSpecMediaCatalogService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet("api/v1/mst-spec-type1")]
    public async Task<IActionResult> ListSpecType1s([FromQuery] string? specType1, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListSpecType1sAsync(specType1, keyword) });

    [HttpPost("api/v1/mst-spec-type1")]
    public async Task<IActionResult> CreateSpecType1([FromBody] MstSpecType1? r)
    {
        var res = await svc.CreateSpecType1Async(r ?? new MstSpecType1(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-spec-type1/{specType1}")]
    public async Task<IActionResult> UpdateSpecType1(string specType1, [FromBody] MstSpecType1UpdateReq? r)
    {
        var res = await svc.UpdateSpecType1Async(specType1, r ?? new MstSpecType1UpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-spec-type1/{specType1}")]
    public async Task<IActionResult> DeleteSpecType1(string specType1)
    {
        var res = await svc.DeleteSpecType1Async(specType1);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-spec-type2")]
    public async Task<IActionResult> ListSpecType2s([FromQuery] string? specType2, [FromQuery] string? keyword) =>
        Ok(new { items = await svc.ListSpecType2sAsync(specType2, keyword) });

    [HttpPost("api/v1/mst-spec-type2")]
    public async Task<IActionResult> CreateSpecType2([FromBody] MstSpecType2? r)
    {
        var res = await svc.CreateSpecType2Async(r ?? new MstSpecType2(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-spec-type2/{specType2}")]
    public async Task<IActionResult> UpdateSpecType2(string specType2, [FromBody] MstSpecType2UpdateReq? r)
    {
        var res = await svc.UpdateSpecType2Async(specType2, r ?? new MstSpecType2UpdateReq(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-spec-type2/{specType2}")]
    public async Task<IActionResult> DeleteSpecType2(string specType2)
    {
        var res = await svc.DeleteSpecType2Async(specType2);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-spec-image")]
    public async Task<IActionResult> ListSpecImages([FromQuery] string? specCode) =>
        Ok(new { items = await svc.ListSpecImagesAsync(specCode) });

    [HttpPost("api/v1/mst-spec-image")]
    public async Task<IActionResult> CreateSpecImage([FromBody] MstSpecImage? r)
    {
        var res = await svc.CreateSpecImageAsync(r ?? new MstSpecImage(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-spec-image/{id:int}")]
    public async Task<IActionResult> DeleteSpecImage(int id)
    {
        var res = await svc.DeleteSpecImageAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-spec-file")]
    public async Task<IActionResult> ListSpecFiles([FromQuery] string? specCode) =>
        Ok(new { items = await svc.ListSpecFilesAsync(specCode) });

    [HttpPost("api/v1/mst-spec-file")]
    public async Task<IActionResult> CreateSpecFile([FromBody] MstSpecFile? r)
    {
        var res = await svc.CreateSpecFileAsync(r ?? new MstSpecFile(), CurrentUser());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-spec-file/{id:int}")]
    public async Task<IActionResult> DeleteSpecFile(int id)
    {
        var res = await svc.DeleteSpecFileAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-product-group")]
    public async Task<IActionResult> SearchProductGroups([FromQuery] string? keyword, [FromQuery] string? parentCode, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total, p, ps) = await svc.SearchProductGroupsAsync(keyword, parentCode, page, pageSize);
        return Ok(new { items, total, page = p, pageSize = ps });
    }

    [HttpPost("api/v1/mst-product-group")]
    public async Task<IActionResult> CreateProductGroup([FromBody] MstProductGroup? r)
    {
        var res = await svc.CreateProductGroupAsync(r ?? new MstProductGroup());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-product-group/{grpCode}")]
    public async Task<IActionResult> UpdateProductGroup(string grpCode, [FromBody] MstProductGroupUpdateReq? r)
    {
        var res = await svc.UpdateProductGroupAsync(grpCode, r ?? new MstProductGroupUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-product-group/{grpCode}")]
    public async Task<IActionResult> DeleteProductGroup(string grpCode)
    {
        var res = await svc.DeleteProductGroupAsync(grpCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/mst-attribute")]
    public async Task<IActionResult> ListAttributes([FromQuery] string? attributeCode) =>
        Ok(new { items = await svc.ListAttributesAsync(attributeCode) });

    [HttpPost("api/v1/mst-attribute")]
    public async Task<IActionResult> CreateAttribute([FromBody] MstAttribute? r)
    {
        var res = await svc.CreateAttributeAsync(r ?? new MstAttribute());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("api/v1/mst-attribute/{attributeCode}")]
    public async Task<IActionResult> UpdateAttribute(string attributeCode, [FromBody] MstAttributeUpdateReq? r)
    {
        var res = await svc.UpdateAttributeAsync(attributeCode, r ?? new MstAttributeUpdateReq());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/mst-attribute/{attributeCode}")]
    public async Task<IActionResult> DeleteAttribute(string attributeCode)
    {
        var res = await svc.DeleteAttributeAsync(attributeCode);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("api/v1/prd-attribute")]
    public async Task<IActionResult> ListPrdAttributes([FromQuery] string? productCode) =>
        Ok(new { items = await svc.ListPrdAttributesAsync(productCode) });

    [HttpPost("api/v1/prd-attribute")]
    public async Task<IActionResult> SavePrdAttribute([FromBody] PrdAttribute? r)
    {
        var res = await svc.SavePrdAttributeAsync(r ?? new PrdAttribute());
        return res.Ok ? Ok(new { ok = true, message = res.Message, data = res.Data }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("api/v1/prd-attribute/{id:int}")]
    public async Task<IActionResult> DeletePrdAttribute(int id)
    {
        var res = await svc.DeletePrdAttributeAsync(id);
        return res.Ok ? Ok(new { ok = true, message = res.Message }) : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
