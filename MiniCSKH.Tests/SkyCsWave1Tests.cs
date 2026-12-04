using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>Kiểm thử Wave 1: vá bẫy #28 (ConvLookups), eTicket V20 (ETTicketController), Hội thoại &amp; Chat (ConversationController/ChatController).</summary>
public class SkyCsWave1Tests
{
    private static async Task<(AppDbContext db, IEtTicketService et, ISkyCsService sky, SqliteConnection conn)> NewCtx()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, new EtTicketService(db), new SkyCsService(db), conn);
    }

    [Fact]
    public async Task MigrateSqliteAuto_UpgradesLegacyDb_WithoutConvLookupsCrash()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            // Giả lập DB SQLite cũ CHỈ có bảng Orgs + Agents (KHÔNG có ConvLookups / EtTickets / ConvMessages)
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = """
                    CREATE TABLE "Orgs" ("Id" TEXT NOT NULL PRIMARY KEY, "Name" TEXT NOT NULL, "ApiKey" TEXT NOT NULL, "CreatedAt" TEXT NOT NULL);
                    CREATE TABLE "Agents" ("Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, "OrgId" TEXT NOT NULL, "Name" TEXT NOT NULL, "Email" TEXT NOT NULL, "IsActive" INTEGER NOT NULL);
                    """;
                cmd.ExecuteNonQuery();
            }

            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });

            // Lần 1: nâng cấp từ DB cũ → không crash "no such table: ConvLookups"
            await Seeder.SeedAsync(db);
            Assert.True(await db.ConvLookups.AnyAsync());
            Assert.True(await db.EtTickets.AnyAsync());
            Assert.True(await db.ConvMessages.AnyAsync());

            // Lần 2 (idempotent restart): chạy lại không trùng, không lỗi
            int lookupsBefore = await db.ConvLookups.CountAsync();
            int etBefore = await db.EtTickets.CountAsync();
            await Seeder.SeedAsync(db);
            Assert.Equal(lookupsBefore, await db.ConvLookups.CountAsync());
            Assert.Equal(etBefore, await db.EtTickets.CountAsync());
        }
    }

    [Fact]
    public async Task EtTicket_Guards_ReturnCanonicalErrorCodes()
    {
        var (_, et, _, conn) = await NewCtx();
        using (conn)
        {
            var r1 = await et.CreateAsync(new EtTicket { TicketType = "SUPPORT" }, null, null, null, "tester");
            Assert.False(r1.Ok);
            Assert.Equal(400, r1.HttpStatus);
            Assert.Equal(EtTicketErr.InvalidCustomerCodeSys, r1.ErrorCode);

            var r2 = await et.GetByTicketIdAsync("ET_KHONG_TON_TAI");
            Assert.Null(r2);

            var r3 = await et.CreateByEuAsync(new EtTicketCreateByEuReq("KH A", "SUPPORT", "Test", null, null, null, "123", null, null));
            Assert.False(r3.Ok);
            Assert.Equal(400, r3.HttpStatus);
            Assert.Equal(EtTicketErr.CreateByEU_MSTInvalid, r3.ErrorCode);

            var first = (await et.SearchAsync(new EtTicketSearchFilter())).First();
            var calc = await et.CalcProcessTimeAsync(first.TicketID, 999999);
            Assert.False(calc.Ok);
            Assert.Equal(400, calc.HttpStatus);
            Assert.Equal(EtTicketErr.CalcProcessTime_InvalidSLAID, calc.ErrorCode);
        }
    }

    [Fact]
    public async Task EtTicket_FullLifecycle_Create_UpdateTransfer_Message_Merge_Split_ClosedGuard()
    {
        var (_, et, _, conn) = await NewCtx();
        using (conn)
        {
            var c1 = await et.CreateAsync(new EtTicket
            {
                TicketName = "Lỗi kết nối máy in hóa đơn",
                TicketType = "INCIDENT",
                TicketPriority = "HIGH",
                CustomerCodeSys = "CUS_9001",
                CustomerName = "Siêu thị X",
                DepartmentCode = "CSKH",
                AgentCode = "ha@cskh.vn",
                TicketDeadline = DateTime.Now.AddHours(6).ToString(SkyCsService.DangThoiGian),
                Tags = "máy in,gấp"
            }, [new EtTicketFollower { AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh" }], null, null, "ha@cskh.vn");

            Assert.True(c1.Ok);
            var tid1 = c1.Data!.TicketID;

            // Chuyển phòng ban + Agent → ghi *Previous
            var upd = await et.UpdateAsync(tid1, new EtTicketUpdateReq(
                null, null, "PROCESSING", null, null, "URGENT", null, null, null,
                "TECH", "Kỹ thuật", "minh@cskh.vn", "Trần Văn Minh", null, null, null, null, null, null, null, null, null, null), "ha@cskh.vn");
            Assert.True(upd.Ok);
            Assert.Equal("CSKH", upd.Data!.DepartmentCodePrevious);
            Assert.Equal("ha@cskh.vn", upd.Data.AgentCodePrevious);

            // Thêm tin nhắn agent → tính FirstResTime & có thể tách
            var m = await et.AddMessageAsync(tid1, new EtTicketMessage { ConvMessageType = "NOTE", Detail = "Đã kiểm tra driver in." }, "minh@cskh.vn");
            Assert.True(m.Ok);
            var afterMsg = await et.GetByTicketIdAsync(tid1);
            Assert.True(afterMsg!.FirstResTime >= 1);

            // Tách tin nhắn sang phiếu mới
            var sp = await et.SplitAsync(tid1, [m.Data!.Id], "Phiếu tách driver in", "minh@cskh.vn");
            Assert.True(sp.Ok);
            var tid2 = sp.Data!.TicketID;
            Assert.NotEqual(tid1, tid2);

            // Gộp ngược tid2 vào tid1
            var mg = await et.MergeAsync(tid1, [tid2], "minh@cskh.vn");
            Assert.True(mg.Ok);
            var closedSrc = await et.GetByTicketIdAsync(tid2);
            Assert.Equal(EtTicketConst.STATUS_CLOSED, closedSrc!.TicketStatus);

            // Guard không cho xóa phiếu CLOSED nếu force=false
            var delBlocked = await et.DeleteAsync(tid2, force: false);
            Assert.False(delBlocked.Ok);
            Assert.Equal(EtTicketErr.DeleteClosedBlocked, delBlocked.ErrorCode);
        }
    }

    [Fact]
    public async Task Conversation_Chat_Messages_Followers_Merge()
    {
        var (db, _, sky, conn) = await NewCtx();
        using (conn)
        {
            var agent = await db.Agents.OrderBy(a => a.Id).FirstAsync();
            var conv = await db.Conversations.OrderBy(c => c.Id).FirstAsync();

            // Khách nhắn → UnreadCount tăng
            var mCust = await sky.ConvAddMessageAsync(conv.Id, new ConvMessage { SenderType = "CUSTOMER", Body = "Alo shop kiểm tra giúp em!" }, agent.Id);
            Assert.True(mCust.ok);
            var d1 = await sky.ConvDetailAsync(conv.Id);
            Assert.True(d1!.UnreadCount >= 1);

            // Agent phản hồi → UnreadCount về 0 + cập nhật LastMessageSumary
            var mAg = await sky.ConvAddMessageAsync(conv.Id, new ConvMessage { SenderType = "AGENT", Body = "Dạ em đã xử lý xong ạ." }, agent.Id);
            Assert.True(mAg.ok);
            var d2 = await sky.ConvDetailAsync(conv.Id);
            Assert.Equal(0, d2!.UnreadCount);
            Assert.Contains("đã xử lý xong", d2.LastMessageSumary);

            // Follower
            var fl = await sky.ConvAddFollowerAsync(conv.Id, agent.Id);
            Assert.True(fl.ok);
            var d3 = await sky.ConvDetailAsync(conv.Id);
            Assert.Contains(d3!.Followers, f => f.UserId == agent.Id);
        }
    }
}
