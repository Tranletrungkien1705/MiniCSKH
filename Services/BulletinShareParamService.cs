using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstBulletinTypeUpdateReq(string? BulletinTypeName = null, string? FlagActive = null, string? PriorityLevel = null, string? TargetAudience = null, bool? RequireAck = null, int? RetentionDays = null, string? Description = null);
public record MstCateShareTypeUpdateReq(string? CateShareTypeName = null, string? Remark = null, string? FlagActive = null, int? OrderIdx = null);
public record MstParamPrivateUpdateReq(string? ParamValue = null, string? NetworkID = null, string? ParamGroup = null, string? DataType = null, string? DefaultValue = null, bool? IsSecret = null, string? Description = null, string? FlagActive = null);

public interface IBulletinShareParamService
{
    Task<List<MstBulletinType>> ListBulletinTypesAsync(string? bulletinType = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBulletinType? Data)> CreateBulletinTypeAsync(MstBulletinType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBulletinType? Data)> UpdateBulletinTypeAsync(string bulletinType, MstBulletinTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBulletinTypeAsync(string bulletinType);

    Task<List<MstCateShareType>> ListCateShareTypesAsync(string? cateShareType = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCateShareType? Data)> CreateCateShareTypeAsync(MstCateShareType model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCateShareType? Data)> UpdateCateShareTypeAsync(string cateShareType, MstCateShareTypeUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCateShareTypeAsync(string cateShareType);

    Task<List<MstAudioAnalysisTypeSearch>> ListAudioAnalysisSearchesAsync(string? audioAnalysisType = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAudioAnalysisTypeSearch? Data)> CreateAudioAnalysisSearchAsync(MstAudioAnalysisTypeSearch model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAudioAnalysisSearchAsync(int id);

    Task<List<MstParamPrivate>> ListParamsPrivateAsync(string? paramCode = null, string? networkId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamPrivate? Data)> UpsertParamPrivateAsync(MstParamPrivate model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteParamPrivateAsync(string paramCode);
}

public class BulletinShareParamService(AppDbContext db) : IBulletinShareParamService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstBulletinType>> ListBulletinTypesAsync(string? bulletinType = null, string? flagActive = null)
    {
        var q = db.MstBulletinTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(bulletinType)) { var b = bulletinType.Trim(); q = q.Where(x => x.BulletinType == b); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBulletinType? Data)> CreateBulletinTypeAsync(MstBulletinType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BulletinType) || string.IsNullOrWhiteSpace(model.BulletinTypeName))
            return (false, 400, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, "BulletinType và BulletinTypeName không được trống.", null);
        var b = model.BulletinType.Trim();
        if (await db.MstBulletinTypes.AnyAsync(x => x.BulletinType == b))
            return (false, 409, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeExist, $"Loại bản tin '{b}' đã tồn tại.", null);
        var row = new MstBulletinType
        {
            BulletinType = b,
            BulletinTypeName = model.BulletinTypeName.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            PriorityLevel = model.PriorityLevel?.Trim(),
            TargetAudience = model.TargetAudience?.Trim(),
            RequireAck = model.RequireAck,
            RetentionDays = model.RetentionDays,
            Description = model.Description?.Trim()
        };
        db.MstBulletinTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo loại bản tin '{b}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBulletinType? Data)> UpdateBulletinTypeAsync(string bulletinType, MstBulletinTypeUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(bulletinType))
            return (false, 400, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, "Thiếu BulletinType.", null);
        var b = bulletinType.Trim();
        var item = await db.MstBulletinTypes.FirstOrDefaultAsync(x => x.BulletinType == b);
        if (item == null) return (false, 404, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, $"Không tìm thấy loại bản tin '{b}'.", null);
        if (req.BulletinTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.BulletinTypeName))
                return (false, 400, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, "BulletinTypeName không được rỗng.", null);
            item.BulletinTypeName = req.BulletinTypeName.Trim();
        }
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.PriorityLevel != null) item.PriorityLevel = req.PriorityLevel.Trim();
        if (req.TargetAudience != null) item.TargetAudience = req.TargetAudience.Trim();
        if (req.RequireAck.HasValue) item.RequireAck = req.RequireAck.Value;
        if (req.RetentionDays.HasValue) item.RetentionDays = req.RetentionDays.Value;
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật loại bản tin '{b}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBulletinTypeAsync(string bulletinType)
    {
        if (string.IsNullOrWhiteSpace(bulletinType))
            return (false, 400, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, "Thiếu BulletinType.");
        var b = bulletinType.Trim();
        var item = await db.MstBulletinTypes.FirstOrDefaultAsync(x => x.BulletinType == b);
        if (item == null) return (false, 404, BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, $"Không tìm thấy loại bản tin '{b}'.");
        db.MstBulletinTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa loại bản tin '{b}'.");
    }

    public async Task<List<MstCateShareType>> ListCateShareTypesAsync(string? cateShareType = null, string? flagActive = null)
    {
        var q = db.MstCateShareTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(cateShareType)) { var c = cateShareType.Trim(); q = q.Where(x => x.CateShareType == c); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.OrderIdx).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCateShareType? Data)> CreateCateShareTypeAsync(MstCateShareType model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CateShareType) || string.IsNullOrWhiteSpace(model.CateShareTypeName))
            return (false, 400, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeNotFound, "CateShareType và CateShareTypeName không được trống.", null);
        var c = model.CateShareType.Trim();
        if (await db.MstCateShareTypes.AnyAsync(x => x.CateShareType == c))
            return (false, 409, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeExist, $"Kiểu chia sẻ '{c}' đã tồn tại.", null);
        var row = new MstCateShareType
        {
            CateShareType = c,
            CateShareTypeName = model.CateShareTypeName.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            OrderIdx = model.OrderIdx
        };
        db.MstCateShareTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo kiểu chia sẻ '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCateShareType? Data)> UpdateCateShareTypeAsync(string cateShareType, MstCateShareTypeUpdateReq req)
    {
        if (string.IsNullOrWhiteSpace(cateShareType))
            return (false, 400, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeNotFound, "Thiếu CateShareType.", null);
        var c = cateShareType.Trim();
        var item = await db.MstCateShareTypes.FirstOrDefaultAsync(x => x.CateShareType == c);
        if (item == null) return (false, 404, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeNotFound, $"Không tìm thấy kiểu chia sẻ '{c}'.", null);
        if (req.CateShareTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CateShareTypeName))
                return (false, 400, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeNotFound, "CateShareTypeName không được rỗng.", null);
            item.CateShareTypeName = req.CateShareTypeName.Trim();
        }
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.OrderIdx.HasValue) item.OrderIdx = req.OrderIdx.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật kiểu chia sẻ '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCateShareTypeAsync(string cateShareType)
    {
        if (string.IsNullOrWhiteSpace(cateShareType))
            return (false, 400, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeNotFound, "Thiếu CateShareType.");
        var c = cateShareType.Trim();
        var item = await db.MstCateShareTypes.FirstOrDefaultAsync(x => x.CateShareType == c);
        if (item == null) return (false, 404, BulletinShareParamErr.Mst_CateShareType_CheckDB_CateShareTypeNotFound, $"Không tìm thấy kiểu chia sẻ '{c}'.");
        db.MstCateShareTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa kiểu chia sẻ '{c}'.");
    }

    public async Task<List<MstAudioAnalysisTypeSearch>> ListAudioAnalysisSearchesAsync(string? audioAnalysisType = null, string? keyword = null)
    {
        var q = db.MstAudioAnalysisTypeSearches.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(audioAnalysisType)) { var a = audioAnalysisType.Trim(); q = q.Where(x => x.AudioAnalysisType == a); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => x.KeyWord != null && EF.Functions.Like(x.KeyWord, pat)); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAudioAnalysisTypeSearch? Data)> CreateAudioAnalysisSearchAsync(MstAudioAnalysisTypeSearch model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.AudioAnalysisType))
            return (false, 400, BulletinShareParamErr.Rpt_CallAnalysis_BySoundValue, "AudioAnalysisType không được trống.", null);
        var row = new MstAudioAnalysisTypeSearch
        {
            AudioAnalysisType = model.AudioAnalysisType.Trim(),
            ListAudioAnalysisType = model.ListAudioAnalysisType?.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            MST = model.MST?.Trim(),
            KeyWord = model.KeyWord?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            FromDate = model.FromDate?.Trim(),
            ToDate = model.ToDate?.Trim(),
            Ft_PageIndex = Math.Max(0, model.Ft_PageIndex),
            Ft_PageSize = model.Ft_PageSize <= 0 ? 20 : model.Ft_PageSize,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstAudioAnalysisTypeSearches.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu tiêu chí phân tích âm thanh '{row.AudioAnalysisType}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAudioAnalysisSearchAsync(int id)
    {
        var item = await db.MstAudioAnalysisTypeSearches.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, BulletinShareParamErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy bản ghi #{id}.");
        db.MstAudioAnalysisTypeSearches.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bản ghi #{id}.");
    }

    public async Task<List<MstParamPrivate>> ListParamsPrivateAsync(string? paramCode = null, string? networkId = null)
    {
        var q = db.MstParamPrivates.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paramCode)) { var p = paramCode.Trim(); q = q.Where(x => x.ParamCode == p); }
        if (!string.IsNullOrWhiteSpace(networkId)) { var n = networkId.Trim(); q = q.Where(x => x.NetworkID == n); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstParamPrivate? Data)> UpsertParamPrivateAsync(MstParamPrivate model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ParamCode))
            return (false, 400, BulletinShareParamErr.Mst_ParamPrivate_CheckDB_ParamCodeNotFound, "ParamCode không được trống.", null);
        var p = model.ParamCode.Trim();
        var item = await db.MstParamPrivates.FirstOrDefaultAsync(x => x.ParamCode == p);
        var now = NowStr();
        if (item == null)
        {
            item = new MstParamPrivate
            {
                ParamCode = p,
                NetworkID = model.NetworkID?.Trim() ?? "NW_DEFAULT",
                ParamValue = model.ParamValue?.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = user,
                ParamGroup = model.ParamGroup?.Trim(),
                DataType = model.DataType?.Trim(),
                DefaultValue = model.DefaultValue?.Trim(),
                IsSecret = model.IsSecret,
                Description = model.Description?.Trim(),
                FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim()
            };
            db.MstParamPrivates.Add(item);
        }
        else
        {
            if (model.NetworkID != null) item.NetworkID = model.NetworkID.Trim();
            if (model.ParamValue != null) item.ParamValue = model.ParamValue.Trim();
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu tham số riêng '{p}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteParamPrivateAsync(string paramCode)
    {
        if (string.IsNullOrWhiteSpace(paramCode))
            return (false, 400, BulletinShareParamErr.Mst_ParamPrivate_CheckDB_ParamCodeNotFound, "Thiếu ParamCode.");
        var p = paramCode.Trim();
        var item = await db.MstParamPrivates.FirstOrDefaultAsync(x => x.ParamCode == p);
        if (item == null) return (false, 404, BulletinShareParamErr.Mst_ParamPrivate_CheckDB_ParamCodeNotFound, $"Không tìm thấy tham số '{p}'.");
        db.MstParamPrivates.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa tham số '{p}'.");
    }
}
