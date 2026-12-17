using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record SystemSettingResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, SystemSetting? Data = null);

public record SystemSettingUpdateReq(
    string? DisplayName = null,
    string? Description = null,
    string? Category = null,
    int? DefaultSlaId = null,
    int? WarnBeforeMinutes = null,
    int? MaxConcurrentTickets = null,
    string? ChannelCode = null,
    string? DepartmentCode = null,
    string? AgentCode = null,
    string? AutoAssignMode = null,
    bool? FlagAllocateEven = null,
    bool? FlagAssignAgent = null,
    bool? FlagAllMissedCall = null,
    bool? FlagNotifySystem = null,
    bool? FlagNotifyEmail = null,
    bool? FlagNotifySMS = null,
    bool? FlagNotifyZalo = null,
    string? ConfigJson = null,
    bool? IsActive = null,
    string? Remark = null);

public interface ISystemSettingService
{
    Task<List<SystemSetting>> ListAsync(string? category = null, string? q = null, bool? isActive = null);
    Task<SystemSetting?> GetAsync(int id);
    Task<SystemSetting?> GetByKeyAsync(string settingKey);
    Task<SystemSettingResult> CreateAsync(SystemSetting model, string currentUser);
    Task<SystemSettingResult> UpdateAsync(int id, SystemSettingUpdateReq req, string currentUser);
    Task<SystemSettingResult> ToggleActiveAsync(int id, string currentUser);
    Task<SystemSettingResult> DeleteAsync(int id, bool force = false);
}

