using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstCampaignColCfgUpdateReq(
    string? SrcOrgID = null,
    string? NetworkID = null,
    string? CampaignColCfgCode = null,
    string? CampaignColCfgDataType = null,
    string? CampaignColCfgName = null,
    string? CampaignColCfgDateUse = null,
    string? JsonListOption = null,
    string? FlagIsDynamic = null,
    string? FlagActive = null);

public record MstTicketColCfgUpdateReq(
    string? SrcOrgID = null,
    string? TicketColCfgCode = null,
    string? NetworkID = null,
    string? TicketColCfgDataType = null,
    string? TicketColCfgName = null,
    string? TicketColCfgDateUse = null,
    string? JsonListOption = null,
    string? FlagCheckDuplicate = null,
    string? FlagCheckRequire = null,
    string? FlagIsDynamic = null,
    string? FlagActive = null);

public record MstColCfgGrpUpdateReq(string? ColumnGrpName = null, string? ColumnGrpFormat = null, string? ColumnGrpDesc = null, string? FlagActive = null);
public record MstContactChannelUpdateReq(string? AgentContactChannelName = null, string? CustomerContactChannelName = null, string? FlagUseType = null, string? FlagActive = null, string? Remark = null);
public record MstSatisfactionRatingUpdateReq(string? SatisfactionRatingName = null, int? RatingScore = null, string? FlagActive = null);

