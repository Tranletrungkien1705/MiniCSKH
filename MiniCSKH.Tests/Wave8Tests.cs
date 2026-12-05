using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 8 (8 cụm 1:1 mới + vá dứt điểm AUDIT_FIX_QUEUE_MiniCSKH_W7):
///  1) Call_Call / Call_CallBizRef / CCQueue
///  2) ET_TicketOrg / ET_TicketOrgFollow / ET_Ticket_TalkTime / ET_TicketMessageCall
///  3) ET_DynamicColumns / ET_MetaColumnDataType / ET_MetaColumnOperatorType / ET_OptionValue
///  4) Email_BatchSendEmail / Email_BatchSendEmailTo / Email_BatchSendEmailBCC
///  5) Hst_KBPost / Hst_KBPostCategory / Hst_KBPostTag
///  6) Inos_OrgLicense / Inos_LicOrderStatuses / Inos_LicOrderTypes / Inos_LicenseStatuses / Invoice_licenseCreHist
///  7) Cpn_SurveyTicketCustomField / Cpn_SurveyTicketETAttachFile / Biz_AttachFile / FileSv_File
///  8) Map_UserInNotifyType (anti-wipe & uncheck-all theo phạm vi hiển thị) / Map_BizCol_CustomerCol / Map_Network_SysOutSide
///  9) Audit Queue W7: Mst_NNT 8 cột canonical, SysAccess scoped=true, CpnCampaignCall OrgID/Json, KbCategory OrgID/NetworkID, CustomerCatalog/PartnerDealer 400 empty Name
/// </summary>
public class Wave8Tests
{
    private static async Task<(AppDbContext db, SqliteConnection conn)> NewDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, conn);
    }

    [Fact]
    public async Task Cluster1_CallQueue_Crud_AntiWipe_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CallQueueService(db);

            // Negative: empty CallId
            var bad = await svc.CreateCallAsync(new CallCall { CallId = "" }, null, "admin");
            Assert.False(bad.Ok);
            Assert.Equal(400, bad.HttpStatus);
            Assert.Equal(CallQueueErr.Call_Call_UpdateTag_InvalidCallID, bad.ErrorCode);

            // Positive: Create call + BizRef
            var crt = await svc.CreateCallAsync(
                new CallCall { CallId = "CALL_W8_01", SrcOrgID = "ORG_HN", RemoteNumber = "0988777666", CustomerName = "Khách Wave 8", TalkTime = 90 },
                [new CallCallBizRef { BizRefCode = "ET20260001", BizType = "ETICKET" }],
                "admin");
            Assert.True(crt.Ok);
            Assert.Equal("ORG_HN", crt.Data!.SrcOrgID);
            Assert.Single(await svc.ListBizRefsAsync("CALL_W8_01"));

            // Duplicate -> 409
            var dup = await svc.CreateCallAsync(new CallCall { CallId = "CALL_W8_01" }, null, "admin");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.HttpStatus);

            // Partial PUT anti-wipe: Lst_Call_CallBizRef == null keeps existing BizRefs
            var upd = await svc.UpdateCallAsync("CALL_W8_01", new CallCallUpdateReq(TalkTime: 150), "admin");
            Assert.True(upd.Ok);
            Assert.Equal(150, upd.Data!.TalkTime);
            Assert.Single(await svc.ListBizRefsAsync("CALL_W8_01"));

            // Exact == search
            Assert.Equal(0, (await svc.SearchCallsAsync(callId: "CALL_W8")).Total);
            Assert.Equal(1, (await svc.SearchCallsAsync(callId: "CALL_W8_01")).Total);

            // CCQueue CRUD + negative
            var badQ = await svc.CreateQueueAsync(new CcQueue { QueueId = 0, Alias = "" }, "admin");
            Assert.False(badQ.Ok);
            Assert.Equal(CallQueueErr.CallCenterQueueGetById_InvalidInput, badQ.ErrorCode);

            var qCrt = await svc.CreateQueueAsync(new CcQueue { QueueId = 2001, SrcOrgID = 9, Alias = "VIP_QUEUE", Strategy = "leastrecent", IsActive = true }, "admin");
            Assert.True(qCrt.Ok);
            Assert.Equal(9, qCrt.Data!.SrcOrgID);
            Assert.True((await svc.UpdateQueueAsync(2001, new CcQueueUpdateReq(TotalTimeout: 180), "admin")).Ok);
            Assert.True((await svc.DeleteQueueAsync(2001)).Ok);
            Assert.True((await svc.DeleteCallAsync("CALL_W8_01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_EtTicketOrg_TalkTime_MessageCall_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new EtTicketOrgService(db);

            // Negative: missing TicketID / OrgID
            var bad1 = await svc.UpsertTicketOrgAsync(new EtTicketOrg { TicketID = "", SrcOrgID = "ORG_1" }, null, "admin");
            Assert.False(bad1.Ok);
            Assert.Equal(EtTicketOrgErr.ET_Ticket_Save_InvalidTicketIDCode, bad1.ErrorCode);

            var bad2 = await svc.UpsertTicketOrgAsync(new EtTicketOrg { TicketID = "ET_W8", SrcOrgID = "" }, null, "admin");
            Assert.False(bad2.Ok);
            Assert.Equal(EtTicketOrgErr.ET_Ticket_Save_InvalidOrgID, bad2.ErrorCode);

            // Positive + anti-wipe follow
            var up = await svc.UpsertTicketOrgAsync(
                new EtTicketOrg { TicketID = "ET_W8", SrcOrgID = "ORG_SG", NNTFullName = "CN Sài Gòn" },
                [new EtTicketOrgFollow { SrcOrgID = "ORG_MT", NNTFullName = "CN Miền Trung" }],
                "admin");
            Assert.True(up.Ok);
            Assert.Single(await svc.ListOrgFollowsAsync("ET_W8"));

            var updPartial = await svc.UpdateTicketOrgAsync("ET_W8", "ORG_SG", new EtTicketOrgBatchReq(NNTFullName: "CN TP.HCM"), "admin");
            Assert.True(updPartial.Ok);
            Assert.Equal("CN TP.HCM", updPartial.Data!.NNTFullName);
            Assert.Single(await svc.ListOrgFollowsAsync("ET_W8"));

            // MessageCall auto-accumulates TalkTime
            var mc1 = await svc.AddMessageCallAsync(new EtTicketMessageCall { TicketID = "ET_W8", CallID = "C1", TalkTime = 45, AgentName = "Hà" }, "admin");
            Assert.True(mc1.Ok);
            var mc2 = await svc.AddMessageCallAsync(new EtTicketMessageCall { TicketID = "ET_W8", CallID = "C2", TalkTime = 55, AgentName = "Minh" }, "admin");
            Assert.True(mc2.Ok);
            var tts = await svc.ListTalkTimesAsync("ET_W8");
            Assert.Single(tts);
            Assert.Equal(100, tts[0].TalkTime);
        }
    }

    [Fact]
    public async Task Cluster3_EtMetaColumn_Dynamic_Types_Options()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new EtMetaColumnService(db);

            // Negative: empty ColDataType
            var badDt = await svc.CreateDataTypeAsync(new EtMetaColumnDataType { ColDataType = "", ColDataTypeDesc = "x" }, "admin");
            Assert.False(badDt.Ok);
            Assert.Equal(EtMetaColumnErr.ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeCode, badDt.ErrorCode);

            var badOp = await svc.CreateOperatorTypeAsync(new EtMetaColumnOperatorType { ColOperatorType = "IN", ColOperatorTypeDesc = "" }, "admin");
            Assert.False(badOp.Ok);
            Assert.Equal(EtMetaColumnErr.ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeName, badOp.ErrorCode);

            // Positive CRUD + Batch anti-wipe
            Assert.True((await svc.CreateDataTypeAsync(new EtMetaColumnDataType { ColDataType = "DECIMAL", ColDataTypeDesc = "Số thập phân", SqlDataType = "decimal(18,2)" }, "admin")).Ok);
            Assert.True((await svc.UpdateDataTypeAsync("DECIMAL", new EtMetaDataTypeUpdateReq(ColDataTypeDesc: "Số thực 18,2"), "admin")).Ok);
            Assert.True((await svc.CreateOperatorTypeAsync(new EtMetaColumnOperatorType { ColOperatorType = "IN_LIST", ColOperatorTypeDesc = "Thuộc danh sách", SqlOperatorType = "IN" }, "admin")).Ok);
            Assert.True((await svc.CreateOptionValueAsync(new EtOptionValue { TicketColCfgCodeSys = "CFG_PRI", Key = "P1", Value = "Ưu tiên 1", OrderIdx = 1 })).Ok);

            var batch = await svc.SaveDynamicColumnsBatchAsync(new EtDynamicColBatchReq("ET_W8_COL", [new EtDynamicColumn { TicketColCfgCodeSys = "CFG_PRI", ColValue = "P1" }]), "admin");
            Assert.True(batch.Ok);
            Assert.Single(batch.Items);

            // Anti-wipe when Lst_ET_DynamicColumns == null
            var noWipe = await svc.SaveDynamicColumnsBatchAsync(new EtDynamicColBatchReq("ET_W8_COL", null), "admin");
            Assert.True(noWipe.Ok);
            Assert.Single(noWipe.Items);

            Assert.True((await svc.DeleteDataTypeAsync("DECIMAL")).Ok);
            Assert.True((await svc.DeleteOperatorTypeAsync("IN_LIST")).Ok);
        }
    }

    [Fact]
    public async Task Cluster4_EmailBatch_Create_AntiWipe_Send_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new EmailBatchService(db);

            // Negative: no To recipients
            var bad = await svc.CreateBatchAsync(new EmailBatchSendEmail { BatchCode = "EB_ERR", Subject = "Test" }, [], null, "admin");
            Assert.False(bad.Ok);
            Assert.Equal(EmailBatchErr.Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailToTblNotFound, bad.ErrorCode);

            // Positive create
            var crt = await svc.CreateBatchAsync(new EmailBatchSendEmail { BatchCode = "EB_W8", Subject = "Chào mừng Wave 8", BodyText = "Xin chào" }, ["a@test.vn", "b@test.vn"], ["bcc@test.vn"], "admin");
            Assert.True(crt.Ok);

            // Anti-wipe PUT
            var upd = await svc.UpdateBatchAsync("EB_W8", new EmailBatchUpdateReq(Subject: "Chào mừng Wave 8 v2"), "admin");
            Assert.True(upd.Ok);
            var det = await svc.GetDetailAsync("EB_W8");
            Assert.NotNull(det);
            Assert.Equal(2, det!.ToList.Count);
            Assert.Single(det.BccList);

            // Send + double send blocked (409)
            Assert.True((await svc.SendBatchAsync("EB_W8", "admin")).Ok);
            var dbl = await svc.SendBatchAsync("EB_W8", "admin");
            Assert.False(dbl.Ok);
            Assert.Equal(409, dbl.HttpStatus);
            Assert.Equal(EmailBatchErr.Email_BatchSendEmail_CheckDB_StatusNotMatched, dbl.ErrorCode);

            Assert.True((await svc.DeleteBatchAsync("EB_W8")).Ok);
        }
    }

    [Fact]
    public async Task Cluster5_HstKbPost_Snapshot_Categories_Tags_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new HstKbPostService(db);

            var bad = await svc.CreateHistoryAsync(new HstKbPost { HstPostNo = "", PostCode = "KB1", Title = "x" }, null, null, "admin");
            Assert.False(bad.Ok);
            Assert.Equal(HstKbPostErr.KB_Post_Save_InvalidPostCode, bad.ErrorCode);

            var crt = await svc.CreateHistoryAsync(
                new HstKbPost { HstPostNo = "HST_W8_01", PostCode = "KB_W8", SrcOrgID = "ORG_DEFAULT", Title = "Bài viết Wave 8" },
                [new HstKbPostCategory { CategoryCode = "CAT_01", kbc_CategoryName = "Chung" }],
                [new HstKbPostTag { TagID = "T_01", mt_TagName = "Mới" }],
                "admin");
            Assert.True(crt.Ok);

            // Anti-wipe partial update
            var upd = await svc.UpdateHistoryAsync("HST_W8_01", new HstKbPostUpdateReq(Title: "Bài viết Wave 8 v2"), "admin");
            Assert.True(upd.Ok);
            var det = await svc.GetDetailAsync("HST_W8_01");
            Assert.Equal("Bài viết Wave 8 v2", det!.Post.Title);
            Assert.Single(det.Categories);
            Assert.Single(det.Tags);

            Assert.True((await svc.DeleteHistoryAsync("HST_W8_01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_InosLicense_Enums_And_History()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new InosLicenseService(db);

            Assert.Equal(10, (int)InosLicOrderStatuses.Approved);
            Assert.Equal(1, (int)InosLicOrderTypes.RegisterLic);
            Assert.Equal(3, (int)InosLicenseStatuses.Deactived);

            var bad = await svc.CreateLicenseAsync(new InosOrgLicense { LicenseCode = "", SrcOrgID = "", PackageId = "" }, "admin");
            Assert.False(bad.Ok);
            Assert.Equal(InosLicenseErr.MstSv_OrgInNetwork_Create_InvalidOrgID, bad.ErrorCode);

            var crt = await svc.CreateLicenseAsync(new InosOrgLicense
            {
                LicenseCode = "LIC_W8_01",
                SrcOrgID = "ORG_W8",
                PackageId = "PKG_ENT",
                PackageName = "Enterprise",
                Status = InosLicenseStatuses.Active,
                OrderStatus = InosLicOrderStatuses.Approved,
                OrderType = InosLicOrderTypes.RegisterLic
            }, "admin");
            Assert.True(crt.Ok);

            var hist = await svc.ListHistoryAsync("ORG_W8");
            Assert.Single(hist);

            var upd = await svc.UpdateLicenseAsync("LIC_W8_01", new InosLicenseUpdateReq(Status: InosLicenseStatuses.Expired), "admin");
            Assert.True(upd.Ok);
            Assert.Equal(InosLicenseStatuses.Expired, upd.Data!.Status);

            Assert.True((await svc.DeleteLicenseAsync("LIC_W8_01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster7_AttachSurveyFile_And_FileSv()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new AttachSurveyFileService(db);

            var badFs = await svc.CreateFileSvAsync(new FileSvFile { FileId = "", FileFullName = "a.txt", FileType = "text/plain" }, "admin");
            Assert.False(badFs.Ok);
            Assert.Equal(AttachSurveyFileErr.FileSv_File_Create_InvalidFileId, badFs.ErrorCode);

            Assert.True((await svc.AddCustomFieldAsync(new CpnSurveyTicketCustomField { CpnSvTicketCode = "SV_W8", ColCode = "NOTE", ColCaption = "Ghi chú", FlagIsNotNull = true }, "admin")).Ok);
            Assert.True((await svc.AddSurveyAttachmentAsync(new CpnSurveyTicketETAttachFile { CpnSvTicketCode = "SV_W8", FileName = "doc.pdf", FilePath = "/uploads/doc.pdf", FileSize = 512, SrcOrgID = "ORG_W8" }, "admin")).Ok);
            Assert.True((await svc.AddBizFileAsync(new BizAttachFile { FileName = "inv.xml", FilePath = "/uploads/inv.xml", BizAttachType = "ATTICKET", BizAttachCode = "ET_W8" }, "admin")).Ok);
            Assert.True((await svc.CreateFileSvAsync(new FileSvFile { FileId = "FS_W8_01", FileFullName = "inv.xml", FileType = "application/xml", FileSize = 1024, RefNo = "ET_W8" }, "admin")).Ok);

            Assert.True((await svc.UpdateFileSvAsync("FS_W8_01", new FileSvUpdateReq(FlagIsRecycle: true), "admin")).Ok);
            Assert.Single(await svc.ListFileSvAsync("FS_W8_01"));
            Assert.True((await svc.DeleteFileSvAsync("FS_W8_01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster8_NotifyIntegrationMap_AntiWipe_UncheckAll_And_Maps()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new NotifyIntegrationMapService(db);

            // Seeded for ha@cskh.vn: ETicketCreated, ETTicketSLARemind, InvoiceIssued
            // Scoped update with visible = ["ETicketCreated", "ETTicketSLARemind"], selected = [] (uncheck-all within visible scope!)
            // InvoiceIssued MUST survive (anti-wipe!)
            var uncheckScoped = await svc.SaveUserNotifyBatchAsync(
                "ha@cskh.vn",
                selectedNotifyTypes: [],
                visibleNotifyTypes: ["ETicketCreated", "ETTicketSLARemind"],
                currentUser: "admin");
            Assert.True(uncheckScoped.Ok);
            Assert.Single(uncheckScoped.Items);
            Assert.Equal("InvoiceIssued", uncheckScoped.Items[0].NotifyType);

            // Partial PUT with Lst_Map_UserInNotifyType == null & SelectedNotifyTypes == null -> preserves existing
            var noWipe = await svc.UpdateUserNotifyPartialAsync("ha@cskh.vn", new MapUserNotifyBatchReq(), "admin");
            Assert.True(noWipe.Ok);
            Assert.Single(noWipe.Items);

            // Map_BizCol_CustomerCol + Map_Network_SysOutSide CRUD
            var bc = await svc.CreateBizColMapAsync(new MapBizColCustomerCol { BizType = "OMNI_FB", BizCol = "fb_uid", ColCodeSys = "CustomerCodeSys", SrcOrgID = "ORG_DEFAULT" }, "admin");
            Assert.True(bc.Ok);
            Assert.True((await svc.UpdateBizColMapAsync("OMNI_FB", "fb_uid", new MapBizColUpdateReq(mdmc_ColCaption: "Facebook UID"), "admin")).Ok);
            Assert.True((await svc.DeleteBizColMapAsync("OMNI_FB", "fb_uid")).Ok);

            var nm = await svc.CreateNetworkSysOutSideAsync(new MapNetworkSysOutSide { NetworkID = "NW_W8", SysOSCode = "SYS_ERP" }, "admin");
            Assert.True(nm.Ok);
            Assert.True((await svc.DeleteNetworkSysOutSideAsync(nm.Data!.Id)).Ok);
        }
    }

    [Fact]
    public async Task AuditQueue_Wave7_Fixes_Verified()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            // 1. Mst_NNT 8 new canonical columns round-trip
            var nntSvc = new MstOrgNntService(db);
            var crtNnt = await nntSvc.CreateNntAsync(new MstNnt
            {
                MST = "0109998887",
                NNTFullName = "Công ty Wave 7 Audit",
                PresentIDNo = "001090001234",
                PresentIDType = "CCCD",
                GovTaxID = "CQT_01",
                CANumber = "CA-2026-999",
                CAOrg = "VNPT-CA",
                CAEffDTimeUTCStart = "2026-01-01",
                CAEffDTimeUTCEnd = "2027-01-01",
                PackageCode = "PKG_PRO"
            }, "admin");
            Assert.True(crtNnt.Ok);
            Assert.Equal("CA-2026-999", crtNnt.Data!.CANumber);
            Assert.Equal("PKG_PRO", crtNnt.Data.PackageCode);

            var updNnt = await nntSvc.UpdateNntAsync("0109998887", new MstNntUpdateReq(CAOrg: "Viettel-CA", GovTaxID: "CQT_02"), "admin");
            Assert.True(updNnt.Ok);
            Assert.Equal("Viettel-CA", updNnt.Data!.CAOrg);
            Assert.Equal("CQT_02", updNnt.Data.GovTaxID);
            Assert.Equal("001090001234", updNnt.Data.PresentIDNo);

            // 2. SysAccess scoped=true with empty visibleObjectCodes rejects instead of wiping
            var accSvc = new SysAccessService(db);
            var blocked = await accSvc.SaveGroupAccessBatchAsync("GRP_ADMIN", [], "admin", visibleObjectCodes: [], scoped: true);
            Assert.False(blocked.Ok);
            Assert.Equal(400, blocked.HttpStatus);

            // 3. CpnCampaignCall OrgID + CustomerCallJsonInfo
            var firstCpn = await db.CpnCampaigns.OrderBy(c => c.Id).FirstAsync();
            var cpnSvc = new CpnCampaignCallService(db);
            var ag = await cpnSvc.AssignAgentAsync(firstCpn.CampaignCode, "minh@cskh.vn", "Minh", "admin", orgId: "ORG_CUSTOM");
            Assert.True(ag.Ok);
            Assert.Equal("ORG_CUSTOM", ag.Data!.OrgID);
            var hist = await cpnSvc.LogCallHistAsync(new CpnCampaignCustomerCallHist { CampaignCode = firstCpn.CampaignCode, AgentCode = "minh@cskh.vn", CustomerPhoneNo = "0909111222" }, "admin");
            Assert.True(hist.Ok);
            var updHist = await cpnSvc.UpdateCallHistAsync(hist.Data!.Id, new CpnCallHistUpdateReq(CustomerCallJsonInfo: "{\"score\":5}"), "admin");
            Assert.True(updHist.Ok);
            Assert.Equal("{\"score\":5}", updHist.Data!.CustomerCallJsonInfo);

            // 4. KbCategory OrgID + NetworkID on AddPostCategory / SetPostShareType
            var kbSvc = new KbCategoryService(db);
            var pc = await kbSvc.AddPostCategoryAsync("KB0002", "KB_CSKH_NB", "admin", orgId: "ORG_KB", networkId: "NW_KB");
            Assert.True(pc.Ok);
            Assert.Equal("ORG_KB", pc.Data!.OrgID);
            Assert.Equal("NW_KB", pc.Data.NetworkID);

            // 5. MstCustomerCatalog & MstPartnerDealer reject empty *Name on PUT (400)
            var catSvc = new MstCustomerCatalogService(db);
            var badSrc = await catSvc.UpdateSourceAsync("SRC_HOTLINE", new MstCustomerSourceUpdateReq(CustomerSourceName: "   "), "admin");
            Assert.False(badSrc.Ok);
            Assert.Equal(400, badSrc.HttpStatus);

            var pdSvc = new MstPartnerDealerService(db);
            var badPt = await pdSvc.UpdatePartnerTypeAsync("DAILY", new MstPartnerTypeUpdateReq(PartnerTypeName: ""), "admin");
            Assert.False(badPt.Ok);
            Assert.Equal(400, badPt.HttpStatus);
        }
    }
}
