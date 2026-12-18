using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

/// <summary>
/// Thực thể lưu trữ Bộ lọc &amp; Góc nhìn CRM theo người dùng và preset hệ thống (<c>VinaSavedViews</c>).
/// Cô lập theo tenant (<see cref="IOrgOwned"/>) và chủ sở hữu (<see cref="OwnerKey"/>).
/// </summary>
[Table("VinaSavedViews")]
public class UserSavedView : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [MaxLength(80)]
    public string ViewKey { get; set; } = "";

    [MaxLength(120)]
    public string OwnerKey { get; set; } = "system";

    [MaxLength(64)]
    public string AppCode { get; set; } = "minicskh";

    [MaxLength(120)]
    public string ScreenKey { get; set; } = "etickets";

    [MaxLength(120)]
    public string Name { get; set; } = "";

    [MaxLength(400)]
    public string? Description { get; set; }

    [MaxLength(64)]
    public string? PresetCode { get; set; }

    public string FiltersJson { get; set; } = "{}";

    public string? ColumnsJson { get; set; }

    [MaxLength(80)]
    public string? SortField { get; set; }

    [MaxLength(10)]
    public string? SortDirection { get; set; }

    public bool IsPinned { get; set; }
    public bool IsSystemPreset { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Cấu trúc tiêu chí lọc CRM chuẩn hóa dùng cho cả preset mặc định và bộ lọc tùy biến.
/// </summary>
public sealed class SavedFilterPreset
{
    [JsonPropertyName("presetCode")]
    public string? PresetCode { get; set; }

    [JsonPropertyName("statusTab")]
    public string? StatusTab { get; set; }

    [JsonPropertyName("TicketStatus")]
    public string? TicketStatus { get; set; }

    [JsonPropertyName("TicketPriority")]
    public string? TicketPriority { get; set; }

    [JsonPropertyName("DepartmentCode")]
    public string? DepartmentCode { get; set; }

    [JsonPropertyName("AgentCode")]
    public string? AgentCode { get; set; }

    [JsonPropertyName("TicketID")]
    public string? TicketID { get; set; }

    [JsonPropertyName("TicketName")]
    public string? TicketName { get; set; }

    [JsonPropertyName("SlaOverdueOnly")]
    public bool? SlaOverdueOnly { get; set; }

    [JsonPropertyName("VipOnly")]
    public bool? VipOnly { get; set; }

    [JsonPropertyName("UnansweredOnly")]
    public bool? UnansweredOnly { get; set; }

    [JsonPropertyName("PendingApprovalToday")]
    public bool? PendingApprovalToday { get; set; }

    [JsonPropertyName("CreatedTodayOnly")]
    public bool? CreatedTodayOnly { get; set; }

    [JsonPropertyName("CustomerGroupCode")]
    public string? CustomerGroupCode { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("q")]
    public string? Q { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static SavedFilterPreset Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new SavedFilterPreset();
        try
        {
            return JsonSerializer.Deserialize<SavedFilterPreset>(json, JsonOptions) ?? new SavedFilterPreset();
        }
        catch (JsonException)
        {
            return new SavedFilterPreset();
        }
    }

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);
}

/// <summary>Mô tả preset CRM mặc định nạp khi khởi tạo CSDL.</summary>
public sealed record CrmPresetSeedSpec(
    string ViewKey,
    string PresetCode,
    string ScreenKey,
    string Name,
    string Description,
    bool IsPinned,
    int DisplayOrder,
    SavedFilterPreset Filter);

