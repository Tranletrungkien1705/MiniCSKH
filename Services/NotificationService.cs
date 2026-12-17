using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record NotificationResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, Notification? Data = null);

public record NotificationPage(List<Notification> Items, int Total, int Page, int PageSize, int UnreadCount);

public record NotificationUpdateReq(
    string? Title = null,
    string? Content = null,
    DateTime? SendDate = null,
    string? ReceiverCode = null,
    bool? IsRead = null,
    int? Status = null,
    string? NNTCode = null);

public interface INotificationService
{
    Task<NotificationPage> SearchAsync(string? title = null, bool? isRead = null, DateTime? fromDate = null, DateTime? toDate = null, string? receiverCode = null, int page = 1, int pageSize = 20);
    Task<Notification?> GetByNotifyIdAsync(string notifyId);
    Task<NotificationResult> CreateAsync(Notification model, string currentUser);
    Task<NotificationResult> UpdateAsync(string notifyId, NotificationUpdateReq req, string currentUser);
    Task<NotificationResult> MarkAsReadAsync(string notifyId, string currentUser, bool isAdmin = false, bool isRead = true);
    Task<NotificationResult> DeleteAsync(string notifyId);
    Task<Msg_MessageOA_ZaloTemplate?> BuildZaloTemplateAsync(string notifyId);
}

