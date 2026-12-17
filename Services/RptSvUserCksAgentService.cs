using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record RptSvSysUserCreateReq(string UserCode, string UserName, string? NetworkID = null, string? DLCode = null, string? UserPassword = null, string? UserPasswordNew = null, string? PhoneNo = null, string? UserID = null, string? FlagSysAdmin = null, string? FlagActive = null);
public record RptSvSysUserUpdateReq(string? UserName = null, string? NetworkID = null, string? DLCode = null, string? UserPassword = null, string? UserPasswordNew = null, string? PhoneNo = null, string? UserID = null, string? FlagSysAdmin = null, string? FlagActive = null);
public record MstAgentUpdateReq(string? NetworkID = null, string? ProvinceCode = null, string? DistrictCode = null, string? AgentName = null, string? AgentAddress = null, string? FlagActive = null);
public record MstCustomerNntTypeUpdateReq(string? NetworkID = null, string? CustomerNNTTypeName = null, string? Remark = null, string? FlagActive = null, string? TaxGroupCode = null, bool? InvoiceRequired = null, int? DefaultPaymentTermDays = null, decimal? CreditLimitVnd = null);

public interface IRptSvUserCksAgentService
{
    Task<(List<RptSvSysUser> Items, int Total, int Page, int PageSize)> SearchRptSvUsersAsync(string? keyword = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysUser? Data)> CreateRptSvUserAsync(RptSvSysUserCreateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysUser? Data)> UpdateRptSvUserAsync(string userCode, RptSvSysUserUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptSvUserAsync(string userCode);

    Task<List<RptSvSysAccess>> ListRptSvAccessesAsync(string? groupCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysAccess? Data)> SaveRptSvAccessAsync(RptSvSysAccess model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptSvAccessAsync(int id);

    Task<List<SysUserCks>> ListUserCksAsync(string? userCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUserCks? Data)> CreateUserCksAsync(SysUserCks model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserCksAsync(int id);

    Task<List<MstAgent>> ListAgentsAsync(string? agentCode = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAgent? Data)> CreateAgentAsync(MstAgent model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAgent? Data)> UpdateAgentAsync(string agentCode, MstAgentUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAgentAsync(string agentCode);

    Task<List<MstCustomerNntType>> ListCustomerNntTypesAsync(string? typeCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNntType? Data)> CreateCustomerNntTypeAsync(MstCustomerNntType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNntType? Data)> UpdateCustomerNntTypeAsync(string typeCode, MstCustomerNntTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomerNntTypeAsync(string typeCode);
}

public class RptSvUserCksAgentService(AppDbContext db) : IRptSvUserCksAgentService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<(List<RptSvSysUser> Items, int Total, int Page, int PageSize)> SearchRptSvUsersAsync(string? keyword = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.RptSvSysUsers.AsNoTracking();
        if (flagActive is "0" or "1") q = q.Where(x => x.FlagActive == flagActive);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.UserCode, pat, "\\") || EF.Functions.Like(x.UserName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UserCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysUser? Data)> CreateRptSvUserAsync(RptSvSysUserCreateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.UserCode) || string.IsNullOrWhiteSpace(req.UserName))
            return (false, 400, RptSvUserCksAgentErr.Sys_User_Create_InvalidInput, "UserCode và UserName bắt buộc.", null);
        var code = req.UserCode.Trim();
        if (await db.RptSvSysUsers.AnyAsync(x => x.UserCode == code))
            return (false, 409, RptSvUserCksAgentErr.Sys_User_Create_InvalidInput, $"RptSvSysUser '{code}' đã tồn tại.", null);

        var row = new RptSvSysUser
        {
            UserCode = code,
            NetworkID = req.NetworkID?.Trim(),
            DLCode = req.DLCode?.Trim(),
            UserName = req.UserName.Trim(),
            UserPassword = req.UserPassword,
            UserPasswordNew = req.UserPasswordNew,
            PhoneNo = req.PhoneNo?.Trim(),
            UserID = req.UserID?.Trim(),
            FlagSysAdmin = req.FlagSysAdmin is "0" or "1" ? req.FlagSysAdmin : "0",
            FlagActive = req.FlagActive is "0" or "1" ? req.FlagActive : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.RptSvSysUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo RptSv_Sys_User '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysUser? Data)> UpdateRptSvUserAsync(string userCode, RptSvSysUserUpdateReq req, string user)
    {
        var code = userCode?.Trim() ?? "";
        var item = await db.RptSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Sys_User_Update_InvalidInput, $"Không tìm thấy RptSvSysUser '{code}'.", null);
        if (req.UserName != null) item.UserName = req.UserName.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.DLCode != null) item.DLCode = req.DLCode.Trim();
        if (req.UserPassword != null) item.UserPassword = req.UserPassword;
        if (req.UserPasswordNew != null) item.UserPasswordNew = req.UserPasswordNew;
        if (req.PhoneNo != null) item.PhoneNo = req.PhoneNo.Trim();
        if (req.UserID != null) item.UserID = req.UserID.Trim();
        if (req.FlagSysAdmin is "0" or "1") item.FlagSysAdmin = req.FlagSysAdmin;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật RptSv_Sys_User '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptSvUserAsync(string userCode)
    {
        var code = userCode?.Trim() ?? "";
        var item = await db.RptSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Sys_User_Update_InvalidInput, $"Không tìm thấy RptSvSysUser '{code}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var cks = await db.SysUserCkses.Where(x => x.UserCode == code).ToListAsync();
            if (cks.Count > 0) db.SysUserCkses.RemoveRange(cks);
            db.RptSvSysUsers.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa RptSv_Sys_User '{code}'.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<List<RptSvSysAccess>> ListRptSvAccessesAsync(string? groupCode = null)
    {
        var q = db.RptSvSysAccesses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(groupCode)) { var g = groupCode.Trim(); q = q.Where(x => x.GroupCode == g); }
        return await q.OrderBy(x => x.GroupCode).ThenBy(x => x.ObjectCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysAccess? Data)> SaveRptSvAccessAsync(RptSvSysAccess model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.GroupCode) || string.IsNullOrWhiteSpace(model.ObjectCode))
            return (false, 400, RptSvUserCksAgentErr.Sys_Access_Save_InvalidInput, "GroupCode và ObjectCode bắt buộc.", null);
        var g = model.GroupCode.Trim();
        var o = model.ObjectCode.Trim();
        var existing = await db.RptSvSysAccesses.FirstOrDefaultAsync(x => x.GroupCode == g && x.ObjectCode == o);
        if (existing != null) return (true, 200, null, $"Đã tồn tại RptSv_Sys_Access '{g}/{o}'.", existing);
        model.Id = 0;
        model.GroupCode = g;
        model.ObjectCode = o;
        db.RptSvSysAccesses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu RptSv_Sys_Access '{g}/{o}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptSvAccessAsync(int id)
    {
        var item = await db.RptSvSysAccesses.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Sys_Access_Save_InvalidInput, $"Không tìm thấy RptSv_Sys_Access #{id}.");
        db.RptSvSysAccesses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa RptSv_Sys_Access #{id}.");
    }

    public async Task<List<SysUserCks>> ListUserCksAsync(string? userCode = null)
    {
        var q = db.SysUserCkses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        return await q.OrderBy(x => x.UserCode).ThenBy(x => x.CANumber).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUserCks? Data)> CreateUserCksAsync(SysUserCks model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserCode) || string.IsNullOrWhiteSpace(model.CANumber))
            return (false, 400, RptSvUserCksAgentErr.Sys_User_Create_InvalidInput, "UserCode và CANumber bắt buộc.", null);
        model.Id = 0;
        model.UserCode = model.UserCode.Trim();
        model.CANumber = model.CANumber.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.SysUserCkses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm CKS '{model.CANumber}' cho '{model.UserCode}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserCksAsync(int id)
    {
        var item = await db.SysUserCkses.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Sys_User_Update_InvalidInput, $"Không tìm thấy Sys_UserCKS #{id}.");
        db.SysUserCkses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Sys_UserCKS #{id}.");
    }