public static class CrmSavedViewPresets
{
    public static readonly IReadOnlyList<CrmPresetSeedSpec> Defaults =
    [
        new(
            ViewKey: "preset_et_sla_overdue",
            PresetCode: "TICKET_SLA_OVERDUE",
            ScreenKey: "etickets",
            Name: "Ticket Quá hạn SLA",
            Description: "Các phiếu eTicket đã vượt hạn cam kết SLA hoặc đang cảnh báo BREACH_100.",
            IsPinned: true,
            DisplayOrder: 1,
            Filter: new SavedFilterPreset
            {
                PresetCode = "TICKET_SLA_OVERDUE",
                StatusTab = "SLA",
                SlaOverdueOnly = true
            }),
        new(
            ViewKey: "preset_et_pending_approval_today",
            PresetCode: "PENDING_APPROVAL_TODAY",
            ScreenKey: "etickets",
            Name: "Phiếu chờ duyệt hôm nay",
            Description: "Các phiếu phát sinh trong ngày hôm nay đang ở trạng thái chờ duyệt / chờ phản hồi (PENDING, ONHOLD, NEW, OPEN).",
            IsPinned: true,
            DisplayOrder: 2,
            Filter: new SavedFilterPreset
            {
                PresetCode = "PENDING_APPROVAL_TODAY",
                StatusTab = "ALL",
                TicketStatus = "PENDING",
                PendingApprovalToday = true,
                CreatedTodayOnly = true
            }),
        new(
            ViewKey: "preset_et_urgent",
            PresetCode: "TICKET_URGENT",
            ScreenKey: "etickets",
            Name: "Ưu tiên Khẩn cấp",
            Description: "Các phiếu eTicket mức ưu tiên URGENT cần xử lý ngay.",
            IsPinned: false,
            DisplayOrder: 3,
            Filter: new SavedFilterPreset
            {
                PresetCode = "TICKET_URGENT",
                StatusTab = "ALL",
                TicketPriority = "URGENT"
            }),
        new(
            ViewKey: "preset_et_dept_cskh",
            PresetCode: "TICKET_DEPT_CSKH",
            ScreenKey: "etickets",
            Name: "Phòng CSKH",
            Description: "Phiếu eTicket thuộc Phòng Tiếp nhận & Tổng đài (CSKH).",
            IsPinned: false,
            DisplayOrder: 4,
            Filter: new SavedFilterPreset
            {
                PresetCode = "TICKET_DEPT_CSKH",
                StatusTab = "ALL",
                DepartmentCode = "CSKH"
            }),
        new(
            ViewKey: "preset_cust_vip_unanswered",
            PresetCode: "VIP_UNANSWERED",
            ScreenKey: "customers",
            Name: "Khách VIP chưa phản hồi",
            Description: "Khách hàng nhóm VIP đang có phiếu chờ phản hồi, cuộc gọi nhỡ hoặc hội thoại chưa đọc.",
            IsPinned: true,
            DisplayOrder: 1,
            Filter: new SavedFilterPreset
            {
                PresetCode = "VIP_UNANSWERED",
                Status = "1",
                VipOnly = true,
                UnansweredOnly = true,
                CustomerGroupCode = "GRP_VIP"
            }),
        new(
            ViewKey: "preset_cust_active",
            PresetCode: "CUSTOMER_ACTIVE",
            ScreenKey: "customers",
            Name: "Đang hoạt động",
            Description: "Danh sách khách hàng đang hoạt động.",
            IsPinned: false,
            DisplayOrder: 2,
            Filter: new SavedFilterPreset
            {
                PresetCode = "CUSTOMER_ACTIVE",
                Status = "1"
            }),
        new(
            ViewKey: "preset_cust_corp_vn",
            PresetCode: "CUSTOMER_CORP_VN",
            ScreenKey: "customers",
            Name: "Khách doanh nghiệp (.vn)",
            Description: "Khách hàng doanh nghiệp sử dụng tên miền email .vn.",
            IsPinned: false,
            DisplayOrder: 3,
            Filter: new SavedFilterPreset
            {
                PresetCode = "CUSTOMER_CORP_VN",
                Email = ".vn"
            })
    ];
}

public sealed record SavedViewDto(
    string Id,
    int NumericId,
    string ViewKey,
    string OwnerKey,
    string AppCode,
    string ScreenKey,
    string Name,
    string? Description,
    string? PresetCode,
    string FiltersJson,
    SavedFilterPreset Filters,
    string? ColumnsJson,
    string? SortField,
    string? SortDirection,
    bool IsPinned,
    bool IsSystemPreset,
    int DisplayOrder,
    int? MatchCount,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record SavedViewUpsertRequest(
    string? AppCode,
    string? ScreenKey,
    string? Name,
    string? Description,
    string? FiltersJson,
    SavedFilterPreset? Filters,
    string? ColumnsJson,
    string? SortField,
    string? SortDirection,
    bool IsPinned = false);

public sealed record SavedViewPinRequest(bool IsPinned);

public sealed record SavedViewEvaluateRequest(
    string? ScreenKey,
    SavedFilterPreset? Preset,
    string? FiltersJson,
    int Page = 1,
    int PageSize = 50);

public sealed record SavedViewEvaluateResult(
    string ScreenKey,
    string? ViewId,
    string? ViewName,
    SavedFilterPreset AppliedFilter,
    int Total,
    int Page,
    int PageSize,
    IReadOnlyList<object> Items);
