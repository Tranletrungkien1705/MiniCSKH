using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CatalogUpdateReq(
    string? AgentName = null,
    string? CustomerName = null,
    string? FlagUseType = null,
    string? FlagActive = null,
    string? Remark = null);

public interface IMstTicketCatalogService
{
    // Mst_TicketStatus
    Task<(List<MstTicketStatus> Items, int Total)> SearchStatusAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstTicketStatus?> GetStatusAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketStatus? Data)> CreateStatusAsync(MstTicketStatus model, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketStatus? Data)> UpdateStatusAsync(string code, CatalogUpdateReq req, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteStatusAsync(string code);

    // Mst_TicketPriority
    Task<(List<MstTicketPriority> Items, int Total)> SearchPriorityAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstTicketPriority?> GetPriorityAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketPriority? Data)> CreatePriorityAsync(MstTicketPriority model, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketPriority? Data)> UpdatePriorityAsync(string code, CatalogUpdateReq req, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePriorityAsync(string code);

    // Mst_TicketSource
    Task<(List<MstTicketSource> Items, int Total)> SearchSourceAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstTicketSource?> GetSourceAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketSource? Data)> CreateSourceAsync(MstTicketSource model, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketSource? Data)> UpdateSourceAsync(string code, CatalogUpdateReq req, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceAsync(string code);
}

