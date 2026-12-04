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

    [Fact]
    public async Task EtTicket_UpdateCustomer_PreservesNullFields_Maps14Cols_AndBlocksClosed()
    {
        var (_, et, _, conn) = await NewCtx();
        using (conn)
        {
            var created = await et.CreateAsync(new EtTicket
            {
                TicketName = "Test UpdateCustomer",
                TicketType = "SUPPORT",
                TicketPriority = "NORMAL",
                CustomerCodeSys = "CUS_W1",
                CustomerName = "Khách Gốc",
                DepartmentCode = "CSKH",
                AgentCode = "ha@cskh.vn",
                TicketDeadline = DateTime.Now.AddHours(4).ToString(SkyCsService.DangThoiGian)
            }, null, null, new EtTicketCustomer
            {
                CustomerCodeSys = "CUS_W1",
                CustomerName = "Khách Gốc",
                CustomerAddress = "123 Lê Lợi",
                ZaloUserFollowerId = "ZFL_99",
                PhoneNoUseService = "0909111222",
                CustomerDateOfBirth = "1995-05-05",
                IdentityPaper = "079095001234",
                IdentityPaperDate = "2021-01-10",
                AccountNumber = "1020304050",
                Remark = "VIP cũ"
            }, "ha@cskh.vn");
            Assert.True(created.Ok);
            var tid = created.Data!.TicketID;

            // Gửi partial update chỉ sửa Email + map 14 cột mới (các 8 trường trên để null)
            var upd = await et.UpdateCustomerAsync(tid, new EtTicketCustomer
            {
                CustomerName = "Khách Gốc Đã Đổi",
                CustomerEmail = "new@kh.vn",
                ZaloUserID = "ZUID_88",
                CustomerAvatarPath = "/img/avt.png",
                PartnerType = "B2B",
                CustomerType = "TOCHUC",
                CustomerGender = "M",
                CustomerPosition = "Giám đốc",
                CustomerGrpCode = "VIP",
                CustomerSourceCode = "ZALO",
                NationCode = "VN",
                ProvinceCode = "HN",
                DistrictCode = "HK",
                WardCode = "TT",
                AreaCode = "NORTH",
                PostalCode = "100000"
            }, "ha@cskh.vn");
            Assert.True(upd.Ok);

            var reloaded = await et.GetByTicketIdAsync(tid);
            var c = reloaded!.Customers.Single();
            // 8 trường không gửi (null) KHÔNG bị wipe
            Assert.Equal("123 Lê Lợi", c.CustomerAddress);
            Assert.Equal("ZFL_99", c.ZaloUserFollowerId);
            Assert.Equal("0909111222", c.PhoneNoUseService);
            Assert.Equal("1995-05-05", c.CustomerDateOfBirth);
            Assert.Equal("079095001234", c.IdentityPaper);
            Assert.Equal("2021-01-10", c.IdentityPaperDate);
            Assert.Equal("1020304050", c.AccountNumber);
            Assert.Equal("VIP cũ", c.Remark);
            // 14 cột mới được map đủ
            Assert.Equal("ZUID_88", c.ZaloUserID);
            Assert.Equal("/img/avt.png", c.CustomerAvatarPath);
            Assert.Equal("B2B", c.PartnerType);
            Assert.Equal("TOCHUC", c.CustomerType);
            Assert.Equal("M", c.CustomerGender);
            Assert.Equal("Giám đốc", c.CustomerPosition);
            Assert.Equal("VIP", c.CustomerGrpCode);
            Assert.Equal("ZALO", c.CustomerSourceCode);
            Assert.Equal("VN", c.NationCode);
            Assert.Equal("HN", c.ProvinceCode);
            Assert.Equal("HK", c.DistrictCode);
            Assert.Equal("TT", c.WardCode);
            Assert.Equal("NORTH", c.AreaCode);
            Assert.Equal("100000", c.PostalCode);

            // Chặn sửa KH khi phiếu CLOSED
            await et.ChangeStatusAsync(tid, EtTicketConst.STATUS_CLOSED, null, "ha@cskh.vn");
            var blocked = await et.UpdateCustomerAsync(tid, new EtTicketCustomer { CustomerName = "Đổi lúc đóng" }, "ha@cskh.vn");
            Assert.False(blocked.Ok);
            Assert.Equal(EtTicketErr.ET_Ticket_UpdateCustomer_InvalidTicketStatus, blocked.ErrorCode);
        }
    }

    [Fact]
    public async Task EtTicket_Merge_Split_Guards_AttachMessageAutoId_FollowerSummary_And_ExactSearch()
    {
        var (_, et, _, conn) = await NewCtx();
        using (conn)
        {
            var dl = DateTime.Now.AddHours(8).ToString(SkyCsService.DangThoiGian);
            var t1 = (await et.CreateAsync(new EtTicket
            {
                TicketName = "Phiếu gốc A",
                TicketType = "SUPPORT",
                TicketCustomType = "VIP_SUP",
                TicketSource = "HOTLINE",
                TicketPriority = "NORMAL",
                CustomerCodeSys = "CUS_SAME",
                ProcessCode = "PROC_01",
                ProcessType = "AUTO",
                AccountNumber = "ACC_888",
                DepartmentCode = "CSKH",
                AgentCode = "ha@cskh.vn",
                TicketDeadline = dl
            }, [
                new EtTicketFollower { AgentCode = "ORG_HN", AgentName = "CN Hà Nội", FollowType = EtTicketConst.FOLLOW_ORG },
                new EtTicketFollower { AgentCode = "TECH", AgentName = "Phòng Kỹ thuật", FollowType = EtTicketConst.FOLLOW_DEPT }
            ], null, new EtTicketCustomer { CustomerCodeSys = "CUS_SAME", CustomerName = "KH Chung", CustomerAddress = "99 Cầu Giấy" }, "ha@cskh.vn")).Data!;

            // Verify ListOrgFollow / QtyOrgFollow / ListDepartmentFollow / QtyDepartmentFollow ở CreateAsync
            Assert.Equal("ORG_HN", t1.ListOrgFollow);
            Assert.Equal(1, t1.QtyOrgFollow);
            Assert.Equal("TECH", t1.ListDepartmentFollow);
            Assert.Equal(1, t1.QtyDepartmentFollow);

            // Search exact =
            var exactHit = await et.SearchAsync(new EtTicketSearchFilter { TicketType = "SUPPORT", TicketCustomType = "VIP_SUP", DepartmentCode = "CSKH" });
            Assert.Contains(exactHit, x => x.TicketID == t1.TicketID);
            var partialMiss = await et.SearchAsync(new EtTicketSearchFilter { TicketType = "SUP", DepartmentCode = "CS" });
            Assert.DoesNotContain(partialMiss, x => x.TicketID == t1.TicketID);

            // Thêm message + attach file gắn MessageAutoId
            var msg = (await et.AddMessageAsync(t1.TicketID, new EtTicketMessage { ConvMessageType = "EMAIL", Detail = "Gửi kèm ảnh lỗi" }, "ha@cskh.vn")).Data!;
            var fl = (await et.AddAttachFileAsync(t1.TicketID, new EtTicketAttachFile { FileName = "err.png", MessageAutoId = msg.Id }, "ha@cskh.vn")).Data!;
            Assert.Equal(msg.Id, fl.MessageAutoId);

            // Split chuyển Message + AttachFile theo MessageAutoId + copy ProcessCode & EtTicketCustomer
            var sp = await et.SplitAsync(t1.TicketID, [msg.Id], "Phiếu tách có tệp", "ha@cskh.vn");
            Assert.True(sp.Ok);
            var child = sp.Data!;
            Assert.Equal("PROC_01", child.ProcessCode);
            Assert.Equal("ACC_888", child.AccountNumber);
            Assert.Single(child.AttachFiles);
            Assert.Equal("err.png", child.AttachFiles[0].FileName);
            Assert.Equal("99 Cầu Giấy", child.Customers.First().CustomerAddress);

            // Merge chặn khác CustomerCodeSys
            var tDiff = (await et.CreateAsync(new EtTicket
            {
                TicketName = "Phiếu khác KH", TicketType = "SUPPORT", TicketPriority = "NORMAL",
                CustomerCodeSys = "CUS_OTHER", DepartmentCode = "CSKH", AgentCode = "ha@cskh.vn", TicketDeadline = dl
            }, null, null, null, "ha@cskh.vn")).Data!;
            var mergeDiff = await et.MergeAsync(t1.TicketID, [tDiff.TicketID], "ha@cskh.vn");
            Assert.False(mergeDiff.Ok);
            Assert.Equal(EtTicketErr.ET_Ticket_Merge_InvalidCustomerCodeSysMerge, mergeDiff.ErrorCode);

            // Merge thành công cùng CustomerCodeSys + re-index AttachFile.Idx + cập nhật Description/MsgDTime
            await et.AddAttachFileAsync(t1.TicketID, new EtTicketAttachFile { FileName = "root-1.pdf" }, "ha@cskh.vn");
            var mergeOk = await et.MergeAsync(t1.TicketID, [child.TicketID], "ha@cskh.vn");
            Assert.True(mergeOk.Ok);
            Assert.Equal(2, mergeOk.Data!.AttachFiles.Count);
            Assert.Equal([1, 2], mergeOk.Data.AttachFiles.Select(a => a.Idx).ToArray());
            Assert.Contains("Đã gộp 1 phiếu", mergeOk.Data.Description);

            // Guard CLOSED không cho Merge & không cho Split
            await et.ChangeStatusAsync(t1.TicketID, EtTicketConst.STATUS_CLOSED, null, "ha@cskh.vn");
            var mergeClosed = await et.MergeAsync(t1.TicketID, [tDiff.TicketID], "ha@cskh.vn");
            Assert.False(mergeClosed.Ok);
            Assert.Equal(EtTicketErr.ET_Ticket_Merge_InvalidTicketStatus, mergeClosed.ErrorCode);

            var splitClosed = await et.SplitAsync(t1.TicketID, [msg.Id], "Không được tách", "ha@cskh.vn");
            Assert.False(splitClosed.Ok);
            Assert.Equal(EtTicketErr.ET_Ticket_Split_InvalidTicketStatus, splitClosed.ErrorCode);
        }
    }

    [Fact]
    public async Task Conversation_MaxResponseTime_ConvFollowAutoSync_ConvMerge_And_QuickUpdate()
    {
        var (db, _, sky, conn) = await NewCtx();
        using (conn)
        {
            var agents = await db.Agents.OrderBy(a => a.Id).ToListAsync();
            var a1 = agents[0];
            var a2 = agents[1];

            // 1. ConvSaveAsync tự động thêm ConvFollow cho Creator & PIC, map BizHourId/WorkflowId
            var save = await sky.ConvSaveAsync(new Conversation
            {
                Title = "Hội thoại test Wave2",
                StatusId = ConvConst.STATUS_OPEN,
                PriorityId = ConvConst.PRIORITY_NORMAL,
                ChannelId = ConvConst.CHANNEL_CHAT,
                SourceId = ConvConst.SOURCE_OTHER,
                PicId = a2.Id,
                BizHourId = 1,
                WorkflowId = 77,
                Deadline = DateTime.Now.AddHours(5).ToString(SkyCsService.DangThoiGian),
                Customer = new CsCustomer { Name = "KH Test Conv", Email = "kh@test.vn" }
            }, a1.Id);
            Assert.True(save.ok);
            var conv = await sky.ConvDetailAsync(save.id);
            Assert.Equal(1, conv!.BizHourId);
            Assert.Equal(77, conv.WorkflowId);
            Assert.Contains(conv.Followers, f => f.UserId == a1.Id);
            Assert.Contains(conv.Followers, f => f.UserId == a2.Id);

            // 2. MaxResponseTime tính từ tin nhắn khách GẦN NHẤT chưa được trả lời
            var mCust1 = new ConvMessage
            {
                ConvId = conv.Id, ChannelId = conv.ChannelId, MessageType = "TEXT", SenderType = "CUSTOMER",
                SenderId = conv.CustomerId, SenderName = "KH", Body = "Tin đầu rất lâu", IsRead = false,
                CreatedAt = DateTime.Now.AddMinutes(-120)
            };
            db.ConvMessages.Add(mCust1);
            await db.SaveChangesAsync();
            // Agent trả lời lần 1
            await sky.ConvAddMessageAsync(conv.Id, new ConvMessage { SenderType = "AGENT", Body = "Phản hồi lần 1" }, a1.Id);
            // Khách nhắn lại 2 tin: -40 phút và -5 phút
            db.ConvMessages.AddRange(
                new ConvMessage { ConvId = conv.Id, ChannelId = conv.ChannelId, MessageType = "TEXT", SenderType = "CUSTOMER", SenderId = conv.CustomerId, SenderName = "KH", Body = "Hỏi tiếp", IsRead = false, CreatedAt = DateTime.Now.AddMinutes(-40) },
                new ConvMessage { ConvId = conv.Id, ChannelId = conv.ChannelId, MessageType = "TEXT", SenderType = "CUSTOMER", SenderId = conv.CustomerId, SenderName = "KH", Body = "Tin gần nhất", IsRead = false, CreatedAt = DateTime.Now.AddMinutes(-5) }
            );
            await db.SaveChangesAsync();
            // Reset MaxResponseTime tạm về 0 để đo riêng lần phản hồi 2
            var cTrack = await db.Conversations.FirstAsync(c => c.Id == conv.Id);
            cTrack.MaxResponseTime = 0;
            await db.SaveChangesAsync();
            await sky.ConvAddMessageAsync(conv.Id, new ConvMessage { SenderType = "AGENT", Body = "Phản hồi lần 2" }, a1.Id);
            var afterR2 = await sky.ConvDetailAsync(conv.Id);
            Assert.InRange(afterR2!.MaxResponseTime, 4, 7); // ~5 phút từ tin khách gần nhất, KHÔNG phải 120 phút!

            // 3. ConvQuickUpdateAsync validate ID & xóa ResolveDTime khi reopen về OPEN
            var badStatus = await sky.ConvQuickUpdateAsync(conv.Id, 9999, null, null, null, null, null, a1.Id);
            Assert.False(badStatus.ok);
            Assert.Equal(400, badStatus.httpStatus);

            await sky.ConvQuickUpdateAsync(conv.Id, ConvConst.STATUS_RESOLVED, null, null, null, null, null, a1.Id);
            var resolved = await sky.ConvDetailAsync(conv.Id);
            Assert.False(string.IsNullOrWhiteSpace(resolved!.ResolveDTime));

            await sky.ConvQuickUpdateAsync(conv.Id, ConvConst.STATUS_OPEN, null, null, null, null, null, a1.Id);
            var reopened = await sky.ConvDetailAsync(conv.Id);
            Assert.Null(reopened!.ResolveDTime);

            // 4. ConvMergeAsync cập nhật LastMessageId, LastMessageSumary, UnreadCount & chặn CLOSED
            var srcSave = await sky.ConvSaveAsync(new Conversation
            {
                Title = "Hội thoại nguồn",
                StatusId = ConvConst.STATUS_OPEN,
                PriorityId = ConvConst.PRIORITY_NORMAL,
                ChannelId = ConvConst.CHANNEL_CHAT,
                SourceId = ConvConst.SOURCE_OTHER,
                PicId = a1.Id,
                Deadline = DateTime.Now.AddHours(5).ToString(SkyCsService.DangThoiGian),
                Customer = new CsCustomer { Name = "KH Nguồn" }
            }, a1.Id);
            await sky.ConvAddMessageAsync(srcSave.id, new ConvMessage { SenderType = "CUSTOMER", Body = "Tin chưa đọc từ nguồn" }, a1.Id);

            var mergeRes = await sky.ConvMergeAsync(conv.Id, srcSave.id, a1.Id);
            Assert.True(mergeRes.ok);
            var targetAfter = await sky.ConvDetailAsync(conv.Id);
            Assert.True(targetAfter!.UnreadCount >= 1);
            Assert.Equal("Tin chưa đọc từ nguồn", targetAfter.LastMessageSumary);
            Assert.True(targetAfter.LastMessageId > 0);

            // Thử gộp lại hội thoại nguồn đã CLOSED -> bị chặn
            var mergeClosed = await sky.ConvMergeAsync(conv.Id, srcSave.id, a1.Id);
            Assert.False(mergeClosed.ok);
            Assert.Equal(400, mergeClosed.httpStatus);
        }
    }
}
