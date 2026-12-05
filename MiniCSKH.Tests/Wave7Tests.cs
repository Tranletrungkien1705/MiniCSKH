using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 7 (8 cụm 1:1 mới + 3 điểm vá Audit Wave 6):
///  1) Mst_CustomerGroup / Mst_CustomerSource / Mst_CustomerType
///  2) Mst_Province / Mst_District / Mst_Ward / Mst_Area
///  3) Mst_Org / Mst_NNT / Mst_NNTType
///  4) Cpn_CampaignAgent / Cpn_CampaignCustomerCallHist
///  5) KB_Category / KB_PostCategory / KB_PostShareType
///  6) Mst_PartnerType / Mst_Brand / Mst_Dealer
///  7) St_SurveyForm / Config_SurveyFormET / Sv_CallSurvey
///  8) ET_MetaScreenTemplate / ET_MetaColGroup / ET_MetaColGroupSpec
///  9) Audit Wave 6: CustomType OrgID/NetworkID+guards, Catalog OrgID/NetworkID, SysAccess scoped batch
/// </summary>
public class Wave7Tests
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
    public async Task Cluster1_MstCustomerCatalog_Crud_And_PartialUpdate()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new MstCustomerCatalogService(db);
            Assert.Equal(2, (await svc.SearchGroupsAsync()).Total);

            var crt = await svc.CreateGroupAsync(new MstCustomerGroup
            {
                CustomerGrpCode = "GRP_ENT",
                CustomerGrpName = "Doanh nghiệp lớn",
                CustomerGrpDesc = "Enterprise SLA",
                NetworkID = "NW_01"
            }, "admin");
            Assert.True(crt.Ok);

            var upd = await svc.UpdateGroupAsync("GRP_ENT", new MstCustomerGroupUpdateReq(CustomerGrpDesc: "Enterprise V2"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal("Doanh nghiệp lớn", upd.Data!.CustomerGrpName);
            Assert.Equal("Enterprise V2", upd.Data.CustomerGrpDesc);

            Assert.Equal(0, (await svc.SearchGroupsAsync(code: "GRP_EN")).Total);
            Assert.Equal(1, (await svc.SearchGroupsAsync(code: "GRP_ENT")).Total);
            Assert.True((await svc.DeleteGroupAsync("GRP_ENT")).Ok);

            var src = await svc.CreateSourceAsync(new MstCustomerSource { CustomerSourceCode = "SRC_FB", CustomerSourceName = "Facebook" }, "admin");
            Assert.True(src.Ok);
            Assert.True((await svc.DeleteSourceAsync("SRC_FB")).Ok);

            var typ = await svc.CreateTypeAsync(new MstCustomerType { CustomerType = "PARTNER", CustomerTypeName = "Đối tác" }, "admin");
            Assert.True(typ.Ok);
            Assert.True((await svc.DeleteTypeAsync("PARTNER")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_MstLocation_Hierarchy_And_Guards()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new MstLocationService(db);
            Assert.Equal(2, (await svc.SearchProvincesAsync()).Total);

            var prov = await svc.CreateProvinceAsync(new MstProvince { ProvinceCode = "DN", ProvinceName = "Đà Nẵng", PostCode = "550000" }, "admin");
            Assert.True(prov.Ok);

            var dist = await svc.CreateDistrictAsync(new MstDistrict { DistrictCode = "DN_HC", ProvinceCode = "DN", DistrictName = "Quận Hải Châu" }, "admin");
            Assert.True(dist.Ok);

            var ward = await svc.CreateWardAsync(new MstWard { WardCode = "DN_HC_TH", DistrictCode = "DN_HC", WardName = "Phường Thạch Thang" }, "admin");
            Assert.True(ward.Ok);

            // Guard: cannot delete Province while District exists
            var blocked = await svc.DeleteProvinceAsync("DN");
            Assert.False(blocked.Ok);
            Assert.Equal(409, blocked.HttpStatus);

            Assert.True((await svc.DeleteWardAsync("DN_HC_TH")).Ok);
            Assert.True((await svc.DeleteDistrictAsync("DN_HC")).Ok);
            Assert.True((await svc.DeleteProvinceAsync("DN")).Ok);

            var area = await svc.CreateAreaAsync(new MstArea { AreaCode = "MT", AreaName = "Miền Trung" }, "admin");
            Assert.True(area.Ok);
            Assert.True((await svc.DeleteAreaAsync("MT")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_MstOrgNnt_Crud_And_ExactSearch()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new MstOrgNntService(db);
            Assert.Equal(2, (await svc.SearchNntsAsync()).Total);

            var org = await svc.CreateOrgAsync(new MstOrg { OrgID = "ORG_DN", OrgParent = "ORG_DEFAULT", mnnt_NNTFullName = "Chi nhánh Đà Nẵng" }, "admin");
            Assert.True(org.Ok);

            var nnt = await svc.CreateNntAsync(new MstNnt
            {
                MST = "0400112233",
                NNTFullName = "Công ty Đà Nẵng",
                NNTPhone = "0236111222",
                NNTType = "CN",
                BusinessRegNo = "BRN_040011",
                AccNo = "1900123456",
                BankName = "Vietcombank"
            }, "admin");
            Assert.True(nnt.Ok);
            Assert.Equal("BRN_040011", nnt.Data!.BusinessRegNo);
            Assert.Equal("1900123456", nnt.Data.AccNo);
            Assert.Equal("Vietcombank", nnt.Data.BankName);

            var upd = await svc.UpdateNntAsync("0400112233", new MstNntUpdateReq(NNTAddress: "10 Bạch Đằng", BankName: "Techcombank"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal("0236111222", upd.Data!.NNTPhone);
            Assert.Equal("Techcombank", upd.Data.BankName);
            Assert.Equal("1900123456", upd.Data.AccNo);

            Assert.Equal(0, (await svc.SearchNntsAsync(mst: "0400112")).Total);
            Assert.Equal(1, (await svc.SearchNntsAsync(mst: "0400112233")).Total);

            Assert.True((await svc.DeleteNntAsync("0400112233")).Ok);
            Assert.True((await svc.DeleteOrgAsync("ORG_DN")).Ok);
        }
    }

    [Fact]
    public async Task Cluster4_CpnCampaignCall_Agents_And_CallHist()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CpnCampaignCallService(db);
            var firstCpn = await db.CpnCampaigns.OrderBy(c => c.Id).FirstAsync();

            var badCpn = await svc.AssignAgentAsync("NO_SUCH_CPN", "ha@cskh.vn", null, "admin");
            Assert.False(badCpn.Ok);
            Assert.Equal(CpnCampaignCallErr.Cpn_Campaign_CheckDB_CampaignCodeNotFound, badCpn.ErrorCode);

            var assign = await svc.AssignAgentAsync(firstCpn.CampaignCode, "minh@cskh.vn", "Trần Văn Minh", "admin");
            Assert.True(assign.Ok);

            var log = await svc.LogCallHistAsync(new CpnCampaignCustomerCallHist
            {
                CampaignCode = firstCpn.CampaignCode,
                AgentCode = "minh@cskh.vn",
                CustomerPhoneNo = "0988777666",
                CallTime = 95,
                CampaignCustomerCallStatus = "DONE",
                CustomerFeedBack = "Đồng ý gia hạn"
            }, "admin");
            Assert.True(log.Ok);

            var upd = await svc.UpdateCallHistAsync(log.Data!.Id, new CpnCallHistUpdateReq(Remark: "Verified"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal(95, upd.Data!.CallTime);
            Assert.Equal("Verified", upd.Data.Remark);

            Assert.True((await svc.DeleteCallHistAsync(log.Data.Id)).Ok);
            Assert.True((await svc.RemoveAgentAsync(assign.Data!.Id)).Ok);
        }
    }

    [Fact]
    public async Task Cluster5_KbCategory_ShareType_And_PostMapping()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new KbCategoryService(db);
            var badShare = await svc.CreateCategoryAsync(new KbCategory { CategoryCode = "KB_X", CategoryName = "X", CateShareType = "INVALID" }, "admin");
            Assert.False(badShare.Ok);
            Assert.Equal(KbCategoryErr.KB_Category_Save_CateShareTypeInvalid, badShare.ErrorCode);

            var crt = await svc.CreateCategoryAsync(new KbCategory { CategoryCode = "KB_API", CategoryName = "Tài liệu API", CateShareType = "PARTNER" }, "admin");
            Assert.True(crt.Ok);

            var post = await db.KbPosts.FirstAsync();
            var map = await svc.AddPostCategoryAsync(post.PostId, "KB_API", "admin");
            Assert.True(map.Ok);

            var share = await svc.SetPostShareTypeAsync(post.PostId, "PARTNER", "Share partner", "admin");
            Assert.True(share.Ok);

            Assert.True((await svc.RemovePostShareTypeAsync(share.Data!.Id)).Ok);
            Assert.True((await svc.DeleteCategoryAsync("KB_API")).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_MstPartnerDealer_Crud()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new MstPartnerDealerService(db);
            var pt = await svc.CreatePartnerTypeAsync(new MstPartnerType { PartnerType = "CTV", PartnerTypeName = "Cộng tác viên" }, "admin");
            Assert.True(pt.Ok);

            var br = await svc.CreateBrandAsync(new MstBrand { BrandCode = "SKYCS", BrandName = "SkyCS Platform" }, "admin");
            Assert.True(br.Ok);

            var dl = await svc.CreateDealerAsync(new MstDealer { DLCode = "DL_DN_01", DLName = "Đại lý Đà Nẵng", ProvinceCode = "HN", DLPhoneNo = "0905123456", InvCode = "INV_01", PMType = "CK" }, "admin");
            Assert.True(dl.Ok);
            Assert.Equal("INV_01", dl.Data!.InvCode);
            Assert.Equal("CK", dl.Data.PMType);

            var upd = await svc.UpdateDealerAsync("DL_DN_01", new MstDealerUpdateReq(Remark: "VIP Dealer"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal("0905123456", upd.Data!.DLPhoneNo);
            Assert.Equal("INV_01", upd.Data.InvCode);

            Assert.True((await svc.DeleteDealerAsync("DL_DN_01")).Ok);
            Assert.True((await svc.DeleteBrandAsync("SKYCS")).Ok);
            Assert.True((await svc.DeletePartnerTypeAsync("CTV")).Ok);
        }
    }

    [Fact]
    public async Task Cluster7_StSurveyForm_Config_And_CallSurvey()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new StSurveyFormService(db);
            var frm = await svc.CreateFormAsync(new StSurveyForm { FrmSurveyCode = "FRM_ZALO", FrmSurveyName = "Khảo sát Zalo OA" }, "admin");
            Assert.True(frm.Ok);

            var cfg = await svc.SetConfigEtAsync("FRM_ZALO", "admin");
            Assert.True(cfg.Ok);

            var sv = await svc.CreateCallSurveyAsync(new SvCallSurvey { SurveyCode = "SV_CALL_999", SurveyName = "Khảo sát #999", AgentCodeSurvey = "ha@cskh.vn" }, "admin");
            Assert.True(sv.Ok);
            var resp = await svc.RespondCallSurveyAsync("SV_CALL_999", new SvCallSurveyUpdateReq(JsonSurveyInfo: "{\"score\":5}"), "customer");
            Assert.True(resp.Ok);
            Assert.Equal("SURVEYED", resp.Data!.SurveyStatus);

            // Used guard
            frm.Data!.DTimeUsed = "2026-12-05 10:00:00";
            await db.SaveChangesAsync();
            var delBlocked = await svc.DeleteFormAsync("FRM_ZALO");
            Assert.False(delBlocked.Ok);
            Assert.Equal(StSurveyFormErr.St_SurveyForm_Save_FrmSurveyCodeUsed, delBlocked.ErrorCode);
        }
    }

    [Fact]
    public async Task Cluster8_EtMetaScreen_Template_Group_Spec_And_RefGuard()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new EtMetaScreenService(db);
            var tpl = await svc.CreateTemplateAsync(new EtMetaScreenTemplate
            {
                ETScrTplCodeSys = "TPL_WARRANTY",
                ScrTplCode = "WARRANTY",
                ScrTplName = "Màn hình bảo hành",
                FlagDefault = false
            }, "admin");
            Assert.True(tpl.Ok);

            var grp = await svc.AddGroupAsync(new EtMetaColGroup { ETScrTplCodeSys = "TPL_WARRANTY", TicketColGrpCode = "GRP_DEVICE", ColGrpName = "Thông tin thiết bị", OrderIdx = 1 }, "admin");
            Assert.True(grp.Ok);

            var spec = await svc.AddSpecAsync(new EtMetaColGroupSpec { ETScrTplCodeSys = "TPL_WARRANTY", TicketColGrpCode = "GRP_DEVICE", TicketColCfgCodeSys = "CFG_SERIAL", ColCode = "SerialNo", ColCaption = "Số Serial", ColDataType = "TEXT", JsonRenderParams = "{\"max\":50}", FlagIsNotNull = true }, "admin");
            Assert.True(spec.Ok);
            Assert.Equal("{\"max\":50}", spec.Data!.JsonRenderParams);

            var det = await svc.GetDetailAsync("TPL_WARRANTY");
            Assert.Single(det!.Groups);
            Assert.Single(det.Specs);

            var upd = await svc.UpdateTemplateAsync("TPL_WARRANTY", new EtMetaScreenUpdateReq(FlagDefault: true), "admin");
            Assert.True(upd.Ok);
            Assert.True(upd.Data!.FlagDefault);

            Assert.True((await svc.DeleteTemplateAsync("TPL_WARRANTY")).Ok);
        }
    }

    [Fact]
    public async Task Wave6_Audit_Fixes_Verified()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            // 1) MstTicketTypeService.CreateCustomTypeAsync & UpdateCustomTypeAsync guards
            var ttSvc = new MstTicketTypeService(db);
            var ct = await ttSvc.CreateCustomTypeAsync(new MstTicketCustomType
            {
                OrgID = "ORG_HCM",
                NetworkID = "NW_HCM",
                TicketCustomType = "CT_AUDIT",
                AgentTicketCustomTypeName = "Audit Custom",
                CustomerTicketCustomTypeName = "Audit KH"
            }, "admin");
            Assert.True(ct.Ok);
            Assert.Equal("ORG_HCM", ct.Data!.OrgID);
            Assert.Equal("NW_HCM", ct.Data.NetworkID);

            var badUpd = await ttSvc.UpdateCustomTypeAsync("CT_AUDIT", new MstTicketCustomTypeUpdateReq(AgentTicketCustomTypeName: "   "), "admin");
            Assert.False(badUpd.Ok);
            Assert.Equal(400, badUpd.HttpStatus);
            Assert.Equal(MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidAgentTicketCustomTypeName, badUpd.ErrorCode);

            // 2) MstTicketCatalogService preserves OrgID & NetworkID
            var catSvc = new MstTicketCatalogService(db);
            var st = await catSvc.CreateStatusAsync(new MstTicketStatus
            {
                OrgID = "ORG_HCM",
                NetworkID = "NW_HCM",
                TicketStatus = "ST_AUDIT",
                AgentTicketStatusName = "Audit",
                CustomerTicketStatusName = "Audit"
            }, "admin");
            Assert.True(st.Ok);
            Assert.Equal("ORG_HCM", st.Data!.OrgID);
            Assert.Equal("NW_HCM", st.Data.NetworkID);

            // 3) SysAccessService.SaveGroupAccessBatchAsync with visibleObjectCodes does NOT wipe hidden modules
            var accSvc = new SysAccessService(db);
            var before = await accSvc.ListAccessAsync("GRP_ADMIN");
            Assert.Contains(before, a => a.ObjectCode == "MNU_CPN_ZALO"); // thuộc MOD_CAMPAIGN

            // Chỉ lưu trong scope MOD_ETICKET
            var eticketObjects = (await accSvc.SearchObjectsAsync(serviceCode: "MOD_ETICKET")).Items.Select(o => o.ObjectCode).ToList();
            var saveScoped = await accSvc.SaveGroupAccessBatchAsync("GRP_ADMIN", ["MNU_ETICKET_LIST"], "admin", eticketObjects);
            Assert.True(saveScoped.Ok);

            var after = await accSvc.ListAccessAsync("GRP_ADMIN");
            Assert.Contains(after, a => a.ObjectCode == "MNU_CPN_ZALO"); // không bị xóa!
            Assert.Contains(after, a => a.ObjectCode == "MNU_ETICKET_LIST");
            Assert.DoesNotContain(after, a => a.ObjectCode == "BTN_ETICKET_UPDATE_OTHERDEPARTMENT");
        }
    }
}
