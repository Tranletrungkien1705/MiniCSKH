using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstReceptionChannelResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstReceptionChannel? Data = null);
public record MstReceptionChannelPage(List<MstReceptionChannel> Items, int Total, int Page, int PageSize);

public record MstReceptionChannelUpdateReq(
    string? AgentReceptionChannelName = null,
    string? CustomerReceptionChannelName = null,
    string? FlagUseType = null,
    string? FlagActive = null,
    string? Remark = null);

public interface IMstReceptionChannelService
{
    Task<MstReceptionChannelPage> SearchAsync(string? channelCode = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstReceptionChannel?> GetByCodeAsync(string channelCode);
    Task<MstReceptionChannelResult> CreateAsync(MstReceptionChannel model, string currentUser);
    Task<MstReceptionChannelResult> UpdateAsync(string channelCode, MstReceptionChannelUpdateReq req, string currentUser);
    Task<MstReceptionChannelResult> DeleteAsync(string channelCode);
}

/// <summary>Tầng nghiệp vụ Mst_ReceptionChannel — port 1:1 Mst_ReceptionChannel.cs.</summary>
public class MstReceptionChannelService(AppDbContext db) : IMstReceptionChannelService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<MstReceptionChannelPage> SearchAsync(string? channelCode = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstReceptionChannels.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(channelCode)) { var c = channelCode.Trim(); q = q.Where(x => x.ReceptionChannel == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var p = MauLike(name); q = q.Where(x => EF.Functions.Like(x.AgentReceptionChannelName, p) || EF.Functions.Like(x.CustomerReceptionChannelName, p)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new MstReceptionChannelPage(items, total, page, pageSize);
    }

    public Task<MstReceptionChannel?> GetByCodeAsync(string channelCode) =>
        string.IsNullOrWhiteSpace(channelCode)
            ? Task.FromResult<MstReceptionChannel?>(null)
            : db.MstReceptionChannels.FirstOrDefaultAsync(x => x.ReceptionChannel == channelCode.Trim());

    public async Task<MstReceptionChannelResult> CreateAsync(MstReceptionChannel model, string currentUser)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ReceptionChannel))
            return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidReceptionChannel, "Mã kênh (ReceptionChannel) không được trống.");
        if (string.IsNullOrWhiteSpace(model.AgentReceptionChannelName))
            return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidAgentReceptionChannelName, "AgentReceptionChannelName không được trống.");
        if (string.IsNullOrWhiteSpace(model.CustomerReceptionChannelName))
            return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidCustomerReceptionChannelName, "CustomerReceptionChannelName không được trống.");

        var useType = string.IsNullOrWhiteSpace(model.FlagUseType) ? MstTicketConst.USE_TYPE1 : model.FlagUseType.Trim();
        if (!MstTicketConst.ValidUseTypes.Contains(useType))
            return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidFlagUseType, "FlagUseType phải là TYPE1, TYPE2 hoặc TYPE3.");

        var code = model.ReceptionChannel.Trim();
        if (await db.MstReceptionChannels.AnyAsync(x => x.ReceptionChannel == code))
            return new(false, 409, MstReceptionChannelErr.Mst_ReceptionChannel_CheckDB_ReceptionChannelExist, $"Kênh '{code}' đã tồn tại.");

        var entity = new MstReceptionChannel
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            ReceptionChannel = code,
            NetworkID = model.NetworkID?.Trim(),
            AgentReceptionChannelName = model.AgentReceptionChannelName.Trim(),
            CustomerReceptionChannelName = model.CustomerReceptionChannelName.Trim(),
            FlagUseType = useType,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstReceptionChannels.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo kênh tiếp nhận '{code}'.", entity);
    }

    public async Task<MstReceptionChannelResult> UpdateAsync(string channelCode, MstReceptionChannelUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(channelCode))
            return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidReceptionChannel, "Thiếu ReceptionChannel.");
        var code = channelCode.Trim();
        var item = await db.MstReceptionChannels.FirstOrDefaultAsync(x => x.ReceptionChannel == code);
        if (item == null)
            return new(false, 404, MstReceptionChannelErr.Mst_ReceptionChannel_CheckDB_ReceptionChannelNotFound, $"Không tìm thấy kênh '{code}'.");

        if (req.AgentReceptionChannelName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AgentReceptionChannelName))
                return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidAgentReceptionChannelName, "AgentReceptionChannelName không được rỗng.");
            item.AgentReceptionChannelName = req.AgentReceptionChannelName.Trim();
        }
        if (req.CustomerReceptionChannelName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerReceptionChannelName))
                return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidCustomerReceptionChannelName, "CustomerReceptionChannelName không được rỗng.");
            item.CustomerReceptionChannelName = req.CustomerReceptionChannelName.Trim();
        }
        if (req.FlagUseType != null)
        {
            var ut = req.FlagUseType.Trim();
            if (!MstTicketConst.ValidUseTypes.Contains(ut))
                return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.");
            item.FlagUseType = ut;
        }
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật kênh '{code}'.", item);
    }

    public async Task<MstReceptionChannelResult> DeleteAsync(string channelCode)
    {
        if (string.IsNullOrWhiteSpace(channelCode))
            return new(false, 400, MstReceptionChannelErr.Mst_ReceptionChannel_Save_InvalidReceptionChannel, "Thiếu ReceptionChannel.");
        var code = channelCode.Trim();
        var item = await db.MstReceptionChannels.FirstOrDefaultAsync(x => x.ReceptionChannel == code);
        if (item == null)
            return new(false, 404, MstReceptionChannelErr.Mst_ReceptionChannel_CheckDB_ReceptionChannelNotFound, $"Không tìm thấy kênh '{code}'.");

        db.MstReceptionChannels.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa kênh '{code}'.");
    }
}
