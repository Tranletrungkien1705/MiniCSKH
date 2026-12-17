using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CcqAgentUpdateReq(string? Name = null, string? PhoneNumber = null, string? AliasNumber = null, long? ExtId = null, long? ExtIdMobile = null, bool? IsActive = null, int? Role = null, bool? AllowCallout = null, string? CalloutNumber = null, long? TeamId = null);
public record CcqNumberUpdateReq(string? Description = null, bool? IsActive = null, bool? EnableCallout = null, string? PreferredCalloutPrefix = null);
public record SerRoUpdateReq(string? PlateNoSys = null, string? CustomerCodeSys = null, string? ROStatus = null, string? Remark = null);

public interface ICcqAgentZaloWebhookService
{
    Task<List<CcqAgent>> ListCcqAgentsAsync(string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqAgent? Data)> CreateCcqAgentAsync(CcqAgent model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqAgent? Data)> UpdateCcqAgentAsync(int id, CcqAgentUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCcqAgentAsync(int id);

    Task<List<CcqMember>> ListCcqMembersAsync(long? queueId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqMember? Data)> AddCcqMemberAsync(CcqMember model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCcqMemberAsync(int id);

    Task<List<CcqNumber>> ListCcqNumbersAsync(string? numberId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqNumber? Data)> CreateCcqNumberAsync(CcqNumber model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqNumber? Data)> UpdateCcqNumberAsync(string numberId, CcqNumberUpdateReq req);

    Task<List<ZaloUser>> ListZaloUsersAsync(string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloUser? Data)> UpsertZaloUserAsync(ZaloUser model);

    Task<(List<ZaloChatMessage> Items, int Total, int Page, int PageSize)> SearchZaloMessagesAsync(string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloChatMessage? Data)> AddZaloMessageAsync(ZaloChatMessage model);

    Task<List<ZaloWhEvent>> ListZaloWhEventsAsync(string? eventName = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloWhEvent? Data)> RecordZaloWhEventAsync(ZaloWhEvent model);

    Task<List<SerRo>> ListSerRosAsync(string? roNoSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRo? Data)> CreateSerRoAsync(SerRo model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRo? Data)> UpdateSerRoAsync(string roNoSys, SerRoUpdateReq req, string user);

    Task<List<SeqMsgId>> ListSeqMsgIdsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, string? MsgId, SeqMsgId? Data)> NextMsgIdAsync(string msgPrefix);
}

public class CcqAgentZaloWebhookService(AppDbContext db) : ICcqAgentZaloWebhookService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<CcqAgent>> ListCcqAgentsAsync(string? keyword = null)
    {
        var q = db.CcqAgents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.Name, pat, "\\") || (x.PhoneNumber != null && EF.Functions.Like(x.PhoneNumber, pat, "\\")));
        }
        return await q.OrderBy(x => x.Name).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqAgent? Data)> CreateCcqAgentAsync(CcqAgent model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, CcqAgentZaloWebhookErr.CallCenterQueueUpdate_InvalidInput, "Name bắt buộc.", null);
        model.Id = 0;
        model.Name = model.Name.Trim();
        if (model.SrcAgentId <= 0) model.SrcAgentId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (model.SrcOrgID <= 0) model.SrcOrgID = 1;
        db.CcqAgents.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo CCQAgent '{model.Name}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqAgent? Data)> UpdateCcqAgentAsync(int id, CcqAgentUpdateReq req)
    {
        var item = await db.CcqAgents.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CcqAgentZaloWebhookErr.CCQueue_GetAgentNumber, $"Không tìm thấy CCQAgent #{id}.", null);
        if (req.Name != null) item.Name = req.Name.Trim();
        if (req.PhoneNumber != null) item.PhoneNumber = req.PhoneNumber.Trim();
        if (req.AliasNumber != null) item.AliasNumber = req.AliasNumber.Trim();
        if (req.ExtId.HasValue) item.ExtId = req.ExtId.Value;
        if (req.ExtIdMobile.HasValue) item.ExtIdMobile = req.ExtIdMobile.Value;
        if (req.IsActive.HasValue) item.IsActive = req.IsActive.Value;
        if (req.Role.HasValue) item.Role = req.Role.Value;
        if (req.AllowCallout.HasValue) item.AllowCallout = req.AllowCallout.Value;
        if (req.CalloutNumber != null) item.CalloutNumber = req.CalloutNumber.Trim();
        if (req.TeamId.HasValue) item.TeamId = req.TeamId.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật CCQAgent #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCcqAgentAsync(int id)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var item = await db.CcqAgents.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return (false, 404, CcqAgentZaloWebhookErr.CCQueue_GetAgentNumber, $"Không tìm thấy CCQAgent #{id}.");
            var members = await db.CcqMembers.Where(x => x.AgentId == item.SrcAgentId).ToListAsync();
            db.CcqMembers.RemoveRange(members);
            db.CcqAgents.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa CCQAgent #{id}.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, 500, CcqAgentZaloWebhookErr.CCQueue_Update, "Lỗi xóa CCQAgent.");
        }
    }

    public async Task<List<CcqMember>> ListCcqMembersAsync(long? queueId = null)
    {
        var q = db.CcqMembers.AsNoTracking();
        if (queueId.HasValue) q = q.Where(x => x.QueueId == queueId.Value);
        return await q.OrderBy(x => x.QueueId).ThenBy(x => x.Priority).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqMember? Data)> AddCcqMemberAsync(CcqMember model)
    {
        if (model == null || model.QueueId <= 0 || model.AgentId <= 0)
            return (false, 400, CcqAgentZaloWebhookErr.CallCenterQueueUpdate_InvalidInput, "QueueId và AgentId > 0.", null);
        model.Id = 0;
        if (model.SrcOrgID <= 0) model.SrcOrgID = 1;
        db.CcqMembers.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm thành viên Queue {model.QueueId}.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCcqMemberAsync(int id)
    {
        var item = await db.CcqMembers.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CcqAgentZaloWebhookErr.CCQueue_GetAgentNumber, $"Không tìm thấy CCQMember #{id}.");
        db.CcqMembers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa CCQMember #{id}.");
    }

    public async Task<List<CcqNumber>> ListCcqNumbersAsync(string? numberId = null)
    {
        var q = db.CcqNumbers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(numberId)) { var n = numberId.Trim(); q = q.Where(x => x.NumberId == n); }
        return await q.OrderBy(x => x.NumberId).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqNumber? Data)> CreateCcqNumberAsync(CcqNumber model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NumberId))
            return (false, 400, CcqAgentZaloWebhookErr.CallCenterQueueUpdate_InvalidInput, "NumberId bắt buộc.", null);
        var nid = model.NumberId.Trim();
        if (await db.CcqNumbers.AnyAsync(x => x.NumberId == nid))
            return (false, 409, CcqAgentZaloWebhookErr.CallCenterQueueUpdate_InvalidInput, $"Đầu số '{nid}' đã tồn tại.", null);
        model.Id = 0;
        model.NumberId = nid;
        if (model.SrcOrgID <= 0) model.SrcOrgID = 1;
        db.CcqNumbers.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đầu số '{nid}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcqNumber? Data)> UpdateCcqNumberAsync(string numberId, CcqNumberUpdateReq req)
    {
        var nid = numberId?.Trim() ?? "";
        var item = await db.CcqNumbers.FirstOrDefaultAsync(x => x.NumberId == nid);
        if (item == null) return (false, 404, CcqAgentZaloWebhookErr.CCQueue_GetAgentNumber, $"Không tìm thấy đầu số '{nid}'.", null);
        if (req.Description != null) item.Description = req.Description.Trim();
        if (req.IsActive.HasValue) item.IsActive = req.IsActive.Value;
        if (req.EnableCallout.HasValue) item.EnableCallout = req.EnableCallout.Value;
        if (req.PreferredCalloutPrefix != null) item.PreferredCalloutPrefix = req.PreferredCalloutPrefix.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đầu số '{nid}'.", item);
    }

    public async Task<List<ZaloUser>> ListZaloUsersAsync(string? keyword = null)
    {
        var q = db.ZaloUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.display_name, pat, "\\"));
        }
        return await q.OrderBy(x => x.display_name).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloUser? Data)> UpsertZaloUserAsync(ZaloUser model)
    {
        if (model == null || model.user_id <= 0 || string.IsNullOrWhiteSpace(model.display_name))
            return (false, 400, CcqAgentZaloWebhookErr.Zalo_InvalidInput, "user_id > 0 và display_name bắt buộc.", null);
        var item = await db.ZaloUsers.FirstOrDefaultAsync(x => x.user_id == model.user_id);
        if (item == null)
        {
            model.Id = 0;
            model.display_name = model.display_name.Trim();
            db.ZaloUsers.Add(model);
            item = model;
        }
        else
        {
            item.display_name = model.display_name.Trim();
            item.user_gender = model.user_gender;
            if (model.user_id_by_app > 0) item.user_id_by_app = model.user_id_by_app;
            if (model.avatar != null) item.avatar = model.avatar.Trim();
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu ZaloUser '{item.display_name}'.", item);
    }

    public async Task<(List<ZaloChatMessage> Items, int Total, int Page, int PageSize)> SearchZaloMessagesAsync(string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.ZaloChatMessages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.message, pat, "\\") || EF.Functions.Like(x.message_id, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.time).ThenByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloChatMessage? Data)> AddZaloMessageAsync(ZaloChatMessage model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.message_id) || string.IsNullOrWhiteSpace(model.message))
            return (false, 400, CcqAgentZaloWebhookErr.Zalo_InvalidInput, "message_id và message bắt buộc.", null);
        model.Id = 0;
        model.message_id = model.message_id.Trim();
        model.message = model.message.Trim();
        if (model.time <= 0) model.time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        db.ZaloChatMessages.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu ZaloChatMessage '{model.message_id}'.", model);
    }

    public async Task<List<ZaloWhEvent>> ListZaloWhEventsAsync(string? eventName = null)
    {
        var q = db.ZaloWhEvents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(eventName)) { var e = eventName.Trim(); q = q.Where(x => x.event_name == e); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ZaloWhEvent? Data)> RecordZaloWhEventAsync(ZaloWhEvent model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.event_name))
            return (false, 400, CcqAgentZaloWebhookErr.Zalo_InvalidInput, "event_name bắt buộc.", null);
        model.Id = 0;
        model.event_name = model.event_name.Trim();
        if (string.IsNullOrWhiteSpace(model.timestamp)) model.timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        db.ZaloWhEvents.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi nhận webhook '{model.event_name}'.", model);
    }

    public async Task<List<SerRo>> ListSerRosAsync(string? roNoSys = null)
    {
        var q = db.SerRos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(roNoSys)) { var r = roNoSys.Trim(); q = q.Where(x => x.RONoSys == r); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRo? Data)> CreateSerRoAsync(SerRo model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.RONoSys) || string.IsNullOrWhiteSpace(model.PlateNoSys))
            return (false, 400, CcqAgentZaloWebhookErr.Ser_RO_InvalidInput, "RONoSys và PlateNoSys bắt buộc.", null);
        var ro = model.RONoSys.Trim();
        if (await db.SerRos.AnyAsync(x => x.RONoSys == ro))
            return (false, 409, CcqAgentZaloWebhookErr.Ser_RO_InvalidInput, $"RO '{ro}' đã tồn tại.", null);
        var row = new SerRo
        {
            RONoSys = ro,
            PlateNoSys = model.PlateNoSys.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys?.Trim(),
            ROStatus = string.IsNullOrWhiteSpace(model.ROStatus) ? "OPEN" : model.ROStatus.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.SerRos.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo lệnh sửa chữa '{ro}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRo? Data)> UpdateSerRoAsync(string roNoSys, SerRoUpdateReq req, string user)
    {
        var ro = roNoSys?.Trim() ?? "";
        var item = await db.SerRos.FirstOrDefaultAsync(x => x.RONoSys == ro);
        if (item == null) return (false, 404, CcqAgentZaloWebhookErr.Ser_RO_InvalidInput, $"Không tìm thấy RO '{ro}'.", null);
        if (req.PlateNoSys != null) item.PlateNoSys = req.PlateNoSys.Trim();
        if (req.CustomerCodeSys != null) item.CustomerCodeSys = req.CustomerCodeSys.Trim();
        if (req.ROStatus != null) item.ROStatus = req.ROStatus.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật RO '{ro}'.", item);
    }

    public async Task<List<SeqMsgId>> ListSeqMsgIdsAsync() =>
        await db.SeqMsgIds.OrderBy(x => x.MsgPrefix).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, string? MsgId, SeqMsgId? Data)> NextMsgIdAsync(string msgPrefix)
    {
        if (string.IsNullOrWhiteSpace(msgPrefix))
            return (false, 400, CcqAgentZaloWebhookErr.Seq_MsgID_GetX, "MsgPrefix bắt buộc.", null, null);
        var px = msgPrefix.Trim().ToUpperInvariant();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var seq = await db.SeqMsgIds.FirstOrDefaultAsync(x => x.MsgPrefix == px);
            if (seq == null)
            {
                seq = new SeqMsgId { MsgPrefix = px, CurrentSeq = 1, LogLUDTimeUTC = NowStr() };
                db.SeqMsgIds.Add(seq);
            }
            else
            {
                seq.CurrentSeq += 1;
                seq.LogLUDTimeUTC = NowStr();
            }
            seq.LastMsgId = $"{px}-{seq.CurrentSeq:D8}";
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Sinh MsgID '{seq.LastMsgId}'.", seq.LastMsgId, seq);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, 500, CcqAgentZaloWebhookErr.Seq_MsgID_GetX, "Lỗi sinh MsgID.", null, null);
        }
    }
}
