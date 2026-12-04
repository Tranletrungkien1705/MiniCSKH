using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>Kiểm thử Wave 3: Mst_Customer, CpnCampaign, KB_Post (đủ 4 tầng + guards + partial update + 360/stats).</summary>
public class Wave3Tests
{
    private static async Task<(AppDbContext db, IMstCustomerService cust, ICpnCampaignService cpn, IKbPostService kb, SqliteConnection conn)> NewCtx()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, new MstCustomerService(db), new CpnCampaignService(db), new KbPostService(db), conn);
    }

    [Fact]
    public async Task MstCustomer_Crud_Guards_Search_PartialUpdate_And_360()
    {
        var (db, cust, _, _, conn) = await NewCtx();
        using (conn)
        {
            // Seeded + idempotent re-seed
            await Seeder.SeedAsync(db);
            var seeded = await cust.SearchAsync();
            Assert.Equal(4, seeded.Total);

            // Guard: empty CustomerCode
            var emptyCode = await cust.CreateAsync(new MstCustomer { CustomerCode = " ", CustomerName = "Test" }, "tester");
            Assert.False(emptyCode.Ok);
            Assert.Equal(MstCustomerErr.Customer_EmptyCode, emptyCode.ErrorCode);

            // Guard: invalid Phone regex
            var badPhone = await cust.CreateAsync(new MstCustomer { CustomerCode = "KH9001", CustomerName = "Test", Phone = "abc" }, "tester");
            Assert.False(badPhone.Ok);
            Assert.Equal(MstCustomerErr.Customer_InvalidPhone, badPhone.ErrorCode);

            // Guard: invalid Email regex
            var badEmail = await cust.CreateAsync(new MstCustomer { CustomerCode = "KH9001", CustomerName = "Test", Email = "not-an-email" }, "tester");
            Assert.False(badEmail.Ok);
            Assert.Equal(MstCustomerErr.Customer_InvalidEmail, badEmail.ErrorCode);

            // Guard: duplicate CustomerCode (409)
            var dup = await cust.CreateAsync(new MstCustomer { CustomerCode = "KH0001", CustomerName = "Trùng" }, "tester");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.HttpStatus);
            Assert.Equal(MstCustomerErr.Customer_Existed, dup.ErrorCode);

            // Create valid
            var created = await cust.CreateAsync(new MstCustomer
            {
                CustomerCode = "KH9001",
                CustomerName = "Khách hàng Wave 3",
                Phone = "0909888777",
                Email = "wave3@kh.vn",
                Address = "99 Lý Thường Kiệt, Hà Nội",
                Status = MstCustomerConst.STATUS_ACTIVE
            }, "tester");
            Assert.True(created.Ok);
            Assert.Equal("KH9001", created.Data!.CustomerCode);

            // Partial update MUST NOT wipe Address/Email/Phone
            var upd = await cust.UpdateAsync("KH9001", new MstCustomerUpdateReq(CustomerName: "Khách hàng Wave 3 V2"), "editor");
            Assert.True(upd.Ok);
            Assert.Equal("Khách hàng Wave 3 V2", upd.Data!.CustomerName);
            Assert.Equal("0909888777", upd.Data.Phone);
            Assert.Equal("wave3@kh.vn", upd.Data.Email);
            Assert.Equal("99 Lý Thường Kiệt, Hà Nội", upd.Data.Address);
            Assert.Equal("editor", upd.Data.ModifiedBy);

            // Filter: CustomerCode LIKE, Phone LIKE, Status =, pagination
            var byLike = await cust.SearchAsync(customerCode: "9001", phone: "888777", status: 1, page: 1, pageSize: 10);
            Assert.Equal(1, byLike.Total);
            var inactive = await cust.SearchAsync(status: 0);
            Assert.Equal(1, inactive.Total);

            // Customer 360 for seeded KH0001
            var view360 = await cust.Get360Async("KH0001");
            Assert.NotNull(view360);
            Assert.NotEmpty(view360!.EtTickets);
            Assert.NotEmpty(view360.Calls);
            Assert.NotEmpty(view360.Conversations);

            // Delete + 404
            var del = await cust.DeleteAsync("KH9001");
            Assert.True(del.Ok);
            var delMissing = await cust.DeleteAsync("KH9001");
            Assert.False(delMissing.Ok);
            Assert.Equal(404, delMissing.HttpStatus);
            Assert.Equal(MstCustomerErr.Customer_NotFound, delMissing.ErrorCode);
        }
    }

    [Fact]
    public async Task CpnCampaign_Crud_Guards_Assign_Survey_And_Stats()
    {
        var (db, _, cpn, _, conn) = await NewCtx();
        using (conn)
        {
            var seeded = await cpn.SearchAsync();
            Assert.True(seeded.Total >= 2);

            // Guard: StartDate > EndDate -> Campaign_InvalidDate
            var badDate = await cpn.CreateAsync(new CpnCampaign
            {
                CampaignCode = "CPN_BAD_DATE",
                CampaignName = "Sai ngày",
                StartDate = new DateTime(2026, 12, 20),
                EndDate = new DateTime(2026, 12, 10)
            }, "tester");
            Assert.False(badDate.Ok);
            Assert.Equal(400, badDate.HttpStatus);
            Assert.Equal(CpnCampaignErr.Campaign_InvalidDate, badDate.ErrorCode);

            // Create valid
            var ok = await cpn.CreateAsync(new CpnCampaign
            {
                CampaignCode = "CPN9001",
                CampaignName = "Chiến dịch Wave 3",
                CampaignType = "SURVEY",
                StartDate = new DateTime(2026, 12, 1),
                EndDate = new DateTime(2026, 12, 31),
                Status = CpnCampaignConst.STATUS_RUNNING,
                Description = "Mô tả chiến dịch không bị xóa trắng"
            }, "tester");
            Assert.True(ok.Ok);

            // Partial update MUST NOT wipe Description or CampaignType
            var upd = await cpn.UpdateAsync("CPN9001", new CpnCampaignUpdateReq(CampaignName: "Chiến dịch Wave 3 Updated"), "editor");
            Assert.True(upd.Ok);
            Assert.Equal("Chiến dịch Wave 3 Updated", upd.Data!.CampaignName);
            Assert.Equal("SURVEY", upd.Data.CampaignType);
            Assert.Equal("Mô tả chiến dịch không bị xóa trắng", upd.Data.Description);

            // Guard update invalid date
            var updBadDate = await cpn.UpdateAsync("CPN9001", new CpnCampaignUpdateReq(EndDate: new DateTime(2026, 11, 1)), "editor");
            Assert.False(updBadDate.Ok);
            Assert.Equal(CpnCampaignErr.Campaign_InvalidDate, updBadDate.ErrorCode);

            // Assign customer + agent
            var agent = await db.Agents.OrderBy(a => a.Id).FirstAsync();
            var badAgent = await cpn.AssignCustomerAsync("CPN9001", new CpnAssignCustomerReq("KH0001", AgentCode: "nobody@x.vn"));
            Assert.False(badAgent.Ok);
            Assert.Equal(CpnCampaignErr.Campaign_InvalidAgent, badAgent.ErrorCode);

            var assign = await cpn.AssignCustomerAsync("CPN9001", new CpnAssignCustomerReq("KH0001", AgentCode: agent.Email));
            Assert.True(assign.Ok);
            Assert.Equal("Cửa hàng Minh Anh", assign.Data!.CustomerName);

            // Survey score guard (1..5)
            var badScore = await cpn.RecordSurveyAsync("CPN9001", "KH0001", new CpnSurveyReq(SurveyScore: 6));
            Assert.False(badScore.Ok);
            Assert.Equal(CpnCampaignErr.Campaign_InvalidSurveyScore, badScore.ErrorCode);

            var surveyOk = await cpn.RecordSurveyAsync("CPN9001", "KH0001", new CpnSurveyReq(SurveyScore: 4, SurveyComment: "Tốt"));
            Assert.True(surveyOk.Ok);
            Assert.Equal(CpnCampaignConst.CALL_CONTACTED, surveyOk.Data!.CallStatus);

            var stats = await cpn.GetStatsAsync("CPN9001");
            Assert.True(stats.Ok);
            Assert.Equal(1, stats.Data!.TotalAssigned);
            Assert.Equal(1, stats.Data.SurveyedCount);
            Assert.Equal(4.0, stats.Data.AvgScore);

            // Search filters
            var found = await cpn.SearchAsync(campaignCode: "9001", campaignName: "Updated", status: CpnCampaignConst.STATUS_RUNNING);
            Assert.Equal(1, found.Total);

            // Delete + 404
            var del = await cpn.DeleteAsync("CPN9001");
            Assert.True(del.Ok);
            var missing = await cpn.GetStatsAsync("CPN9001");
            Assert.False(missing.Ok);
            Assert.Equal(404, missing.HttpStatus);
            Assert.Equal(CpnCampaignErr.Campaign_NotFound, missing.ErrorCode);
        }
    }

    [Fact]
    public async Task KbPost_Crud_Guards_Filters_PartialUpdate_And_ViewCount()
    {
        var (_, _, _, kb, conn) = await NewCtx();
        using (conn)
        {
            var seeded = await kb.SearchAsync();
            Assert.Equal(4, seeded.Total);

            // Guard: empty Title
            var emptyTitle = await kb.CreateAsync(new KbPost { Title = "   ", Content = "Body" }, "tester");
            Assert.False(emptyTitle.Ok);
            Assert.Equal(KbPostErr.Kb_EmptyTitle, emptyTitle.ErrorCode);

            // Guard: Title > 250 chars
            var longTitle = await kb.CreateAsync(new KbPost { Title = new string('A', 251), Content = "Body" }, "tester");
            Assert.False(longTitle.Ok);
            Assert.Equal(KbPostErr.Kb_TitleTooLong, longTitle.ErrorCode);

            // Create valid
            var created = await kb.CreateAsync(new KbPost
            {
                PostId = "KB_WAVE3_01",
                Title = "Hướng dẫn tích hợp Webhook CSKH",
                Summary = "Tóm tắt cấu hình webhook",
                Content = "Nội dung chi tiết hướng dẫn webhook",
                CategoryCode = "KY_THUAT",
                IsPublished = false
            }, "tester");
            Assert.True(created.Ok);

            // Duplicate PostId -> 409
            var dup = await kb.CreateAsync(new KbPost { PostId = "KB_WAVE3_01", Title = "Trùng mã" }, "tester");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.HttpStatus);
            Assert.Equal(KbPostErr.Kb_DuplicatePostId, dup.ErrorCode);

            // Partial update MUST NOT wipe Summary, Content, CategoryCode
            var upd = await kb.UpdateAsync("KB_WAVE3_01", new KbPostUpdateReq(Title: "Hướng dẫn Webhook V2"), "editor");
            Assert.True(upd.Ok);
            Assert.Equal("Hướng dẫn Webhook V2", upd.Data!.Title);
            Assert.Equal("Tóm tắt cấu hình webhook", upd.Data.Summary);
            Assert.Equal("Nội dung chi tiết hướng dẫn webhook", upd.Data.Content);
            Assert.Equal("KY_THUAT", upd.Data.CategoryCode);

            // TogglePublish
            var pub = await kb.TogglePublishAsync("KB_WAVE3_01", "editor");
            Assert.True(pub.Ok);
            Assert.True(pub.Data!.IsPublished);

            // GetByPostId increments ViewCount
            var fetched = await kb.GetByPostIdAsync("KB_WAVE3_01", countView: true);
            Assert.NotNull(fetched);
            Assert.Equal(1, fetched!.ViewCount);

            // Filters: Title LIKE, CategoryCode =, IsPublished =
            var filtered = await kb.SearchAsync(title: "Webhook V2", categoryCode: "KY_THUAT", isPublished: true);
            Assert.Equal(1, filtered.Total);

            // Delete + 404 Kb_PostNotFound
            var del = await kb.DeleteAsync("KB_WAVE3_01");
            Assert.True(del.Ok);
            var delMissing = await kb.DeleteAsync("KB_WAVE3_01");
            Assert.False(delMissing.Ok);
            Assert.Equal(404, delMissing.HttpStatus);
            Assert.Equal(KbPostErr.Kb_PostNotFound, delMissing.ErrorCode);
        }
    }
}
