using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using VinaCore.Core.Data;

namespace MiniCSKH.Endpoints;

public sealed record AdvisorSkillProfileDto(
    string Id,
    string AdvisorCode,
    string FullName,
    string Email,
    string TeamName,
    List<string> Skills,
    int MaxCapacity,
    int ActiveLoad,
    int Weight,
    string OnlineStatus,
    double AvgCsat,
    double SlaCompliancePct,
    string LastAssignedUtc,
    int AssignedTodayCount,
    string UpdatedAtUtc);

public sealed record RoutingQueueDto(
    string Id,
    string QueueCode,
    string Name,
    string RequiredSkill,
    string Priority,
    int SlaTargetMinutes,
    string OverflowSupervisor,
    int DispatchedCount,
    int OverflowCount,
    string? LastDispatchedAtUtc,
    string CreatedAtUtc,
    int MatchedAdvisorsCount,
    int AvailableAdvisorsCount,
    int CurrentLoad,
    int TotalCapacity,
    double UtilizationPct,
    bool IsOverloaded);

public sealed record RoutingCandidateScoreDto(
    string AdvisorId,
    string AdvisorCode,
    string FullName,
    string TeamName,
    string OnlineStatus,
    int ActiveLoad,
    int MaxCapacity,
    int Weight,
    double LoadRatioPct,
    double EffectiveScore,
    string LastAssignedUtc,
    bool Eligible,
    bool IsWinner,
    string Reason);

public sealed record RoutingAssignmentDto(
    string Id,
    string AssignmentCode,
    string TicketCode,
    string TicketTitle,
    string CustomerName,
    string Priority,
    string QueueId,
    string QueueName,
    string RequiredSkill,
    string? AssignedAdvisorId,
    string? AssignedAdvisorCode,
    string AssignedAdvisorName,
    bool QueuedForOverflow,
    string? OverflowTarget,
    double EffectiveScore,
    int LatencyMs,
    string DecisionReason,
    List<RoutingCandidateScoreDto> Candidates,
    string CreatedAtUtc);

