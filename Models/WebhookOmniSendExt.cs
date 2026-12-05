using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 8: WHCallSupplier, WHMailSupplier, ELTS KB_Post & ETTicketSend Omni):
//   - 12.Dev.Common/05.Refs/Postman (WHCallSupplier/*, WHMailSupplier/*, QueSyncKBPost/SyncELTS, ElasticSearch/GetByKeyword, ETTicketSend/*)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.ElasticSearch.cs & Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.ElasticSearch.cs &amp; Error.idN.SkyCS.Master.cs.</summary>
public static class WebhookOmniSendExtErr
{
    public const string ELTS_KB_Post_Get = "ErridnSkyCS.ELTS_KB_Post_Get";
    public const string ELTS_KB_Post_Search = "ErridnSkyCS.ELTS_KB_Post_Search";
    public const string ELTS_KB_Post_Search_InvalidResp = "ErridnSkyCS.ELTS_KB_Post_Search_InvalidResp";
    public const string Email_BatchSendEmail_Send = "ErridnSkyCS.Email_BatchSendEmail_Send";
    public const string Cpn_ZaloCampaignDtl_SendZaloZNS = "ErridnSkyCS.Cpn_ZaloCampaignDtl_SendZaloZNS";
    public const string CallCenterQueueUpdate_InvalidInput = "ErridnSkyCS.CallCenterQueueUpdate_InvalidInput";
}

/// <summary>Nhật ký Webhook &amp; Đồng bộ nhà cung cấp tổng đài. Port 1:1 Postman <c>WHCallSupplier/Webhook</c> &amp; <c>Sync</c>.</summary>
public class WhCallSupplierLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallId { get; set; } = "";                  // Mã cuộc gọi từ nhà cung cấp
    public string SupplierCode { get; set; } = "IGOSS";       // Mã nhà cung cấp tổng đài
    public string EventType { get; set; } = "CALL_ENDED";     // Sự kiện webhook
    public string Direction { get; set; } = "INBOUND";        // Hướng cuộc gọi
    public string? FromNumber { get; set; }                   // Số gọi
    public string? ToNumber { get; set; }                     // Số nhận
    public string Status { get; set; } = "SYNCED";            // Trạng thái đồng bộ
    public string? PayloadJson { get; set; }                  // Dữ liệu JSON webhook gốc
    public string? SyncDTimeUTC { get; set; }                 // Thời điểm đồng bộ UTC
}

/// <summary>Nhật ký đồng bộ Webhook Mail. Port 1:1 Postman <c>WHMailSupplier/Sync</c>.</summary>
public class WhMailSupplierLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string MessageId { get; set; } = "";               // Message-ID thư điện tử
    public string SupplierCode { get; set; } = "SMTP_IMAP";   // Nhà cung cấp email
    public string FromEmail { get; set; } = "";               // Email người gửi
    public string ToEmail { get; set; } = "";                 // Email người nhận
    public string Subject { get; set; } = "";                 // Tiêu đề thư
    public string? TicketID { get; set; }                     // Mã eTicket liên kết
    public string Status { get; set; } = "SYNCED";            // Trạng thái đồng bộ
    public string? PayloadJson { get; set; }                  // Dữ liệu JSON email gốc
    public string? SyncDTimeUTC { get; set; }                 // Thời điểm đồng bộ UTC
}

/// <summary>Chỉ mục ElasticSearch Bài viết tri thức KB. Port 1:1 <c>QueSyncKBPost/SyncELTS</c> &amp; <c>ElasticSearch/GetByKeyword</c>.</summary>
public class EltsKbPostIndex : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PostCode { get; set; } = "";                // Mã bài viết KB
    public string? NetworkID { get; set; }                    // Mã Network
    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string Title { get; set; } = "";                   // Tiêu đề bài viết
    public string? CategoryCode { get; set; }                 // Mã danh mục KB
    public string? TagList { get; set; }                      // Danh sách từ khóa tìm kiếm
    public string FlagActive { get; set; } = "1";             // Trạng thái hoạt động
    public string SyncStatus { get; set; } = "INDEXED";       // Trạng thái đồng bộ ElasticSearch
    public string? LastSyncDTimeUTC { get; set; }             // Lần đồng bộ gần nhất UTC
}

/// <summary>Nhật ký gửi tin đa kênh gắn eTicket (Email / Zalo Message / ZNS). Port 1:1 Postman <c>ETTicketSend/*</c>.</summary>
public class OmniSendLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SendType { get; set; } = "EMAIL";           // EMAIL / ZALO_MSG / ZNS
    public string TicketID { get; set; } = "";                // Mã eTicket
    public string Recipient { get; set; } = "";               // Email / ZaloUserId / SĐT nhận
    public string? SubFormCode { get; set; }                  // Mã biểu mẫu gửi
    public string? TemplateId { get; set; }                   // Mã mẫu Zalo ZNS (nếu có)
    public string Status { get; set; } = "SENT";              // Trạng thái gửi
    public string? ResultJson { get; set; }                   // Phản hồi JSON
    public string? SendDTimeUTC { get; set; }                 // Thời điểm gửi UTC
}
