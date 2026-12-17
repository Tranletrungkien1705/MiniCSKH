using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MdMetaScreenTemplateUpdateReq(string? SrcOrgID = null, string? SolutionCode = null, string? NetworkID = null, string? ScrTplCode = null, string? ScrTplName = null, string? FlagActive = null);
public record MdMetaColGroupUpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? ScrTplCodeSys = null, string? ColGrpCode = null, string? ColGrpName = null, int? OrderIdx = null, string? FlagActive = null);
public record EtMetaColumnUpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? ColCode = null, string? ColDataType = null, string? ColCaption = null, string? DTimeUsed = null, string? FlagIsColDynamic = null, string? FlagExportExcel = null, string? FlagActive = null);

public interface IMdScreenMetaExtService
{
    Task<List<MdMetaScreenTemplate>> ListScreenTemplatesAsync(string? scrTplCodeSys = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaScreenTemplate? Data)> CreateScreenTemplateAsync(MdMetaScreenTemplate model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaScreenTemplate? Data)> UpdateScreenTemplateAsync(string scrTplCodeSys, MdMetaScreenTemplateUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteScreenTemplateAsync(string scrTplCodeSys);

    Task<List<MdMetaColGroup>> ListColGroupsAsync(string? scrTplCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroup? Data)> CreateColGroupAsync(MdMetaColGroup model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroup? Data)> UpdateColGroupAsync(string colGrpCodeSys, MdMetaColGroupUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColGroupAsync(string colGrpCodeSys);

    Task<(List<EtMetaColumn> Items, int Total, int Page, int PageSize)> SearchEtMetaColumnsAsync(string? colDataType = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumn? Data)> CreateEtMetaColumnAsync(EtMetaColumn model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumn? Data)> UpdateEtMetaColumnAsync(string ticketColCfgCodeSys, EtMetaColumnUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteEtMetaColumnAsync(string ticketColCfgCodeSys);

    Task<List<CtmMapMetaColumnCtmColumn>> ListCtmMapsAsync(string? colCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CtmMapMetaColumnCtmColumn? Data)> CreateCtmMapAsync(CtmMapMetaColumnCtmColumn model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCtmMapAsync(int id);

    Task<List<ViewGroupView>> ListGroupViewsAsync(string? groupViewCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ViewGroupView? Data)> CreateGroupViewAsync(ViewGroupView model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupViewAsync(string groupViewCode);

    Task<List<ViewColumnView>> ListColumnViewsAsync(string? columnViewCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ViewColumnView? Data)> CreateColumnViewAsync(ViewColumnView model);

    Task<List<ViewColumnInGroup>> ListColumnInGroupsAsync(string? groupViewCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ViewColumnInGroup? Data)> AddColumnInGroupAsync(ViewColumnInGroup model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColumnInGroupAsync(int id);
}

public class MdScreenMetaExtService(AppDbContext db) : IMdScreenMetaExtService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MdMetaScreenTemplate>> ListScreenTemplatesAsync(string? scrTplCodeSys = null, string? keyword = null)
    {
        var q = db.MdMetaScreenTemplates.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(scrTplCodeSys)) { var c = scrTplCodeSys.Trim(); q = q.Where(x => x.ScrTplCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.ScrTplCodeSys, pat, "\\") || EF.Functions.Like(x.ScrTplName, pat, "\\"));
        }
        return await q.OrderBy(x => x.ScrTplCodeSys).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaScreenTemplate? Data)> CreateScreenTemplateAsync(MdMetaScreenTemplate model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ScrTplCodeSys) || string.IsNullOrWhiteSpace(model.ScrTplName))
            return (false, 400, MdScreenMetaExtErr.ET_MetaScreenTemplate_Create_InvalidInput, "ScrTplCodeSys và ScrTplName bắt buộc.", null);
        var code = model.ScrTplCodeSys.Trim();
        if (await db.MdMetaScreenTemplates.AnyAsync(x => x.ScrTplCodeSys == code))
            return (false, 409, MdScreenMetaExtErr.ET_MetaScreenTemplate_Create_InvalidInput, $"ScrTplCodeSys '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.ScrTplCodeSys = code;
        model.ScrTplCode = string.IsNullOrWhiteSpace(model.ScrTplCode) ? code : model.ScrTplCode.Trim();
        model.ScrTplName = model.ScrTplName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MdMetaScreenTemplates.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo MD_MetaScreenTemplate '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaScreenTemplate? Data)> UpdateScreenTemplateAsync(string scrTplCodeSys, MdMetaScreenTemplateUpdateReq req, string user)
    {
        var code = scrTplCodeSys?.Trim() ?? "";
        var item = await db.MdMetaScreenTemplates.FirstOrDefaultAsync(x => x.ScrTplCodeSys == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaScreenTemplate_Update_InvalidInput, $"Không tìm thấy ScrTplCodeSys '{code}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.SolutionCode != null) item.SolutionCode = req.SolutionCode.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ScrTplCode != null) item.ScrTplCode = req.ScrTplCode.Trim();
        if (req.ScrTplName != null) item.ScrTplName = req.ScrTplName.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật MD_MetaScreenTemplate '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteScreenTemplateAsync(string scrTplCodeSys)
    {
        var code = scrTplCodeSys?.Trim() ?? "";
        var item = await db.MdMetaScreenTemplates.FirstOrDefaultAsync(x => x.ScrTplCodeSys == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaScreenTemplate_Delete_InvalidInput, $"Không tìm thấy ScrTplCodeSys '{code}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var groups = await db.MdMetaColGroups.Where(x => x.ScrTplCodeSys == code).ToListAsync();
            if (groups.Count > 0) db.MdMetaColGroups.RemoveRange(groups);
            db.MdMetaScreenTemplates.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa MD_MetaScreenTemplate '{code}' cùng {groups.Count} nhóm cột.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<List<MdMetaColGroup>> ListColGroupsAsync(string? scrTplCodeSys = null)
    {
        var q = db.MdMetaColGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(scrTplCodeSys)) { var c = scrTplCodeSys.Trim(); q = q.Where(x => x.ScrTplCodeSys == c); }
        return await q.OrderBy(x => x.OrderIdx).ThenBy(x => x.ColGrpCodeSys).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroup? Data)> CreateColGroupAsync(MdMetaColGroup model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColGrpCodeSys) || string.IsNullOrWhiteSpace(model.ColGrpName))
            return (false, 400, MdScreenMetaExtErr.Mst_MetaColGroup_CheckDB_MetaColGroupNotFound, "ColGrpCodeSys và ColGrpName bắt buộc.", null);
        var code = model.ColGrpCodeSys.Trim();
        if (await db.MdMetaColGroups.AnyAsync(x => x.ColGrpCodeSys == code))
            return (false, 409, MdScreenMetaExtErr.Mst_MetaColGroup_CheckDB_MetaColGroupExist, $"ColGrpCodeSys '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.ColGrpCodeSys = code;
        model.ColGrpCode = string.IsNullOrWhiteSpace(model.ColGrpCode) ? code : model.ColGrpCode.Trim();
        model.ColGrpName = model.ColGrpName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MdMetaColGroups.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo MD_MetaColGroup '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroup? Data)> UpdateColGroupAsync(string colGrpCodeSys, MdMetaColGroupUpdateReq req, string user)
    {
        var code = colGrpCodeSys?.Trim() ?? "";
        var item = await db.MdMetaColGroups.FirstOrDefaultAsync(x => x.ColGrpCodeSys == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.Mst_MetaColGroup_CheckDB_MetaColGroupNotFound, $"Không tìm thấy ColGrpCodeSys '{code}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ScrTplCodeSys != null) item.ScrTplCodeSys = req.ScrTplCodeSys.Trim();
        if (req.ColGrpCode != null) item.ColGrpCode = req.ColGrpCode.Trim();
        if (req.ColGrpName != null) item.ColGrpName = req.ColGrpName.Trim();
        if (req.OrderIdx.HasValue) item.OrderIdx = req.OrderIdx.Value;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật MD_MetaColGroup '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColGroupAsync(string colGrpCodeSys)
    {
        var code = colGrpCodeSys?.Trim() ?? "";
        var item = await db.MdMetaColGroups.FirstOrDefaultAsync(x => x.ColGrpCodeSys == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.Mst_MetaColGroup_CheckDB_MetaColGroupNotFound, $"Không tìm thấy ColGrpCodeSys '{code}'.");
        db.MdMetaColGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa MD_MetaColGroup '{code}'.");
    }

    public async Task<(List<EtMetaColumn> Items, int Total, int Page, int PageSize)> SearchEtMetaColumnsAsync(string? colDataType = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.EtMetaColumns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colDataType)) { var dt = colDataType.Trim(); q = q.Where(x => x.ColDataType == dt); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.TicketColCfgCodeSys, pat, "\\") || EF.Functions.Like(x.ColCode, pat, "\\") || EF.Functions.Like(x.ColCaption, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TicketColCfgCodeSys).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumn? Data)> CreateEtMetaColumnAsync(EtMetaColumn model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketColCfgCodeSys) || string.IsNullOrWhiteSpace(model.ColCaption))
            return (false, 400, MdScreenMetaExtErr.ET_MetaColumn_Create_InvalidInput, "TicketColCfgCodeSys và ColCaption bắt buộc.", null);
        var code = model.TicketColCfgCodeSys.Trim();
        if (await db.EtMetaColumns.AnyAsync(x => x.TicketColCfgCodeSys == code))
            return (false, 409, MdScreenMetaExtErr.ET_MetaColumn_CheckDB_MetaColumnExist, $"TicketColCfgCodeSys '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.TicketColCfgCodeSys = code;
        model.ColCode = string.IsNullOrWhiteSpace(model.ColCode) ? code : model.ColCode.Trim();
        model.ColCaption = model.ColCaption.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.FlagIsColDynamic = model.FlagIsColDynamic is "0" or "1" ? model.FlagIsColDynamic : "1";
        model.FlagExportExcel = model.FlagExportExcel is "0" or "1" ? model.FlagExportExcel : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.EtMetaColumns.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ET_MetaColumn '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumn? Data)> UpdateEtMetaColumnAsync(string ticketColCfgCodeSys, EtMetaColumnUpdateReq req, string user)
    {
        var code = ticketColCfgCodeSys?.Trim() ?? "";
        var item = await db.EtMetaColumns.FirstOrDefaultAsync(x => x.TicketColCfgCodeSys == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaColumn_CheckDB_MetaColumnNotFound, $"Không tìm thấy TicketColCfgCodeSys '{code}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ColCode != null) item.ColCode = req.ColCode.Trim();
        if (req.ColDataType != null) item.ColDataType = req.ColDataType.Trim();
        if (req.ColCaption != null) item.ColCaption = req.ColCaption.Trim();
        if (req.DTimeUsed != null) item.DTimeUsed = req.DTimeUsed.Trim();
        if (req.FlagIsColDynamic is "0" or "1") item.FlagIsColDynamic = req.FlagIsColDynamic;
        if (req.FlagExportExcel is "0" or "1") item.FlagExportExcel = req.FlagExportExcel;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ET_MetaColumn '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteEtMetaColumnAsync(string ticketColCfgCodeSys)
    {
        var code = ticketColCfgCodeSys?.Trim() ?? "";
        var item = await db.EtMetaColumns.FirstOrDefaultAsync(x => x.TicketColCfgCodeSys == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaColumn_CheckDB_MetaColumnNotFound, $"Không tìm thấy TicketColCfgCodeSys '{code}'.");
        db.EtMetaColumns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ET_MetaColumn '{code}'.");
    }

    public async Task<List<CtmMapMetaColumnCtmColumn>> ListCtmMapsAsync(string? colCodeSys = null)
    {
        var q = db.CtmMapMetaColumnCtmColumns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colCodeSys)) { var c = colCodeSys.Trim(); q = q.Where(x => x.ColCodeSys == c); }
        return await q.OrderBy(x => x.ColCodeSys).ThenBy(x => x.CtmCol).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CtmMapMetaColumnCtmColumn? Data)> CreateCtmMapAsync(CtmMapMetaColumnCtmColumn model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColCodeSys) || string.IsNullOrWhiteSpace(model.CtmCol))
            return (false, 400, MdScreenMetaExtErr.ET_MetaColumn_Create_InvalidInput, "ColCodeSys và CtmCol bắt buộc.", null);
        model.Id = 0;
        model.ColCodeSys = model.ColCodeSys.Trim();
        model.CtmCol = model.CtmCol.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.CtmMapMetaColumnCtmColumns.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm CtmMap '{model.ColCodeSys} -> {model.CtmCol}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCtmMapAsync(int id)
    {
        var item = await db.CtmMapMetaColumnCtmColumns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaColumn_Delete_InvalidInput, $"Không tìm thấy CtmMap #{id}.");
        db.CtmMapMetaColumnCtmColumns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa CtmMap #{id}.");
    }

    public async Task<List<ViewGroupView>> ListGroupViewsAsync(string? groupViewCode = null)
    {
        var q = db.ViewGroupViews.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(groupViewCode)) { var c = groupViewCode.Trim(); q = q.Where(x => x.GroupViewCode == c); }
        return await q.OrderBy(x => x.GroupViewCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ViewGroupView? Data)> CreateGroupViewAsync(ViewGroupView model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.GroupViewCode) || string.IsNullOrWhiteSpace(model.GroupViewName))
            return (false, 400, MdScreenMetaExtErr.ET_MetaScreenTemplate_Create_InvalidInput, "GroupViewCode và GroupViewName bắt buộc.", null);
        var code = model.GroupViewCode.Trim();
        if (await db.ViewGroupViews.AnyAsync(x => x.GroupViewCode == code))
            return (false, 409, MdScreenMetaExtErr.ET_MetaScreenTemplate_Create_InvalidInput, $"GroupViewCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.GroupViewCode = code;
        model.GroupViewName = model.GroupViewName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.ViewGroupViews.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo View_GroupView '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupViewAsync(string groupViewCode)
    {
        var code = groupViewCode?.Trim() ?? "";
        var item = await db.ViewGroupViews.FirstOrDefaultAsync(x => x.GroupViewCode == code);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaScreenTemplate_Delete_InvalidInput, $"Không tìm thấy GroupViewCode '{code}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var links = await db.ViewColumnInGroups.Where(x => x.GroupViewCode == code).ToListAsync();
            if (links.Count > 0) db.ViewColumnInGroups.RemoveRange(links);
            db.ViewGroupViews.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa View_GroupView '{code}' cùng {links.Count} cột liên kết.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<List<ViewColumnView>> ListColumnViewsAsync(string? columnViewCode = null)
    {
        var q = db.ViewColumnViews.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(columnViewCode)) { var c = columnViewCode.Trim(); q = q.Where(x => x.ColumnViewCode == c); }
        return await q.OrderBy(x => x.ColumnViewCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ViewColumnView? Data)> CreateColumnViewAsync(ViewColumnView model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColumnViewCode) || string.IsNullOrWhiteSpace(model.ColumnViewName))
            return (false, 400, MdScreenMetaExtErr.ET_MetaColumn_Create_InvalidInput, "ColumnViewCode và ColumnViewName bắt buộc.", null);
        var code = model.ColumnViewCode.Trim();
        if (await db.ViewColumnViews.AnyAsync(x => x.ColumnViewCode == code))
            return (false, 409, MdScreenMetaExtErr.ET_MetaColumn_CheckDB_MetaColumnExist, $"ColumnViewCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.ColumnViewCode = code;
        model.ColumnViewName = model.ColumnViewName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.ViewColumnViews.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo View_ColumnView '{code}'.", model);
    }

    public async Task<List<ViewColumnInGroup>> ListColumnInGroupsAsync(string? groupViewCode = null)
    {
        var q = db.ViewColumnInGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(groupViewCode)) { var g = groupViewCode.Trim(); q = q.Where(x => x.GroupViewCode == g); }
        return await q.OrderBy(x => x.GroupViewCode).ThenBy(x => x.ColumnViewCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ViewColumnInGroup? Data)> AddColumnInGroupAsync(ViewColumnInGroup model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.GroupViewCode) || string.IsNullOrWhiteSpace(model.ColumnViewCode))
            return (false, 400, MdScreenMetaExtErr.ET_MetaColumn_Create_InvalidInput, "GroupViewCode và ColumnViewCode bắt buộc.", null);
        model.Id = 0;
        model.GroupViewCode = model.GroupViewCode.Trim();
        model.ColumnViewCode = model.ColumnViewCode.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.ViewColumnInGroups.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán '{model.ColumnViewCode}' vào '{model.GroupViewCode}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColumnInGroupAsync(int id)
    {
        var item = await db.ViewColumnInGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, MdScreenMetaExtErr.ET_MetaColumn_Delete_InvalidInput, $"Không tìm thấy View_ColumnInGroup #{id}.");
        db.ViewColumnInGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa View_ColumnInGroup #{id}.");
    }
}