public sealed record RoutingAuditDto(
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

public sealed record SkillRoutingSummaryDto(
    int OnlineAdvisors,
    int BusyAdvisors,
    int AwayAdvisors,
    int TotalAdvisors,
    double AvgLoadPct,
    int AutoDispatchedToday,
    double AvgDispatchMs,
    int OverloadedQueues,
    int TotalQueues,
    int TotalOverflowCount);

public sealed record UpdateAdvisorStatusRequest(
    string? OnlineStatus,
    int? Weight,
    int? MaxCapacity,
    int? ActiveLoad,
    string? Note);

public sealed record BatchAdvisorStatusRequest(
    List<string> Ids,
    string OnlineStatus,
    string? Note);

public sealed record SimulateDispatchRequest(
    string? TicketCode,
    string? TicketTitle,
    string? CustomerName,
    string? Priority,
    string? RequiredSkillOverride,
    bool StrictCapacity = false);

public sealed record DispatchResultDto(
    bool Ok,
    bool QueuedForOverflow,
    string? OverflowSupervisor,
    RoutingAssignmentDto? Assignment,
    AdvisorSkillProfileDto? ChosenAdvisor,
    List<RoutingCandidateScoreDto> Candidates,
    int LatencyMs,
    RoutingAuditDto? Audit,
    string? Error = null,
    bool NoShowFallback = false,
    string? SkippedNoShowAdvisorName = null);

public sealed record AssignmentPolicyDto(
    string Id,
    string PolicyCode,
    string Name,
    string QueueId,
    string RequiredSkill,
    string Algorithm,
    int NoShowTimeoutMinutes,
    bool AutoReassignOnNoShow,
    int MaxLoadPerAdvisor,
    string OverflowSupervisor,
    bool IsActive,
    int DispatchedCount,
    int NoShowReassignCount,
    string UpdatedAtUtc);

public sealed record AdvisorFairnessDto(
    string AdvisorId,
    string AdvisorCode,
    string FullName,
    string TeamName,
    string OnlineStatus,
    int Weight,
    double ExpectedSharePct,
    int AssignedTodayCount,
    double ActualSharePct,
    double FairnessDeltaPct,
    int ActiveLoad,
    int MaxCapacity,
    int NoShowCount,
    string LastAssignedUtc);

public sealed record UpsertAssignmentPolicyRequest(
    string? PolicyCode,
    string Name,
    string QueueId,
    string? RequiredSkill,
    string? Algorithm,
    int NoShowTimeoutMinutes,
    bool AutoReassignOnNoShow,
    int MaxLoadPerAdvisor,
    string? OverflowSupervisor,
    bool? IsActive);

public sealed record RoundRobinNextRequest(
    string? PolicyId = null,
    string? QueueId = null,
    string? RequiredSkill = null,
    string? TicketCode = null,
    string? TicketTitle = null,
    string? CustomerName = null,
    string? Priority = null,
    bool StrictCapacity = false,
    bool SimulateNoShow = false,
    List<string>? ExcludeAdvisorIds = null);

public sealed class SkillRoutingStore : IAsyncDisposable
{
    public static readonly string[] CanonicalSkills =
    [
        "Kỹ thuật bảo hành",
        "Khiếu nại VIP",
        "Tư vấn bán hàng",
        "Hóa đơn & Công nợ",
        "Triệu hồi OEM"
    ];

    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Online", "Busy", "Away"
    };

    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private readonly VinaDbConnectionPool _pool;
    private readonly bool _isPostgres;
    private readonly SemaphoreSlim _initGate = new(1, 1);
    private readonly SemaphoreSlim _dispatchGate = new(1, 1);
    private bool _initialized;

    public SkillRoutingStore(string connectionString)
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
                    CREATE TABLE IF NOT EXISTS CskhAdvisorSkillProfiles (
                        Id TEXT PRIMARY KEY,
                        AdvisorCode TEXT NOT NULL,
                        FullName TEXT NOT NULL,
                        Email TEXT NOT NULL,
                        TeamName TEXT NOT NULL,
                        SkillsJson TEXT NOT NULL,
                        MaxCapacity INTEGER NOT NULL,
                        ActiveLoad INTEGER NOT NULL,
                        Weight INTEGER NOT NULL,
                        OnlineStatus TEXT NOT NULL,
                        AvgCsat DOUBLE PRECISION NOT NULL,
                        SlaCompliancePct DOUBLE PRECISION NOT NULL,
                        LastAssignedUtc TEXT NOT NULL,
                        AssignedTodayCount INTEGER NOT NULL DEFAULT 0,
                        UpdatedAtUtc TEXT NOT NULL,
                        NoShowCount INTEGER NOT NULL DEFAULT 0
                    );
                    """, ct);

                await EnsureAdvisorColumnsAsync(conn, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhAssignmentPolicies (
                        Id TEXT PRIMARY KEY,
                        PolicyCode TEXT NOT NULL,
                        Name TEXT NOT NULL,
                        QueueId TEXT NOT NULL,
                        RequiredSkill TEXT NOT NULL,
                        Algorithm TEXT NOT NULL,
                        NoShowTimeoutMinutes INTEGER NOT NULL DEFAULT 5,
                        AutoReassignOnNoShow INTEGER NOT NULL DEFAULT 1,
                        MaxLoadPerAdvisor INTEGER NOT NULL DEFAULT 10,
                        OverflowSupervisor TEXT NOT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 1,
                        DispatchedCount INTEGER NOT NULL DEFAULT 0,
                        NoShowReassignCount INTEGER NOT NULL DEFAULT 0,
                        UpdatedAtUtc TEXT NOT NULL
                    );
                    """, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhRoutingQueues (
                        Id TEXT PRIMARY KEY,
                        QueueCode TEXT NOT NULL,
                        Name TEXT NOT NULL,
                        RequiredSkill TEXT NOT NULL,
                        Priority TEXT NOT NULL,
                        SlaTargetMinutes INTEGER NOT NULL,
                        OverflowSupervisor TEXT NOT NULL,
                        DispatchedCount INTEGER NOT NULL DEFAULT 0,
                        OverflowCount INTEGER NOT NULL DEFAULT 0,
                        LastDispatchedAtUtc TEXT NULL,
                        CreatedAtUtc TEXT NOT NULL
                    );
                    """, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhRoutingAssignments (
                        Id TEXT PRIMARY KEY,
                        AssignmentCode TEXT NOT NULL,
                        TicketCode TEXT NOT NULL,
                        TicketTitle TEXT NOT NULL,
                        CustomerName TEXT NOT NULL,
                        Priority TEXT NOT NULL,
                        QueueId TEXT NOT NULL,
                        QueueName TEXT NOT NULL,
                        RequiredSkill TEXT NOT NULL,
                        AssignedAdvisorId TEXT NULL,
                        AssignedAdvisorCode TEXT NULL,
                        AssignedAdvisorName TEXT NOT NULL,
                        QueuedForOverflow INTEGER NOT NULL DEFAULT 0,
                        OverflowTarget TEXT NULL,
                        EffectiveScore DOUBLE PRECISION NOT NULL,
                        LatencyMs INTEGER NOT NULL,
                        DecisionReason TEXT NOT NULL,
                        CandidateBreakdownJson TEXT NOT NULL,
                        CreatedAtUtc TEXT NOT NULL
                    );
                    """, ct);

                await ExecNonQueryAsync(conn, """
                    CREATE TABLE IF NOT EXISTS CskhRoutingAuditLogs (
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

                await SeedAdvisorsIfEmptyAsync(conn, ct);
                await SeedQueuesIfEmptyAsync(conn, ct);
                await SeedPoliciesIfEmptyAsync(conn, ct);
                await SeedAssignmentsAndAuditsIfEmptyAsync(conn, ct);
            }, ct);
            _initialized = true;
        }
        finally
        {
            _initGate.Release();
        }
    }

    private async Task SeedAdvisorsIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhAdvisorSkillProfiles", ct) > 0) return;
        var now = DateTime.UtcNow;
        var advisors = new[]
        {
            new AdvisorSkillProfileDto("adv-01", "TVV-001", "Nguyễn Minh Anh", "minhanh.tvv@cskh.vn", "Tổ Khiếu nại VIP",
                ["Khiếu nại VIP", "Tư vấn bán hàng"], 8, 3, 5, "Online", 4.95, 98.8, now.AddMinutes(-42).ToString("O"), 11, now.AddMinutes(-12).ToString("O")),
            new AdvisorSkillProfileDto("adv-02", "TVV-002", "Trần Quốc Bảo", "quocbao.tvv@cskh.vn", "Tổ Kỹ thuật Bảo hành",
                ["Kỹ thuật bảo hành", "Triệu hồi OEM"], 10, 4, 4, "Online", 4.86, 96.4, now.AddMinutes(-35).ToString("O"), 9, now.AddMinutes(-15).ToString("O")),
            new AdvisorSkillProfileDto("adv-03", "TVV-003", "Lê Thị Hồng Nhung", "hongnhung.tvv@cskh.vn", "Tổ Khiếu nại VIP",
                ["Khiếu nại VIP", "Hóa đơn & Công nợ"], 8, 4, 4, "Online", 4.91, 97.5, now.AddMinutes(-28).ToString("O"), 10, now.AddMinutes(-10).ToString("O")),
            new AdvisorSkillProfileDto("adv-04", "TVV-004", "Phạm Đức Mạnh", "ducmanh.tvv@cskh.vn", "Tổ Kỹ thuật Bảo hành",
                ["Kỹ thuật bảo hành", "Triệu hồi OEM"], 8, 2, 3, "Online", 4.78, 95.2, now.AddMinutes(-55).ToString("O"), 7, now.AddMinutes(-20).ToString("O")),
            new AdvisorSkillProfileDto("adv-05", "TVV-005", "Võ Thành Trung", "thanhtrung.tvv@cskh.vn", "Tổ Chăm sóc Đa kênh",
                ["Tư vấn bán hàng", "Khiếu nại VIP"], 12, 5, 5, "Online", 4.88, 97.1, now.AddMinutes(-19).ToString("O"), 13, now.AddMinutes(-8).ToString("O")),
            new AdvisorSkillProfileDto("adv-06", "TVV-006", "Đặng Thu Thảo", "thuthao.tvv@cskh.vn", "Tổ Hóa đơn & Công nợ",
                ["Hóa đơn & Công nợ", "Tư vấn bán hàng"], 10, 3, 4, "Online", 4.93, 98.2, now.AddMinutes(-48).ToString("O"), 8, now.AddMinutes(-14).ToString("O")),
            new AdvisorSkillProfileDto("adv-07", "TVV-007", "Hoàng Văn Long", "vanlong.tvv@cskh.vn", "Tổ Phản ứng nhanh OEM",
                ["Triệu hồi OEM", "Kỹ thuật bảo hành"], 6, 5, 5, "Online", 4.82, 96.8, now.AddMinutes(-11).ToString("O"), 12, now.AddMinutes(-5).ToString("O")),
            new AdvisorSkillProfileDto("adv-08", "TVV-008", "Bùi Minh Tuấn", "minhtuan.tvv@cskh.vn", "Tổ Chăm sóc Đa kênh",
                ["Tư vấn bán hàng", "Hóa đơn & Công nợ"], 10, 6, 2, "Busy", 4.65, 93.4, now.AddMinutes(-25).ToString("O"), 6, now.AddMinutes(-25).ToString("O")),
            new AdvisorSkillProfileDto("adv-09", "TVV-009", "Đỗ Khánh Linh", "khanhlinh.tvv@cskh.vn", "Tổ Hóa đơn & Công nợ",
                ["Hóa đơn & Công nợ"], 8, 2, 3, "Online", 4.84, 96.1, now.AddMinutes(-63).ToString("O"), 5, now.AddMinutes(-30).ToString("O")),
            new AdvisorSkillProfileDto("adv-10", "TVV-010", "Ngô Gia Huy", "giahuy.tvv@cskh.vn", "Tổ Kỹ thuật Bảo hành",
                ["Kỹ thuật bảo hành", "Triệu hồi OEM"], 6, 6, 1, "Away", 4.71, 94.0, now.AddMinutes(-90).ToString("O"), 4, now.AddMinutes(-45).ToString("O")),
        };

        foreach (var adv in advisors)
        {
            await InsertAdvisorAsync(conn, adv, ct);
        }
    }

    private async Task SeedQueuesIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhRoutingQueues", ct) > 0) return;
        var now = DateTime.UtcNow;
        var queues = new[]
        {
            ("q-vip", "Q-VIP-01", "Hàng đợi VIP Khiếu nại", "Khiếu nại VIP", "URGENT", 15, "Nguyễn Minh Khôi (Trưởng phòng CSKH)", 28, 1, now.AddMinutes(-9).ToString("O"), now.AddDays(-30).ToString("O")),
            ("q-warranty", "Q-BH-02", "Hàng đợi Bảo hành Kỹ thuật", "Kỹ thuật bảo hành", "HIGH", 45, "Trần Đức Thịnh (Tổ trưởng Kỹ thuật)", 34, 0, now.AddMinutes(-14).ToString("O"), now.AddDays(-28).ToString("O")),
            ("q-omni", "Q-OMNI-03", "Hàng đợi Chăm sóc Đa kênh", "Tư vấn bán hàng", "NORMAL", 60, "Lê Thị Thanh Hà (Trưởng ca Đa kênh)", 41, 0, now.AddMinutes(-6).ToString("O"), now.AddDays(-25).ToString("O")),
            ("q-rescue", "Q-OEM-04", "Hàng đợi Cứu hộ 24/7", "Triệu hồi OEM", "URGENT", 20, "Phạm Quốc Dũng (Đội trưởng Phản ứng nhanh)", 19, 2, now.AddMinutes(-11).ToString("O"), now.AddDays(-22).ToString("O")),
            ("q-invoice", "Q-HD-05", "Hàng đợi Hóa đơn & Thuế", "Hóa đơn & Công nợ", "HIGH", 90, "Đỗ Lan Phương (Trưởng nhóm Công nợ)", 22, 0, now.AddMinutes(-24).ToString("O"), now.AddDays(-20).ToString("O")),
            ("q-booking", "Q-DL-06", "Hàng đợi Tư vấn Đặt lịch", "Tư vấn bán hàng", "NORMAL", 120, "Lê Thị Thanh Hà (Trưởng ca Đa kênh)", 31, 0, now.AddMinutes(-17).ToString("O"), now.AddDays(-18).ToString("O")),
        };

        foreach (var q in queues)
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                INSERT INTO CskhRoutingQueues
                (Id, QueueCode, Name, RequiredSkill, Priority, SlaTargetMinutes, OverflowSupervisor, DispatchedCount, OverflowCount, LastDispatchedAtUtc, CreatedAtUtc)
                VALUES (@id, @code, @name, @skill, @prio, @sla, @sup, @disp, @ovf, @last, @created);
                """;
            VinaDbUtil.AddParameter(cmd, "@id", q.Item1);
            VinaDbUtil.AddParameter(cmd, "@code", q.Item2);
            VinaDbUtil.AddParameter(cmd, "@name", q.Item3);
            VinaDbUtil.AddParameter(cmd, "@skill", q.Item4);
            VinaDbUtil.AddParameter(cmd, "@prio", q.Item5);
            VinaDbUtil.AddParameter(cmd, "@sla", q.Item6);
            VinaDbUtil.AddParameter(cmd, "@sup", q.Item7);
            VinaDbUtil.AddParameter(cmd, "@disp", q.Item8);
            VinaDbUtil.AddParameter(cmd, "@ovf", q.Item9);
            VinaDbUtil.AddParameter(cmd, "@last", q.Item10);
            VinaDbUtil.AddParameter(cmd, "@created", q.Item11);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }

    private async Task SeedAssignmentsAndAuditsIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhRoutingAssignments", ct) > 0) return;
        var now = DateTime.UtcNow;

        var seedAssignments = new[]
        {
            new RoutingAssignmentDto(
                "asg-seed-01", "RT-2612-001", "ET26120101", "Khiếu nại chậm bàn giao xe bảo hành khách VIP",
                "Nguyễn Hoàng Minh Anh", "URGENT", "q-vip", "Hàng đợi VIP Khiếu nại", "Khiếu nại VIP",
                "adv-01", "TVV-001", "Nguyễn Minh Anh", false, null, 0.05, 14,
                "Điểm tải trọng số thấp nhất 0.0500 ((2/8)/5) + thời gian rảnh lâu nhất.",
                [
                    new RoutingCandidateScoreDto("adv-01", "TVV-001", "Nguyễn Minh Anh", "Tổ Khiếu nại VIP", "Online", 2, 8, 5, 25.0, 0.05, now.AddMinutes(-60).ToString("O"), true, true, "Được chọn: điểm tải hiệu dụng thấp nhất"),
                    new RoutingCandidateScoreDto("adv-05", "TVV-005", "Võ Thành Trung", "Tổ Chăm sóc Đa kênh", "Online", 5, 12, 5, 41.7, 0.0833, now.AddMinutes(-25).ToString("O"), true, false, "Xếp sau theo điểm tải hiệu dụng"),
                    new RoutingCandidateScoreDto("adv-03", "TVV-003", "Lê Thị Hồng Nhung", "Tổ Khiếu nại VIP", "Online", 4, 8, 4, 50.0, 0.125, now.AddMinutes(-35).ToString("O"), true, false, "Xếp sau theo điểm tải hiệu dụng")
                ],
                now.AddMinutes(-42).ToString("O")),
            new RoutingAssignmentDto(
                "asg-seed-02", "RT-2612-002", "ET26120102", "Yêu cầu kiểm tra chiến dịch triệu hồi cảm biến ABS",
                "Trần Quốc Huy", "URGENT", "q-rescue", "Hàng đợi Cứu hộ 24/7", "Triệu hồi OEM",
                "adv-04", "TVV-004", "Phạm Đức Mạnh", false, null, 0.0417, 11,
                "Điểm tải trọng số thấp nhất 0.0417 ((1/8)/3) trong nhóm kỹ năng Triệu hồi OEM.",
                [
                    new RoutingCandidateScoreDto("adv-04", "TVV-004", "Phạm Đức Mạnh", "Tổ Kỹ thuật Bảo hành", "Online", 1, 8, 3, 12.5, 0.0417, now.AddMinutes(-70).ToString("O"), true, true, "Được chọn: điểm tải hiệu dụng thấp nhất"),
                    new RoutingCandidateScoreDto("adv-02", "TVV-002", "Trần Quốc Bảo", "Tổ Kỹ thuật Bảo hành", "Online", 4, 10, 4, 40.0, 0.1, now.AddMinutes(-45).ToString("O"), true, false, "Xếp sau theo điểm tải hiệu dụng"),
                    new RoutingCandidateScoreDto("adv-10", "TVV-010", "Ngô Gia Huy", "Tổ Kỹ thuật Bảo hành", "Away", 6, 6, 1, 100.0, 1.0, now.AddMinutes(-90).ToString("O"), false, false, "Ngoại tuyến (Away) & đã đầy tải")
                ],
                now.AddMinutes(-31).ToString("O")),
            new RoutingAssignmentDto(
                "asg-seed-03", "RT-2612-003", "ET26120103", "Điều chỉnh hóa đơn VAT dịch vụ bảo dưỡng định kỳ",
                "Công ty TNHH Thiết bị Đại Phát", "HIGH", "q-invoice", "Hàng đợi Hóa đơn & Thuế", "Hóa đơn & Công nợ",
                "adv-06", "TVV-006", "Đặng Thu Thảo", false, null, 0.05, 9,
                "Điểm tải trọng số thấp nhất 0.0500 ((2/10)/4) cho kỹ năng Hóa đơn & Công nợ.",
                [
                    new RoutingCandidateScoreDto("adv-06", "TVV-006", "Đặng Thu Thảo", "Tổ Hóa đơn & Công nợ", "Online", 2, 10, 4, 20.0, 0.05, now.AddMinutes(-55).ToString("O"), true, true, "Được chọn: điểm tải hiệu dụng thấp nhất"),
                    new RoutingCandidateScoreDto("adv-09", "TVV-009", "Đỗ Khánh Linh", "Tổ Hóa đơn & Công nợ", "Online", 2, 8, 3, 25.0, 0.0833, now.AddMinutes(-63).ToString("O"), true, false, "Xếp sau theo điểm tải hiệu dụng"),
                    new RoutingCandidateScoreDto("adv-08", "TVV-008", "Bùi Minh Tuấn", "Tổ Chăm sóc Đa kênh", "Busy", 6, 10, 2, 60.0, 0.3, now.AddMinutes(-25).ToString("O"), false, false, "Trạng thái Bận (Busy)")
                ],
                now.AddMinutes(-24).ToString("O")),
            new RoutingAssignmentDto(
                "asg-seed-04", "RT-2612-004", "ET26120104", "Đặt lịch bảo dưỡng mốc 40.000km chi nhánh Hà Nội",
                "Lê Thị Mỹ Hạnh", "NORMAL", "q-booking", "Hàng đợi Tư vấn Đặt lịch", "Tư vấn bán hàng",
                "adv-05", "TVV-005", "Võ Thành Trung", false, null, 0.0667, 12,
                "Điểm tải trọng số thấp nhất 0.0667 ((4/12)/5) + ưu tiên trọng số 5.",
                [
                    new RoutingCandidateScoreDto("adv-05", "TVV-005", "Võ Thành Trung", "Tổ Chăm sóc Đa kênh", "Online", 4, 12, 5, 33.3, 0.0667, now.AddMinutes(-38).ToString("O"), true, true, "Được chọn: điểm tải hiệu dụng thấp nhất"),
                    new RoutingCandidateScoreDto("adv-01", "TVV-001", "Nguyễn Minh Anh", "Tổ Khiếu nại VIP", "Online", 3, 8, 5, 37.5, 0.075, now.AddMinutes(-42).ToString("O"), true, false, "Xếp sau theo điểm tải hiệu dụng")
                ],
                now.AddMinutes(-17).ToString("O")),
            new RoutingAssignmentDto(
                "asg-seed-05", "RT-2612-005", "ET26120105", "Báo lỗi hệ thống điện khoang động cơ bảo hành",
                "Phạm Hoàng Nam", "HIGH", "q-warranty", "Hàng đợi Bảo hành Kỹ thuật", "Kỹ thuật bảo hành",
                "adv-02", "TVV-002", "Trần Quốc Bảo", false, null, 0.075, 13,
                "Điểm tải trọng số thấp nhất 0.0750 ((3/10)/4) cho kỹ năng Kỹ thuật bảo hành.",
                [
                    new RoutingCandidateScoreDto("adv-02", "TVV-002", "Trần Quốc Bảo", "Tổ Kỹ thuật Bảo hành", "Online", 3, 10, 4, 30.0, 0.075, now.AddMinutes(-50).ToString("O"), true, true, "Được chọn: điểm tải hiệu dụng thấp nhất"),
                    new RoutingCandidateScoreDto("adv-04", "TVV-004", "Phạm Đức Mạnh", "Tổ Kỹ thuật Bảo hành", "Online", 2, 8, 3, 25.0, 0.0833, now.AddMinutes(-55).ToString("O"), true, false, "Xếp sau theo điểm tải hiệu dụng")
                ],
                now.AddMinutes(-14).ToString("O")),
        };

        foreach (var a in seedAssignments)
        {
            await InsertAssignmentAsync(conn, a, ct);
        }

        if (await CountTableAsync(conn, "CskhRoutingAuditLogs", ct) == 0)
        {
            await InsertAuditAsync(
                conn,
                "DISPATCH",
                "adv-01",
                "TVV-001",
                "Phân bổ phiếu tự động theo trọng số (ET26120101)",
                "system@cskh.vn",
                "SkillRoutingEngine",
                "Phân bổ từ Hàng đợi VIP Khiếu nại (điểm tải hiệu dụng 0.0500, trọng số 5).",
                JsonSerializer.Serialize(new { advisorCode = "TVV-001", activeLoad = 2, maxCapacity = 8, weight = 5, onlineStatus = "Online", assignedTodayCount = 10 }, JsonOpts),
                JsonSerializer.Serialize(new { advisorCode = "TVV-001", activeLoad = 3, maxCapacity = 8, weight = 5, onlineStatus = "Online", assignedTodayCount = 11, ticketCode = "ET26120101" }, JsonOpts),
                now.AddMinutes(-42).ToString("O"),
                ct);

            await InsertAuditAsync(
                conn,
                "ADVISOR_UPDATE",
                "adv-08",
                "TVV-008",
                "Chuyển trạng thái tư vấn viên sang Bận",
                "admin@cskh.vn",
                "Trưởng ca CSKH",
                "Tư vấn viên đang xử lý ca gọi ra chiến dịch hậu mãi.",
                JsonSerializer.Serialize(new { advisorCode = "TVV-008", onlineStatus = "Online", weight = 2, maxCapacity = 10 }, JsonOpts),
                JsonSerializer.Serialize(new { advisorCode = "TVV-008", onlineStatus = "Busy", weight = 2, maxCapacity = 10 }, JsonOpts),
                now.AddMinutes(-25).ToString("O"),
                ct);
        }
    }

    public async Task<List<AdvisorSkillProfileDto>> ListAdvisorsAsync(string? q, string? skill, string? status, CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            var list = await ReadAllAdvisorsAsync(conn, ct);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var kw = q.Trim();
                list = list.Where(a =>
                    a.AdvisorCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    a.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    a.Email.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    a.TeamName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    a.Skills.Any(s => s.Contains(kw, StringComparison.OrdinalIgnoreCase))).ToList();
            }
            if (!string.IsNullOrWhiteSpace(skill) && !skill.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                var sk = skill.Trim();
                list = list.Where(a => a.Skills.Any(s => s.Equals(sk, StringComparison.OrdinalIgnoreCase))).ToList();
            }
            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                var st = status.Trim();
                list = list.Where(a => a.OnlineStatus.Equals(st, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return list;
        }, ct);
    }

    public async Task<List<RoutingQueueDto>> ListQueuesAsync(CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            var advisors = await ReadAllAdvisorsAsync(conn, ct);
            return await ReadAllQueuesAsync(conn, advisors, ct);
        }, ct);
    }

    public async Task<SkillRoutingSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            var advisors = await ReadAllAdvisorsAsync(conn, ct);
            var queues = await ReadAllQueuesAsync(conn, advisors, ct);
            var assignments = await ReadAssignmentsAsync(conn, 200, null, false, ct);

            var onlineCount = advisors.Count(a => a.OnlineStatus.Equals("Online", StringComparison.OrdinalIgnoreCase));
            var busyCount = advisors.Count(a => a.OnlineStatus.Equals("Busy", StringComparison.OrdinalIgnoreCase));
            var awayCount = advisors.Count(a => a.OnlineStatus.Equals("Away", StringComparison.OrdinalIgnoreCase));

            var totalCap = advisors.Where(a => a.OnlineStatus.Equals("Online", StringComparison.OrdinalIgnoreCase)).Sum(a => a.MaxCapacity);
            var totalLoad = advisors.Where(a => a.OnlineStatus.Equals("Online", StringComparison.OrdinalIgnoreCase)).Sum(a => a.ActiveLoad);
            var avgLoadPct = totalCap > 0
                ? Math.Round((double)totalLoad * 100.0 / totalCap, 1)
                : (advisors.Sum(a => a.MaxCapacity) > 0
                    ? Math.Round((double)advisors.Sum(a => a.ActiveLoad) * 100.0 / advisors.Sum(a => a.MaxCapacity), 1)
                    : 0.0);

            var todayPrefix = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var todayAssignments = assignments.Where(a => a.CreatedAtUtc.StartsWith(todayPrefix, StringComparison.Ordinal)).ToList();
            var dispatchedToday = Math.Max(todayAssignments.Count, advisors.Sum(a => a.AssignedTodayCount));
            var avgMs = assignments.Count > 0 ? Math.Round(assignments.Average(a => a.LatencyMs), 1) : 0.0;
            var overloadedQueues = queues.Count(q => q.IsOverloaded);
            var totalOverflow = queues.Sum(q => q.OverflowCount);

            return new SkillRoutingSummaryDto(
                OnlineAdvisors: onlineCount,
                BusyAdvisors: busyCount,
                AwayAdvisors: awayCount,
                TotalAdvisors: advisors.Count,
                AvgLoadPct: avgLoadPct,
                AutoDispatchedToday: dispatchedToday,
                AvgDispatchMs: avgMs,
                OverloadedQueues: overloadedQueues,
                TotalQueues: queues.Count,
                TotalOverflowCount: totalOverflow);
        }, ct);
    }

    public async Task<(AdvisorSkillProfileDto? Advisor, RoutingAuditDto? Audit, string? Error)> UpdateAdvisorStatusAsync(
        string id,
        UpdateAdvisorStatusRequest req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync<(AdvisorSkillProfileDto? Advisor, RoutingAuditDto? Audit, string? Error)>(async conn =>
        {
            var existing = await ReadAdvisorByIdAsync(conn, id, ct);
            if (existing is null) return (null, null, "Không tìm thấy hồ sơ tư vấn viên.");

            var nextStatus = string.IsNullOrWhiteSpace(req.OnlineStatus) ? existing.OnlineStatus : NormalizeStatus(req.OnlineStatus);
            if (nextStatus is null)
                return (null, null, "Trạng thái không hợp lệ. Chỉ chấp nhận Online, Busy hoặc Away.");

            var nextWeight = req.Weight ?? existing.Weight;
            if (nextWeight < 1 || nextWeight > 5)
                return (null, null, "Trọng số (Weight) phải nằm trong khoảng từ 1 đến 5.");

            var nextMaxCap = req.MaxCapacity ?? existing.MaxCapacity;
            if (nextMaxCap < 1 || nextMaxCap > 50)
                return (null, null, "Công suất tối đa (MaxCapacity) phải từ 1 đến 50.");

            var nextLoad = req.ActiveLoad ?? existing.ActiveLoad;
            if (nextLoad < 0 || nextLoad > nextMaxCap)
                return (null, null, "Tải hiện tại (ActiveLoad) phải từ 0 đến công suất tối đa.");

            var now = DateTime.UtcNow.ToString("O");
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = """
                    UPDATE CskhAdvisorSkillProfiles
                    SET OnlineStatus = @st, Weight = @w, MaxCapacity = @cap, ActiveLoad = @load, UpdatedAtUtc = @upd
                    WHERE Id = @id;
                    """;
                VinaDbUtil.AddParameter(cmd, "@st", nextStatus);
                VinaDbUtil.AddParameter(cmd, "@w", nextWeight);
                VinaDbUtil.AddParameter(cmd, "@cap", nextMaxCap);
                VinaDbUtil.AddParameter(cmd, "@load", nextLoad);
                VinaDbUtil.AddParameter(cmd, "@upd", now);
                VinaDbUtil.AddParameter(cmd, "@id", id);
                await cmd.ExecuteNonQueryAsync(ct);
            }

            var updated = existing with
            {
                OnlineStatus = nextStatus,
                Weight = nextWeight,
                MaxCapacity = nextMaxCap,
                ActiveLoad = nextLoad,
                UpdatedAtUtc = now
            };

            var beforeJson = JsonSerializer.Serialize(new
            {
                advisorCode = existing.AdvisorCode,
                fullName = existing.FullName,
                onlineStatus = existing.OnlineStatus,
                weight = existing.Weight,
                maxCapacity = existing.MaxCapacity,
                activeLoad = existing.ActiveLoad
            }, JsonOpts);
            var afterJson = JsonSerializer.Serialize(new
            {
                advisorCode = updated.AdvisorCode,
                fullName = updated.FullName,
                onlineStatus = updated.OnlineStatus,
                weight = updated.Weight,
                maxCapacity = updated.MaxCapacity,
                activeLoad = updated.ActiveLoad
            }, JsonOpts);

            var note = string.IsNullOrWhiteSpace(req.Note)
                ? $"Cập nhật tư vấn viên {updated.FullName}: {existing.OnlineStatus} → {updated.OnlineStatus}, Trọng số {existing.Weight} → {updated.Weight}, Tải {existing.ActiveLoad}/{existing.MaxCapacity} → {updated.ActiveLoad}/{updated.MaxCapacity}."
                : req.Note.Trim();

            var audit = await InsertAndReturnAuditAsync(
                conn,
                "ADVISOR_UPDATE",
                updated.Id,
                updated.AdvisorCode,
                "Cập nhật trạng thái & trọng số tư vấn viên",
                actor,
                actorRole,
                note,
                beforeJson,
                afterJson,
                now,
                ct);

            return (updated, audit, null);
        }, ct);
    }

    public async Task<(List<AdvisorSkillProfileDto> Updated, List<RoutingAuditDto> Audits, string? Error)> BatchUpdateStatusAsync(
        BatchAdvisorStatusRequest req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        if (req.Ids is null || req.Ids.Count == 0)
            return ([], [], "Cần chọn ít nhất 1 tư vấn viên.");
        var normalized = NormalizeStatus(req.OnlineStatus);
        if (normalized is null)
            return ([], [], "Trạng thái hàng loạt không hợp lệ. Chỉ chấp nhận Online, Busy hoặc Away.");

        await EnsureInitializedAsync(ct);
        var updatedList = new List<AdvisorSkillProfileDto>();
        var auditList = new List<RoutingAuditDto>();

        await _pool.ExecuteAsync(async conn =>
        {
            var now = DateTime.UtcNow.ToString("O");
            foreach (var id in req.Ids.Distinct())
            {
                var existing = await ReadAdvisorByIdAsync(conn, id, ct);
                if (existing is null) continue;

                await using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE CskhAdvisorSkillProfiles SET OnlineStatus = @st, UpdatedAtUtc = @upd WHERE Id = @id;";
                    VinaDbUtil.AddParameter(cmd, "@st", normalized);
                    VinaDbUtil.AddParameter(cmd, "@upd", now);
                    VinaDbUtil.AddParameter(cmd, "@id", id);
                    await cmd.ExecuteNonQueryAsync(ct);
                }

                var updated = existing with { OnlineStatus = normalized, UpdatedAtUtc = now };
                updatedList.Add(updated);

                var beforeJson = JsonSerializer.Serialize(new
                {
                    advisorCode = existing.AdvisorCode,
                    fullName = existing.FullName,
                    onlineStatus = existing.OnlineStatus,
                    activeLoad = existing.ActiveLoad,
                    maxCapacity = existing.MaxCapacity
                }, JsonOpts);
                var afterJson = JsonSerializer.Serialize(new
                {
                    advisorCode = updated.AdvisorCode,
                    fullName = updated.FullName,
                    onlineStatus = updated.OnlineStatus,
                    activeLoad = updated.ActiveLoad,
                    maxCapacity = updated.MaxCapacity
                }, JsonOpts);

                var note = string.IsNullOrWhiteSpace(req.Note)
                    ? $"Cập nhật hàng loạt trạng thái {existing.OnlineStatus} → {normalized}."
                    : req.Note.Trim();

                var audit = await InsertAndReturnAuditAsync(
                    conn,
                    "BATCH_STATUS",
                    updated.Id,
                    updated.AdvisorCode,
                    $"Chuyển trạng thái hàng loạt ({normalized})",
                    actor,
                    actorRole,
                    note,
                    beforeJson,
                    afterJson,
                    now,
                    ct);
                auditList.Add(audit);
            }
        }, ct);

        return (updatedList, auditList, null);
    }

    public async Task<(DispatchResultDto Result, int HttpStatus)> SimulateDispatchAsync(
        string queueId,
        SimulateDispatchRequest? req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        var sw = Stopwatch.StartNew();
        await _dispatchGate.WaitAsync(ct);
        try
        {
            return await _pool.ExecuteAsync(async conn =>
            {
                var advisors = await ReadAllAdvisorsAsync(conn, ct);
                var queues = await ReadAllQueuesAsync(conn, advisors, ct);
                var queue = queues.FirstOrDefault(q =>
                    q.Id.Equals(queueId, StringComparison.OrdinalIgnoreCase) ||
                    q.QueueCode.Equals(queueId, StringComparison.OrdinalIgnoreCase));

                if (queue is null)
                {
                    return (new DispatchResultDto(false, false, null, null, null, [], 0, null, "Không tìm thấy hàng đợi phân bổ."), 404);
                }

                var requiredSkill = !string.IsNullOrWhiteSpace(req?.RequiredSkillOverride)
                    ? req!.RequiredSkillOverride!.Trim()
                    : queue.RequiredSkill;

                var matched = advisors
                    .Where(a => a.Skills.Any(s => s.Equals(requiredSkill, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                // Weighted Skill-Based Round-Robin scoring:
                // EffectiveScore = (ActiveLoad / MaxCapacity) / Weight
                // Tie-breaker: LastAssignedUtc ASC (longest idle wins), then Weight DESC, then AdvisorCode ASC.
                var scored = matched.Select(a =>
                {
                    var isOnline = a.OnlineStatus.Equals("Online", StringComparison.OrdinalIgnoreCase);
                    var hasCapacity = a.ActiveLoad < a.MaxCapacity;
                    var eligible = isOnline && hasCapacity;
                    var loadRatio = a.MaxCapacity > 0 ? (double)a.ActiveLoad / a.MaxCapacity : 1.0;
                    var effectiveScore = Math.Round(loadRatio / Math.Max(1, a.Weight), 4);
                    var reason = !isOnline
                        ? $"Bỏ qua: trạng thái {a.OnlineStatus}"
                        : (!hasCapacity
                            ? $"Bỏ qua: đã đạt trần tải ({a.ActiveLoad}/{a.MaxCapacity})"
                            : $"Hợp lệ · Điểm tải hiệu dụng {effectiveScore:F4}");

                    return new
                    {
                        Advisor = a,
                        Eligible = eligible,
                        LoadRatioPct = Math.Round(loadRatio * 100.0, 1),
                        EffectiveScore = effectiveScore,
                        Reason = reason
                    };
                })
                .OrderByDescending(x => x.Eligible)
                .ThenBy(x => x.EffectiveScore)
                .ThenBy(x => x.Advisor.LastAssignedUtc, StringComparer.Ordinal)
                .ThenByDescending(x => x.Advisor.Weight)
                .ThenBy(x => x.Advisor.AdvisorCode, StringComparer.Ordinal)
                .ToList();

                var winnerItem = scored.FirstOrDefault(x => x.Eligible);
                var now = DateTime.UtcNow.ToString("O");
                var ticketCode = string.IsNullOrWhiteSpace(req?.TicketCode)
                    ? $"ET-{DateTime.UtcNow:yyMMdd}-{Random.Shared.Next(1000, 9999)}"
                    : req!.TicketCode!.Trim().ToUpperInvariant();
                var ticketTitle = string.IsNullOrWhiteSpace(req?.TicketTitle)
                    ? $"Yêu cầu mới thuộc {queue.Name}"
                    : req!.TicketTitle!.Trim();
                var customerName = string.IsNullOrWhiteSpace(req?.CustomerName)
                    ? "Khách hàng CSKH 360°"
                    : req!.CustomerName!.Trim();
                var priority = string.IsNullOrWhiteSpace(req?.Priority)
                    ? queue.Priority
                    : req!.Priority!.Trim().ToUpperInvariant();

                var candidates = scored.Select(x => new RoutingCandidateScoreDto(
                    AdvisorId: x.Advisor.Id,
                    AdvisorCode: x.Advisor.AdvisorCode,
                    FullName: x.Advisor.FullName,
                    TeamName: x.Advisor.TeamName,
                    OnlineStatus: x.Advisor.OnlineStatus,
                    ActiveLoad: x.Advisor.ActiveLoad,
                    MaxCapacity: x.Advisor.MaxCapacity,
                    Weight: x.Advisor.Weight,
                    LoadRatioPct: x.LoadRatioPct,
                    EffectiveScore: x.EffectiveScore,
                    LastAssignedUtc: x.Advisor.LastAssignedUtc,
                    Eligible: x.Eligible,
                    IsWinner: winnerItem is not null && x.Advisor.Id == winnerItem.Advisor.Id,
                    Reason: winnerItem is not null && x.Advisor.Id == winnerItem.Advisor.Id
                        ? $"Được chọn: điểm hiệu dụng thấp nhất {x.EffectiveScore:F4} ((tải {x.Advisor.ActiveLoad}/{x.Advisor.MaxCapacity}) / trọng số {x.Advisor.Weight})"
                        : x.Reason
                )).ToList();

                sw.Stop();
                var latencyMs = Math.Max(1, (int)Math.Round(sw.Elapsed.TotalMilliseconds));

                // Capacity overflow branch
                if (winnerItem is null)
                {
                    if (req?.StrictCapacity == true)
                    {
                        return (new DispatchResultDto(
                            Ok: false,
                            QueuedForOverflow: true,
                            OverflowSupervisor: queue.OverflowSupervisor,
                            Assignment: null,
                            ChosenAdvisor: null,
                            Candidates: candidates,
                            LatencyMs: latencyMs,
                            Audit: null,
                            Error: $"Tất cả tư vấn viên có kỹ năng '{requiredSkill}' đều đã đầy tải hoặc ngoại tuyến (strictCapacity=true)."), 409);
                    }

                    var assignmentId = "asg-" + Guid.NewGuid().ToString("N")[..10];
                    var assignmentCode = $"RT-OVF-{Random.Shared.Next(1000, 9999)}";
                    var overflowReason = matched.Count == 0
                        ? $"Không có tư vấn viên sở hữu kỹ năng '{requiredSkill}' — chuyển sang Giám sát tràn tải {queue.OverflowSupervisor}."
                        : $"Tất cả {matched.Count} tư vấn viên kỹ năng '{requiredSkill}' đã đầy tải hoặc Busy/Away — chuyển tuyến tràn tải tới {queue.OverflowSupervisor}.";

                    var ovfAssignment = new RoutingAssignmentDto(
                        Id: assignmentId,
                        AssignmentCode: assignmentCode,
                        TicketCode: ticketCode,
                        TicketTitle: ticketTitle,
                        CustomerName: customerName,
                        Priority: priority,
                        QueueId: queue.Id,
                        QueueName: queue.Name,
                        RequiredSkill: requiredSkill,
                        AssignedAdvisorId: null,
                        AssignedAdvisorCode: null,
                        AssignedAdvisorName: queue.OverflowSupervisor,
                        QueuedForOverflow: true,
                        OverflowTarget: queue.OverflowSupervisor,
                        EffectiveScore: 1.0,
                        LatencyMs: latencyMs,
                        DecisionReason: overflowReason,
                        Candidates: candidates,
                        CreatedAtUtc: now);

                    await InsertAssignmentAsync(conn, ovfAssignment, ct);

                    await using (var qCmd = conn.CreateCommand())
                    {
                        qCmd.CommandText = "UPDATE CskhRoutingQueues SET OverflowCount = OverflowCount + 1, LastDispatchedAtUtc = @now WHERE Id = @qid;";
                        VinaDbUtil.AddParameter(qCmd, "@now", now);
                        VinaDbUtil.AddParameter(qCmd, "@qid", queue.Id);
                        await qCmd.ExecuteNonQueryAsync(ct);
                    }

                    var ovfAudit = await InsertAndReturnAuditAsync(
                        conn,
                        "OVERFLOW",
                        queue.Id,
                        queue.QueueCode,
                        $"Chuyển tuyến tràn tải ({ticketCode})",
                        actor,
                        actorRole,
                        overflowReason,
                        JsonSerializer.Serialize(new { queueCode = queue.QueueCode, overflowCount = queue.OverflowCount, availableAdvisors = 0 }, JsonOpts),
                        JsonSerializer.Serialize(new { queueCode = queue.QueueCode, overflowCount = queue.OverflowCount + 1, queuedForOverflow = true, overflowSupervisor = queue.OverflowSupervisor, ticketCode }, JsonOpts),
                        now,
                        ct);

                    return (new DispatchResultDto(
                        Ok: true,
                        QueuedForOverflow: true,
                        OverflowSupervisor: queue.OverflowSupervisor,
                        Assignment: ovfAssignment,
                        ChosenAdvisor: null,
                        Candidates: candidates,
                        LatencyMs: latencyMs,
                        Audit: ovfAudit), 200);
                }

                // Standard weighted round-robin assignment
                var wAdv = winnerItem.Advisor;
                var updatedAdv = wAdv with
                {
                    ActiveLoad = wAdv.ActiveLoad + 1,
                    AssignedTodayCount = wAdv.AssignedTodayCount + 1,
                    LastAssignedUtc = now,
                    UpdatedAtUtc = now
                };

                await using (var advCmd = conn.CreateCommand())
                {
                    advCmd.CommandText = """
                        UPDATE CskhAdvisorSkillProfiles
                        SET ActiveLoad = @load, AssignedTodayCount = @cnt, LastAssignedUtc = @last, UpdatedAtUtc = @upd
                        WHERE Id = @id;
                        """;
                    VinaDbUtil.AddParameter(advCmd, "@load", updatedAdv.ActiveLoad);
                    VinaDbUtil.AddParameter(advCmd, "@cnt", updatedAdv.AssignedTodayCount);
                    VinaDbUtil.AddParameter(advCmd, "@last", updatedAdv.LastAssignedUtc);
                    VinaDbUtil.AddParameter(advCmd, "@upd", updatedAdv.UpdatedAtUtc);
                    VinaDbUtil.AddParameter(advCmd, "@id", updatedAdv.Id);
                    await advCmd.ExecuteNonQueryAsync(ct);
                }

                await using (var qCmd = conn.CreateCommand())
                {
                    qCmd.CommandText = "UPDATE CskhRoutingQueues SET DispatchedCount = DispatchedCount + 1, LastDispatchedAtUtc = @now WHERE Id = @qid;";
                    VinaDbUtil.AddParameter(qCmd, "@now", now);
                    VinaDbUtil.AddParameter(qCmd, "@qid", queue.Id);
                    await qCmd.ExecuteNonQueryAsync(ct);
                }

                var asgId = "asg-" + Guid.NewGuid().ToString("N")[..10];
                var asgCode = $"RT-{DateTime.UtcNow:yyMM}-{Random.Shared.Next(1000, 9999)}";
                var reason = $"Chọn {wAdv.FullName} ({wAdv.AdvisorCode}) — điểm tải hiệu dụng {winnerItem.EffectiveScore:F4} = ({wAdv.ActiveLoad}/{wAdv.MaxCapacity}) / trọng số {wAdv.Weight}; hòa phá bằng Round-Robin LastAssignedUtc.";

                var assignment = new RoutingAssignmentDto(
                    Id: asgId,
                    AssignmentCode: asgCode,
                    TicketCode: ticketCode,
                    TicketTitle: ticketTitle,
                    CustomerName: customerName,
                    Priority: priority,
                    QueueId: queue.Id,
                    QueueName: queue.Name,
                    RequiredSkill: requiredSkill,
                    AssignedAdvisorId: updatedAdv.Id,
                    AssignedAdvisorCode: updatedAdv.AdvisorCode,
                    AssignedAdvisorName: updatedAdv.FullName,
                    QueuedForOverflow: false,
                    OverflowTarget: null,
                    EffectiveScore: winnerItem.EffectiveScore,
                    LatencyMs: latencyMs,
                    DecisionReason: reason,
                    Candidates: candidates,
                    CreatedAtUtc: now);

                await InsertAssignmentAsync(conn, assignment, ct);

                var audit = await InsertAndReturnAuditAsync(
                    conn,
                    "DISPATCH",
                    updatedAdv.Id,
                    updatedAdv.AdvisorCode,
                    $"Phân bổ phiếu {ticketCode} → {updatedAdv.FullName}",
                    actor,
                    actorRole,
                    reason,
                    JsonSerializer.Serialize(new
                    {
                        advisorCode = wAdv.AdvisorCode,
                        fullName = wAdv.FullName,
                        activeLoad = wAdv.ActiveLoad,
                        maxCapacity = wAdv.MaxCapacity,
                        weight = wAdv.Weight,
                        lastAssignedUtc = wAdv.LastAssignedUtc,
                        assignedTodayCount = wAdv.AssignedTodayCount
                    }, JsonOpts),
                    JsonSerializer.Serialize(new
                    {
                        advisorCode = updatedAdv.AdvisorCode,
                        fullName = updatedAdv.FullName,
                        activeLoad = updatedAdv.ActiveLoad,
                        maxCapacity = updatedAdv.MaxCapacity,
                        weight = updatedAdv.Weight,
                        lastAssignedUtc = updatedAdv.LastAssignedUtc,
                        assignedTodayCount = updatedAdv.AssignedTodayCount,
                        ticketCode,
                        queueName = queue.Name,
                        effectiveScore = winnerItem.EffectiveScore
                    }, JsonOpts),
                    now,
                    ct);

                return (new DispatchResultDto(
                    Ok: true,
                    QueuedForOverflow: false,
                    OverflowSupervisor: null,
                    Assignment: assignment,
                    ChosenAdvisor: updatedAdv,
                    Candidates: candidates,
                    LatencyMs: latencyMs,
                    Audit: audit), 200);
            }, ct);
        }
        finally
        {
            _dispatchGate.Release();
        }
    }

    public async Task<(List<RoutingAssignmentDto> Items, List<RoutingAuditDto> Audits)> ListAssignmentsAndAuditsAsync(
        int limit = 50,
        string? queueId = null,
        bool overflowOnly = false,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            var items = await ReadAssignmentsAsync(conn, limit, queueId, overflowOnly, ct);
            var audits = await ReadAuditsAsync(conn, limit, ct);
            return (items, audits);
        }, ct);
    }

    public async Task<(List<AssignmentPolicyDto> Policies, List<AdvisorFairnessDto> Fairness)> ListPoliciesAndFairnessAsync(
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync(async conn =>
        {
            var policies = await ReadAllPoliciesAsync(conn, ct);
            var advisors = await ReadAllAdvisorsAsync(conn, ct);
            var noShowMap = await ReadAdvisorNoShowMapAsync(conn, ct);
            var totalWeight = Math.Max(1, advisors.Sum(a => Math.Max(1, a.Weight)));
            var totalAssigned = Math.Max(1, advisors.Sum(a => a.AssignedTodayCount));

            var fairness = advisors.Select(a =>
            {
                var expPct = Math.Round(a.Weight * 100.0 / totalWeight, 1);
                var actPct = Math.Round(a.AssignedTodayCount * 100.0 / totalAssigned, 1);
                var delta = Math.Round(actPct - expPct, 1);
                return new AdvisorFairnessDto(
                    AdvisorId: a.Id,
                    AdvisorCode: a.AdvisorCode,
                    FullName: a.FullName,
                    TeamName: a.TeamName,
                    OnlineStatus: a.OnlineStatus,
                    Weight: a.Weight,
                    ExpectedSharePct: expPct,
                    AssignedTodayCount: a.AssignedTodayCount,
                    ActualSharePct: actPct,
                    FairnessDeltaPct: delta,
                    ActiveLoad: a.ActiveLoad,
                    MaxCapacity: a.MaxCapacity,
                    NoShowCount: noShowMap.GetValueOrDefault(a.Id, 0),
                    LastAssignedUtc: a.LastAssignedUtc);
            }).ToList();

            return (policies, fairness);
        }, ct);
    }

    public async Task<(AssignmentPolicyDto? Policy, RoutingAuditDto? Audit, string? Error)> UpsertPolicyAsync(
        string? id,
        UpsertAssignmentPolicyRequest req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return (null, null, "Tên chính sách phân bổ không được để trống.");
        if (req.NoShowTimeoutMinutes < 1 || req.NoShowTimeoutMinutes > 240)
            return (null, null, "Thời gian chờ No-Show phải từ 1 đến 240 phút.");
        if (req.MaxLoadPerAdvisor < 1 || req.MaxLoadPerAdvisor > 50)
            return (null, null, "Giới hạn tải tối đa mỗi TVV phải từ 1 đến 50.");

        await EnsureInitializedAsync(ct);
        var algo = string.IsNullOrWhiteSpace(req.Algorithm) ? "WEIGHTED_ROUND_ROBIN" : req.Algorithm.Trim().ToUpperInvariant();
        if (algo is not ("WEIGHTED_ROUND_ROBIN" or "LEAST_LOADED" or "STRICT_ROUND_ROBIN"))
            algo = "WEIGHTED_ROUND_ROBIN";

        return await _pool.ExecuteAsync<(AssignmentPolicyDto? Policy, RoutingAuditDto? Audit, string? Error)>(async conn =>
        {
            var now = DateTime.UtcNow.ToString("O");
            var queues = await ReadAllQueuesAsync(conn, await ReadAllAdvisorsAsync(conn, ct), ct);
            var matchedQueue = queues.FirstOrDefault(q => q.Id.Equals(req.QueueId, StringComparison.OrdinalIgnoreCase)) ?? queues.FirstOrDefault();
            var qId = matchedQueue?.Id ?? (string.IsNullOrWhiteSpace(req.QueueId) ? "q-vip" : req.QueueId.Trim());
            var skill = !string.IsNullOrWhiteSpace(req.RequiredSkill) ? req.RequiredSkill.Trim() : (matchedQueue?.RequiredSkill ?? CanonicalSkills[0]);
            var sup = !string.IsNullOrWhiteSpace(req.OverflowSupervisor) ? req.OverflowSupervisor.Trim() : (matchedQueue?.OverflowSupervisor ?? "Trưởng phòng CSKH");

            if (!string.IsNullOrWhiteSpace(id))
            {
                var existing = await ReadPolicyByIdAsync(conn, id, ct);
                if (existing is null) return (null, null, "Không tìm thấy chính sách phân bổ.");

                var nextCode = string.IsNullOrWhiteSpace(req.PolicyCode) ? existing.PolicyCode : req.PolicyCode.Trim().ToUpperInvariant();
                var nextActive = req.IsActive ?? existing.IsActive;

                await using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        UPDATE CskhAssignmentPolicies
                        SET PolicyCode = @code, Name = @name, QueueId = @qid, RequiredSkill = @skill, Algorithm = @algo,
                            NoShowTimeoutMinutes = @noshow, AutoReassignOnNoShow = @auto, MaxLoadPerAdvisor = @maxload,
                            OverflowSupervisor = @sup, IsActive = @act, UpdatedAtUtc = @upd
                        WHERE Id = @id;
                        """;
                    VinaDbUtil.AddParameter(cmd, "@code", nextCode);
                    VinaDbUtil.AddParameter(cmd, "@name", req.Name.Trim());
                    VinaDbUtil.AddParameter(cmd, "@qid", qId);
                    VinaDbUtil.AddParameter(cmd, "@skill", skill);
                    VinaDbUtil.AddParameter(cmd, "@algo", algo);
                    VinaDbUtil.AddParameter(cmd, "@noshow", req.NoShowTimeoutMinutes);
                    VinaDbUtil.AddParameter(cmd, "@auto", req.AutoReassignOnNoShow ? 1 : 0);
                    VinaDbUtil.AddParameter(cmd, "@maxload", req.MaxLoadPerAdvisor);
                    VinaDbUtil.AddParameter(cmd, "@sup", sup);
                    VinaDbUtil.AddParameter(cmd, "@act", nextActive ? 1 : 0);
                    VinaDbUtil.AddParameter(cmd, "@upd", now);
                    VinaDbUtil.AddParameter(cmd, "@id", existing.Id);
                    await cmd.ExecuteNonQueryAsync(ct);
                }

                var updated = existing with
                {
                    PolicyCode = nextCode,
                    Name = req.Name.Trim(),
                    QueueId = qId,
                    RequiredSkill = skill,
                    Algorithm = algo,
                    NoShowTimeoutMinutes = req.NoShowTimeoutMinutes,
                    AutoReassignOnNoShow = req.AutoReassignOnNoShow,
                    MaxLoadPerAdvisor = req.MaxLoadPerAdvisor,
                    OverflowSupervisor = sup,
                    IsActive = nextActive,
                    UpdatedAtUtc = now
                };
                var audit = await InsertAndReturnAuditAsync(
                    conn,
                    "POLICY_UPDATE",
                    updated.Id,
                    updated.PolicyCode,
                    $"Cập nhật chính sách Round-Robin ({updated.PolicyCode})",
                    actor,
                    actorRole,
                    $"Cập nhật thuật toán {updated.Algorithm}, ngưỡng No-Show {updated.NoShowTimeoutMinutes}p.",
                    JsonSerializer.Serialize(new { existing.Algorithm, existing.NoShowTimeoutMinutes, existing.AutoReassignOnNoShow, existing.MaxLoadPerAdvisor }, JsonOpts),
                    JsonSerializer.Serialize(new { updated.Algorithm, updated.NoShowTimeoutMinutes, updated.AutoReassignOnNoShow, updated.MaxLoadPerAdvisor }, JsonOpts),
                    now,
                    ct);
                return (updated, audit, null);
            }

            var newId = "pol-" + Guid.NewGuid().ToString("N")[..8];
            var code = string.IsNullOrWhiteSpace(req.PolicyCode) ? $"POL-RR-{Random.Shared.Next(100, 999)}" : req.PolicyCode.Trim().ToUpperInvariant();
            var created = new AssignmentPolicyDto(
                Id: newId,
                PolicyCode: code,
                Name: req.Name.Trim(),
                QueueId: qId,
                RequiredSkill: skill,
                Algorithm: algo,
                NoShowTimeoutMinutes: req.NoShowTimeoutMinutes,
                AutoReassignOnNoShow: req.AutoReassignOnNoShow,
                MaxLoadPerAdvisor: req.MaxLoadPerAdvisor,
                OverflowSupervisor: sup,
                IsActive: req.IsActive ?? true,
                DispatchedCount: 0,
                NoShowReassignCount: 0,
                UpdatedAtUtc: now);
            await InsertPolicyAsync(conn, created, ct);
            var createAudit = await InsertAndReturnAuditAsync(
                conn,
                "POLICY_CREATE",
                created.Id,
                created.PolicyCode,
                $"Tạo chính sách Round-Robin ({created.PolicyCode})",
                actor,
                actorRole,
                $"Tạo chính sách {created.Name} ({created.Algorithm}, No-Show {created.NoShowTimeoutMinutes}p).",
                "{}",
                JsonSerializer.Serialize(created, JsonOpts),
                now,
                ct);
            return (created, createAudit, null);
        }, ct);
    }

    public async Task<(AssignmentPolicyDto? Policy, string? Error)> TogglePolicyAsync(
        string id,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        return await _pool.ExecuteAsync<(AssignmentPolicyDto? Policy, string? Error)>(async conn =>
        {
            var existing = await ReadPolicyByIdAsync(conn, id, ct);
            if (existing is null) return (null, "Không tìm thấy chính sách phân bổ.");
            var next = !existing.IsActive;
            var now = DateTime.UtcNow.ToString("O");
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE CskhAssignmentPolicies SET IsActive = @act, UpdatedAtUtc = @upd WHERE Id = @id;";
            VinaDbUtil.AddParameter(cmd, "@act", next ? 1 : 0);
            VinaDbUtil.AddParameter(cmd, "@upd", now);
            VinaDbUtil.AddParameter(cmd, "@id", existing.Id);
            await cmd.ExecuteNonQueryAsync(ct);
            return (existing with { IsActive = next, UpdatedAtUtc = now }, null);
        }, ct);
    }

    public async Task<(DispatchResultDto Result, int HttpStatus)> RoundRobinNextAsync(
        RoundRobinNextRequest req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        await EnsureInitializedAsync(ct);
        var sw = Stopwatch.StartNew();
        await _dispatchGate.WaitAsync(ct);
        try
        {
            return await _pool.ExecuteAsync(async conn =>
            {
                var policies = await ReadAllPoliciesAsync(conn, ct);
                var policy = !string.IsNullOrWhiteSpace(req.PolicyId)
                    ? policies.FirstOrDefault(p => p.Id.Equals(req.PolicyId, StringComparison.OrdinalIgnoreCase) || p.PolicyCode.Equals(req.PolicyId, StringComparison.OrdinalIgnoreCase))
                    : (!string.IsNullOrWhiteSpace(req.QueueId)
                        ? policies.FirstOrDefault(p => p.QueueId.Equals(req.QueueId, StringComparison.OrdinalIgnoreCase) && p.IsActive)
                        : policies.FirstOrDefault(p => p.IsActive));

                var advisors = await ReadAllAdvisorsAsync(conn, ct);
                var queues = await ReadAllQueuesAsync(conn, advisors, ct);
                var targetQueueId = !string.IsNullOrWhiteSpace(req.QueueId)
                    ? req.QueueId.Trim()
                    : policy?.QueueId ?? queues.FirstOrDefault()?.Id ?? "q-vip";
                var queue = queues.FirstOrDefault(q =>
                    q.Id.Equals(targetQueueId, StringComparison.OrdinalIgnoreCase) ||
                    q.QueueCode.Equals(targetQueueId, StringComparison.OrdinalIgnoreCase));
                if (queue is null)
                    return (new DispatchResultDto(false, false, null, null, null, [], 0, null, "Không tìm thấy hàng đợi phân bổ."), 404);

                var requiredSkill = !string.IsNullOrWhiteSpace(req.RequiredSkill)
                    ? req.RequiredSkill.Trim()
                    : policy?.RequiredSkill ?? queue.RequiredSkill;
                var excluded = new HashSet<string>(req.ExcludeAdvisorIds ?? [], StringComparer.OrdinalIgnoreCase);
                var maxCapOverride = policy?.MaxLoadPerAdvisor ?? 50;
                var algorithm = policy?.Algorithm ?? "WEIGHTED_ROUND_ROBIN";

                List<RoutingCandidateScoreDto> BuildScored(out AdvisorSkillProfileDto? topWinner, out double topScore)
                {
                    var matched = advisors
                        .Where(a => a.Skills.Any(s => s.Equals(requiredSkill, StringComparison.OrdinalIgnoreCase)))
                        .ToList();

                    var ordered = matched.Select(a =>
                    {
                        var isExcluded = excluded.Contains(a.Id) || excluded.Contains(a.AdvisorCode);
                        var isOnline = a.OnlineStatus.Equals("Online", StringComparison.OrdinalIgnoreCase);
                        var effCap = Math.Min(a.MaxCapacity, maxCapOverride);
                        var hasCapacity = a.ActiveLoad < effCap;
                        var eligible = !isExcluded && isOnline && hasCapacity;
                        var loadRatio = effCap > 0 ? (double)a.ActiveLoad / effCap : 1.0;
                        var effScore = algorithm switch
                        {
                            "LEAST_LOADED" => Math.Round(loadRatio, 4),
                            "STRICT_ROUND_ROBIN" => Math.Round(a.AssignedTodayCount / 100.0, 4),
                            _ => Math.Round(loadRatio / Math.Max(1, a.Weight), 4)
                        };
                        var reason = isExcluded
                            ? $"Bỏ qua: No-Show quá {policy?.NoShowTimeoutMinutes ?? 5}p"
                            : !isOnline
                                ? $"Bỏ qua: trạng thái {a.OnlineStatus}"
                                : !hasCapacity
                                    ? $"Bỏ qua: đã đạt trần tải ({a.ActiveLoad}/{effCap})"
                                    : $"Hợp lệ · Điểm {effScore:F4}";
                        return new { Advisor = a, Eligible = eligible, LoadRatioPct = Math.Round(loadRatio * 100.0, 1), EffectiveScore = effScore, Reason = reason };
                    })
                    .OrderByDescending(x => x.Eligible)
                    .ThenBy(x => x.EffectiveScore)
                    .ThenBy(x => x.Advisor.LastAssignedUtc, StringComparer.Ordinal)
                    .ThenByDescending(x => x.Advisor.Weight)
                    .ThenBy(x => x.Advisor.AdvisorCode, StringComparer.Ordinal)
                    .ToList();

                    var w = ordered.FirstOrDefault(x => x.Eligible);
                    topWinner = w?.Advisor;
                    topScore = w?.EffectiveScore ?? 1.0;
                    return ordered.Select(x => new RoutingCandidateScoreDto(
                        x.Advisor.Id, x.Advisor.AdvisorCode, x.Advisor.FullName, x.Advisor.TeamName, x.Advisor.OnlineStatus,
                        x.Advisor.ActiveLoad, x.Advisor.MaxCapacity, x.Advisor.Weight, x.LoadRatioPct, x.EffectiveScore,
                        x.Advisor.LastAssignedUtc, x.Eligible,
                        w is not null && x.Advisor.Id == w.Advisor.Id,
                        w is not null && x.Advisor.Id == w.Advisor.Id
                            ? $"Được chọn ({algorithm}): điểm {x.EffectiveScore:F4}"
                            : x.Reason)).ToList();
                }

                var candidates = BuildScored(out var winner, out var winnerScore);
                var noShowFallback = false;
                string? skippedNoShowName = null;

                if (req.SimulateNoShow && winner is not null && (policy?.AutoReassignOnNoShow ?? true))
                {
                    noShowFallback = true;
                    skippedNoShowName = winner.FullName;
                    excluded.Add(winner.Id);

                    await using (var nsCmd = conn.CreateCommand())
                    {
                        nsCmd.CommandText = "UPDATE CskhAdvisorSkillProfiles SET NoShowCount = NoShowCount + 1 WHERE Id = @id;";
                        VinaDbUtil.AddParameter(nsCmd, "@id", winner.Id);
                        await nsCmd.ExecuteNonQueryAsync(ct);
                    }
                    if (policy is not null)
                    {
                        await using var pNsCmd = conn.CreateCommand();
                        pNsCmd.CommandText = "UPDATE CskhAssignmentPolicies SET NoShowReassignCount = NoShowReassignCount + 1 WHERE Id = @pid;";
                        VinaDbUtil.AddParameter(pNsCmd, "@pid", policy.Id);
                        await pNsCmd.ExecuteNonQueryAsync(ct);
                    }
                    candidates = BuildScored(out winner, out winnerScore);
                }

                sw.Stop();
                var latencyMs = Math.Max(1, (int)Math.Round(sw.Elapsed.TotalMilliseconds));
                var now = DateTime.UtcNow.ToString("O");
                var ticketCode = string.IsNullOrWhiteSpace(req.TicketCode)
                    ? $"ET-RR-{Random.Shared.Next(1000, 9999)}"
                    : req.TicketCode.Trim().ToUpperInvariant();
                var ticketTitle = string.IsNullOrWhiteSpace(req.TicketTitle)
                    ? $"Phân bổ tự động {queue.Name}"
                    : req.TicketTitle.Trim();
                var customerName = string.IsNullOrWhiteSpace(req.CustomerName)
                    ? "Khách hàng CSKH 360°"
                    : req.CustomerName.Trim();
                var priority = string.IsNullOrWhiteSpace(req.Priority) ? queue.Priority : req.Priority.Trim().ToUpperInvariant();
                var overflowSup = policy?.OverflowSupervisor ?? queue.OverflowSupervisor;

                if (winner is null)
                {
                    if (req.StrictCapacity)
                    {
                        return (new DispatchResultDto(false, true, overflowSup, null, null, candidates, latencyMs, null,
                            $"Hết TVV sẵn sàng kỹ năng '{requiredSkill}' (strictCapacity=true).", noShowFallback, skippedNoShowName), 409);
                    }

                    var ovfAsg = new RoutingAssignmentDto(
                        "asg-" + Guid.NewGuid().ToString("N")[..10],
                        $"RT-OVF-{Random.Shared.Next(1000, 9999)}",
                        ticketCode, ticketTitle, customerName, priority,
                        queue.Id, queue.Name, requiredSkill, null, null, overflowSup, true, overflowSup,
                        1.0, latencyMs,
                        noShowFallback
                            ? $"No-Show từ {skippedNoShowName} sau {policy?.NoShowTimeoutMinutes ?? 5}p & hết TVV dự phòng -> chuyển tràn tải tới {overflowSup}."
                            : $"Hết công suất kỹ năng '{requiredSkill}' -> chuyển tràn tải tới {overflowSup}.",
                        candidates, now);
                    await InsertAssignmentAsync(conn, ovfAsg, ct);
                    await using (var qCmd = conn.CreateCommand())
                    {
                        qCmd.CommandText = "UPDATE CskhRoutingQueues SET OverflowCount = OverflowCount + 1, LastDispatchedAtUtc = @now WHERE Id = @qid;";
                        VinaDbUtil.AddParameter(qCmd, "@now", now);
                        VinaDbUtil.AddParameter(qCmd, "@qid", queue.Id);
                        await qCmd.ExecuteNonQueryAsync(ct);
                    }
                    var ovfAudit = await InsertAndReturnAuditAsync(
                        conn, "OVERFLOW", queue.Id, queue.QueueCode, $"Tràn tải Round-Robin ({ticketCode})",
                        actor, actorRole, ovfAsg.DecisionReason, "{}", JsonSerializer.Serialize(new { ticketCode, overflowSup }, JsonOpts), now, ct);
                    return (new DispatchResultDto(true, true, overflowSup, ovfAsg, null, candidates, latencyMs, ovfAudit, null, noShowFallback, skippedNoShowName), 200);
                }

                var updatedAdv = winner with
                {
                    ActiveLoad = winner.ActiveLoad + 1,
                    AssignedTodayCount = winner.AssignedTodayCount + 1,
                    LastAssignedUtc = now,
                    UpdatedAtUtc = now
                };
                await using (var advCmd = conn.CreateCommand())
                {
                    advCmd.CommandText = "UPDATE CskhAdvisorSkillProfiles SET ActiveLoad = @load, AssignedTodayCount = @cnt, LastAssignedUtc = @last, UpdatedAtUtc = @upd WHERE Id = @id;";
                    VinaDbUtil.AddParameter(advCmd, "@load", updatedAdv.ActiveLoad);
                    VinaDbUtil.AddParameter(advCmd, "@cnt", updatedAdv.AssignedTodayCount);
                    VinaDbUtil.AddParameter(advCmd, "@last", updatedAdv.LastAssignedUtc);
                    VinaDbUtil.AddParameter(advCmd, "@upd", updatedAdv.UpdatedAtUtc);
                    VinaDbUtil.AddParameter(advCmd, "@id", updatedAdv.Id);
                    await advCmd.ExecuteNonQueryAsync(ct);
                }
                await using (var qCmd = conn.CreateCommand())
                {
                    qCmd.CommandText = "UPDATE CskhRoutingQueues SET DispatchedCount = DispatchedCount + 1, LastDispatchedAtUtc = @now WHERE Id = @qid;";
                    VinaDbUtil.AddParameter(qCmd, "@now", now);
                    VinaDbUtil.AddParameter(qCmd, "@qid", queue.Id);
                    await qCmd.ExecuteNonQueryAsync(ct);
                }
                if (policy is not null)
                {
                    await using var pCmd = conn.CreateCommand();
                    pCmd.CommandText = "UPDATE CskhAssignmentPolicies SET DispatchedCount = DispatchedCount + 1, UpdatedAtUtc = @now WHERE Id = @pid;";
                    VinaDbUtil.AddParameter(pCmd, "@now", now);
                    VinaDbUtil.AddParameter(pCmd, "@pid", policy.Id);
                    await pCmd.ExecuteNonQueryAsync(ct);
                }

                var reason = noShowFallback
                    ? $"No-Show từ {skippedNoShowName} (quá {policy?.NoShowTimeoutMinutes ?? 5}p) -> Tự động chuyển Round-Robin cho {updatedAdv.FullName} ({updatedAdv.AdvisorCode}, điểm {winnerScore:F4})."
                    : $"Round-Robin Next ({algorithm}): chọn {updatedAdv.FullName} ({updatedAdv.AdvisorCode}) với điểm hiệu dụng {winnerScore:F4}.";
                var assignment = new RoutingAssignmentDto(
                    "asg-" + Guid.NewGuid().ToString("N")[..10],
                    $"RT-RR-{Random.Shared.Next(1000, 9999)}",
                    ticketCode, ticketTitle, customerName, priority,
                    queue.Id, queue.Name, requiredSkill,
                    updatedAdv.Id, updatedAdv.AdvisorCode, updatedAdv.FullName,
                    false, null, winnerScore, latencyMs, reason, candidates, now);
                await InsertAssignmentAsync(conn, assignment, ct);

                var audit = await InsertAndReturnAuditAsync(
                    conn,
                    noShowFallback ? "NOSHOW_REASSIGN" : "ROUND_ROBIN_NEXT",
                    updatedAdv.Id,
                    updatedAdv.AdvisorCode,
                    noShowFallback ? $"Chuyển tuyến No-Show ({ticketCode}) → {updatedAdv.FullName}" : $"Round-Robin Next ({ticketCode}) → {updatedAdv.FullName}",
                    actor,
                    actorRole,
                    reason,
                    JsonSerializer.Serialize(new { activeLoad = winner.ActiveLoad, assignedTodayCount = winner.AssignedTodayCount, skippedNoShowName }, JsonOpts),
                    JsonSerializer.Serialize(new { activeLoad = updatedAdv.ActiveLoad, assignedTodayCount = updatedAdv.AssignedTodayCount, ticketCode, algorithm }, JsonOpts),
                    now,
                    ct);

                return (new DispatchResultDto(true, false, null, assignment, updatedAdv, candidates, latencyMs, audit, null, noShowFallback, skippedNoShowName), 200);
            }, ct);
        }
        finally
        {
            _dispatchGate.Release();
        }
    }

    private static string? NormalizeStatus(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var s = raw.Trim();
        if (!ValidStatuses.Contains(s)) return null;
        if (s.Equals("Online", StringComparison.OrdinalIgnoreCase)) return "Online";
        if (s.Equals("Busy", StringComparison.OrdinalIgnoreCase)) return "Busy";
        return "Away";
    }

    private static async Task<List<AdvisorSkillProfileDto>> ReadAllAdvisorsAsync(DbConnection conn, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, AdvisorCode, FullName, Email, TeamName, SkillsJson, MaxCapacity, ActiveLoad, Weight, OnlineStatus, AvgCsat, SlaCompliancePct, LastAssignedUtc, AssignedTodayCount, UpdatedAtUtc
            FROM CskhAdvisorSkillProfiles
            ORDER BY AdvisorCode ASC;
            """;
        var list = new List<AdvisorSkillProfileDto>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            list.Add(ReadAdvisor(r));
        }
        return list;
    }

    private static async Task<AdvisorSkillProfileDto?> ReadAdvisorByIdAsync(DbConnection conn, string id, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, AdvisorCode, FullName, Email, TeamName, SkillsJson, MaxCapacity, ActiveLoad, Weight, OnlineStatus, AvgCsat, SlaCompliancePct, LastAssignedUtc, AssignedTodayCount, UpdatedAtUtc
            FROM CskhAdvisorSkillProfiles
            WHERE Id = @id OR AdvisorCode = @id;
            """;
        VinaDbUtil.AddParameter(cmd, "@id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadAdvisor(r) : null;
    }

    private static async Task<List<RoutingQueueDto>> ReadAllQueuesAsync(
        DbConnection conn,
        List<AdvisorSkillProfileDto> advisors,
        CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, QueueCode, Name, RequiredSkill, Priority, SlaTargetMinutes, OverflowSupervisor, DispatchedCount, OverflowCount, LastDispatchedAtUtc, CreatedAtUtc
            FROM CskhRoutingQueues
            ORDER BY QueueCode ASC;
            """;
        var list = new List<RoutingQueueDto>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            var reqSkill = r.GetString(3);
            var matched = advisors.Where(a => a.Skills.Any(s => s.Equals(reqSkill, StringComparison.OrdinalIgnoreCase))).ToList();
            var onlineMatched = matched.Where(a => a.OnlineStatus.Equals("Online", StringComparison.OrdinalIgnoreCase)).ToList();
            var available = onlineMatched.Count(a => a.ActiveLoad < a.MaxCapacity);
            var currentLoad = onlineMatched.Sum(a => a.ActiveLoad);
            var totalCap = onlineMatched.Sum(a => a.MaxCapacity);
            var utilPct = totalCap > 0 ? Math.Round((double)currentLoad * 100.0 / totalCap, 1) : 100.0;
            var isOverloaded = available == 0;

            list.Add(new RoutingQueueDto(
                Id: r.GetString(0),
                QueueCode: r.GetString(1),
                Name: r.GetString(2),
                RequiredSkill: reqSkill,
                Priority: r.GetString(4),
                SlaTargetMinutes: Convert.ToInt32(r.GetValue(5), CultureInfo.InvariantCulture),
                OverflowSupervisor: r.GetString(6),
                DispatchedCount: Convert.ToInt32(r.GetValue(7), CultureInfo.InvariantCulture),
                OverflowCount: Convert.ToInt32(r.GetValue(8), CultureInfo.InvariantCulture),
                LastDispatchedAtUtc: r.IsDBNull(9) ? null : r.GetString(9),
                CreatedAtUtc: r.GetString(10),
                MatchedAdvisorsCount: matched.Count,
                AvailableAdvisorsCount: available,
                CurrentLoad: currentLoad,
                TotalCapacity: totalCap,
                UtilizationPct: utilPct,
                IsOverloaded: isOverloaded));
        }
        return list;
    }

    private static async Task<List<RoutingAssignmentDto>> ReadAssignmentsAsync(
        DbConnection conn,
        int limit,
        string? queueId,
        bool overflowOnly,
        CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, AssignmentCode, TicketCode, TicketTitle, CustomerName, Priority, QueueId, QueueName, RequiredSkill,
                   AssignedAdvisorId, AssignedAdvisorCode, AssignedAdvisorName, QueuedForOverflow, OverflowTarget,
                   EffectiveScore, LatencyMs, DecisionReason, CandidateBreakdownJson, CreatedAtUtc
            FROM CskhRoutingAssignments
            ORDER BY CreatedAtUtc DESC;
            """;
        var list = new List<RoutingAssignmentDto>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            var dto = ReadAssignment(r);
            if (!string.IsNullOrWhiteSpace(queueId) && !dto.QueueId.Equals(queueId, StringComparison.OrdinalIgnoreCase)) continue;
            if (overflowOnly && !dto.QueuedForOverflow) continue;
            list.Add(dto);
            if (list.Count >= limit) break;
        }
        return list;
    }

    private static async Task<List<RoutingAuditDto>> ReadAuditsAsync(DbConnection conn, int limit, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, AuditType, EntityId, EntityCode, ActionLabel, Actor, ActorRole, Note, BeforeJson, AfterJson, CreatedAtUtc
            FROM CskhRoutingAuditLogs
            ORDER BY CreatedAtUtc DESC;
            """;
        var list = new List<RoutingAuditDto>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct) && list.Count < limit)
        {
            list.Add(ReadAudit(r));
        }
        return list;
    }

    private static async Task InsertAdvisorAsync(DbConnection conn, AdvisorSkillProfileDto a, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhAdvisorSkillProfiles
            (Id, AdvisorCode, FullName, Email, TeamName, SkillsJson, MaxCapacity, ActiveLoad, Weight, OnlineStatus, AvgCsat, SlaCompliancePct, LastAssignedUtc, AssignedTodayCount, UpdatedAtUtc)
            VALUES (@id, @code, @name, @email, @team, @skills, @cap, @load, @w, @st, @csat, @sla, @last, @cnt, @upd);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", a.Id);
        VinaDbUtil.AddParameter(cmd, "@code", a.AdvisorCode);
        VinaDbUtil.AddParameter(cmd, "@name", a.FullName);
        VinaDbUtil.AddParameter(cmd, "@email", a.Email);
        VinaDbUtil.AddParameter(cmd, "@team", a.TeamName);
        VinaDbUtil.AddParameter(cmd, "@skills", JsonSerializer.Serialize(a.Skills, JsonOpts));
        VinaDbUtil.AddParameter(cmd, "@cap", a.MaxCapacity);
        VinaDbUtil.AddParameter(cmd, "@load", a.ActiveLoad);
        VinaDbUtil.AddParameter(cmd, "@w", a.Weight);
        VinaDbUtil.AddParameter(cmd, "@st", a.OnlineStatus);
        VinaDbUtil.AddParameter(cmd, "@csat", a.AvgCsat);
        VinaDbUtil.AddParameter(cmd, "@sla", a.SlaCompliancePct);
        VinaDbUtil.AddParameter(cmd, "@last", a.LastAssignedUtc);
        VinaDbUtil.AddParameter(cmd, "@cnt", a.AssignedTodayCount);
        VinaDbUtil.AddParameter(cmd, "@upd", a.UpdatedAtUtc);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task InsertAssignmentAsync(DbConnection conn, RoutingAssignmentDto a, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhRoutingAssignments
            (Id, AssignmentCode, TicketCode, TicketTitle, CustomerName, Priority, QueueId, QueueName, RequiredSkill,
             AssignedAdvisorId, AssignedAdvisorCode, AssignedAdvisorName, QueuedForOverflow, OverflowTarget,
             EffectiveScore, LatencyMs, DecisionReason, CandidateBreakdownJson, CreatedAtUtc)
            VALUES (@id, @code, @tcode, @ttitle, @cust, @prio, @qid, @qname, @skill, @advId, @advCode, @advName, @ovf, @ovfTarget, @score, @lat, @reason, @cands, @created);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", a.Id);
        VinaDbUtil.AddParameter(cmd, "@code", a.AssignmentCode);
        VinaDbUtil.AddParameter(cmd, "@tcode", a.TicketCode);
        VinaDbUtil.AddParameter(cmd, "@ttitle", a.TicketTitle);
        VinaDbUtil.AddParameter(cmd, "@cust", a.CustomerName);
        VinaDbUtil.AddParameter(cmd, "@prio", a.Priority);
        VinaDbUtil.AddParameter(cmd, "@qid", a.QueueId);
        VinaDbUtil.AddParameter(cmd, "@qname", a.QueueName);
        VinaDbUtil.AddParameter(cmd, "@skill", a.RequiredSkill);
        VinaDbUtil.AddParameter(cmd, "@advId", (object?)a.AssignedAdvisorId ?? DBNull.Value);
        VinaDbUtil.AddParameter(cmd, "@advCode", (object?)a.AssignedAdvisorCode ?? DBNull.Value);
        VinaDbUtil.AddParameter(cmd, "@advName", a.AssignedAdvisorName);
        VinaDbUtil.AddParameter(cmd, "@ovf", a.QueuedForOverflow ? 1 : 0);
        VinaDbUtil.AddParameter(cmd, "@ovfTarget", (object?)a.OverflowTarget ?? DBNull.Value);
        VinaDbUtil.AddParameter(cmd, "@score", a.EffectiveScore);
        VinaDbUtil.AddParameter(cmd, "@lat", a.LatencyMs);
        VinaDbUtil.AddParameter(cmd, "@reason", a.DecisionReason);
        VinaDbUtil.AddParameter(cmd, "@cands", JsonSerializer.Serialize(a.Candidates, JsonOpts));
        VinaDbUtil.AddParameter(cmd, "@created", a.CreatedAtUtc);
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
        var id = "raud-" + Guid.NewGuid().ToString("N")[..10];
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhRoutingAuditLogs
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

    private static async Task<RoutingAuditDto> InsertAndReturnAuditAsync(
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
        var id = await InsertAuditAsync(conn, auditType, entityId, entityCode, actionLabel, actor, actorRole, note, beforeJson, afterJson, createdAtUtc, ct);
        using var bDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(beforeJson) ? "{}" : beforeJson);
        using var aDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(afterJson) ? "{}" : afterJson);
        return new RoutingAuditDto(id, auditType, entityId, entityCode, actionLabel, actor, actorRole, note, bDoc.RootElement.Clone(), aDoc.RootElement.Clone(), createdAtUtc);
    }

    private static AdvisorSkillProfileDto ReadAdvisor(DbDataReader r)
    {
        var skills = JsonSerializer.Deserialize<List<string>>(r.GetString(5), JsonOpts) ?? [];
        return new AdvisorSkillProfileDto(
            Id: r.GetString(0),
            AdvisorCode: r.GetString(1),
            FullName: r.GetString(2),
            Email: r.GetString(3),
            TeamName: r.GetString(4),
            Skills: skills,
            MaxCapacity: Convert.ToInt32(r.GetValue(6), CultureInfo.InvariantCulture),
            ActiveLoad: Convert.ToInt32(r.GetValue(7), CultureInfo.InvariantCulture),
            Weight: Convert.ToInt32(r.GetValue(8), CultureInfo.InvariantCulture),
            OnlineStatus: r.GetString(9),
            AvgCsat: Convert.ToDouble(r.GetValue(10), CultureInfo.InvariantCulture),
            SlaCompliancePct: Convert.ToDouble(r.GetValue(11), CultureInfo.InvariantCulture),
            LastAssignedUtc: r.GetString(12),
            AssignedTodayCount: Convert.ToInt32(r.GetValue(13), CultureInfo.InvariantCulture),
            UpdatedAtUtc: r.GetString(14));
    }

    private static RoutingAssignmentDto ReadAssignment(DbDataReader r)
    {
        var cands = JsonSerializer.Deserialize<List<RoutingCandidateScoreDto>>(r.GetString(17), JsonOpts) ?? [];
        return new RoutingAssignmentDto(
            Id: r.GetString(0),
            AssignmentCode: r.GetString(1),
            TicketCode: r.GetString(2),
            TicketTitle: r.GetString(3),
            CustomerName: r.GetString(4),
            Priority: r.GetString(5),
            QueueId: r.GetString(6),
            QueueName: r.GetString(7),
            RequiredSkill: r.GetString(8),
            AssignedAdvisorId: r.IsDBNull(9) ? null : r.GetString(9),
            AssignedAdvisorCode: r.IsDBNull(10) ? null : r.GetString(10),
            AssignedAdvisorName: r.GetString(11),
            QueuedForOverflow: Convert.ToInt32(r.GetValue(12), CultureInfo.InvariantCulture) != 0,
            OverflowTarget: r.IsDBNull(13) ? null : r.GetString(13),
            EffectiveScore: Convert.ToDouble(r.GetValue(14), CultureInfo.InvariantCulture),
            LatencyMs: Convert.ToInt32(r.GetValue(15), CultureInfo.InvariantCulture),
            DecisionReason: r.GetString(16),
            Candidates: cands,
            CreatedAtUtc: r.GetString(18));
    }

    private static RoutingAuditDto ReadAudit(DbDataReader r)
    {
        using var bDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(r.GetString(8)) ? "{}" : r.GetString(8));
        using var aDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(r.GetString(9)) ? "{}" : r.GetString(9));
        return new RoutingAuditDto(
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
            "CskhAdvisorSkillProfiles" => "SELECT COUNT(*) FROM CskhAdvisorSkillProfiles;",
            "CskhRoutingQueues" => "SELECT COUNT(*) FROM CskhRoutingQueues;",
            "CskhRoutingAssignments" => "SELECT COUNT(*) FROM CskhRoutingAssignments;",
            "CskhRoutingAuditLogs" => "SELECT COUNT(*) FROM CskhRoutingAuditLogs;",
            "CskhAssignmentPolicies" => "SELECT COUNT(*) FROM CskhAssignmentPolicies;",
            _ => throw new ArgumentOutOfRangeException(nameof(table), table, "Unsupported table name.")
        };
        var scalar = await cmd.ExecuteScalarAsync(ct);
        return Convert.ToInt64(scalar, CultureInfo.InvariantCulture);
    }

    private async Task EnsureAdvisorColumnsAsync(DbConnection conn, CancellationToken ct)
    {
        if (_isPostgres)
        {
            await ExecNonQueryAsync(conn, "ALTER TABLE CskhAdvisorSkillProfiles ADD COLUMN IF NOT EXISTS NoShowCount INTEGER NOT NULL DEFAULT 0;", ct);
            return;
        }
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using (var pragma = conn.CreateCommand())
        {
            pragma.CommandText = "PRAGMA table_info(CskhAdvisorSkillProfiles);";
            await using var rdr = await pragma.ExecuteReaderAsync(ct);
            while (await rdr.ReadAsync(ct))
            {
                if (!rdr.IsDBNull(1)) existing.Add(rdr.GetString(1));
            }
        }
        if (!existing.Contains("NoShowCount"))
            await ExecNonQueryAsync(conn, "ALTER TABLE CskhAdvisorSkillProfiles ADD COLUMN NoShowCount INTEGER NOT NULL DEFAULT 0;", ct);
    }

    private async Task SeedPoliciesIfEmptyAsync(DbConnection conn, CancellationToken ct)
    {
        if (await CountTableAsync(conn, "CskhAssignmentPolicies", ct) > 0) return;
        var now = DateTime.UtcNow.ToString("O");
        var seeds = new[]
        {
            new AssignmentPolicyDto("pol-vip-rr", "POL-VIP-RR", "Chính sách Round-Robin Khiếu nại VIP", "q-vip", "Khiếu nại VIP", "WEIGHTED_ROUND_ROBIN", 5, true, 8, "Nguyễn Minh Khôi (Trưởng phòng CSKH)", true, 28, 1, now),
            new AssignmentPolicyDto("pol-warranty-rr", "POL-BH-RR", "Chính sách Phân bổ Kỹ thuật Bảo hành", "q-warranty", "Kỹ thuật bảo hành", "WEIGHTED_ROUND_ROBIN", 10, true, 10, "Trần Đức Thịnh (Tổ trưởng Kỹ thuật)", true, 34, 0, now),
            new AssignmentPolicyDto("pol-omni-rr", "POL-OMNI-RR", "Chính sách Phân bổ Đa kênh & Đặt lịch", "q-omni", "Tư vấn bán hàng", "LEAST_LOADED", 8, true, 12, "Lê Thị Thanh Hà (Trưởng ca Đa kênh)", true, 41, 2, now),
            new AssignmentPolicyDto("pol-invoice-rr", "POL-HD-RR", "Chính sách Phân bổ Hóa đơn & Công nợ", "q-invoice", "Hóa đơn & Công nợ", "WEIGHTED_ROUND_ROBIN", 15, true, 10, "Đỗ Lan Phương (Trưởng nhóm Công nợ)", true, 22, 0, now),
        };
        foreach (var p in seeds)
            await InsertPolicyAsync(conn, p, ct);
    }

    private static async Task InsertPolicyAsync(DbConnection conn, AssignmentPolicyDto p, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO CskhAssignmentPolicies
            (Id, PolicyCode, Name, QueueId, RequiredSkill, Algorithm, NoShowTimeoutMinutes, AutoReassignOnNoShow, MaxLoadPerAdvisor, OverflowSupervisor, IsActive, DispatchedCount, NoShowReassignCount, UpdatedAtUtc)
            VALUES (@id, @code, @name, @qid, @skill, @algo, @noshow, @auto, @maxload, @sup, @act, @disp, @nscnt, @upd);
            """;
        VinaDbUtil.AddParameter(cmd, "@id", p.Id);
        VinaDbUtil.AddParameter(cmd, "@code", p.PolicyCode);
        VinaDbUtil.AddParameter(cmd, "@name", p.Name);
        VinaDbUtil.AddParameter(cmd, "@qid", p.QueueId);
        VinaDbUtil.AddParameter(cmd, "@skill", p.RequiredSkill);
        VinaDbUtil.AddParameter(cmd, "@algo", p.Algorithm);
        VinaDbUtil.AddParameter(cmd, "@noshow", p.NoShowTimeoutMinutes);
        VinaDbUtil.AddParameter(cmd, "@auto", p.AutoReassignOnNoShow ? 1 : 0);
        VinaDbUtil.AddParameter(cmd, "@maxload", p.MaxLoadPerAdvisor);
        VinaDbUtil.AddParameter(cmd, "@sup", p.OverflowSupervisor);
        VinaDbUtil.AddParameter(cmd, "@act", p.IsActive ? 1 : 0);
        VinaDbUtil.AddParameter(cmd, "@disp", p.DispatchedCount);
        VinaDbUtil.AddParameter(cmd, "@nscnt", p.NoShowReassignCount);
        VinaDbUtil.AddParameter(cmd, "@upd", p.UpdatedAtUtc);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<List<AssignmentPolicyDto>> ReadAllPoliciesAsync(DbConnection conn, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, PolicyCode, Name, QueueId, RequiredSkill, Algorithm, NoShowTimeoutMinutes, AutoReassignOnNoShow,
                   MaxLoadPerAdvisor, OverflowSupervisor, IsActive, DispatchedCount, NoShowReassignCount, UpdatedAtUtc
            FROM CskhAssignmentPolicies
            ORDER BY PolicyCode ASC;
            """;
        var list = new List<AssignmentPolicyDto>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadPolicy(r));
        return list;
    }

    private static async Task<AssignmentPolicyDto?> ReadPolicyByIdAsync(DbConnection conn, string id, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, PolicyCode, Name, QueueId, RequiredSkill, Algorithm, NoShowTimeoutMinutes, AutoReassignOnNoShow,
                   MaxLoadPerAdvisor, OverflowSupervisor, IsActive, DispatchedCount, NoShowReassignCount, UpdatedAtUtc
            FROM CskhAssignmentPolicies
            WHERE Id = @id OR PolicyCode = @id;
            """;
        VinaDbUtil.AddParameter(cmd, "@id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadPolicy(r) : null;
    }

    private static AssignmentPolicyDto ReadPolicy(DbDataReader r) => new(
        Id: r.GetString(0),
        PolicyCode: r.GetString(1),
        Name: r.GetString(2),
        QueueId: r.GetString(3),
        RequiredSkill: r.GetString(4),
        Algorithm: r.GetString(5),
        NoShowTimeoutMinutes: Convert.ToInt32(r.GetValue(6), CultureInfo.InvariantCulture),
        AutoReassignOnNoShow: Convert.ToInt32(r.GetValue(7), CultureInfo.InvariantCulture) != 0,
        MaxLoadPerAdvisor: Convert.ToInt32(r.GetValue(8), CultureInfo.InvariantCulture),
        OverflowSupervisor: r.GetString(9),
        IsActive: Convert.ToInt32(r.GetValue(10), CultureInfo.InvariantCulture) != 0,
        DispatchedCount: Convert.ToInt32(r.GetValue(11), CultureInfo.InvariantCulture),
        NoShowReassignCount: Convert.ToInt32(r.GetValue(12), CultureInfo.InvariantCulture),
        UpdatedAtUtc: r.GetString(13));

    private static async Task<Dictionary<string, int>> ReadAdvisorNoShowMapAsync(DbConnection conn, CancellationToken ct)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, NoShowCount FROM CskhAdvisorSkillProfiles;";
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            map[r.GetString(0)] = r.IsDBNull(1) ? 0 : Convert.ToInt32(r.GetValue(1), CultureInfo.InvariantCulture);
        }
        return map;
    }

    public async ValueTask DisposeAsync()
    {
        await _pool.DisposeAsync();
        _initGate.Dispose();
        _dispatchGate.Dispose();
    }
}

public static class SkillRoutingEndpoints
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

    public static WebApplication MapSkillRoutingEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/skill-routing").AddEndpointFilter(MiniCSKH.Services.SessionTenant.HomeOnly)
            .WithTags("Skill-Based Round-Robin Routing")
            .RequireAuthorization();

        g.MapGet("/summary", async (SkillRoutingStore store, CancellationToken ct) =>
        {
            var summary = await store.GetSummaryAsync(ct);
            return Results.Ok(summary);
        });

        g.MapGet("/advisors", async (
            SkillRoutingStore store,
            string? q,
            string? skill,
            string? status,
            CancellationToken ct) =>
        {
            var items = await store.ListAdvisorsAsync(q, skill, status, ct);
            return Results.Ok(new
            {
                items,
                total = items.Count,
                skills = SkillRoutingStore.CanonicalSkills
            });
        });

        g.MapPost("/advisors/{id}/status", async (
            HttpContext http,
            string id,
            UpdateAdvisorStatusRequest req,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (advisor, audit, err) = await store.UpdateAdvisorStatusAsync(id, req, actor, role, ct);
            if (advisor is null)
            {
                return err?.Contains("Không tìm thấy", StringComparison.OrdinalIgnoreCase) == true
                    ? Results.NotFound(new { ok = false, error = err })
                    : Results.BadRequest(new { ok = false, error = err ?? "Dữ liệu cập nhật không hợp lệ." });
            }
            return Results.Ok(new { ok = true, advisor, audit });
        });

        g.MapPost("/advisors/batch-status", async (
            HttpContext http,
            BatchAdvisorStatusRequest req,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (items, audits, err) = await store.BatchUpdateStatusAsync(req, actor, role, ct);
            if (err is not null) return Results.BadRequest(new { ok = false, error = err });
            return Results.Ok(new { ok = true, updatedCount = items.Count, items, audits });
        });

        g.MapGet("/queues", async (SkillRoutingStore store, CancellationToken ct) =>
        {
            var items = await store.ListQueuesAsync(ct);
            return Results.Ok(new { items, total = items.Count });
        });

        g.MapPost("/queues/{id}/simulate-dispatch", async (
            HttpContext http,
            string id,
            SimulateDispatchRequest? req,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (result, status) = await store.SimulateDispatchAsync(id, req, actor, role, ct);
            return status switch
            {
                404 => Results.NotFound(result),
                409 => Results.Conflict(result),
                _ => Results.Ok(result)
            };
        });

        g.MapGet("/assignments", async (
            SkillRoutingStore store,
            int? limit,
            string? queueId,
            bool? overflowOnly,
            CancellationToken ct) =>
        {
            var safeLimit = Math.Clamp(limit ?? 50, 1, 200);
            var (items, audits) = await store.ListAssignmentsAndAuditsAsync(safeLimit, queueId, overflowOnly == true, ct);
            return Results.Ok(new { items, audits, total = items.Count });
        });

        var ap = app.MapGroup("/api/v1/assignment-policies").AddEndpointFilter(MiniCSKH.Services.SessionTenant.HomeOnly)
            .WithTags("Assignment Policies & Weighted Round-Robin")
            .RequireAuthorization();

        ap.MapGet("/", async (SkillRoutingStore store, CancellationToken ct) =>
        {
            var (items, fairness) = await store.ListPoliciesAndFairnessAsync(ct);
            return Results.Ok(new { items, fairness, total = items.Count });
        });

        ap.MapPost("/", async (
            HttpContext http,
            UpsertAssignmentPolicyRequest req,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (policy, audit, err) = await store.UpsertPolicyAsync(null, req, actor, role, ct);
            if (policy is null) return Results.BadRequest(new { ok = false, error = err });
            return Results.Created($"/api/v1/assignment-policies/{policy.Id}", new { ok = true, policy, audit });
        });

        ap.MapPut("/{id}", async (
            HttpContext http,
            string id,
            UpsertAssignmentPolicyRequest req,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (policy, audit, err) = await store.UpsertPolicyAsync(id, req, actor, role, ct);
            if (policy is null)
            {
                return err?.Contains("Không tìm thấy", StringComparison.OrdinalIgnoreCase) == true
                    ? Results.NotFound(new { ok = false, error = err })
                    : Results.BadRequest(new { ok = false, error = err });
            }
            return Results.Ok(new { ok = true, policy, audit });
        });

        ap.MapPatch("/{id}/toggle", async (
            HttpContext http,
            string id,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (policy, err) = await store.TogglePolicyAsync(id, actor, role, ct);
            if (policy is null) return Results.NotFound(new { ok = false, error = err });
            return Results.Ok(new { ok = true, policy });
        });

        app.MapPost("/api/v1/assignments/round-robin/next", async (
            HttpContext http,
            RoundRobinNextRequest? req,
            SkillRoutingStore store,
            CancellationToken ct) =>
        {
            var (actor, role) = ResolveActor(http);
            var (result, status) = await store.RoundRobinNextAsync(req ?? new RoundRobinNextRequest(), actor, role, ct);
            return status switch
            {
                404 => Results.NotFound(result),
                409 => Results.Conflict(result),
                _ => Results.Ok(result)
            };
        }).WithTags("Assignment Policies & Weighted Round-Robin").RequireAuthorization();

        return app;
    }
}
