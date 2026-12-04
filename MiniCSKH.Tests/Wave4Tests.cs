using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 4 (Mst_Tag, Mst_Department, Notification) + xác nhận logic các điểm vá Audit Wave 3 & MigrateSqliteAuto.
/// </summary>
public class Wave4Tests
{
    private static async Task<(AppDbContext db, IMstTagService tagSvc, IMstDepartmentService deptSvc, INotificationService ntfSvc, SqliteConnection conn)> NewCtx()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, new MstTagService(db), new MstDepartmentService(db), new NotificationService(db), conn);
    }

    [Fact]
    public async Task MstTag_Crud_Guards_Filters_And_PartialUpdate()
    {
        var (db, tagSvc, _, _, conn) = await NewCtx();
        using (conn)
        {
            await Seeder.SeedAsync(db);
            var seeded = await tagSvc.SearchAsync();
            Assert.Equal(5, seeded.Total);

            // Guard: empty TagCode / empty TagName / invalid Color
            var emptyCode = await tagSvc.CreateAsync(new MstTag { TagCode = "  ", TagName = "Test" }, "tester");
            Assert.False(emptyCode.Ok);
            Assert.Equal(MstTagErr.Mst_Tag_Create_InvalidTagID, emptyCode.ErrorCode);

            var emptyName = await tagSvc.CreateAsync(new MstTag { TagCode = "NEW_TAG", TagName = " " }, "tester");
            Assert.False(emptyName.Ok);
            Assert.Equal(MstTagErr.Mst_Tag_Create_InvalidTagName, emptyName.ErrorCode);

            var badColor = await tagSvc.CreateAsync(new MstTag { TagCode = "NEW_TAG", TagName = "Test", Color = "not-hex" }, "tester");
            Assert.False(badColor.Ok);
            Assert.Equal(MstTagErr.Mst_Tag_Create_InvalidInput, badColor.ErrorCode);

            // Guard: duplicate TagCode -> 409
            var dup = await tagSvc.CreateAsync(new MstTag { TagCode = "VIP", TagName = "Trùng" }, "tester");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.HttpStatus);
            Assert.Equal(MstTagErr.Mst_Tag_CheckDB_TagIDExist, dup.ErrorCode);

            // Create valid
            var created = await tagSvc.CreateAsync(new MstTag
            {
                TagCode = "BH_24H",
                TagName = "Bảo hành siêu tốc 24h",
                TagType = "ETICKET",
                Color = "#059669",
                Desc = "Mô tả không bị xóa trắng",
                Status = MstTagConst.STATUS_ACTIVE,
                NNTCode = "NNT_001"
            }, "tester");
            Assert.True(created.Ok);

            // Partial update MUST NOT wipe TagType, Color, Desc, NNTCode
            var upd = await tagSvc.UpdateAsync("BH_24H", new MstTagUpdateReq(TagName: "Bảo hành 24h V2"), "editor");
            Assert.True(upd.Ok);
            Assert.Equal("Bảo hành 24h V2", upd.Data!.TagName);
            Assert.Equal("ETICKET", upd.Data.TagType);
            Assert.Equal("#059669", upd.Data.Color);
            Assert.Equal("Mô tả không bị xóa trắng", upd.Data.Desc);
            Assert.Equal("NNT_001", upd.Data.NNTCode);
            Assert.Equal("editor", upd.Data.ModifiedBy);

            // Exact = for TagCode, TagType, Status; LIKE for TagName
            Assert.Equal(0, (await tagSvc.SearchAsync(tagCode: "BH_")).Total);
            Assert.Equal(1, (await tagSvc.SearchAsync(tagCode: "BH_24H", tagName: "siêu tốc", tagType: "ETICKET", status: 1)).Total == 0
                ? (await tagSvc.SearchAsync(tagCode: "BH_24H", tagName: "24h V2", tagType: "ETICKET", status: 1)).Total
                : 0);

            // Delete + 404
            var del = await tagSvc.DeleteAsync("BH_24H");
            Assert.True(del.Ok);
            var delMissing = await tagSvc.DeleteAsync("BH_24H");
            Assert.False(delMissing.Ok);
            Assert.Equal(404, delMissing.HttpStatus);
            Assert.Equal(MstTagErr.Mst_Tag_CheckDB_TagIDNotFound, delMissing.ErrorCode);
        }
    }

    [Fact]
    public async Task MstDepartment_Crud_Hierarchy_Guards_And_DeleteConstraints()
    {
        var (db, _, deptSvc, _, conn) = await NewCtx();
        using (conn)
        {
            var seeded = await deptSvc.SearchAsync();
            Assert.Equal(4, seeded.Total);

            // Guard: empty OrgCode / duplicate DepartmentCode / invalid ParentCode
            var badOrg = await deptSvc.CreateAsync(new MstDepartment { OrgCode = "", DepartmentCode = "D1", DepartmentName = "Phòng 1" }, "tester");
            Assert.False(badOrg.Ok);
            Assert.Equal(MstDepartmentErr.Mst_Department_Create_InvalidOrgID, badOrg.ErrorCode);

            var dup = await deptSvc.CreateAsync(new MstDepartment { OrgCode = "ORG_DEFAULT", DepartmentCode = "CSKH", DepartmentName = "Trùng" }, "tester");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.HttpStatus);
            Assert.Equal(MstDepartmentErr.Mst_Department_CheckDB_DepartmentCodeExist, dup.ErrorCode);

            var badParent = await deptSvc.CreateAsync(new MstDepartment { OrgCode = "ORG_DEFAULT", DepartmentCode = "D_TEST", DepartmentName = "Test", ParentCode = "NO_SUCH_DEPT" }, "tester");
            Assert.False(badParent.Ok);
            Assert.Equal(MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, badParent.ErrorCode);

            // Create valid leaf department
            var created = await deptSvc.CreateAsync(new MstDepartment
            {
                OrgCode = "ORG_DEFAULT",
                DepartmentCode = "QC_TEST",
                DepartmentName = "Phòng Kiểm thử Chất lượng",
                ParentCode = "TECH",
                Desc = "Mô tả phòng QC",
                Status = MstDepartmentConst.STATUS_ACTIVE,
                NNTCode = "NNT_001"
            }, "tester");
            Assert.True(created.Ok);

            // Cycle guard: TECH cannot set ParentCode = QC_TEST
            var cycle = await deptSvc.UpdateAsync("TECH", new MstDepartmentUpdateReq(ParentCode: "QC_TEST"), "editor");
            Assert.False(cycle.Ok);
            Assert.Equal(MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, cycle.ErrorCode);

            // Partial update MUST NOT wipe OrgCode, ParentCode, Desc, NNTCode
            var upd = await deptSvc.UpdateAsync("QC_TEST", new MstDepartmentUpdateReq(DepartmentName: "Phòng QC V2"), "editor");
            Assert.True(upd.Ok);
            Assert.Equal("Phòng QC V2", upd.Data!.DepartmentName);
            Assert.Equal("ORG_DEFAULT", upd.Data.OrgCode);
            Assert.Equal("TECH", upd.Data.ParentCode);
            Assert.Equal("Mô tả phòng QC", upd.Data.Desc);
            Assert.Equal("NNT_001", upd.Data.NNTCode);

            // Delete guard 1: ROOT has child CSKH -> IsDepartmentCodeParent
            var delParent = await deptSvc.DeleteAsync("ROOT");
            Assert.False(delParent.Ok);
            Assert.Equal(409, delParent.HttpStatus);
            Assert.Equal(MstDepartmentErr.Mst_Department_Delete_DepartmentCode_IsDepartmentCodeParent, delParent.ErrorCode);

            // Delete guard 2: TECH has agent minh@cskh.vn -> DtimeUsedExist (after removing QC_TEST child or check CSKH? CSKH has child VIP, TECH has child QC_TEST -> remove QC_TEST then test TECH)
            var delLeaf = await deptSvc.DeleteAsync("QC_TEST");
            Assert.True(delLeaf.Ok);

            var delWithUsers = await deptSvc.DeleteAsync("TECH");
            Assert.False(delWithUsers.Ok);
            Assert.Equal(409, delWithUsers.HttpStatus);
            Assert.Equal(MstDepartmentErr.Mst_Department_Delete_DepartmentCode_DtimeUsedExist, delWithUsers.ErrorCode);

            // Filters: exact DepartmentCode, exact ParentCode, LIKE DepartmentName
            Assert.Equal(0, (await deptSvc.SearchAsync(departmentCode: "CSK")).Total);
            Assert.Equal(1, (await deptSvc.SearchAsync(departmentCode: "CSKH", departmentName: "Tổng đài", parentCode: "ROOT", status: 1)).Total);
        }
    }

    [Fact]
    public async Task Notification_Crud_Guards_Permissions_DateFilter_And_ZaloTemplate()
    {
        var (db, _, _, ntfSvc, conn) = await NewCtx();
        using (conn)
        {
            var seeded = await ntfSvc.SearchAsync();
            Assert.Equal(4, seeded.Total);

            // Guard: empty Title / script Content / invalid ReceiverCode
            var emptyTitle = await ntfSvc.CreateAsync(new Notification { Title = " ", Content = "Body", ReceiverCode = "ALL" }, "ha@cskh.vn");
            Assert.False(emptyTitle.Ok);
            Assert.Equal(NotificationErr.Notification_EmptyTitle, emptyTitle.ErrorCode);

            var xssContent = await ntfSvc.CreateAsync(new Notification { Title = "Test", Content = "<script>alert(1)</script>", ReceiverCode = "ALL" }, "ha@cskh.vn");
            Assert.False(xssContent.Ok);
            Assert.Equal(NotificationErr.Notification_InvalidContent, xssContent.ErrorCode);

            var badReceiver = await ntfSvc.CreateAsync(new Notification { Title = "Test", Content = "Body", ReceiverCode = "nobody@unknown.vn" }, "ha@cskh.vn");
            Assert.False(badReceiver.Ok);
            Assert.Equal(NotificationErr.Notification_InvalidReceiver, badReceiver.ErrorCode);

            // Create valid
            var sendAt = new DateTime(2026, 12, 4, 10, 30, 0);
            var created = await ntfSvc.CreateAsync(new Notification
            {
                NotifyID = "NTF_TEST_01",
                Title = "Thông báo nâng cấp tổng đài",
                Content = "Hệ thống cập nhật module báo cáo SLA.",
                SendDate = sendAt,
                SenderCode = "ha@cskh.vn",
                ReceiverCode = "minh@cskh.vn",
                IsRead = false,
                Status = NotificationConst.STATUS_SENT,
                NNTCode = "NNT_001"
            }, "ha@cskh.vn");
            Assert.True(created.Ok);

            // Partial update MUST NOT wipe Content, ReceiverCode, NNTCode
            var upd = await ntfSvc.UpdateAsync("NTF_TEST_01", new NotificationUpdateReq(Title: "Thông báo nâng cấp tổng đài V2"), "ha@cskh.vn");
            Assert.True(upd.Ok);
            Assert.Equal("Thông báo nâng cấp tổng đài V2", upd.Data!.Title);
            Assert.Equal("Hệ thống cập nhật module báo cáo SLA.", upd.Data.Content);
            Assert.Equal("minh@cskh.vn", upd.Data.ReceiverCode);
            Assert.Equal("NNT_001", upd.Data.NNTCode);

            // Permission guard on MarkAsReadAsync: lan@cskh.vn (non-admin) cannot mark minh@cskh.vn's notification
            var denied = await ntfSvc.MarkAsReadAsync("NTF_TEST_01", "lan@cskh.vn", isAdmin: false, isRead: true);
            Assert.False(denied.Ok);
            Assert.Equal(403, denied.HttpStatus);
            Assert.Equal(NotificationErr.Notification_AccessDenied, denied.ErrorCode);

            // Recipient minh@cskh.vn can mark as read
            var readOk = await ntfSvc.MarkAsReadAsync("NTF_TEST_01", "minh@cskh.vn", isAdmin: false, isRead: true);
            Assert.True(readOk.Ok);
            Assert.True(readOk.Data!.IsRead);

            // Filters: Title LIKE, IsRead =, SendDate range
            var filtered = await ntfSvc.SearchAsync(
                title: "tổng đài V2",
                isRead: true,
                fromDate: new DateTime(2026, 12, 4),
                toDate: new DateTime(2026, 12, 4));
            Assert.Equal(1, filtered.Total);

            // Zalo template builder
            var zalo = await ntfSvc.BuildZaloTemplateAsync("NTF_TEST_01");
            Assert.NotNull(zalo);
            Assert.Equal("minh@cskh.vn", zalo!.recipient.user_id);
            Assert.Contains("Thông báo nâng cấp tổng đài V2", zalo.message.text);

            // Delete + 404
            var del = await ntfSvc.DeleteAsync("NTF_TEST_01");
            Assert.True(del.Ok);
            var missing = await ntfSvc.DeleteAsync("NTF_TEST_01");
            Assert.False(missing.Ok);
            Assert.Equal(404, missing.HttpStatus);
            Assert.Equal(NotificationErr.Notification_NotFound, missing.ErrorCode);
        }
    }

    [Fact]
    public async Task Wave3_AuditFix_Contracts_Work_EndToEnd()
    {
        var (db, _, _, _, conn) = await NewCtx();
        using (conn)
        {
            // Verify CpnCampaign RecordSurvey supports CallStatus without SurveyScore (fix #3)
            var cpnSvc = new CpnCampaignService(db);
            var recNoAnswer = await cpnSvc.RecordSurveyAsync("CPN2612001", "KH0002",
                new CpnSurveyReq(SurveyScore: null, SurveyComment: "Khách bận", CallStatus: CpnCampaignConst.CALL_NO_ANSWER));
            Assert.True(recNoAnswer.Ok);
            Assert.Equal(CpnCampaignConst.CALL_NO_ANSWER, recNoAnswer.Data!.CallStatus);

            // Verify SystemSetting FlagNotifySystem = false persists cleanly (fix #1)
            var sysSvc = new SystemSettingService(db);
            var sRes = await sysSvc.CreateAsync(new SystemSetting
            {
                SettingKey = "TEST_NOTIFY_FALSE",
                DisplayName = "Test tắt TB hệ thống",
                Category = SystemSettingConst.CAT_NOTIFY,
                FlagNotifySystem = false
            }, "tester");
            Assert.True(sRes.Ok);
            Assert.False(sRes.Data!.FlagNotifySystem);
        }
    }
}
