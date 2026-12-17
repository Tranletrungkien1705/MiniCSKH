using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record SysUserResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUser? Data = null);
public record SysUserPage(List<SysUser> Items, int Total, int Page, int PageSize);

public record SysUserUpdateReq(
    string? UserName = null,
    string? NetworkID = null,
    string? PhoneNo = null,
    string? EMail = null,
    string? MST = null,
    string? OrganCode = null,
    string? DepartmentCode = null,
    string? Position = null,
    string? Avatar = null,
    string? UUID = null,
    string? CustomerCodeSys = null,
    string? CustomerCode = null,
    string? CustomerName = null,
    string? FlagSysAdmin = null,
    string? FlagDLAdmin = null,
    string? FlagNNTAdmin = null,
    string? FlagActive = null,
    string? FlagCreditFund = null,
    string? FlagBranch = null,
    string? ACLanguage = null,
    string? ACTimeZone = null,
    string? ACId = null,
    string? ACName = null,
    string? ACAvatar = null,
    string? ACEmail = null,
    string? ACPhone = null,
    string? AuthorizeDTimeStart = null,
    string? FlagBG = null,
    string? AgentId = null,
    string? ExtId = null,
    string? Alias = null);

public record SysGroupResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysGroup? Data = null);
public record SysGroupPage(List<SysGroup> Items, int Total, int Page, int PageSize);
public record SysGroupDetailView(
    SysGroup Group,
    List<SysUserInGroup> Members,
    SysAbilityViewEticket AbilityEticket,
    SysAbilityViewCustomer AbilityCustomer);

public record SysGroupUpdateReq(
    string? GroupName = null,
    string? GroupDesc = null,
    string? FlagActive = null,
    string? GroupType = null,
    string? DepartmentCode = null,
    string? ScopeLevel = null,
    int? PermissionCount = null);

public record GroupPermissionReq(
    bool? FlagViewUserAction = null,
    bool? FlagViewDepartment = null,
    bool? FlagViewCompany = null,
    bool? FlagViewAll = null,
    bool? FlagCtmViewOwner = null,
    bool? FlagCtmViewDepartment = null,
    bool? FlagCtmViewCompany = null,
    bool? FlagCtmViewAll = null);

public interface ISysUserGroupService
{
    // Sys_User
    Task<SysUserPage> SearchUsersAsync(string? userCode = null, string? userName = null, string? departmentCode = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<SysUser?> GetUserByCodeAsync(string userCode);
    Task<SysUserResult> CreateUserAsync(SysUser model, string currentUser);
    Task<SysUserResult> UpdateUserAsync(string userCode, SysUserUpdateReq req, string currentUser);
    Task<SysUserResult> DeleteUserAsync(string userCode);

    // Sys_Group & Permissions
    Task<SysGroupPage> SearchGroupsAsync(string? groupCode = null, string? groupName = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<SysGroupDetailView?> GetGroupDetailAsync(string groupCode);
    Task<SysGroupResult> CreateGroupAsync(SysGroup model, string currentUser);
    Task<SysGroupResult> UpdateGroupAsync(string groupCode, SysGroupUpdateReq req, string currentUser);
    Task<SysGroupResult> DeleteGroupAsync(string groupCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> SaveGroupPermissionsAsync(string groupCode, GroupPermissionReq req, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> AddUserToGroupAsync(string groupCode, string userCode, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveUserFromGroupAsync(string groupCode, string userCode, string currentUser);
}

/// <summary>
/// Tầng nghiệp vụ Quản lý Người dùng &amp; Phân quyền Nhóm người dùng — port 1:1
/// <c>Sys_User</c>, <c>Sys_Group</c>, <c>Sys_UserInGroup</c>, <c>Sys_AbilityViewEticket</c>, <c>Sys_AbilityViewCustomer</c>.
/// </summary>
public class SysUserGroupService(AppDbContext db) : ISysUserGroupService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    private static string NormalizeFlag(string? val, string fallback) =>
        val?.Trim() == SysUserGroupConst.FLAG_ACTIVE ? SysUserGroupConst.FLAG_ACTIVE
        : val?.Trim() == SysUserGroupConst.FLAG_INACTIVE ? SysUserGroupConst.FLAG_INACTIVE
        : fallback;

    // ════════════════════════════════════ Sys_User ════════════════════════════════════

    public async Task<SysUserPage> SearchUsersAsync(
        string? userCode = null, string? userName = null,
        string? departmentCode = null, string? flagActive = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.SysUsers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(userCode))
        {
            var code = userCode.Trim();
            query = query.Where(x => x.UserCode == code);
        }
        if (!string.IsNullOrWhiteSpace(userName))
        {
            var m = MauLike(userName);
            query = query.Where(x => EF.Functions.Like(x.UserName, m));
        }
        if (!string.IsNullOrWhiteSpace(departmentCode))
        {
            var dept = departmentCode.Trim();
            query = query.Where(x => x.DepartmentCode == dept);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var act = flagActive.Trim();
            query = query.Where(x => x.FlagActive == act);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new SysUserPage(items, total, page, pageSize);
    }

    public Task<SysUser?> GetUserByCodeAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode)) return Task.FromResult<SysUser?>(null);
        var code = userCode.Trim();
        return db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == code);
    }