/// <summary>
/// Tầng nghiệp vụ Hệ thống Thông báo — port 1:1 <c>NotificationController.cs</c> (<c>Notification</c>).
/// </summary>
public partial class NotificationService(AppDbContext db) : INotificationService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    [GeneratedRegex(@"<script\b", RegexOptions.IgnoreCase)]
    private static partial Regex ScriptTagRegex();

    private static string? ValidateContent(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return "Nội dung thông báo không được để trống.";
        var c = content.Trim();
        if (c.Length > 4000)
            return "Nội dung thông báo tối đa 4000 ký tự.";
        if (ScriptTagRegex().IsMatch(c))
            return "Nội dung thông báo chứa thẻ script không hợp lệ.";
        return null;
    }

    private async Task<(bool Ok, string NormalizedReceiver)> ValidateReceiverAsync(string? receiverCode)
    {
        if (string.IsNullOrWhiteSpace(receiverCode))
            return (false, "");

        var rcv = receiverCode.Trim();
        if (rcv.Length > 100) return (false, rcv);

        if (string.Equals(rcv, NotificationConst.RECEIVER_ALL, StringComparison.OrdinalIgnoreCase))
            return (true, NotificationConst.RECEIVER_ALL);
        if (string.Equals(rcv, "SYSTEM", StringComparison.OrdinalIgnoreCase))
            return (true, "SYSTEM");

        var rcvLower = rcv.ToLowerInvariant();
        var agent = await db.Agents.FirstOrDefaultAsync(a => a.IsActive && a.Email.ToLower() == rcvLower);
        if (agent != null) return (true, agent.Email);

        var cust = await db.MstCustomers.FirstOrDefaultAsync(c => c.Status == MstCustomerConst.STATUS_ACTIVE && c.CustomerCode.ToLower() == rcvLower);
        if (cust != null) return (true, cust.CustomerCode);

        return (false, rcv);
    }

    public async Task<NotificationPage> SearchAsync(
        string? title = null, bool? isRead = null, DateTime? fromDate = null, DateTime? toDate = null,
        string? receiverCode = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.Notifications.AsQueryable();
        if (!string.IsNullOrWhiteSpace(title))
        {
            var m = MauLike(title);
            query = query.Where(x => EF.Functions.Like(x.Title, m));
        }
        if (isRead.HasValue)
            query = query.Where(x => x.IsRead == isRead.Value);
        if (fromDate.HasValue)
        {
            var start = fromDate.Value.Date;
            query = query.Where(x => x.SendDate >= start);
        }
        if (toDate.HasValue)
        {
            var endExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(x => x.SendDate < endExclusive);
        }
        if (!string.IsNullOrWhiteSpace(receiverCode))
        {
            var rcv = receiverCode.Trim();
            query = query.Where(x => x.ReceiverCode == rcv || x.ReceiverCode == NotificationConst.RECEIVER_ALL);
        }

        var total = await query.CountAsync();
        var unreadCount = await query.CountAsync(x => !x.IsRead);
        var items = await query
            .OrderByDescending(x => x.SendDate)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new NotificationPage(items, total, page, pageSize, unreadCount);
    }

    public Task<Notification?> GetByNotifyIdAsync(string notifyId)
    {
        if (string.IsNullOrWhiteSpace(notifyId)) return Task.FromResult<Notification?>(null);
        var id = notifyId.Trim();
        return db.Notifications.FirstOrDefaultAsync(x => x.NotifyID == id);
    }

    public async Task<NotificationResult> CreateAsync(Notification model, string currentUser)
    {
        if (model == null)
            return new(false, 400, NotificationErr.InvalidInput, "Dữ liệu thông báo không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.Title))
            return new(false, 400, NotificationErr.Notification_EmptyTitle, "Tiêu đề thông báo không được để trống.");

        var title = model.Title.Trim();
        if (title.Length > 250)
            return new(false, 400, NotificationErr.Notification_TitleTooLong, "Tiêu đề thông báo tối đa 250 ký tự.");

        if (string.IsNullOrWhiteSpace(model.Content))
            return new(false, 400, NotificationErr.Notification_EmptyContent, "Nội dung thông báo không được để trống.");
        var contentErr = ValidateContent(model.Content);
        if (contentErr != null)
            return new(false, 400, NotificationErr.Notification_InvalidContent, contentErr);

        if (string.IsNullOrWhiteSpace(model.ReceiverCode))
            return new(false, 400, NotificationErr.Notification_EmptyReceiver, "Người nhận thông báo không được để trống.");

        var (rcvOk, normalizedReceiver) = await ValidateReceiverAsync(model.ReceiverCode);
        if (!rcvOk)
            return new(false, 400, NotificationErr.Notification_InvalidReceiver,
                $"Người nhận '{model.ReceiverCode}' không tồn tại hoặc không có quyền nhận thông báo.");

        if (!NotificationConst.ValidStatuses.Contains(model.Status))
            return new(false, 400, NotificationErr.Notification_InvalidStatus, $"Trạng thái '{model.Status}' không hợp lệ (0/1/2).");

        var notifyId = string.IsNullOrWhiteSpace(model.NotifyID)
            ? $"NTF{DateTime.Now:yyMMddHHmmss}{Random.Shared.Next(10, 99)}"
            : model.NotifyID.Trim();
        if (notifyId.Length > 50)
            return new(false, 400, NotificationErr.InvalidInput, "NotifyID tối đa 50 ký tự.");

        if (await db.Notifications.AnyAsync(x => x.NotifyID == notifyId))
            return new(false, 409, NotificationErr.Notification_Existed, $"Mã thông báo '{notifyId}' đã tồn tại.");

        model.NotifyID = notifyId;
        model.Title = title;
        model.Content = model.Content.Trim();
        model.SendDate = model.SendDate == default ? DateTime.Now : model.SendDate;
        model.SenderCode = string.IsNullOrWhiteSpace(model.SenderCode) ? currentUser : model.SenderCode.Trim();
        model.ReceiverCode = normalizedReceiver;
        model.NNTCode = string.IsNullOrWhiteSpace(model.NNTCode) ? null : model.NNTCode.Trim();

        db.Notifications.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo thông báo '{model.NotifyID}'.", model);
    }

    public async Task<NotificationResult> UpdateAsync(string notifyId, NotificationUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(notifyId))
            return new(false, 400, NotificationErr.InvalidInput, "Thiếu mã thông báo.");

        var existing = await GetByNotifyIdAsync(notifyId);
        if (existing == null)
            return new(false, 404, NotificationErr.Notification_NotFound, $"Không tìm thấy thông báo '{notifyId}'.");

        if (req.Title != null)
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                return new(false, 400, NotificationErr.Notification_EmptyTitle, "Tiêu đề thông báo không được để trống.");
            if (req.Title.Trim().Length > 250)
                return new(false, 400, NotificationErr.Notification_TitleTooLong, "Tiêu đề thông báo tối đa 250 ký tự.");
        }

        if (req.Content != null)
        {
            if (string.IsNullOrWhiteSpace(req.Content))
                return new(false, 400, NotificationErr.Notification_EmptyContent, "Nội dung thông báo không được để trống.");
            var contentErr = ValidateContent(req.Content);
            if (contentErr != null)
                return new(false, 400, NotificationErr.Notification_InvalidContent, contentErr);
        }

        string? normalizedReceiver = null;
        if (req.ReceiverCode != null)
        {
            if (string.IsNullOrWhiteSpace(req.ReceiverCode))
                return new(false, 400, NotificationErr.Notification_EmptyReceiver, "Người nhận không được để trống.");
            var (rcvOk, norm) = await ValidateReceiverAsync(req.ReceiverCode);
            if (!rcvOk)
                return new(false, 400, NotificationErr.Notification_InvalidReceiver,
                    $"Người nhận '{req.ReceiverCode}' không tồn tại hoặc không có quyền nhận thông báo.");
            normalizedReceiver = norm;
        }

        if (req.Status.HasValue && !NotificationConst.ValidStatuses.Contains(req.Status.Value))
            return new(false, 400, NotificationErr.Notification_InvalidStatus, $"Trạng thái '{req.Status.Value}' không hợp lệ (0/1/2).");

        if (req.Title != null) existing.Title = req.Title.Trim();
        if (req.Content != null) existing.Content = req.Content.Trim();
        if (req.SendDate.HasValue) existing.SendDate = req.SendDate.Value;
        if (normalizedReceiver != null) existing.ReceiverCode = normalizedReceiver;
        if (req.IsRead.HasValue) existing.IsRead = req.IsRead.Value;
        if (req.Status.HasValue) existing.Status = req.Status.Value;
        if (req.NNTCode != null) existing.NNTCode = string.IsNullOrWhiteSpace(req.NNTCode) ? null : req.NNTCode.Trim();

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật thông báo '{existing.NotifyID}'.", existing);
    }

    public async Task<NotificationResult> MarkAsReadAsync(string notifyId, string currentUser, bool isAdmin = false, bool isRead = true)
    {
        if (string.IsNullOrWhiteSpace(notifyId))
            return new(false, 400, NotificationErr.InvalidInput, "Thiếu mã thông báo.");

        var existing = await GetByNotifyIdAsync(notifyId);
        if (existing == null)
            return new(false, 404, NotificationErr.Notification_NotFound, $"Không tìm thấy thông báo '{notifyId}'.");

        var isRecipient = string.Equals(existing.ReceiverCode, NotificationConst.RECEIVER_ALL, StringComparison.OrdinalIgnoreCase)
            || string.Equals(existing.ReceiverCode, currentUser, StringComparison.OrdinalIgnoreCase)
            || string.Equals(existing.SenderCode, currentUser, StringComparison.OrdinalIgnoreCase);

        if (!isAdmin && !isRecipient)
            return new(false, 403, NotificationErr.Notification_AccessDenied,
                $"Người dùng '{currentUser}' không có quyền thao tác thông báo của '{existing.ReceiverCode}'.");

        existing.IsRead = isRead;
        await db.SaveChangesAsync();
        return new(true, 200, null, isRead ? "Đã đánh dấu đã đọc." : "Đã đánh dấu chưa đọc.", existing);
    }

    public async Task<NotificationResult> DeleteAsync(string notifyId)
    {
        if (string.IsNullOrWhiteSpace(notifyId))
            return new(false, 400, NotificationErr.InvalidInput, "Thiếu mã thông báo.");

        var existing = await GetByNotifyIdAsync(notifyId);
        if (existing == null)
            return new(false, 404, NotificationErr.Notification_NotFound, $"Không tìm thấy thông báo '{notifyId}'.");

        db.Notifications.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa thông báo '{existing.NotifyID}'.");
    }

    public async Task<Msg_MessageOA_ZaloTemplate?> BuildZaloTemplateAsync(string notifyId)
    {
        var n = await GetByNotifyIdAsync(notifyId);
        if (n == null) return null;

        return new Msg_MessageOA_ZaloTemplate
        {
            recipient = new ZaloRecipient { user_id = n.ReceiverCode },
            message = new ZaloMessage
            {
                text = $"[{n.Title}] {n.Content}",
                attachment = new ZaloAttachment
                {
                    type = "template",
                    payload = new ZaloPayload
                    {
                        template_type = "request_user_info",
                        elements =
                        [
                            new ZaloElement { media_type = "notification", attachment_id = n.NotifyID }
                        ]
                    }
                }
            }
        };
    }
}
