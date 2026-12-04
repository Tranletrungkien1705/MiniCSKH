using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Cấu hình hệ thống CSKH/SLA/Kênh/Auto-assign — port 1:1 SystemSettingController.cs — SystemSetting.
/// </summary>
[ApiController]
[Route("api/v1/settings")]
[Produces("application/json")]
public class ApiSystemSettingController(ISystemSettingService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? category, [FromQuery] string? q, [FromQuery] bool? isActive)
        => Ok(await svc.ListAsync(category, q, isActive));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await svc.GetAsync(id);
        return item == null
            ? NotFound(new { ok = false, errorCode = SystemSettingErr.NotFound, error = $"Không tìm thấy cấu hình #{id}." })
            : Ok(item);
    }

    [HttpGet("by-key/{key}")]
    public async Task<IActionResult> GetByKey(string key)
    {
        var item = await svc.GetByKeyAsync(key);
        return item == null
            ? NotFound(new { ok = false, errorCode = SystemSettingErr.NotFound, error = $"Không tìm thấy cấu hình '{key}'." })
            : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SystemSettingCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SystemSettingErr.InvalidInput, error = "Body JSON rỗng." });

        var entity = new SystemSetting
        {
            SettingKey = r.SettingKey ?? "",
            Category = r.Category ?? SystemSettingConst.CAT_CSKH,
            DisplayName = r.DisplayName ?? "",
            Description = r.Description,
            DefaultSlaId = r.DefaultSlaId,
            WarnBeforeMinutes = r.WarnBeforeMinutes ?? 30,
            MaxConcurrentTickets = r.MaxConcurrentTickets ?? 20,
            ChannelCode = r.ChannelCode,
            DepartmentCode = r.DepartmentCode,
            AgentCode = r.AgentCode,
            AutoAssignMode = r.AutoAssignMode ?? SystemSettingConst.ASSIGN_ROUND_ROBIN,
            FlagAllocateEven = r.FlagAllocateEven ?? false,
            FlagAssignAgent = r.FlagAssignAgent ?? false,
            FlagAllMissedCall = r.FlagAllMissedCall ?? false,
            FlagNotifySystem = r.FlagNotifySystem ?? true,
            FlagNotifyEmail = r.FlagNotifyEmail ?? false,
            FlagNotifySMS = r.FlagNotifySMS ?? false,
            FlagNotifyZalo = r.FlagNotifyZalo ?? false,
            ConfigJson = r.ConfigJson,
            IsActive = r.IsActive ?? true,
            IsSystem = r.IsSystem ?? false,
            Remark = r.Remark
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SystemSettingUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = SystemSettingErr.InvalidInput, error = "Body JSON rỗng." });
        var res = await svc.UpdateAsync(id, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPatch("{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var res = await svc.ToggleActiveAsync(id, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] bool force = false)
    {
        var res = await svc.DeleteAsync(id, force);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}

public class SystemSettingCreateDto
{
    public string? SettingKey { get; set; }
    public string? Category { get; set; }
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public int? DefaultSlaId { get; set; }
    public int? WarnBeforeMinutes { get; set; }
    public int? MaxConcurrentTickets { get; set; }
    public string? ChannelCode { get; set; }
    public string? DepartmentCode { get; set; }
    public string? AgentCode { get; set; }
    public string? AutoAssignMode { get; set; }
    public bool? FlagAllocateEven { get; set; }
    public bool? FlagAssignAgent { get; set; }
    public bool? FlagAllMissedCall { get; set; }
    public bool? FlagNotifySystem { get; set; }
    public bool? FlagNotifyEmail { get; set; }
    public bool? FlagNotifySMS { get; set; }
    public bool? FlagNotifyZalo { get; set; }
    public string? ConfigJson { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsSystem { get; set; }
    public string? Remark { get; set; }
}
