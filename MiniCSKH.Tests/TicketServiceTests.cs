using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>Test CSKH: tạo ticket (mã + New), gán agent, chuyển trạng thái Resolved (đóng), thêm comment, dashboard.</summary>
public class TicketServiceTests
{
    private static async Task<(AppDbContext db, ITicketService svc, SqliteConnection conn)> NewSvc()
    {
        var conn = new SqliteConnection("DataSource=:memory:"); conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        await Seeder.SeedAsync(db);   // nạp agents/categories/KB mẫu
        return (db, new TicketService(db), conn);
    }

    private static Ticket New(string subject = "Không đăng nhập được")
        => new() { Subject = subject, CustomerName = "KH A", CustomerPhone = "0900", Priority = TicketPriority.High };

    [Fact]
    public async Task Create_StartsNew_WithCode()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            var id = await svc.CreateAsync(New());
            var t = await svc.GetAsync(id);
            Assert.Equal(TicketStatus.New, t!.Status);
            Assert.False(string.IsNullOrEmpty(t.Code));
        }
    }

    [Fact]
    public async Task Assign_SetsAgent()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            var agent = await db.Agents.FirstAsync();
            var id = await svc.CreateAsync(New());
            await svc.AssignAsync(id, agent.Id);
            Assert.Equal(agent.Id, (await svc.GetAsync(id))!.AssignedAgentId);
        }
    }

    [Fact]
    public async Task ChangeStatus_Resolved_ClosesTicket()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            var id = await svc.CreateAsync(New());
            await svc.ChangeStatusAsync(id, TicketStatus.Resolved);
            var t = await svc.GetAsync(id);
            Assert.Equal(TicketStatus.Resolved, t!.Status);
            Assert.False(t.IsOpen);
        }
    }

    [Fact]
    public async Task AddComment_AppendsComment()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            var id = await svc.CreateAsync(New());
            await svc.AddCommentAsync(id, "Agent", "Đã kiểm tra", true);
            var cmts = (await svc.GetAsync(id))!.Comments;
            Assert.Contains(cmts, c => c.Body == "Đã kiểm tra");   // ngoài comment hệ thống lúc tạo
        }
    }

    [Fact]
    public async Task Dashboard_CountsOpen()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            var openBefore = (await svc.DashboardAsync()).Open;
            await svc.CreateAsync(New());
            Assert.Equal(openBefore + 1, (await svc.DashboardAsync()).Open);
        }
    }

    [Fact]
    public async Task LogCall_And_Stats()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            await svc.LogCallAsync(new CallLog { Direction = CallDirection.Inbound, Outcome = CallOutcome.Missed, PhoneNumber = "0900", DurationSeconds = 0 });
            var (today, missed, _) = await svc.CallStatsAsync();
            Assert.True(today >= 1);
            Assert.True(missed >= 1);
        }
    }

    [Fact]
    public async Task Search_IsCaseInsensitive_And_EscapesWildcards()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            await svc.CreateAsync(new Ticket
            {
                Subject = "Lỗi ThanhToan_100% khẩn cấp",
                CustomerName = "Công ty Alpha",
                CustomerPhone = "0909111222"
            });
            await svc.CreateAsync(new Ticket
            {
                Subject = "Hỏi đáp bình thường",
                CustomerName = "Khách Beta",
                CustomerPhone = "0909333444"
            });

            var foundLower = await svc.ListAsync(null, null, null, "thanhtoan");
            Assert.Single(foundLower);
            Assert.Contains("ThanhToan_100%", foundLower[0].Subject);

            // Ký tự % và _ phải được escape, không match bừa tất cả ticket
            var foundPercent = await svc.ListAsync(null, null, null, "100%");
            Assert.Single(foundPercent);
            var foundPercentOnly = await svc.ListAsync(null, null, null, "%");
            Assert.Single(foundPercentOnly);
            var foundUnderscoreOnly = await svc.ListAsync(null, null, null, "_");
            Assert.Single(foundUnderscoreOnly);
        }
    }

    [Fact]
    public async Task InternalNote_IsNotFirstResponse_AndReopenClearsResolvedTime()
    {
        var (_, svc, conn) = await NewSvc(); using (conn)
        {
            var id = await svc.CreateAsync(New());
            await svc.AddCommentAsync(id, "NV", "ghi chú nội bộ", isInternal: true);
            Assert.Null((await svc.GetAsync(id))!.FirstResponseAt);
            await svc.ChangeStatusAsync(id, TicketStatus.Resolved);
            await svc.ChangeStatusAsync(id, TicketStatus.InProgress);
            Assert.Null((await svc.GetAsync(id))!.ResolvedAt);
        }
    }

    [Fact]
    public async Task NewAndEditedRecords_StayInSessionOrg()
    {
        var (db, svc, conn) = await NewSvc(); using (conn)
        {
            var other = Guid.NewGuid();
            var t = New(); t.OrgId = other;
            var id = await svc.CreateAsync(t);
            var saved = await db.Tickets.FirstAsync(x => x.Id == id);
            Assert.Equal(TenantContext.DefaultOrgId, saved.OrgId);
            saved.OrgId = other; await db.SaveChangesAsync();
            Assert.Equal(TenantContext.DefaultOrgId, (await db.Tickets.AsNoTracking().FirstAsync(x => x.Id == id)).OrgId);
        }
    }
}