/// <summary>Tầng nghiệp vụ Danh mục Cấu hình eTicket: Mst_TicketStatus, Mst_TicketPriority, Mst_TicketSource.</summary>
public class MstTicketCatalogService(AppDbContext db) : IMstTicketCatalogService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    // ───────────────────────── Mst_TicketStatus ─────────────────────────

    public async Task<(List<MstTicketStatus> Items, int Total)> SearchStatusAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstTicketStatuses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.TicketStatus == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var p = MauLike(name); q = q.Where(x => EF.Functions.Like(x.AgentTicketStatusName, p) || EF.Functions.Like(x.CustomerTicketStatusName, p)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<MstTicketStatus?> GetStatusAsync(string code) =>
        string.IsNullOrWhiteSpace(code) ? Task.FromResult<MstTicketStatus?>(null) : db.MstTicketStatuses.FirstOrDefaultAsync(x => x.TicketStatus == code.Trim());

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketStatus? Data)> CreateStatusAsync(MstTicketStatus model, string currentUser)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketStatus))
            return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidTicketStatus, "Mã trạng thái (TicketStatus) không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.AgentTicketStatusName))
            return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidAgentTicketStatusName, "AgentTicketStatusName không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.CustomerTicketStatusName))
            return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidCustomerTicketStatusName, "CustomerTicketStatusName không được trống.", null);

        var useType = string.IsNullOrWhiteSpace(model.FlagUseType) ? MstTicketConst.USE_TYPE1 : model.FlagUseType.Trim();
        if (!MstTicketConst.ValidUseTypes.Contains(useType))
            return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);

        var code = model.TicketStatus.Trim();
        if (await db.MstTicketStatuses.AnyAsync(x => x.TicketStatus == code))
            return (false, 409, MstTicketCatalogErr.Mst_TicketStatus_CheckDB_TicketStatusExist, $"Trạng thái '{code}' đã tồn tại.", null);

        var entity = new MstTicketStatus
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            TicketStatus = code,
            NetworkID = model.NetworkID?.Trim(),
            AgentTicketStatusName = model.AgentTicketStatusName.Trim(),
            CustomerTicketStatusName = model.CustomerTicketStatusName.Trim(),
            FlagUseType = useType,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstTicketStatuses.Add(entity);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo trạng thái '{code}'.", entity);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketStatus? Data)> UpdateStatusAsync(string code, CatalogUpdateReq req, string currentUser)
    {
        var c = code.Trim();
        var item = await db.MstTicketStatuses.FirstOrDefaultAsync(x => x.TicketStatus == c);
        if (item == null)
            return (false, 404, MstTicketCatalogErr.Mst_TicketStatus_CheckDB_TicketStatusNotFound, $"Không tìm thấy trạng thái '{c}'.", null);

        if (req.AgentName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AgentName))
                return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidAgentTicketStatusName, "AgentTicketStatusName không được rỗng.", null);
            item.AgentTicketStatusName = req.AgentName.Trim();
        }
        if (req.CustomerName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerName))
                return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidCustomerTicketStatusName, "CustomerTicketStatusName không được rỗng.", null);
            item.CustomerTicketStatusName = req.CustomerName.Trim();
        }
        if (req.FlagUseType != null)
        {
            if (!MstTicketConst.ValidUseTypes.Contains(req.FlagUseType.Trim()))
                return (false, 400, MstTicketCatalogErr.Mst_TicketStatus_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);
            item.FlagUseType = req.FlagUseType.Trim();
        }
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật trạng thái '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteStatusAsync(string code)
    {
        var c = code.Trim();
        var item = await db.MstTicketStatuses.FirstOrDefaultAsync(x => x.TicketStatus == c);
        if (item == null)
            return (false, 404, MstTicketCatalogErr.Mst_TicketStatus_CheckDB_TicketStatusNotFound, $"Không tìm thấy trạng thái '{c}'.");
        db.MstTicketStatuses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa trạng thái '{c}'.");
    }

    // ───────────────────────── Mst_TicketPriority ─────────────────────────

    public async Task<(List<MstTicketPriority> Items, int Total)> SearchPriorityAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstTicketPriorities.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.TicketPriority == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var p = MauLike(name); q = q.Where(x => EF.Functions.Like(x.AgentTicketPriorityName, p) || EF.Functions.Like(x.CustomerTicketPriorityName, p)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<MstTicketPriority?> GetPriorityAsync(string code) =>
        string.IsNullOrWhiteSpace(code) ? Task.FromResult<MstTicketPriority?>(null) : db.MstTicketPriorities.FirstOrDefaultAsync(x => x.TicketPriority == code.Trim());

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketPriority? Data)> CreatePriorityAsync(MstTicketPriority model, string currentUser)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketPriority))
            return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidTicketPriority, "Mã mức ưu tiên (TicketPriority) không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.AgentTicketPriorityName))
            return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidAgentTicketPriorityName, "AgentTicketPriorityName không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.CustomerTicketPriorityName))
            return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidCustomerTicketPriorityName, "CustomerTicketPriorityName không được trống.", null);

        var useType = string.IsNullOrWhiteSpace(model.FlagUseType) ? MstTicketConst.USE_TYPE1 : model.FlagUseType.Trim();
        if (!MstTicketConst.ValidUseTypes.Contains(useType))
            return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);

        var code = model.TicketPriority.Trim();
        if (await db.MstTicketPriorities.AnyAsync(x => x.TicketPriority == code))
            return (false, 409, MstTicketCatalogErr.Mst_TicketPriority_CheckDB_TicketPriorityExist, $"Mức ưu tiên '{code}' đã tồn tại.", null);

        var entity = new MstTicketPriority
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            TicketPriority = code,
            NetworkID = model.NetworkID?.Trim(),
            AgentTicketPriorityName = model.AgentTicketPriorityName.Trim(),
            CustomerTicketPriorityName = model.CustomerTicketPriorityName.Trim(),
            FlagUseType = useType,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstTicketPriorities.Add(entity);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo mức ưu tiên '{code}'.", entity);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketPriority? Data)> UpdatePriorityAsync(string code, CatalogUpdateReq req, string currentUser)
    {
        var c = code.Trim();
        var item = await db.MstTicketPriorities.FirstOrDefaultAsync(x => x.TicketPriority == c);
        if (item == null)
            return (false, 404, MstTicketCatalogErr.Mst_TicketPriority_CheckDB_TicketPriorityNotFound, $"Không tìm thấy mức ưu tiên '{c}'.", null);

        if (req.AgentName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AgentName))
                return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidAgentTicketPriorityName, "AgentTicketPriorityName không được rỗng.", null);
            item.AgentTicketPriorityName = req.AgentName.Trim();
        }
        if (req.CustomerName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerName))
                return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidCustomerTicketPriorityName, "CustomerTicketPriorityName không được rỗng.", null);
            item.CustomerTicketPriorityName = req.CustomerName.Trim();
        }
        if (req.FlagUseType != null)
        {
            if (!MstTicketConst.ValidUseTypes.Contains(req.FlagUseType.Trim()))
                return (false, 400, MstTicketCatalogErr.Mst_TicketPriority_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);
            item.FlagUseType = req.FlagUseType.Trim();
        }
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật mức ưu tiên '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePriorityAsync(string code)
    {
        var c = code.Trim();
        var item = await db.MstTicketPriorities.FirstOrDefaultAsync(x => x.TicketPriority == c);
        if (item == null)
            return (false, 404, MstTicketCatalogErr.Mst_TicketPriority_CheckDB_TicketPriorityNotFound, $"Không tìm thấy mức ưu tiên '{c}'.");
        db.MstTicketPriorities.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa mức ưu tiên '{c}'.");
    }

    // ───────────────────────── Mst_TicketSource ─────────────────────────

    public async Task<(List<MstTicketSource> Items, int Total)> SearchSourceAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstTicketSources.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.TicketSource == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var p = MauLike(name); q = q.Where(x => EF.Functions.Like(x.AgentTicketSourceName, p) || EF.Functions.Like(x.CustomerTicketSourceName, p)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<MstTicketSource?> GetSourceAsync(string code) =>
        string.IsNullOrWhiteSpace(code) ? Task.FromResult<MstTicketSource?>(null) : db.MstTicketSources.FirstOrDefaultAsync(x => x.TicketSource == code.Trim());

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketSource? Data)> CreateSourceAsync(MstTicketSource model, string currentUser)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketSource))
            return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidTicketSource, "Mã nguồn tiếp nhận (TicketSource) không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.AgentTicketSourceName))
            return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidAgentTicketSourceName, "AgentTicketSourceName không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.CustomerTicketSourceName))
            return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidCustomerTicketSourceName, "CustomerTicketSourceName không được trống.", null);

        var useType = string.IsNullOrWhiteSpace(model.FlagUseType) ? MstTicketConst.USE_TYPE1 : model.FlagUseType.Trim();
        if (!MstTicketConst.ValidUseTypes.Contains(useType))
            return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);

        var code = model.TicketSource.Trim();
        if (await db.MstTicketSources.AnyAsync(x => x.TicketSource == code))
            return (false, 409, MstTicketCatalogErr.Mst_TicketSource_CheckDB_TicketSourceExist, $"Nguồn '{code}' đã tồn tại.", null);

        var entity = new MstTicketSource
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            TicketSource = code,
            NetworkID = model.NetworkID?.Trim(),
            AgentTicketSourceName = model.AgentTicketSourceName.Trim(),
            CustomerTicketSourceName = model.CustomerTicketSourceName.Trim(),
            FlagUseType = useType,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstTicketSources.Add(entity);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo nguồn '{code}'.", entity);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketSource? Data)> UpdateSourceAsync(string code, CatalogUpdateReq req, string currentUser)
    {
        var c = code.Trim();
        var item = await db.MstTicketSources.FirstOrDefaultAsync(x => x.TicketSource == c);
        if (item == null)
            return (false, 404, MstTicketCatalogErr.Mst_TicketSource_CheckDB_TicketSourceNotFound, $"Không tìm thấy nguồn '{c}'.", null);

        if (req.AgentName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AgentName))
                return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidAgentTicketSourceName, "AgentTicketSourceName không được rỗng.", null);
            item.AgentTicketSourceName = req.AgentName.Trim();
        }
        if (req.CustomerName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerName))
                return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidCustomerTicketSourceName, "CustomerTicketSourceName không được rỗng.", null);
            item.CustomerTicketSourceName = req.CustomerName.Trim();
        }
        if (req.FlagUseType != null)
        {
            if (!MstTicketConst.ValidUseTypes.Contains(req.FlagUseType.Trim()))
                return (false, 400, MstTicketCatalogErr.Mst_TicketSource_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);
            item.FlagUseType = req.FlagUseType.Trim();
        }
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật nguồn '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceAsync(string code)
    {
        var c = code.Trim();
        var item = await db.MstTicketSources.FirstOrDefaultAsync(x => x.TicketSource == c);
        if (item == null)
            return (false, 404, MstTicketCatalogErr.Mst_TicketSource_CheckDB_TicketSourceNotFound, $"Không tìm thấy nguồn '{c}'.");
        db.MstTicketSources.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa nguồn '{c}'.");
    }
}