    public async Task<List<MstAgent>> ListAgentsAsync(string? agentCode = null, string? keyword = null)
    {
        var q = db.MstAgents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(agentCode)) { var a = agentCode.Trim(); q = q.Where(x => x.AgentCode == a); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.AgentCode, pat, "\\") || EF.Functions.Like(x.AgentName, pat, "\\"));
        }
        return await q.OrderBy(x => x.AgentCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAgent? Data)> CreateAgentAsync(MstAgent model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.AgentCode) || string.IsNullOrWhiteSpace(model.AgentName))
            return (false, 400, RptSvUserCksAgentErr.Mst_Agent_CheckDB_AgentNotFound, "AgentCode và AgentName bắt buộc.", null);
        var code = model.AgentCode.Trim();
        if (await db.MstAgents.AnyAsync(x => x.AgentCode == code))
            return (false, 409, RptSvUserCksAgentErr.Mst_Agent_CheckDB_AgentExist, $"AgentCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.AgentCode = code;
        model.AgentName = model.AgentName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.MstAgents.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_Agent '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAgent? Data)> UpdateAgentAsync(string agentCode, MstAgentUpdateReq req)
    {
        var code = agentCode?.Trim() ?? "";
        var item = await db.MstAgents.FirstOrDefaultAsync(x => x.AgentCode == code);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Mst_Agent_CheckDB_AgentNotFound, $"Không tìm thấy AgentCode '{code}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ProvinceCode != null) item.ProvinceCode = req.ProvinceCode.Trim();
        if (req.DistrictCode != null) item.DistrictCode = req.DistrictCode.Trim();
        if (req.AgentName != null) item.AgentName = req.AgentName.Trim();
        if (req.AgentAddress != null) item.AgentAddress = req.AgentAddress.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_Agent '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAgentAsync(string agentCode)
    {
        var code = agentCode?.Trim() ?? "";
        var item = await db.MstAgents.FirstOrDefaultAsync(x => x.AgentCode == code);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Mst_Agent_CheckDB_AgentNotFound, $"Không tìm thấy AgentCode '{code}'.");
        db.MstAgents.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_Agent '{code}'.");
    }

    public async Task<List<MstCustomerNntType>> ListCustomerNntTypesAsync(string? typeCode = null)
    {
        var q = db.MstCustomerNntTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(typeCode)) { var t = typeCode.Trim(); q = q.Where(x => x.CustomerNNTType == t); }
        return await q.OrderBy(x => x.CustomerNNTType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNntType? Data)> CreateCustomerNntTypeAsync(MstCustomerNntType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerNNTType) || string.IsNullOrWhiteSpace(model.CustomerNNTTypeName))
            return (false, 400, RptSvUserCksAgentErr.Mst_CustomerNNT_Create_InvalidCustomerNNTType, "CustomerNNTType và CustomerNNTTypeName bắt buộc.", null);
        var code = model.CustomerNNTType.Trim();
        if (await db.MstCustomerNntTypes.AnyAsync(x => x.CustomerNNTType == code))
            return (false, 409, RptSvUserCksAgentErr.Mst_CustomerNNT_Create_InvalidCustomerNNTType, $"CustomerNNTType '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.CustomerNNTType = code;
        model.CustomerNNTTypeName = model.CustomerNNTTypeName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstCustomerNntTypes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_CustomerNNTType '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNntType? Data)> UpdateCustomerNntTypeAsync(string typeCode, MstCustomerNntTypeUpdateReq req, string user)
    {
        var code = typeCode?.Trim() ?? "";
        var item = await db.MstCustomerNntTypes.FirstOrDefaultAsync(x => x.CustomerNNTType == code);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Mst_CustomerNNT_Update_InvalidCustomerNNTType, $"Không tìm thấy CustomerNNTType '{code}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.CustomerNNTTypeName != null) item.CustomerNNTTypeName = req.CustomerNNTTypeName.Trim();
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.TaxGroupCode != null) item.TaxGroupCode = req.TaxGroupCode.Trim();
        if (req.InvoiceRequired.HasValue) item.InvoiceRequired = req.InvoiceRequired.Value;
        if (req.DefaultPaymentTermDays.HasValue) item.DefaultPaymentTermDays = req.DefaultPaymentTermDays.Value;
        if (req.CreditLimitVnd.HasValue) item.CreditLimitVnd = req.CreditLimitVnd.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_CustomerNNTType '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomerNntTypeAsync(string typeCode)
    {
        var code = typeCode?.Trim() ?? "";
        var item = await db.MstCustomerNntTypes.FirstOrDefaultAsync(x => x.CustomerNNTType == code);
        if (item == null) return (false, 404, RptSvUserCksAgentErr.Mst_CustomerNNT_Update_InvalidCustomerNNTType, $"Không tìm thấy CustomerNNTType '{code}'.");
        db.MstCustomerNntTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_CustomerNNTType '{code}'.");
    }
}
