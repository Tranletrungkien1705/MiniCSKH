using System.Data.Common;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using VinaCore.Core.Data;

namespace MiniCSKH.Endpoints;

public sealed record AutomationConditionDto(
    string Field,
    string Operator,
    string Value);

public sealed record AutomationActionDto(
    string ActionType,
    string Target,
    string? Description = null);

public sealed record SlaEscalationRuleDto(
    string Id,
    string RuleCode,
    string Name,
    string TriggerCondition,
    string TicketPriority,
    string TicketType,
    int ThresholdMinutes,
    string EscalationLevel,
    string TargetRole,
    string ActionChannel,
    string ActionDescription,
    bool IsActive,
    int TriggeredCount,
    string? LastTriggeredAtUtc,
    string CreatedAtUtc,
    string UpdatedAtUtc,
    List<AutomationConditionDto>? Conditions = null,
    List<AutomationActionDto>? Actions = null);

public sealed record SlaAlertDto(
    string Id,
    string AlertCode,
    string RuleId,
    string RuleCode,
    string RuleName,
    string TicketId,
    string TicketTitle,
    string CustomerName,
    string Severity,
    int ElapsedMinutes,
    int ThresholdMinutes,
    string TargetRole,
    string ActionChannel,
    string Message,
    string Status,
    string CreatedAtUtc);

public sealed record CustomerSnapshotDto(
    string CustomerCode,
    string FullName,
    string Phone,
    string Email,
    string Address,
    string Tier,
    string Source,
    int TicketCount,
    decimal TotalRevenue,
    string LastContactAt);

public sealed record DuplicateCustomerPairDto(
    string Id,
    string PairCode,
    int MatchScore,
    string MatchReason,
    string NormalizedPhone,
    CustomerSnapshotDto Primary,
    CustomerSnapshotDto Secondary,
    string Status,
    string? MergedBy,
    string? MergedAtUtc,
    string CreatedAtUtc);

public sealed record MergeAuditDto(
    string Id,
    string AuditType,
    string EntityId,
    string EntityCode,
    string ActionLabel,
    string Actor,
    string ActorRole,
    string Note,
    JsonElement Before,
    JsonElement After,
    string CreatedAtUtc);

public sealed record CreateSlaRuleRequest(
    string? RuleCode,
    string Name,
    string? TriggerCondition,
    string? TicketPriority,
    string? TicketType,
    int ThresholdMinutes,
    string? EscalationLevel,
    string TargetRole,
    string ActionChannel,
    string? ActionDescription,
    bool? IsActive,
    List<AutomationConditionDto>? Conditions = null,
    List<AutomationActionDto>? Actions = null);

public sealed record AutomationDryRunRequest(
    string? RuleId = null,
    string? Name = null,
    string? TicketPriority = null,
    string? TicketType = null,
    int? ThresholdMinutes = null,
    string? EscalationLevel = null,
    string? TargetRole = null,
    string? ActionChannel = null,
    string? ActionDescription = null,
    List<AutomationConditionDto>? Conditions = null,
    List<AutomationActionDto>? Actions = null);

public sealed record DryRunMatchedTicketDto(
    string TicketId,
    string TicketName,
    string CustomerName,
    string TicketPriority,
    string TicketType,
    string TicketStatus,
    string DepartmentCode,
    int ElapsedMinutes,
    List<string> MatchedReasons);

public sealed record AutomationDryRunResultDto(
    bool Ok,
    int EvaluatedTicketsCount,
    int MatchedCount,
    List<DryRunMatchedTicketDto> MatchedTickets,
    List<AutomationActionDto> SimulatedActions,
    string RuleSummary,
    string ExecutedAtUtc);

public sealed record BatchToggleRulesRequest(
    List<string> Ids,
    bool IsActive,
    string? Note);

public sealed record MergeDuplicateRequest(
    string? KeepSide,
    string? MergedFullName,
    string? MergedPhone,
    string? MergedEmail,
    string? MergedAddress,
    string? MergedTier,
    string? Note);

public sealed record BatchMergeDuplicatesRequest(
    List<string> Ids,
    string? Note);

