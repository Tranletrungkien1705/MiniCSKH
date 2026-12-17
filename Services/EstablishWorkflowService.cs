using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EstablishAllocateResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstEstablishAllocateETicket? Data = null);
public record EstablishAllocatePage(List<MstEstablishAllocateETicket> Items, int Total, int Page, int PageSize);

public record EstablishAllocateUpdateReq(
    string? DepartmentCode = null,
    bool? FlagAllocateEven = null,
    bool? FlagAssignAgent = null,
    bool? FlagAllMissedCall = null,
    bool? FlagActive = null,
    string? AgentCode = null,
    string? Remark = null);

public record EstablishRemindResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstEstablishRemindETicket? Data = null);
public record EstablishRemindPage(List<MstEstablishRemindETicket> Items, int Total, int Page, int PageSize);

public record EstablishRemindUpdateReq(
    bool? FlagNotifySystem = null,
    bool? FlagNotifyEmail = null,
    bool? FlagNotifySMS = null,
    bool? FlagNotifyZalo = null,
    string? SubFormCodeEmail = null,
    string? SubFormCodeSMS = null,
    string? SubFormCodeZalo = null,
    bool? FlagActive = null,
    string? Remark = null);

public interface IEstablishWorkflowService
{
    // Mst_EstablishAllocateETicket & Sys_UserAutoAssignTicket
    Task<EstablishAllocatePage> SearchAllocateAsync(string? allocateEtCode = null, string? departmentCode = null, bool? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstEstablishAllocateETicket?> GetAllocateByCodeAsync(string code);
    Task<EstablishAllocateResult> CreateAllocateAsync(MstEstablishAllocateETicket model, string currentUser);
    Task<EstablishAllocateResult> UpdateAllocateAsync(string code, EstablishAllocateUpdateReq req, string currentUser);
    Task<EstablishAllocateResult> DeleteAllocateAsync(string code);

    Task<List<SysUserAutoAssignTicket>> ListAutoAssignUsersAsync(string? departmentCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUserAutoAssignTicket? Data)> AddAutoAssignUserAsync(string departmentCode, string userCode, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveAutoAssignUserAsync(int id);

    // Mst_EstablishRemindETicket & Mst_EstablishReceiveNotifyETicket
    Task<EstablishRemindPage> SearchRemindAsync(string? establishId = null, string? remark = null, bool? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstEstablishRemindETicket?> GetRemindByIdAsync(string establishId);
    Task<EstablishRemindResult> CreateRemindAsync(MstEstablishRemindETicket model, string currentUser);
    Task<EstablishRemindResult> UpdateRemindAsync(string establishId, EstablishRemindUpdateReq req, string currentUser);
    Task<EstablishRemindResult> DeleteRemindAsync(string establishId);

    Task<List<MstEstablishReceiveNotifyETicket>> ListReceiveNotifyAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstEstablishReceiveNotifyETicket? Data)> AddReceiveNotifyAsync(string agentCode, string? remark, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveReceiveNotifyAsync(int id);
}

/// <summary>
/// Tầng nghiệp vụ Workflow Phân bổ &amp; Thiết lập Nhắc việc eTicket — port 1:1
/// <c>Mst_EstablishAllocateETicket</c>, <c>Sys_UserAutoAssignTicket</c>,
/// <c>Mst_EstablishRemindETicket</c>, <c>Mst_EstablishReceiveNotifyETicket</c>.
/// </summary>
public class EstablishWorkflowService(AppDbContext db) : IEstablishWorkflowService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    private async Task<bool> AgentExistsAsync(string code) =>
        await db.SysUsers.AnyAsync(u => u.UserCode == code || u.EMail == code)
        || await db.Agents.AnyAsync(a => a.Email == code || a.Name == code);

    // ════════════════════════════════════ Mst_EstablishAllocateETicket ════════════════════════════════════

    public async Task<EstablishAllocatePage> SearchAllocateAsync(
        string? allocateEtCode = null, string? departmentCode = null, bool? flagActive = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.MstEstablishAllocateETickets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(allocateEtCode))
        {
            var c = allocateEtCode.Trim();
            query = query.Where(x => x.AllocateETCode == c);
        }
        if (!string.IsNullOrWhiteSpace(departmentCode))
        {
            var d = departmentCode.Trim();
            query = query.Where(x => x.DepartmentCode == d);
        }
        if (flagActive.HasValue)
            query = query.Where(x => x.FlagActive == flagActive.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new EstablishAllocatePage(items, total, page, pageSize);
    }

    public Task<MstEstablishAllocateETicket?> GetAllocateByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Task.FromResult<MstEstablishAllocateETicket?>(null);
        var c = code.Trim();
        return db.MstEstablishAllocateETickets.FirstOrDefaultAsync(x => x.AllocateETCode == c);
    }

    public async Task<EstablishAllocateResult> CreateAllocateAsync(MstEstablishAllocateETicket model, string currentUser)
    {
        if (model == null)
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidInput, "Dữ liệu quy trình phân bổ không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.AllocateETCode))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAllocateETCode, "Mã quy trình phân bổ (AllocateETCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.DepartmentCode))
            return new(false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode, "Phòng ban áp dụng (DepartmentCode) không được để trống.");

        var code = model.AllocateETCode.Trim();
        var dept = model.DepartmentCode.Trim();
        if (code.Length > 50)
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAllocateETCode, "AllocateETCode tối đa 50 ký tự.");

