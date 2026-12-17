using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EtMetaScreenPage(List<EtMetaScreenTemplate> Items, int Total, int Page, int PageSize);
public record EtMetaScreenDetail(EtMetaScreenTemplate Template, List<EtMetaColGroup> Groups, List<EtMetaColGroupSpec> Specs);
public record EtMetaScreenUpdateReq(string? ScrTplCode = null, string? ScrTplName = null, bool? FlagDefault = null, string? FlagActive = null, string? NetworkID = null);

public interface IEtMetaScreenService
{
    Task<EtMetaScreenPage> SearchTemplatesAsync(string? codeSys = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<EtMetaScreenDetail?> GetDetailAsync(string codeSys);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaScreenTemplate? Data)> CreateTemplateAsync(EtMetaScreenTemplate model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaScreenTemplate? Data)> UpdateTemplateAsync(string codeSys, EtMetaScreenUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTemplateAsync(string codeSys);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColGroup? Data)> AddGroupAsync(EtMetaColGroup model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupAsync(int id);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColGroupSpec? Data)> AddSpecAsync(EtMetaColGroupSpec model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecAsync(int id);
}

public class EtMetaScreenService(AppDbContext db) : IEtMetaScreenService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<EtMetaScreenPage> SearchTemplatesAsync(string? codeSys = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.EtMetaScreenTemplates.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(codeSys)) { var c = codeSys.Trim(); q = q.Where(x => x.ETScrTplCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(name))
        {
            var pat = MauLike(name);
            q = q.Where(x => EF.Functions.Like(x.ScrTplName, pat) || EF.Functions.Like(x.ScrTplCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public async Task<EtMetaScreenDetail?> GetDetailAsync(string codeSys)
    {
        if (string.IsNullOrWhiteSpace(codeSys)) return null;
        var c = codeSys.Trim();
        var tpl = await db.EtMetaScreenTemplates.FirstOrDefaultAsync(x => x.ETScrTplCodeSys == c);
        if (tpl == null) return null;
        var groups = await db.EtMetaColGroups.Where(x => x.ETScrTplCodeSys == c).OrderBy(x => x.OrderIdx).AsNoTracking().ToListAsync();
        var specs = await db.EtMetaColGroupSpecs.Where(x => x.ETScrTplCodeSys == c).OrderBy(x => x.OrderIdx).AsNoTracking().ToListAsync();
        return new(tpl, groups, specs);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaScreenTemplate? Data)> CreateTemplateAsync(EtMetaScreenTemplate model, string user)
    {
        if (model == null)
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Create_InvalidInput, "Dữ liệu không hợp lệ.", null);
        if (string.IsNullOrWhiteSpace(model.ETScrTplCodeSys))
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Save_InvalidScrTplCodeSysCode, "ETScrTplCodeSys không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.ScrTplCode))
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Save_InvalidScrTplCode, "ScrTplCode không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.ScrTplName))
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Save_InvalidScrTplName, "ScrTplName không được trống.", null);

        var c = model.ETScrTplCodeSys.Trim();
        if (await db.EtMetaScreenTemplates.AnyAsync(x => x.ETScrTplCodeSys == c))
            return (false, 409, EtMetaScreenErr.ET_MetaScreenTemplate_Save_ScrTplCodeSysCodeIsUsed, $"Template '{c}' đã tồn tại.", null);

        var now = NowStr();
        var row = new EtMetaScreenTemplate
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            ETScrTplCodeSys = c,
            NetworkID = model.NetworkID?.Trim(),
            ScrTplCode = model.ScrTplCode.Trim(),
            ScrTplName = model.ScrTplName.Trim(),
            FlagDefault = model.FlagDefault,
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            CreateDTimeUTC = now,
            CreateBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.EtMetaScreenTemplates.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo template màn hình '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaScreenTemplate? Data)> UpdateTemplateAsync(string codeSys, EtMetaScreenUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(codeSys)) return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Update_InvalidInput, "Thiếu ETScrTplCodeSys.", null);
        var c = codeSys.Trim();
        var item = await db.EtMetaScreenTemplates.FirstOrDefaultAsync(x => x.ETScrTplCodeSys == c);
        if (item == null) return (false, 404, EtMetaScreenErr.ET_MetaScreenTemplate_Get, $"Không tìm thấy template '{c}'.", null);
        if (req.ScrTplCode != null && !string.IsNullOrWhiteSpace(req.ScrTplCode)) item.ScrTplCode = req.ScrTplCode.Trim();
        if (req.ScrTplName != null && !string.IsNullOrWhiteSpace(req.ScrTplName)) item.ScrTplName = req.ScrTplName.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagDefault.HasValue) item.FlagDefault = req.FlagDefault.Value;
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật template '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTemplateAsync(string codeSys)
    {
        if (string.IsNullOrWhiteSpace(codeSys)) return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Delete_InvalidInput, "Thiếu ETScrTplCodeSys.");
        var c = codeSys.Trim();
        var item = await db.EtMetaScreenTemplates.FirstOrDefaultAsync(x => x.ETScrTplCodeSys == c);
        if (item == null) return (false, 404, EtMetaScreenErr.ET_MetaScreenTemplate_Delete_InvalidInput, $"Không tìm thấy template '{c}'.");
        if (await db.MapTicketTypeDepartments.AnyAsync(x => x.ScrTplCreateCodeSys == c || x.ScrTplDetailCodeSys == c))
            return (false, 409, EtMetaScreenErr.ET_MetaScreenTemplate_Save_ScrTplCodeSysCodeIsUsed, $"Template '{c}' đang được Map_TicketTypeDepartment tham chiếu.");

