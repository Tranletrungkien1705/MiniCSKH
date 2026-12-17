using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EtTicketOrgPage(List<EtTicketOrg> Items, int Total, int Page, int PageSize);
public record EtTicketOrgBatchReq(
    string? SrcOrgID = null,
    string? NNTFullName = null,
    List<EtTicketOrgFollow>? Lst_ET_TicketOrgFollow = null,
    string? TicketName = null,
    string? OrgRole = null,
    string? DepartmentCode = null,
    string? HandlerAgentCode = null,
    string? CoordStatus = null,
    string? Remark = null);

public interface IEtTicketOrgService
{
    Task<EtTicketOrgPage> SearchTicketOrgsAsync(string? ticketId = null, string? srcOrgId = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketOrg? Data)> UpsertTicketOrgAsync(EtTicketOrg model, List<EtTicketOrgFollow>? follows, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketOrg? Data)> UpdateTicketOrgAsync(string ticketId, string srcOrgId, EtTicketOrgBatchReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTicketOrgAsync(int id);

    Task<List<EtTicketOrgFollow>> ListOrgFollowsAsync(string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketOrgFollow? Data)> AddOrgFollowAsync(EtTicketOrgFollow model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgFollowAsync(int id);

    Task<List<EtTicketTalkTime>> ListTalkTimesAsync(string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketTalkTime? Data)> UpsertTalkTimeAsync(string ticketId, int talkTime, string user);

    Task<List<EtTicketMessageCall>> ListMessageCallsAsync(string? ticketId = null, string? callId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketMessageCall? Data)> AddMessageCallAsync(EtTicketMessageCall model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMessageCallAsync(int id);
}

public class EtTicketOrgService(AppDbContext db) : IEtTicketOrgService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<EtTicketOrgPage> SearchTicketOrgsAsync(string? ticketId = null, string? srcOrgId = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.EtTicketOrgs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new(items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketOrg? Data)> UpsertTicketOrgAsync(EtTicketOrg model, List<EtTicketOrgFollow>? follows, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EtTicketOrgErr.ET_Ticket_Save_InvalidTicketIDCode, "TicketID không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.SrcOrgID))
            return (false, 400, EtTicketOrgErr.ET_Ticket_Save_InvalidOrgID, "SrcOrgID không được trống.", null);

        var tid = model.TicketID.Trim();
        var oid = model.SrcOrgID.Trim();
        var now = NowStr();
        var item = await db.EtTicketOrgs.FirstOrDefaultAsync(x => x.TicketID == tid && x.SrcOrgID == oid);
        if (item == null)
        {
            item = new EtTicketOrg
            {
                TicketID = tid,
                SrcOrgID = oid,
                NNTFullName = model.NNTFullName?.Trim(),
                TicketName = model.TicketName?.Trim(),
                OrgRole = model.OrgRole?.Trim(),
                DepartmentCode = model.DepartmentCode?.Trim(),
                HandlerAgentCode = model.HandlerAgentCode?.Trim(),
                CoordStatus = model.CoordStatus?.Trim(),
                Remark = model.Remark?.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = user
            };
            db.EtTicketOrgs.Add(item);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(model.NNTFullName)) item.NNTFullName = model.NNTFullName.Trim();
            if (!string.IsNullOrWhiteSpace(model.TicketName)) item.TicketName = model.TicketName.Trim();
            if (!string.IsNullOrWhiteSpace(model.OrgRole)) item.OrgRole = model.OrgRole.Trim();
            if (!string.IsNullOrWhiteSpace(model.DepartmentCode)) item.DepartmentCode = model.DepartmentCode.Trim();
            if (!string.IsNullOrWhiteSpace(model.HandlerAgentCode)) item.HandlerAgentCode = model.HandlerAgentCode.Trim();
            if (!string.IsNullOrWhiteSpace(model.CoordStatus)) item.CoordStatus = model.CoordStatus.Trim();
            if (!string.IsNullOrWhiteSpace(model.Remark)) item.Remark = model.Remark.Trim();
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }

        if (follows != null)
        {
            var oldFollows = await db.EtTicketOrgFollows.Where(x => x.TicketID == tid).ToListAsync();
            if (oldFollows.Count > 0) db.EtTicketOrgFollows.RemoveRange(oldFollows);
            foreach (var f in follows.Where(x => !string.IsNullOrWhiteSpace(x.SrcOrgID)))
            {
                db.EtTicketOrgFollows.Add(new EtTicketOrgFollow
                {
                    TicketID = tid,
                    SrcOrgID = f.SrcOrgID.Trim(),
                    NNTFullName = f.NNTFullName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu đơn vị '{oid}' cho eTicket '{tid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketOrg? Data)> UpdateTicketOrgAsync(string ticketId, string srcOrgId, EtTicketOrgBatchReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(ticketId) || string.IsNullOrWhiteSpace(srcOrgId))
            return (false, 400, EtTicketOrgErr.ET_Ticket_Update_InvalidInput, "Thiếu TicketID hoặc SrcOrgID.", null);
        var tid = ticketId.Trim();
        var oid = srcOrgId.Trim();
        var item = await db.EtTicketOrgs.FirstOrDefaultAsync(x => x.TicketID == tid && x.SrcOrgID == oid);
        if (item == null)
            return (false, 404, EtTicketOrgErr.ET_Ticket_Get, $"Không tìm thấy bản ghi '{tid}' / '{oid}'.", null);

        var now = NowStr();
        if (req.NNTFullName != null) item.NNTFullName = string.IsNullOrWhiteSpace(req.NNTFullName) ? null : req.NNTFullName.Trim();
        if (req.TicketName != null) item.TicketName = req.TicketName.Trim();
        if (req.OrgRole != null) item.OrgRole = req.OrgRole.Trim();
        if (req.DepartmentCode != null) item.DepartmentCode = req.DepartmentCode.Trim();
        if (req.HandlerAgentCode != null) item.HandlerAgentCode = req.HandlerAgentCode.Trim();
        if (req.CoordStatus != null) item.CoordStatus = req.CoordStatus.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;

        // Anti-wipe: chỉ cập nhật danh sách follow khi caller gửi tường minh
        if (req.Lst_ET_TicketOrgFollow != null)
        {
            var old = await db.EtTicketOrgFollows.Where(x => x.TicketID == tid).ToListAsync();
            if (old.Count > 0) db.EtTicketOrgFollows.RemoveRange(old);
            foreach (var f in req.Lst_ET_TicketOrgFollow.Where(x => !string.IsNullOrWhiteSpace(x.SrcOrgID)))
            {
                db.EtTicketOrgFollows.Add(new EtTicketOrgFollow
                {
                    TicketID = tid,
                    SrcOrgID = f.SrcOrgID.Trim(),
                    NNTFullName = f.NNTFullName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật TicketOrg '{tid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTicketOrgAsync(int id)
    {
        var item = await db.EtTicketOrgs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, EtTicketOrgErr.ET_Ticket_Get, $"Không tìm thấy TicketOrg #{id}.");
        db.EtTicketOrgs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa TicketOrg #{id}.");
    }

    public async Task<List<EtTicketOrgFollow>> ListOrgFollowsAsync(string? ticketId = null)
    {
        var q = db.EtTicketOrgFollows.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketOrgFollow? Data)> AddOrgFollowAsync(EtTicketOrgFollow model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID) || string.IsNullOrWhiteSpace(model.SrcOrgID))
            return (false, 400, EtTicketOrgErr.ET_Ticket_Save_InvalidOrgIDFollow, "TicketID và SrcOrgID là bắt buộc.", null);
        var tid = model.TicketID.Trim();
        var oid = model.SrcOrgID.Trim();
        if (await db.EtTicketOrgFollows.AnyAsync(x => x.TicketID == tid && x.SrcOrgID == oid))
            return (false, 409, EtTicketOrgErr.ET_Ticket_Save_InvalidOrgIDFollow, $"Đơn vị '{oid}' đã theo dõi '{tid}'.", null);

        var row = new EtTicketOrgFollow
        {
            TicketID = tid,
            SrcOrgID = oid,
            NNTFullName = model.NNTFullName?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.EtTicketOrgFollows.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm đơn vị theo dõi '{oid}' cho '{tid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgFollowAsync(int id)
    {
        var row = await db.EtTicketOrgFollows.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, EtTicketOrgErr.ET_Ticket_Save_InvalidOrgIDFollow, $"Không tìm thấy OrgFollow #{id}.");
        db.EtTicketOrgFollows.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OrgFollow #{id}.");
    }

    public async Task<List<EtTicketTalkTime>> ListTalkTimesAsync(string? ticketId = null)
    {
        var q = db.EtTicketTalkTimes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketTalkTime? Data)> UpsertTalkTimeAsync(string ticketId, int talkTime, string user)
    {
        if (string.IsNullOrWhiteSpace(ticketId) || talkTime < 0)
            return (false, 400, EtTicketOrgErr.ET_Ticket_GetTalkTime, "TicketID hợp lệ và TalkTime >= 0 là bắt buộc.", null);
        var tid = ticketId.Trim();
        var now = NowStr();
        var item = await db.EtTicketTalkTimes.FirstOrDefaultAsync(x => x.TicketID == tid);
        if (item == null)
        {
            item = new EtTicketTalkTime { TicketID = tid, TalkTime = talkTime, LogLUDTimeUTC = now, LogLUBy = user };
            db.EtTicketTalkTimes.Add(item);
        }
        else
        {
            item.TalkTime = talkTime;
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi nhận TalkTime={talkTime}s cho eTicket '{tid}'.", item);
    }

    public async Task<List<EtTicketMessageCall>> ListMessageCallsAsync(string? ticketId = null, string? callId = null)
    {
        var q = db.EtTicketMessageCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        if (!string.IsNullOrWhiteSpace(callId)) { var c = callId.Trim(); q = q.Where(x => x.CallID == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketMessageCall? Data)> AddMessageCallAsync(EtTicketMessageCall model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID) || string.IsNullOrWhiteSpace(model.CallID))
            return (false, 400, EtTicketOrgErr.ET_Ticket_Create_InvalidInput, "TicketID và CallID không được trống.", null);
        var tid = model.TicketID.Trim();
        var cid = model.CallID.Trim();
        var now = NowStr();
        var row = new EtTicketMessageCall
        {
            TicketID = tid,
            CallID = cid,
            CallType = string.IsNullOrWhiteSpace(model.CallType) ? "INBOUND" : model.CallType.Trim(),
            State = string.IsNullOrWhiteSpace(model.State) ? "ANSWERED" : model.State.Trim(),
            FromNumber = model.FromNumber?.Trim(),
            ToNumber = model.ToNumber?.Trim(),
            TalkTime = Math.Max(0, model.TalkTime),
            TalkDTime = model.TalkDTime?.Trim() ?? now,
            TalkLocalDTimeFrom = model.TalkLocalDTimeFrom?.Trim(),
            TalkLocalDTimeTo = model.TalkLocalDTimeTo?.Trim(),
            AgentName = model.AgentName?.Trim(),
            RecFilePath = model.RecFilePath?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.EtTicketMessageCalls.Add(row);

        // Tự động cộng dồn TalkTime vào ET_Ticket_TalkTime
        var tt = await db.EtTicketTalkTimes.FirstOrDefaultAsync(x => x.TicketID == tid);
        if (tt == null)
            db.EtTicketTalkTimes.Add(new EtTicketTalkTime { TicketID = tid, TalkTime = row.TalkTime, LogLUDTimeUTC = now, LogLUBy = user });
        else
        {
            tt.TalkTime += row.TalkTime;
            tt.LogLUDTimeUTC = now;
            tt.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cuộc gọi '{cid}' vào eTicket '{tid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMessageCallAsync(int id)
    {
        var row = await db.EtTicketMessageCalls.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, EtTicketOrgErr.ET_Ticket_Get, $"Không tìm thấy MessageCall #{id}.");
        db.EtTicketMessageCalls.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa MessageCall #{id}.");
    }
}
