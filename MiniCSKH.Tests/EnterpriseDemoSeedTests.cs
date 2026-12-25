using System.Text;
using Microsoft.AspNetCore.DataProtection;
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

            var dp = new EphemeralDataProtectionProvider();
            IAuthSessionService authSvc = new AuthSessionService(db, tenant, dp);

            var badLogin = await authSvc.LoginAsync("ha@cskh.vn", "1", null);
            Assert.False(badLogin.Ok);
            Assert.Equal(401, badLogin.HttpStatus);

            // Sai mật khẩu >= 3 ký tự (kể cả admin) phải bị từ chối 401
            var wrongUserPass = await authSvc.LoginAsync("ha@cskh.vn", "123", null);
            Assert.False(wrongUserPass.Ok);
            Assert.Equal(401, wrongUserPass.HttpStatus);

            var wrongAdminPass = await authSvc.LoginAsync("admin@cskh.vn", "123", null);
            Assert.False(wrongAdminPass.Ok);
            Assert.Equal(401, wrongAdminPass.HttpStatus);

            // Đúng mật khẩu admin demo
            var okAdmin = await authSvc.LoginAsync("admin@cskh.vn", "123456", null);
            Assert.True(okAdmin.Ok);
            Assert.Equal("Admin", okAdmin.User!.Role);

            var okLogin = await authSvc.LoginAsync("ha@cskh.vn", "123456", null);
            Assert.True(okLogin.Ok);
            Assert.NotNull(okLogin.EncodedSessionCookie);
            Assert.Equal("Nguyễn Thu Hà", okLogin.User!.UserName);

            var me = await authSvc.GetCurrentSessionAsync(okLogin.EncodedSessionCookie);
            Assert.True(me.Authenticated);
            Assert.Equal("ha@cskh.vn", me.Email);

            // Cookie Base64 giả mạo không ký DataProtection phải bị từ chối
            var forgedRaw = Convert.ToBase64String(Encoding.UTF8.GetBytes(
                "{\"UserCode\":\"admin@cskh.vn\",\"UserName\":\"Hacker\",\"Email\":\"admin@cskh.vn\",\"DepartmentCode\":\"CSKH\",\"Role\":\"Admin\"}"));
            var forgedMe = await authSvc.GetCurrentSessionAsync(forgedRaw);
            Assert.False(forgedMe.Authenticated);
            Assert.Null(forgedMe.UserCode);

            // Cookie bị sửa 1 ký tự cũng phải bị từ chối
            var cookie = okLogin.EncodedSessionCookie!;
            var mid = cookie.Length / 2;   // ký tự cuối có bit thừa của base64, đổi nó có thể không đổi dữ liệu
            var tampered = cookie[..mid] + (cookie[mid] == 'A' ? 'B' : 'A') + cookie[(mid + 1)..];
            var tamperedMe = await authSvc.GetCurrentSessionAsync(tampered);
            Assert.False(tamperedMe.Authenticated);

            var swFail = await authSvc.ResolveSwitchOrgAsync("NOT_EXIST");
            Assert.False(swFail.Ok);
            Assert.Equal(404, swFail.HttpStatus);
        }
    }

    [Fact]
    public async Task AuthSessionService_Verifies_PBKDF2_Hashed_User_And_Agent_Passwords()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, tenant);
            await Seeder.SeedAsync(db);

            db.SysUsers.Add(new SysUser
            {
                UserCode = "custom@cskh.vn",
                UserName = "Custom User",
                EMail = "custom@cskh.vn",
                PasswordHash = PasswordHashHelper.Hash("S3cr3t!Pass"),
                FlagActive = "1"
            });
            db.Agents.Add(new Agent
            {
                Name = "Custom Agent",
                Email = "agent2@cskh.vn",
                PasswordHash = PasswordHashHelper.Hash("Ag3nt!Pass"),
                IsActive = true
            });
            await db.SaveChangesAsync();

            IAuthSessionService authSvc = new AuthSessionService(db, tenant, new EphemeralDataProtectionProvider());

            Assert.Equal(401, (await authSvc.LoginAsync("custom@cskh.vn", "wrong", null)).HttpStatus);
            Assert.True((await authSvc.LoginAsync("custom@cskh.vn", "S3cr3t!Pass", null)).Ok);

            Assert.Equal(401, (await authSvc.LoginAsync("agent2@cskh.vn", "wrong", null)).HttpStatus);
            Assert.True((await authSvc.LoginAsync("agent2@cskh.vn", "Ag3nt!Pass", null)).Ok);
        }
    }

    [Fact]
    public async Task QuanTri_ChiTaoTuBienMoiTruong_KhoiDongLaiKhongGhiDeTaiKhoanDaCo()
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);

        await Seeder.UpsertGlobalAdminsAsync(db, "quantri@thu.vn", null, "2026-12-24 00:00:00");
        Assert.False(await db.SysUsers.AnyAsync(x => x.UserCode == "quantri@thu.vn"));

        await Seeder.UpsertGlobalAdminsAsync(db, "QuanTri@thu.vn; quantri@thu.vn", "Mk-ban-dau-1", "2026-12-24 00:00:00");
        var user = await db.SysUsers.SingleAsync(x => x.UserCode == "quantri@thu.vn");
        Assert.Equal(("1", "1"), (user.FlagSysAdmin, user.FlagActive));
        Assert.True(PasswordHashHelper.Verify("Mk-ban-dau-1", user.PasswordHash));
        Assert.True(await db.SysUserInGroups.AnyAsync(g => g.GroupCode == "GRP_ADMIN" && g.UserCode == "quantri@thu.vn"));

        user.PasswordHash = PasswordHashHelper.Hash("Mk-moi-2");
        user.FlagSysAdmin = "0";
        user.FlagActive = "0";
        (await db.SysUsers.FirstAsync(x => x.UserCode != "quantri@thu.vn")).PasswordHash = "";
        await db.SaveChangesAsync();
        async Task<List<string>> Accounts() =>
        [
            .. await db.SysUsers.AsNoTracking().OrderBy(u => u.UserCode).Select(u => u.UserCode + u.PasswordHash + u.FlagSysAdmin + u.FlagActive).ToListAsync(),
            .. await db.Agents.AsNoTracking().OrderBy(a => a.Email).Select(a => a.Email + a.PasswordHash + a.IsActive).ToListAsync()
        ];
        var before = await Accounts();
        for (var i = 0; i < 2; i++)
        {
            await Seeder.SeedAsync(db);
            await Seeder.UpsertGlobalAdminsAsync(db, "QuanTri@thu.vn; quantri@thu.vn", "Mk-ban-dau-1", "2026-12-24 00:00:00");
        }

        Assert.Equal(before, await Accounts());
        Assert.True(PasswordHashHelper.Verify("Mk-moi-2", user.PasswordHash));
    }
}
