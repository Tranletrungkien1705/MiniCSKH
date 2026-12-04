namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 4 — Cụm 3: Hệ thống Thông báo):
//   - 12.Dev.Common/idn.SkyCS.Common/ModelsUI/Msg_MessageOA_ZaloTemplate.cs
//   - Notification / NotifyRemindETicket
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số trạng thái thông báo Notification.</summary>
public static class NotificationConst
{
    public const int STATUS_DRAFT = 0;
    public const int STATUS_SENT = 1;
    public const int STATUS_CANCELLED = 2;

    public const string RECEIVER_ALL = "ALL";

    public static readonly int[] ValidStatuses = [STATUS_DRAFT, STATUS_SENT, STATUS_CANCELLED];

    public static string StatusName(int status) => status switch
    {
        STATUS_DRAFT => "Nháp / Chờ gửi",
        STATUS_SENT => "Đã gửi",
        STATUS_CANCELLED => "Đã thu hồi",
        _ => $"Khác ({status})"
    };
}

/// <summary>Mã lỗi chuẩn hóa cho module Notification.</summary>
public static class NotificationErr
{
    public const string Notification_NotFound = "ErridnSkyCS.Notification_NotFound";
    public const string Notification_Existed = "ErridnSkyCS.Notification_Existed";
    public const string Notification_EmptyTitle = "ErridnSkyCS.Notification_EmptyTitle";
    public const string Notification_TitleTooLong = "ErridnSkyCS.Notification_TitleTooLong";
    public const string Notification_EmptyContent = "ErridnSkyCS.Notification_EmptyContent";
    public const string Notification_InvalidContent = "ErridnSkyCS.Notification_InvalidContent";
    public const string Notification_EmptyReceiver = "ErridnSkyCS.Notification_EmptyReceiver";
    public const string Notification_InvalidReceiver = "ErridnSkyCS.Notification_InvalidReceiver";
    public const string Notification_AccessDenied = "ErridnSkyCS.Notification_AccessDenied";
    public const string Notification_InvalidStatus = "ErridnSkyCS.Notification_InvalidStatus";
    public const string InvalidInput = "ErridnSkyCS.Notification_InvalidInput";
}

/// <summary>
/// Thông báo hệ thống CSKH. Port 1:1 <c>NotificationController.cs</c> — bảng <c>Notification</c>.
/// </summary>
public class Notification : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string NotifyID { get; set; } = "";                 // Mã thông báo (PK nghiệp vụ, varchar 50)
    public string Title { get; set; } = "";                    // Tiêu đề thông báo (bắt buộc, tối đa 250)
    public string Content { get; set; } = "";                  // Nội dung thông báo (bắt buộc, tối đa 4000)
    public DateTime SendDate { get; set; } = DateTime.Now;     // Thời điểm gửi thông báo
    public string SenderCode { get; set; } = "system";         // Mã người gửi (Agent email / system)
    public string ReceiverCode { get; set; } = NotificationConst.RECEIVER_ALL; // Mã người nhận (Agent email / CustomerCode / ALL)
    public bool IsRead { get; set; }                           // Đánh dấu đã đọc (true/false)
    public int Status { get; set; } = NotificationConst.STATUS_SENT; // Trạng thái (0=Nháp, 1=Đã gửi, 2=Thu hồi)
    public string? NNTCode { get; set; }                       // Mã tổ chức/chi nhánh NNT (varchar 50)

    public string StatusText => NotificationConst.StatusName(Status);
}

/// <summary>Request DTO chuẩn SkyCS cho Notification.</summary>
public class RQ_Notification
{
    public Notification? Notification { get; set; }
}

/// <summary>Response DTO chuẩn SkyCS cho Notification.</summary>
public class RT_Notification
{
    public List<Notification> Lst_Notification { get; set; } = [];
}

/// <summary>
/// Payload mẫu Zalo OA Template port 1:1 <c>Msg_MessageOA_ZaloTemplate.cs</c>.
/// </summary>
public class Msg_MessageOA_ZaloTemplate
{
    public ZaloRecipient recipient { get; set; } = new();
    public ZaloMessage message { get; set; } = new();
}

public class ZaloRecipient
{
    public string user_id { get; set; } = "";
}

public class ZaloMessage
{
    public string text { get; set; } = "";
    public ZaloAttachment? attachment { get; set; }
}

public class ZaloAttachment
{
    public string type { get; set; } = "template";
    public ZaloPayload? payload { get; set; }
}

public class ZaloPayload
{
    public string? token { get; set; }
    public string template_type { get; set; } = "request_user_info";
    public List<ZaloElement> elements { get; set; } = [];
}

public class ZaloElement
{
    public string media_type { get; set; } = "";
    public string attachment_id { get; set; } = "";
}
