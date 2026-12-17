using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstChannelCallSaveReq(
    string SrcOrgID = "",
    bool? FlagIsCreateETIncoming = null,
    bool? FlagCreETByCancelCall = null,
    bool? FlagCreETByRejectCall = null,
    bool? FlagCreETByCallOut = null,
    bool? FlagCreETByInternalIn = null,
    bool? FlagCreETByInternalOut = null,
    bool? FlagCreSVByCallIn = null,
    bool? FlagCreSVByCallOut = null,
    bool? FlagCreSVByCancelCall = null,
    bool? FlagCreSVByRejectCall = null,
    bool? FlagCreSVByInternalIn = null,
    bool? FlagCreSVByInternalOut = null,
    bool? FlagCreSVByCreditFundFrom = null,
    string? FlagActive = null);

public record MstChannelTypeUpdateReq(string? ChannelTypeName = null, string? FlagActive = null, string? CategoryGroup = null, int? SlaFirstResponseMin = null, bool? SupportsAttachment = null, string? WebhookEndpoint = null, string? Description = null);
public record MstColumnConfigUpdateReq(string? ColumnConfigGrpCode = null, string? ColumnFormat = null, string? ColumnDesc = null, string? FlagActive = null);
public record MdMetaColGroupSpecUpdateReq(
    string? ColOperatorType = null,
    int? OrderIdx = null,
    string? JsonRenderParams = null,
    string? JsonListOption = null,
    bool? FlagIsNotNull = null,
    bool? FlagIsCheckDuplicate = null,
    bool? FlagIsQuery = null,
    string? FlagActive = null,
    string? ColCode = null,
    string? ColCaption = null,
    string? ColDataType = null,
    bool? FlagIsColDynamic = null,
    string? SqlOperatorType = null,
    string? mdmc_JsonListOption = null);

public interface IChannelColumnConfigService
{
    Task<List<MstChannelCall>> ListChannelCallsAsync(string? srcOrgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelCall? Data)> UpsertChannelCallAsync(MstChannelCallSaveReq req, string user);

