namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 3 — Cụm 2: Quản lý Chiến dịch CSKH):
//   - 13.ClientGate/V10/idn.SkyCS.WebAPI/Controllers/CpnCampaignController.cs
//   - CpnCampaignCustomerController.cs (phân bổ agent/khách hàng)
//   - CpnSurveyTicketController.cs (khảo sát chiến dịch)
//   - Error.idN.SkyCS.Master.cs:L140-141 (Campaign_InvalidDate, Campaign_NotFound)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số trạng thái và loại chiến dịch CSKH (CpnCampaign).</summary>
public static class CpnCampaignConst
{
    public const int STATUS_DRAFT = 0;
    public const int STATUS_RUNNING = 1;
    public const int STATUS_PAUSED = 2;
    public const int STATUS_DONE = 3;
    public const int STATUS_CANCELLED = 4;

    public static readonly int[] ValidStatuses =
        [STATUS_DRAFT, STATUS_RUNNING, STATUS_PAUSED, STATUS_DONE, STATUS_CANCELLED];

    public static readonly (string Code, string Name)[] DefaultTypes =
    [
        ("CALL", "Gọi ra CSKH"),
        ("SURVEY", "Khảo sát hài lòng"),
        ("ZALO", "Chăm sóc Zalo OA"),
        ("EMAIL", "Email Marketing / CSKH"),
        ("PROMO", "Thông báo ưu đãi")
    ];

    public const int CALL_PENDING = 0;
    public const int CALL_CONTACTED = 1;
    public const int CALL_NO_ANSWER = 2;
    public const int CALL_DECLINED = 3;

    public static readonly int[] ValidCallStatuses =
        [CALL_PENDING, CALL_CONTACTED, CALL_NO_ANSWER, CALL_DECLINED];

    public static string StatusName(int status) => status switch
    {
        STATUS_DRAFT => "Nháp",
        STATUS_RUNNING => "Đang chạy",
        STATUS_PAUSED => "Tạm dừng",
        STATUS_DONE => "Hoàn thành",
        STATUS_CANCELLED => "Đã hủy",
        _ => $"Khác ({status})"
    };

    public static string CallStatusName(int callStatus) => callStatus switch
    {
        CALL_PENDING => "Chờ liên hệ",
        CALL_CONTACTED => "Đã liên hệ",
        CALL_NO_ANSWER => "Không nghe máy",
        CALL_DECLINED => "Từ chối",
        _ => $"Khác ({callStatus})"
    };
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L140-141 & CpnCampaignController.cs:L112.</summary>
public static class CpnCampaignErr
{
    public const string Campaign_InvalidDate = "ErridnSkyCS.Campaign_InvalidDate";
    public const string Campaign_NotFound = "ErridnSkyCS.Campaign_NotFound";
    public const string Campaign_Existed = "ErridnSkyCS.Campaign_Existed";
    public const string Campaign_EmptyCode = "ErridnSkyCS.Campaign_EmptyCode";
    public const string Campaign_EmptyName = "ErridnSkyCS.Campaign_EmptyName";
    public const string Campaign_InvalidStatus = "ErridnSkyCS.Campaign_InvalidStatus";
    public const string Campaign_InvalidAgent = "ErridnSkyCS.Campaign_InvalidAgent";
    public const string Campaign_InvalidSurveyScore = "ErridnSkyCS.Campaign_InvalidSurveyScore";
    public const string Campaign_CustomerNotFound = "ErridnSkyCS.Campaign_CustomerNotFound";
    public const string InvalidInput = "ErridnSkyCS.Campaign_InvalidInput";
}

/// <summary>
/// Chiến dịch CSKH. Port 1:1 <c>CpnCampaignController.cs</c> — bảng <c>CpnCampaign</c>.
/// </summary>
public class CpnCampaign : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";             // CpnCampaignController.cs:15 — Mã chiến dịch (tối đa 50)
    public string CampaignName { get; set; } = "";             // CpnCampaignController.cs:16 — Tên chiến dịch (tối đa 250)
    public string CampaignType { get; set; } = "CALL";         // CpnCampaignController.cs:17 — Loại chiến dịch (tối đa 50)
    public DateTime StartDate { get; set; } = DateTime.Today;  // CpnCampaignController.cs:20 — Ngày bắt đầu
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7); // CpnCampaignController.cs:21 — Ngày kết thúc (>= StartDate)
    public int Status { get; set; } = CpnCampaignConst.STATUS_DRAFT; // CpnCampaignController.cs:25 — Trạng thái (0..4)
    public string? Description { get; set; }                   // CpnCampaignController.cs:28 — Mô tả (tối đa 1000)

    public string? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }

    public string StatusText => CpnCampaignConst.StatusName(Status);
}

/// <summary>
/// Phân bổ khách hàng & Agent + kết quả khảo sát chiến dịch.
/// Port 1:1 <c>CpnCampaignCustomerController.cs</c> + <c>CpnSurveyTicketController.cs</c>.
/// </summary>
public class CpnCampaignCustomer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";             // Mã chiến dịch liên kết
    public string CustomerCode { get; set; } = "";             // Mã KH (Mst_Customer)
    public string CustomerName { get; set; } = "";             // Tên KH
    public string? Phone { get; set; }                         // SĐT liên hệ
    public string? Email { get; set; }                         // Email liên hệ
    public string? AgentCode { get; set; }                     // Agent được phân bổ (Email/Code)
    public string? AgentName { get; set; }                     // Tên Agent phụ trách

    public int CallStatus { get; set; } = CpnCampaignConst.CALL_PENDING; // Trạng thái tiếp cận (0..3)
    public int? SurveyScore { get; set; }                      // Điểm khảo sát CSAT (1..5)
    public string? SurveyComment { get; set; }                 // Ý kiến phản hồi khảo sát
    public DateTime AssignedDate { get; set; } = DateTime.Now; // Ngày phân bổ
    public DateTime? SurveyedDate { get; set; }                // Ngày hoàn tất khảo sát

    public string CallStatusText => CpnCampaignConst.CallStatusName(CallStatus);
}