    public async Task<SysUserResult> CreateUserAsync(SysUser model, string currentUser)
    {
        if (model == null)
            return new(false, 400, SysUserGroupErr.Sys_User_Create_InvalidInput, "Dữ liệu người dùng không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.UserCode))
            return new(false, 400, SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidUserCode, "Mã người dùng (UserCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.UserName))
            return new(false, 400, SysUserGroupErr.Sys_User_EditProfile_InvalidUserName, "Tên người dùng (UserName) không được để trống.");

        var code = model.UserCode.Trim();
        var name = model.UserName.Trim();
        if (code.Length > 100)
            return new(false, 400, SysUserGroupErr.Sys_User_Create_InvalidInput, "UserCode tối đa 100 ký tự.");
        if (name.Length > 250)
            return new(false, 400, SysUserGroupErr.Sys_User_EditProfile_InvalidUserName, "UserName tối đa 250 ký tự.");

        var email = string.IsNullOrWhiteSpace(model.EMail) ? code : model.EMail.Trim();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return new(false, 400, SysUserGroupErr.Sys_User_UpdUserPassword_InvalidEmail, "Email người dùng không hợp lệ.");

        string? deptCode = string.IsNullOrWhiteSpace(model.DepartmentCode) ? null : model.DepartmentCode.Trim();
        string? deptName = model.DepartmentName?.Trim();
        if (deptCode != null)
        {
            var dept = await db.MstDepartments.FirstOrDefaultAsync(d => d.DepartmentCode == deptCode);
            if (dept == null)
                return new(false, 400, SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidDepartmentCode, $"Phòng ban '{deptCode}' không tồn tại.");
            deptName = dept.DepartmentName;
        }

        if (await db.SysUsers.AnyAsync(x => x.UserCode == code))
            return new(false, 409, SysUserGroupErr.MstSv_Sys_User_CheckDB_UserExist, $"Người dùng '{code}' đã tồn tại.");

        var now = NowStr();
        var entity = new SysUser
        {
            UserCode = code,
            NetworkID = model.NetworkID?.Trim(),
            UserName = name,
            PhoneNo = model.PhoneNo?.Trim(),
            EMail = email,
            MST = model.MST?.Trim(),
            OrganCode = string.IsNullOrWhiteSpace(model.OrganCode) ? "ORG_DEFAULT" : model.OrganCode.Trim(),
            DepartmentCode = deptCode,
            DepartmentName = deptName,
            Position = model.Position?.Trim(),
            Avatar = model.Avatar?.Trim(),
            UUID = model.UUID?.Trim(),
            CustomerCodeSys = model.CustomerCodeSys?.Trim(),
            CustomerCode = model.CustomerCode?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            FlagSysAdmin = NormalizeFlag(model.FlagSysAdmin, SysUserGroupConst.FLAG_INACTIVE),
            FlagDLAdmin = NormalizeFlag(model.FlagDLAdmin, SysUserGroupConst.FLAG_INACTIVE),
            FlagNNTAdmin = NormalizeFlag(model.FlagNNTAdmin, SysUserGroupConst.FLAG_INACTIVE),
            FlagActive = NormalizeFlag(model.FlagActive, SysUserGroupConst.FLAG_ACTIVE),
            FlagCreditFund = NormalizeFlag(model.FlagCreditFund, SysUserGroupConst.FLAG_INACTIVE),
            FlagBranch = NormalizeFlag(model.FlagBranch, SysUserGroupConst.FLAG_INACTIVE),
            ACLanguage = string.IsNullOrWhiteSpace(model.ACLanguage) ? "vi" : model.ACLanguage.Trim(),
            ACTimeZone = string.IsNullOrWhiteSpace(model.ACTimeZone) ? "+07:00" : model.ACTimeZone.Trim(),
            ACId = model.ACId?.Trim(),
            ACName = model.ACName?.Trim(),
            ACAvatar = model.ACAvatar?.Trim(),
            ACEmail = model.ACEmail?.Trim(),
            ACPhone = model.ACPhone?.Trim(),
            AuthorizeDTimeStart = model.AuthorizeDTimeStart?.Trim(),
            FlagBG = model.FlagBG?.Trim(),
            AgentId = model.AgentId?.Trim(),
            ExtId = model.ExtId?.Trim(),
            Alias = model.Alias?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = currentUser
        };

        db.SysUsers.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo người dùng '{code}'.", entity);
    }

    public async Task<SysUserResult> UpdateUserAsync(string userCode, SysUserUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return new(false, 400, SysUserGroupErr.Sys_User_Update_InvalidInput, "Thiếu UserCode.");

        var code = userCode.Trim();
        var item = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null)
            return new(false, 404, SysUserGroupErr.Sys_User_CheckDB_UserCodeNotFound, $"Không tìm thấy người dùng '{code}'.");

        if (req.UserName != null)
        {
            var n = req.UserName.Trim();
            if (string.IsNullOrEmpty(n) || n.Length > 250)
                return new(false, 400, SysUserGroupErr.Sys_User_EditProfile_InvalidUserName, "UserName không hợp lệ.");
            item.UserName = n;
        }
        if (req.EMail != null)
        {
            var em = req.EMail.Trim();
            if (string.IsNullOrEmpty(em) || !em.Contains('@'))
                return new(false, 400, SysUserGroupErr.Sys_User_UpdUserPassword_InvalidEmail, "EMail không hợp lệ.");
            item.EMail = em;
        }
        if (req.DepartmentCode != null)
        {
            var dCode = req.DepartmentCode.Trim();
            if (string.IsNullOrEmpty(dCode))
            {
                item.DepartmentCode = null;
                item.DepartmentName = null;
            }
            else
            {
                var dept = await db.MstDepartments.FirstOrDefaultAsync(d => d.DepartmentCode == dCode);
                if (dept == null)
                    return new(false, 400, SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidDepartmentCode, $"Phòng ban '{dCode}' không tồn tại.");
                item.DepartmentCode = dCode;
                item.DepartmentName = dept.DepartmentName;
            }
        }
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.PhoneNo != null) item.PhoneNo = string.IsNullOrWhiteSpace(req.PhoneNo) ? null : req.PhoneNo.Trim();
        if (req.MST != null) item.MST = string.IsNullOrWhiteSpace(req.MST) ? null : req.MST.Trim();
        if (req.OrganCode != null) item.OrganCode = string.IsNullOrWhiteSpace(req.OrganCode) ? item.OrganCode : req.OrganCode.Trim();
        if (req.Position != null) item.Position = string.IsNullOrWhiteSpace(req.Position) ? null : req.Position.Trim();
        if (req.Avatar != null) item.Avatar = string.IsNullOrWhiteSpace(req.Avatar) ? null : req.Avatar.Trim();
        if (req.UUID != null) item.UUID = string.IsNullOrWhiteSpace(req.UUID) ? null : req.UUID.Trim();
        if (req.CustomerCodeSys != null) item.CustomerCodeSys = string.IsNullOrWhiteSpace(req.CustomerCodeSys) ? null : req.CustomerCodeSys.Trim();
        if (req.CustomerCode != null) item.CustomerCode = string.IsNullOrWhiteSpace(req.CustomerCode) ? null : req.CustomerCode.Trim();
        if (req.CustomerName != null) item.CustomerName = string.IsNullOrWhiteSpace(req.CustomerName) ? null : req.CustomerName.Trim();
        if (req.FlagSysAdmin != null) item.FlagSysAdmin = NormalizeFlag(req.FlagSysAdmin, item.FlagSysAdmin);
        if (req.FlagDLAdmin != null) item.FlagDLAdmin = NormalizeFlag(req.FlagDLAdmin, item.FlagDLAdmin);
        if (req.FlagNNTAdmin != null) item.FlagNNTAdmin = NormalizeFlag(req.FlagNNTAdmin, item.FlagNNTAdmin);
        if (req.FlagActive != null) item.FlagActive = NormalizeFlag(req.FlagActive, item.FlagActive);
        if (req.FlagCreditFund != null) item.FlagCreditFund = NormalizeFlag(req.FlagCreditFund, item.FlagCreditFund);
        if (req.FlagBranch != null) item.FlagBranch = NormalizeFlag(req.FlagBranch, item.FlagBranch);
        if (req.ACLanguage != null) item.ACLanguage = req.ACLanguage.Trim();
        if (req.ACTimeZone != null) item.ACTimeZone = req.ACTimeZone.Trim();
        if (req.ACId != null) item.ACId = string.IsNullOrWhiteSpace(req.ACId) ? null : req.ACId.Trim();
        if (req.ACName != null) item.ACName = string.IsNullOrWhiteSpace(req.ACName) ? null : req.ACName.Trim();
        if (req.ACAvatar != null) item.ACAvatar = string.IsNullOrWhiteSpace(req.ACAvatar) ? null : req.ACAvatar.Trim();
        if (req.ACEmail != null) item.ACEmail = string.IsNullOrWhiteSpace(req.ACEmail) ? null : req.ACEmail.Trim();
        if (req.ACPhone != null) item.ACPhone = string.IsNullOrWhiteSpace(req.ACPhone) ? null : req.ACPhone.Trim();
        if (req.AuthorizeDTimeStart != null) item.AuthorizeDTimeStart = string.IsNullOrWhiteSpace(req.AuthorizeDTimeStart) ? null : req.AuthorizeDTimeStart.Trim();
        if (req.FlagBG != null) item.FlagBG = string.IsNullOrWhiteSpace(req.FlagBG) ? null : req.FlagBG.Trim();
        if (req.AgentId != null) item.AgentId = string.IsNullOrWhiteSpace(req.AgentId) ? null : req.AgentId.Trim();
        if (req.ExtId != null) item.ExtId = string.IsNullOrWhiteSpace(req.ExtId) ? null : req.ExtId.Trim();
        if (req.Alias != null) item.Alias = string.IsNullOrWhiteSpace(req.Alias) ? null : req.Alias.Trim();

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật người dùng '{code}'.", item);
    }