        if (!await db.MstDepartments.AnyAsync(d => d.DepartmentCode == dept))
            return new(false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode, $"Phòng ban '{dept}' không tồn tại.");

        var agentCode = string.IsNullOrWhiteSpace(model.AgentCode) ? null : model.AgentCode.Trim();
        if (model.FlagAssignAgent && string.IsNullOrWhiteSpace(agentCode))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAgentCode, "Khi bật FlagAssignAgent bắt buộc chỉ định AgentCode.");
        if (agentCode != null && !await AgentExistsAsync(agentCode))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAgentCode, $"Agent '{agentCode}' không tồn tại.");

        if (await db.MstEstablishAllocateETickets.AnyAsync(x => x.AllocateETCode == code))
            return new(false, 409, EstablishErr.Mst_EstablishAllocateETicket_CheckDB_OrgIDExist, $"Mã quy trình phân bổ '{code}' đã tồn tại.");

        var now = NowStr();
        var entity = new MstEstablishAllocateETicket
        {
            AllocateETCode = code,
            NetworkID = model.NetworkID?.Trim(),
            DepartmentCode = dept,
            FlagAllocateEven = model.FlagAllocateEven,
            FlagAssignAgent = model.FlagAssignAgent,
            FlagAllMissedCall = model.FlagAllMissedCall,
            FlagActive = model.FlagActive,
            AgentCode = agentCode,
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = currentUser
        };

        db.MstEstablishAllocateETickets.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo quy trình phân bổ '{code}'.", entity);
    }

    public async Task<EstablishAllocateResult> UpdateAllocateAsync(string code, EstablishAllocateUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAllocateETCode, "Thiếu AllocateETCode.");

        var c = code.Trim();
        var item = await db.MstEstablishAllocateETickets.FirstOrDefaultAsync(x => x.AllocateETCode == c);
        if (item == null)
            return new(false, 404, EstablishErr.Mst_EstablishAllocateETicket_CheckDB_OrgIDNotFound, $"Không tìm thấy quy trình phân bổ '{c}'.");

        if (req.DepartmentCode != null)
        {
            var dept = req.DepartmentCode.Trim();
            if (string.IsNullOrEmpty(dept) || !await db.MstDepartments.AnyAsync(d => d.DepartmentCode == dept))
                return new(false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode, $"Phòng ban '{dept}' không tồn tại.");
            item.DepartmentCode = dept;
        }

        var nextAssignAgent = req.FlagAssignAgent ?? item.FlagAssignAgent;
        var nextAgent = req.AgentCode != null ? (string.IsNullOrWhiteSpace(req.AgentCode) ? null : req.AgentCode.Trim()) : item.AgentCode;
        if (nextAssignAgent && string.IsNullOrWhiteSpace(nextAgent))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAgentCode, "Khi bật FlagAssignAgent bắt buộc chỉ định AgentCode.");
        if (nextAgent != null && !await AgentExistsAsync(nextAgent))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAgentCode, $"Agent '{nextAgent}' không tồn tại.");

        item.FlagAssignAgent = nextAssignAgent;
        item.AgentCode = nextAgent;
        if (req.FlagAllocateEven.HasValue) item.FlagAllocateEven = req.FlagAllocateEven.Value;
        if (req.FlagAllMissedCall.HasValue) item.FlagAllMissedCall = req.FlagAllMissedCall.Value;
        if (req.FlagActive.HasValue) item.FlagActive = req.FlagActive.Value;
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật quy trình phân bổ '{c}'.", item);
    }

    public async Task<EstablishAllocateResult> DeleteAllocateAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAllocateETCode, "Thiếu AllocateETCode.");

        var c = code.Trim();
        var item = await db.MstEstablishAllocateETickets.FirstOrDefaultAsync(x => x.AllocateETCode == c);
        if (item == null)
            return new(false, 404, EstablishErr.Mst_EstablishAllocateETicket_CheckDB_OrgIDNotFound, $"Không tìm thấy quy trình phân bổ '{c}'.");

        db.MstEstablishAllocateETickets.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa quy trình phân bổ '{c}'.");
    }

    public async Task<List<SysUserAutoAssignTicket>> ListAutoAssignUsersAsync(string? departmentCode = null)
    {
        var q = db.SysUserAutoAssignTickets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(departmentCode))
        {
            var d = departmentCode.Trim();
            q = q.Where(x => x.DepartmentCode == d);
        }
        return await q.OrderBy(x => x.DepartmentCode).ThenBy(x => x.UserCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SysUserAutoAssignTicket? Data)> AddAutoAssignUserAsync(
        string departmentCode, string userCode, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(departmentCode))
            return (false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode, "Thiếu DepartmentCode.", null);
        if (string.IsNullOrWhiteSpace(userCode))
            return (false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidUserCode, "Thiếu UserCode.", null);

        var d = departmentCode.Trim();
        var u = userCode.Trim();
        if (!await db.MstDepartments.AnyAsync(x => x.DepartmentCode == d))
            return (false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode, $"Phòng ban '{d}' không tồn tại.", null);

        var sysUser = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == u || x.EMail == u);
        var ag = sysUser == null ? await db.Agents.FirstOrDefaultAsync(a => a.Email == u) : null;
        if (sysUser == null && ag == null)
            return (false, 400, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidUserCode, $"Người dùng '{u}' không tồn tại.", null);

        var existing = await db.SysUserAutoAssignTickets.FirstOrDefaultAsync(x => x.DepartmentCode == d && x.UserCode == u);
        if (existing != null)
            return (true, 200, null, $"'{u}' đã có trong danh sách auto-assign phòng '{d}'.", existing);

        var row = new SysUserAutoAssignTicket
        {
            DepartmentCode = d,
            UserCode = u,
            su_UserName = sysUser?.UserName ?? ag?.Name ?? u,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.SysUserAutoAssignTickets.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm '{u}' vào auto-assign phòng '{d}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveAutoAssignUserAsync(int id)
    {
        var row = await db.SysUserAutoAssignTickets.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return (false, 404, EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidUserCode, $"Không tìm thấy bản ghi auto-assign #{id}.");
        db.SysUserAutoAssignTickets.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gỡ '{row.UserCode}' khỏi auto-assign.");
    }

    // ════════════════════════════════════ Mst_EstablishRemindETicket ════════════════════════════════════

    public async Task<EstablishRemindPage> SearchRemindAsync(
        string? establishId = null, string? remark = null, bool? flagActive = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.MstEstablishRemindETickets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(establishId))
        {
            var id = establishId.Trim();
            query = query.Where(x => x.EstablishID == id);
        }
        if (!string.IsNullOrWhiteSpace(remark))
        {
            var m = MauLike(remark);
            query = query.Where(x => EF.Functions.Like(x.Remark ?? "", m));
        }
        if (flagActive.HasValue)
            query = query.Where(x => x.FlagActive == flagActive.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new EstablishRemindPage(items, total, page, pageSize);
    }

    public Task<MstEstablishRemindETicket?> GetRemindByIdAsync(string establishId)
    {
        if (string.IsNullOrWhiteSpace(establishId)) return Task.FromResult<MstEstablishRemindETicket?>(null);
        var id = establishId.Trim();
        return db.MstEstablishRemindETickets.FirstOrDefaultAsync(x => x.EstablishID == id);
    }

    public async Task<EstablishRemindResult> CreateRemindAsync(MstEstablishRemindETicket model, string currentUser)
    {
        if (model == null)
            return new(false, 400, EstablishErr.Mst_EstablishRemindETicket_Create_InvalidInput, "Dữ liệu thiết lập nhắc việc không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.EstablishID))
            return new(false, 400, EstablishErr.Mst_EstablishRemindETicket_Create_InvalidEstablishID, "Mã thiết lập (EstablishID) không được để trống.");

        var id = model.EstablishID.Trim();
        if (id.Length > 50)
            return new(false, 400, EstablishErr.Mst_EstablishRemindETicket_Create_InvalidEstablishID, "EstablishID tối đa 50 ký tự.");

        if (await db.MstEstablishRemindETickets.AnyAsync(x => x.EstablishID == id))
            return new(false, 409, EstablishErr.Mst_EstablishRemindETicket_CheckDB_EstablishIDExist, $"Mã thiết lập '{id}' đã tồn tại.");

        var entity = new MstEstablishRemindETicket
        {
            EstablishID = id,
            NetworkID = model.NetworkID?.Trim(),
            FlagNotifySystem = model.FlagNotifySystem,
            FlagNotifyEmail = model.FlagNotifyEmail,
            FlagNotifySMS = model.FlagNotifySMS,
            FlagNotifyZalo = model.FlagNotifyZalo,
            SubFormCodeEmail = string.IsNullOrWhiteSpace(model.SubFormCodeEmail) ? null : model.SubFormCodeEmail.Trim(),
            SubFormCodeSMS = string.IsNullOrWhiteSpace(model.SubFormCodeSMS) ? null : model.SubFormCodeSMS.Trim(),
            SubFormCodeZalo = string.IsNullOrWhiteSpace(model.SubFormCodeZalo) ? null : model.SubFormCodeZalo.Trim(),
            FlagActive = model.FlagActive,
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };

        db.MstEstablishRemindETickets.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo thiết lập nhắc việc '{id}'.", entity);
    }

    public async Task<EstablishRemindResult> UpdateRemindAsync(string establishId, EstablishRemindUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(establishId))
            return new(false, 400, EstablishErr.Mst_EstablishRemindETicket_Create_InvalidEstablishID, "Thiếu EstablishID.");

        var id = establishId.Trim();
        var item = await db.MstEstablishRemindETickets.FirstOrDefaultAsync(x => x.EstablishID == id);
        if (item == null)
            return new(false, 404, EstablishErr.Mst_EstablishRemindETicket_CheckDB_EstablishIDNotFound, $"Không tìm thấy thiết lập '{id}'.");

        if (req.FlagNotifySystem.HasValue) item.FlagNotifySystem = req.FlagNotifySystem.Value;
        if (req.FlagNotifyEmail.HasValue) item.FlagNotifyEmail = req.FlagNotifyEmail.Value;
        if (req.FlagNotifySMS.HasValue) item.FlagNotifySMS = req.FlagNotifySMS.Value;
        if (req.FlagNotifyZalo.HasValue) item.FlagNotifyZalo = req.FlagNotifyZalo.Value;
        if (req.SubFormCodeEmail != null) item.SubFormCodeEmail = string.IsNullOrWhiteSpace(req.SubFormCodeEmail) ? null : req.SubFormCodeEmail.Trim();
        if (req.SubFormCodeSMS != null) item.SubFormCodeSMS = string.IsNullOrWhiteSpace(req.SubFormCodeSMS) ? null : req.SubFormCodeSMS.Trim();
        if (req.SubFormCodeZalo != null) item.SubFormCodeZalo = string.IsNullOrWhiteSpace(req.SubFormCodeZalo) ? null : req.SubFormCodeZalo.Trim();
        if (req.FlagActive.HasValue) item.FlagActive = req.FlagActive.Value;
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật thiết lập nhắc việc '{id}'.", item);
    }

    public async Task<EstablishRemindResult> DeleteRemindAsync(string establishId)
    {
        if (string.IsNullOrWhiteSpace(establishId))
            return new(false, 400, EstablishErr.Mst_EstablishRemindETicket_Create_InvalidEstablishID, "Thiếu EstablishID.");

        var id = establishId.Trim();
        var item = await db.MstEstablishRemindETickets.FirstOrDefaultAsync(x => x.EstablishID == id);
        if (item == null)
            return new(false, 404, EstablishErr.Mst_EstablishRemindETicket_CheckDB_EstablishIDNotFound, $"Không tìm thấy thiết lập '{id}'.");

        db.MstEstablishRemindETickets.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa thiết lập nhắc việc '{id}'.");
    }

    public Task<List<MstEstablishReceiveNotifyETicket>> ListReceiveNotifyAsync() =>
        db.MstEstablishReceiveNotifyETickets.OrderBy(x => x.AgentCode).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstEstablishReceiveNotifyETicket? Data)> AddReceiveNotifyAsync(
        string agentCode, string? remark, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(agentCode))
            return (false, 400, EstablishErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode, "Thiếu AgentCode.", null);

        var code = agentCode.Trim();
        var sysUser = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == code || x.EMail == code);
        var ag = sysUser == null ? await db.Agents.FirstOrDefaultAsync(a => a.Email == code) : null;
        if (sysUser == null && ag == null)
            return (false, 400, EstablishErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode, $"Agent '{code}' không tồn tại.", null);

        var existing = await db.MstEstablishReceiveNotifyETickets.FirstOrDefaultAsync(x => x.AgentCode == code);
        if (existing != null)
            return (true, 200, null, $"Agent '{code}' đã nằm trong danh sách nhận thông báo.", existing);

        var row = new MstEstablishReceiveNotifyETicket
        {
            AgentCode = code,
            su_UserName = sysUser?.UserName ?? ag?.Name ?? code,
            Remark = remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstEstablishReceiveNotifyETickets.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm '{code}' nhận thông báo nhắc việc.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveReceiveNotifyAsync(int id)
    {
        var row = await db.MstEstablishReceiveNotifyETickets.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return (false, 404, EstablishErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode, $"Không tìm thấy bản ghi #{id}.");
        db.MstEstablishReceiveNotifyETickets.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gỡ '{row.AgentCode}' khỏi danh sách nhận thông báo.");
    }
}
