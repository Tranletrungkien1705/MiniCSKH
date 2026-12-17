using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSvMstOaUpdateReq(
    string? OAName = null,
    string? NetworkID = null,
    string? SrcOrgID = null,
    string? CoreAddr = null,
    string? PingAddr = null,
    string? XSysAddr = null,
    string? WSUrlAddr = null,
    string? DBUrlAddr = null,
    string? FlagActive = null);

public record ZaloOaConfigUpdateReq(
    string? Name = null,
    string? AccessToken = null,
    string? Image = null,
    string? Detail = null,
    bool? IsActive = null);

public record ZaloTemplateDtlUpdateReq(
    string? TemplateName = null,
    string? Status = null,
    string? ListParamsJson = null,
    int? Timeout = null,
    string? PreviewUrl = null,
    string? TemplateQuality = null,
    string? TemplateTag = null,
    decimal? Price = null,
    string? ApplyTemplateQuota = null);

public interface IZaloOaChannelService
{
    Task<List<MstSvMstOa>> ListMstSvOasAsync(string? oaId = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstOa? Data)> CreateMstSvOaAsync(MstSvMstOa model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstOa? Data)> UpdateMstSvOaAsync(string oaId, MstSvMstOaUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMstSvOaAsync(string oaId);

    Task<List<ZaloAccount>> ListZaloAccountsAsync(string? userId = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloAccount? Data)> CreateZaloAccountAsync(ZaloAccount model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteZaloAccountAsync(string userId);

    Task<List<ZaloOaConfig>> ListZaloOaConfigsAsync(string? zaloId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloOaConfig? Data)> CreateZaloOaConfigAsync(ZaloOaConfig model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloOaConfig? Data)> UpdateZaloOaConfigAsync(string zaloId, ZaloOaConfigUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteZaloOaConfigAsync(string zaloId);

    Task<List<ZaloTemplateDtlRec>> ListTemplatesAsync(string? templateId = null, string? status = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloTemplateDtlRec? Data)> CreateTemplateAsync(ZaloTemplateDtlRec model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloTemplateDtlRec? Data)> UpdateTemplateAsync(string templateId, ZaloTemplateDtlUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTemplateAsync(string templateId);

    Task<List<MstImagePrivateConfig>> ListImageConfigsAsync(string? networkId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstImagePrivateConfig? Data)> UpsertImageConfigAsync(MstImagePrivateConfig model);
}

public class ZaloOaChannelService(AppDbContext db) : IZaloOaChannelService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstSvMstOa>> ListMstSvOasAsync(string? oaId = null, string? flagActive = null)
    {
        var q = db.MstSvMstOas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(oaId)) { var id = oaId.Trim(); q = q.Where(x => x.OAID == id); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.OAID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstOa? Data)> CreateMstSvOaAsync(MstSvMstOa model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.OAID) || string.IsNullOrWhiteSpace(model.OAName))
            return (false, 400, ZaloOaChannelErr.MstSv_Mst_OA_GetByOAIDX, "OAID và OAName không được trống.", null);
        var id = model.OAID.Trim();
        if (await db.MstSvMstOas.AnyAsync(x => x.OAID == id))
            return (false, 409, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDExist, $"OA '{id}' đã tồn tại.", null);

        var row = new MstSvMstOa
        {
            OAID = id,
            OAName = model.OAName.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CoreAddr = model.CoreAddr?.Trim(),
            PingAddr = model.PingAddr?.Trim(),
            XSysAddr = model.XSysAddr?.Trim(),
            WSUrlAddr = model.WSUrlAddr?.Trim(),
            DBUrlAddr = model.DBUrlAddr?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSvMstOas.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo NSGate OA '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstOa? Data)> UpdateMstSvOaAsync(string oaId, MstSvMstOaUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(oaId))
            return (false, 400, ZaloOaChannelErr.MstSv_Mst_OA_GetByOAIDX, "Thiếu OAID.", null);
        var id = oaId.Trim();
        var item = await db.MstSvMstOas.FirstOrDefaultAsync(x => x.OAID == id);
        if (item == null)
            return (false, 404, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, $"Không tìm thấy OA '{id}'.", null);

        if (req.OAName != null) item.OAName = req.OAName.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.CoreAddr != null) item.CoreAddr = req.CoreAddr.Trim();
        if (req.PingAddr != null) item.PingAddr = req.PingAddr.Trim();
        if (req.XSysAddr != null) item.XSysAddr = req.XSysAddr.Trim();
        if (req.WSUrlAddr != null) item.WSUrlAddr = req.WSUrlAddr.Trim();
        if (req.DBUrlAddr != null) item.DBUrlAddr = req.DBUrlAddr.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OA '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMstSvOaAsync(string oaId)
    {
        var id = oaId?.Trim() ?? "";
        var item = await db.MstSvMstOas.FirstOrDefaultAsync(x => x.OAID == id);
        if (item == null) return (false, 404, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, $"Không tìm thấy OA '{id}'.");
        db.MstSvMstOas.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OA '{id}'.");
    }

    public async Task<List<ZaloAccount>> ListZaloAccountsAsync(string? userId = null, string? keyword = null)
    {
        var q = db.ZaloAccounts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userId)) { var id = userId.Trim(); q = q.Where(x => x.User_id == id); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => EF.Functions.Like(x.User_id, pat, "\\") || EF.Functions.Like(x.Display_name, pat, "\\")); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloAccount? Data)> CreateZaloAccountAsync(ZaloAccount model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.User_id) || string.IsNullOrWhiteSpace(model.Display_name))
            return (false, 400, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, "User_id và Display_name bắt buộc.", null);
        var uid = model.User_id.Trim();
        if (await db.ZaloAccounts.AnyAsync(x => x.User_id == uid))
            return (false, 409, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDExist, $"Zalo Account '{uid}' đã tồn tại.", null);

        var row = new ZaloAccount
        {
            User_id = uid,
            User_id_by_app = model.User_id_by_app?.Trim(),
            Avatar = model.Avatar?.Trim(),
            User_gender = model.User_gender?.Trim(),
            Display_name = model.Display_name.Trim(),
            Birth_date = model.Birth_date?.Trim(),
            Isfollow = string.IsNullOrWhiteSpace(model.Isfollow) ? "1" : model.Isfollow.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.ZaloAccounts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Zalo Account '{uid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteZaloAccountAsync(string userId)
    {
        var uid = userId?.Trim() ?? "";
        var item = await db.ZaloAccounts.FirstOrDefaultAsync(x => x.User_id == uid);
        if (item == null) return (false, 404, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, $"Không tìm thấy Zalo Account '{uid}'.");
        db.ZaloAccounts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Zalo Account '{uid}'.");
    }

    public async Task<List<ZaloOaConfig>> ListZaloOaConfigsAsync(string? zaloId = null)
    {
        var q = db.ZaloOaConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(zaloId)) { var id = zaloId.Trim(); q = q.Where(x => x.ZaloId == id); }
        return await q.OrderBy(x => x.ZaloId).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloOaConfig? Data)> CreateZaloOaConfigAsync(ZaloOaConfig model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ZaloId) || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, "ZaloId và Name bắt buộc.", null);
        var zid = model.ZaloId.Trim();
        if (await db.ZaloOaConfigs.AnyAsync(x => x.ZaloId == zid))
            return (false, 409, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDExist, $"Kênh ZaloOA '{zid}' đã tồn tại.", null);

        var row = new ZaloOaConfig
        {
            SrcZaloOaId = model.SrcZaloOaId > 0 ? model.SrcZaloOaId : DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            SrcOrgID = model.SrcOrgID > 0 ? model.SrcOrgID : 1,
            ZaloId = zid,
            AccessToken = model.AccessToken?.Trim(),
            Name = model.Name.Trim(),
            Image = model.Image?.Trim(),
            Detail = model.Detail?.Trim(),
            IsActive = model.IsActive
        };
        db.ZaloOaConfigs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo kênh ZaloOA '{zid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloOaConfig? Data)> UpdateZaloOaConfigAsync(string zaloId, ZaloOaConfigUpdateReq req)
    {
        var zid = zaloId?.Trim() ?? "";
        var item = await db.ZaloOaConfigs.FirstOrDefaultAsync(x => x.ZaloId == zid);
        if (item == null) return (false, 404, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, $"Không tìm thấy kênh ZaloOA '{zid}'.", null);

        if (req.Name != null) item.Name = req.Name.Trim();
        if (req.AccessToken != null) item.AccessToken = req.AccessToken.Trim();
        if (req.Image != null) item.Image = req.Image.Trim();
        if (req.Detail != null) item.Detail = req.Detail.Trim();
        if (req.IsActive.HasValue) item.IsActive = req.IsActive.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật kênh ZaloOA '{zid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteZaloOaConfigAsync(string zaloId)
    {
        var zid = zaloId?.Trim() ?? "";
        var item = await db.ZaloOaConfigs.FirstOrDefaultAsync(x => x.ZaloId == zid);
        if (item == null) return (false, 404, ZaloOaChannelErr.Mst_ChannelZalo_CheckDB_OrgIDNotFound, $"Không tìm thấy kênh ZaloOA '{zid}'.");
        db.ZaloOaConfigs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa kênh ZaloOA '{zid}'.");
    }

    public async Task<List<ZaloTemplateDtlRec>> ListTemplatesAsync(string? templateId = null, string? status = null)
    {
        var q = db.ZaloTemplateDtls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(templateId)) { var id = templateId.Trim(); q = q.Where(x => x.TemplateId == id); }
        if (!string.IsNullOrWhiteSpace(status)) { var st = status.Trim(); q = q.Where(x => x.Status == st); }
        return await q.OrderBy(x => x.TemplateId).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloTemplateDtlRec? Data)> CreateTemplateAsync(ZaloTemplateDtlRec model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TemplateId) || string.IsNullOrWhiteSpace(model.TemplateName))
            return (false, 400, ZaloOaChannelErr.Cpn_ZaloCampaign_Add_InvalidIDZNS, "TemplateId và TemplateName bắt buộc.", null);
        var tid = model.TemplateId.Trim();
        if (await db.ZaloTemplateDtls.AnyAsync(x => x.TemplateId == tid))
            return (false, 409, ZaloOaChannelErr.Cpn_ZaloCampaign_Add_InvalidIDZNS, $"Zalo Template '{tid}' đã tồn tại.", null);

        var row = new ZaloTemplateDtlRec
        {
            TemplateId = tid,
            TemplateName = model.TemplateName.Trim(),
            Status = string.IsNullOrWhiteSpace(model.Status) ? "ENABLE" : model.Status.Trim(),
            ListParamsJson = model.ListParamsJson,
            Timeout = Math.Max(0, model.Timeout),
            PreviewUrl = model.PreviewUrl?.Trim(),
            TemplateQuality = model.TemplateQuality?.Trim(),
            TemplateTag = model.TemplateTag?.Trim(),
            Price = Math.Max(0, model.Price),
            ApplyTemplateQuota = model.ApplyTemplateQuota?.Trim()
        };
        db.ZaloTemplateDtls.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Zalo Template '{tid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloTemplateDtlRec? Data)> UpdateTemplateAsync(string templateId, ZaloTemplateDtlUpdateReq req)
    {
        var tid = templateId?.Trim() ?? "";
        var item = await db.ZaloTemplateDtls.FirstOrDefaultAsync(x => x.TemplateId == tid);
        if (item == null) return (false, 404, ZaloOaChannelErr.Cpn_ZaloCampaign_Add_InvalidIDZNS, $"Không tìm thấy Zalo Template '{tid}'.", null);

        if (req.TemplateName != null) item.TemplateName = req.TemplateName.Trim();
        if (req.Status != null) item.Status = req.Status.Trim();
        if (req.ListParamsJson != null) item.ListParamsJson = req.ListParamsJson; // Anti-wipe: giữ nguyên nếu null
        if (req.Timeout.HasValue) item.Timeout = Math.Max(0, req.Timeout.Value);
        if (req.PreviewUrl != null) item.PreviewUrl = req.PreviewUrl.Trim();
        if (req.TemplateQuality != null) item.TemplateQuality = req.TemplateQuality.Trim();
        if (req.TemplateTag != null) item.TemplateTag = req.TemplateTag.Trim();
        if (req.Price.HasValue) item.Price = Math.Max(0, req.Price.Value);
        if (req.ApplyTemplateQuota != null) item.ApplyTemplateQuota = req.ApplyTemplateQuota.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Zalo Template '{tid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTemplateAsync(string templateId)
    {
        var tid = templateId?.Trim() ?? "";
        var item = await db.ZaloTemplateDtls.FirstOrDefaultAsync(x => x.TemplateId == tid);
        if (item == null) return (false, 404, ZaloOaChannelErr.Cpn_ZaloCampaign_Add_InvalidIDZNS, $"Không tìm thấy Zalo Template '{tid}'.");
        db.ZaloTemplateDtls.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Zalo Template '{tid}'.");
    }

    public async Task<List<MstImagePrivateConfig>> ListImageConfigsAsync(string? networkId = null)
    {
        var q = db.MstImagePrivateConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(networkId)) { var nw = networkId.Trim(); q = q.Where(x => x.NetworkID == nw); }
        return await q.OrderBy(x => x.NetworkID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstImagePrivateConfig? Data)> UpsertImageConfigAsync(MstImagePrivateConfig model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NetworkID))
            return (false, 400, ZaloOaChannelErr.Mst_ImagePrivateConfig_Get, "NetworkID bắt buộc.", null);
        var nw = model.NetworkID.Trim();
        var item = await db.MstImagePrivateConfigs.FirstOrDefaultAsync(x => x.NetworkID == nw);
        if (item == null)
        {
            item = new MstImagePrivateConfig { NetworkID = nw, JsonListImage = model.JsonListImage, StorageProvider = model.StorageProvider?.Trim(), PrivateBucketName = model.PrivateBucketName?.Trim(), MaxFileSizeMb = model.MaxFileSizeMb, AllowedExtensions = model.AllowedExtensions?.Trim(), WatermarkEnabled = model.WatermarkEnabled, RetentionDays = model.RetentionDays, FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = model.LogLUDTimeUTC?.Trim() };
            db.MstImagePrivateConfigs.Add(item);
        }
        else if (model.JsonListImage != null)
        {
            item.JsonListImage = model.JsonListImage;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cấu hình ảnh '{nw}'.", item);
    }
}
