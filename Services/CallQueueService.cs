using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CallCallPage(List<CallCall> Items, int Total, int Page, int PageSize);
public record CallCallUpdateReq(
    string? State = null,
    int? HoldTime = null,
    int? RingTime = null,
    int? WaitTime = null,
    int? TalkTime = null,
    string? EndReason = null,
    string? RecFilePath = null,
    string? RecFilePathFull = null,
    string? CustomerName = null,
    string? QueueNumber = null,
    string? AudioAnalysisStatus = null,
    List<CallCallBizRef>? Lst_Call_CallBizRef = null);

public record CcQueueUpdateReq(
    string? Alias = null,
    string? Description = null,
    bool? JoinEmpty = null,
    string? FailOverDest = null,
    string? CalloutNumber = null,
    int? TotalTimeout = null,
    int? AgentTimeout = null,
    string? Strategy = null,
    string? AudioMOH = null,
    string? AudioBusy = null,
    string? WebhookUrl = null,
    int? AgentPriorityDays = null,
    int? InWorkPriorityLevel = null,
    bool? IsActive = null,
    bool? IsPublic = null);

public interface ICallQueueService
{
    Task<CallCallPage> SearchCallsAsync(string? callId = null, string? remoteNumber = null, string? callType = null, string? state = null, int page = 1, int pageSize = 20);
    Task<CallCall?> GetCallByIdAsync(string callId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CallCall? Data)> CreateCallAsync(CallCall model, List<CallCallBizRef>? bizRefs, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CallCall? Data)> UpdateCallAsync(string callId, CallCallUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCallAsync(string callId);

    Task<List<CallCallBizRef>> ListBizRefsAsync(string? callId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CallCallBizRef? Data)> AddBizRefAsync(CallCallBizRef model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizRefAsync(int id);

    Task<List<CcQueue>> SearchQueuesAsync(long? queueId = null, string? alias = null, bool? isActive = null);
    Task<CcQueue?> GetQueueByIdAsync(long queueId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcQueue? Data)> CreateQueueAsync(CcQueue model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcQueue? Data)> UpdateQueueAsync(long queueId, CcQueueUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteQueueAsync(long queueId);
}

public class CallQueueService(AppDbContext db) : ICallQueueService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<CallCallPage> SearchCallsAsync(string? callId = null, string? remoteNumber = null, string? callType = null, string? state = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.CallCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(callId)) { var id = callId.Trim(); q = q.Where(x => x.CallId == id); }
        if (!string.IsNullOrWhiteSpace(remoteNumber))
        {
            var pat = MauLike(remoteNumber);
            q = q.Where(x => (x.RemoteNumber != null && EF.Functions.Like(x.RemoteNumber, pat))
                          || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(callType)) { var ct = callType.Trim(); q = q.Where(x => x.CallType == ct); }
        if (!string.IsNullOrWhiteSpace(state)) { var st = state.Trim(); q = q.Where(x => x.State == st); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<CallCall?> GetCallByIdAsync(string callId)
    {
        if (string.IsNullOrWhiteSpace(callId)) return Task.FromResult<CallCall?>(null);
        var id = callId.Trim();
        return db.CallCalls.FirstOrDefaultAsync(x => x.CallId == id);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CallCall? Data)> CreateCallAsync(CallCall model, List<CallCallBizRef>? bizRefs, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId))
            return (false, 400, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, "CallId không được trống.", null);
        var id = model.CallId.Trim();
        if (await db.CallCalls.AnyAsync(x => x.CallId == id))
            return (false, 409, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, $"Cuộc gọi '{id}' đã tồn tại.", null);

        var now = NowStr();
        var row = new CallCall
        {
            CallId = id,
            NetworkID = model.NetworkID?.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys?.Trim(),
            CallType = string.IsNullOrWhiteSpace(model.CallType) ? "INBOUND" : model.CallType.Trim(),
            ExtId = model.ExtId?.Trim(),
            AgentUserId = model.AgentUserId?.Trim(),
            RemoteNumber = model.RemoteNumber?.Trim(),
            State = string.IsNullOrWhiteSpace(model.State) ? "ANSWERED" : model.State.Trim(),
            FromExtId = model.FromExtId?.Trim(),
            ToExtId = model.ToExtId?.Trim(),
            FromNumber = model.FromNumber?.Trim(),
            ToNumber = model.ToNumber?.Trim(),
            HoldTime = Math.Max(0, model.HoldTime),
            RingTime = Math.Max(0, model.RingTime),
            WaitTime = Math.Max(0, model.WaitTime),
            TalkTime = Math.Max(0, model.TalkTime),
            TalkDTime = model.TalkDTime?.Trim() ?? now,
            StartDTime = model.StartDTime?.Trim() ?? now,
            EndReason = model.EndReason?.Trim(),
            RecFilePath = model.RecFilePath?.Trim(),
            RecFilePathFull = model.RecFilePathFull?.Trim(),
            FromUserId = model.FromUserId?.Trim(),
            FromUserCode = model.FromUserCode?.Trim(),
            ToUserId = model.ToUserId?.Trim(),
            ToUserCode = model.ToUserCode?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = user,
            LUDTimeUTC = now,
            LUBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user,
            Json_Call_CallBizRef = model.Json_Call_CallBizRef,
            sut_UserCode = model.sut_UserCode?.Trim(),
            sut_UserName = model.sut_UserName?.Trim(),
            suf_UserCode = model.suf_UserCode?.Trim(),
            suf_UserName = model.suf_UserName?.Trim(),
            suag_UserCode = model.suag_UserCode?.Trim(),
            suag_UserName = model.suag_UserName?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            AudioId = model.AudioId?.Trim(),
            AudioName = model.AudioName?.Trim(),
            TalkTimeToMinutes = model.TalkTimeToMinutes > 0 ? model.TalkTimeToMinutes : Math.Round(model.TalkTime / 60m, 2),
            AudioAnalysisStatus = model.AudioAnalysisStatus?.Trim(),
            QueueNumber = model.QueueNumber?.Trim()
        };
        db.CallCalls.Add(row);

        if (bizRefs != null && bizRefs.Count > 0)
        {
            foreach (var r in bizRefs.Where(x => !string.IsNullOrWhiteSpace(x.BizRefCode)))
            {
                db.CallCallBizRefs.Add(new CallCallBizRef
                {
                    CallId = id,
                    BizRefCode = r.BizRefCode.Trim(),
                    BizType = string.IsNullOrWhiteSpace(r.BizType) ? "ETICKET" : r.BizType.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo nhật ký cuộc gọi '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CallCall? Data)> UpdateCallAsync(string callId, CallCallUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(callId))
            return (false, 400, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, "Thiếu CallId.", null);
        var id = callId.Trim();
        var item = await db.CallCalls.FirstOrDefaultAsync(x => x.CallId == id);
        if (item == null)
            return (false, 404, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, $"Không tìm thấy cuộc gọi '{id}'.", null);

        var now = NowStr();
        if (req.State != null && !string.IsNullOrWhiteSpace(req.State)) item.State = req.State.Trim();
        if (req.HoldTime.HasValue) item.HoldTime = Math.Max(0, req.HoldTime.Value);
        if (req.RingTime.HasValue) item.RingTime = Math.Max(0, req.RingTime.Value);
        if (req.WaitTime.HasValue) item.WaitTime = Math.Max(0, req.WaitTime.Value);
        if (req.TalkTime.HasValue)
        {
            item.TalkTime = Math.Max(0, req.TalkTime.Value);
            item.TalkTimeToMinutes = Math.Round(item.TalkTime / 60m, 2);
        }
        if (req.EndReason != null) item.EndReason = string.IsNullOrWhiteSpace(req.EndReason) ? null : req.EndReason.Trim();
        if (req.RecFilePath != null) item.RecFilePath = string.IsNullOrWhiteSpace(req.RecFilePath) ? null : req.RecFilePath.Trim();
        if (req.RecFilePathFull != null) item.RecFilePathFull = string.IsNullOrWhiteSpace(req.RecFilePathFull) ? null : req.RecFilePathFull.Trim();
        if (req.CustomerName != null) item.CustomerName = string.IsNullOrWhiteSpace(req.CustomerName) ? null : req.CustomerName.Trim();
        if (req.QueueNumber != null) item.QueueNumber = string.IsNullOrWhiteSpace(req.QueueNumber) ? null : req.QueueNumber.Trim();
        if (req.AudioAnalysisStatus != null) item.AudioAnalysisStatus = string.IsNullOrWhiteSpace(req.AudioAnalysisStatus) ? null : req.AudioAnalysisStatus.Trim();

        // Anti-wipe: chỉ thay thế danh sách Call_CallBizRef khi caller gửi tường minh (Lst_Call_CallBizRef != null)
        if (req.Lst_Call_CallBizRef != null)
        {
            var oldRefs = await db.CallCallBizRefs.Where(x => x.CallId == id).ToListAsync();
            if (oldRefs.Count > 0) db.CallCallBizRefs.RemoveRange(oldRefs);
            foreach (var r in req.Lst_Call_CallBizRef.Where(x => !string.IsNullOrWhiteSpace(x.BizRefCode)))
            {
                db.CallCallBizRefs.Add(new CallCallBizRef
                {
                    CallId = id,
                    BizRefCode = r.BizRefCode.Trim(),
                    BizType = string.IsNullOrWhiteSpace(r.BizType) ? "ETICKET" : r.BizType.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        item.LUDTimeUTC = now;
        item.LUBy = user;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật cuộc gọi '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCallAsync(string callId)
    {
        if (string.IsNullOrWhiteSpace(callId))
            return (false, 400, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, "Thiếu CallId.");
        var id = callId.Trim();
        var item = await db.CallCalls.FirstOrDefaultAsync(x => x.CallId == id);
        if (item == null)
            return (false, 404, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, $"Không tìm thấy cuộc gọi '{id}'.");

        var refs = await db.CallCallBizRefs.Where(x => x.CallId == id).ToListAsync();
        if (refs.Count > 0) db.CallCallBizRefs.RemoveRange(refs);
        db.CallCalls.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa cuộc gọi '{id}'.");
    }

    public async Task<List<CallCallBizRef>> ListBizRefsAsync(string? callId = null)
    {
        var q = db.CallCallBizRefs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(callId)) { var id = callId.Trim(); q = q.Where(x => x.CallId == id); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CallCallBizRef? Data)> AddBizRefAsync(CallCallBizRef model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId) || string.IsNullOrWhiteSpace(model.BizRefCode))
            return (false, 400, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, "CallId và BizRefCode là bắt buộc.", null);
        var cid = model.CallId.Trim();
        if (!await db.CallCalls.AnyAsync(x => x.CallId == cid))
            return (false, 404, CallQueueErr.Call_Call_UpdateTag_InvalidCallID, $"Không tìm thấy cuộc gọi '{cid}'.", null);

        var row = new CallCallBizRef
        {
            CallId = cid,
            BizRefCode = model.BizRefCode.Trim(),
            BizType = string.IsNullOrWhiteSpace(model.BizType) ? "ETICKET" : model.BizType.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            CustomerCodeSys = model.CustomerCodeSys?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            TicketID = model.TicketID?.Trim(),
            CampaignCode = model.CampaignCode?.Trim(),
            CallDirection = model.CallDirection?.Trim(),
            AgentCode = model.AgentCode?.Trim(),
            Remark = model.Remark?.Trim()
        };
        db.CallCallBizRefs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gắn tham chiếu '{row.BizRefCode}' cho cuộc gọi '{cid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizRefAsync(int id)
    {
        var row = await db.CallCallBizRefs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, CallQueueErr.Call_Call_UpdateTag, $"Không tìm thấy BizRef #{id}.");
        db.CallCallBizRefs.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa BizRef #{id}.");
    }

    public async Task<List<CcQueue>> SearchQueuesAsync(long? queueId = null, string? alias = null, bool? isActive = null)
    {
        var q = db.CcQueues.AsNoTracking();
        if (queueId.HasValue && queueId.Value > 0) q = q.Where(x => x.QueueId == queueId.Value);
        if (!string.IsNullOrWhiteSpace(alias))
        {
            var pat = MauLike(alias);
            q = q.Where(x => EF.Functions.Like(x.Alias, pat) || (x.Description != null && EF.Functions.Like(x.Description, pat)));
        }
        if (isActive.HasValue) q = q.Where(x => x.IsActive == isActive.Value);
        return await q.OrderBy(x => x.QueueId).AsNoTracking().ToListAsync();
    }

    public Task<CcQueue?> GetQueueByIdAsync(long queueId) =>
        db.CcQueues.FirstOrDefaultAsync(x => x.QueueId == queueId);

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcQueue? Data)> CreateQueueAsync(CcQueue model, string user)
    {
        if (model == null || model.QueueId <= 0 || string.IsNullOrWhiteSpace(model.Alias))
            return (false, 400, CallQueueErr.CallCenterQueueGetById_InvalidInput, "QueueId (>0) và Alias là bắt buộc.", null);
        if (await db.CcQueues.AnyAsync(x => x.QueueId == model.QueueId))
            return (false, 409, CallQueueErr.CCQueue_Update, $"Hàng đợi #{model.QueueId} đã tồn tại.", null);

        var now = DateTime.UtcNow;
        var row = new CcQueue
        {
            QueueId = model.QueueId,
            SrcOrgID = model.SrcOrgID > 0 ? model.SrcOrgID : 1,
            NetworkID = model.NetworkID?.Trim(),
            Alias = model.Alias.Trim(),
            Description = model.Description?.Trim(),
            JoinEmpty = model.JoinEmpty,
            FailOverDest = model.FailOverDest?.Trim(),
            CalloutNumber = model.CalloutNumber?.Trim(),
            TotalTimeout = model.TotalTimeout > 0 ? model.TotalTimeout : 60,
            AgentTimeout = model.AgentTimeout > 0 ? model.AgentTimeout : 20,
            Strategy = string.IsNullOrWhiteSpace(model.Strategy) ? "ringall" : model.Strategy.Trim(),
            AudioMOH = model.AudioMOH?.Trim(),
            AudioBusy = model.AudioBusy?.Trim(),
            WebhookUrl = model.WebhookUrl?.Trim(),
            AgentPriorityDays = Math.Max(0, model.AgentPriorityDays),
            InWorkPriorityLevel = Math.Max(0, model.InWorkPriorityLevel),
            IsActive = model.IsActive,
            IsPublic = model.IsPublic,
            CreatedTime = now,
            UpdatedTime = now
        };
        db.CcQueues.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo hàng đợi '{row.Alias}' (#{row.QueueId}).", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CcQueue? Data)> UpdateQueueAsync(long queueId, CcQueueUpdateReq req, string user)
    {
        if (queueId <= 0)
            return (false, 400, CallQueueErr.CallCenterQueueUpdate_InvalidInput, "QueueId không hợp lệ.", null);
        var item = await db.CcQueues.FirstOrDefaultAsync(x => x.QueueId == queueId);
        if (item == null)
            return (false, 404, CallQueueErr.CCQueue_GetDetail, $"Không tìm thấy hàng đợi #{queueId}.", null);

        if (req.Alias != null && !string.IsNullOrWhiteSpace(req.Alias)) item.Alias = req.Alias.Trim();
        if (req.Description != null) item.Description = string.IsNullOrWhiteSpace(req.Description) ? null : req.Description.Trim();
        if (req.JoinEmpty.HasValue) item.JoinEmpty = req.JoinEmpty.Value;
        if (req.FailOverDest != null) item.FailOverDest = string.IsNullOrWhiteSpace(req.FailOverDest) ? null : req.FailOverDest.Trim();
        if (req.CalloutNumber != null) item.CalloutNumber = string.IsNullOrWhiteSpace(req.CalloutNumber) ? null : req.CalloutNumber.Trim();
        if (req.TotalTimeout.HasValue) item.TotalTimeout = Math.Max(1, req.TotalTimeout.Value);
        if (req.AgentTimeout.HasValue) item.AgentTimeout = Math.Max(1, req.AgentTimeout.Value);
        if (req.Strategy != null && !string.IsNullOrWhiteSpace(req.Strategy)) item.Strategy = req.Strategy.Trim();
        if (req.AudioMOH != null) item.AudioMOH = string.IsNullOrWhiteSpace(req.AudioMOH) ? null : req.AudioMOH.Trim();
        if (req.AudioBusy != null) item.AudioBusy = string.IsNullOrWhiteSpace(req.AudioBusy) ? null : req.AudioBusy.Trim();
        if (req.WebhookUrl != null) item.WebhookUrl = string.IsNullOrWhiteSpace(req.WebhookUrl) ? null : req.WebhookUrl.Trim();
        if (req.AgentPriorityDays.HasValue) item.AgentPriorityDays = Math.Max(0, req.AgentPriorityDays.Value);
        if (req.InWorkPriorityLevel.HasValue) item.InWorkPriorityLevel = Math.Max(0, req.InWorkPriorityLevel.Value);
        if (req.IsActive.HasValue) item.IsActive = req.IsActive.Value;
        if (req.IsPublic.HasValue) item.IsPublic = req.IsPublic.Value;
        item.UpdatedTime = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật hàng đợi #{queueId}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteQueueAsync(long queueId)
    {
        if (queueId <= 0)
            return (false, 400, CallQueueErr.CallCenterQueueGetById_InvalidInput, "QueueId không hợp lệ.");
        var item = await db.CcQueues.FirstOrDefaultAsync(x => x.QueueId == queueId);
        if (item == null)
            return (false, 404, CallQueueErr.CCQueue_GetDetail, $"Không tìm thấy hàng đợi #{queueId}.");
        db.CcQueues.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa hàng đợi #{queueId}.");
    }
}
