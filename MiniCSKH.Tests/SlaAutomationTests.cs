using Microsoft.Data.Sqlite;
using MiniCSKH.Endpoints;
using Xunit;

namespace MiniCSKH.Tests;

public sealed class SlaAutomationTests
{
    private static async Task<(SlaAutomationStore store, string dbPath)> CreateStoreAsync()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"minicskh_sla_{Guid.NewGuid():N}.db");
        var store = new SlaAutomationStore($"Data Source={dbPath}");
        await store.EnsureInitializedAsync();
        return (store, dbPath);
    }

    private static async Task CleanupAsync(SlaAutomationStore store, string dbPath)
    {
        await store.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(dbPath)) File.Delete(dbPath);
    }

    [Fact]
    public async Task Seed_PopulatesAtLeastSixRules_AndEightDuplicatePairs()
    {
        var (store, dbPath) = await CreateStoreAsync();
        try
        {
            var rules = await store.ListRulesAsync(null, null, null, null);
            var duplicates = await store.ListDuplicatesAsync(null, null, null);
            var alerts = await store.ListAlertsAsync();

            Assert.True(rules.Count >= 6, $"Expected >= 6 seeded SLA rules, got {rules.Count}");
            Assert.True(duplicates.Count >= 8, $"Expected >= 8 seeded duplicate customer pairs, got {duplicates.Count}");
            Assert.NotEmpty(alerts);
        }
        finally
        {
            await CleanupAsync(store, dbPath);
        }
    }

    [Fact]
    public async Task CreateToggleAndRunWatchdog_GeneratesEscalationAlerts_AndUpdatesRuleCounters()
    {
        var (store, dbPath) = await CreateStoreAsync();
        try
        {
            var created = await store.CreateRuleAsync(new CreateSlaRuleRequest(
                RuleCode: "SLA-TEST-10M",
                Name: "Ticket VIP kiểm thử 10 phút",
                TriggerCondition: "Quá 10 phút chưa có phản hồi",
                TicketPriority: "URGENT",
                TicketType: "SUPPORT",
                ThresholdMinutes: 10,
                EscalationLevel: "L1",
                TargetRole: "Tổ trưởng CSKH",
                ActionChannel: "ZALO_OA",
                ActionDescription: "Gửi cảnh báo ngay",
                IsActive: true), "tester@cskh.vn", "Admin");

            Assert.Equal("SLA-TEST-10M", created.RuleCode);
            Assert.True(created.IsActive);

            var (toggledOff, toggleAudit) = await store.ToggleRuleAsync(created.Id, null, "tester@cskh.vn", "Admin");
            Assert.NotNull(toggledOff);
            Assert.False(toggledOff!.IsActive);
            Assert.NotNull(toggleAudit);

            var (toggledOn, _) = await store.ToggleRuleAsync(created.Id, true, "tester@cskh.vn", "Admin");
            Assert.True(toggledOn!.IsActive);

            var openTickets = new List<(string, string, string, string, string, string, int)>
            {
                ("ET-WD-01", "Khách VIP cần hỗ trợ gấp", "Nguyễn Minh Anh", "URGENT", "SUPPORT", "OPEN", 25),
                ("ET-WD-02", "Khiếu nại giao hàng chậm", "Trần Quốc Bảo", "HIGH", "COMPLAINT", "PROCESSING", 300),
            };
            var (evaluated, generated, _) = await store.RunWatchdogAsync(openTickets, "tester@cskh.vn", "Admin");

            Assert.True(evaluated >= 6);
            Assert.NotEmpty(generated);
            Assert.Contains(generated, a => a.TicketId == "ET-WD-01" || a.TicketId == "ET-WD-02");
        }
        finally
        {
            await CleanupAsync(store, dbPath);
        }
    }

    [Fact]
    public async Task MergeDuplicate_UpdatesStatusAndRecordsBeforeAfterAuditDiff()
    {
        var (store, dbPath) = await CreateStoreAsync();
        try
        {
            var pending = await store.ListDuplicatesAsync(null, "PENDING", null);
            Assert.NotEmpty(pending);
            var target = pending[0];
            var expectedTickets = target.Primary.TicketCount + target.Secondary.TicketCount;
            var expectedRevenue = target.Primary.TotalRevenue + target.Secondary.TotalRevenue;

            var (merged, audit, err) = await store.MergeDuplicateAsync(
                target.Id,
                new MergeDuplicateRequest("primary", target.Primary.FullName, target.Primary.Phone, "merged@vietcorp.vn", target.Primary.Address, "VIP Kim Cương", "Xác minh gộp 360°"),
                "supervisor@cskh.vn",
                "Trưởng nhóm CSKH");

            Assert.Null(err);
            Assert.NotNull(merged);
            Assert.Equal("MERGED", merged!.Status);
            Assert.Equal(expectedTickets, merged.Primary.TicketCount);
            Assert.Equal(expectedRevenue, merged.Primary.TotalRevenue);

            Assert.NotNull(audit);
            Assert.Equal("MERGE", audit!.AuditType);
            Assert.Equal("PENDING", audit.Before.GetProperty("status").GetString());
            Assert.Equal("MERGED", audit.After.GetProperty("status").GetString());
            Assert.Equal("merged@vietcorp.vn", audit.After.GetProperty("email").GetString());
        }
        finally
        {
            await CleanupAsync(store, dbPath);
        }
    }
}