    public async Task<SysUserResult> DeleteUserAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return new(false, 400, SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidUserCode, "Thiếu UserCode.");

        var code = userCode.Trim();
        var item = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null)
            return new(false, 404, SysUserGroupErr.Sys_User_CheckDB_UserCodeNotFound, $"Không tìm thấy người dùng '{code}'.");

        var inGroup = await db.SysUserInGroups.AnyAsync(x => x.UserCode == code);
        var inAutoAssign = await db.SysUserAutoAssignTickets.AnyAsync(x => x.UserCode == code);
        if (inGroup || inAutoAssign)
            return new(false, 409, SysUserGroupErr.Sys_User_Delete_UserCode_DtimeUsedExist,
                $"Người dùng '{code}' đang thuộc nhóm quyền hoặc cấu hình tự động phân bổ, không thể xóa.");

        db.SysUsers.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa người dùng '{code}'.");
    }

    // ════════════════════════════════════ Sys_Group ════════════════════════════════════

    public async Task<SysGroupPage> SearchGroupsAsync(
        string? groupCode = null, string? groupName = null, string? flagActive = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.SysGroups.AsQueryable();
        if (!string.IsNullOrWhiteSpace(groupCode))
        {
            var code = groupCode.Trim();
            query = query.Where(x => x.GroupCode == code);
        }
        if (!string.IsNullOrWhiteSpace(groupName))
        {
            var m = MauLike(groupName);
            query = query.Where(x => EF.Functions.Like(x.GroupName, m));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var act = flagActive.Trim();
            query = query.Where(x => x.FlagActive == act);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new SysGroupPage(items, total, page, pageSize);
    }

    public async Task<SysGroupDetailView?> GetGroupDetailAsync(string groupCode)
    {
        if (string.IsNullOrWhiteSpace(groupCode)) return null;
        var code = groupCode.Trim();
        var grp = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == code);
        if (grp == null) return null;

        var members = await db.SysUserInGroups.Where(x => x.GroupCode == code).OrderBy(x => x.UserCode).AsNoTracking().ToListAsync();
        var abEt = await db.SysAbilityViewEtickets.FirstOrDefaultAsync(x => x.GroupCode == code)
            ?? new SysAbilityViewEticket { GroupCode = code, FlagViewUserAction = true };
        var abCus = await db.SysAbilityViewCustomers.FirstOrDefaultAsync(x => x.GroupCode == code)
            ?? new SysAbilityViewCustomer { GroupCode = code, FlagCtmViewOwner = true };

        return new SysGroupDetailView(grp, members, abEt, abCus);
    }

    public async Task<SysGroupResult> CreateGroupAsync(SysGroup model, string currentUser)
    {
        if (model == null)
            return new(false, 400, SysUserGroupErr.Sys_Access_Save_InvalidInput, "Dữ liệu nhóm không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.GroupCode))
            return new(false, 400, SysUserGroupErr.Sys_GroupViewAbCategory_Save_InvalidGroupCode, "Mã nhóm (GroupCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.GroupName))
            return new(false, 400, SysUserGroupErr.Sys_Access_Save_InvalidInput, "Tên nhóm (GroupName) không được để trống.");

        var code = model.GroupCode.Trim();
        var name = model.GroupName.Trim();
        if (code.Length > 50)
            return new(false, 400, SysUserGroupErr.Sys_GroupViewAbCategory_Save_InvalidGroupCode, "GroupCode tối đa 50 ký tự.");
        if (name.Length > 250)
            return new(false, 400, SysUserGroupErr.Sys_Access_Save_InvalidInput, "GroupName tối đa 250 ký tự.");

        if (await db.SysGroups.AnyAsync(x => x.GroupCode == code))
            return new(false, 409, SysUserGroupErr.Sys_Group_Existed, $"Nhóm '{code}' đã tồn tại.");

        var now = NowStr();
        var entity = new SysGroup
        {
            GroupCode = code,
            NetworkID = model.NetworkID?.Trim(),
            GroupName = name,
            GroupDesc = model.GroupDesc?.Trim(),
            FlagActive = NormalizeFlag(model.FlagActive, SysUserGroupConst.FLAG_ACTIVE),
            QtyUser = 0,
            GroupType = model.GroupType?.Trim(),
            DepartmentCode = model.DepartmentCode?.Trim(),
            ScopeLevel = model.ScopeLevel?.Trim(),
            PermissionCount = model.PermissionCount > 0 ? model.PermissionCount : 12,
            LogLUDTimeUTC = now,
            LogLUBy = currentUser
        };

        db.SysGroups.Add(entity);
        db.SysAbilityViewEtickets.Add(new SysAbilityViewEticket { GroupCode = code, FlagViewUserAction = true, LogLUDTimeUTC = now, LogLUBy = currentUser });
        db.SysAbilityViewCustomers.Add(new SysAbilityViewCustomer { GroupCode = code, FlagCtmViewOwner = true, LogLUDTimeUTC = now, LogLUBy = currentUser });
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo nhóm '{code}'.", entity);
    }

    public async Task<SysGroupResult> UpdateGroupAsync(string groupCode, SysGroupUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return new(false, 400, SysUserGroupErr.Sys_GroupViewAbCategory_Save_InvalidGroupCode, "Thiếu GroupCode.");

        var code = groupCode.Trim();
        var item = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == code);
        if (item == null)
            return new(false, 404, SysUserGroupErr.Sys_Group_NotFound, $"Không tìm thấy nhóm '{code}'.");

        if (req.GroupName != null)
        {
            var n = req.GroupName.Trim();
            if (string.IsNullOrEmpty(n) || n.Length > 250)
                return new(false, 400, SysUserGroupErr.Sys_Access_Save_InvalidInput, "GroupName không hợp lệ.");
            item.GroupName = n;
        }
        if (req.GroupDesc != null) item.GroupDesc = string.IsNullOrWhiteSpace(req.GroupDesc) ? null : req.GroupDesc.Trim();
        if (req.FlagActive != null) item.FlagActive = NormalizeFlag(req.FlagActive, item.FlagActive);
        if (req.GroupType != null) item.GroupType = req.GroupType.Trim();
        if (req.DepartmentCode != null) item.DepartmentCode = req.DepartmentCode.Trim();
        if (req.ScopeLevel != null) item.ScopeLevel = req.ScopeLevel.Trim();
        if (req.PermissionCount.HasValue) item.PermissionCount = req.PermissionCount.Value;

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật nhóm '{code}'.", item);
    }

    public async Task<SysGroupResult> DeleteGroupAsync(string groupCode)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return new(false, 400, SysUserGroupErr.Sys_GroupViewAbCategory_Save_InvalidGroupCode, "Thiếu GroupCode.");

        var code = groupCode.Trim();
        var item = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == code);
        if (item == null)
            return new(false, 404, SysUserGroupErr.Sys_Group_NotFound, $"Không tìm thấy nhóm '{code}'.");

        if (await db.SysUserInGroups.AnyAsync(x => x.GroupCode == code))
            return new(false, 409, SysUserGroupErr.Sys_Group_HasMembers, $"Nhóm '{code}' còn thành viên trực thuộc, không thể xóa.");

        var abEt = await db.SysAbilityViewEtickets.Where(x => x.GroupCode == code).ToListAsync();
        var abCus = await db.SysAbilityViewCustomers.Where(x => x.GroupCode == code).ToListAsync();
        if (abEt.Count > 0) db.SysAbilityViewEtickets.RemoveRange(abEt);
        if (abCus.Count > 0) db.SysAbilityViewCustomers.RemoveRange(abCus);
        db.SysGroups.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa nhóm '{code}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> SaveGroupPermissionsAsync(
        string groupCode, GroupPermissionReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return (false, 400, SysUserGroupErr.Sys_AbilityViewEticket_Save_InvalidGroupCode, "Thiếu GroupCode.");

        var code = groupCode.Trim();
        if (!await db.SysGroups.AnyAsync(x => x.GroupCode == code))
            return (false, 404, SysUserGroupErr.Sys_Group_NotFound, $"Không tìm thấy nhóm '{code}'.");

        var now = NowStr();
        var et = await db.SysAbilityViewEtickets.FirstOrDefaultAsync(x => x.GroupCode == code);
        if (et == null)
        {
            et = new SysAbilityViewEticket { GroupCode = code };
            db.SysAbilityViewEtickets.Add(et);
        }
        if (req.FlagViewUserAction.HasValue) et.FlagViewUserAction = req.FlagViewUserAction.Value;
        if (req.FlagViewDepartment.HasValue) et.FlagViewDepartment = req.FlagViewDepartment.Value;
        if (req.FlagViewCompany.HasValue) et.FlagViewCompany = req.FlagViewCompany.Value;
        if (req.FlagViewAll.HasValue) et.FlagViewAll = req.FlagViewAll.Value;
        et.LogLUDTimeUTC = now;
        et.LogLUBy = currentUser;

        var cus = await db.SysAbilityViewCustomers.FirstOrDefaultAsync(x => x.GroupCode == code);
        if (cus == null)
        {
            cus = new SysAbilityViewCustomer { GroupCode = code };
            db.SysAbilityViewCustomers.Add(cus);
        }
        if (req.FlagCtmViewOwner.HasValue) cus.FlagCtmViewOwner = req.FlagCtmViewOwner.Value;
        if (req.FlagCtmViewDepartment.HasValue) cus.FlagCtmViewDepartment = req.FlagCtmViewDepartment.Value;
        if (req.FlagCtmViewCompany.HasValue) cus.FlagCtmViewCompany = req.FlagCtmViewCompany.Value;
        if (req.FlagCtmViewAll.HasValue) cus.FlagCtmViewAll = req.FlagCtmViewAll.Value;
        cus.LogLUDTimeUTC = now;
        cus.LogLUBy = currentUser;

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu phân quyền cho nhóm '{code}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> AddUserToGroupAsync(
        string groupCode, string userCode, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return (false, 400, SysUserGroupErr.Sys_GroupViewAbCategory_Save_InvalidGroupCode, "Thiếu GroupCode.");
        if (string.IsNullOrWhiteSpace(userCode))
            return (false, 400, SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidUserCode, "Thiếu UserCode.");

        var gCode = groupCode.Trim();
        var uCode = userCode.Trim();
        var grp = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == gCode);
        if (grp == null)
            return (false, 404, SysUserGroupErr.Sys_Group_NotFound, $"Không tìm thấy nhóm '{gCode}'.");
        var usr = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == uCode);
        if (usr == null)
            return (false, 404, SysUserGroupErr.Sys_User_CheckDB_UserCodeNotFound, $"Không tìm thấy người dùng '{uCode}'.");

        var exists = await db.SysUserInGroups.AnyAsync(x => x.GroupCode == gCode && x.UserCode == uCode);
        if (!exists)
        {
            db.SysUserInGroups.Add(new SysUserInGroup
            {
                GroupCode = gCode,
                UserCode = uCode,
                LogLUDTimeUTC = NowStr(),
                LogLUBy = currentUser
            });
            await db.SaveChangesAsync();
            grp.QtyUser = await db.SysUserInGroups.CountAsync(x => x.GroupCode == gCode);
            var groups = await db.SysUserInGroups.Where(x => x.UserCode == uCode).OrderBy(x => x.GroupCode).Select(x => x.GroupCode).ToListAsync();
            usr.GroupName = groups.Count == 0 ? null : string.Join(", ", groups);
            await db.SaveChangesAsync();
        }
        return (true, 200, null, $"Đã gán '{uCode}' vào nhóm '{gCode}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveUserFromGroupAsync(
        string groupCode, string userCode, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return (false, 400, SysUserGroupErr.Sys_GroupViewAbCategory_Save_InvalidGroupCode, "Thiếu GroupCode.");
        if (string.IsNullOrWhiteSpace(userCode))
            return (false, 400, SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidUserCode, "Thiếu UserCode.");

        var gCode = groupCode.Trim();
        var uCode = userCode.Trim();
        var link = await db.SysUserInGroups.FirstOrDefaultAsync(x => x.GroupCode == gCode && x.UserCode == uCode);
        if (link == null)
            return (false, 404, SysUserGroupErr.Sys_User_CheckDB_UserCodeNotFound, $"'{uCode}' không nằm trong nhóm '{gCode}'.");

        db.SysUserInGroups.Remove(link);
        await db.SaveChangesAsync();

        var grp = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == gCode);
        if (grp != null)
        {
            grp.QtyUser = await db.SysUserInGroups.CountAsync(x => x.GroupCode == gCode);
            grp.LogLUDTimeUTC = NowStr();
            grp.LogLUBy = currentUser;
        }
        var usr = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == uCode);
        if (usr != null)
        {
            var groups = await db.SysUserInGroups.Where(x => x.UserCode == uCode).OrderBy(x => x.GroupCode).Select(x => x.GroupCode).ToListAsync();
            usr.GroupName = groups.Count == 0 ? null : string.Join(", ", groups);
            usr.LogLUDTimeUTC = NowStr();
            usr.LogLUBy = currentUser;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gỡ '{uCode}' khỏi nhóm '{gCode}'.");
    }
}
