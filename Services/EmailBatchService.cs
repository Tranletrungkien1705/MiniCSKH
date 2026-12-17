using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EmailBatchPage(List<EmailBatchSendEmail> Items, int Total, int Page, int PageSize);
public record EmailBatchDetail(EmailBatchSendEmail Batch, List<EmailBatchSendEmailTo> ToList, List<EmailBatchSendEmailBcc> BccList);
public record EmailBatchUpdateReq(
    string? Subject = null,
    string? BodyText = null,
    string? BodyHTML = null,
    string? Status = null,
    List<string>? Lst_Email_BatchSendEmailTo = null,
    List<string>? Lst_Email_BatchSendEmailBCC = null);

public interface IEmailBatchService
{
    Task<EmailBatchPage> SearchBatchesAsync(string? batchCode = null, string? subject = null, string? status = null, int page = 1, int pageSize = 20);
    Task<EmailBatchDetail?> GetDetailAsync(string batchCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EmailBatchSendEmail? Data)> CreateBatchAsync(EmailBatchSendEmail model, IEnumerable<string>? toEmails, IEnumerable<string>? bccEmails, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EmailBatchSendEmail? Data)> UpdateBatchAsync(string batchCode, EmailBatchUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EmailBatchSendEmail? Data)> SendBatchAsync(string batchCode, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBatchAsync(string batchCode);
}

public class EmailBatchService(AppDbContext db) : IEmailBatchService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<EmailBatchPage> SearchBatchesAsync(string? batchCode = null, string? subject = null, string? status = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.EmailBatchSendEmails.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(batchCode)) { var c = batchCode.Trim(); q = q.Where(x => x.BatchCode == c); }
        if (!string.IsNullOrWhiteSpace(subject))
        {
            var pat = MauLike(subject);
            q = q.Where(x => EF.Functions.Like(x.Subject, pat));
        }
        if (!string.IsNullOrWhiteSpace(status)) { var st = status.Trim(); q = q.Where(x => x.Status == st); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public async Task<EmailBatchDetail?> GetDetailAsync(string batchCode)
    {
        if (string.IsNullOrWhiteSpace(batchCode)) return null;
        var c = batchCode.Trim();
        var batch = await db.EmailBatchSendEmails.FirstOrDefaultAsync(x => x.BatchCode == c);
        if (batch == null) return null;
        var toList = await db.EmailBatchSendEmailTos.Where(x => x.BatchCode == c).OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        var bccList = await db.EmailBatchSendEmailBccs.Where(x => x.BatchCode == c).OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        return new(batch, toList, bccList);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EmailBatchSendEmail? Data)> CreateBatchAsync(
        EmailBatchSendEmail model, IEnumerable<string>? toEmails, IEnumerable<string>? bccEmails, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BatchCode) || string.IsNullOrWhiteSpace(model.Subject))
            return (false, 400, EmailBatchErr.Email_BatchSendEmail_SaveAndSend, "BatchCode và Subject không được trống.", null);
        var code = model.BatchCode.Trim();
        if (await db.EmailBatchSendEmails.AnyAsync(x => x.BatchCode == code))
            return (false, 409, EmailBatchErr.Email_BatchSendEmail_CheckDB_BatchSendEmailExist, $"Lô email '{code}' đã tồn tại.", null);

        var toList = (toEmails ?? []).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (toList.Count == 0)
            return (false, 400, EmailBatchErr.Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailToTblNotFound, "Cần ít nhất 1 email người nhận (To).", null);

