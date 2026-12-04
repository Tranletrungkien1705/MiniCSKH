using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>Kiểm thử Wave 2: Báo cáo KPI/SLA (ReportController) và Cấu hình hệ thống (SystemSettingController).</summary>
public class Wave2Tests
{
    private static async Task<(AppDbContext db, IReportService rpt, ISystemSettingService cfg, SqliteConnection conn)> NewCtx()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, new ReportService(db), new SystemSettingService(db), conn);
    }

    [Fact]
    public async Task Report_KpiSla_And_ExportCsv_ReturnsValidDataAndGuards()
    {
        var (_, rpt, _, conn) = await NewCtx();
        using (conn)
        {
            var data = await rpt.GetKpiSlaReportAsync(new ReportFilter());
            Assert.True(data.EtTicket.TotalTickets >= 3);
            Assert.NotEmpty(data.ByStatus);
            Assert.NotEmpty(data.ByDepartment);
            Assert.NotEmpty(data.ByAgent);
            Assert.True(data.Conversation.TotalConvs >= 1);
            Assert.NotEmpty(data.ByChannel);

            var csvEt = await rpt.ExportCsvAsync(new ReportFilter(), "eticket");
            Assert.True(csvEt.Ok);
            Assert.Contains("ET_Department", System.Text.Encoding.UTF8.GetString(csvEt.Bytes));

            var csvAll = await rpt.ExportCsvAsync(new ReportFilter(), "all");
            Assert.True(csvAll.Ok);
            Assert.Contains("Conv_Channel", System.Text.Encoding.UTF8.GetString(csvAll.Bytes));

            var csvBad = await rpt.ExportCsvAsync(new ReportFilter(), "invalid_scope");
            Assert.False(csvBad.Ok);
            Assert.Equal(400, csvBad.HttpStatus);
        }
    }

    [Fact]
    public async Task SystemSetting_Crud_And_Guards_WorkCorrectly()
    {
        var (db, _, cfg, conn) = await NewCtx();
        using (conn)
        {
            var seeded = await cfg.ListAsync();
            Assert.True(seeded.Count >= 5);

            // Guard: trùng SettingKey
            var dup = await cfg.CreateAsync(new SystemSetting
            {
                SettingKey = "CSKH_GENERAL",
                Category = SystemSettingConst.CAT_CSKH,
                DisplayName = "Trùng khóa"
            }, "tester");
            Assert.False(dup.Ok);
            Assert.Equal(SystemSettingErr.DuplicateKey, dup.ErrorCode);

            // Guard: Category không hợp lệ
            var badCat = await cfg.CreateAsync(new SystemSetting
            {
                SettingKey = "KEY_BAD_CAT",
                Category = "UNKNOWN",
                DisplayName = "Sai nhóm"
            }, "tester");
            Assert.False(badCat.Ok);
            Assert.Equal(SystemSettingErr.InvalidCategory, badCat.ErrorCode);

            // Guard: ConfigJson sai cú pháp
            var badJson = await cfg.CreateAsync(new SystemSetting
            {
                SettingKey = "KEY_BAD_JSON",
                Category = SystemSettingConst.CAT_CHANNEL,
                DisplayName = "Sai JSON",
                ConfigJson = "{broken"
            }, "tester");
            Assert.False(badJson.Ok);
            Assert.Equal(SystemSettingErr.InvalidJson, badJson.ErrorCode);

            // Guard: FlagAssignAgent=true nhưng không truyền AgentCode
            var badAgent = await cfg.CreateAsync(new SystemSetting
            {
                SettingKey = "KEY_NO_AGENT",
                Category = SystemSettingConst.CAT_AUTO_ASSIGN,
                DisplayName = "Thiếu agent",
                FlagAssignAgent = true
            }, "tester");
            Assert.False(badAgent.Ok);
            Assert.Equal(SystemSettingErr.InvalidAgent, badAgent.ErrorCode);

            // Create thành công
            var agent = await db.Agents.OrderBy(a => a.Id).FirstAsync();
            var ok = await cfg.CreateAsync(new SystemSetting
            {
                SettingKey = "AUTO_ASSIGN_VIP",
                Category = SystemSettingConst.CAT_AUTO_ASSIGN,
                DisplayName = "Gán tự động khách VIP",
                DepartmentCode = "CSKH",
                AgentCode = agent.Email,
                AutoAssignMode = SystemSettingConst.ASSIGN_SPECIFIC_AGENT,
                FlagAssignAgent = true,
                WarnBeforeMinutes = 10,
                MaxConcurrentTickets = 12,
                ConfigJson = "{\"vipOnly\":true}"
            }, "tester");
            Assert.True(ok.Ok);
            var id = ok.Data!.Id;

            // Partial update không wipe trường cũ
            var upd = await cfg.UpdateAsync(id, new SystemSettingUpdateReq(DisplayName: "Gán VIP V2"), "tester");
            Assert.True(upd.Ok);
            Assert.Equal("Gán VIP V2", upd.Data!.DisplayName);
            Assert.Equal("{\"vipOnly\":true}", upd.Data.ConfigJson);
            Assert.Equal(10, upd.Data.WarnBeforeMinutes);

            // Toggle
            var tog = await cfg.ToggleActiveAsync(id, "tester");
            Assert.True(tog.Ok);
            Assert.False(tog.Data!.IsActive);

            // Guard: chặn xóa cấu hình lõi IsSystem=true
            var sysRow = seeded.First(x => x.IsSystem);
            var delSys = await cfg.DeleteAsync(sysRow.Id);
            Assert.False(delSys.Ok);
            Assert.Equal(SystemSettingErr.CannotDeleteSystem, delSys.ErrorCode);

            // Xóa cấu hình thường thành công
            var delOk = await cfg.DeleteAsync(id);
            Assert.True(delOk.Ok);
        }
    }
}
