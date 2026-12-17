using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSlaWorkDayUpdateReq(int? TotalWorkHours = null, int? WorkHoursMorning = null, int? WorkHoursAfternoon = null, int? MorningStart = null, int? MorningEnd = null, int? AfternoonStart = null, int? AfternoonEnd = null);
public record MstSvImprvItemUpdateReq(string? SvImprvItemTypeCode = null, string? SvImprvItemName = null, string? NetworkID = null, decimal? Score = null, string? FlagActive = null);

public interface ISoundImprvCatalogCallService
{
    Task<List<MstSlaWorkDay>> ListSlaWorkDaysAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaWorkDay? Data)> UpsertSlaWorkDayAsync(MstSlaWorkDay model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaWorkDay? Data)> UpdateSlaWorkDayAsync(int weekDay, MstSlaWorkDayUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSlaWorkDayAsync(int weekDay);

    Task<List<MstSvImprvItemType>> ListSvImprvItemTypesAsync(string? typeCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvImprvItemType? Data)> CreateSvImprvItemTypeAsync(MstSvImprvItemType model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSvImprvItemTypeAsync(string typeCode);

    Task<(List<MstSvImprvItem> Items, int Total, int Page, int PageSize)> SearchSvImprvItemsAsync(string? typeCode = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvImprvItem? Data)> CreateSvImprvItemAsync(MstSvImprvItem model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvImprvItem? Data)> UpdateSvImprvItemAsync(string itemCode, MstSvImprvItemUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSvImprvItemAsync(string itemCode);

    Task<List<IGossOrgCall>> ListIGossOrgCallsAsync(string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, IGossOrgCall? Data)> CreateIGossOrgCallAsync(IGossOrgCall model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteIGossOrgCallAsync(int id);
}

public class SoundImprvCatalogCallService(AppDbContext db) : ISoundImprvCatalogCallService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    public async Task<List<MstSlaWorkDay>> ListSlaWorkDaysAsync() =>
        await db.MstSlaWorkDays.OrderBy(x => x.WeekDay).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaWorkDay? Data)> UpsertSlaWorkDayAsync(MstSlaWorkDay model)
    {
        if (model == null || model.WeekDay < 0 || model.WeekDay > 6)
            return (false, 400, SoundImprvCatalogCallErr.Mst_SLA_Get, "WeekDay phải từ 0 (Chủ nhật) đến 6 (Thứ 7).", null);

        var existing = await db.MstSlaWorkDays.FirstOrDefaultAsync(x => x.WeekDay == model.WeekDay);
        if (existing != null)
        {
            existing.TotalWorkHours = model.TotalWorkHours;
            existing.WorkHoursMorning = model.WorkHoursMorning;
            existing.WorkHoursAfternoon = model.WorkHoursAfternoon;
            existing.MorningStart = model.MorningStart;
            existing.MorningEnd = model.MorningEnd;
            existing.AfternoonStart = model.AfternoonStart;
            existing.AfternoonEnd = model.AfternoonEnd;
            await db.SaveChangesAsync();
            return (true, 200, null, $"Đã cập nhật Mst_SLAWorkDay WeekDay={model.WeekDay}.", existing);
        }
        model.Id = 0;
        db.MstSlaWorkDays.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_SLAWorkDay WeekDay={model.WeekDay}.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaWorkDay? Data)> UpdateSlaWorkDayAsync(int weekDay, MstSlaWorkDayUpdateReq req)
    {
        var item = await db.MstSlaWorkDays.FirstOrDefaultAsync(x => x.WeekDay == weekDay);
        if (item == null) return (false, 404, SoundImprvCatalogCallErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy WeekDay={weekDay}.", null);
        if (req.TotalWorkHours.HasValue) item.TotalWorkHours = req.TotalWorkHours.Value;
        if (req.WorkHoursMorning.HasValue) item.WorkHoursMorning = req.WorkHoursMorning.Value;
        if (req.WorkHoursAfternoon.HasValue) item.WorkHoursAfternoon = req.WorkHoursAfternoon.Value;
        if (req.MorningStart.HasValue) item.MorningStart = req.MorningStart.Value;
        if (req.MorningEnd.HasValue) item.MorningEnd = req.MorningEnd.Value;
        if (req.AfternoonStart.HasValue) item.AfternoonStart = req.AfternoonStart.Value;
        if (req.AfternoonEnd.HasValue) item.AfternoonEnd = req.AfternoonEnd.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_SLAWorkDay WeekDay={weekDay}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSlaWorkDayAsync(int weekDay)
    {
        var item = await db.MstSlaWorkDays.FirstOrDefaultAsync(x => x.WeekDay == weekDay);
        if (item == null) return (false, 404, SoundImprvCatalogCallErr.Mst_SLA_CheckDB_Mst_SLANotFound, $"Không tìm thấy WeekDay={weekDay}.");
        db.MstSlaWorkDays.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_SLAWorkDay WeekDay={weekDay}.");
    }

    public async Task<List<MstSvImprvItemType>> ListSvImprvItemTypesAsync(string? typeCode = null)
    {
        var q = db.MstSvImprvItemTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(typeCode)) { var t = typeCode.Trim(); q = q.Where(x => x.SvImprvItemTypeCode == t); }
        return await q.OrderBy(x => x.SvImprvItemTypeCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvImprvItemType? Data)> CreateSvImprvItemTypeAsync(MstSvImprvItemType model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SvImprvItemTypeCode) || string.IsNullOrWhiteSpace(model.SvImprvItemTypeName))
            return (false, 400, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue, "SvImprvItemTypeCode và SvImprvItemTypeName bắt buộc.", null);
        var code = model.SvImprvItemTypeCode.Trim();
        if (await db.MstSvImprvItemTypes.AnyAsync(x => x.SvImprvItemTypeCode == code))
            return (false, 409, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue, $"SvImprvItemTypeCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.SvImprvItemTypeCode = code;
        model.SvImprvItemTypeName = model.SvImprvItemTypeName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.MstSvImprvItemTypes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_SvImprvItemType '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSvImprvItemTypeAsync(string typeCode)
    {
        var code = typeCode?.Trim() ?? "";
        var item = await db.MstSvImprvItemTypes.FirstOrDefaultAsync(x => x.SvImprvItemTypeCode == code);
        if (item == null) return (false, 404, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy SvImprvItemTypeCode '{code}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var children = await db.MstSvImprvItems.Where(x => x.SvImprvItemTypeCode == code).ToListAsync();
            if (children.Count > 0) db.MstSvImprvItems.RemoveRange(children);
            db.MstSvImprvItemTypes.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa Mst_SvImprvItemType '{code}' cùng {children.Count} hạng mục.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<(List<MstSvImprvItem> Items, int Total, int Page, int PageSize)> SearchSvImprvItemsAsync(string? typeCode = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstSvImprvItems.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(typeCode)) { var t = typeCode.Trim(); q = q.Where(x => x.SvImprvItemTypeCode == t); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SvImprvItemCode, pat, "\\") || EF.Functions.Like(x.SvImprvItemName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SvImprvItemCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvImprvItem? Data)> CreateSvImprvItemAsync(MstSvImprvItem model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SvImprvItemCode) || string.IsNullOrWhiteSpace(model.SvImprvItemName))
            return (false, 400, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue, "SvImprvItemCode và SvImprvItemName bắt buộc.", null);
        var code = model.SvImprvItemCode.Trim();
        if (await db.MstSvImprvItems.AnyAsync(x => x.SvImprvItemCode == code))
            return (false, 409, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue, $"SvImprvItemCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.SvImprvItemCode = code;
        model.SvImprvItemName = model.SvImprvItemName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.MstSvImprvItems.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_SvImprvItem '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvImprvItem? Data)> UpdateSvImprvItemAsync(string itemCode, MstSvImprvItemUpdateReq req)
    {
        var code = itemCode?.Trim() ?? "";
        var item = await db.MstSvImprvItems.FirstOrDefaultAsync(x => x.SvImprvItemCode == code);
        if (item == null) return (false, 404, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy SvImprvItemCode '{code}'.", null);
        if (req.SvImprvItemTypeCode != null) item.SvImprvItemTypeCode = req.SvImprvItemTypeCode.Trim();
        if (req.SvImprvItemName != null) item.SvImprvItemName = req.SvImprvItemName.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.Score.HasValue) item.Score = req.Score.Value;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_SvImprvItem '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSvImprvItemAsync(string itemCode)
    {
        var code = itemCode?.Trim() ?? "";
        var item = await db.MstSvImprvItems.FirstOrDefaultAsync(x => x.SvImprvItemCode == code);
        if (item == null) return (false, 404, SoundImprvCatalogCallErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy SvImprvItemCode '{code}'.");
        db.MstSvImprvItems.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_SvImprvItem '{code}'.");
    }

    public async Task<List<IGossOrgCall>> ListIGossOrgCallsAsync(string? keyword = null)
    {
        var q = db.IGossOrgCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.Name, pat, "\\"));
        }
        return await q.OrderBy(x => x.SrcOrgCallId).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, IGossOrgCall? Data)> CreateIGossOrgCallAsync(IGossOrgCall model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, SoundImprvCatalogCallErr.CallCenterQueueGetById_InvalidInput, "Name bắt buộc.", null);
        model.Id = 0;
        model.Name = model.Name.Trim();
        db.IGossOrgCalls.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo iGoss OrgCall '{model.Name}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteIGossOrgCallAsync(int id)
    {
        var item = await db.IGossOrgCalls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SoundImprvCatalogCallErr.CallCenterQueueGetById_InvalidInput, $"Không tìm thấy OrgCall #{id}.");
        db.IGossOrgCalls.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OrgCall #{id}.");
    }
}
