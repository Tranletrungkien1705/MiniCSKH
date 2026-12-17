using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record SysSolutionUpdateReq(string? SolutionName = null, string? FlagActive = null, string? VersionTag = null, string? CategoryGroup = null, string? BaseUrl = null, string? SupportEmail = null, string? Description = null);
public record OsInosOrgUpdateReq(string? ParentId = null, string? Name = null, string? BizType = null, string? BizField = null, string? OrgSize = null, string? ContactName = null, string? Email = null, string? PhoneNo = null, string? Description = null, bool? Enable = null, string? CurrentUserRole = null, string? FlagActive = null, string? FlagNetworkExist = null);
public record OsInosUserUpdateReq(string? Name = null, string? Language = null, int? TimeZone = null, string? Avatar = null);
public record OsInosUserLicenseUpdateReq(string? ModulesJson = null, string? UserName = null, string? RoleLevel = null, int? AssignedModulesCount = null, string? FlagActive = null, string? GrantedDTimeUTC = null, string? ExpiredDTimeUTC = null);

public interface ISysSolutionInosOsService
{
    Task<List<SysSolution>> ListSolutionsAsync(string? solutionCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysSolution? Data)> CreateSolutionAsync(SysSolution model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysSolution? Data)> UpdateSolutionAsync(string solutionCode, SysSolutionUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSolutionAsync(string solutionCode);

    Task<List<SysObjectInModules>> ListObjectInModulesAsync(string? moduleCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysObjectInModules? Data)> AddObjectInModuleAsync(SysObjectInModules model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteObjectInModuleAsync(int id);

    Task<List<SysUserLicense>> ListUserLicensesAsync(string? userCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUserLicense? Data)> CreateUserLicenseAsync(SysUserLicense model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserLicenseAsync(int id);

    Task<List<SysAbilityViewCall>> ListAbilityViewCallsAsync(string? groupCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysAbilityViewCall? Data)> UpsertAbilityViewCallAsync(SysAbilityViewCall model, string user);

    Task<(List<OsInosOrg> Items, int Total, int Page, int PageSize)> SearchOsOrgsAsync(string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrg? Data)> CreateOsOrgAsync(OsInosOrg model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrg? Data)> UpdateOsOrgAsync(string srcInosOrgId, OsInosOrgUpdateReq req, string user);

    Task<List<OsInosUser>> ListOsUsersAsync(string? email = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUser? Data)> CreateOsUserAsync(OsInosUser model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUser? Data)> UpdateOsUserAsync(string email, OsInosUserUpdateReq req, string user);

    Task<List<OsInosUserLicense>> ListOsUserLicensesAsync(string? userId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUserLicense? Data)> UpsertOsUserLicenseAsync(OsInosUserLicense model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUserLicense? Data)> UpdateOsUserLicenseAsync(int id, OsInosUserLicenseUpdateReq req);

    Task<List<OsInosOrgSolution>> ListOsOrgSolutionsAsync(string? srcOrgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrgSolution? Data)> CreateOsOrgSolutionAsync(OsInosOrgSolution model, string user);
}

public class SysSolutionInosOsService(AppDbContext db) : ISysSolutionInosOsService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<SysSolution>> ListSolutionsAsync(string? solutionCode = null)
    {
        var q = db.SysSolutions.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(solutionCode)) { var s = solutionCode.Trim(); q = q.Where(x => x.SolutionCode == s); }
        return await q.OrderBy(x => x.SolutionCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysSolution? Data)> CreateSolutionAsync(SysSolution model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SolutionCode) || string.IsNullOrWhiteSpace(model.SolutionName))
            return (false, 400, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, "SolutionCode và SolutionName bắt buộc.", null);
        var code = model.SolutionCode.Trim().ToUpperInvariant();
        if (await db.SysSolutions.AnyAsync(x => x.SolutionCode == code))
            return (false, 409, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, $"Solution '{code}' đã tồn tại.", null);
        var row = new SysSolution { SolutionCode = code, SolutionName = model.SolutionName.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = NowStr(), LogLUBy = user, VersionTag = model.VersionTag?.Trim(), CategoryGroup = model.CategoryGroup?.Trim(), BaseUrl = model.BaseUrl?.Trim(), SupportEmail = model.SupportEmail?.Trim(), Description = model.Description?.Trim() };
        db.SysSolutions.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Giải pháp '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysSolution? Data)> UpdateSolutionAsync(string solutionCode, SysSolutionUpdateReq req, string user)
    {
        var code = solutionCode?.Trim().ToUpperInvariant() ?? "";
        var item = await db.SysSolutions.FirstOrDefaultAsync(x => x.SolutionCode == code);
        if (item == null) return (false, 404, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, $"Không tìm thấy Giải pháp '{code}'.", null);
        if (req.SolutionName != null) item.SolutionName = req.SolutionName.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.VersionTag != null) item.VersionTag = req.VersionTag.Trim();
        if (req.CategoryGroup != null) item.CategoryGroup = req.CategoryGroup.Trim();
        if (req.BaseUrl != null) item.BaseUrl = req.BaseUrl.Trim();
        if (req.SupportEmail != null) item.SupportEmail = req.SupportEmail.Trim();
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Giải pháp '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSolutionAsync(string solutionCode)
    {
        var code = solutionCode?.Trim().ToUpperInvariant() ?? "";
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var item = await db.SysSolutions.FirstOrDefaultAsync(x => x.SolutionCode == code);
            if (item == null) return (false, 404, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, $"Không tìm thấy Giải pháp '{code}'.");
            var orgSlns = await db.OsInosOrgSolutions.Where(x => x.SolutionCode == code).ToListAsync();
            db.OsInosOrgSolutions.RemoveRange(orgSlns);
            db.SysSolutions.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa Giải pháp '{code}'.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, 500, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, "Lỗi xóa Giải pháp.");
        }
    }

    public async Task<List<SysObjectInModules>> ListObjectInModulesAsync(string? moduleCode = null)
    {
        var q = db.SysObjectInModules.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(moduleCode)) { var m = moduleCode.Trim(); q = q.Where(x => x.ModuleCode == m); }
        return await q.OrderBy(x => x.ModuleCode).ThenBy(x => x.ObjectCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysObjectInModules? Data)> AddObjectInModuleAsync(SysObjectInModules model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ModuleCode) || string.IsNullOrWhiteSpace(model.ObjectCode))
            return (false, 400, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, "ModuleCode và ObjectCode bắt buộc.", null);
        var mc = model.ModuleCode.Trim();
        var oc = model.ObjectCode.Trim();
        if (await db.SysObjectInModules.AnyAsync(x => x.ModuleCode == mc && x.ObjectCode == oc))
            return (false, 409, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, $"'{oc}' đã thuộc Module '{mc}'.", null);
        var row = new SysObjectInModules { ModuleCode = mc, ObjectCode = oc, LogLUDTimeUTC = NowStr(), LogLUBy = user, ModuleName = model.ModuleName?.Trim(), ObjectName = model.ObjectName?.Trim(), OrderIdx = model.OrderIdx, IsMenuVisible = model.IsMenuVisible, FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim() };
        db.SysObjectInModules.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán '{oc}' vào '{mc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteObjectInModuleAsync(int id)
    {
        var item = await db.SysObjectInModules.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SysSolutionInosOsErr.Sys_Access_Save_InvalidInput, $"Không tìm thấy bản ghi #{id}.");
        db.SysObjectInModules.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ObjectInModule #{id}.");
    }

    public async Task<List<SysUserLicense>> ListUserLicensesAsync(string? userCode = null)
    {
        var q = db.SysUserLicenses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        return await q.OrderBy(x => x.UserCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUserLicense? Data)> CreateUserLicenseAsync(SysUserLicense model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserCode))
            return (false, 400, SysSolutionInosOsErr.Inos_LicService_AddOrgSolutionUsers, "UserCode bắt buộc.", null);
        var row = new SysUserLicense
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            UserCode = model.UserCode.Trim(),
            SolutionCode = string.IsNullOrWhiteSpace(model.SolutionCode) ? "SKYCS" : model.SolutionCode.Trim(),
            LicenseKey = model.LicenseKey,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.SysUserLicenses.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cấp license cho '{row.UserCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserLicenseAsync(int id)
    {
        var item = await db.SysUserLicenses.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SysSolutionInosOsErr.Inos_LicService_GetCurrentUserLicense, $"Không tìm thấy license #{id}.");
        db.SysUserLicenses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa license #{id}.");
    }

    public async Task<List<SysAbilityViewCall>> ListAbilityViewCallsAsync(string? groupCode = null)
    {
        var q = db.SysAbilityViewCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(groupCode)) { var g = groupCode.Trim(); q = q.Where(x => x.GroupCode == g); }
        return await q.OrderBy(x => x.GroupCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysAbilityViewCall? Data)> UpsertAbilityViewCallAsync(SysAbilityViewCall model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.GroupCode))
            return (false, 400, SysSolutionInosOsErr.Sys_AbilityViewCall_Save_InvalidGroupCode, "GroupCode bắt buộc.", null);
        var gc = model.GroupCode.Trim();
        var item = await db.SysAbilityViewCalls.FirstOrDefaultAsync(x => x.GroupCode == gc);
        var now = NowStr();
        if (item == null)
        {
            item = new SysAbilityViewCall
            {
                GroupCode = gc,
                NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
                FlagViewUserAction = model.FlagViewUserAction,
                FlagViewDepartment = model.FlagViewDepartment,
                FlagViewCompany = model.FlagViewCompany,
                FlagViewAll = model.FlagViewAll,
                LogLUDTimeUTC = now,
                LogLUBy = user,
                GroupName = model.GroupName?.Trim(),
                CanListenRecording = model.CanListenRecording,
                CanDownloadRecording = model.CanDownloadRecording,
                CanMonitorLive = model.CanMonitorLive
            };
            db.SysAbilityViewCalls.Add(item);
        }
        else
        {
            item.FlagViewUserAction = model.FlagViewUserAction;
            item.FlagViewDepartment = model.FlagViewDepartment;
            item.FlagViewCompany = model.FlagViewCompany;
            item.FlagViewAll = model.FlagViewAll;
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu quyền xem cuộc gọi cho '{gc}'.", item);
    }

    public async Task<(List<OsInosOrg> Items, int Total, int Page, int PageSize)> SearchOsOrgsAsync(string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.OsInosOrgs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SrcInosOrgId, pat, "\\") || EF.Functions.Like(x.Name, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SrcInosOrgId).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrg? Data)> CreateOsOrgAsync(OsInosOrg model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcInosOrgId) || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, SysSolutionInosOsErr.Inos_OrgService_GetMyOrgList, "SrcInosOrgId và Name bắt buộc.", null);
        var id = model.SrcInosOrgId.Trim();
        if (await db.OsInosOrgs.AnyAsync(x => x.SrcInosOrgId == id))
            return (false, 409, SysSolutionInosOsErr.Inos_OrgService_GetMyOrgList, $"OS Org '{id}' đã tồn tại.", null);

        var row = new OsInosOrg
        {
            SrcInosOrgId = id,
            ParentId = model.ParentId?.Trim(),
            Name = model.Name.Trim(),
            BizType = model.BizType?.Trim(),
            BizField = model.BizField?.Trim(),
            OrgSize = model.OrgSize?.Trim(),
            ContactName = model.ContactName?.Trim(),
            Email = model.Email?.Trim(),
            PhoneNo = model.PhoneNo?.Trim(),
            Description = model.Description?.Trim(),
            Enable = model.Enable,
            CurrentUserRole = model.CurrentUserRole?.Trim() ?? "ADMIN",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            FlagNetworkExist = model.FlagNetworkExist?.Trim() ?? "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.OsInosOrgs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo OS Org '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrg? Data)> UpdateOsOrgAsync(string srcInosOrgId, OsInosOrgUpdateReq req, string user)
    {
        var id = srcInosOrgId?.Trim() ?? "";
        var item = await db.OsInosOrgs.FirstOrDefaultAsync(x => x.SrcInosOrgId == id);
        if (item == null) return (false, 404, SysSolutionInosOsErr.Inos_OrgService_GetMyOrgList, $"Không tìm thấy OS Org '{id}'.", null);

        if (req.ParentId != null) item.ParentId = req.ParentId.Trim();
        if (req.Name != null) item.Name = req.Name.Trim();
        if (req.BizType != null) item.BizType = req.BizType.Trim();
        if (req.BizField != null) item.BizField = req.BizField.Trim();
        if (req.OrgSize != null) item.OrgSize = req.OrgSize.Trim();
        if (req.ContactName != null) item.ContactName = req.ContactName.Trim();
        if (req.Email != null) item.Email = req.Email.Trim();
        if (req.PhoneNo != null) item.PhoneNo = req.PhoneNo.Trim();
        if (req.Description != null) item.Description = req.Description.Trim();
        if (req.Enable.HasValue) item.Enable = req.Enable.Value;
        if (req.CurrentUserRole != null) item.CurrentUserRole = req.CurrentUserRole.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.FlagNetworkExist != null) item.FlagNetworkExist = req.FlagNetworkExist.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OS Org '{id}'.", item);
    }

    public async Task<List<OsInosUser>> ListOsUsersAsync(string? email = null)
    {
        var q = db.OsInosUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(email)) { var e = email.Trim(); q = q.Where(x => x.Email == e); }
        return await q.OrderBy(x => x.Email).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUser? Data)> CreateOsUserAsync(OsInosUser model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, SysSolutionInosOsErr.Inos_AccountService_Register, "Email và Name bắt buộc.", null);
        var email = model.Email.Trim();
        if (await db.OsInosUsers.AnyAsync(x => x.Email == email))
            return (false, 409, SysSolutionInosOsErr.Inos_AccountService_Register, $"User '{email}' đã tồn tại.", null);

        var row = new OsInosUser
        {
            SrcUserId = string.IsNullOrWhiteSpace(model.SrcUserId) ? Guid.NewGuid().ToString("N")[..12] : model.SrcUserId.Trim(),
            Name = model.Name.Trim(),
            Email = email,
            Language = model.Language?.Trim() ?? "vi",
            TimeZone = model.TimeZone,
            Avatar = model.Avatar?.Trim(),
            Password = model.Password,
            VerificationCode = model.VerificationCode,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.OsInosUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo OS User '{email}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUser? Data)> UpdateOsUserAsync(string email, OsInosUserUpdateReq req, string user)
    {
        var e = email?.Trim() ?? "";
        var item = await db.OsInosUsers.FirstOrDefaultAsync(x => x.Email == e);
        if (item == null) return (false, 404, SysSolutionInosOsErr.Inos_AccountService_GetUser, $"Không tìm thấy OS User '{e}'.", null);
        if (req.Name != null) item.Name = req.Name.Trim();
        if (req.Language != null) item.Language = req.Language.Trim();
        if (req.TimeZone.HasValue) item.TimeZone = req.TimeZone.Value;
        if (req.Avatar != null) item.Avatar = req.Avatar.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OS User '{e}'.", item);
    }

    public async Task<List<OsInosUserLicense>> ListOsUserLicensesAsync(string? userId = null)
    {
        var q = db.OsInosUserLicenses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userId)) { var u = userId.Trim(); q = q.Where(x => x.UserId == u); }
        return await q.OrderBy(x => x.UserId).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUserLicense? Data)> UpsertOsUserLicenseAsync(OsInosUserLicense model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserId) || string.IsNullOrWhiteSpace(model.SolutionCode))
            return (false, 400, SysSolutionInosOsErr.Inos_LicService_GetCurrentUserLicense, "UserId và SolutionCode bắt buộc.", null);
        var uid = model.UserId.Trim();
        var sln = model.SolutionCode.Trim();
        var item = await db.OsInosUserLicenses.FirstOrDefaultAsync(x => x.UserId == uid && x.SolutionCode == sln);
        if (item == null)
        {
            item = new OsInosUserLicense
            {
                SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
                UserId = uid,
                SolutionCode = sln,
                ModulesJson = model.ModulesJson,
                UserName = model.UserName?.Trim(),
                RoleLevel = model.RoleLevel?.Trim(),
                AssignedModulesCount = model.AssignedModulesCount,
                FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
                GrantedDTimeUTC = model.GrantedDTimeUTC?.Trim(),
                ExpiredDTimeUTC = model.ExpiredDTimeUTC?.Trim()
            };
            db.OsInosUserLicenses.Add(item);
        }
        else
        {
            if (model.ModulesJson != null) item.ModulesJson = model.ModulesJson; // Anti-wipe
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu license module '{uid}/{sln}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUserLicense? Data)> UpdateOsUserLicenseAsync(int id, OsInosUserLicenseUpdateReq req)
    {
        var item = await db.OsInosUserLicenses.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SysSolutionInosOsErr.Inos_LicService_GetCurrentUserLicense, $"Không tìm thấy OsInosUserLicense #{id}.", null);
        if (req.ModulesJson != null) item.ModulesJson = req.ModulesJson; // Anti-wipe
        if (req.UserName != null) item.UserName = req.UserName.Trim();
        if (req.RoleLevel != null) item.RoleLevel = req.RoleLevel.Trim();
        if (req.AssignedModulesCount.HasValue) item.AssignedModulesCount = req.AssignedModulesCount.Value;
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim();
        if (req.GrantedDTimeUTC != null) item.GrantedDTimeUTC = req.GrantedDTimeUTC.Trim();
        if (req.ExpiredDTimeUTC != null) item.ExpiredDTimeUTC = req.ExpiredDTimeUTC.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OsInosUserLicense #{id}.", item);
    }

    public async Task<List<OsInosOrgSolution>> ListOsOrgSolutionsAsync(string? srcOrgId = null)
    {
        var q = db.OsInosOrgSolutions.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        return await q.OrderBy(x => x.SrcOrgID).ThenBy(x => x.SolutionCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrgSolution? Data)> CreateOsOrgSolutionAsync(OsInosOrgSolution model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID) || string.IsNullOrWhiteSpace(model.SolutionCode))
            return (false, 400, SysSolutionInosOsErr.Inos_LicService_GetOrgSolutionModules, "SrcOrgID và SolutionCode bắt buộc.", null);
        var org = model.SrcOrgID.Trim();
        var sln = model.SolutionCode.Trim();
        if (await db.OsInosOrgSolutions.AnyAsync(x => x.SrcOrgID == org && x.SolutionCode == sln))
            return (false, 409, SysSolutionInosOsErr.Inos_LicService_GetOrgSolutionModules, $"'{org}' đã gán '{sln}'.", null);
        var row = new OsInosOrgSolution
        {
            SrcOrgID = org,
            SolutionCode = sln,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            SolutionName = model.SolutionName?.Trim(),
            LicenseTier = model.LicenseTier?.Trim(),
            SeatQuota = model.SeatQuota,
            ExpiredDTimeUTC = model.ExpiredDTimeUTC?.Trim()
        };
        db.OsInosOrgSolutions.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán Giải pháp '{sln}' cho '{org}'.", row);
    }
}
