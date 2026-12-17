using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSubmissionFormMessageUpdateReq(
    string? Message = null,
    string? SubTitle = null,
    string? FlagActive = null,
    string? SubTitleSend = null,
    string? MessageSend = null,
    string? EmailFrom = null,
    string? EmailTo = null,
    List<MstSubmissionFormZns>? Lst_Mst_SubmissionFormZNS = null);

public record MstOaUpdateReq(string? OAName = null, string? OAAvatar = null, string? FlagActive = null, string? OaType = null, string? AppId = null, int? FollowerCount = null, int? ZnsTemplateCount = null, string? WebhookStatus = null);

public interface ISubmissionOaNotifyService
{
    Task<List<MstSubmissionFormMessage>> ListFormMessagesAsync(string? subFormCode = null, string? flagActive = null);
    Task<MstSubmissionFormMessage?> GetFormMessageAsync(string subFormCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSubmissionFormMessage? Data)> CreateFormMessageAsync(MstSubmissionFormMessage model, List<MstSubmissionFormZns>? znsParams, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSubmissionFormMessage? Data)> UpdateFormMessageAsync(string subFormCode, MstSubmissionFormMessageUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFormMessageAsync(string subFormCode);

    Task<List<MstSubmissionFormZns>> ListFormZnsAsync(string? subFormCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSubmissionFormZns? Data)> AddFormZnsAsync(MstSubmissionFormZns model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFormZnsAsync(int id);

    Task<List<MstOa>> ListOasAsync(string? oaid = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOa? Data)> CreateOaAsync(MstOa model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOa? Data)> UpdateOaAsync(string oaid, MstOaUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOaAsync(string oaid);

    Task<List<MstManageNotify>> ListManageNotifiesAsync(string? userCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstManageNotify? Data)> AddManageNotifyAsync(MstManageNotify model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteManageNotifyAsync(string userCode);
}

public class SubmissionOaNotifyService(AppDbContext db) : ISubmissionOaNotifyService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstSubmissionFormMessage>> ListFormMessagesAsync(string? subFormCode = null, string? flagActive = null)
    {
        var q = db.MstSubmissionFormMessages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(subFormCode)) { var c = subFormCode.Trim(); q = q.Where(x => x.SubFormCode == c); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<MstSubmissionFormMessage?> GetFormMessageAsync(string subFormCode)
    {
        if (string.IsNullOrWhiteSpace(subFormCode)) return Task.FromResult<MstSubmissionFormMessage?>(null);
        var c = subFormCode.Trim();
        return db.MstSubmissionFormMessages.FirstOrDefaultAsync(x => x.SubFormCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSubmissionFormMessage? Data)> CreateFormMessageAsync(MstSubmissionFormMessage model, List<MstSubmissionFormZns>? znsParams, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SubFormCode) || string.IsNullOrWhiteSpace(model.Message))
            return (false, 400, SubmissionOaNotifyErr.Mst_SubmissionForm_SaveX_InvalidSubFormCode, "SubFormCode và Message không được trống.", null);
        var c = model.SubFormCode.Trim();
        if (await db.MstSubmissionFormMessages.AnyAsync(x => x.SubFormCode == c))
            return (false, 409, SubmissionOaNotifyErr.Mst_SubmissionForm_CheckDB_SubFormCodeExist, $"Biểu mẫu '{c}' đã tồn tại.", null);

        var now = NowStr();
        var row = new MstSubmissionFormMessage
        {
            SubFormCode = c,
            Message = model.Message.Trim(),
            SubTitle = model.SubTitle?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            SubTitleSend = model.SubTitleSend?.Trim(),
            MessageSend = model.MessageSend?.Trim(),
            EmailFrom = model.EmailFrom?.Trim(),
            EmailTo = model.EmailTo?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.MstSubmissionFormMessages.Add(row);

        if (znsParams != null && znsParams.Count > 0)
        {
            foreach (var p in znsParams.Where(x => !string.IsNullOrWhiteSpace(x.ParamSFCodeZNS)))
            {
                db.MstSubmissionFormZnses.Add(new MstSubmissionFormZns
                {
                    SubFormCode = c,
                    ParamSFCodeZNS = p.ParamSFCodeZNS.Trim(),
                    SourceDataType = p.SourceDataType?.Trim(),
                    ParamSFCode = p.ParamSFCode?.Trim(),
                    ParamValue = p.ParamValue?.Trim(),
                    ParamSFName = p.ParamSFName?.Trim(),
                    ParamSFType = p.ParamSFType?.Trim(),
                    FlagActive = string.IsNullOrWhiteSpace(p.FlagActive) ? "1" : p.FlagActive.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo biểu mẫu '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSubmissionFormMessage? Data)> UpdateFormMessageAsync(string subFormCode, MstSubmissionFormMessageUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(subFormCode))
            return (false, 400, SubmissionOaNotifyErr.Mst_SubmissionForm_SaveX_InvalidSubFormCode, "Thiếu SubFormCode.", null);
        var c = subFormCode.Trim();
        var item = await db.MstSubmissionFormMessages.FirstOrDefaultAsync(x => x.SubFormCode == c);
        if (item == null) return (false, 404, SubmissionOaNotifyErr.Mst_SubmissionForm_CheckDB_SubFormCodeNotFound, $"Không tìm thấy biểu mẫu '{c}'.", null);

        if (req.Message != null)
        {
            if (string.IsNullOrWhiteSpace(req.Message))
                return (false, 400, SubmissionOaNotifyErr.Mst_SubmissionForm_Save_InvalidInput, "Message không được rỗng.", null);
            item.Message = req.Message.Trim();
        }
        if (req.SubTitle != null) item.SubTitle = req.SubTitle.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.SubTitleSend != null) item.SubTitleSend = req.SubTitleSend.Trim();
        if (req.MessageSend != null) item.MessageSend = req.MessageSend.Trim();
        if (req.EmailFrom != null) item.EmailFrom = req.EmailFrom.Trim();
        if (req.EmailTo != null) item.EmailTo = req.EmailTo.Trim();

        var now = NowStr();
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;

        // Anti-wipe: chỉ thay tham số ZNS khi Lst_Mst_SubmissionFormZNS != null
        if (req.Lst_Mst_SubmissionFormZNS != null)
        {
            var old = await db.MstSubmissionFormZnses.Where(x => x.SubFormCode == c).ToListAsync();
            db.MstSubmissionFormZnses.RemoveRange(old);
            foreach (var p in req.Lst_Mst_SubmissionFormZNS.Where(x => !string.IsNullOrWhiteSpace(x.ParamSFCodeZNS)))
            {
                db.MstSubmissionFormZnses.Add(new MstSubmissionFormZns
                {
                    SubFormCode = c,
                    ParamSFCodeZNS = p.ParamSFCodeZNS.Trim(),
                    SourceDataType = p.SourceDataType?.Trim(),
                    ParamSFCode = p.ParamSFCode?.Trim(),
                    ParamValue = p.ParamValue?.Trim(),
                    ParamSFName = p.ParamSFName?.Trim(),
                    ParamSFType = p.ParamSFType?.Trim(),
                    FlagActive = string.IsNullOrWhiteSpace(p.FlagActive) ? "1" : p.FlagActive.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật biểu mẫu '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFormMessageAsync(string subFormCode)
    {
        if (string.IsNullOrWhiteSpace(subFormCode))
            return (false, 400, SubmissionOaNotifyErr.Mst_SubmissionForm_SaveX_InvalidSubFormCode, "Thiếu SubFormCode.");
        var c = subFormCode.Trim();
        var item = await db.MstSubmissionFormMessages.FirstOrDefaultAsync(x => x.SubFormCode == c);
        if (item == null) return (false, 404, SubmissionOaNotifyErr.Mst_SubmissionForm_CheckDB_SubFormCodeNotFound, $"Không tìm thấy biểu mẫu '{c}'.");
        var children = await db.MstSubmissionFormZnses.Where(x => x.SubFormCode == c).ToListAsync();
        db.MstSubmissionFormZnses.RemoveRange(children);
        db.MstSubmissionFormMessages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa biểu mẫu '{c}'.");
    }

    public async Task<List<MstSubmissionFormZns>> ListFormZnsAsync(string? subFormCode = null)
    {
        var q = db.MstSubmissionFormZnses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(subFormCode)) { var c = subFormCode.Trim(); q = q.Where(x => x.SubFormCode == c); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSubmissionFormZns? Data)> AddFormZnsAsync(MstSubmissionFormZns model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SubFormCode) || string.IsNullOrWhiteSpace(model.ParamSFCodeZNS))
            return (false, 400, SubmissionOaNotifyErr.Mst_SubmissionFormZNS_Save_Mst_SubmissionFormNotFound, "SubFormCode và ParamSFCodeZNS không được trống.", null);
        var c = model.SubFormCode.Trim();
        var pz = model.ParamSFCodeZNS.Trim();
        if (await db.MstSubmissionFormZnses.AnyAsync(x => x.SubFormCode == c && x.ParamSFCodeZNS == pz))
            return (false, 409, SubmissionOaNotifyErr.Mst_SubmissionForm_CheckDB_SubFormCodeExist, $"Tham số '{pz}' đã tồn tại trong biểu mẫu '{c}'.", null);
        var row = new MstSubmissionFormZns
        {
            SubFormCode = c,
            ParamSFCodeZNS = pz,
            SourceDataType = model.SourceDataType?.Trim(),
            ParamSFCode = model.ParamSFCode?.Trim(),
            ParamValue = model.ParamValue?.Trim(),
            ParamSFName = model.ParamSFName?.Trim(),
            ParamSFType = model.ParamSFType?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSubmissionFormZnses.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm tham số ZNS '{pz}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFormZnsAsync(int id)
    {
        var item = await db.MstSubmissionFormZnses.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SubmissionOaNotifyErr.Mst_SubmissionFormZNS_Save_Mst_SubmissionFormNotFound, $"Không tìm thấy tham số ZNS #{id}.");
        db.MstSubmissionFormZnses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa tham số ZNS #{id}.");
    }

    public async Task<List<MstOa>> ListOasAsync(string? oaid = null, string? flagActive = null)
    {
        var q = db.MstOas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(oaid)) { var id = oaid.Trim(); q = q.Where(x => x.OAID == id); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOa? Data)> CreateOaAsync(MstOa model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.OAID) || string.IsNullOrWhiteSpace(model.OAName))
            return (false, 400, SubmissionOaNotifyErr.Mst_Channel_Save_Mst_OANotFound, "OAID và OAName không được trống.", null);
        var id = model.OAID.Trim();
        if (await db.MstOas.AnyAsync(x => x.OAID == id))
            return (false, 409, SubmissionOaNotifyErr.MstSv_Mst_OA_GetByOAIDX, $"OA '{id}' đã tồn tại.", null);
        var row = new MstOa
        {
            OAID = id,
            OAName = model.OAName.Trim(),
            OAAvatar = model.OAAvatar?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            OaType = model.OaType?.Trim(),
            AppId = model.AppId?.Trim(),
            FollowerCount = model.FollowerCount,
            ZnsTemplateCount = model.ZnsTemplateCount,
            WebhookStatus = model.WebhookStatus?.Trim()
        };
        db.MstOas.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm OA '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOa? Data)> UpdateOaAsync(string oaid, MstOaUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(oaid))
            return (false, 400, SubmissionOaNotifyErr.Mst_Channel_Save_Mst_OANotFound, "Thiếu OAID.", null);
        var id = oaid.Trim();
        var item = await db.MstOas.FirstOrDefaultAsync(x => x.OAID == id);
        if (item == null) return (false, 404, SubmissionOaNotifyErr.Mst_Channel_Save_Mst_OANotFound, $"Không tìm thấy OA '{id}'.", null);
        if (req.OAName != null)
        {
            if (string.IsNullOrWhiteSpace(req.OAName))
                return (false, 400, SubmissionOaNotifyErr.MstSv_Mst_OA_GetByOAIDX, "OAName không được rỗng.", null);
            item.OAName = req.OAName.Trim();
        }
        if (req.OAAvatar != null) item.OAAvatar = req.OAAvatar.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.OaType != null) item.OaType = req.OaType.Trim();
        if (req.AppId != null) item.AppId = req.AppId.Trim();
        if (req.FollowerCount.HasValue) item.FollowerCount = req.FollowerCount.Value;
        if (req.ZnsTemplateCount.HasValue) item.ZnsTemplateCount = req.ZnsTemplateCount.Value;
        if (req.WebhookStatus != null) item.WebhookStatus = req.WebhookStatus.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OA '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOaAsync(string oaid)
    {
        if (string.IsNullOrWhiteSpace(oaid))
            return (false, 400, SubmissionOaNotifyErr.Mst_Channel_Save_Mst_OANotFound, "Thiếu OAID.");
        var id = oaid.Trim();
        var item = await db.MstOas.FirstOrDefaultAsync(x => x.OAID == id);
        if (item == null) return (false, 404, SubmissionOaNotifyErr.Mst_Channel_Save_Mst_OANotFound, $"Không tìm thấy OA '{id}'.");
        db.MstOas.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OA '{id}'.");
    }

    public async Task<List<MstManageNotify>> ListManageNotifiesAsync(string? userCode = null)
    {
        var q = db.MstManageNotifies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstManageNotify? Data)> AddManageNotifyAsync(MstManageNotify model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserCode) || string.IsNullOrWhiteSpace(model.UserName))
            return (false, 400, SubmissionOaNotifyErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode, "UserCode và UserName không được trống.", null);
        var u = model.UserCode.Trim();
        if (await db.MstManageNotifies.AnyAsync(x => x.UserCode == u))
            return (false, 409, SubmissionOaNotifyErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidInput, $"Người nhận thông báo '{u}' đã tồn tại.", null);
        var row = new MstManageNotify
        {
            UserCode = u,
            UserName = model.UserName.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            UserEmail = model.UserEmail?.Trim(),
            DepartmentCode = model.DepartmentCode?.Trim(),
            NotifyChannels = model.NotifyChannels?.Trim(),
            ReceiveSlaBreach = model.ReceiveSlaBreach,
            ReceiveMissedCall = model.ReceiveMissedCall,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim()
        };
        db.MstManageNotifies.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm người nhận thông báo '{u}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteManageNotifyAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return (false, 400, SubmissionOaNotifyErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidAgentCode, "Thiếu UserCode.");
        var u = userCode.Trim();
        var item = await db.MstManageNotifies.FirstOrDefaultAsync(x => x.UserCode == u);
        if (item == null) return (false, 404, SubmissionOaNotifyErr.Mst_EstablishReceiveNotifyETicket_Save_InvalidInput, $"Không tìm thấy '{u}'.");
        db.MstManageNotifies.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa người nhận thông báo '{u}'.");
    }
}