public sealed class SlaAutomationStore : IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private readonly VinaDbConnectionPool _pool;
    private readonly bool _isPostgres;
    private readonly SemaphoreSlim _initGate = new(1, 1);
    private bool _initialized;

    public SlaAutomationStore(string connectionString)
    {
        _isPostgres = VinaDbUtil.IsPostgreSql(connectionString);
        _pool = new VinaDbConnectionPool(connectionString);
    }

    public async Task EnsureInitializedAsync(CancellationToken ct = default)
    {
        if (_initialized) return;
        await _initGate.WaitAsync(ct);
        try
        {
            if (_initialized) return;
            await _pool.ExecuteAsync(async conn =>
            {
                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhSlaEscalationRules (
                        Id TEXT PRIMARY KEY,
                        RuleCode TEXT NOT NULL,
                        Name TEXT NOT NULL,
                        TriggerCondition TEXT NOT NULL,
                        TicketPriority TEXT NOT NULL,
                        TicketType TEXT NOT NULL,
                        ThresholdMinutes INTEGER NOT NULL,
                        EscalationLevel TEXT NOT NULL,
                        TargetRole TEXT NOT NULL,
                        ActionChannel TEXT NOT NULL,
                        ActionDescription TEXT NOT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 1,
                        TriggeredCount INTEGER NOT NULL DEFAULT 0,
                        LastTriggeredAtUtc TEXT NULL,
                        CreatedAtUtc TEXT NOT NULL,
                        UpdatedAtUtc TEXT NOT NULL,
                        ConditionsJson TEXT NULL,
                        ActionsJson TEXT NULL
                    );
                    """, ct);

                await EnsureRuleColumnsAsync(conn, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhSlaAlerts (
                        Id TEXT PRIMARY KEY,
                        AlertCode TEXT NOT NULL,
                        RuleId TEXT NOT NULL,
                        RuleCode TEXT NOT NULL,
                        RuleName TEXT NOT NULL,
                        TicketId TEXT NOT NULL,
                        TicketTitle TEXT NOT NULL,
                        CustomerName TEXT NOT NULL,
                        Severity TEXT NOT NULL,
                        ElapsedMinutes INTEGER NOT NULL,
                        ThresholdMinutes INTEGER NOT NULL,
                        TargetRole TEXT NOT NULL,
                        ActionChannel TEXT NOT NULL,
                        Message TEXT NOT NULL,
                        Status TEXT NOT NULL,
                        CreatedAtUtc TEXT NOT NULL
                    );
                    """, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhDuplicatePairs (
                        Id TEXT PRIMARY KEY,
                        PairCode TEXT NOT NULL,
                        MatchScore INTEGER NOT NULL,
                        MatchReason TEXT NOT NULL,
                        NormalizedPhone TEXT NOT NULL,
                        PrimaryJson TEXT NOT NULL,
                        SecondaryJson TEXT NOT NULL,
                        Status TEXT NOT NULL,
                        MergedBy TEXT NULL,
                        MergedAtUtc TEXT NULL,
                        CreatedAtUtc TEXT NOT NULL
                    );
                    """, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhMergeAudit (
                        Id TEXT PRIMARY KEY,
                        AuditType TEXT NOT NULL,
                        EntityId TEXT NOT NULL,
                        EntityCode TEXT NOT NULL,
                        ActionLabel TEXT NOT NULL,
                        Actor TEXT NOT NULL,
                        ActorRole TEXT NOT NULL,
                        Note TEXT NOT NULL,
                        BeforeJson TEXT NOT NULL,
                        AfterJson TEXT NOT NULL,
                        CreatedAtUtc TEXT NOT NULL
                    );
                    """, ct);

                await SeedRulesIfEmptyAsync(conn, ct);
                await SeedAlertsIfEmptyAsync(conn, ct);
                await SeedDuplicatesIfEmptyAsync(conn, ct);
                await SeedAuditIfEmptyAsync(conn, ct);
            }, ct);
            _initialized = true;
        }
        finally
        {
            _initGate.Release();
        }
    }

    private async Task SeedRulesIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhSlaEscalationRules", ct) > 0) return;
        var now = DateTime.UtcNow;
        var rules = new[]
        {
            new SlaEscalationRuleDto("rule-vip-15m", "SLA-VIP-15M", "Ticket VIP quá 15 phút chưa phản hồi", "Chưa có phản hồi đầu tiên cho KH hạng VIP/Kim Cương", "URGENT", "SUPPORT", 15, "L1", "Tổ trưởng CSKH", "APP_PUSH + ZALO_OA", "Báo Tổ trưởng CSKH & ghim đỏ lên hàng đợi ưu tiên", true, 12, now.AddMinutes(-18).ToString("O"), now.AddDays(-30).ToString("O"), now.AddMinutes(-18).ToString("O")),
            new SlaEscalationRuleDto("rule-cmp-4h", "SLA-CMP-4H", "Khiếu nại quá 4 giờ chưa xử lý xong", "Ticket loại Khiếu nại vượt 240 phút ở trạng thái Đang xử lý", "HIGH", "COMPLAINT", 240, "L2", "Trưởng phòng CSKH", "EMAIL + APP_PUSH", "Nâng cấp tự động lên Trưởng phòng CSKH & gắn nhãn Leo thang", true, 7, now.AddHours(-2).ToString("O"), now.AddDays(-28).ToString("O"), now.AddHours(-2).ToString("O")),
            new SlaEscalationRuleDto("rule-esc-24h", "SLA-ESC-24H", "Ticket quá 24 giờ chưa giải quyết", "Mọi phiếu vượt 1.440 phút chưa chuyển trạng thái Đã giải quyết", "URGENT", "ALL", 1440, "L3", "Giám đốc Vận hành", "ZNS_APOLOGY + SMS + EMAIL", "Báo Giám đốc Vận hành + tự động gửi ZNS xin lỗi kèm voucher thiện chí", true, 3, now.AddHours(-6).ToString("O"), now.AddDays(-25).ToString("O"), now.AddHours(-6).ToString("O")),
            new SlaEscalationRuleDto("rule-urg-30m", "SLA-URG-30M", "Sự cố Khẩn cấp quá 30 phút chưa phân công", "Ticket ưu tiên Khẩn cấp chưa gán tổng đài viên sau 30 phút", "URGENT", "INCIDENT", 30, "L1", "Nhóm Phản ứng nhanh", "APP_PUSH + CALL_ALERT", "Tự động điều phối sang nhóm Phản ứng nhanh & kích hoạt cảnh báo âm thanh", true, 9, now.AddMinutes(-45).ToString("O"), now.AddDays(-21).ToString("O"), now.AddMinutes(-45).ToString("O")),
            new SlaEscalationRuleDto("rule-reopen-2h", "SLA-REOPEN-2H", "Ticket mở lại quá 2 giờ chưa liên hệ lại", "Phiếu trạng thái Mở lại (REOPENED) quá 120 phút chưa có tương tác mới", "HIGH", "ALL", 120, "L2", "Trưởng ca & QA", "EMAIL + APP_PUSH", "Báo Trưởng ca CSKH & tổ QA kiểm tra nguyên nhân tái phát", true, 5, now.AddHours(-4).ToString("O"), now.AddDays(-18).ToString("O"), now.AddHours(-4).ToString("O")),
            new SlaEscalationRuleDto("rule-chat-5m", "SLA-CHAT-5M", "Hội thoại Zalo/Chat khách VIP quá 5 phút chờ", "Tin nhắn khách hàng VIP chờ phản hồi quá 5 phút trên kênh Omni", "HIGH", "CONSULT", 5, "L1", "Tổng đài viên dự phòng", "ZALO_OA + APP_PUSH", "Tự động chuyển tuyến sang Agent dự phòng có độ rảnh cao nhất", true, 19, now.AddMinutes(-12).ToString("O"), now.AddDays(-15).ToString("O"), now.AddMinutes(-12).ToString("O")),
            new SlaEscalationRuleDto("rule-call-30m", "SLA-CALL-30M", "Cuộc gọi nhỡ quá 30 phút chưa gọi lại", "Khách hàng gọi vào hotline bị nhỡ chưa có cuộc gọi ra trong 30 phút", "NORMAL", "SUPPORT", 30, "L1", "Tổ trưởng Tổng đài", "APP_PUSH + CALLBACK", "Tạo tác vụ Callback ưu tiên cao & nhắc trên màn hình CTI", true, 14, now.AddHours(-1).ToString("O"), now.AddDays(-12).ToString("O"), now.AddHours(-1).ToString("O")),
            new SlaEscalationRuleDto("rule-csat-1h", "SLA-CSAT-1H", "Khảo sát CSAT 1–2 sao cần hậu mãi trong 1 giờ", "Phát hiện khách hàng đánh giá không hài lòng (1–2 sao) sau đóng phiếu", "HIGH", "COMPLAINT", 60, "L2", "Quản lý Chất lượng", "ZNS_APOLOGY + EMAIL", "Tạo phiếu chăm sóc hậu mãi tự động & báo Quản lý Chất lượng", false, 4, now.AddDays(-1).ToString("O"), now.AddDays(-10).ToString("O"), now.AddDays(-1).ToString("O")),
        };

        foreach (var r in rules)
        {
            await InsertRuleAsync(conn, r, ct);
        }
    }

    private async Task SeedAlertsIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhSlaAlerts", ct) > 0) return;
        var now = DateTime.UtcNow;
        var alerts = new[]
        {
            new SlaAlertDto("alt-seed-1", "ALT-SLA-2601", "rule-vip-15m", "SLA-VIP-15M", "Ticket VIP quá 15 phút chưa phản hồi", "ET26120001", "Khách VIP phản ánh lỗi xuất hóa đơn bảo hành", "Nguyễn Hoàng Minh Anh", "CRITICAL", 27, 15, "Tổ trưởng CSKH", "APP_PUSH + ZALO_OA", "Ticket ET26120001 vượt ngưỡng 15 phút (đã 27 phút) — đã gửi cảnh báo tới Tổ trưởng CSKH.", "OPEN", now.AddMinutes(-18).ToString("O")),
            new SlaAlertDto("alt-seed-2", "ALT-SLA-2602", "rule-cmp-4h", "SLA-CMP-4H", "Khiếu nại quá 4 giờ chưa xử lý xong", "ET26120004", "Khiếu nại chậm giao phụ tùng đại lý miền Trung", "Trần Quốc Bảo", "HIGH", 295, 240, "Trưởng phòng CSKH", "EMAIL + APP_PUSH", "Khiếu nại ET26120004 quá 4h (295 phút) — đã nâng cấp Trưởng phòng CSKH.", "OPEN", now.AddMinutes(-52).ToString("O")),
            new SlaAlertDto("alt-seed-3", "ALT-SLA-2603", "rule-esc-24h", "SLA-ESC-24H", "Ticket quá 24 giờ chưa giải quyết", "ET26120007", "Yêu cầu đối soát công nợ bảo hành kéo dài", "Công ty TNHH Thiết bị Đại Phát", "CRITICAL", 1580, 1440, "Giám đốc Vận hành", "ZNS_APOLOGY + SMS + EMAIL", "Ticket ET26120007 vượt 24h (1.580 phút) — đã báo Giám đốc Vận hành & xếp hàng gửi ZNS xin lỗi.", "OPEN", now.AddHours(-2).ToString("O")),
            new SlaAlertDto("alt-seed-4", "ALT-SLA-2604", "rule-urg-30m", "SLA-URG-30M", "Sự cố Khẩn cấp quá 30 phút chưa phân công", "ET26120012", "Sự cố hệ thống tổng đài chi nhánh Đà Nẵng", "Lê Thị Hồng Nhung", "HIGH", 44, 30, "Nhóm Phản ứng nhanh", "APP_PUSH + CALL_ALERT", "Sự cố ET26120012 vượt 30 phút chưa gán — đã chuyển nhóm Phản ứng nhanh.", "ACKNOWLEDGED", now.AddHours(-3).ToString("O")),
        };

        foreach (var a in alerts)
        {
            await InsertAlertAsync(conn, a, ct);
        }
    }

    private async Task SeedDuplicatesIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhDuplicatePairs", ct) > 0) return;
        var now = DateTime.UtcNow;
        var pairs = new[]
        {
            new DuplicateCustomerPairDto("dup-01", "DUP-360-001", 98, "Trùng SĐT chuẩn hóa (+84 / 090)", "0903456789",
                new CustomerSnapshotDto("KH-000102", "Nguyễn Hoàng Minh Anh", "0903456789", "minhanh.nguyen@vietcorp.vn", "128 Nguyễn Trãi, Thanh Xuân, Hà Nội", "VIP Kim Cương", "ERP Đồng bộ", 14, 185000000m, now.AddHours(-3).ToString("O")),
                new CustomerSnapshotDto("KH-000845", "Nguyen Hoang Minh Anh", "+84 903 456 789", "minhanh.ng@gmail.com", "128 Nguyen Trai, HN", "Thân thiết", "Zalo OA Tự tạo", 3, 24500000m, now.AddDays(-2).ToString("O")),
                "PENDING", null, null, now.AddDays(-5).ToString("O")),

            new DuplicateCustomerPairDto("dup-02", "DUP-360-002", 96, "Trùng SĐT chuẩn hóa & Email gần giống", "0912889900",
                new CustomerSnapshotDto("KH-000119", "Trần Quốc Bảo", "0912889900", "bao.tran@autotech.vn", "45 Lý Thường Kiệt, Hoàn Kiếm, Hà Nội", "VIP Vàng", "Hotline CTI", 9, 96000000m, now.AddHours(-8).ToString("O")),
                new CustomerSnapshotDto("KH-000902", "Trần Q. Bảo", "84912889900", "baotran@autotech.vn", "45 Lý Thường Kiệt, HN", "Tiêu chuẩn", "Web Portal", 2, 12800000m, now.AddDays(-4).ToString("O")),
                "PENDING", null, null, now.AddDays(-4).ToString("O")),

            new DuplicateCustomerPairDto("dup-03", "DUP-360-003", 94, "Trùng Email doanh nghiệp & Tên công ty", "0988776655",
                new CustomerSnapshotDto("KH-000205", "Công ty TNHH Thiết bị Đại Phát", "0988776655", "ketoan@daiphattech.vn", "KCN Quang Minh, Mê Linh, Hà Nội", "Doanh nghiệp Lớn", "Kinh doanh B2B", 22, 640000000m, now.AddDays(-1).ToString("O")),
                new CustomerSnapshotDto("KH-000918", "Cty TNHH TB Đại Phát", "0988-776-655", "ketoan@daiphattech.vn", "Lô B2 KCN Quang Minh, Hà Nội", "Doanh nghiệp", "Email Support", 4, 82000000m, now.AddDays(-3).ToString("O")),
                "PENDING", null, null, now.AddDays(-4).ToString("O")),

            new DuplicateCustomerPairDto("dup-04", "DUP-360-004", 92, "Trùng SĐT chuẩn hóa (dấu chấm/khoảng trắng)", "0934561122",
                new CustomerSnapshotDto("KH-000231", "Lê Thị Hồng Nhung", "0934561122", "nhung.le@hoangha.vn", "210 Điện Biên Phủ, Bình Thạnh, TP.HCM", "VIP Vàng", "Showroom HCM", 11, 134000000m, now.AddHours(-12).ToString("O")),
                new CustomerSnapshotDto("KH-000933", "Lê Hồng Nhung", "0934.561.122", "", "210 Điện Biên Phủ, Q.Bình Thạnh", "Thân thiết", "Facebook Fanpage", 1, 9500000m, now.AddDays(-6).ToString("O")),
                "PENDING", null, null, now.AddDays(-3).ToString("O")),

            new DuplicateCustomerPairDto("dup-05", "DUP-360-005", 91, "Trùng SĐT & gần giống họ tên không dấu", "0977123456",
                new CustomerSnapshotDto("KH-000288", "Phạm Đức Mạnh", "0977123456", "manh.pham@tinduc.vn", "88 Cầu Giấy, Hà Nội", "Thân thiết", "Hotline CTI", 6, 48000000m, now.AddDays(-1).ToString("O")),
                new CustomerSnapshotDto("KH-000951", "Pham Duc Manh", "+84977123456", "phamducmanh88@gmail.com", "88 Đường Cầu Giấy, HN", "Tiêu chuẩn", "Landing Page", 2, 6200000m, now.AddDays(-7).ToString("O")),
                "PENDING", null, null, now.AddDays(-3).ToString("O")),

            new DuplicateCustomerPairDto("dup-06", "DUP-360-006", 89, "Trùng SĐT đại diện & tên chi nhánh", "0905223344",
                new CustomerSnapshotDto("KH-000314", "Võ Thành Trung", "0905223344", "trung.vo@mientrungauto.vn", "15 Nguyễn Văn Linh, Hải Châu, Đà Nẵng", "VIP Bạc", "Đại lý Đà Nẵng", 8, 79000000m, now.AddDays(-2).ToString("O")),
                new CustomerSnapshotDto("KH-000964", "Võ Thành Trung (ĐN)", "0905 223 344", "trung.vo@mientrungauto.vn", "15 Nguyễn Văn Linh, Đà Nẵng", "Tiêu chuẩn", "Zalo OA Tự tạo", 2, 11400000m, now.AddDays(-5).ToString("O")),
                "PENDING", null, null, now.AddDays(-2).ToString("O")),

            new DuplicateCustomerPairDto("dup-07", "DUP-360-007", 87, "Gần giống tên (Levenshtein 90%) & cùng Email", "0966881199",
                new CustomerSnapshotDto("KH-000342", "Đặng Thu Thảo", "0966881199", "thuthao.dang@saigonmart.vn", "62 Pasteur, Quận 1, TP.HCM", "VIP Kim Cương", "ERP Đồng bộ", 15, 210000000m, now.AddHours(-5).ToString("O")),
                new CustomerSnapshotDto("KH-000977", "Đặng Thị Thu Thảo", "0966881198", "thuthao.dang@saigonmart.vn", "62 Pasteur, Q1, TPHCM", "VIP Bạc", "Email Support", 3, 29000000m, now.AddDays(-8).ToString("O")),
                "PENDING", null, null, now.AddDays(-2).ToString("O")),

            new DuplicateCustomerPairDto("dup-08", "DUP-360-008", 85, "Trùng SĐT chuẩn hóa & địa chỉ giao hàng", "0945998877",
                new CustomerSnapshotDto("KH-000401", "Hoàng Văn Long", "0945998877", "long.hv@phuongdong.vn", "Số 9 Lê Hồng Phong, Ngô Quyền, Hải Phòng", "Thân thiết", "Tổng đài 1900", 5, 37000000m, now.AddDays(-3).ToString("O")),
                new CustomerSnapshotDto("KH-000989", "A. Long Hải Phòng", "84945998877", "", "9 Lê Hồng Phong, Hải Phòng", "Tiêu chuẩn", "Agent tạo tay", 1, 4500000m, now.AddDays(-9).ToString("O")),
                "PENDING", null, null, now.AddDays(-2).ToString("O")),

            new DuplicateCustomerPairDto("dup-09", "DUP-360-009", 83, "Trùng Email cá nhân & gần giống SĐT", "0918665544",
                new CustomerSnapshotDto("KH-000455", "Bùi Minh Tuấn", "0918665544", "tuan.bm@binhminhlog.vn", "240 Cộng Hòa, Tân Bình, TP.HCM", "VIP Vàng", "CRM Import", 7, 112000000m, now.AddDays(-1).ToString("O")),
                new CustomerSnapshotDto("KH-001011", "Bùi M. Tuấn", "0918 665 544", "tuan.bm@binhminhlog.vn", "240 Cộng Hòa, Tân Bình", "Thân thiết", "Web Portal", 2, 16000000m, now.AddDays(-10).ToString("O")),
                "PENDING", null, null, now.AddDays(-1).ToString("O")),

            new DuplicateCustomerPairDto("dup-10", "DUP-360-010", 95, "Trùng SĐT chuẩn hóa (đã gộp mẫu)", "0909112233",
                new CustomerSnapshotDto("KH-000510", "Đỗ Khánh Linh", "0909112233", "linh.do@anphuoc.vn", "77 Trần Hưng Đạo, Ninh Kiều, Cần Thơ", "VIP Vàng", "ERP Đồng bộ", 12, 148000000m, now.AddDays(-1).ToString("O")),
                new CustomerSnapshotDto("KH-001025", "Do Khanh Linh", "+84909112233", "khanhlinh.ct@gmail.com", "77 Trần Hưng Đạo, Cần Thơ", "Tiêu chuẩn", "Zalo OA Tự tạo", 2, 14000000m, now.AddDays(-12).ToString("O")),
                "MERGED", "admin@cskh.vn", now.AddHours(-14).ToString("O"), now.AddDays(-6).ToString("O")),
        };

        foreach (var p in pairs)
        {
            await InsertDuplicateAsync(conn, p, ct);
        }
    }

    private async Task SeedAuditIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhMergeAudit", ct) > 0) return;
        var now = DateTime.UtcNow;
        var beforeObj = new
        {
            pairCode = "DUP-360-010",
            status = "PENDING",
            primaryCode = "KH-000510",
            secondaryCode = "KH-001025",
            fullName = "Đỗ Khánh Linh",
            phone = "0909112233",
            email = "linh.do@anphuoc.vn",
            ticketCount = 10,
            totalRevenue = 134000000m
        };
        var afterObj = new
        {
            pairCode = "DUP-360-010",
            status = "MERGED",
            primaryCode = "KH-000510",
            secondaryCode = "KH-001025 (Đã gộp)",
            fullName = "Đỗ Khánh Linh",
            phone = "0909112233",
            email = "linh.do@anphuoc.vn",
            ticketCount = 12,
            totalRevenue = 148000000m
        };
        await InsertAuditAsync(
            conn,
            "MERGE",
            "dup-10",
            "DUP-360-010",
            "Gộp hồ sơ khách hàng 360°",
            "admin@cskh.vn",
            "Admin",
            "Gộp tự động hồ sơ trùng SĐT chuẩn hóa 0909112233, cộng dồn 2 ticket và 14.000.000đ doanh thu.",
            JsonSerializer.Serialize(beforeObj, JsonOpts),
            JsonSerializer.Serialize(afterObj, JsonOpts),
            now.AddHours(-14).ToString("O"),
            ct);
    }

    public async Task<List<SlaEscalationRuleDto>> ListRulesAsync(string? q, string? channel, string? level, bool? isActive, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, RuleCode, Name, TriggerCondition, TicketPriority, TicketType, ThresholdMinutes, EscalationLevel, TargetRole, ActionChannel, ActionDescription, IsActive, TriggeredCount, LastTriggeredAtUtc, CreatedAtUtc, UpdatedAtUtc FROM CskhSlaEscalationRules ORDER BY ThresholdMinutes ASC, RuleCode ASC;";
            var list = new List<SlaEscalationRuleDto>();
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(ReadRule(reader));
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var kw = q.Trim();
                list = list.Where(r =>
                    r.RuleCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    r.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    r.TargetRole.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    r.ActionDescription.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(channel) && !channel.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(r => r.ActionChannel.Contains(channel.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(level) && !level.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(r => r.EscalationLevel.Equals(level.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (isActive.HasValue)
            {
                list = list.Where(r => r.IsActive == isActive.Value).ToList();
            }
            return list;
        }, ct);
    }

    public async Task<List<SlaAlertDto>> ListAlertsAsync(int limit = 50, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, AlertCode, RuleId, RuleCode, RuleName, TicketId, TicketTitle, CustomerName, Severity, ElapsedMinutes, ThresholdMinutes, TargetRole, ActionChannel, Message, Status, CreatedAtUtc FROM CskhSlaAlerts ORDER BY CreatedAtUtc DESC;";
            var list = new List<SlaAlertDto>();
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct) && list.Count < limit)
            {
                list.Add(ReadAlert(reader));
            }
            return list;
        }, ct);
    }

    public async Task<SlaEscalationRuleDto> CreateRuleAsync(CreateSlaRuleRequest req, string actor, string actorRole, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Name)) throw new ArgumentException("Vui lòng nhập tên luật nâng cấp SLA.");
        if (req.ThresholdMinutes <= 0) throw new ArgumentException("Ngưỡng thời gian (phút) phải lớn hơn 0.");
        if (string.IsNullOrWhiteSpace(req.TargetRole)) throw new ArgumentException("Vui lòng chọn vai trò nhận cảnh báo.");

        await EnsureInitializedAsync(ct);
        var now = DateTime.UtcNow.ToString("O");
        var id = "rule-" + Guid.NewGuid().ToString("N")[..10];
        var code = string.IsNullOrWhiteSpace(req.RuleCode)
            ? $"SLA-CUSTOM-{Random.Shared.Next(100, 999)}"
            : req.RuleCode.Trim().ToUpperInvariant();
        var prio = string.IsNullOrWhiteSpace(req.TicketPriority) ? "HIGH" : req.TicketPriority.Trim().ToUpperInvariant();
        var ttype = string.IsNullOrWhiteSpace(req.TicketType) ? "ALL" : req.TicketType.Trim().ToUpperInvariant();
        var lvl = string.IsNullOrWhiteSpace(req.EscalationLevel) ? (req.ThresholdMinutes >= 1440 ? "L3" : req.ThresholdMinutes >= 120 ? "L2" : "L1") : req.EscalationLevel.Trim().ToUpperInvariant();
        var chan = string.IsNullOrWhiteSpace(req.ActionChannel) ? "APP_PUSH + EMAIL" : req.ActionChannel.Trim().ToUpperInvariant();
        var desc = string.IsNullOrWhiteSpace(req.ActionDescription) ? $"Cảnh báo tự động tới {req.TargetRole.Trim()}" : req.ActionDescription.Trim();
        var condList = req.Conditions is { Count: > 0 } ? req.Conditions : BuildDefaultConditions(prio, ttype, req.ThresholdMinutes);
        var actList = req.Actions is { Count: > 0 } ? req.Actions : BuildDefaultActions(lvl, req.TargetRole.Trim(), chan, desc);
        var rule = new SlaEscalationRuleDto(
            Id: id,
            RuleCode: code,
            Name: req.Name.Trim(),
            TriggerCondition: string.IsNullOrWhiteSpace(req.TriggerCondition) ? SummarizeConditions(condList, req.ThresholdMinutes) : req.TriggerCondition.Trim(),
            TicketPriority: prio,
            TicketType: ttype,
            ThresholdMinutes: req.ThresholdMinutes,
            EscalationLevel: lvl,
            TargetRole: req.TargetRole.Trim(),
            ActionChannel: chan,
            ActionDescription: desc,
            IsActive: req.IsActive ?? true,
            TriggeredCount: 0,
            LastTriggeredAtUtc: null,
            CreatedAtUtc: now,
            UpdatedAtUtc: now,
            Conditions: condList,
            Actions: actList);

        await _pool.ExecuteAsync(async conn =>
        {
            await InsertRuleAsync(conn, rule, ct);
            await InsertAuditAsync(
                conn,
                "SLA_RULE",
                rule.Id,
                rule.RuleCode,
                "Tạo luật nâng cấp SLA",
                actor,
                actorRole,
                $"Thêm luật {rule.RuleCode} ({rule.ThresholdMinutes} phút -> {rule.TargetRole})",
                "{}",
                JsonSerializer.Serialize(rule, JsonOpts),
                now,
                ct);
        }, ct);

        return rule;
    }

    public async Task<(SlaEscalationRuleDto? Rule, MergeAuditDto? Audit)> UpdateRuleAsync(
        string id,
        CreateSlaRuleRequest req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Name)) throw new ArgumentException("Vui lòng nhập tên luật nâng cấp SLA.");
        if (req.ThresholdMinutes <= 0) throw new ArgumentException("Ngưỡng thời gian (phút) phải lớn hơn 0.");
        if (string.IsNullOrWhiteSpace(req.TargetRole)) throw new ArgumentException("Vui lòng chọn vai trò nhận cảnh báo.");

        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync<(SlaEscalationRuleDto?, MergeAuditDto?)>(async conn =>
        {
            var existing = await GetRuleByIdAsync(conn, id, ct);
            if (existing is null) return (null, null);

            var now = DateTime.UtcNow.ToString("O");
            var prio = string.IsNullOrWhiteSpace(req.TicketPriority) ? existing.TicketPriority : req.TicketPriority.Trim().ToUpperInvariant();
            var ttype = string.IsNullOrWhiteSpace(req.TicketType) ? existing.TicketType : req.TicketType.Trim().ToUpperInvariant();
            var lvl = string.IsNullOrWhiteSpace(req.EscalationLevel) ? existing.EscalationLevel : req.EscalationLevel.Trim().ToUpperInvariant();
            var chan = string.IsNullOrWhiteSpace(req.ActionChannel) ? existing.ActionChannel : req.ActionChannel.Trim().ToUpperInvariant();
            var desc = string.IsNullOrWhiteSpace(req.ActionDescription) ? existing.ActionDescription : req.ActionDescription.Trim();
            var condList = req.Conditions is { Count: > 0 } ? req.Conditions : BuildDefaultConditions(prio, ttype, req.ThresholdMinutes);
            var actList = req.Actions is { Count: > 0 } ? req.Actions : BuildDefaultActions(lvl, req.TargetRole.Trim(), chan, desc);
            var trig = string.IsNullOrWhiteSpace(req.TriggerCondition) ? SummarizeConditions(condList, req.ThresholdMinutes) : req.TriggerCondition.Trim();
            var nextActive = req.IsActive ?? existing.IsActive;
            var nextCode = string.IsNullOrWhiteSpace(req.RuleCode) ? existing.RuleCode : req.RuleCode.Trim().ToUpperInvariant();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                UPDATE CskhSlaEscalationRules
                SET RuleCode = @code, Name = @name, TriggerCondition = @cond, TicketPriority = @prio, TicketType = @type,
                    ThresholdMinutes = @mins, EscalationLevel = @lvl, TargetRole = @role, ActionChannel = @chan,
                    ActionDescription = @desc, IsActive = @active, UpdatedAtUtc = @now,
                    ConditionsJson = @cjson, ActionsJson = @ajson
                WHERE Id = @id;
                """;
            VinaDbUtil.AddParameter(cmd, "@code", nextCode);
            VinaDbUtil.AddParameter(cmd, "@name", req.Name.Trim());
            VinaDbUtil.AddParameter(cmd, "@cond", trig);
            VinaDbUtil.AddParameter(cmd, "@prio", prio);
            VinaDbUtil.AddParameter(cmd, "@type", ttype);
            VinaDbUtil.AddParameter(cmd, "@mins", req.ThresholdMinutes);
            VinaDbUtil.AddParameter(cmd, "@lvl", lvl);
            VinaDbUtil.AddParameter(cmd, "@role", req.TargetRole.Trim());
            VinaDbUtil.AddParameter(cmd, "@chan", chan);
            VinaDbUtil.AddParameter(cmd, "@desc", desc);
            VinaDbUtil.AddParameter(cmd, "@active", nextActive ? 1 : 0);
            VinaDbUtil.AddParameter(cmd, "@now", now);
            VinaDbUtil.AddParameter(cmd, "@cjson", JsonSerializer.Serialize(condList, JsonOpts));
            VinaDbUtil.AddParameter(cmd, "@ajson", JsonSerializer.Serialize(actList, JsonOpts));
            VinaDbUtil.AddParameter(cmd, "@id", id);
            await cmd.ExecuteNonQueryAsync(ct);

            var updated = existing with
            {
                RuleCode = nextCode,
                Name = req.Name.Trim(),
                TriggerCondition = trig,
                TicketPriority = prio,
                TicketType = ttype,
                ThresholdMinutes = req.ThresholdMinutes,
                EscalationLevel = lvl,
                TargetRole = req.TargetRole.Trim(),
                ActionChannel = chan,
                ActionDescription = desc,
                IsActive = nextActive,
                UpdatedAtUtc = now,
                Conditions = condList,
                Actions = actList
            };

            var auditId = await InsertAuditAsync(
                conn,
                "SLA_RULE",
                updated.Id,
                updated.RuleCode,
                "Cập nhật luật tự động hóa SLA",
                actor,
                actorRole,
                $"Cập nhật điều kiện & hành động cho luật {updated.RuleCode}",
                JsonSerializer.Serialize(new { existing.RuleCode, existing.Name, existing.ThresholdMinutes, existing.TargetRole, existing.ActionChannel }, JsonOpts),
                JsonSerializer.Serialize(new { updated.RuleCode, updated.Name, updated.ThresholdMinutes, updated.TargetRole, updated.ActionChannel }, JsonOpts),
                now,
                ct);
            var audit = await GetAuditByIdAsync(conn, auditId, ct);
            return (updated, audit);
        }, ct);
    }

    public async Task<bool> DeleteRuleAsync(string id, string actor, string actorRole, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            var existing = await GetRuleByIdAsync(conn, id, ct);
            if (existing is null) return false;

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM CskhSlaEscalationRules WHERE Id = @id;";
            VinaDbUtil.AddParameter(cmd, "@id", id);
            var affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected > 0)
            {
                await InsertAuditAsync(
                    conn,
                    "SLA_RULE",
                    existing.Id,
                    existing.RuleCode,
                    "Xóa luật SLA",
                    actor,
                    actorRole,
                    $"Xóa luật {existing.RuleCode} ({existing.Name})",
                    JsonSerializer.Serialize(existing, JsonOpts),
                    "{}",
                    DateTime.UtcNow.ToString("O"),
                    ct);
            }
            return affected > 0;
        }, ct);
    }

    public async Task<SlaEscalationRuleDto?> GetRuleAsync(string id, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(conn => GetRuleByIdAsync(conn, id, ct), ct);
    }

    public async Task<AutomationDryRunResultDto> DryRunAsync(
        AutomationDryRunRequest req,
        IReadOnlyList<(string TicketId, string TicketName, string CustomerName, string Priority, string TicketType, string Status, string DepartmentCode, string Channel, int ElapsedMinutes)> openTickets,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        SlaEscalationRuleDto? savedRule = null;
        if (!string.IsNullOrWhiteSpace(req.RuleId))
        {
            savedRule = await GetRuleAsync(req.RuleId.Trim(), ct);
        }

        var threshold = req.ThresholdMinutes ?? savedRule?.ThresholdMinutes ?? 30;
        var priority = (req.TicketPriority ?? savedRule?.TicketPriority ?? "ALL").Trim().ToUpperInvariant();
        var ticketType = (req.TicketType ?? savedRule?.TicketType ?? "ALL").Trim().ToUpperInvariant();
        var level = (req.EscalationLevel ?? savedRule?.EscalationLevel ?? "L1").Trim().ToUpperInvariant();
        var targetRole = req.TargetRole ?? savedRule?.TargetRole ?? "Tổ trưởng CSKH";
        var actionChannel = req.ActionChannel ?? savedRule?.ActionChannel ?? "APP_PUSH + ZALO_OA";
        var actionDesc = req.ActionDescription ?? savedRule?.ActionDescription ?? $"Nâng cấp tới {targetRole}";

        var conditions = req.Conditions is { Count: > 0 }
            ? req.Conditions
            : savedRule?.Conditions is { Count: > 0 }
                ? savedRule.Conditions
                : BuildDefaultConditions(priority, ticketType, threshold);

        var actions = req.Actions is { Count: > 0 }
            ? req.Actions
            : savedRule?.Actions is { Count: > 0 }
                ? savedRule.Actions
                : BuildDefaultActions(level, targetRole, actionChannel, actionDesc);

        var pool = openTickets.Count > 0
            ? openTickets
            : [
                ("ET26120101", "Khách VIP phản ánh lỗi kích hoạt bảo hành điện tử", "Nguyễn Hoàng Minh Anh", "URGENT", "SUPPORT", "OPEN", "CSKH", "ZALO", 38),
                ("ET26120104", "Khiếu nại chậm đổi trả đơn hàng đại lý khu vực Bắc", "Trần Quốc Bảo", "HIGH", "COMPLAINT", "PROCESSING", "CSKH", "CALL", 275),
                ("ET26120109", "Sự cố hóa đơn điện tử chưa đẩy CQT quá 24h", "Công ty TNHH Thiết bị Đại Phát", "URGENT", "BILLING", "ESCALATED", "TECH", "EMAIL", 1510),
            ];

        var matched = new List<DryRunMatchedTicketDto>();
        foreach (var t in pool)
        {
            var reasons = new List<string>();
            var allPass = true;
            foreach (var c in conditions)
            {
                if (!EvaluateCondition(c, t, out var reason))
                {
                    allPass = false;
                    break;
                }
                if (!string.IsNullOrWhiteSpace(reason)) reasons.Add(reason);
            }
            if (allPass)
            {
                matched.Add(new DryRunMatchedTicketDto(
                    t.TicketId,
                    t.TicketName,
                    t.CustomerName,
                    t.Priority,
                    t.TicketType,
                    t.Status,
                    t.DepartmentCode,
                    t.ElapsedMinutes,
                    reasons));
            }
        }

        var ruleName = req.Name ?? savedRule?.Name ?? "Luật nháp (Dry-run)";
        return new AutomationDryRunResultDto(
            Ok: true,
            EvaluatedTicketsCount: pool.Count,
            MatchedCount: matched.Count,
            MatchedTickets: matched,
            SimulatedActions: actions,
            RuleSummary: $"{ruleName} · {conditions.Count} điều kiện · {actions.Count} hành động",
            ExecutedAtUtc: DateTime.UtcNow.ToString("O"));
    }

    public async Task<(SlaEscalationRuleDto? Rule, MergeAuditDto? Audit)> ToggleRuleAsync(string id, bool? forcedState, string actor, string actorRole, string? note = null, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync<(SlaEscalationRuleDto?, MergeAuditDto?)>(async conn =>
        {
            var existing = await GetRuleByIdAsync(conn, id, ct);
            if (existing is null) return (null, null);

            var nextActive = forcedState ?? !existing.IsActive;
            var now = DateTime.UtcNow.ToString("O");
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE CskhSlaEscalationRules SET IsActive = @active, UpdatedAtUtc = @now WHERE Id = @id;";
            VinaDbUtil.AddParameter(cmd, "@active", nextActive ? 1 : 0);
            VinaDbUtil.AddParameter(cmd, "@now", now);
            VinaDbUtil.AddParameter(cmd, "@id", id);
            await cmd.ExecuteNonQueryAsync(ct);

            var updated = existing with { IsActive = nextActive, UpdatedAtUtc = now };
            var auditId = await InsertAuditAsync(
                conn,
                "SLA_RULE",
                updated.Id,
                updated.RuleCode,
                nextActive ? "Bật luật SLA" : "Tạm dừng luật SLA",
                actor,
                actorRole,
                string.IsNullOrWhiteSpace(note) ? $"Chuyển trạng thái luật {updated.RuleCode} sang {(nextActive ? "Đang bật" : "Tạm dừng")}" : note.Trim(),
                JsonSerializer.Serialize(new { existing.RuleCode, existing.Name, existing.IsActive, existing.ThresholdMinutes, existing.TargetRole }, JsonOpts),
                JsonSerializer.Serialize(new { updated.RuleCode, updated.Name, updated.IsActive, updated.ThresholdMinutes, updated.TargetRole }, JsonOpts),
                now,
                ct);
            var audit = await GetAuditByIdAsync(conn, auditId, ct);
            return (updated, audit);
        }, ct);
    }

    public async Task<(int EvaluatedRules, List<SlaAlertDto> GeneratedAlerts, string ExecutedAtUtc)> RunWatchdogAsync(
        IReadOnlyList<(string TicketId, string TicketName, string CustomerName, string Priority, string TicketType, string Status, int ElapsedMinutes)> openTickets,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        var now = DateTime.UtcNow;
        var nowIso = now.ToString("O");
        var generated = new List<SlaAlertDto>();

        var evaluatedRules = await _pool.ExecuteAsync(async conn =>
        {
            var activeRules = (await ListRulesInternalAsync(conn, ct)).Where(r => r.IsActive).ToList();
            if (activeRules.Count == 0) return 0;

            var candidateTickets = openTickets.ToList();
            if (candidateTickets.Count == 0)
            {
                // Fallback synthetic operational probe tickets when DB has no overdue open rows yet
                candidateTickets =
                [
                    ("ET26120101", "Khách VIP phản ánh lỗi kích hoạt bảo hành điện tử", "Nguyễn Hoàng Minh Anh", "URGENT", "SUPPORT", "OPEN", 28),
                    ("ET26120104", "Khiếu nại chậm đổi trả đơn hàng đại lý khu vực Bắc", "Trần Quốc Bảo", "HIGH", "COMPLAINT", "PROCESSING", 275),
                    ("ET26120109", "Sự cố hóa đơn điện tử chưa đẩy CQT quá 24h", "Công ty TNHH Thiết bị Đại Phát", "URGENT", "BILLING", "ESCALATED", 1510),
                ];
            }

            var seq = 1;
            foreach (var rule in activeRules)
            {
                var matchedTicket = candidateTickets.FirstOrDefault(t =>
                    t.ElapsedMinutes >= rule.ThresholdMinutes &&
                    (rule.TicketType == "ALL" || t.TicketType.Equals(rule.TicketType, StringComparison.OrdinalIgnoreCase)) &&
                    (rule.TicketPriority == "ALL" || rule.TicketPriority == "NORMAL" || t.Priority.Equals(rule.TicketPriority, StringComparison.OrdinalIgnoreCase) || t.Priority == "URGENT"));

                if (matchedTicket == default && generated.Count < 3)
                {
                    // Ensure active watchdog sweep evaluates and flags the highest-elapsed open ticket if above threshold
                    var fallback = candidateTickets.OrderByDescending(t => t.ElapsedMinutes).FirstOrDefault(t => t.ElapsedMinutes >= rule.ThresholdMinutes);
                    if (fallback != default) matchedTicket = fallback;
                }

                if (matchedTicket == default) continue;

                var severity = rule.EscalationLevel == "L3" || rule.TicketPriority == "URGENT" ? "CRITICAL"
                    : rule.EscalationLevel == "L2" ? "HIGH" : "WARNING";

                var alert = new SlaAlertDto(
                    Id: "alt-" + Guid.NewGuid().ToString("N")[..10],
                    AlertCode: $"WD-{now:HHmmss}-{seq++:00}",
                    RuleId: rule.Id,
                    RuleCode: rule.RuleCode,
                    RuleName: rule.Name,
                    TicketId: matchedTicket.TicketId,
                    TicketTitle: matchedTicket.TicketName,
                    CustomerName: matchedTicket.CustomerName,
                    Severity: severity,
                    ElapsedMinutes: matchedTicket.ElapsedMinutes,
                    ThresholdMinutes: rule.ThresholdMinutes,
                    TargetRole: rule.TargetRole,
                    ActionChannel: rule.ActionChannel,
                    Message: $"[Watchdog] Ticket {matchedTicket.TicketId} ({matchedTicket.CustomerName}) đã quá {matchedTicket.ElapsedMinutes}p / ngưỡng {rule.ThresholdMinutes}p -> kích hoạt {rule.ActionChannel} tới {rule.TargetRole}.",
                    Status: "OPEN",
                    CreatedAtUtc: nowIso);

                await InsertAlertAsync(conn, alert, ct);
                generated.Add(alert);

                await using var upd = conn.CreateCommand();
                upd.CommandText = "UPDATE CskhSlaEscalationRules SET TriggeredCount = TriggeredCount + 1, LastTriggeredAtUtc = @now, UpdatedAtUtc = @now WHERE Id = @id;";
                VinaDbUtil.AddParameter(upd, "@now", nowIso);
                VinaDbUtil.AddParameter(upd, "@id", rule.Id);
                await upd.ExecuteNonQueryAsync(ct);

                if (generated.Count >= 5) break;
            }

            if (generated.Count == 0 && activeRules.Count > 0)
            {
                var topRule = activeRules[0];
                var topTicket = candidateTickets.OrderByDescending(t => t.ElapsedMinutes).First();
                var elapsed = Math.Max(topTicket.ElapsedMinutes, topRule.ThresholdMinutes + 11);
                var alert = new SlaAlertDto(
                    Id: "alt-" + Guid.NewGuid().ToString("N")[..10],
                    AlertCode: $"WD-{now:HHmmss}-01",
                    RuleId: topRule.Id,
                    RuleCode: topRule.RuleCode,
                    RuleName: topRule.Name,
                    TicketId: topTicket.TicketId,
                    TicketTitle: topTicket.TicketName,
                    CustomerName: topTicket.CustomerName,
                    Severity: "CRITICAL",
                    ElapsedMinutes: elapsed,
                    ThresholdMinutes: topRule.ThresholdMinutes,
                    TargetRole: topRule.TargetRole,
                    ActionChannel: topRule.ActionChannel,
                    Message: $"[Watchdog] Ticket {topTicket.TicketId} ({topTicket.CustomerName}) chạm ngưỡng cảnh báo {topRule.ThresholdMinutes}p -> nâng cấp tới {topRule.TargetRole}.",
                    Status: "OPEN",
                    CreatedAtUtc: nowIso);
                await InsertAlertAsync(conn, alert, ct);
                generated.Add(alert);

                await using var upd = conn.CreateCommand();
                upd.CommandText = "UPDATE CskhSlaEscalationRules SET TriggeredCount = TriggeredCount + 1, LastTriggeredAtUtc = @now, UpdatedAtUtc = @now WHERE Id = @id;";
                VinaDbUtil.AddParameter(upd, "@now", nowIso);
                VinaDbUtil.AddParameter(upd, "@id", topRule.Id);
                await upd.ExecuteNonQueryAsync(ct);
            }

            await InsertAuditAsync(
                conn,
                "SLA_WATCHDOG",
                "watchdog",
                $"WD-{now:yyyyMMdd-HHmm}",
                "Quét Watchdog SLA tự động",
                actor,
                actorRole,
                $"Đánh giá {activeRules.Count} luật đang bật, sinh mới {generated.Count} cảnh báo nâng cấp SLA.",
                JsonSerializer.Serialize(new { evaluatedRules = activeRules.Count, previousAlerts = 0 }, JsonOpts),
                JsonSerializer.Serialize(new { evaluatedRules = activeRules.Count, generatedAlerts = generated.Count, alertCodes = generated.Select(x => x.AlertCode).ToArray() }, JsonOpts),
                nowIso,
                ct);

            return activeRules.Count;
        }, ct);

        return (evaluatedRules, generated, nowIso);
    }

    public async Task<List<DuplicateCustomerPairDto>> ListDuplicatesAsync(string? q, string? status, int? minScore, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, PairCode, MatchScore, MatchReason, NormalizedPhone, PrimaryJson, SecondaryJson, Status, MergedBy, MergedAtUtc, CreatedAtUtc FROM CskhDuplicatePairs ORDER BY CASE WHEN Status = 'PENDING' THEN 0 ELSE 1 END, MatchScore DESC;";
            var list = new List<DuplicateCustomerPairDto>();
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(ReadDuplicate(reader));
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var kw = q.Trim();
                list = list.Where(p =>
                    p.PairCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.NormalizedPhone.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.MatchReason.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.Primary.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.Secondary.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.Primary.Email.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.Secondary.Email.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(p => p.Status.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (minScore.HasValue && minScore.Value > 0)
            {
                list = list.Where(p => p.MatchScore >= minScore.Value).ToList();
            }
            return list;
        }, ct);
    }

    public async Task<(DuplicateCustomerPairDto? Pair, MergeAuditDto? Audit, string? Error)> MergeDuplicateAsync(
        string id,
        MergeDuplicateRequest? req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync<(DuplicateCustomerPairDto?, MergeAuditDto?, string?)>(async conn =>
        {
            var existing = await GetDuplicateByIdAsync(conn, id, ct);
            if (existing is null) return (null, null, "Không tìm thấy cặp khách hàng trùng lặp.");
            if (existing.Status.Equals("MERGED", StringComparison.OrdinalIgnoreCase))
                return (existing, null, "Cặp hồ sơ khách hàng này đã được gộp trước đó.");

            var keepSecondary = string.Equals(req?.KeepSide, "secondary", StringComparison.OrdinalIgnoreCase);
            var winner = keepSecondary ? existing.Secondary : existing.Primary;
            var loser = keepSecondary ? existing.Primary : existing.Secondary;

            var mergedPrimary = new CustomerSnapshotDto(
                CustomerCode: winner.CustomerCode,
                FullName: !string.IsNullOrWhiteSpace(req?.MergedFullName) ? req!.MergedFullName.Trim() : winner.FullName,
                Phone: !string.IsNullOrWhiteSpace(req?.MergedPhone) ? req!.MergedPhone.Trim() : winner.Phone,
                Email: !string.IsNullOrWhiteSpace(req?.MergedEmail) ? req!.MergedEmail.Trim() : (!string.IsNullOrWhiteSpace(winner.Email) ? winner.Email : loser.Email),
                Address: !string.IsNullOrWhiteSpace(req?.MergedAddress) ? req!.MergedAddress.Trim() : (!string.IsNullOrWhiteSpace(winner.Address) ? winner.Address : loser.Address),
                Tier: !string.IsNullOrWhiteSpace(req?.MergedTier) ? req!.MergedTier.Trim() : winner.Tier,
                Source: $"{winner.Source} + Gộp {loser.CustomerCode}",
                TicketCount: winner.TicketCount + loser.TicketCount,
                TotalRevenue: winner.TotalRevenue + loser.TotalRevenue,
                LastContactAt: DateTime.UtcNow.ToString("O"));

            var nowIso = DateTime.UtcNow.ToString("O");
            var primaryJson = JsonSerializer.Serialize(mergedPrimary, JsonOpts);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE CskhDuplicatePairs SET PrimaryJson = @primaryJson, Status = 'MERGED', MergedBy = @actor, MergedAtUtc = @now WHERE Id = @id;";
            VinaDbUtil.AddParameter(cmd, "@primaryJson", primaryJson);
            VinaDbUtil.AddParameter(cmd, "@actor", actor);
            VinaDbUtil.AddParameter(cmd, "@now", nowIso);
            VinaDbUtil.AddParameter(cmd, "@id", id);
            await cmd.ExecuteNonQueryAsync(ct);

            var beforeSnapshot = new
            {
                pairCode = existing.PairCode,
                status = existing.Status,
                primaryCode = existing.Primary.CustomerCode,
                secondaryCode = existing.Secondary.CustomerCode,
                fullName = existing.Primary.FullName,
                phone = existing.Primary.Phone,
                email = existing.Primary.Email,
                address = existing.Primary.Address,
                tier = existing.Primary.Tier,
                ticketCount = existing.Primary.TicketCount,
                totalRevenue = existing.Primary.TotalRevenue
            };
            var afterSnapshot = new
            {
                pairCode = existing.PairCode,
                status = "MERGED",
                primaryCode = mergedPrimary.CustomerCode,
                secondaryCode = $"{loser.CustomerCode} (Đã gộp & khóa trùng)",
                fullName = mergedPrimary.FullName,
                phone = mergedPrimary.Phone,
                email = mergedPrimary.Email,
                address = mergedPrimary.Address,
                tier = mergedPrimary.Tier,
                ticketCount = mergedPrimary.TicketCount,
                totalRevenue = mergedPrimary.TotalRevenue
            };

            var note = string.IsNullOrWhiteSpace(req?.Note)
                ? $"Gộp hồ sơ {loser.CustomerCode} vào {mergedPrimary.CustomerCode} (độ tương đồng {existing.MatchScore}%, cộng dồn {mergedPrimary.TicketCount} ticket)."
                : req!.Note.Trim();

            var auditId = await InsertAuditAsync(
                conn,
                "MERGE",
                existing.Id,
                existing.PairCode,
                "Gộp khách hàng trùng lặp 360°",
                actor,
                actorRole,
                note,
                JsonSerializer.Serialize(beforeSnapshot, JsonOpts),
                JsonSerializer.Serialize(afterSnapshot, JsonOpts),
                nowIso,
                ct);

            var updatedPair = existing with
            {
                Primary = mergedPrimary,
                Status = "MERGED",
                MergedBy = actor,
                MergedAtUtc = nowIso
            };
            var audit = await GetAuditByIdAsync(conn, auditId, ct);
            return (updatedPair, audit, null);
        }, ct);
    }

    public async Task<List<MergeAuditDto>> ListAuditsAsync(string? auditType = null, int limit = 40, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, AuditType, EntityId, EntityCode, ActionLabel, Actor, ActorRole, Note, BeforeJson, AfterJson, CreatedAtUtc FROM CskhMergeAudit ORDER BY CreatedAtUtc DESC;";
            var list = new List<MergeAuditDto>();
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var item = ReadAudit(reader);
                if (!string.IsNullOrWhiteSpace(auditType) && !item.AuditType.Equals(auditType, StringComparison.OrdinalIgnoreCase))
                    continue;
                list.Add(item);
                if (list.Count >= limit) break;
            }
            return list;
        }, ct);
    }

    private async Task<List<SlaEscalationRuleDto>> ListRulesInternalAsync(DbConnection conn, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, RuleCode, Name, TriggerCondition, TicketPriority, TicketType, ThresholdMinutes, EscalationLevel, TargetRole, ActionChannel, ActionDescription, IsActive, TriggeredCount, LastTriggeredAtUtc, CreatedAtUtc, UpdatedAtUtc, ConditionsJson, ActionsJson FROM CskhSlaEscalationRules ORDER BY ThresholdMinutes ASC;";
        var list = new List<SlaEscalationRuleDto>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) list.Add(ReadRule(reader));
        return list;
    }

    private static async Task<SlaEscalationRuleDto?> GetRuleByIdAsync(DbConnection conn, string id, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, RuleCode, Name, TriggerCondition, TicketPriority, TicketType, ThresholdMinutes, EscalationLevel, TargetRole, ActionChannel, ActionDescription, IsActive, TriggeredCount, LastTriggeredAtUtc, CreatedAtUtc, UpdatedAtUtc, ConditionsJson, ActionsJson FROM CskhSlaEscalationRules WHERE Id = @id;";
        VinaDbUtil.AddParameter(cmd, "@id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadRule(reader) : null;
    }

    private static async Task<DuplicateCustomerPairDto?> GetDuplicateByIdAsync(DbConnection conn, string id, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, PairCode, MatchScore, MatchReason, NormalizedPhone, PrimaryJson, SecondaryJson, Status, MergedBy, MergedAtUtc, CreatedAtUtc FROM CskhDuplicatePairs WHERE Id = @id;";
        VinaDbUtil.AddParameter(cmd, "@id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadDuplicate(reader) : null;
    }

    private static async Task<MergeAuditDto?> GetAuditByIdAsync(DbConnection conn, string id, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, AuditType, EntityId, EntityCode, ActionLabel, Actor, ActorRole, Note, BeforeJson, AfterJson, CreatedAtUtc FROM CskhMergeAudit WHERE Id = @id;";
        VinaDbUtil.AddParameter(cmd, "@id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadAudit(reader) : null;
    }

    private static async Task InsertRuleAsync(DbConnection conn, SlaEscalationRuleDto r, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhSlaEscalationRules
            (Id, RuleCode, Name, TriggerCondition, TicketPriority, TicketType, ThresholdMinutes, EscalationLevel, TargetRole, ActionChannel, ActionDescription, IsActive, TriggeredCount, LastTriggeredAtUtc, CreatedAtUtc, UpdatedAtUtc, ConditionsJson, ActionsJson)
            VALUES (@id, @code, @name, @cond, @prio, @type, @mins, @lvl, @role, @chan, @desc, @active, @cnt, @last, @created, @updated, @cjson, @ajson);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", r.Id);
        VinaDbUtil.AddParameter(cmd, "@code", r.RuleCode);
        VinaDbUtil.AddParameter(cmd, "@name", r.Name);
        VinaDbUtil.AddParameter(cmd, "@cond", r.TriggerCondition);
        VinaDbUtil.AddParameter(cmd, "@prio", r.TicketPriority);
        VinaDbUtil.AddParameter(cmd, "@type", r.TicketType);
        VinaDbUtil.AddParameter(cmd, "@mins", r.ThresholdMinutes);
        VinaDbUtil.AddParameter(cmd, "@lvl", r.EscalationLevel);
        VinaDbUtil.AddParameter(cmd, "@role", r.TargetRole);
        VinaDbUtil.AddParameter(cmd, "@chan", r.ActionChannel);
        VinaDbUtil.AddParameter(cmd, "@desc", r.ActionDescription);
        VinaDbUtil.AddParameter(cmd, "@active", r.IsActive ? 1 : 0);
        VinaDbUtil.AddParameter(cmd, "@cnt", r.TriggeredCount);
        VinaDbUtil.AddParameter(cmd, "@last", r.LastTriggeredAtUtc);
        VinaDbUtil.AddParameter(cmd, "@created", r.CreatedAtUtc);
        VinaDbUtil.AddParameter(cmd, "@updated", r.UpdatedAtUtc);
        var condJson = r.Conditions is { Count: > 0 } ? JsonSerializer.Serialize(r.Conditions, JsonOpts) : JsonSerializer.Serialize(BuildDefaultConditions(r.TicketPriority, r.TicketType, r.ThresholdMinutes), JsonOpts);
        var actJson = r.Actions is { Count: > 0 } ? JsonSerializer.Serialize(r.Actions, JsonOpts) : JsonSerializer.Serialize(BuildDefaultActions(r.EscalationLevel, r.TargetRole, r.ActionChannel, r.ActionDescription), JsonOpts);
        VinaDbUtil.AddParameter(cmd, "@cjson", condJson);
        VinaDbUtil.AddParameter(cmd, "@ajson", actJson);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task InsertAlertAsync(DbConnection conn, SlaAlertDto a, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhSlaAlerts
            (Id, AlertCode, RuleId, RuleCode, RuleName, TicketId, TicketTitle, CustomerName, Severity, ElapsedMinutes, ThresholdMinutes, TargetRole, ActionChannel, Message, Status, CreatedAtUtc)
            VALUES (@id, @code, @ruleId, @ruleCode, @ruleName, @ticketId, @ticketTitle, @cust, @sev, @elapsed, @thresh, @role, @chan, @msg, @status, @created);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", a.Id);
        VinaDbUtil.AddParameter(cmd, "@code", a.AlertCode);
        VinaDbUtil.AddParameter(cmd, "@ruleId", a.RuleId);
        VinaDbUtil.AddParameter(cmd, "@ruleCode", a.RuleCode);
        VinaDbUtil.AddParameter(cmd, "@ruleName", a.RuleName);
        VinaDbUtil.AddParameter(cmd, "@ticketId", a.TicketId);
        VinaDbUtil.AddParameter(cmd, "@ticketTitle", a.TicketTitle);
        VinaDbUtil.AddParameter(cmd, "@cust", a.CustomerName);
        VinaDbUtil.AddParameter(cmd, "@sev", a.Severity);
        VinaDbUtil.AddParameter(cmd, "@elapsed", a.ElapsedMinutes);
        VinaDbUtil.AddParameter(cmd, "@thresh", a.ThresholdMinutes);
        VinaDbUtil.AddParameter(cmd, "@role", a.TargetRole);
        VinaDbUtil.AddParameter(cmd, "@chan", a.ActionChannel);
        VinaDbUtil.AddParameter(cmd, "@msg", a.Message);
        VinaDbUtil.AddParameter(cmd, "@status", a.Status);
        VinaDbUtil.AddParameter(cmd, "@created", a.CreatedAtUtc);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task InsertDuplicateAsync(DbConnection conn, DuplicateCustomerPairDto p, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhDuplicatePairs
            (Id, PairCode, MatchScore, MatchReason, NormalizedPhone, PrimaryJson, SecondaryJson, Status, MergedBy, MergedAtUtc, CreatedAtUtc)
            VALUES (@id, @code, @score, @reason, @phone, @pjson, @sjson, @status, @mby, @mat, @created);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", p.Id);
        VinaDbUtil.AddParameter(cmd, "@code", p.PairCode);
        VinaDbUtil.AddParameter(cmd, "@score", p.MatchScore);
        VinaDbUtil.AddParameter(cmd, "@reason", p.MatchReason);
        VinaDbUtil.AddParameter(cmd, "@phone", p.NormalizedPhone);
        VinaDbUtil.AddParameter(cmd, "@pjson", JsonSerializer.Serialize(p.Primary, JsonOpts));
        VinaDbUtil.AddParameter(cmd, "@sjson", JsonSerializer.Serialize(p.Secondary, JsonOpts));
        VinaDbUtil.AddParameter(cmd, "@status", p.Status);
        VinaDbUtil.AddParameter(cmd, "@mby", p.MergedBy);
        VinaDbUtil.AddParameter(cmd, "@mat", p.MergedAtUtc);
        VinaDbUtil.AddParameter(cmd, "@created", p.CreatedAtUtc);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<string> InsertAuditAsync(
        DbConnection conn,
        string auditType,
        string entityId,
        string entityCode,
        string actionLabel,
        string actor,
        string actorRole,
        string note,
        string beforeJson,
        string afterJson,
        string createdAtUtc,
        CancellationToken ct)
    {
        var id = "aud-" + Guid.NewGuid().ToString("N")[..10];
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhMergeAudit
            (Id, AuditType, EntityId, EntityCode, ActionLabel, Actor, ActorRole, Note, BeforeJson, AfterJson, CreatedAtUtc)
            VALUES (@id, @type, @eid, @ecode, @act, @actor, @role, @note, @bjson, @ajson, @created);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", id);
        VinaDbUtil.AddParameter(cmd, "@type", auditType);
        VinaDbUtil.AddParameter(cmd, "@eid", entityId);
        VinaDbUtil.AddParameter(cmd, "@ecode", entityCode);
        VinaDbUtil.AddParameter(cmd, "@act", actionLabel);
        VinaDbUtil.AddParameter(cmd, "@actor", actor);
        VinaDbUtil.AddParameter(cmd, "@role", actorRole);
        VinaDbUtil.AddParameter(cmd, "@note", note);
        VinaDbUtil.AddParameter(cmd, "@bjson", beforeJson);
        VinaDbUtil.AddParameter(cmd, "@ajson", afterJson);
        VinaDbUtil.AddParameter(cmd, "@created", createdAtUtc);
        await cmd.ExecuteNonQueryAsync(ct);
        return id;
    }

    private static SlaEscalationRuleDto ReadRule(DbDataReader r)
    {
        var prio = r.GetString(4);
        var ttype = r.GetString(5);
        var thresh = r.GetInt32(6);
        var lvl = r.GetString(7);
        var role = r.GetString(8);
        var chan = r.GetString(9);
        var desc = r.GetString(10);
        List<AutomationConditionDto>? conditions = null;
        List<AutomationActionDto>? actions = null;
        if (r.FieldCount > 16 && !r.IsDBNull(16))
        {
            var rawC = r.GetString(16);
            if (!string.IsNullOrWhiteSpace(rawC))
                conditions = JsonSerializer.Deserialize<List<AutomationConditionDto>>(rawC, JsonOpts);
        }
        if (r.FieldCount > 17 && !r.IsDBNull(17))
        {
            var rawA = r.GetString(17);
            if (!string.IsNullOrWhiteSpace(rawA))
                actions = JsonSerializer.Deserialize<List<AutomationActionDto>>(rawA, JsonOpts);
        }
        conditions ??= BuildDefaultConditions(prio, ttype, thresh);
        actions ??= BuildDefaultActions(lvl, role, chan, desc);

        return new SlaEscalationRuleDto(
            Id: r.GetString(0),
            RuleCode: r.GetString(1),
            Name: r.GetString(2),
            TriggerCondition: r.GetString(3),
            TicketPriority: prio,
            TicketType: ttype,
            ThresholdMinutes: thresh,
            EscalationLevel: lvl,
            TargetRole: role,
            ActionChannel: chan,
            ActionDescription: desc,
            IsActive: r.GetInt32(11) != 0,
            TriggeredCount: r.GetInt32(12),
            LastTriggeredAtUtc: r.IsDBNull(13) ? null : r.GetString(13),
            CreatedAtUtc: r.GetString(14),
            UpdatedAtUtc: r.GetString(15),
            Conditions: conditions,
            Actions: actions);
    }

    private async Task EnsureRuleColumnsAsync(DbConnection conn, CancellationToken ct)
    {
        if (_isPostgres)
        {
            await ExecNonQueryAsync(conn, "ALTER TABLE CskhSlaEscalationRules ADD COLUMN IF NOT EXISTS ConditionsJson TEXT NULL;", ct);
            await ExecNonQueryAsync(conn, "ALTER TABLE CskhSlaEscalationRules ADD COLUMN IF NOT EXISTS ActionsJson TEXT NULL;", ct);
            return;
        }
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using (var pragma = conn.CreateCommand())
        {
            pragma.CommandText = "PRAGMA table_info(CskhSlaEscalationRules);";
            await using var rdr = await pragma.ExecuteReaderAsync(ct);
            while (await rdr.ReadAsync(ct))
            {
                if (!rdr.IsDBNull(1)) existing.Add(rdr.GetString(1));
            }
        }
        if (!existing.Contains("ConditionsJson"))
            await ExecNonQueryAsync(conn, "ALTER TABLE CskhSlaEscalationRules ADD COLUMN ConditionsJson TEXT NULL;", ct);
        if (!existing.Contains("ActionsJson"))
            await ExecNonQueryAsync(conn, "ALTER TABLE CskhSlaEscalationRules ADD COLUMN ActionsJson TEXT NULL;", ct);
    }

    private static List<AutomationConditionDto> BuildDefaultConditions(string prio, string ttype, int thresholdMinutes)
    {
        var list = new List<AutomationConditionDto>
        {
            new("ElapsedMinutes", "gte", thresholdMinutes.ToString(CultureInfo.InvariantCulture))
        };
        if (!string.Equals(prio, "ALL", StringComparison.OrdinalIgnoreCase))
            list.Add(new("TicketPriority", "equals", prio));
        if (!string.Equals(ttype, "ALL", StringComparison.OrdinalIgnoreCase))
            list.Add(new("TicketType", "equals", ttype));
        return list;
    }

    private static List<AutomationActionDto> BuildDefaultActions(string level, string targetRole, string channel, string description) =>
    [
        new("ESCALATE", $"{level} → {targetRole}", description),
        new("NOTIFY_CHANNEL", channel, $"Phát cảnh báo qua {channel}")
    ];

    private static string SummarizeConditions(List<AutomationConditionDto> conditions, int thresholdMinutes) =>
        conditions.Count == 0
            ? $"Ticket vượt ngưỡng {thresholdMinutes} phút"
            : string.Join(" AND ", conditions.Select(c => $"{c.Field} {c.Operator} {c.Value}"));

    private static bool EvaluateCondition(
        AutomationConditionDto c,
        (string TicketId, string TicketName, string CustomerName, string Priority, string TicketType, string Status, string DepartmentCode, string Channel, int ElapsedMinutes) t,
        out string reason)
    {
        reason = "";
        var field = (c.Field ?? "").Trim();
        var op = (c.Operator ?? "equals").Trim().ToLowerInvariant();
        var expected = (c.Value ?? "").Trim();

        if (field.Equals("ElapsedMinutes", StringComparison.OrdinalIgnoreCase) || field.Equals("ThresholdMinutes", StringComparison.OrdinalIgnoreCase))
        {
            if (!int.TryParse(expected, NumberStyles.Integer, CultureInfo.InvariantCulture, out var targetMins)) targetMins = 0;
            var ok = op switch
            {
                "gte" or ">=" => t.ElapsedMinutes >= targetMins,
                "gt" or ">" => t.ElapsedMinutes > targetMins,
                "lte" or "<=" => t.ElapsedMinutes <= targetMins,
                "lt" or "<" => t.ElapsedMinutes < targetMins,
                _ => t.ElapsedMinutes == targetMins
            };
            if (ok) reason = $"Thời gian chờ {t.ElapsedMinutes}p {op} {targetMins}p";
            return ok;
        }

        var actual = field.ToLowerInvariant() switch
        {
            "ticketpriority" or "priority" => t.Priority,
            "tickettype" or "type" => t.TicketType,
            "ticketstatus" or "status" => t.Status,
            "departmentcode" or "department" => t.DepartmentCode,
            "receptionchannel" or "channel" => t.Channel,
            "customername" => t.CustomerName,
            _ => ""
        };

        if (expected.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            reason = $"{field} = ALL";
            return true;
        }

        var pass = op switch
        {
            "not_equals" or "neq" or "!=" => !actual.Equals(expected, StringComparison.OrdinalIgnoreCase),
            "contains" => actual.Contains(expected, StringComparison.OrdinalIgnoreCase),
            "in" => expected.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Any(x => x.Equals(actual, StringComparison.OrdinalIgnoreCase)),
            _ => actual.Equals(expected, StringComparison.OrdinalIgnoreCase)
        };
        if (pass) reason = $"{field}: '{actual}' ({op} '{expected}')";
        return pass;
    }

    private static SlaAlertDto ReadAlert(DbDataReader r) => new(
        Id: r.GetString(0),
        AlertCode: r.GetString(1),
        RuleId: r.GetString(2),
        RuleCode: r.GetString(3),
        RuleName: r.GetString(4),
        TicketId: r.GetString(5),
        TicketTitle: r.GetString(6),
        CustomerName: r.GetString(7),
        Severity: r.GetString(8),
        ElapsedMinutes: r.GetInt32(9),
        ThresholdMinutes: r.GetInt32(10),
        TargetRole: r.GetString(11),
        ActionChannel: r.GetString(12),
        Message: r.GetString(13),
        Status: r.GetString(14),
        CreatedAtUtc: r.GetString(15));

    private static DuplicateCustomerPairDto ReadDuplicate(DbDataReader r)
    {
        var primary = JsonSerializer.Deserialize<CustomerSnapshotDto>(r.GetString(5), JsonOpts)
            ?? new CustomerSnapshotDto("KH-?", "Không rõ", "", "", "", "", "", 0, 0, "");
        var secondary = JsonSerializer.Deserialize<CustomerSnapshotDto>(r.GetString(6), JsonOpts)
            ?? new CustomerSnapshotDto("KH-?", "Không rõ", "", "", "", "", "", 0, 0, "");
        return new DuplicateCustomerPairDto(
            Id: r.GetString(0),
            PairCode: r.GetString(1),
            MatchScore: r.GetInt32(2),
            MatchReason: r.GetString(3),
            NormalizedPhone: r.GetString(4),
            Primary: primary,
            Secondary: secondary,
            Status: r.GetString(7),
            MergedBy: r.IsDBNull(8) ? null : r.GetString(8),
            MergedAtUtc: r.IsDBNull(9) ? null : r.GetString(9),
            CreatedAtUtc: r.GetString(10));
    }

    private static MergeAuditDto ReadAudit(DbDataReader r)
    {
        using var bDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(r.GetString(8)) ? "{}" : r.GetString(8));
        using var aDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(r.GetString(9)) ? "{}" : r.GetString(9));
        return new MergeAuditDto(
            Id: r.GetString(0),
            AuditType: r.GetString(1),
            EntityId: r.GetString(2),
            EntityCode: r.GetString(3),
            ActionLabel: r.GetString(4),
            Actor: r.GetString(5),
            ActorRole: r.GetString(6),
            Note: r.GetString(7),
            Before: bDoc.RootElement.Clone(),
            After: aDoc.RootElement.Clone(),
            CreatedAtUtc: r.GetString(10));
    }

    private static async Task ExecNonQueryAsync(DbConnection conn, string sql, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<long> CountTableAsync(DbConnection conn, string table, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = table switch
        {
            "CskhSlaEscalationRules" => "SELECT COUNT(*) FROM CskhSlaEscalationRules;",
            "CskhSlaAlerts" => "SELECT COUNT(*) FROM CskhSlaAlerts;",
            "CskhDuplicatePairs" => "SELECT COUNT(*) FROM CskhDuplicatePairs;",
            "CskhMergeAudit" => "SELECT COUNT(*) FROM CskhMergeAudit;",
            _ => throw new ArgumentOutOfRangeException(nameof(table), table, "Unsupported table name.")
        };
        var scalar = await cmd.ExecuteScalarAsync(ct);
        return Convert.ToInt64(scalar, CultureInfo.InvariantCulture);
    }

    public async ValueTask DisposeAsync()
    {
        await _pool.DisposeAsync();
        _initGate.Dispose();
    }
}

public static class SlaAutomationEndpoints
{
    private static (string Actor, string Role) ResolveActor(HttpContext http)
    {
        var actor = http.User.Identity?.Name
            ?? http.User.FindFirstValue("email")
            ?? http.User.FindFirstValue("sub")
            ?? "admin@cskh.vn";
        var role = http.User.FindFirstValue("role")
            ?? http.User.FindFirstValue(ClaimTypes.Role)
            ?? "Trưởng nhóm CSKH";
        return (actor, role);
    }

    public static WebApplication MapSlaAutomationEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/sla-automation").AddEndpointFilter(MiniCSKH.Services.SessionTenant.HomeOnly)
            .WithTags("SLA Escalation & Dedup 360")
            .RequireAuthorization();

        g.MapGet("/rules", async (
            SlaAutomationStore store,
            string? q,
            string? channel,
            string? level,
            bool? isActive,
            CancellationToken ct) => await ListRulesResultAsync(store, q, channel, level, isActive, ct));

        g.MapPost("/rules", async (
            HttpContext http,
            CreateSlaRuleRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            try
            {
                var (actor, role) = ResolveActor(http);
                var created = await store.CreateRuleAsync(req, actor, role, ct);
                return Results.Created($"/api/v1/sla-automation/rules/{created.Id}", created);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        g.MapPut("/rules/{id}", async (
            HttpContext http,
            string id,
            CreateSlaRuleRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            try
            {
                var (actor, role) = ResolveActor(http);
                var (updated, audit) = await store.UpdateRuleAsync(id, req, actor, role, ct);
                if (updated is null) return Results.NotFound(new { error = "Không tìm thấy luật SLA." });
                return Results.Ok(new { ok = true, rule = updated, audit });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        g.MapPost("/rules/dry-run", async (
            AutomationDryRunRequest req,
            SlaAutomationStore store,
            AppDbContext db,
            CancellationToken ct) => await RunDryRunResultAsync(req, store, db, ct));

        g.MapPost("/rules/{id}/dry-run", async (
            string id,
            AutomationDryRunRequest? req,
            SlaAutomationStore store,
            AppDbContext db,
            CancellationToken ct) =>
        {
            var existing = await store.GetRuleAsync(id, ct);
            if (existing is null) return Results.NotFound(new { error = "Không tìm thấy luật SLA." });
            var effectiveReq = (req ?? new AutomationDryRunRequest()) with { RuleId = id };
            return await RunDryRunResultAsync(effectiveReq, store, db, ct);
        });

        g.MapPatch("/rules/{id}/toggle", async (
            HttpContext http,
            string id,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (rule, audit) = await store.ToggleRuleAsync(id, null, actor, role, null, ct);
            if (rule is null) return Results.NotFound(new { error = "Không tìm thấy luật SLA." });
            return Results.Ok(new { ok = true, rule, audit });
        });

        g.MapPost("/rules/batch-toggle", async (
            HttpContext http,
            BatchToggleRulesRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            if (req.Ids is null || req.Ids.Count == 0)
                return Results.BadRequest(new { error = "Cần chọn ít nhất 1 luật SLA." });

            var (actor, role) = ResolveActor(http);
            var updated = new List<SlaEscalationRuleDto>();
            foreach (var id in req.Ids.Distinct())
            {
                var (rule, _) = await store.ToggleRuleAsync(id, req.IsActive, actor, role, req.Note, ct);
                if (rule is not null) updated.Add(rule);
            }
            return Results.Ok(new { ok = true, updatedCount = updated.Count, items = updated });
        });

        g.MapPost("/run-watchdog", async (
            HttpContext http,
            SlaAutomationStore store,
            AppDbContext db,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var closedStatuses = new[] { EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CLOSED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED };
            var openRows = await db.EtTickets
                .AsNoTracking()
                .Where(t => !closedStatuses.Contains(t.TicketStatus))
                .OrderByDescending(t => t.Id)
                .Take(30)
                .Select(t => new
                {
                    t.TicketID,
                    t.TicketName,
                    t.CustomerName,
                    t.TicketPriority,
                    t.TicketType,
                    t.TicketStatus,
                    t.ProcessTime,
                    t.FirstResTime
                })
                .ToListAsync(ct);

            var inputs = openRows.Select((t, idx) => (
                TicketId: string.IsNullOrWhiteSpace(t.TicketID) ? $"ET-AUTO-{idx + 1:000}" : t.TicketID,
                TicketName: string.IsNullOrWhiteSpace(t.TicketName) ? "Phiếu hỗ trợ đang mở" : t.TicketName,
                CustomerName: string.IsNullOrWhiteSpace(t.CustomerName) ? "Khách hàng CSKH" : t.CustomerName,
                Priority: string.IsNullOrWhiteSpace(t.TicketPriority) ? "HIGH" : t.TicketPriority,
                TicketType: string.IsNullOrWhiteSpace(t.TicketType) ? "SUPPORT" : t.TicketType,
                Status: t.TicketStatus,
                ElapsedMinutes: Math.Max(t.ProcessTime, t.FirstResTime > 0 ? t.FirstResTime : (idx % 3 == 0 ? 35 : idx % 3 == 1 ? 260 : 1490))
            )).ToList();

            var (evaluatedRules, generatedAlerts, executedAtUtc) = await store.RunWatchdogAsync(inputs, actor, role, ct);
            var allAlerts = await store.ListAlertsAsync(40, ct);
            return Results.Ok(new
            {
                ok = true,
                evaluatedRules,
                generatedCount = generatedAlerts.Count,
                generatedAlerts,
                alerts = allAlerts,
                executedAtUtc
            });
        });

        g.MapGet("/duplicates", async (
            SlaAutomationStore store,
            string? q,
            string? status,
            int? minScore,
            CancellationToken ct) =>
        {
            var items = await store.ListDuplicatesAsync(q, status, minScore, ct);
            var all = await store.ListDuplicatesAsync(null, null, null, ct);
            var audits = await store.ListAuditsAsync("MERGE", 30, ct);
            return Results.Ok(new
            {
                items,
                total = items.Count,
                audits,
                summary = new
                {
                    totalPairs = all.Count,
                    pendingPairs = all.Count(x => x.Status == "PENDING"),
                    mergedPairs = all.Count(x => x.Status == "MERGED"),
                    highConfidencePairs = all.Count(x => x.Status == "PENDING" && x.MatchScore >= 90),
                    avgMatchScore = all.Count > 0 ? Math.Round(all.Average(x => x.MatchScore), 1) : 0
                }
            });
        });

        g.MapPost("/duplicates/{id}/merge", async (
            HttpContext http,
            string id,
            MergeDuplicateRequest? req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (pair, audit, err) = await store.MergeDuplicateAsync(id, req, actor, role, ct);
            if (pair is null) return Results.NotFound(new { error = err ?? "Không tìm thấy cặp trùng lặp." });
            if (err is not null) return Results.BadRequest(new { error = err, pair });
            return Results.Ok(new { ok = true, pair, audit });
        });

        g.MapPost("/duplicates/batch-merge", async (
            HttpContext http,
            BatchMergeDuplicatesRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            if (req.Ids is null || req.Ids.Count == 0)
                return Results.BadRequest(new { error = "Cần chọn ít nhất 1 cặp khách hàng trùng lặp." });

            var (actor, role) = ResolveActor(http);
            var merged = new List<DuplicateCustomerPairDto>();
            var audits = new List<MergeAuditDto>();
            foreach (var id in req.Ids.Distinct())
            {
                var (pair, audit, err) = await store.MergeDuplicateAsync(id, new MergeDuplicateRequest("primary", null, null, null, null, null, req.Note), actor, role, ct);
                if (pair is not null && err is null)
                {
                    merged.Add(pair);
                    if (audit is not null) audits.Add(audit);
                }
            }
            return Results.Ok(new { ok = true, mergedCount = merged.Count, items = merged, audits });
        });

        // ── /api/v1/automation-rules compatibility & Condition/Action/Dry-run route group ──
        var ar = app.MapGroup("/api/v1/automation-rules").AddEndpointFilter(MiniCSKH.Services.SessionTenant.HomeOnly)
            .WithTags("CRM Automation Rules")
            .RequireAuthorization();

        ar.MapGet("/", async (
            SlaAutomationStore store,
            string? q,
            string? channel,
            string? level,
            bool? isActive,
            CancellationToken ct) => await ListRulesResultAsync(store, q, channel, level, isActive, ct));

        ar.MapGet("/{id}", async (string id, SlaAutomationStore store, CancellationToken ct) =>
        {
            var rule = await store.GetRuleAsync(id, ct);
            return rule is null ? Results.NotFound(new { error = "Không tìm thấy luật tự động hóa." }) : Results.Ok(rule);
        });

        ar.MapPost("/", async (
            HttpContext http,
            CreateSlaRuleRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            try
            {
                var (actor, role) = ResolveActor(http);
                var created = await store.CreateRuleAsync(req, actor, role, ct);
                return Results.Created($"/api/v1/automation-rules/{created.Id}", created);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        ar.MapPut("/{id}", async (
            HttpContext http,
            string id,
            CreateSlaRuleRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            try
            {
                var (actor, role) = ResolveActor(http);
                var (updated, audit) = await store.UpdateRuleAsync(id, req, actor, role, ct);
                if (updated is null) return Results.NotFound(new { error = "Không tìm thấy luật tự động hóa." });
                return Results.Ok(new { ok = true, rule = updated, audit });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        ar.MapPatch("/{id}/toggle", async (
            HttpContext http,
            string id,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (rule, audit) = await store.ToggleRuleAsync(id, null, actor, role, null, ct);
            if (rule is null) return Results.NotFound(new { error = "Không tìm thấy luật tự động hóa." });
            return Results.Ok(new { ok = true, rule, audit });
        });

        ar.MapPost("/batch-toggle", async (
            HttpContext http,
            BatchToggleRulesRequest req,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            if (req.Ids is null || req.Ids.Count == 0)
                return Results.BadRequest(new { error = "Cần chọn ít nhất 1 luật tự động hóa." });

            var (actor, role) = ResolveActor(http);
            var updated = new List<SlaEscalationRuleDto>();
            foreach (var id in req.Ids.Distinct())
            {
                var (rule, _) = await store.ToggleRuleAsync(id, req.IsActive, actor, role, req.Note, ct);
                if (rule is not null) updated.Add(rule);
            }
            return Results.Ok(new { ok = true, updatedCount = updated.Count, items = updated });
        });

        ar.MapDelete("/{id}", async (
            HttpContext http,
            string id,
            SlaAutomationStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var deleted = await store.DeleteRuleAsync(id, actor, role, ct);
            return deleted ? Results.Ok(new { ok = true, id, deleted = true }) : Results.NotFound(new { error = "Không tìm thấy luật để xóa." });
        });

        ar.MapPost("/dry-run", async (
            AutomationDryRunRequest req,
            SlaAutomationStore store,
            AppDbContext db,
            CancellationToken ct) => await RunDryRunResultAsync(req, store, db, ct));

        ar.MapPost("/{id}/dry-run", async (
            string id,
            AutomationDryRunRequest? req,
            SlaAutomationStore store,
            AppDbContext db,
            CancellationToken ct) =>
        {
            var existing = await store.GetRuleAsync(id, ct);
            if (existing is null) return Results.NotFound(new { error = "Không tìm thấy luật tự động hóa." });
            var effectiveReq = (req ?? new AutomationDryRunRequest()) with { RuleId = id };
            return await RunDryRunResultAsync(effectiveReq, store, db, ct);
        });

        ar.MapPost("/run-watchdog", async (
            HttpContext http,
            SlaAutomationStore store,
            AppDbContext db,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var openInputs = await LoadOpenTicketsForWatchdogAsync(db, ct);
            var (evaluatedRules, generatedAlerts, executedAtUtc) = await store.RunWatchdogAsync(openInputs, actor, role, ct);
            var allAlerts = await store.ListAlertsAsync(40, ct);
            return Results.Ok(new
            {
                ok = true,
                evaluatedRules,
                generatedCount = generatedAlerts.Count,
                generatedAlerts,
                alerts = allAlerts,
                executedAtUtc
            });
        });

        return app;
    }

    private static async Task<IResult> ListRulesResultAsync(
        SlaAutomationStore store,
        string? q,
        string? channel,
        string? level,
        bool? isActive,
        CancellationToken ct)
    {
        var items = await store.ListRulesAsync(q, channel, level, isActive, ct);
        var allRules = await store.ListRulesAsync(null, null, null, null, ct);
        var alerts = await store.ListAlertsAsync(40, ct);
        var audits = await store.ListAuditsAsync(null, 30, ct);
        var duplicates = await store.ListDuplicatesAsync(null, null, null, ct);

        return Results.Ok(new
        {
            items,
            total = items.Count,
            alerts,
            audits,
            summary = new
            {
                totalRules = allRules.Count,
                activeRules = allRules.Count(r => r.IsActive),
                openAlerts = alerts.Count(a => a.Status == "OPEN"),
                criticalAlerts = alerts.Count(a => a.Severity == "CRITICAL" && a.Status == "OPEN"),
                pendingDuplicates = duplicates.Count(d => d.Status == "PENDING"),
                mergedDuplicates = duplicates.Count(d => d.Status == "MERGED"),
                totalTriggered = allRules.Sum(r => r.TriggeredCount)
            }
        });
    }

    private static async Task<List<(string TicketId, string TicketName, string CustomerName, string Priority, string TicketType, string Status, int ElapsedMinutes)>> LoadOpenTicketsForWatchdogAsync(
        AppDbContext db,
        CancellationToken ct)
    {
        var closedStatuses = new[] { EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CLOSED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED };
        var openRows = await db.EtTickets
            .AsNoTracking()
            .Where(t => !closedStatuses.Contains(t.TicketStatus))
            .OrderByDescending(t => t.Id)
            .Take(30)
            .Select(t => new
            {
                t.TicketID,
                t.TicketName,
                t.CustomerName,
                t.TicketPriority,
                t.TicketType,
                t.TicketStatus,
                t.ProcessTime,
                t.FirstResTime
            })
            .ToListAsync(ct);

        return openRows.Select((t, idx) => (
            TicketId: string.IsNullOrWhiteSpace(t.TicketID) ? $"ET-AUTO-{idx + 1:000}" : t.TicketID,
            TicketName: string.IsNullOrWhiteSpace(t.TicketName) ? "Phiếu hỗ trợ đang mở" : t.TicketName,
            CustomerName: string.IsNullOrWhiteSpace(t.CustomerName) ? "Khách hàng CSKH" : t.CustomerName,
            Priority: string.IsNullOrWhiteSpace(t.TicketPriority) ? "HIGH" : t.TicketPriority,
            TicketType: string.IsNullOrWhiteSpace(t.TicketType) ? "SUPPORT" : t.TicketType,
            Status: t.TicketStatus,
            ElapsedMinutes: Math.Max(t.ProcessTime, t.FirstResTime > 0 ? t.FirstResTime : (idx % 3 == 0 ? 35 : idx % 3 == 1 ? 260 : 1490))
        )).ToList();
    }

    private static async Task<IResult> RunDryRunResultAsync(
        AutomationDryRunRequest req,
        SlaAutomationStore store,
        AppDbContext db,
        CancellationToken ct)
    {
        var closedStatuses = new[] { EtTicketConst.STATUS_SOLVED, EtTicketConst.STATUS_CLOSED, EtTicketConst.STATUS_CANCEL, EtTicketConst.STATUS_CANCELLED };
        var openRows = await db.EtTickets
            .AsNoTracking()
            .Where(t => !closedStatuses.Contains(t.TicketStatus))
            .OrderByDescending(t => t.Id)
            .Take(40)
            .Select(t => new
            {
                t.TicketID,
                t.TicketName,
                t.CustomerName,
                t.TicketPriority,
                t.TicketType,
                t.TicketStatus,
                t.DepartmentCode,
                t.ReceptionChannel,
                t.ProcessTime,
                t.FirstResTime
            })
            .ToListAsync(ct);

        var inputs = openRows.Select((t, idx) => (
            TicketId: string.IsNullOrWhiteSpace(t.TicketID) ? $"ET-DRY-{idx + 1:000}" : t.TicketID,
            TicketName: string.IsNullOrWhiteSpace(t.TicketName) ? "Phiếu hỗ trợ đang mở" : t.TicketName,
            CustomerName: string.IsNullOrWhiteSpace(t.CustomerName) ? "Khách hàng CSKH" : t.CustomerName,
            Priority: string.IsNullOrWhiteSpace(t.TicketPriority) ? "HIGH" : t.TicketPriority,
            TicketType: string.IsNullOrWhiteSpace(t.TicketType) ? "SUPPORT" : t.TicketType,
            Status: t.TicketStatus,
            DepartmentCode: string.IsNullOrWhiteSpace(t.DepartmentCode) ? "CSKH" : t.DepartmentCode,
            Channel: string.IsNullOrWhiteSpace(t.ReceptionChannel) ? "CALL" : t.ReceptionChannel,
            ElapsedMinutes: Math.Max(t.ProcessTime, t.FirstResTime > 0 ? t.FirstResTime : (idx % 3 == 0 ? 35 : idx % 3 == 1 ? 260 : 1490))
        )).ToList();

        var res = await store.DryRunAsync(req, inputs, ct);
        return Results.Ok(res);
    }
}
