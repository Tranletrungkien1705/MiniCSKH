using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record SysAccessResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysAccess? Data = null);
public record SysObjectPage(List<SysObject> Items, int Total, int Page, int PageSize);

public record SysObjectUpdateReq(
    string? ObjectName = null,
    string? ServiceCode = null,
    string? ObjectType = null,
    string? FlagExecModal = null,
    string? FlagActive = null);

public interface ISysAccessService
{
    Task<List<SysModule>> ListModulesAsync();
    Task<SysObjectPage> SearchObjectsAsync(string? objectCode = null, string? objectName = null, string? serviceCode = null, int page = 1, int pageSize = 50);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysObject? Data)> CreateObjectAsync(SysObject model, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysObject? Data)> UpdateObjectAsync(string objectCode, SysObjectUpdateReq req, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteObjectAsync(string objectCode);

    Task<List<SysAccess>> ListAccessAsync(string? groupCode = null, string? objectCode = null);
    Task<SysAccessResult> AssignAccessAsync(string groupCode, string objectCode, string currentUser);
    Task<SysAccessResult> RevokeAccessAsync(string groupCode, string objectCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<SysAccess> Items)> SaveGroupAccessBatchAsync(string groupCode, IEnumerable<string> objectCodes, string currentUser, IEnumerable<string>? visibleObjectCodes = null, bool scoped = false);
}