        var grps = await db.EtMetaColGroups.Where(x => x.ETScrTplCodeSys == c).ToListAsync();
        var specs = await db.EtMetaColGroupSpecs.Where(x => x.ETScrTplCodeSys == c).ToListAsync();
        if (specs.Count > 0) db.EtMetaColGroupSpecs.RemoveRange(specs);
        if (grps.Count > 0) db.EtMetaColGroups.RemoveRange(grps);
        db.EtMetaScreenTemplates.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa template '{c}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColGroup? Data)> AddGroupAsync(EtMetaColGroup model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ETScrTplCodeSys) || string.IsNullOrWhiteSpace(model.TicketColGrpCode))
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Create_InvalidInput, "ETScrTplCodeSys và TicketColGrpCode là bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.ColGrpName))
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Save_InvalidColGrpName, "ColGrpName không được trống.", null);
        var tpl = model.ETScrTplCodeSys.Trim();
        if (!await db.EtMetaScreenTemplates.AnyAsync(x => x.ETScrTplCodeSys == tpl))
            return (false, 404, EtMetaScreenErr.ET_MetaScreenTemplate_Get, $"Không tìm thấy template '{tpl}'.", null);

        var row = new EtMetaColGroup
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            ETScrTplCodeSys = tpl,
            NetworkID = model.NetworkID?.Trim(),
            TicketColGrpCode = model.TicketColGrpCode.Trim(),
            ColGrpName = model.ColGrpName.Trim(),
            OrderIdx = model.OrderIdx,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.EtMetaColGroups.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm nhóm trường '{row.TicketColGrpCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupAsync(int id)
    {
        var grp = await db.EtMetaColGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (grp == null) return (false, 404, EtMetaScreenErr.ET_MetaScreenTemplate_Delete_InvalidInput, $"Không tìm thấy nhóm #{id}.");
        var specs = await db.EtMetaColGroupSpecs.Where(x => x.ETScrTplCodeSys == grp.ETScrTplCodeSys && x.TicketColGrpCode == grp.TicketColGrpCode).ToListAsync();
        if (specs.Count > 0) db.EtMetaColGroupSpecs.RemoveRange(specs);
        db.EtMetaColGroups.Remove(grp);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã xóa nhóm trường.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColGroupSpec? Data)> AddSpecAsync(EtMetaColGroupSpec model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ETScrTplCodeSys) || string.IsNullOrWhiteSpace(model.TicketColGrpCode) || string.IsNullOrWhiteSpace(model.TicketColCfgCodeSys))
            return (false, 400, EtMetaScreenErr.ET_MetaScreenTemplate_Create_InvalidInput, "ETScrTplCodeSys, TicketColGrpCode và TicketColCfgCodeSys là bắt buộc.", null);
        var tpl = model.ETScrTplCodeSys.Trim();
        if (!await db.EtMetaScreenTemplates.AnyAsync(x => x.ETScrTplCodeSys == tpl))
            return (false, 404, EtMetaScreenErr.ET_MetaScreenTemplate_Get, $"Không tìm thấy template '{tpl}'.", null);

        var row = new EtMetaColGroupSpec
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            ETScrTplCodeSys = tpl,
            TicketColGrpCode = model.TicketColGrpCode.Trim(),
            TicketColCfgCodeSys = model.TicketColCfgCodeSys.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            ColOperatorType = model.ColOperatorType?.Trim() ?? "EQUAL",
            OrderIdx = model.OrderIdx,
            ColWidth = model.ColWidth <= 0 ? 6 : model.ColWidth,
            JsonRenderParams = model.JsonRenderParams?.Trim(),
            ColCode = model.ColCode?.Trim() ?? model.TicketColCfgCodeSys.Trim(),
            ColCaption = model.ColCaption?.Trim() ?? model.TicketColCfgCodeSys.Trim(),
            ColDataType = model.ColDataType?.Trim() ?? "TEXT",
            FlagIsNotNull = model.FlagIsNotNull,
            FlagIsCheckDuplicate = model.FlagIsCheckDuplicate,
            FlagIsQuery = model.FlagIsQuery,
            FlagIsColDynamic = model.FlagIsColDynamic,
            JsonListOption = model.JsonListOption?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.EtMetaColGroupSpecs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm trường '{row.ColCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecAsync(int id)
    {
        var spec = await db.EtMetaColGroupSpecs.FirstOrDefaultAsync(x => x.Id == id);
        if (spec == null) return (false, 404, EtMetaScreenErr.ET_MetaScreenTemplate_Delete_InvalidInput, $"Không tìm thấy trường #{id}.");
        db.EtMetaColGroupSpecs.Remove(spec);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã xóa cấu hình trường.");
    }
}