        var now = NowStr();
        var row = new EmailBatchSendEmail
        {
            BatchCode = code,
            Subject = model.Subject.Trim(),
            BodyText = model.BodyText?.Trim(),
            BodyHTML = model.BodyHTML?.Trim(),
            Status = string.IsNullOrWhiteSpace(model.Status) ? "PENDING" : model.Status.Trim(),
            CreateDTimeUTC = now,
            CreateBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.EmailBatchSendEmails.Add(row);
        foreach (var em in toList)
            db.EmailBatchSendEmailTos.Add(new EmailBatchSendEmailTo { BatchCode = code, EmailCode = em, LogLUDTimeUTC = now, LogLUBy = user });
        foreach (var bcc in (bccEmails ?? []).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
            db.EmailBatchSendEmailBccs.Add(new EmailBatchSendEmailBcc { BatchCode = code, EmailCode = bcc, LogLUDTimeUTC = now, LogLUBy = user });

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo lô email '{code}' ({toList.Count} To).", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EmailBatchSendEmail? Data)> UpdateBatchAsync(string batchCode, EmailBatchUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(batchCode))
            return (false, 400, EmailBatchErr.Email_BatchSendEmail_SaveAndSend, "Thiếu BatchCode.", null);
        var code = batchCode.Trim();
        var item = await db.EmailBatchSendEmails.FirstOrDefaultAsync(x => x.BatchCode == code);
        if (item == null)
            return (false, 404, EmailBatchErr.Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound, $"Không tìm thấy lô email '{code}'.", null);

        var now = NowStr();
        if (req.Subject != null && !string.IsNullOrWhiteSpace(req.Subject)) item.Subject = req.Subject.Trim();
        if (req.BodyText != null) item.BodyText = string.IsNullOrWhiteSpace(req.BodyText) ? null : req.BodyText.Trim();
        if (req.BodyHTML != null) item.BodyHTML = string.IsNullOrWhiteSpace(req.BodyHTML) ? null : req.BodyHTML.Trim();
        if (req.Status != null && !string.IsNullOrWhiteSpace(req.Status)) item.Status = req.Status.Trim();

        // Anti-wipe: chỉ cập nhật danh sách To/BCC khi caller gửi tường minh (!= null)
        if (req.Lst_Email_BatchSendEmailTo != null)
        {
            var oldTo = await db.EmailBatchSendEmailTos.Where(x => x.BatchCode == code).ToListAsync();
            if (oldTo.Count > 0) db.EmailBatchSendEmailTos.RemoveRange(oldTo);
            foreach (var em in req.Lst_Email_BatchSendEmailTo.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
                db.EmailBatchSendEmailTos.Add(new EmailBatchSendEmailTo { BatchCode = code, EmailCode = em, LogLUDTimeUTC = now, LogLUBy = user });
        }
        if (req.Lst_Email_BatchSendEmailBCC != null)
        {
            var oldBcc = await db.EmailBatchSendEmailBccs.Where(x => x.BatchCode == code).ToListAsync();
            if (oldBcc.Count > 0) db.EmailBatchSendEmailBccs.RemoveRange(oldBcc);
            foreach (var bcc in req.Lst_Email_BatchSendEmailBCC.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
                db.EmailBatchSendEmailBccs.Add(new EmailBatchSendEmailBcc { BatchCode = code, EmailCode = bcc, LogLUDTimeUTC = now, LogLUBy = user });
        }

        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật lô email '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EmailBatchSendEmail? Data)> SendBatchAsync(string batchCode, string user)
    {
        if (string.IsNullOrWhiteSpace(batchCode))
            return (false, 400, EmailBatchErr.Email_BatchSendEmail_Send, "Thiếu BatchCode.", null);
        var code = batchCode.Trim();
        var item = await db.EmailBatchSendEmails.FirstOrDefaultAsync(x => x.BatchCode == code);
        if (item == null)
            return (false, 404, EmailBatchErr.Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound, $"Không tìm thấy lô email '{code}'.", null);
        if (item.Status == "SENT")
            return (false, 409, EmailBatchErr.Email_BatchSendEmail_CheckDB_StatusNotMatched, $"Lô email '{code}' đã được gửi trước đó.", null);

        item.Status = "SENT";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã phát hành gửi lô email '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBatchAsync(string batchCode)
    {
        if (string.IsNullOrWhiteSpace(batchCode))
            return (false, 400, EmailBatchErr.Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound, "Thiếu BatchCode.");
        var code = batchCode.Trim();
        var item = await db.EmailBatchSendEmails.FirstOrDefaultAsync(x => x.BatchCode == code);
        if (item == null)
            return (false, 404, EmailBatchErr.Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound, $"Không tìm thấy lô email '{code}'.");

        var tos = await db.EmailBatchSendEmailTos.Where(x => x.BatchCode == code).ToListAsync();
        var bccs = await db.EmailBatchSendEmailBccs.Where(x => x.BatchCode == code).ToListAsync();
        if (tos.Count > 0) db.EmailBatchSendEmailTos.RemoveRange(tos);
        if (bccs.Count > 0) db.EmailBatchSendEmailBccs.RemoveRange(bccs);
        db.EmailBatchSendEmails.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa lô email '{code}'.");
    }
}
