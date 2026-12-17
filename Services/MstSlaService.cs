using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSlaResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSla? Data = null);
public record MstSlaPage(List<MstSla> Items, int Total, int Page, int PageSize);
public record MstSlaDetail(MstSla Sla, List<MstSlaTicketType> TicketTypes, List<MstSlaWorkingDay> WorkingDays);

public record MstSlaUpdateReq(
    string? SLALevel = null,
    string? SLADesc = null,
    int? FirstResTime = null,
    int? EveryResTime = null,
    int? ResolutionTime = null,
    string? SLAStatus = null,
    bool? FlagAllTicketCustomType = null,
    bool? FlagAllTicketType = null,
    bool? FlagAllCustomerCN = null,
    bool? FlagAllCustomerGrpCN = null,
    bool? FlagAllCustomerDN = null,
    bool? FlagAllCustomerGrpDN = null,
    string? ANDConditionDetails = null,
    string? ORConditionDetails = null);

public interface IMstSlaService
{
    Task<MstSlaPage> SearchAsync(string? slaId = null, string? slaLevel = null, string? slaStatus = null, int page = 1, int pageSize = 20);
    Task<MstSlaDetail?> GetDetailAsync(string slaId);
    Task<MstSlaResult> CreateAsync(MstSla model, string currentUser);
    Task<MstSlaResult> UpdateAsync(string slaId, MstSlaUpdateReq req, string currentUser);
    Task<MstSlaResult> DeleteAsync(string slaId);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaTicketType? Data)> AddTicketTypeAsync(string slaId, string ticketType, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveTicketTypeAsync(int id);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaWorkingDay? Data)> AddWorkingDayAsync(string slaId, MstSlaWorkingDay day, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveWorkingDayAsync(int id);
}