/// <summary>
/// Tầng nghiệp vụ cấu hình hệ thống CSKH — port 1:1 SystemSettingController.cs (Mst_Sys_Config / Mst_EstablishAllocateETicket / Mst_EstablishRemindETicket).
/// </summary>
public class SystemSettingService(AppDbContext db) : ISystemSettingService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<SystemSetting>> ListAsync(string? category = null, string? q = null, bool? isActive = null)
    {
        var query = db.SystemSettings.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim().ToUpperInvariant();
            query = query.Where(x => x.Category == cat);
        }
        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var m = MauLike(q);
            query = query.Where(x =>
                EF.Functions.Like(x.SettingKey, m) ||
                EF.Functions.Like(x.DisplayName, m) ||
                EF.Functions.Like(x.Description ?? "", m) ||
                EF.Functions.Like(x.DepartmentCode ?? "", m) ||
                EF.Functions.Like(x.ChannelCode ?? "", m));
        }
        return await query.OrderBy(x => x.Category).ThenBy(x => x.Id).AsNoTracking().ToListAsync();
    }

    public Task<SystemSetting?> GetAsync(int id) =>
        db.SystemSettings.FirstOrDefaultAsync(x => x.Id == id);

    public Task<SystemSetting?> GetByKeyAsync(string settingKey)
    {
        if (string.IsNullOrWhiteSpace(settingKey)) return Task.FromResult<SystemSetting?>(null);
        var k = settingKey.Trim().ToUpperInvariant();
        return db.SystemSettings.FirstOrDefaultAsync(x => x.SettingKey == k);
    }

    private async Task<SystemSettingResult?> ValidateFieldsAsync(
        string category,
        string assignMode,
        int? defaultSlaId,
        int warnMinutes,
        int maxTickets,
        bool flagAssignAgent,
        string? agentCode,
        string? configJson)
    {
        if (!SystemSettingConst.ValidCategories.Contains(category))
            return new(false, 400, SystemSettingErr.InvalidCategory,
                $"Nhóm cấu hình '{category}' không hợp lệ (CSKH/SLA/CHANNEL/AUTO_ASSIGN/NOTIFY).");

        if (!SystemSettingConst.ValidAssignModes.Contains(assignMode))
            return new(false, 400, SystemSettingErr.InvalidAssignMode,
                $"Chế độ phân bổ '{assignMode}' không hợp lệ (ROUND_ROBIN/LEAST_LOAD/SPECIFIC_AGENT/MANUAL).");

        if (warnMinutes < 0 || maxTickets < 0)
            return new(false, 400, SystemSettingErr.InvalidInput,
                "Thời gian cảnh báo và số phiếu tối đa không được âm.");

        if (defaultSlaId is > 0 && !await db.Slas.AnyAsync(s => s.Id == defaultSlaId.Value))
            return new(false, 400, SystemSettingErr.InvalidSla,
                $"Không tìm thấy SLA #{defaultSlaId.Value}.");

        if ((flagAssignAgent || assignMode == SystemSettingConst.ASSIGN_SPECIFIC_AGENT) && string.IsNullOrWhiteSpace(agentCode))
            return new(false, 400, SystemSettingErr.InvalidAgent,
                "Khi bật chỉ định Agent (FlagAssignAgent / SPECIFIC_AGENT) bắt buộc chọn AgentCode.");

        if (!string.IsNullOrWhiteSpace(agentCode))
        {
            var code = agentCode.Trim();
            var exists = await db.Agents.AnyAsync(a => a.Email == code || a.Name == code);
            if (!exists)
                return new(false, 400, SystemSettingErr.InvalidAgent,
                    $"Agent '{code}' không tồn tại trong tổ chức.");
        }

        if (!string.IsNullOrWhiteSpace(configJson))
        {
            try { using var _ = JsonDocument.Parse(configJson); }
            catch (JsonException)
            {
                return new(false, 400, SystemSettingErr.InvalidJson, "ConfigJson phải là chuỗi JSON hợp lệ.");
            }
        }

        return null;
    }

    public async Task<SystemSettingResult> CreateAsync(SystemSetting model, string currentUser)
    {
        if (model == null)
            return new(false, 400, SystemSettingErr.InvalidInput, "Dữ liệu cấu hình không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.SettingKey))
            return new(false, 400, SystemSettingErr.InvalidInput, "Thiếu mã khóa cấu hình (SettingKey).");
        if (string.IsNullOrWhiteSpace(model.DisplayName))
            return new(false, 400, SystemSettingErr.InvalidInput, "Thiếu tên hiển thị (DisplayName).");

        var key = model.SettingKey.Trim().ToUpperInvariant().Replace(' ', '_');
        if (await db.SystemSettings.AnyAsync(x => x.SettingKey == key))
            return new(false, 409, SystemSettingErr.DuplicateKey, $"Mã cấu hình '{key}' đã tồn tại.");

        var cat = string.IsNullOrWhiteSpace(model.Category)
            ? SystemSettingConst.CAT_CSKH
            : model.Category.Trim().ToUpperInvariant();
        var mode = string.IsNullOrWhiteSpace(model.AutoAssignMode)
            ? SystemSettingConst.ASSIGN_ROUND_ROBIN
            : model.AutoAssignMode.Trim().ToUpperInvariant();

        var err = await ValidateFieldsAsync(
            cat, mode, model.DefaultSlaId, model.WarnBeforeMinutes, model.MaxConcurrentTickets,
            model.FlagAssignAgent, model.AgentCode, model.ConfigJson);
        if (err != null) return err;

        var nowStr = NowStr();
        model.SettingKey = key;
        model.Category = cat;
        model.DisplayName = model.DisplayName.Trim();
        model.AutoAssignMode = mode;
        model.ChannelCode = string.IsNullOrWhiteSpace(model.ChannelCode) ? null : model.ChannelCode.Trim().ToUpperInvariant();
        model.DepartmentCode = string.IsNullOrWhiteSpace(model.DepartmentCode) ? null : model.DepartmentCode.Trim();
        model.AgentCode = string.IsNullOrWhiteSpace(model.AgentCode) ? null : model.AgentCode.Trim();
        model.CreateDTimeUTC = nowStr;
        model.CreateBy = currentUser;
        model.LogLUDTimeUTC = nowStr;
        model.LogLUBy = currentUser;

        db.SystemSettings.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo cấu hình '{model.SettingKey}'.", model);
    }

    public async Task<SystemSettingResult> UpdateAsync(int id, SystemSettingUpdateReq req, string currentUser)
    {
        var existing = await db.SystemSettings.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return new(false, 404, SystemSettingErr.NotFound, $"Không tìm thấy cấu hình #{id}.");

        if (req.DisplayName != null && string.IsNullOrWhiteSpace(req.DisplayName))
            return new(false, 400, SystemSettingErr.InvalidInput, "Tên hiển thị không được để trống.");

        var cat = string.IsNullOrWhiteSpace(req.Category) ? existing.Category : req.Category.Trim().ToUpperInvariant();
        var mode = string.IsNullOrWhiteSpace(req.AutoAssignMode) ? existing.AutoAssignMode : req.AutoAssignMode.Trim().ToUpperInvariant();
        var slaId = req.DefaultSlaId.HasValue ? (req.DefaultSlaId.Value > 0 ? req.DefaultSlaId.Value : (int?)null) : existing.DefaultSlaId;
        var warn = req.WarnBeforeMinutes ?? existing.WarnBeforeMinutes;
        var maxT = req.MaxConcurrentTickets ?? existing.MaxConcurrentTickets;
        var flagAssign = req.FlagAssignAgent ?? existing.FlagAssignAgent;
        var agentCode = req.AgentCode ?? existing.AgentCode;
        var cfgJson = req.ConfigJson ?? existing.ConfigJson;

        var err = await ValidateFieldsAsync(cat, mode, slaId, warn, maxT, flagAssign, agentCode, cfgJson);
        if (err != null) return err;

        if (!string.IsNullOrWhiteSpace(req.DisplayName)) existing.DisplayName = req.DisplayName.Trim();
        if (req.Description != null) existing.Description = req.Description;
        existing.Category = cat;
        existing.DefaultSlaId = slaId;
        existing.WarnBeforeMinutes = warn;
        existing.MaxConcurrentTickets = maxT;
        if (req.ChannelCode != null) existing.ChannelCode = string.IsNullOrWhiteSpace(req.ChannelCode) ? null : req.ChannelCode.Trim().ToUpperInvariant();
        if (req.DepartmentCode != null) existing.DepartmentCode = string.IsNullOrWhiteSpace(req.DepartmentCode) ? null : req.DepartmentCode.Trim();
        if (req.AgentCode != null) existing.AgentCode = string.IsNullOrWhiteSpace(req.AgentCode) ? null : req.AgentCode.Trim();
        existing.AutoAssignMode = mode;
        if (req.FlagAllocateEven.HasValue) existing.FlagAllocateEven = req.FlagAllocateEven.Value;
        if (req.FlagAssignAgent.HasValue) existing.FlagAssignAgent = req.FlagAssignAgent.Value;
        if (req.FlagAllMissedCall.HasValue) existing.FlagAllMissedCall = req.FlagAllMissedCall.Value;
        if (req.FlagNotifySystem.HasValue) existing.FlagNotifySystem = req.FlagNotifySystem.Value;
        if (req.FlagNotifyEmail.HasValue) existing.FlagNotifyEmail = req.FlagNotifyEmail.Value;
        if (req.FlagNotifySMS.HasValue) existing.FlagNotifySMS = req.FlagNotifySMS.Value;
        if (req.FlagNotifyZalo.HasValue) existing.FlagNotifyZalo = req.FlagNotifyZalo.Value;
        if (req.ConfigJson != null) existing.ConfigJson = string.IsNullOrWhiteSpace(req.ConfigJson) ? null : req.ConfigJson.Trim();
        if (req.IsActive.HasValue) existing.IsActive = req.IsActive.Value;
        if (req.Remark != null) existing.Remark = req.Remark;
        existing.LogLUDTimeUTC = NowStr();
        existing.LogLUBy = currentUser;

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật cấu hình '{existing.SettingKey}'.", existing);
    }

    public async Task<SystemSettingResult> ToggleActiveAsync(int id, string currentUser)
    {
        var existing = await db.SystemSettings.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return new(false, 404, SystemSettingErr.NotFound, $"Không tìm thấy cấu hình #{id}.");
        existing.IsActive = !existing.IsActive;
        existing.LogLUDTimeUTC = NowStr();
        existing.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, existing.IsActive ? "Đã bật cấu hình." : "Đã tắt cấu hình.", existing);
    }

    public async Task<SystemSettingResult> DeleteAsync(int id, bool force = false)
    {
        var existing = await db.SystemSettings.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return new(false, 404, SystemSettingErr.NotFound, $"Không tìm thấy cấu hình #{id}.");
        if (existing.IsSystem && !force)
            return new(false, 400, SystemSettingErr.CannotDeleteSystem,
                $"Cấu hình lõi '{existing.SettingKey}' không cho phép xóa (chỉ có thể tắt IsActive hoặc truyền force=true).");

        db.SystemSettings.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa cấu hình '{existing.SettingKey}'.");
    }
}
