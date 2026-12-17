using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstBizTypeUpdateReq(string? BizTypeName = null, string? FlagActive = null, string? ModuleScope = null, string? DefaultWorkflowCode = null, bool? SlaEnabled = null, int? SortOrder = null, string? Description = null);
public record MstBizColumnUpdateReq(string? BizColType = null, string? BizColName = null, string? CountryCode = null, string? FlagActive = null);
public record MstChannelEmailConfigUpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? MailTo = null, string? FlagIsDelete = null, string? FlagActive = null);
public record MstChannelSmsUpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? BrandName = null, string? Provider = null, string? FlagActive = null);
public record MstSourceDataUpdateReq(string? SourceDataType = null, string? SourceDataName = null, string? CountryCode = null, string? FlagActive = null);
public record MstParamSubmissFormTypeUpdateReq(string? ParamSFTypeName = null, string? CountryCode = null, string? FlagActive = null, string? ChannelScope = null, bool? SupportDynamicToken = null, int? MaxVariables = null, string? Description = null);
public record MstParamSubmissFormUpdateReq(string? ParamSFType = null, string? ParamSFName = null, string? ParamSFValue = null, string? SourceDataType = null, string? CountryCode = null, string? FlagActive = null);

public interface IOmniChannelBizService
{
    Task<List<MstBizType>> ListBizTypesAsync(string? bizType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizType? Data)> CreateBizTypeAsync(MstBizType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizType? Data)> UpdateBizTypeAsync(string bizType, MstBizTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizTypeAsync(string bizType);

    Task<List<MstBizColumn>> ListBizColumnsAsync(string? bizType = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizColumn? Data)> CreateBizColumnAsync(MstBizColumn model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizColumn? Data)> UpdateBizColumnAsync(string bizType, string bizCol, MstBizColumnUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizColumnAsync(string bizType, string bizCol);

    Task<List<MstChannelEmailConfig>> ListChannelEmailConfigsAsync(string? mailFrom = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelEmailConfig? Data)> SaveChannelEmailConfigAsync(MstChannelEmailConfig model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelEmailConfig? Data)> UpdateChannelEmailConfigAsync(int id, MstChannelEmailConfigUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteChannelEmailConfigAsync(int id);

    Task<List<MstChannelSms>> ListChannelSmsAsync(string? code = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelSms? Data)> CreateChannelSmsAsync(MstChannelSms model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelSms? Data)> UpdateChannelSmsAsync(string code, MstChannelSmsUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteChannelSmsAsync(string code);

    Task<List<MstSourceData>> ListSourceDatasAsync(string? sourceDataType = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSourceData? Data)> CreateSourceDataAsync(MstSourceData model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSourceData? Data)> UpdateSourceDataAsync(string code, MstSourceDataUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceDataAsync(string code);

    Task<List<MstParamSubmissFormType>> ListParamFormTypesAsync(string? paramSfType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissFormType? Data)> CreateParamFormTypeAsync(MstParamSubmissFormType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissFormType? Data)> UpdateParamFormTypeAsync(string paramSfType, MstParamSubmissFormTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteParamFormTypeAsync(string paramSfType);

    Task<(List<MstParamSubmissForm> Items, int Total, int Page, int PageSize)> SearchParamFormsAsync(string? paramSfType = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissForm? Data)> CreateParamFormAsync(MstParamSubmissForm model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissForm? Data)> UpdateParamFormAsync(string paramSfCode, MstParamSubmissFormUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteParamFormAsync(string paramSfCode);
}

public class OmniChannelBizService(AppDbContext db) : IOmniChannelBizService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstBizType>> ListBizTypesAsync(string? bizType = null)
    {
        var q = db.MstBizTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(bizType)) { var b = bizType.Trim(); q = q.Where(x => x.BizType == b); }
        return await q.OrderBy(x => x.BizType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizType? Data)> CreateBizTypeAsync(MstBizType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BizType) || string.IsNullOrWhiteSpace(model.BizTypeName))
            return (false, 400, OmniChannelBizErr.Mst_BizType_Get, "BizType và BizTypeName bắt buộc.", null);
        var bt = model.BizType.Trim();
        if (await db.MstBizTypes.AnyAsync(x => x.BizType == bt))
            return (false, 409, OmniChannelBizErr.Mst_BizType_CheckDB_BizTypeExist, $"BizType '{bt}' đã tồn tại.", null);
        var row = new MstBizType { BizType = bt, BizTypeName = model.BizTypeName.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = NowStr(), LogLUBy = user, ModuleScope = model.ModuleScope?.Trim(), DefaultWorkflowCode = model.DefaultWorkflowCode?.Trim(), SlaEnabled = model.SlaEnabled, SortOrder = model.SortOrder, Description = model.Description?.Trim() };
        db.MstBizTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo BizType '{bt}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizType? Data)> UpdateBizTypeAsync(string bizType, MstBizTypeUpdateReq req, string user)
    {
        var bt = bizType?.Trim() ?? "";
        var item = await db.MstBizTypes.FirstOrDefaultAsync(x => x.BizType == bt);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_BizType_CheckDB_BizTypeNotFound, $"Không tìm thấy BizType '{bt}'.", null);
        if (req.BizTypeName != null) item.BizTypeName = req.BizTypeName.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.ModuleScope != null) item.ModuleScope = req.ModuleScope.Trim();
        if (req.DefaultWorkflowCode != null) item.DefaultWorkflowCode = req.DefaultWorkflowCode.Trim();
        if (req.SlaEnabled.HasValue) item.SlaEnabled = req.SlaEnabled.Value;
        if (req.SortOrder.HasValue) item.SortOrder = req.SortOrder.Value;
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật BizType '{bt}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizTypeAsync(string bizType)
    {
        var bt = bizType?.Trim() ?? "";
        var item = await db.MstBizTypes.FirstOrDefaultAsync(x => x.BizType == bt);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_BizType_CheckDB_BizTypeNotFound, $"Không tìm thấy BizType '{bt}'.");
        db.MstBizTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa BizType '{bt}'.");
    }

    public async Task<List<MstBizColumn>> ListBizColumnsAsync(string? bizType = null, string? keyword = null)
    {
        var q = db.MstBizColumns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(bizType)) { var b = bizType.Trim(); q = q.Where(x => x.BizType == b); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.BizCol, pat, "\\") || EF.Functions.Like(x.BizColName, pat, "\\"));
        }
        return await q.OrderBy(x => x.BizType).ThenBy(x => x.BizCol).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizColumn? Data)> CreateBizColumnAsync(MstBizColumn model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BizType) || string.IsNullOrWhiteSpace(model.BizCol) || string.IsNullOrWhiteSpace(model.BizColName))
            return (false, 400, OmniChannelBizErr.Mst_BizColumn_Get, "BizType, BizCol và BizColName bắt buộc.", null);
        var bt = model.BizType.Trim();
        var bc = model.BizCol.Trim();
        if (await db.MstBizColumns.AnyAsync(x => x.BizType == bt && x.BizCol == bc))
            return (false, 409, OmniChannelBizErr.Mst_BizColumn_CheckDB_BizColumnExist, $"BizColumn '{bt}.{bc}' đã tồn tại.", null);
        var row = new MstBizColumn
        {
            BizType = bt,
            BizCol = bc,
            BizColType = model.BizColType?.Trim() ?? "TEXT",
            BizColName = model.BizColName.Trim(),
            CountryCode = model.CountryCode?.Trim() ?? "VN",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstBizColumns.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo BizColumn '{bt}.{bc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBizColumn? Data)> UpdateBizColumnAsync(string bizType, string bizCol, MstBizColumnUpdateReq req, string user)
    {
        var bt = bizType?.Trim() ?? "";
        var bc = bizCol?.Trim() ?? "";
        var item = await db.MstBizColumns.FirstOrDefaultAsync(x => x.BizType == bt && x.BizCol == bc);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_BizColumn_CheckDB_BizColumnNotFound, $"Không tìm thấy BizColumn '{bt}.{bc}'.", null);
        if (req.BizColType != null) item.BizColType = req.BizColType.Trim();
        if (req.BizColName != null) item.BizColName = req.BizColName.Trim();
        if (req.CountryCode != null) item.CountryCode = req.CountryCode.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật BizColumn '{bt}.{bc}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizColumnAsync(string bizType, string bizCol)
    {
        var bt = bizType?.Trim() ?? "";
        var bc = bizCol?.Trim() ?? "";
        var item = await db.MstBizColumns.FirstOrDefaultAsync(x => x.BizType == bt && x.BizCol == bc);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_BizColumn_CheckDB_BizColumnNotFound, $"Không tìm thấy BizColumn '{bt}.{bc}'.");
        db.MstBizColumns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa BizColumn '{bt}.{bc}'.");
    }

    public async Task<List<MstChannelEmailConfig>> ListChannelEmailConfigsAsync(string? mailFrom = null)
    {
        var q = db.MstChannelEmailConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(mailFrom)) { var m = mailFrom.Trim(); q = q.Where(x => x.MailFrom == m); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelEmailConfig? Data)> SaveChannelEmailConfigAsync(MstChannelEmailConfig model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.MailFrom) || string.IsNullOrWhiteSpace(model.MailTo))
            return (false, 400, OmniChannelBizErr.Mst_ChannelEmailConfig_Save_InvalidInput, "MailFrom và MailTo bắt buộc.", null);
        var row = new MstChannelEmailConfig
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            MailFrom = model.MailFrom.Trim(),
            MailTo = model.MailTo.Trim(),
            FlagIsDelete = model.FlagIsDelete == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstChannelEmailConfigs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cấu hình Email '{row.MailFrom}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelEmailConfig? Data)> UpdateChannelEmailConfigAsync(int id, MstChannelEmailConfigUpdateReq req, string user)
    {
        var item = await db.MstChannelEmailConfigs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_ChannelEmailConfig_CheckDB_ChannelEmailConfigNotFound, $"Không tìm thấy Email config #{id}.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.MailTo != null) item.MailTo = req.MailTo.Trim();
        if (req.FlagIsDelete is "0" or "1") item.FlagIsDelete = req.FlagIsDelete;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Email config #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteChannelEmailConfigAsync(int id)
    {
        var item = await db.MstChannelEmailConfigs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_ChannelEmailConfig_CheckDB_ChannelEmailConfigNotFound, $"Không tìm thấy Email config #{id}.");
        db.MstChannelEmailConfigs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Email config #{id}.");
    }

    public async Task<List<MstChannelSms>> ListChannelSmsAsync(string? code = null)
    {
        var q = db.MstChannelSmses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.ChannelSMSCode == c); }
        return await q.OrderBy(x => x.ChannelSMSCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelSms? Data)> CreateChannelSmsAsync(MstChannelSms model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ChannelSMSCode) || string.IsNullOrWhiteSpace(model.BrandName))
            return (false, 400, OmniChannelBizErr.Mst_ChannelSMS_Get, "ChannelSMSCode và BrandName bắt buộc.", null);
        var code = model.ChannelSMSCode.Trim();
        if (await db.MstChannelSmses.AnyAsync(x => x.ChannelSMSCode == code))
            return (false, 409, OmniChannelBizErr.Mst_ChannelSMS_Get, $"ChannelSMS '{code}' đã tồn tại.", null);
        var row = new MstChannelSms
        {
            ChannelSMSCode = code,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            BrandName = model.BrandName.Trim(),
            Provider = model.Provider?.Trim() ?? "VIETTEL",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstChannelSmses.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo kênh SMS '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstChannelSms? Data)> UpdateChannelSmsAsync(string code, MstChannelSmsUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstChannelSmses.FirstOrDefaultAsync(x => x.ChannelSMSCode == c);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_Channel_Save_Mst_ChannelSMSNotFound, $"Không tìm thấy kênh SMS '{c}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.BrandName != null) item.BrandName = req.BrandName.Trim();
        if (req.Provider != null) item.Provider = req.Provider.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật kênh SMS '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteChannelSmsAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstChannelSmses.FirstOrDefaultAsync(x => x.ChannelSMSCode == c);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_Channel_Save_Mst_ChannelSMSNotFound, $"Không tìm thấy kênh SMS '{c}'.");
        db.MstChannelSmses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa kênh SMS '{c}'.");
    }

    public async Task<List<MstSourceData>> ListSourceDatasAsync(string? sourceDataType = null, string? keyword = null)
    {
        var q = db.MstSourceDatas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(sourceDataType)) { var t = sourceDataType.Trim(); q = q.Where(x => x.SourceDataType == t); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SourceDataCode, pat, "\\") || EF.Functions.Like(x.SourceDataName, pat, "\\"));
        }
        return await q.OrderBy(x => x.SourceDataCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSourceData? Data)> CreateSourceDataAsync(MstSourceData model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SourceDataCode))
            return (false, 400, OmniChannelBizErr.Mst_SourceData_Create_InvalidSourceDataCode, "SourceDataCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.SourceDataName))
            return (false, 400, OmniChannelBizErr.Mst_SourceData_Create_InvalidSourceDataName, "SourceDataName bắt buộc.", null);
        var code = model.SourceDataCode.Trim();
        if (await db.MstSourceDatas.AnyAsync(x => x.SourceDataCode == code))
            return (false, 409, OmniChannelBizErr.Mst_SourceData_CheckDB_SourceDataExist, $"SourceData '{code}' đã tồn tại.", null);
        var row = new MstSourceData
        {
            SourceDataType = model.SourceDataType?.Trim() ?? "SYSTEM",
            SourceDataCode = code,
            SourceDataName = model.SourceDataName.Trim(),
            CountryCode = model.CountryCode?.Trim() ?? "VN",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSourceDatas.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo SourceData '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSourceData? Data)> UpdateSourceDataAsync(string code, MstSourceDataUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstSourceDatas.FirstOrDefaultAsync(x => x.SourceDataCode == c);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_SourceData_CheckDB_SourceDataNotFound, $"Không tìm thấy SourceData '{c}'.", null);
        if (req.SourceDataType != null) item.SourceDataType = req.SourceDataType.Trim();
        if (req.SourceDataName != null) item.SourceDataName = req.SourceDataName.Trim();
        if (req.CountryCode != null) item.CountryCode = req.CountryCode.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật SourceData '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceDataAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstSourceDatas.FirstOrDefaultAsync(x => x.SourceDataCode == c);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_SourceData_CheckDB_SourceDataNotFound, $"Không tìm thấy SourceData '{c}'.");
        db.MstSourceDatas.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa SourceData '{c}'.");
    }

    public async Task<List<MstParamSubmissFormType>> ListParamFormTypesAsync(string? paramSfType = null)
    {
        var q = db.MstParamSubmissFormTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paramSfType)) { var t = paramSfType.Trim(); q = q.Where(x => x.ParamSFType == t); }
        return await q.OrderBy(x => x.ParamSFType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissFormType? Data)> CreateParamFormTypeAsync(MstParamSubmissFormType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ParamSFType))
            return (false, 400, OmniChannelBizErr.Mst_ParamSubmissFormType_Create_InvalidParamSubmissFormTypeCode, "ParamSFType bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.ParamSFTypeName))
            return (false, 400, OmniChannelBizErr.Mst_ParamSubmissFormType_Create_InvalidParamSubmissFormTypeName, "ParamSFTypeName bắt buộc.", null);
        var code = model.ParamSFType.Trim();
        if (await db.MstParamSubmissFormTypes.AnyAsync(x => x.ParamSFType == code))
            return (false, 409, OmniChannelBizErr.Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeExist, $"ParamSFType '{code}' đã tồn tại.", null);
        var row = new MstParamSubmissFormType
        {
            ParamSFType = code,
            ParamSFTypeName = model.ParamSFTypeName.Trim(),
            CountryCode = model.CountryCode?.Trim() ?? "VN",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            ChannelScope = model.ChannelScope?.Trim(),
            SupportDynamicToken = model.SupportDynamicToken,
            MaxVariables = model.MaxVariables,
            Description = model.Description?.Trim()
        };
        db.MstParamSubmissFormTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ParamSFType '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissFormType? Data)> UpdateParamFormTypeAsync(string paramSfType, MstParamSubmissFormTypeUpdateReq req, string user)
    {
        var t = paramSfType?.Trim() ?? "";
        var item = await db.MstParamSubmissFormTypes.FirstOrDefaultAsync(x => x.ParamSFType == t);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeNotFound, $"Không tìm thấy ParamSFType '{t}'.", null);
        if (req.ParamSFTypeName != null) item.ParamSFTypeName = req.ParamSFTypeName.Trim();
        if (req.CountryCode != null) item.CountryCode = req.CountryCode.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.ChannelScope != null) item.ChannelScope = req.ChannelScope.Trim();
        if (req.SupportDynamicToken.HasValue) item.SupportDynamicToken = req.SupportDynamicToken.Value;
        if (req.MaxVariables.HasValue) item.MaxVariables = req.MaxVariables.Value;
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ParamSFType '{t}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteParamFormTypeAsync(string paramSfType)
    {
        var t = paramSfType?.Trim() ?? "";
        var item = await db.MstParamSubmissFormTypes.FirstOrDefaultAsync(x => x.ParamSFType == t);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_ParamSubmissFormType_CheckDB_ParamSubmissFormTypeNotFound, $"Không tìm thấy ParamSFType '{t}'.");
        db.MstParamSubmissFormTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ParamSFType '{t}'.");
    }

    public async Task<(List<MstParamSubmissForm> Items, int Total, int Page, int PageSize)> SearchParamFormsAsync(string? paramSfType = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstParamSubmissForms.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paramSfType)) { var t = paramSfType.Trim(); q = q.Where(x => x.ParamSFType == t); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.ParamSFCode, pat, "\\") || EF.Functions.Like(x.ParamSFName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ParamSFCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissForm? Data)> CreateParamFormAsync(MstParamSubmissForm model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ParamSFCode))
            return (false, 400, OmniChannelBizErr.Mst_ParamSubmissForm_Save_InvalidParamSubmissFormCode, "ParamSFCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.ParamSFName))
            return (false, 400, OmniChannelBizErr.Mst_ParamSubmissForm_Save_InvalidParamSubmissFormName, "ParamSFName bắt buộc.", null);
        var code = model.ParamSFCode.Trim();
        if (await db.MstParamSubmissForms.AnyAsync(x => x.ParamSFCode == code))
            return (false, 409, OmniChannelBizErr.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormExist, $"ParamSFCode '{code}' đã tồn tại.", null);
        var row = new MstParamSubmissForm
        {
            ParamSFCode = code,
            ParamSFType = model.ParamSFType?.Trim() ?? "COMMON",
            ParamSFName = model.ParamSFName.Trim(),
            ParamSFValue = model.ParamSFValue?.Trim(),
            SourceDataType = model.SourceDataType?.Trim(),
            CountryCode = model.CountryCode?.Trim() ?? "VN",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstParamSubmissForms.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ParamSubmissForm '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamSubmissForm? Data)> UpdateParamFormAsync(string paramSfCode, MstParamSubmissFormUpdateReq req, string user)
    {
        var c = paramSfCode?.Trim() ?? "";
        var item = await db.MstParamSubmissForms.FirstOrDefaultAsync(x => x.ParamSFCode == c);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormNotFound, $"Không tìm thấy ParamSubmissForm '{c}'.", null);
        if (req.ParamSFType != null) item.ParamSFType = req.ParamSFType.Trim();
        if (req.ParamSFName != null) item.ParamSFName = req.ParamSFName.Trim();
        if (req.ParamSFValue != null) item.ParamSFValue = req.ParamSFValue.Trim();
        if (req.SourceDataType != null) item.SourceDataType = req.SourceDataType.Trim();
        if (req.CountryCode != null) item.CountryCode = req.CountryCode.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ParamSubmissForm '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteParamFormAsync(string paramSfCode)
    {
        var c = paramSfCode?.Trim() ?? "";
        var item = await db.MstParamSubmissForms.FirstOrDefaultAsync(x => x.ParamSFCode == c);
        if (item == null) return (false, 404, OmniChannelBizErr.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormNotFound, $"Không tìm thấy ParamSubmissForm '{c}'.");
        db.MstParamSubmissForms.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ParamSubmissForm '{c}'.");
    }
}
