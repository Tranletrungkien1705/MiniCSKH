using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử dữ liệu doanh nghiệp phong phú (Seeder.SeedAsync với includeRichEnterpriseDemo=true)
/// và tầng dịch vụ xác thực SOLID (<see cref="AuthSessionService"/>).
/// </summary>
public class EnterpriseDemoSeedTests
{
    [Fact]
    public async Task RichEnterpriseDemoSeed_PopulatesRequiredVolumes_AndIsIdempotent()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });

            await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);

            var custCount = await db.MstCustomers.CountAsync();
            var etCount = await db.EtTickets.CountAsync();
            var callCount = await db.Calls.CountAsync();
            var cpnCount = await db.CpnCampaigns.CountAsync();
            var surveyCount = await db.Surveys.CountAsync();
            var kbCount = await db.KbPosts.CountAsync();

            Assert.True(custCount >= 15, $"Cần >= 15 khách hàng 360, thực tế {custCount}");
            Assert.True(etCount >= 16, $"Cần >= 16 eTicket, thực tế {etCount}");
            Assert.True(callCount >= 12, $"Cần >= 12 cuộc gọi, thực tế {callCount}");
            Assert.True(cpnCount >= 5, $"Cần >= 5 chiến dịch, thực tế {cpnCount}");
            Assert.True(surveyCount >= 5, $"Cần >= 5 khảo sát CSAT, thực tế {surveyCount}");
            Assert.True(kbCount >= 10, $"Cần >= 10 bài KB, thực tế {kbCount}");

            // Kiểm tra đủ các trạng thái quy trình eTicket
            var statuses = await db.EtTickets.Select(x => x.TicketStatus).Distinct().ToListAsync();
            Assert.Contains(EtTicketConst.STATUS_OPEN, statuses);
            Assert.Contains(EtTicketConst.STATUS_PROCESSING, statuses);
            Assert.Contains(EtTicketConst.STATUS_SOLVED, statuses);
            Assert.Contains(EtTicketConst.STATUS_CLOSED, statuses);

            // Chạy lại lần 2 (Idempotent) — không sinh bản ghi trùng
            await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);

            Assert.Equal(custCount, await db.MstCustomers.CountAsync());
            Assert.Equal(etCount, await db.EtTickets.CountAsync());
            Assert.Equal(callCount, await db.Calls.CountAsync());
            Assert.Equal(cpnCount, await db.CpnCampaigns.CountAsync());
            Assert.Equal(surveyCount, await db.Surveys.CountAsync());
            Assert.Equal(kbCount, await db.KbPosts.CountAsync());
        }
    }

    [Fact]
    public async Task AuthSessionService_Login_SessionDecode_And_SwitchOrg_WorkCleanly()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, tenant);
            await Seeder.SeedAsync(db);

            IAuthSessionService authSvc = new AuthSessionService(db, tenant);

            var badLogin = await authSvc.LoginAsync("ha@cskh.vn", "1", null);
            Assert.False(badLogin.Ok);
            Assert.Equal(401, badLogin.HttpStatus);

            var okLogin = await authSvc.LoginAsync("ha@cskh.vn", "123456", null);
            Assert.True(okLogin.Ok);
            Assert.NotNull(okLogin.EncodedSessionCookie);
            Assert.Equal("Nguyễn Thu Hà", okLogin.User!.UserName);

            var me = await authSvc.GetCurrentSessionAsync(okLogin.EncodedSessionCookie);
            Assert.True(me.Authenticated);
            Assert.Equal("ha@cskh.vn", me.Email);

            var swFail = await authSvc.ResolveSwitchOrgAsync("NOT_EXIST");
            Assert.False(swFail.Ok);
            Assert.Equal(404, swFail.HttpStatus);
        }
    }
}
