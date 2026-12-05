using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 9 (8 cụm 1:1 mới — 32 bảng + vá dứt điểm AUDIT_FIX_QUEUE_MiniCSKH_W8):
///  1) Car_Car / Mst_CustomerV20 / Customer_InCustomerV20 (anti-wipe & exact ==)
///  2) MstSv_Inos_OrgInvite / MstSv_Inos_OrgUser / MstSv_Inos_Package / MstSv_Inos_User / MstSv_Mst_Network
///  3) Mst_CustomerContact / Mst_CustomerHist / Mst_CustomerInArea / Mst_CustomerInCustomerGroup / Mst_CustomerInPartnerType
///  4) Mst_ChannelCall / Mst_ChannelType / Mst_ColumnConfig / MD_MetaColGroupSpec
///  5) Mst_SLACustomerGroupCN / Mst_SLATicketCustomType / Mst_SpecCustomField / Mst_SpecUnit
///  6) Mst_SubmissionFormMessage / Mst_SubmissionFormZNS / Mst_OA / Mst_ManageNotify (anti-wipe)
///  7) Mst_CurrencyEx / Mst_Fund / Mst_GovIDType
///  8) Mst_BulletinType / Mst_CateShareType / Mst_AudioAnalysisTypeSearch / Mst_ParamPrivate
///  9) Audit Queue W8: ETTicketSLARemind + SaveUserNotifyBatchAsync scoped=true empty guard
/// </summary>
public class Wave9Tests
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
    public async Task Cluster1_CarCustomerV20_Crud_AntiWipe_ExactFilter_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CarCustomerV20Service(db);

            // Negative: empty PlateNoSys -> 400
            var badCar = await svc.CreateCarAsync(new CarCar { PlateNoSys = "", PlateNo = "" }, "admin");
            Assert.False(badCar.Ok);
            Assert.Equal(400, badCar.HttpStatus);
            Assert.Equal(CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, badCar.ErrorCode);

            // Positive Car CRUD
            var crtCar = await svc.CreateCarAsync(new CarCar { PlateNoSys = "CAR_W9_01", SrcOrgID = "ORG_HN", PlateNo = "30H-999.99", VIN = "VINW9001", BrandCode = "HYUNDAI" }, "admin");
            Assert.True(crtCar.Ok);
            Assert.Equal("ORG_HN", crtCar.Data!.SrcOrgID);

            var dupCar = await svc.CreateCarAsync(new CarCar { PlateNoSys = "CAR_W9_01", PlateNo = "30H-999.99" }, "admin");
            Assert.False(dupCar.Ok);
            Assert.Equal(409, dupCar.HttpStatus);

            var updCar = await svc.UpdateCarAsync("CAR_W9_01", new CarCarUpdateReq(ColorName: "Xanh dương"), "admin");
            Assert.True(updCar.Ok);
            Assert.Equal("Xanh dương", updCar.Data!.ColorName);
            Assert.Equal("VINW9001", updCar.Data.VIN);

            // Exact == on PlateNoSys
            Assert.Equal(0, (await svc.SearchCarsAsync(plateNoSys: "CAR_W9")).Total);
            Assert.Equal(1, (await svc.SearchCarsAsync(plateNoSys: "CAR_W9_01")).Total);

            // CustomerV20 + Customer_InCustomerV20 anti-wipe
            var badCust = await svc.CreateCustomerV20Async(new MstCustomerV20 { CustomerCodeSys = "", CustomerName = "" }, null, "admin");
            Assert.False(badCust.Ok);
            Assert.Equal(400, badCust.HttpStatus);

            var crtCust = await svc.CreateCustomerV20Async(
                new MstCustomerV20 { CustomerCodeSys = "CUS_W9_ORG", CustomerName = "Gara Wave 9", CustomerType = "TOCHUC", SrcOrgID = "ORG_SG" },
                [new CustomerInCustomerV20 { CustomerCodeSysPerson = "CUS_V20_PER01" }],
                "admin");
            Assert.True(crtCust.Ok);
            Assert.Single(await svc.ListLinksAsync(customerCodeSysOrg: "CUS_W9_ORG"));

            // Partial PUT with Lst_Customer_InCustomerV20 == null must NOT wipe links
            var updCust = await svc.UpdateCustomerV20Async("CUS_W9_ORG", new MstCustomerV20UpdateReq(CustomerPhoneNo: "0909888777"), "admin");
            Assert.True(updCust.Ok);
            Assert.Equal("0909888777", updCust.Data!.CustomerPhoneNo);
            Assert.Single(await svc.ListLinksAsync(customerCodeSysOrg: "CUS_W9_ORG"));

            Assert.True((await svc.DeleteCustomerV20Async("CUS_W9_ORG")).Ok);
            Assert.Empty(await svc.ListLinksAsync(customerCodeSysOrg: "CUS_W9_ORG"));
            Assert.True((await svc.DeleteCarAsync("CAR_W9_01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_InosMaster_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new InosMasterService(db);

            // Negative: invalid NetworkID -> 400
            var badNet = await svc.CreateNetworkAsync(new MstSvMstNetwork { NetworkID = "", NetworkName = "N1" }, "admin");
            Assert.False(badNet.Ok);
            Assert.Equal(400, badNet.HttpStatus);
            Assert.Equal(InosMasterErr.MstSv_Mst_Network_Create_InvalidNetworkID, badNet.ErrorCode);

            var net = await svc.CreateNetworkAsync(new MstSvMstNetwork { NetworkID = "NW_W9", NetworkName = "Network W9", MST = "0109999999" }, "admin");
            Assert.True(net.Ok);
            var updNet = await svc.UpdateNetworkAsync("NW_W9", new MstSvMstNetworkUpdateReq(CoreAddr: "https://core9.skycs.vn"), "admin");
            Assert.True(updNet.Ok);
            Assert.Equal("Network W9", updNet.Data!.NetworkName);

            var badUser = await svc.CreateUserAsync(new MstSvInosUser { Email = "", Name = "" }, "admin");
            Assert.False(badUser.Ok);
            Assert.Equal(400, badUser.HttpStatus);

            var usr = await svc.CreateUserAsync(new MstSvInosUser { MST = "0109999999", Email = "u9@cskh.vn", Name = "User W9", InosUserId = "IU_9" }, "admin");
            Assert.True(usr.Ok);
            Assert.Equal("IU_9", usr.Data!.InosUserId);

            var orgUser = await svc.CreateOrgUserAsync(new MstSvInosOrgUser { MST = "0109999999", UserId = "IU_9", SrcOrgID = "ORG_W9", Email = "u9@cskh.vn" }, "admin");
            Assert.True(orgUser.Ok);
            Assert.Equal("ORG_W9", orgUser.Data!.SrcOrgID);

            var inv = await svc.CreateInviteAsync(new MstSvInosOrgInvite { MST = "0109999999", Email = "inv9@cskh.vn", SrcOrgID = "ORG_W9", OrgAdmin = true, Active = true }, "admin");
            Assert.True(inv.Ok);

            var pkg = await svc.CreatePackageAsync(new MstSvInosPackage { MST = "0109999999", PackageId = "PKG_W9" }, "admin");
            Assert.True(pkg.Ok);

            Assert.True((await svc.DeletePackageAsync(pkg.Data!.Id)).Ok);
            Assert.True((await svc.DeleteInviteAsync(inv.Data!.Id)).Ok);
            Assert.True((await svc.DeleteOrgUserAsync(orgUser.Data.Id)).Ok);
            Assert.True((await svc.DeleteUserAsync("u9@cskh.vn")).Ok);
            Assert.True((await svc.DeleteNetworkAsync("NW_W9")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_CustomerRelation_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CustomerRelationService(db);

            var badContact = await svc.AddContactAsync(new MstCustomerContact { CustomerCodeSys = "", CustomerCodeSysContact = "" }, "admin");
            Assert.False(badContact.Ok);
            Assert.Equal(400, badContact.HttpStatus);

            var c = await svc.AddContactAsync(new MstCustomerContact { CustomerCodeSys = "CUS_W9", CustomerCodeSysContact = "PER_W9", SrcOrgID = "ORG_1", mcc_CustomerName = "Lê Minh" }, "admin");
            Assert.True(c.Ok);
            Assert.Single(await svc.ListContactsAsync(customerCodeSys: "CUS_W9"));

            var h = await svc.AddHistAsync(new MstCustomerHist { CustomerCodeSys = "CUS_W9", JsonCustomerInfoHist = "{\"k\":1}" }, "admin");
            Assert.True(h.Ok);

            var a = await svc.AddInAreaAsync(new MstCustomerInArea { CustomerCodeSys = "CUS_W9", AreaCode = "KV_MN" }, "admin");
            Assert.True(a.Ok);

            var g = await svc.AddInGroupAsync(new MstCustomerInCustomerGroup { CustomerCodeSys = "CUS_W9", CustomerGrpCode = "GRP_VIP" }, "admin");
            Assert.True(g.Ok);

            var p = await svc.AddInPartnerTypeAsync(new MstCustomerInPartnerType { CustomerCodeSys = "CUS_W9", PartnerType = "SUPPLIER" }, "admin");
            Assert.True(p.Ok);

            Assert.True((await svc.DeleteInPartnerTypeAsync(p.Data!.Id)).Ok);
            Assert.True((await svc.DeleteInGroupAsync(g.Data!.Id)).Ok);
            Assert.True((await svc.DeleteInAreaAsync(a.Data!.Id)).Ok);
            Assert.True((await svc.DeleteContactAsync(c.Data!.Id)).Ok);
        }
    }

    [Fact]
    public async Task Cluster4_ChannelColumnConfig_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new ChannelColumnConfigService(db);

            // Negative Mst_ChannelCall missing SrcOrgID
            var badCc = await svc.UpsertChannelCallAsync(new MstChannelCallSaveReq(SrcOrgID: ""), "admin");
            Assert.False(badCc.Ok);
            Assert.Equal(ChannelColumnConfigErr.Mst_ChannelCall_CheckDB_OrgIDNotFound, badCc.ErrorCode);

            var cc = await svc.UpsertChannelCallAsync(new MstChannelCallSaveReq(SrcOrgID: "ORG_W9", FlagIsCreateETIncoming: true, FlagCreSVByCallOut: true), "admin");
            Assert.True(cc.Ok);
            Assert.True(cc.Data!.FlagCreSVByCallOut);

            var ct = await svc.CreateChannelTypeAsync(new MstChannelType { ChannelType = "TIKTOK", ChannelTypeName = "TikTok Shop" }, "admin");
            Assert.True(ct.Ok);
            Assert.True((await svc.UpdateChannelTypeAsync("TIKTOK", new MstChannelTypeUpdateReq(ChannelTypeName: "TikTok Official"), "admin")).Ok);

            var col = await svc.CreateColumnConfigAsync(new MstColumnConfig { TableName = "Car_Car", ColumnName = "WarrantyDate", ColumnFormat = "yyyy-MM-dd" }, "admin");
            Assert.True(col.Ok);
            Assert.True((await svc.UpdateColumnConfigAsync(col.Data!.Id, new MstColumnConfigUpdateReq(ColumnDesc: "Ngày BH"), "admin")).Ok);

            var spec = await svc.CreateMetaColGroupSpecAsync(new MdMetaColGroupSpec { ColGrpCodeSys = "MD_W9", ColCodeSys = "COL_W9", ColCaption = "Cột W9", FlagIsQuery = true }, "admin");
            Assert.True(spec.Ok);
            Assert.True((await svc.UpdateMetaColGroupSpecAsync(spec.Data!.Id, new MdMetaColGroupSpecUpdateReq(ColCaption: "Cột W9 New"), "admin")).Ok);

            Assert.True((await svc.DeleteMetaColGroupSpecAsync(spec.Data.Id)).Ok);
            Assert.True((await svc.DeleteColumnConfigAsync(col.Data.Id)).Ok);
            Assert.True((await svc.DeleteChannelTypeAsync("TIKTOK")).Ok);
        }
    }

    [Fact]
    public async Task Cluster5_SlaSpec_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new SlaSpecService(db);

            var badSlaGrp = await svc.AddSlaCustomerGroupAsync(new MstSlaCustomerGroupCn { SLAID = "", CustomerGrpCode = "" }, "admin");
            Assert.False(badSlaGrp.Ok);
            Assert.Equal(SlaSpecErr.Mst_SLA_Save_InvalidSLAIDCode, badSlaGrp.ErrorCode);

            var sg = await svc.AddSlaCustomerGroupAsync(new MstSlaCustomerGroupCn { SLAID = "SLA_W9", CustomerGrpCode = "GRP_W9" }, "admin");
            Assert.True(sg.Ok);
            var st = await svc.AddSlaTicketCustomTypeAsync(new MstSlaTicketCustomType { SLAID = "SLA_W9", TicketCustomType = "CT_W9" }, "admin");
            Assert.True(st.Ok);

            var sf = await svc.CreateSpecCustomFieldAsync(new MstSpecCustomField { SpecCustomFieldCode = "COLOR_HEX", SpecCustomFieldName = "Mã màu Hex", DBPhysicalType = "VARCHAR" }, "admin");
            Assert.True(sf.Ok);
            Assert.True((await svc.UpdateSpecCustomFieldAsync("COLOR_HEX", new MstSpecCustomFieldUpdateReq(Remark: "Màu chuẩn"), "admin")).Ok);

            var su = await svc.CreateSpecUnitAsync(new MstSpecUnit { SpecCode = "SP_W9", UnitCode = "HOP", StandardUnitCode = "CAI", Qty = 10m, Weight = 1.25m }, "admin");
            Assert.True(su.Ok);
            Assert.True((await svc.UpdateSpecUnitAsync(su.Data!.Id, new MstSpecUnitUpdateReq(Qty: 12m), "admin")).Ok);

            Assert.True((await svc.DeleteSpecUnitAsync(su.Data.Id)).Ok);
            Assert.True((await svc.DeleteSpecCustomFieldAsync("COLOR_HEX")).Ok);
            Assert.True((await svc.DeleteSlaTicketCustomTypeAsync(st.Data!.Id)).Ok);
            Assert.True((await svc.DeleteSlaCustomerGroupAsync(sg.Data!.Id)).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_SubmissionOaNotify_Crud_AntiWipe_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new SubmissionOaNotifyService(db);

            var badForm = await svc.CreateFormMessageAsync(new MstSubmissionFormMessage { SubFormCode = "", Message = "" }, null, "admin");
            Assert.False(badForm.Ok);
            Assert.Equal(SubmissionOaNotifyErr.Mst_SubmissionForm_SaveX_InvalidSubFormCode, badForm.ErrorCode);

            var frm = await svc.CreateFormMessageAsync(
                new MstSubmissionFormMessage { SubFormCode = "FORM_W9", SubTitle = "Tiêu đề W9", Message = "Xin chào {{name}}" },
                [new MstSubmissionFormZns { ParamSFCodeZNS = "name", ParamSFCode = "CustomerName" }],
                "admin");
            Assert.True(frm.Ok);
            Assert.Single(await svc.ListFormZnsAsync("FORM_W9"));

            // Anti-wipe: Lst_Mst_SubmissionFormZNS == null keeps existing ZNS params
            var updFrm = await svc.UpdateFormMessageAsync("FORM_W9", new MstSubmissionFormMessageUpdateReq(SubTitle: "Tiêu đề W9 v2"), "admin");
            Assert.True(updFrm.Ok);
            Assert.Single(await svc.ListFormZnsAsync("FORM_W9"));

            var oa = await svc.CreateOaAsync(new MstOa { OAID = "OA_W9", OAName = "OA Wave 9" }, "admin");
            Assert.True(oa.Ok);
            Assert.True((await svc.UpdateOaAsync("OA_W9", new MstOaUpdateReq(OAName: "OA Wave 9 Pro"), "admin")).Ok);

            var mn = await svc.AddManageNotifyAsync(new MstManageNotify { UserCode = "w9@cskh.vn", UserName = "Admin W9" }, "admin");
            Assert.True(mn.Ok);

            Assert.True((await svc.DeleteManageNotifyAsync("w9@cskh.vn")).Ok);
            Assert.True((await svc.DeleteOaAsync("OA_W9")).Ok);
            Assert.True((await svc.DeleteFormMessageAsync("FORM_W9")).Ok);
        }
    }

    [Fact]
    public async Task Cluster7_FinanceGovCatalog_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new FinanceGovCatalogService(db);

            var badCur = await svc.CreateCurrencyExAsync(new MstCurrencyEx { CurrencyCode = "", CurrencyName = "" }, "admin");
            Assert.False(badCur.Ok);
            Assert.Equal(FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Create, badCur.ErrorCode);

            var cur = await svc.CreateCurrencyExAsync(new MstCurrencyEx { CurrencyCode = "JPY", CurrencyName = "Yên Nhật", BuyRate = 165m, SellRate = 172m, InterEx = 168.5m }, "admin");
            Assert.True(cur.Ok);
            Assert.True((await svc.UpdateCurrencyExAsync("JPY", new MstCurrencyExUpdateReq(SellRate: 175m), "admin")).Ok);

            var fund = await svc.CreateFundAsync(new MstFund { FundCode = "FUND_W9", FundName = "Quỹ Wave 9", OrganCode = "ORG_W9" }, "admin");
            Assert.True(fund.Ok);
            Assert.True((await svc.UpdateFundAsync("FUND_W9", new MstFundUpdateReq(FundName: "Quỹ W9 Mới"), "admin")).Ok);

            var gov = await svc.CreateGovIdTypeAsync(new MstGovIdType { GovIDType = "CMND_CU", GovIDTypeName = "CMND 9 số" }, "admin");
            Assert.True(gov.Ok);
            Assert.True((await svc.UpdateGovIdTypeAsync("CMND_CU", new MstGovIdTypeUpdateReq(FlagActive: "0"), "admin")).Ok);

            Assert.True((await svc.DeleteGovIdTypeAsync("CMND_CU")).Ok);
            Assert.True((await svc.DeleteFundAsync("FUND_W9")).Ok);
            Assert.True((await svc.DeleteCurrencyExAsync("JPY")).Ok);
        }
    }

    [Fact]
    public async Task Cluster8_BulletinShareParam_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new BulletinShareParamService(db);

            var badBul = await svc.CreateBulletinTypeAsync(new MstBulletinType { BulletinType = "", BulletinTypeName = "" }, "admin");
            Assert.False(badBul.Ok);
            Assert.Equal(BulletinShareParamErr.Mst_BulletinType_CheckDB_BulletinTypeNotFound, badBul.ErrorCode);

            var bul = await svc.CreateBulletinTypeAsync(new MstBulletinType { BulletinType = "ALERT_W9", BulletinTypeName = "Cảnh báo W9" }, "admin");
            Assert.True(bul.Ok);
            Assert.True((await svc.UpdateBulletinTypeAsync("ALERT_W9", new MstBulletinTypeUpdateReq(BulletinTypeName: "Cảnh báo khẩn"), "admin")).Ok);

            var cs = await svc.CreateCateShareTypeAsync(new MstCateShareType { CateShareType = "PARTNER_W9", CateShareTypeName = "Chia sẻ đối tác", OrderIdx = 3 });
            Assert.True(cs.Ok);
            Assert.True((await svc.UpdateCateShareTypeAsync("PARTNER_W9", new MstCateShareTypeUpdateReq(OrderIdx: 5))).Ok);

            var aa = await svc.CreateAudioAnalysisSearchAsync(new MstAudioAnalysisTypeSearch { AudioAnalysisType = AudioAnalysisTypeConst.AudioToSoundValue, KeyWord = "khiếu nại" }, "admin");
            Assert.True(aa.Ok);

            var pp = await svc.UpsertParamPrivateAsync(new MstParamPrivate { ParamCode = "MAX_RETRY_W9", NetworkID = "NW_DEFAULT", ParamValue = "5" }, "admin");
            Assert.True(pp.Ok);
            var ppUpd = await svc.UpsertParamPrivateAsync(new MstParamPrivate { ParamCode = "MAX_RETRY_W9", ParamValue = "8" }, "admin");
            Assert.True(ppUpd.Ok);
            Assert.Equal("8", ppUpd.Data!.ParamValue);

            Assert.True((await svc.DeleteParamPrivateAsync("MAX_RETRY_W9")).Ok);
            Assert.True((await svc.DeleteAudioAnalysisSearchAsync(aa.Data!.Id)).Ok);
            Assert.True((await svc.DeleteCateShareTypeAsync("PARTNER_W9")).Ok);
            Assert.True((await svc.DeleteBulletinTypeAsync("ALERT_W9")).Ok);
        }
    }

    [Fact]
    public async Task AuditQueueW8_ETTicketSLARemind_And_ScopedEmptyGuard()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            // 1) Canonical NotifyType spelling: ETTicketSLARemind (2 Ts)
            Assert.Contains(NotifyTypeConst.AllNotifyTypes, x => x.Code == "ETTicketSLARemind");
            Assert.DoesNotContain(NotifyTypeConst.AllNotifyTypes, x => x.Code == "ETicketSLARemind");
            Assert.True(await db.MapUserInNotifyTypes.AnyAsync(x => x.UserCode == "ha@cskh.vn" && x.NotifyType == "ETTicketSLARemind"));

            // 2) Negative guard: SaveUserNotifyBatchAsync with scoped=true and empty visibleNotifyTypes returns 400 and preserves data
            var svc = new NotifyIntegrationMapService(db);
            var before = await svc.ListUserNotifiesAsync(userCode: "ha@cskh.vn");
            Assert.Equal(3, before.Count);

            var blocked = await svc.SaveUserNotifyBatchAsync(
                "ha@cskh.vn",
                selectedNotifyTypes: [],
                visibleNotifyTypes: [],
                currentUser: "admin",
                scoped: true);
            Assert.False(blocked.Ok);
            Assert.Equal(400, blocked.HttpStatus);
            Assert.Equal(NotifyIntegrationMapErr.Sys_User_Update_InvalidInput, blocked.ErrorCode);

            var after = await svc.ListUserNotifiesAsync(userCode: "ha@cskh.vn");
            Assert.Equal(3, after.Count);
        }
    }
}
