using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Quáº£n lĂ½ PhĂ²ng ban / ÄÆ¡n vá»‹ â€” port 1:1 <c>Mst_DepartmentController.cs</c> â€” <c>Mst_Department</c>.
/// </summary>
[ApiController]
[Route("api/v1/departments")]
[Produces("application/json")]
public class ApiMstDepartmentController(IMstDepartmentService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? departmentCode,
        [FromQuery] string? departmentName,
        [FromQuery] string? parentCode,
        [FromQuery] int? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(departmentCode, departmentName, parentCode, status, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(d => ToDto(
                d,
                res.AgentCounts.GetValueOrDefault(d.DepartmentCode, 0),
                !string.IsNullOrWhiteSpace(d.ParentCode) ? res.ParentNames.GetValueOrDefault(d.ParentCode!) : null)),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    [HttpGet("{departmentCode}")]
    public async Task<IActionResult> GetByCode(string departmentCode)
    {
        var item = await svc.GetByCodeAsync(departmentCode);
        if (item == null)
            return NotFound(new { ok = false, errorCode = MstDepartmentErr.Mst_Department_CheckDB_DepartmentCodeNotFound, error = $"KhĂ´ng tĂ¬m tháº¥y phĂ²ng ban '{departmentCode}'." });

        var count = await svc.CountUsersInDepartmentAsync(item.DepartmentCode);
        return Ok(ToDto(item, count, null));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstDepartmentCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstDepartmentErr.Mst_Department_Create_InvalidInput, error = "Body JSON rá»—ng." });

        var entity = new MstDepartment
        {
            OrgCode = r.OrgCode ?? "ORG_DEFAULT",
            DepartmentCode = r.DepartmentCode ?? "",
            DepartmentName = r.DepartmentName ?? "",
            ParentCode = r.ParentCode,
            Desc = r.Desc,
            Status = r.Status ?? MstDepartmentConst.STATUS_ACTIVE,
            NNTCode = r.NNTCode
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!, 0, null) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{departmentCode}")]
    public async Task<IActionResult> Update(string departmentCode, [FromBody] MstDepartmentUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstDepartmentErr.Mst_Department_Update_InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateAsync(departmentCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!, await svc.CountUsersInDepartmentAsync(res.Data!.DepartmentCode), null) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{departmentCode}")]
    public async Task<IActionResult> Delete(string departmentCode)
    {
        var res = await svc.DeleteAsync(departmentCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstDepartment d, int userCount, string? parentName) => new
    {
        d.Id,
        d.OrgCode,
        d.DepartmentCode,
        d.DepartmentName,
        d.ParentCode,
        parentName,
        d.Desc,
        d.Status,
        statusText = d.StatusText,
        userCount,
        d.NNTCode,
        d.CreatedBy,
        d.CreatedDate,
        d.ModifiedBy,
        d.ModifiedDate
    };
}

public class MstDepartmentCreateDto
{
    public string? OrgCode { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public string? ParentCode { get; set; }
    public string? Desc { get; set; }
    public int? Status { get; set; }
    public string? NNTCode { get; set; }
}