    Task<List<MstChannelType>> ListChannelTypesAsync(string? channelType = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelType? Data)> CreateChannelTypeAsync(MstChannelType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelType? Data)> UpdateChannelTypeAsync(string channelType, MstChannelTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteChannelTypeAsync(string channelType);

    Task<List<MstColumnConfig>> ListColumnConfigsAsync(string? tableName = null, string? columnName = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfig? Data)> CreateColumnConfigAsync(MstColumnConfig model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfig? Data)> UpdateColumnConfigAsync(int id, MstColumnConfigUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColumnConfigAsync(int id);

    Task<List<MdMetaColGroupSpec>> ListMetaColGroupSpecsAsync(string? colGrpCodeSys = null, string? colCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroupSpec? Data)> CreateMetaColGroupSpecAsync(MdMetaColGroupSpec model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroupSpec? Data)> UpdateMetaColGroupSpecAsync(int id, MdMetaColGroupSpecUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMetaColGroupSpecAsync(int id);
}

public class ChannelColumnConfigService(AppDbContext db) : IChannelColumnConfigService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstChannelCall>> ListChannelCallsAsync(string? srcOrgId = null)
    {
        var q = db.MstChannelCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelCall? Data)> UpsertChannelCallAsync(MstChannelCallSaveReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.SrcOrgID))
            return (false, 400, ChannelColumnConfigErr.Mst_ChannelCall_CheckDB_OrgIDNotFound, "SrcOrgID không được trống.", null);
        var org = req.SrcOrgID.Trim();
        var item = await db.MstChannelCalls.FirstOrDefaultAsync(x => x.SrcOrgID == org);
        var now = NowStr();
        if (item == null)
        {
            item = new MstChannelCall
            {
                SrcOrgID = org,
                FlagIsCreateETIncoming = req.FlagIsCreateETIncoming ?? true,
                FlagCreETByCancelCall = req.FlagCreETByCancelCall ?? false,
                FlagCreETByRejectCall = req.FlagCreETByRejectCall ?? false,
                FlagCreETByCallOut = req.FlagCreETByCallOut ?? false,
                FlagCreETByInternalIn = req.FlagCreETByInternalIn ?? false,
                FlagCreETByInternalOut = req.FlagCreETByInternalOut ?? false,
                FlagCreSVByCallIn = req.FlagCreSVByCallIn ?? false,
                FlagCreSVByCallOut = req.FlagCreSVByCallOut ?? false,
                FlagCreSVByCancelCall = req.FlagCreSVByCancelCall ?? false,
                FlagCreSVByRejectCall = req.FlagCreSVByRejectCall ?? false,
                FlagCreSVByInternalIn = req.FlagCreSVByInternalIn ?? false,
                FlagCreSVByInternalOut = req.FlagCreSVByInternalOut ?? false,
                FlagCreSVByCreditFundFrom = req.FlagCreSVByCreditFundFrom ?? false,
                FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = user
            };
            db.MstChannelCalls.Add(item);
        }
        else
        {
            if (req.FlagIsCreateETIncoming.HasValue) item.FlagIsCreateETIncoming = req.FlagIsCreateETIncoming.Value;
            if (req.FlagCreETByCancelCall.HasValue) item.FlagCreETByCancelCall = req.FlagCreETByCancelCall.Value;
            if (req.FlagCreETByRejectCall.HasValue) item.FlagCreETByRejectCall = req.FlagCreETByRejectCall.Value;
            if (req.FlagCreETByCallOut.HasValue) item.FlagCreETByCallOut = req.FlagCreETByCallOut.Value;
            if (req.FlagCreETByInternalIn.HasValue) item.FlagCreETByInternalIn = req.FlagCreETByInternalIn.Value;
            if (req.FlagCreETByInternalOut.HasValue) item.FlagCreETByInternalOut = req.FlagCreETByInternalOut.Value;
            if (req.FlagCreSVByCallIn.HasValue) item.FlagCreSVByCallIn = req.FlagCreSVByCallIn.Value;
            if (req.FlagCreSVByCallOut.HasValue) item.FlagCreSVByCallOut = req.FlagCreSVByCallOut.Value;
            if (req.FlagCreSVByCancelCall.HasValue) item.FlagCreSVByCancelCall = req.FlagCreSVByCancelCall.Value;
            if (req.FlagCreSVByRejectCall.HasValue) item.FlagCreSVByRejectCall = req.FlagCreSVByRejectCall.Value;
            if (req.FlagCreSVByInternalIn.HasValue) item.FlagCreSVByInternalIn = req.FlagCreSVByInternalIn.Value;
            if (req.FlagCreSVByInternalOut.HasValue) item.FlagCreSVByInternalOut = req.FlagCreSVByInternalOut.Value;
            if (req.FlagCreSVByCreditFundFrom.HasValue) item.FlagCreSVByCreditFundFrom = req.FlagCreSVByCreditFundFrom.Value;
            if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cấu hình kênh gọi cho '{org}'.", item);
    }

    public async Task<List<MstChannelType>> ListChannelTypesAsync(string? channelType = null, string? flagActive = null)
    {
        var q = db.MstChannelTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(channelType)) { var ct = channelType.Trim(); q = q.Where(x => x.ChannelType == ct); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelType? Data)> CreateChannelTypeAsync(MstChannelType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ChannelType) || string.IsNullOrWhiteSpace(model.ChannelTypeName))
            return (false, 400, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeNotFound, "ChannelType và ChannelTypeName không được trống.", null);
        var ct = model.ChannelType.Trim();
        if (await db.MstChannelTypes.AnyAsync(x => x.ChannelType == ct))
            return (false, 409, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeExist, $"Loại kênh '{ct}' đã tồn tại.", null);
        var row = new MstChannelType
        {
            ChannelType = ct,
            ChannelTypeName = model.ChannelTypeName.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            CategoryGroup = model.CategoryGroup?.Trim(),
            SlaFirstResponseMin = model.SlaFirstResponseMin,
            SupportsAttachment = model.SupportsAttachment,
            WebhookEndpoint = model.WebhookEndpoint?.Trim(),
            Description = model.Description?.Trim()
        };
        db.MstChannelTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo loại kênh '{ct}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelType? Data)> UpdateChannelTypeAsync(string channelType, MstChannelTypeUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(channelType))
            return (false, 400, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeNotFound, "Thiếu ChannelType.", null);
        var ct = channelType.Trim();
        var item = await db.MstChannelTypes.FirstOrDefaultAsync(x => x.ChannelType == ct);
        if (item == null) return (false, 404, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeNotFound, $"Không tìm thấy loại kênh '{ct}'.", null);
        if (req.ChannelTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.ChannelTypeName))
                return (false, 400, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeNotFound, "ChannelTypeName không được rỗng.", null);
            item.ChannelTypeName = req.ChannelTypeName.Trim();
        }
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.CategoryGroup != null) item.CategoryGroup = req.CategoryGroup.Trim();
        if (req.SlaFirstResponseMin.HasValue) item.SlaFirstResponseMin = req.SlaFirstResponseMin.Value;
        if (req.SupportsAttachment.HasValue) item.SupportsAttachment = req.SupportsAttachment.Value;
        if (req.WebhookEndpoint != null) item.WebhookEndpoint = req.WebhookEndpoint.Trim();
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật loại kênh '{ct}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteChannelTypeAsync(string channelType)
    {
        if (string.IsNullOrWhiteSpace(channelType))
            return (false, 400, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeNotFound, "Thiếu ChannelType.");
        var ct = channelType.Trim();
        var item = await db.MstChannelTypes.FirstOrDefaultAsync(x => x.ChannelType == ct);
        if (item == null) return (false, 404, ChannelColumnConfigErr.Mst_ChannelType_CheckDB_ChannelTypeNotFound, $"Không tìm thấy loại kênh '{ct}'.");
        db.MstChannelTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa loại kênh '{ct}'.");
    }

    public async Task<List<MstColumnConfig>> ListColumnConfigsAsync(string? tableName = null, string? columnName = null)
    {
        var q = db.MstColumnConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(tableName)) { var t = tableName.Trim(); q = q.Where(x => x.TableName == t); }
        if (!string.IsNullOrWhiteSpace(columnName)) { var c = columnName.Trim(); q = q.Where(x => x.ColumnName == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfig? Data)> CreateColumnConfigAsync(MstColumnConfig model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TableName) || string.IsNullOrWhiteSpace(model.ColumnName))
            return (false, 400, ChannelColumnConfigErr.Mst_TicketColumnConfig_Create_InvalidInput, "TableName và ColumnName không được trống.", null);
        var tn = model.TableName.Trim();
        var cn = model.ColumnName.Trim();
        if (await db.MstColumnConfigs.AnyAsync(x => x.TableName == tn && x.ColumnName == cn))
            return (false, 409, ChannelColumnConfigErr.Mst_TicketColumnConfig_Create_InvalidInput, $"Cấu hình cột '{tn}.{cn}' đã tồn tại.", null);
        var row = new MstColumnConfig
        {
            AutoId = model.AutoId > 0 ? model.AutoId : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            ColumnConfigGrpCode = model.ColumnConfigGrpCode?.Trim(),
            TableName = tn,
            ColumnName = cn,
            ColumnFormat = model.ColumnFormat?.Trim(),
            ColumnDesc = model.ColumnDesc?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstColumnConfigs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo cấu hình cột '{tn}.{cn}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfig? Data)> UpdateColumnConfigAsync(int id, MstColumnConfigUpdateReq req, string user)
    {
        var item = await db.MstColumnConfigs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ChannelColumnConfigErr.Mst_TicketColumnConfig_Update_InvalidInput, $"Không tìm thấy cấu hình cột #{id}.", null);
        if (req.ColumnConfigGrpCode != null) item.ColumnConfigGrpCode = req.ColumnConfigGrpCode.Trim();
        if (req.ColumnFormat != null) item.ColumnFormat = req.ColumnFormat.Trim();
        if (req.ColumnDesc != null) item.ColumnDesc = req.ColumnDesc.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật cấu hình cột #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColumnConfigAsync(int id)
    {
        var item = await db.MstColumnConfigs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ChannelColumnConfigErr.Mst_TicketColumnConfig_Update_InvalidInput, $"Không tìm thấy cấu hình cột #{id}.");
        db.MstColumnConfigs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa cấu hình cột #{id}.");
    }

    public async Task<List<MdMetaColGroupSpec>> ListMetaColGroupSpecsAsync(string? colGrpCodeSys = null, string? colCodeSys = null)
    {
        var q = db.MdMetaColGroupSpecs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colGrpCodeSys)) { var g = colGrpCodeSys.Trim(); q = q.Where(x => x.ColGrpCodeSys == g); }
        if (!string.IsNullOrWhiteSpace(colCodeSys)) { var c = colCodeSys.Trim(); q = q.Where(x => x.ColCodeSys == c); }
        return await q.OrderBy(x => x.OrderIdx).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroupSpec? Data)> CreateMetaColGroupSpecAsync(MdMetaColGroupSpec model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColGrpCodeSys) || string.IsNullOrWhiteSpace(model.ColCodeSys))
            return (false, 400, ChannelColumnConfigErr.ET_MetaColGroupSpec_Create_InvalidOrgID, "ColGrpCodeSys và ColCodeSys không được trống.", null);
        var g = model.ColGrpCodeSys.Trim();
        var c = model.ColCodeSys.Trim();
        if (await db.MdMetaColGroupSpecs.AnyAsync(x => x.ColGrpCodeSys == g && x.ColCodeSys == c))
            return (false, 409, ChannelColumnConfigErr.ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecExist, $"Đặc tả '{g}/{c}' đã tồn tại.", null);
        var row = new MdMetaColGroupSpec
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ColGrpCodeSys = g,
            ColCodeSys = c,
            NetworkID = model.NetworkID?.Trim(),
            ColOperatorType = model.ColOperatorType?.Trim() ?? "EQUAL",
            OrderIdx = model.OrderIdx,
            JsonRenderParams = model.JsonRenderParams,
            JsonListOption = model.JsonListOption,
            FlagIsNotNull = model.FlagIsNotNull,
            FlagIsCheckDuplicate = model.FlagIsCheckDuplicate,
            FlagIsQuery = model.FlagIsQuery,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            ColCode = model.ColCode?.Trim() ?? c,
            ColCaption = model.ColCaption?.Trim() ?? c,
            ColDataType = model.ColDataType?.Trim() ?? "TEXT",
            FlagIsColDynamic = model.FlagIsColDynamic,
            SqlOperatorType = model.SqlOperatorType?.Trim(),
            mdmc_JsonListOption = model.mdmc_JsonListOption,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MdMetaColGroupSpecs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đặc tả cột '{g}/{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColGroupSpec? Data)> UpdateMetaColGroupSpecAsync(int id, MdMetaColGroupSpecUpdateReq req, string user)
    {
        var item = await db.MdMetaColGroupSpecs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ChannelColumnConfigErr.ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecNotFound, $"Không tìm thấy đặc tả #{id}.", null);
        if (req.ColOperatorType != null) item.ColOperatorType = req.ColOperatorType.Trim();
        if (req.OrderIdx.HasValue) item.OrderIdx = req.OrderIdx.Value;
        if (req.JsonRenderParams != null) item.JsonRenderParams = req.JsonRenderParams;
        if (req.JsonListOption != null) item.JsonListOption = req.JsonListOption;
        if (req.FlagIsNotNull.HasValue) item.FlagIsNotNull = req.FlagIsNotNull.Value;
        if (req.FlagIsCheckDuplicate.HasValue) item.FlagIsCheckDuplicate = req.FlagIsCheckDuplicate.Value;
        if (req.FlagIsQuery.HasValue) item.FlagIsQuery = req.FlagIsQuery.Value;
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.ColCode != null) item.ColCode = req.ColCode.Trim();
        if (req.ColCaption != null) item.ColCaption = req.ColCaption.Trim();
        if (req.ColDataType != null) item.ColDataType = req.ColDataType.Trim();
        if (req.FlagIsColDynamic.HasValue) item.FlagIsColDynamic = req.FlagIsColDynamic.Value;
        if (req.SqlOperatorType != null) item.SqlOperatorType = req.SqlOperatorType.Trim();
        if (req.mdmc_JsonListOption != null) item.mdmc_JsonListOption = req.mdmc_JsonListOption;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đặc tả #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMetaColGroupSpecAsync(int id)
    {
        var item = await db.MdMetaColGroupSpecs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ChannelColumnConfigErr.ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecNotFound, $"Không tìm thấy đặc tả #{id}.");
        db.MdMetaColGroupSpecs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa đặc tả #{id}.");
    }
}