/// <summary>Tầng nghiệp vụ Mst_SLA V20 — port 1:1 Mst_SLA, Mst_SLATicketType, Mst_SLAWorkingDay.</summary>
public class MstSlaService(AppDbContext db) : IMstSlaService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<MstSlaPage> SearchAsync(string? slaId = null, string? slaLevel = null, string? slaStatus = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var q = db.MstSlas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(slaId))
        {
            var id = slaId.Trim();
            q = q.Where(x => x.SLAID == id);
        }
        if (!string.IsNullOrWhiteSpace(slaLevel))
        {
            var lvl = MauLike(slaLevel);
            q = q.Where(x => EF.Functions.Like(x.SLALevel, lvl) || EF.Functions.Like(x.SLADesc ?? "", lvl));
        }
        if (!string.IsNullOrWhiteSpace(slaStatus))
        {
            var st = slaStatus.Trim();
            q = q.Where(x => x.SLAStatus == st);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new MstSlaPage(items, total, page, pageSize);
    }

    public async Task<MstSlaDetail?> GetDetailAsync(string slaId)
    {
        if (string.IsNullOrWhiteSpace(slaId)) return null;
        var id = slaId.Trim();
        var sla = await db.MstSlas.FirstOrDefaultAsync(x => x.SLAID == id);
        if (sla == null) return null;
        var types = await db.MstSlaTicketTypes.Where(x => x.SLAID == id).OrderBy(x => x.TicketType).AsNoTracking().ToListAsync();
        var days = await db.MstSlaWorkingDays.Where(x => x.SLAID == id).OrderBy(x => x.Idx).ThenBy(x => x.Id).AsNoTracking().ToListAsync();
        return new MstSlaDetail(sla, types, days);
    }

    public async Task<MstSlaResult> CreateAsync(MstSla model, string currentUser)
    {
        if (model == null)
            return new(false, 400, MstSlaErr.Mst_SLA_Create_InvalidInput, "Dữ liệu SLA không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.SLAID))
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLAIDCode, "Mã SLA (SLAID) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.SLALevel))
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLALevel, "Mức SLA (SLALevel) không được để trống.");
        if (model.FirstResTime <= 0)
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidFirstResTime, "Thời gian phản hồi đầu tiên (FirstResTime) phải > 0 phút.");
        if (model.ResolutionTime <= 0 || model.ResolutionTime < model.FirstResTime)
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidResolutionTime, "Thời gian xử lý (ResolutionTime) phải > 0 và >= FirstResTime.");

        var id = model.SLAID.Trim();
        var status = string.IsNullOrWhiteSpace(model.SLAStatus) ? MstSlaConst.STATUS_ACTIVE : model.SLAStatus.Trim();
        if (!MstSlaConst.ValidStatuses.Contains(status))
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLAStatus, "SLAStatus chỉ nhận '1' hoặc '0'.");

        if (await db.MstSlas.AnyAsync(x => x.SLAID == id))
            return new(false, 409, MstSlaErr.Mst_SLA_CheckDB_Mst_SLAExist, $"Mã SLA '{id}' đã tồn tại.");

        var entity = new MstSla
        {
            SLAID = id,
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            SLALevel = model.SLALevel.Trim(),
            SLADesc = model.SLADesc?.Trim(),
            FirstResTime = model.FirstResTime,
            EveryResTime = model.EveryResTime > 0 ? model.EveryResTime : model.FirstResTime,
            ResolutionTime = model.ResolutionTime,
            SLAStatus = status,
            ANDConditionDetails = model.ANDConditionDetails?.Trim(),
            ORConditionDetails = model.ORConditionDetails?.Trim(),
            FlagAllTicketCustomType = model.FlagAllTicketCustomType,
            FlagAllTicketType = model.FlagAllTicketType,
            FlagAllCustomerCN = model.FlagAllCustomerCN,
            FlagAllCustomerGrpCN = model.FlagAllCustomerGrpCN,
            FlagAllCustomerDN = model.FlagAllCustomerDN,
            FlagAllCustomerGrpDN = model.FlagAllCustomerGrpDN,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };

        db.MstSlas.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo SLA '{id}'.", entity);
    }

    public async Task<MstSlaResult> UpdateAsync(string slaId, MstSlaUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(slaId))
            return new(false, 400, MstSlaErr.Mst_SLA_Update_InvalidInput, "Thiếu SLAID.");
        var id = slaId.Trim();
        var item = await db.MstSlas.FirstOrDefaultAsync(x => x.SLAID == id);
        if (item == null)
            return new(false, 404, MstSlaErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy SLA '{id}'.");

        var nextFirst = req.FirstResTime ?? item.FirstResTime;
        var nextRes = req.ResolutionTime ?? item.ResolutionTime;
        if (nextFirst <= 0)
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidFirstResTime, "FirstResTime phải > 0 phút.");
        if (nextRes <= 0 || nextRes < nextFirst)
            return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidResolutionTime, "ResolutionTime phải > 0 và >= FirstResTime.");

        if (req.SLAStatus != null)
        {
            var st = req.SLAStatus.Trim();
            if (!MstSlaConst.ValidStatuses.Contains(st))
                return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLAStatus, "SLAStatus chỉ nhận '1' hoặc '0'.");
            item.SLAStatus = st;
        }
        if (req.SLALevel != null)
        {
            if (string.IsNullOrWhiteSpace(req.SLALevel))
                return new(false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLALevel, "SLALevel không được rỗng.");
            item.SLALevel = req.SLALevel.Trim();
        }
        if (req.SLADesc != null) item.SLADesc = string.IsNullOrWhiteSpace(req.SLADesc) ? null : req.SLADesc.Trim();
        item.FirstResTime = nextFirst;
        if (req.EveryResTime.HasValue) item.EveryResTime = req.EveryResTime.Value;
        item.ResolutionTime = nextRes;
        if (req.FlagAllTicketCustomType.HasValue) item.FlagAllTicketCustomType = req.FlagAllTicketCustomType.Value;
        if (req.FlagAllTicketType.HasValue) item.FlagAllTicketType = req.FlagAllTicketType.Value;
        if (req.FlagAllCustomerCN.HasValue) item.FlagAllCustomerCN = req.FlagAllCustomerCN.Value;
        if (req.FlagAllCustomerGrpCN.HasValue) item.FlagAllCustomerGrpCN = req.FlagAllCustomerGrpCN.Value;
        if (req.FlagAllCustomerDN.HasValue) item.FlagAllCustomerDN = req.FlagAllCustomerDN.Value;
        if (req.FlagAllCustomerGrpDN.HasValue) item.FlagAllCustomerGrpDN = req.FlagAllCustomerGrpDN.Value;
        if (req.ANDConditionDetails != null) item.ANDConditionDetails = string.IsNullOrWhiteSpace(req.ANDConditionDetails) ? null : req.ANDConditionDetails.Trim();
        if (req.ORConditionDetails != null) item.ORConditionDetails = string.IsNullOrWhiteSpace(req.ORConditionDetails) ? null : req.ORConditionDetails.Trim();

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật SLA '{id}'.", item);
    }

    public async Task<MstSlaResult> DeleteAsync(string slaId)
    {
        if (string.IsNullOrWhiteSpace(slaId))
            return new(false, 400, MstSlaErr.Mst_SLA_Delete_InvalidInput, "Thiếu SLAID.");
        var id = slaId.Trim();
        var item = await db.MstSlas.FirstOrDefaultAsync(x => x.SLAID == id);
        if (item == null)
            return new(false, 404, MstSlaErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy SLA '{id}'.");
        if (!string.IsNullOrWhiteSpace(item.DTimeUsed))
            return new(false, 409, MstSlaErr.Mst_SLA_Save_SLAID_DTimeUsedExist, $"SLA '{id}' đã phát sinh sử dụng ({item.DTimeUsed}), không thể xóa.");

        var childTypes = await db.MstSlaTicketTypes.Where(x => x.SLAID == id).ToListAsync();
        var childDays = await db.MstSlaWorkingDays.Where(x => x.SLAID == id).ToListAsync();
        if (childTypes.Count > 0) db.MstSlaTicketTypes.RemoveRange(childTypes);
        if (childDays.Count > 0) db.MstSlaWorkingDays.RemoveRange(childDays);
        db.MstSlas.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa SLA '{id}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaTicketType? Data)> AddTicketTypeAsync(string slaId, string ticketType, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(slaId))
            return (false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLAIDCode, "Thiếu SLAID.", null);
        if (string.IsNullOrWhiteSpace(ticketType))
            return (false, 400, MstSlaErr.Mst_SLA_Save_InvalidTicketType, "Thiếu TicketType.", null);

        var id = slaId.Trim();
        var tt = ticketType.Trim();
        if (!await db.MstSlas.AnyAsync(x => x.SLAID == id))
            return (false, 404, MstSlaErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy SLA '{id}'.", null);

        if (await db.MstSlaTicketTypes.AnyAsync(x => x.SLAID == id && x.TicketType == tt))
            return (false, 409, MstSlaErr.Mst_SLA_Save_DataDetail_Duplicate, $"TicketType '{tt}' đã tồn tại trong SLA '{id}'.", null);

        var row = new MstSlaTicketType { SLAID = id, OrgID = "ORG_DEFAULT", TicketType = tt, LogLUDTimeUTC = NowStr(), LogLUBy = currentUser };
        db.MstSlaTicketTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gắn loại ticket '{tt}' vào SLA '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveTicketTypeAsync(int id)
    {
        var row = await db.MstSlaTicketTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return (false, 404, MstSlaErr.Mst_SLA_Save_InvalidTicketType, $"Không tìm thấy bản ghi #{id}.");
        db.MstSlaTicketTypes.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gỡ loại ticket '{row.TicketType}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaWorkingDay? Data)> AddWorkingDayAsync(string slaId, MstSlaWorkingDay day, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(slaId))
            return (false, 400, MstSlaErr.Mst_SLA_Save_InvalidSLAIDCode, "Thiếu SLAID.", null);
        if (day == null || string.IsNullOrWhiteSpace(day.SLAWorkingDayCode))
            return (false, 400, MstSlaErr.Mst_SLA_Create_InvalidInput, "Thiếu mã ngày làm việc (SLAWorkingDayCode).", null);

        var id = slaId.Trim();
        var code = day.SLAWorkingDayCode.Trim();
        if (!await db.MstSlas.AnyAsync(x => x.SLAID == id))
            return (false, 404, MstSlaErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy SLA '{id}'.", null);

        if (await db.MstSlaWorkingDays.AnyAsync(x => x.SLAID == id && x.SLAWorkingDayCode == code))
            return (false, 409, MstSlaErr.Mst_SLA_Save_DataDetail_Duplicate, $"Ngày '{code}' đã cấu hình trong SLA '{id}'.", null);

        var row = new MstSlaWorkingDay
        {
            SLAID = id,
            OrgID = "ORG_DEFAULT",
            SLAWorkingDayCode = code,
            Idx = day.Idx,
            SLAWorkingDayName = string.IsNullOrWhiteSpace(day.SLAWorkingDayName) ? code : day.SLAWorkingDayName.Trim(),
            WorkingDTimeFrom = string.IsNullOrWhiteSpace(day.WorkingDTimeFrom) ? "08:00" : day.WorkingDTimeFrom.Trim(),
            WorkingDTimeTo = string.IsNullOrWhiteSpace(day.WorkingDTimeTo) ? "17:30" : day.WorkingDTimeTo.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstSlaWorkingDays.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm lịch làm việc '{row.SLAWorkingDayName}' cho SLA '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveWorkingDayAsync(int id)
    {
        var row = await db.MstSlaWorkingDays.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return (false, 404, MstSlaErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy ngày làm việc #{id}.");
        db.MstSlaWorkingDays.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ngày làm việc '{row.SLAWorkingDayCode}'.");
    }
}
