using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

public class Phase1BOverhaulTests
{
    private static async Task<(AppDbContext db, SqliteConnection conn)> NewSeededDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, conn);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MiniCSKH.csproj")))
            dir = dir.Parent;
        return dir?.FullName ?? Directory.GetCurrentDirectory();
    }

    [Fact]
    public void BrandPurge_And_PureReactSpa_Invariants_Hold()
    {
        var root = FindRepoRoot();
        Assert.False(Directory.Exists(Path.Combine(root, "Views")), "Thư mục Views (.cshtml) phải bị xóa hoàn toàn.");

        var wwwrootHtml = Directory.GetFiles(Path.Combine(root, "wwwroot"), "*.html", SearchOption.AllDirectories);
        Assert.Single(wwwrootHtml);
        Assert.Equal("index.html", Path.GetFileName(wwwrootHtml[0]));

        var forbiddenTerms = new[] { "idocnet", "os_idocnet", "ecore" };
        var scanExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".cs", ".jsx", ".js", ".css", ".html", ".csproj" };
        foreach (var file in Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories))
        {
            if (file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                || file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                || file.Contains($"{Path.DirectorySeparatorChar}node_modules{Path.DirectorySeparatorChar}")
                || file.Contains($"{Path.DirectorySeparatorChar}wwwroot{Path.DirectorySeparatorChar}assets{Path.DirectorySeparatorChar}")
                || file.EndsWith("Phase1BOverhaulTests.cs", StringComparison.OrdinalIgnoreCase))
                continue;

            if (!scanExts.Contains(Path.GetExtension(file))) continue;
            var content = File.ReadAllText(file);
            foreach (var term in forbiddenTerms)
            {
                Assert.DoesNotContain(term, content, StringComparison.OrdinalIgnoreCase);
            }
            Assert.DoesNotContain("<iframe", content, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("QuestPDF", content, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task StateMachine_EnforcesGuards_BlocksInvalidJumps_And_GeneratesSurveyToken()
    {
        var (db, conn) = await NewSeededDbAsync();
        using (conn)
        {
            var etSvc = new EtTicketService(db);
            var wf = new EtTicketWorkflowEngine(db);

            var created = await etSvc.CreateAsync(new EtTicket
            {
                TicketName = "Kiểm tra máy trạng thái",
                TicketType = "SUPPORT",
                TicketPriority = "NORMAL",
                TicketStatus = EtTicketConst.STATUS_NEW,
                CustomerCodeSys = "KH0001",
                CustomerName = "Cửa hàng Minh Anh",
                DepartmentCode = "CSKH",
                AgentCode = "ha@cskh.vn",
                TicketDeadline = DateTime.Now.AddHours(8).ToString(SkyCsService.DangThoiGian)
            }, null, null, null, "ha@cskh.vn");
            Assert.True(created.Ok);
            var tid = created.Data!.TicketID;

            // Invalid jump: NEW -> CLOSED must be blocked (409)
            var badJump = await wf.TransitionAsync(tid, new EtTicketTransitionReq(EtTicketConst.STATUS_CLOSED), "ha@cskh.vn");
            Assert.False(badJump.Ok);
            Assert.Equal(409, badJump.HttpStatus);

            // Valid: NEW -> PROCESSING
            var toProc = await wf.TransitionAsync(tid, new EtTicketTransitionReq(EtTicketConst.STATUS_PROCESSING), "ha@cskh.vn");
            Assert.True(toProc.Ok);
            Assert.Equal(EtTicketConst.STATUS_PROCESSING, toProc.Data!.TicketStatus);

            // Guard: PROCESSING -> SOLVED without ResolutionCode must fail (400)
            var missingRes = await wf.TransitionAsync(tid, new EtTicketTransitionReq(EtTicketConst.STATUS_SOLVED), "ha@cskh.vn");
            Assert.False(missingRes.Ok);
            Assert.Equal(400, missingRes.HttpStatus);

            // Valid: PROCESSING -> SOLVED with ResolutionCode + RootCauseCode
            var solved = await wf.TransitionAsync(tid, new EtTicketTransitionReq(
                EtTicketConst.STATUS_SOLVED,
                ResolutionCode: "RES_FIXED_CONFIG",
                RootCauseCode: "CONFIG_ISSUE",
                Reason: "Đã cấu hình xong"), "ha@cskh.vn");
            Assert.True(solved.Ok);
            Assert.Equal("RES_FIXED_CONFIG", solved.Data!.ResolutionCode);
            Assert.False(string.IsNullOrWhiteSpace(solved.Data.SurveyToken));

            var tokenEntity = await db.CpnSurveyTokens.FirstOrDefaultAsync(s => s.TicketID == tid);
            Assert.NotNull(tokenEntity);
            Assert.Equal("PENDING", tokenEntity!.Status);

            // Reopen with reason increments ReopenCount & sets FCR=false
            var reopen = await wf.TransitionAsync(tid, new EtTicketTransitionReq(EtTicketConst.STATUS_REOPENED, Reason: "Khách báo còn lỗi"), "ha@cskh.vn");
            Assert.True(reopen.Ok);
            Assert.Equal(1, reopen.Data!.ReopenCount);
            Assert.False(reopen.Data.FirstContactResolved);
        }
    }

    [Fact]
    public async Task SlaEngine_SkipsWeekendsAndHolidays_PausesOnOnhold_And_EvaluatesEscalation()
    {
        var (db, conn) = await NewSeededDbAsync();
        using (conn)
        {
            var wf = new EtTicketWorkflowEngine(db);

            // 2026-04-30 là ngày lễ Giải phóng miền Nam (đã seed), 2026-05-01 là Quốc tế Lao động (đã seed),
            // 2026-05-02 (T7), 2026-05-03 (CN) -> tất cả phải bị loại trừ khỏi giờ làm việc!
            var holidays = await db.MstSlaHolidays.ToListAsync();
            var start = new DateTime(2026, 4, 29, 16, 30, 0); // Thứ Tư 16:30 (còn 60p đến 17:30)
            var end = new DateTime(2026, 5, 4, 9, 0, 0);     // Thứ Hai 09:00 (đã làm 60p từ 08:00)
            var bizMins = wf.CalculateBusinessMinutes(start, end, [], holidays);
            Assert.Equal(120, bizMins);

            // Pause on ONHOLD_CUSTOMER & Resume
            var etSvc = new EtTicketService(db);
            var created = await etSvc.CreateAsync(new EtTicket
            {
                TicketName = "Kiểm tra SLA Escalation",
                TicketType = "INCIDENT",
                TicketPriority = "HIGH",
                TicketStatus = EtTicketConst.STATUS_PROCESSING,
                CustomerCodeSys = "KH0001",
                DepartmentCode = "CSKH",
                AgentCode = "ha@cskh.vn",
                ResolutionTime = 60,
                TicketDeadline = DateTime.Now.AddMinutes(-10).ToString(SkyCsService.DangThoiGian),
                CreateDTimeUTC = DateTime.Now.AddHours(-3).ToString(SkyCsService.DangThoiGian)
            }, null, null, null, "ha@cskh.vn");
            var tid = created.Data!.TicketID;

            var summary = await wf.EvaluateAllOpenTicketsAsync();
            Assert.True(summary.ScannedCount >= 1);
            Assert.True(summary.Breached100Count >= 1);

            var paused = await wf.TransitionAsync(tid, new EtTicketTransitionReq(EtTicketConst.STATUS_ONHOLD_CUSTOMER, Reason: "Chờ KH gửi ảnh"), "ha@cskh.vn");
            Assert.True(paused.Ok);
            Assert.NotNull(paused.Data!.SlaPauseStartedUtc);

            var resumed = await wf.TransitionAsync(tid, new EtTicketTransitionReq(EtTicketConst.STATUS_PROCESSING, Reason: "KH đã phản hồi"), "ha@cskh.vn");
            Assert.True(resumed.Ok);
            Assert.Null(resumed.Data!.SlaPauseStartedUtc);
            Assert.Contains(await db.EtTicketSlaLedgers.Where(l => l.TicketID == tid).ToListAsync(), l => l.EventType == "PAUSE");
            Assert.Contains(await db.EtTicketSlaLedgers.Where(l => l.TicketID == tid).ToListAsync(), l => l.EventType == "RESUME");
        }
    }

    [Fact]
    public async Task SurveyAnalytics_CreatesDetractorRecoveryTicket_And_ComputesLiveBiOverview()
    {
        var (db, conn) = await NewSeededDbAsync();
        using (conn)
        {
            var etSvc = new EtTicketService(db);
            var wf = new EtTicketWorkflowEngine(db);
            var biSvc = new SurveyAnalyticsService(db);

            var created = await etSvc.CreateAsync(new EtTicket
            {
                TicketName = "Phiếu kiểm tra Detractor Recovery",
                TicketType = "SUPPORT",
                TicketPriority = "NORMAL",
                TicketStatus = EtTicketConst.STATUS_PROCESSING,
                CustomerCodeSys = "KH0001",
                CustomerName = "Khách Test NPS",
                CustomerPhoneNo = "0909888777",
                DepartmentCode = "CSKH",
                AgentCode = "minh@cskh.vn",
                AgentName = "Trần Văn Minh",
                TicketDeadline = DateTime.Now.AddHours(4).ToString(SkyCsService.DangThoiGian)
            }, null, null, null, "minh@cskh.vn");
            var tid = created.Data!.TicketID;

            var solved = await wf.TransitionAsync(tid, new EtTicketTransitionReq(
                EtTicketConst.STATUS_SOLVED, "RES_USER_GUIDED", "USER_GUIDE", "Đã hướng dẫn"), "minh@cskh.vn");
            var token = solved.Data!.SurveyToken!;

            // Detractor submission (CSAT=1, NPS=2) -> must create REC-{tid} URGENT ticket
            var sub = await biSvc.SubmitPublicSurveyAsync(token, new PublicSurveySubmitReq(1, 2, "Phản hồi quá chậm"));
            Assert.True(sub.Ok);
            Assert.False(string.IsNullOrWhiteSpace(sub.RecoveryTicketID));

            var recTicket = await db.EtTickets.FirstOrDefaultAsync(t => t.TicketID == sub.RecoveryTicketID);
            Assert.NotNull(recTicket);
            Assert.Equal("COMPLAINT", recTicket!.TicketType);
            Assert.Equal(EtTicketConst.PRIORITY_URGENT, recTicket.TicketPriority);

            var bi = await biSvc.GetLiveBiOverviewAsync();
            Assert.True(bi.TicketKpis.TotalTickets > 0);
            Assert.True(bi.SurveySummary.Detractors >= 1);
            Assert.True(bi.SurveySummary.DetractorRecoveryCount >= 1);
            Assert.NotEmpty(bi.AgentPerformance);
        }
    }
}