public interface IColumnConfigCatalogService
{
    Task<(List<MstCampaignColumnConfig> Items, int Total, int Page, int PageSize)> SearchCampaignColsAsync(string? code = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCampaignColumnConfig? Data)> CreateCampaignColAsync(MstCampaignColumnConfig model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCampaignColumnConfig? Data)> UpdateCampaignColAsync(string codeSys, MstCampaignColCfgUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCampaignColAsync(string codeSys);

    Task<List<MstTicketColumnConfig>> ListTicketColsAsync(string? code = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketColumnConfig? Data)> CreateTicketColAsync(MstTicketColumnConfig model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketColumnConfig? Data)> UpdateTicketColAsync(string codeSys, MstTicketColCfgUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTicketColAsync(string codeSys);

    Task<List<MstColumnConfigGroup>> ListColGroupsAsync(string? grpCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfigGroup? Data)> CreateColGroupAsync(MstColumnConfigGroup model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfigGroup? Data)> UpdateColGroupAsync(string grpCode, MstColCfgGrpUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColGroupAsync(string grpCode);

    Task<List<MstContactChannel>> ListContactChannelsAsync(string? channel = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstContactChannel? Data)> CreateContactChannelAsync(MstContactChannel model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstContactChannel? Data)> UpdateContactChannelAsync(string channel, MstContactChannelUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteContactChannelAsync(string channel);

    Task<List<MstSatisfactionRating>> ListSatisfactionRatingsAsync(string? code = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSatisfactionRating? Data)> CreateSatisfactionRatingAsync(MstSatisfactionRating model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSatisfactionRating? Data)> UpdateSatisfactionRatingAsync(string code, MstSatisfactionRatingUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSatisfactionRatingAsync(string code);
}

public class ColumnConfigCatalogService(AppDbContext db) : IColumnConfigCatalogService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<(List<MstCampaignColumnConfig> Items, int Total, int Page, int PageSize)> SearchCampaignColsAsync(string? code = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstCampaignColumnConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CampaignColCfgCodeSys == c || x.CampaignColCfgCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.CampaignColCfgCodeSys, pat, "\\") || EF.Functions.Like(x.CampaignColCfgName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CampaignColCfgCodeSys).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCampaignColumnConfig? Data)> CreateCampaignColAsync(MstCampaignColumnConfig model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignColCfgCode))
            return (false, 400, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgCode, "CampaignColCfgCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.CampaignColCfgName))
            return (false, 400, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgName, "CampaignColCfgName bắt buộc.", null);
        var codeSys = string.IsNullOrWhiteSpace(model.CampaignColCfgCodeSys) ? model.CampaignColCfgCode.Trim() : model.CampaignColCfgCodeSys.Trim();
        if (await db.MstCampaignColumnConfigs.AnyAsync(x => x.CampaignColCfgCodeSys == codeSys))
            return (false, 409, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgExist, $"Cột '{codeSys}' đã tồn tại.", null);

        var row = new MstCampaignColumnConfig
        {
            CampaignColCfgCodeSys = codeSys,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            CampaignColCfgCode = model.CampaignColCfgCode.Trim(),
            CampaignColCfgDataType = model.CampaignColCfgDataType?.Trim() ?? "TEXT",
            CampaignColCfgName = model.CampaignColCfgName.Trim(),
            CampaignColCfgDateUse = model.CampaignColCfgDateUse?.Trim() ?? NowStr(),
            JsonListOption = model.JsonListOption,
            FlagIsDynamic = model.FlagIsDynamic == "0" ? "0" : "1",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCampaignColumnConfigs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo cột chiến dịch '{codeSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCampaignColumnConfig? Data)> UpdateCampaignColAsync(string codeSys, MstCampaignColCfgUpdateReq req, string user)
    {
        var c = codeSys?.Trim() ?? "";
        var item = await db.MstCampaignColumnConfigs.FirstOrDefaultAsync(x => x.CampaignColCfgCodeSys == c);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound, $"Không tìm thấy cột '{c}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.CampaignColCfgCode != null) item.CampaignColCfgCode = req.CampaignColCfgCode.Trim();
        if (req.CampaignColCfgDataType != null) item.CampaignColCfgDataType = req.CampaignColCfgDataType.Trim();
        if (req.CampaignColCfgName != null) item.CampaignColCfgName = req.CampaignColCfgName.Trim();
        if (req.CampaignColCfgDateUse != null) item.CampaignColCfgDateUse = req.CampaignColCfgDateUse.Trim();
        if (req.JsonListOption != null) item.JsonListOption = req.JsonListOption; // Anti-wipe
        if (req.FlagIsDynamic is "0" or "1") item.FlagIsDynamic = req.FlagIsDynamic;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật cột chiến dịch '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCampaignColAsync(string codeSys)
    {
        var c = codeSys?.Trim() ?? "";
        var item = await db.MstCampaignColumnConfigs.FirstOrDefaultAsync(x => x.CampaignColCfgCodeSys == c);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound, $"Không tìm thấy cột '{c}'.");
        db.MstCampaignColumnConfigs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa cột chiến dịch '{c}'.");
    }

    public async Task<List<MstTicketColumnConfig>> ListTicketColsAsync(string? code = null, string? keyword = null)
    {
        var q = db.MstTicketColumnConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.TicketColCfgCodeSys == c || x.TicketColCfgCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.TicketColCfgCodeSys, pat, "\\") || EF.Functions.Like(x.TicketColCfgName, pat, "\\"));
        }
        return await q.OrderBy(x => x.TicketColCfgCodeSys).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketColumnConfig? Data)> CreateTicketColAsync(MstTicketColumnConfig model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketColCfgCode) || string.IsNullOrWhiteSpace(model.TicketColCfgName))
            return (false, 400, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgCode, "TicketColCfgCode và TicketColCfgName bắt buộc.", null);
        var codeSys = string.IsNullOrWhiteSpace(model.TicketColCfgCodeSys) ? model.TicketColCfgCode.Trim() : model.TicketColCfgCodeSys.Trim();
        if (await db.MstTicketColumnConfigs.AnyAsync(x => x.TicketColCfgCodeSys == codeSys))
            return (false, 409, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgExist, $"Cột '{codeSys}' đã tồn tại.", null);