/// <summary>Tầng nghiệp vụ Phân quyền Sys_Access / Sys_Object / Sys_Modules.</summary>
public class SysAccessService(AppDbContext db) : ISysAccessService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public Task<List<SysModule>> ListModulesAsync() =>
        db.SysModules.OrderBy(x => x.ModuleCode).AsNoTracking().ToListAsync();

    public async Task<SysObjectPage> SearchObjectsAsync(string? objectCode = null, string? objectName = null, string? serviceCode = null, int page = 1, int pageSize = 50)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.SysObjects.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(objectCode)) { var c = objectCode.Trim(); q = q.Where(x => x.ObjectCode == c); }
        if (!string.IsNullOrWhiteSpace(objectName)) { var p = MauLike(objectName); q = q.Where(x => EF.Functions.Like(x.ObjectName, p)); }
        if (!string.IsNullOrWhiteSpace(serviceCode)) { var sc = serviceCode.Trim(); q = q.Where(x => x.ServiceCode == sc); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ServiceCode).ThenBy(x => x.ObjectCode).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new SysObjectPage(items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysObject? Data)> CreateObjectAsync(SysObject model, string currentUser)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ObjectCode) || string.IsNullOrWhiteSpace(model.ObjectName))
            return (false, 400, SysAccessErr.Sys_Access_Save_InvalidInput, "ObjectCode và ObjectName không được trống.", null);

        var code = model.ObjectCode.Trim();
        if (await db.SysObjects.AnyAsync(x => x.ObjectCode == code))
            return (false, 409, SysAccessErr.Sys_Access_Save_InvalidInput, $"Đối tượng quyền '{code}' đã tồn tại.", null);

        var entity = new SysObject
        {
            ObjectCode = code,
            ObjectName = model.ObjectName.Trim(),
            ServiceCode = string.IsNullOrWhiteSpace(model.ServiceCode) ? "MOD_ETICKET" : model.ServiceCode.Trim(),
            ObjectType = string.IsNullOrWhiteSpace(model.ObjectType) ? "MENU" : model.ObjectType.Trim(),
            FlagExecModal = model.FlagExecModal == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? SysUserGroupConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.SysObjects.Add(entity);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đối tượng quyền '{code}'.", entity);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysObject? Data)> UpdateObjectAsync(string objectCode, SysObjectUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(objectCode))
            return (false, 400, SysAccessErr.Sys_Access_Update_InvalidInput, "Thiếu ObjectCode.", null);
        var code = objectCode.Trim();
        var item = await db.SysObjects.FirstOrDefaultAsync(x => x.ObjectCode == code);
        if (item == null)
            return (false, 404, SysAccessErr.Sys_Access_Update_InvalidInput, $"Không tìm thấy đối tượng '{code}'.", null);

        if (req.ObjectName != null)
        {
            if (string.IsNullOrWhiteSpace(req.ObjectName))
                return (false, 400, SysAccessErr.Sys_Access_Update_InvalidInput, "ObjectName không được rỗng.", null);
            item.ObjectName = req.ObjectName.Trim();
        }
        if (req.ServiceCode != null) item.ServiceCode = string.IsNullOrWhiteSpace(req.ServiceCode) ? null : req.ServiceCode.Trim();
        if (req.ObjectType != null && !string.IsNullOrWhiteSpace(req.ObjectType)) item.ObjectType = req.ObjectType.Trim();
        if (req.FlagExecModal != null) item.FlagExecModal = req.FlagExecModal.Trim() == "1" ? "1" : "0";
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đối tượng '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteObjectAsync(string objectCode)
    {
        if (string.IsNullOrWhiteSpace(objectCode))
            return (false, 400, SysAccessErr.Sys_Access_Delete_InvalidInput, "Thiếu ObjectCode.");
        var code = objectCode.Trim();
        var item = await db.SysObjects.FirstOrDefaultAsync(x => x.ObjectCode == code);
        if (item == null)
            return (false, 404, SysAccessErr.Sys_Access_Delete_InvalidInput, $"Không tìm thấy đối tượng '{code}'.");

        var grants = await db.SysAccesses.Where(x => x.ObjectCode == code).ToListAsync();
        if (grants.Count > 0) db.SysAccesses.RemoveRange(grants);
        db.SysObjects.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa đối tượng '{code}'.");
    }

    public async Task<List<SysAccess>> ListAccessAsync(string? groupCode = null, string? objectCode = null)
    {
        var q = db.SysAccesses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(groupCode)) { var g = groupCode.Trim(); q = q.Where(x => x.GroupCode == g); }
        if (!string.IsNullOrWhiteSpace(objectCode)) { var o = objectCode.Trim(); q = q.Where(x => x.ObjectCode == o); }
        return await q.OrderBy(x => x.GroupCode).ThenBy(x => x.ObjectCode).ToListAsync();
    }

    public async Task<SysAccessResult> AssignAccessAsync(string groupCode, string objectCode, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(groupCode) || string.IsNullOrWhiteSpace(objectCode))
            return new(false, 400, SysAccessErr.Sys_Access_Save_InvalidInput, "GroupCode và ObjectCode không được trống.");

        var g = groupCode.Trim();
        var o = objectCode.Trim();
        if (!await db.SysGroups.AnyAsync(x => x.GroupCode == g))
            return new(false, 404, SysAccessErr.Sys_Group_NotFound, $"Nhóm '{g}' không tồn tại.");
        if (!await db.SysObjects.AnyAsync(x => x.ObjectCode == o))
            return new(false, 400, SysAccessErr.Sys_Access_Save_InvalidInput, $"Đối tượng quyền '{o}' không tồn tại.");

        var existing = await db.SysAccesses.FirstOrDefaultAsync(x => x.GroupCode == g && x.ObjectCode == o);
        if (existing != null)
            return new(true, 200, null, $"Nhóm '{g}' đã có quyền '{o}'.", existing);

        var row = new SysAccess { GroupCode = g, ObjectCode = o, LogLUDTimeUTC = NowStr(), LogLUBy = currentUser };
        db.SysAccesses.Add(row);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cấp quyền '{o}' cho nhóm '{g}'.", row);
    }

    public async Task<SysAccessResult> RevokeAccessAsync(string groupCode, string objectCode)
    {
        if (string.IsNullOrWhiteSpace(groupCode) || string.IsNullOrWhiteSpace(objectCode))
            return new(false, 400, SysAccessErr.Sys_Access_Delete_InvalidInput, "GroupCode và ObjectCode không được trống.");

        var g = groupCode.Trim();
        var o = objectCode.Trim();
        var row = await db.SysAccesses.FirstOrDefaultAsync(x => x.GroupCode == g && x.ObjectCode == o);
        if (row == null)
            return new(false, 404, SysAccessErr.Sys_Access_Delete_InvalidInput, $"Không tìm thấy quyền '{o}' của nhóm '{g}'.");

        db.SysAccesses.Remove(row);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã thu hồi quyền '{o}' khỏi nhóm '{g}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<SysAccess> Items)> SaveGroupAccessBatchAsync(
        string groupCode, IEnumerable<string> objectCodes, string currentUser, IEnumerable<string>? visibleObjectCodes = null, bool scoped = false)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return (false, 400, SysAccessErr.Sys_Access_Save_InvalidInput, "Thiếu GroupCode.", []);

        var g = groupCode.Trim();
        if (!await db.SysGroups.AnyAsync(x => x.GroupCode == g))
            return (false, 404, SysAccessErr.Sys_Group_NotFound, $"Nhóm '{g}' không tồn tại.", []);

        var cleanCodes = (objectCodes ?? []).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList();
        var validSet = (await db.SysObjects.Where(x => cleanCodes.Contains(x.ObjectCode)).Select(x => x.ObjectCode).ToListAsync()).ToHashSet();
        var invalid = cleanCodes.FirstOrDefault(c => !validSet.Contains(c));
        if (invalid != null)
            return (false, 400, SysAccessErr.Sys_Access_Save_InvalidInput, $"Đối tượng quyền '{invalid}' không tồn tại.", []);

        var scopeSet = visibleObjectCodes?
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .ToHashSet();

        if (scopeSet != null && scopeSet.Count > 0)
        {
            // Chỉ xóa/cập nhật trong phạm vi tập dòng đang hiển thị để không làm mất quyền của module/trang khác
            var oldInScope = await db.SysAccesses.Where(x => x.GroupCode == g && scopeSet.Contains(x.ObjectCode)).ToListAsync();
            if (oldInScope.Count > 0) db.SysAccesses.RemoveRange(oldInScope);
            cleanCodes = cleanCodes.Where(c => scopeSet.Contains(c)).ToList();
        }
        else if (scoped)
        {
            return (false, 400, SysAccessErr.Sys_Access_Save_InvalidInput, "Không có đối tượng hiển thị trong phạm vi lọc để cập nhật.", []);
        }
        else
        {
            var old = await db.SysAccesses.Where(x => x.GroupCode == g).ToListAsync();
            if (old.Count > 0) db.SysAccesses.RemoveRange(old);
        }

        var now = NowStr();
        var added = cleanCodes.Select(c => new SysAccess { GroupCode = g, ObjectCode = c, LogLUDTimeUTC = now, LogLUBy = currentUser }).ToList();
        if (added.Count > 0) db.SysAccesses.AddRange(added);
        await db.SaveChangesAsync();
        var totalForGroup = await db.SysAccesses.AsNoTracking().Where(x => x.GroupCode == g).ToListAsync();
        return (true, 200, null, $"Đã lưu {added.Count} quyền trong phạm vi hiển thị (tổng {totalForGroup.Count} quyền) cho nhóm '{g}'.", totalForGroup);
    }
}
