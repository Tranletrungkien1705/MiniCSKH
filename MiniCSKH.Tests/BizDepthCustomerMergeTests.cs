using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

public sealed class BizDepthCustomerMergeTests
{
    private static async Task<(AppDbContext db, MstCustomerService svc, SqliteConnection conn)> CreateDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, new MstCustomerService(db), conn);
    }

    [Fact]
    public async Task DetectDuplicates_NormalizesPhoneAndVietnameseName()
    {
        var (db, svc, conn) = await CreateDbAsync();
        await using var _ = conn;

        await svc.CreateAsync(new MstCustomer
        {
            CustomerCode = "KH_DUP_A",
            CustomerName = "Nguyễn Hoàng Nam",
            Phone = "0905112233",
            Email = "nam.nguyen@vietcorp.vn"
        }, "tester");

        await svc.CreateAsync(new MstCustomer
        {
            CustomerCode = "KH_DUP_B",
            CustomerName = "Nguyen Hoang Nam",
            Phone = "+84 905 112 233",
            Email = "nam.personal@gmail.com"
        }, "tester");

        var res = await svc.DetectDuplicatesAsync("KH_DUP", 80);
        Assert.Single(res.Items);
        Assert.True(res.Items[0].MatchScore >= 98);
        Assert.Equal("0905112233", res.Items[0].NormalizedPhone);
    }

    [Fact]
    public async Task MergeCustomers_RelinksEticketsConversationsCalls_AndWritesMergeAuditRecord()
    {
        var (db, svc, conn) = await CreateDbAsync();
        await using var _ = conn;

        var winRes = await svc.CreateAsync(new MstCustomer
        {
            CustomerCode = "KH_WIN_01",
            CustomerName = "Công ty TNHH An Phát",
            Phone = "0911222333",
            Email = "info@anphat.vn",
            Address = "Hà Nội"
        }, "tester");
        var loseRes = await svc.CreateAsync(new MstCustomer
        {
            CustomerCode = "KH_LOSE_02",
            CustomerName = "Cty An Phat",
            Phone = "84911222333",
            Email = "",
            Address = "18 Phạm Hùng, Nam Từ Liêm, Hà Nội"
        }, "tester");

        Assert.True(winRes.Ok);
        Assert.True(loseRes.Ok);

        // Attach eTicket, Conversation (via CsCustomer), and CallLog to loser
        db.EtTickets.Add(new EtTicket
        {
            TicketID = "ET-RELINK-01",
            TicketName = "Yêu cầu bảo hành",
            TicketType = "SUPPORT",
            TicketPriority = "HIGH",
            TicketStatus = "OPEN",
            CustomerCodeSys = "KH_LOSE_02",
            CustomerCode = "KH_LOSE_02",
            CustomerName = "Cty An Phat",
            CustomerPhoneNo = "84911222333",
            DepartmentCode = "CSKH",
            AgentCode = "ha@cskh.vn",
            TicketDeadline = "2026-12-30 17:00",
            CreateDTimeUTC = DateTime.UtcNow.ToString("O")
        });

        var loseCs = new CsCustomer
        {
            Code = "KH_LOSE_02",
            Name = "Cty An Phat",
            PhoneNo = "84911222333"
        };
        db.CsCustomers.Add(loseCs);
        await db.SaveChangesAsync();

        db.Conversations.Add(new Conversation
        {
            CustomerId = loseCs.Id,
            CustomerName = "Cty An Phat",
            Title = "Chat Zalo hỗ trợ",
            StatusId = ConvConst.STATUS_OPEN,
            PriorityId = ConvConst.PRIORITY_HIGH,
            ChannelId = ConvConst.CHANNEL_ZALO
        });

        db.Calls.Add(new CallLog
        {
            Direction = CallDirection.Inbound,
            PhoneNumber = "84911222333",
            CustomerName = "Cty An Phat",
            DurationSeconds = 95,
            Outcome = CallOutcome.Answered
        });
        await db.SaveChangesAsync();

        var mergeRes = await svc.MergeCustomersAsync(new CustomerMergeRequest(
            WinnerCustomerCode: "KH_WIN_01",
            LoserCustomerCode: "KH_LOSE_02",
            FieldChoices: new Dictionary<string, string>
            {
                ["address"] = "loser"
            },
            Note: "Gộp kiểm thử relink FK"), "admin@cskh.vn");

        Assert.True(mergeRes.Ok, mergeRes.Message);
        Assert.NotNull(mergeRes.RelinkSummary);
        Assert.Equal(1, mergeRes.RelinkSummary!.EticketsRelinked);
        Assert.Equal(1, mergeRes.RelinkSummary.ConversationsRelinked);
        Assert.Equal(1, mergeRes.RelinkSummary.CallsRelinked);
        Assert.Equal("18 Phạm Hùng, Nam Từ Liêm, Hà Nội", mergeRes.Winner!.Address);
        Assert.Equal(MstCustomerConst.STATUS_INACTIVE, mergeRes.Loser!.Status);

        var relinkedEt = await db.EtTickets.AsNoTracking().FirstAsync(t => t.TicketID == "ET-RELINK-01");
        Assert.Equal("KH_WIN_01", relinkedEt.CustomerCode);
        Assert.Equal("KH_WIN_01", relinkedEt.CustomerCodeSys);
        Assert.Equal("Công ty TNHH An Phát", relinkedEt.CustomerName);

        var relinkedConv = await db.Conversations.AsNoTracking().FirstAsync(c => c.Title == "Chat Zalo hỗ trợ");
        Assert.Equal("Công ty TNHH An Phát", relinkedConv.CustomerName);
        Assert.NotEqual(loseCs.Id, relinkedConv.CustomerId);

        var relinkedCall = await db.Calls.AsNoTracking().FirstAsync(c => c.PhoneNumber == "84911222333");
        Assert.Equal("Công ty TNHH An Phát", relinkedCall.CustomerName);

        var audits = await svc.GetMergeAuditsAsync(10);
        Assert.Single(audits);
        Assert.Equal("KH_WIN_01", audits[0].WinnerCode);
        Assert.Equal("KH_LOSE_02", audits[0].LoserCode);
    }

    [Fact]
    public async Task EnrichCustomer_SupportsNumericIdAndCode_AndPersistsHistory()
    {
        var (db, svc, conn) = await CreateDbAsync();
        await using var _ = conn;

        var c = await db.MstCustomers.FirstAsync(x => x.CustomerCode == "KH0002");
        var resById = await svc.EnrichCustomerAsync(c.Id.ToString(), new EnrichCustomerRequest(
            CompanyName: "Công ty Cổ phần ABC",
            TaxCode: "0109988776",
            Industry: "Bán lẻ & Dịch vụ"), "admin@cskh.vn");

        Assert.True(resById.Ok);
        Assert.Equal("0109988776", resById.Enrichment!.TaxCode);
        Assert.Equal("Công ty Cổ phần ABC", resById.Enrichment.CompanyName);
        Assert.Contains(await db.MstCustomerHists.AsNoTracking().ToListAsync(), h => h.CustomerCodeSys == "KH0002");
    }
}