        var row = new MstTicketColumnConfig
        {
            TicketColCfgCodeSys = codeSys,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            TicketColCfgCode = model.TicketColCfgCode.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            TicketColCfgDataType = model.TicketColCfgDataType?.Trim() ?? "TEXT",
            TicketColCfgName = model.TicketColCfgName.Trim(),
            TicketColCfgDateUse = model.TicketColCfgDateUse?.Trim() ?? NowStr(),
            JsonListOption = model.JsonListOption,
            FlagCheckDuplicate = model.FlagCheckDuplicate == "1" ? "1" : "0",
            FlagCheckRequire = model.FlagCheckRequire == "1" ? "1" : "0",
            FlagIsDynamic = model.FlagIsDynamic == "0" ? "0" : "1",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstTicketColumnConfigs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo cột ticket '{codeSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketColumnConfig? Data)> UpdateTicketColAsync(string codeSys, MstTicketColCfgUpdateReq req, string user)
    {
        var c = codeSys?.Trim() ?? "";
        var item = await db.MstTicketColumnConfigs.FirstOrDefaultAsync(x => x.TicketColCfgCodeSys == c);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound, $"Không tìm thấy cột '{c}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.TicketColCfgCode != null) item.TicketColCfgCode = req.TicketColCfgCode.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.TicketColCfgDataType != null) item.TicketColCfgDataType = req.TicketColCfgDataType.Trim();
        if (req.TicketColCfgName != null) item.TicketColCfgName = req.TicketColCfgName.Trim();
        if (req.TicketColCfgDateUse != null) item.TicketColCfgDateUse = req.TicketColCfgDateUse.Trim();
        if (req.JsonListOption != null) item.JsonListOption = req.JsonListOption; // Anti-wipe
        if (req.FlagCheckDuplicate is "0" or "1") item.FlagCheckDuplicate = req.FlagCheckDuplicate;
        if (req.FlagCheckRequire is "0" or "1") item.FlagCheckRequire = req.FlagCheckRequire;
        if (req.FlagIsDynamic is "0" or "1") item.FlagIsDynamic = req.FlagIsDynamic;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật cột ticket '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTicketColAsync(string codeSys)
    {
        var c = codeSys?.Trim() ?? "";
        var item = await db.MstTicketColumnConfigs.FirstOrDefaultAsync(x => x.TicketColCfgCodeSys == c);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound, $"Không tìm thấy cột '{c}'.");
        db.MstTicketColumnConfigs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa cột ticket '{c}'.");
    }

    public async Task<List<MstColumnConfigGroup>> ListColGroupsAsync(string? grpCode = null)
    {
        var q = db.MstColumnConfigGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(grpCode)) { var g = grpCode.Trim(); q = q.Where(x => x.ColumnConfigGrpCode == g); }
        return await q.OrderBy(x => x.ColumnConfigGrpCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfigGroup? Data)> CreateColGroupAsync(MstColumnConfigGroup model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColumnConfigGrpCode) || string.IsNullOrWhiteSpace(model.ColumnGrpName))
            return (false, 400, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_Save_InvalidCampaignColCfgCode, "ColumnConfigGrpCode và ColumnGrpName bắt buộc.", null);
        var code = model.ColumnConfigGrpCode.Trim();
        if (await db.MstColumnConfigGroups.AnyAsync(x => x.ColumnConfigGrpCode == code))
            return (false, 409, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgExist, $"Nhóm '{code}' đã tồn tại.", null);
        var row = new MstColumnConfigGroup
        {
            ColumnConfigGrpCode = code,
            ColumnGrpName = model.ColumnGrpName.Trim(),
            ColumnGrpFormat = model.ColumnGrpFormat?.Trim(),
            ColumnGrpDesc = model.ColumnGrpDesc?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim()
        };
        db.MstColumnConfigGroups.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo nhóm cột '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstColumnConfigGroup? Data)> UpdateColGroupAsync(string grpCode, MstColCfgGrpUpdateReq req)
    {
        var g = grpCode?.Trim() ?? "";
        var item = await db.MstColumnConfigGroups.FirstOrDefaultAsync(x => x.ColumnConfigGrpCode == g);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound, $"Không tìm thấy nhóm '{g}'.", null);
        if (req.ColumnGrpName != null) item.ColumnGrpName = req.ColumnGrpName.Trim();
        if (req.ColumnGrpFormat != null) item.ColumnGrpFormat = req.ColumnGrpFormat.Trim();
        if (req.ColumnGrpDesc != null) item.ColumnGrpDesc = req.ColumnGrpDesc.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật nhóm '{g}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteColGroupAsync(string grpCode)
    {
        var g = grpCode?.Trim() ?? "";
        var item = await db.MstColumnConfigGroups.FirstOrDefaultAsync(x => x.ColumnConfigGrpCode == g);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_CampaignColumnConfig_CheckDB_CampaignColCfgNotFound, $"Không tìm thấy nhóm '{g}'.");
        db.MstColumnConfigGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa nhóm '{g}'.");
    }

    public async Task<List<MstContactChannel>> ListContactChannelsAsync(string? channel = null)
    {
        var q = db.MstContactChannels.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(channel)) { var c = channel.Trim(); q = q.Where(x => x.ContactChannel == c); }
        return await q.OrderBy(x => x.ContactChannel).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstContactChannel? Data)> CreateContactChannelAsync(MstContactChannel model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ContactChannel))
            return (false, 400, ColumnConfigCatalogErr.Mst_ContactChannel_Save_InvalidContactChannel, "ContactChannel bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.AgentContactChannelName))
            return (false, 400, ColumnConfigCatalogErr.Mst_ContactChannel_Save_InvalidAgentContactChannelName, "AgentContactChannelName bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.CustomerContactChannelName))
            return (false, 400, ColumnConfigCatalogErr.Mst_ContactChannel_Save_InvalidCustomerContactChannelName, "CustomerContactChannelName bắt buộc.", null);
        var ch = model.ContactChannel.Trim();
        if (await db.MstContactChannels.AnyAsync(x => x.ContactChannel == ch))
            return (false, 409, ColumnConfigCatalogErr.Mst_ContactChannel_Save_InvalidContactChannel, $"Kênh '{ch}' đã tồn tại.", null);

        var row = new MstContactChannel
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ContactChannel = ch,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            AgentContactChannelName = model.AgentContactChannelName.Trim(),
            CustomerContactChannelName = model.CustomerContactChannelName.Trim(),
            FlagUseType = string.IsNullOrWhiteSpace(model.FlagUseType) ? "ALL" : model.FlagUseType.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstContactChannels.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo kênh liên hệ '{ch}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstContactChannel? Data)> UpdateContactChannelAsync(string channel, MstContactChannelUpdateReq req, string user)
    {
        var ch = channel?.Trim() ?? "";
        var item = await db.MstContactChannels.FirstOrDefaultAsync(x => x.ContactChannel == ch);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_ContactChannel_Get, $"Không tìm thấy kênh '{ch}'.", null);
        if (req.AgentContactChannelName != null) item.AgentContactChannelName = req.AgentContactChannelName.Trim();
        if (req.CustomerContactChannelName != null) item.CustomerContactChannelName = req.CustomerContactChannelName.Trim();
        if (req.FlagUseType != null) item.FlagUseType = req.FlagUseType.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật kênh '{ch}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteContactChannelAsync(string channel)
    {
        var ch = channel?.Trim() ?? "";
        var item = await db.MstContactChannels.FirstOrDefaultAsync(x => x.ContactChannel == ch);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_ContactChannel_Get, $"Không tìm thấy kênh '{ch}'.");
        db.MstContactChannels.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa kênh '{ch}'.");
    }

    public async Task<List<MstSatisfactionRating>> ListSatisfactionRatingsAsync(string? code = null)
    {
        var q = db.MstSatisfactionRatings.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.SatisfactionRatingCode == c); }
        return await q.OrderByDescending(x => x.RatingScore).ThenBy(x => x.SatisfactionRatingCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSatisfactionRating? Data)> CreateSatisfactionRatingAsync(MstSatisfactionRating model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SatisfactionRatingCode) || string.IsNullOrWhiteSpace(model.SatisfactionRatingName))
            return (false, 400, ColumnConfigCatalogErr.Mst_SatisfactionRating_Get, "SatisfactionRatingCode và Name bắt buộc.", null);
        var code = model.SatisfactionRatingCode.Trim();
        if (await db.MstSatisfactionRatings.AnyAsync(x => x.SatisfactionRatingCode == code))
            return (false, 409, ColumnConfigCatalogErr.Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingExist, $"Mức đánh giá '{code}' đã tồn tại.", null);

        var row = new MstSatisfactionRating
        {
            SatisfactionRatingCode = code,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SatisfactionRatingName = model.SatisfactionRatingName.Trim(),
            RatingScore = Math.Clamp(model.RatingScore, 1, 5),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSatisfactionRatings.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo mức đánh giá '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSatisfactionRating? Data)> UpdateSatisfactionRatingAsync(string code, MstSatisfactionRatingUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstSatisfactionRatings.FirstOrDefaultAsync(x => x.SatisfactionRatingCode == c);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingNotFound, $"Không tìm thấy mức đánh giá '{c}'.", null);
        if (req.SatisfactionRatingName != null) item.SatisfactionRatingName = req.SatisfactionRatingName.Trim();
        if (req.RatingScore.HasValue) item.RatingScore = Math.Clamp(req.RatingScore.Value, 1, 5);
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật mức đánh giá '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSatisfactionRatingAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstSatisfactionRatings.FirstOrDefaultAsync(x => x.SatisfactionRatingCode == c);
        if (item == null) return (false, 404, ColumnConfigCatalogErr.Mst_SatisfactionRating_CheckDB_Mst_SatisfactionRatingNotFound, $"Không tìm thấy mức đánh giá '{c}'.");
        db.MstSatisfactionRatings.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa mức đánh giá '{c}'.");
    }
}
