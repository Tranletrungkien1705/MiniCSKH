using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Controllers;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 10 (8 cụm 1:1 mới — 56 bảng + 5 mục AUDIT_FIX_QUEUE_MiniCSKH_W9):
///  1) TaxPaymentConfig (Mst_VATRate / Mst_PaymentTerm / iNOS_Mst_BizField / Mst_Sys_Config)
///  2) CustomerExt (Mst_CustomerDefaultTiket / Mst_CustomerUserManager / UserOwner_Customer* / ZaloFollower / Images)
///  3) ZaloOaChannel (MstSv_Mst_OA / Zalo_Account / ZaloOA / ZaloTemplateDtl / Mst_ImagePrivateConfig) — anti-wipe ListParamsJson
///  4) SoundImprove (OrgCall / SvImp_SvImprv / SvImp_SvImprvCallTalkTime / SvImp_SvImprvHonorific / SvImp_AudioAnalysisDtl) — tx delete
///  5) ProductServiceOrder (Prd_ProductID / Prd_BOM / Product_CustomField / Mst_ProductImages / Ser_ROProductPart / Ser_ROProductService)
///  6) CallCampaignReport (Rpt_Call* / Rpt_Campaign* / Rpt_Cpn_*)
///  7) EticketSlaReport (Rpt_ET_* / Rpt_Criteria* / Rpt_TicketReceptionStatus)
///  8) NetworkSeqRptAdmin (MstSv_OrgInNetwork / MstSv_Sys_User / Seq_Common / RptSv_Sys_* / Mst_Country / OS_Inos_Order / OS_Invoice_InvoiceTemp) + W9 Audit Queue
/// </summary>
public class Wave10Tests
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
    public async Task Cluster1_TaxPaymentConfig_Crud_Negative_And_ExactFilter()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new TaxPaymentConfigService(db);

            // Negative 400
            var badVat = await svc.CreateVatRateAsync(new MstVatRate { VATRateCode = "", VATRate = -1 }, "admin");
            Assert.False(badVat.Ok);
            Assert.Equal(400, badVat.HttpStatus);
            Assert.Equal(TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Create, badVat.ErrorCode);

            // Create + Conflict 409 + Update + Delete
            var vat = await svc.CreateVatRateAsync(new MstVatRate { VATRateCode = "VAT5", VATRate = 5m, VATDesc = "Ưu đãi 5%" }, "admin");
            Assert.True(vat.Ok);
            var dupVat = await svc.CreateVatRateAsync(new MstVatRate { VATRateCode = "VAT5", VATRate = 5m }, "admin");
            Assert.Equal(409, dupVat.HttpStatus);
            Assert.True((await svc.UpdateVatRateAsync("VAT5", new MstVatRateUpdateReq(VATDesc: "Thuế 5% mới"), "admin")).Ok);
            Assert.Equal(5m, (await svc.GetVatRateAsync("VAT5"))!.VATRate);
            Assert.NotEmpty(await svc.ListVatRatesAsync());

            // Mst_PaymentTerm negative + CRUD + exact ==
            var badPt = await svc.CreatePaymentTermAsync(new MstPaymentTerm { PaymentTermCode = "PT_BAD", PaymentTermName = "" }, "admin");
            Assert.Equal(400, badPt.HttpStatus);
            Assert.Equal(TaxPaymentConfigErr.Mst_PaymentTerm_Save_InvalidPaymentTermName, badPt.ErrorCode);

            var pt = await svc.CreatePaymentTermAsync(new MstPaymentTerm { PaymentTermCode = "PT_NET45", PaymentTermName = "Công nợ 45 ngày", OwedDay = 45, CreditLimit = 90000000m, DepositPercent = 15m }, "admin");
            Assert.True(pt.Ok);
            Assert.Equal(0, (await svc.SearchPaymentTermsAsync(paymentTermCode: "PT_NET")).Total);
            Assert.Equal(1, (await svc.SearchPaymentTermsAsync(paymentTermCode: "PT_NET45")).Total);

            var nf = await svc.UpdatePaymentTermAsync("NO_SUCH", new MstPaymentTermUpdateReq(OwedDay: 10), "admin");
            Assert.Equal(404, nf.HttpStatus);
            Assert.Equal(TaxPaymentConfigErr.Mst_PaymentTerm_CheckDB_PaymentTermNotFound, nf.ErrorCode);

            // BizField + SysConfig
            Assert.True((await svc.CreateBizFieldAsync(new InosMstBizField { BizFieldCode = "BF_AUTO", BizFieldName = "Ô tô" }, "admin")).Ok);
            var cfg = await svc.UpsertSysConfigAsync(new MstSysConfig { NetworkID = "NW_DEFAULT", FlagCurrency = "0", FlagUPVAT = "1" }, "admin");
            Assert.True(cfg.Ok);
            Assert.Equal("0", cfg.Data!.FlagCurrency);

            Assert.True((await svc.DeletePaymentTermAsync("PT_NET45")).Ok);
            Assert.True((await svc.DeleteVatRateAsync("VAT5")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_CustomerExt_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CustomerExtService(db);

            var badDef = await svc.UpsertDefaultTiketAsync(new MstCustomerDefaultTiket { SrcOrgID = "", CustomerCodeSys = "" });
            Assert.Equal(400, badDef.HttpStatus);
            Assert.Equal(CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, badDef.ErrorCode);

            var def = await svc.UpsertDefaultTiketAsync(new MstCustomerDefaultTiket { SrcOrgID = "ORG_W10", CustomerCodeSys = "CUS_W10", Remark = "Mặc định" });
            Assert.True(def.Ok);
            Assert.True((await svc.UpdateDefaultTiketAsync("ORG_W10", new MstCustomerDefaultTiketUpdateReq(Remark: "Mới"))).Ok);
            Assert.Equal("CUS_W10", (await svc.ListDefaultTiketsAsync("ORG_W10"))[0].CustomerCodeSys);

            var mng = await svc.AddUserManagerAsync(new MstCustomerUserManager { CustomerCodeSys = "CUS_W10", UserCodeMng = "ha@cskh.vn" }, "admin");
            Assert.True(mng.Ok);
            Assert.Equal(409, (await svc.AddUserManagerAsync(new MstCustomerUserManager { CustomerCodeSys = "CUS_W10", UserCodeMng = "ha@cskh.vn" }, "admin")).HttpStatus);

            var o10 = await svc.AddOwnerV10Async(new UserOwnerCustomer { UserCode = "ha@cskh.vn", CustomerCodeSys = "CUS_W10" }, "admin");
            var o20 = await svc.AddOwnerV20Async(new UserOwnerCustomerV20 { UserCode = "minh@cskh.vn", CustomerCodeSys = "CUS_W10" }, "admin");
            var zf = await svc.AddZaloFollowerAsync(new MstCustomerZaloUserFollower { CustomerCodeSys = "CUS_W10", ZaloUserFollowerId = "ZF_W10", Display_Name = "Zalo W10" }, "admin");
            var si = await svc.AddSourceImageAsync(new MstCustomerSourceImage { CustomerSourceCode = "ZALO", ImageName = "zalo.png" }, "admin");
            var ti = await svc.AddTypeImageAsync(new MstCustomerTypeImage { CustomerType = "CANHAN", ImageName = "person.png" }, "admin");
            Assert.True(o10.Ok && o20.Ok && zf.Ok && si.Ok && ti.Ok);

            Assert.True((await svc.DeleteTypeImageAsync(ti.Data!.Id)).Ok);
            Assert.True((await svc.DeleteSourceImageAsync(si.Data!.Id)).Ok);
            Assert.True((await svc.DeleteZaloFollowerAsync(zf.Data!.Id)).Ok);
            Assert.True((await svc.DeleteOwnerV20Async(o20.Data!.Id)).Ok);
            Assert.True((await svc.DeleteOwnerV10Async(o10.Data!.Id)).Ok);
            Assert.True((await svc.DeleteUserManagerAsync(mng.Data!.Id)).Ok);
            Assert.True((await svc.DeleteDefaultTiketAsync("ORG_W10")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_ZaloOaChannel_Crud_AntiWipe_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new ZaloOaChannelService(db);

            var badOa = await svc.CreateMstSvOaAsync(new MstSvMstOa { OAID = "", OAName = "" }, "admin");
            Assert.Equal(400, badOa.HttpStatus);
            Assert.Equal(ZaloOaChannelErr.MstSv_Mst_OA_GetByOAIDX, badOa.ErrorCode);

            var oa = await svc.CreateMstSvOaAsync(new MstSvMstOa { OAID = "OA_W10", OAName = "OA Wave 10" }, "admin");
            Assert.True(oa.Ok);
            Assert.Equal(409, (await svc.CreateMstSvOaAsync(new MstSvMstOa { OAID = "OA_W10", OAName = "Dup" }, "admin")).HttpStatus);
            Assert.Equal(404, (await svc.UpdateMstSvOaAsync("NO_OA", new MstSvMstOaUpdateReq(OAName: "X"), "admin")).HttpStatus);

            var acc = await svc.CreateZaloAccountAsync(new ZaloAccount { User_id = "ZU_W10", Display_name = "Khách W10" }, "admin");
            var zoa = await svc.CreateZaloOaConfigAsync(new ZaloOaConfig { ZaloId = "ZOA_W10", Name = "Kênh W10" });
            Assert.True(acc.Ok && zoa.Ok);

            // Template anti-wipe ListParamsJson
            var tpl = await svc.CreateTemplateAsync(new ZaloTemplateDtlRec { TemplateId = "TPL_W10", TemplateName = "Mẫu W10", ListParamsJson = "[{\"name\":\"code\"}]", Price = 250m });
            Assert.True(tpl.Ok);
            var updTpl = await svc.UpdateTemplateAsync("TPL_W10", new ZaloTemplateDtlUpdateReq(TemplateName: "Mẫu W10 Pro"));
            Assert.True(updTpl.Ok);
            Assert.Contains("code", updTpl.Data!.ListParamsJson);

            Assert.True((await svc.UpsertImageConfigAsync(new MstImagePrivateConfig { NetworkID = "NW_W10", JsonListImage = "[\"/a.png\"]" })).Ok);
            Assert.True((await svc.DeleteTemplateAsync("TPL_W10")).Ok);
            Assert.True((await svc.DeleteZaloOaConfigAsync("ZOA_W10")).Ok);
            Assert.True((await svc.DeleteZaloAccountAsync("ZU_W10")).Ok);
            Assert.True((await svc.DeleteMstSvOaAsync("OA_W10")).Ok);
        }
    }

    [Fact]
    public async Task Cluster4_SoundImprove_Crud_TxDelete_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new SoundImproveService(db);

            Assert.Equal(400, (await svc.CreateSvImprvAsync(new SvImpSvImprv { SvImprvCodeSys = "", SvImprvName = "" }, "admin")).HttpStatus);
            var imp = await svc.CreateSvImprvAsync(new SvImpSvImprv { SvImprvCodeSys = "SVIMP_W10", SvImprvName = "Chuẩn W10" }, "admin");
            Assert.True(imp.Ok);
            Assert.True((await svc.CreateTalkTimeAsync(new SvImpSvImprvCallTalkTime { SvImprvCodeSys = "SVIMP_W10", SvImprvItCode = "TT_W10", TalkTimeMinValue = 15, TalkTimeMaxValue = 180 }, "admin")).Ok);
            Assert.True((await svc.CreateHonorificAsync(new SvImpSvImprvHonorific { SvImprvCodeSys = "SVIMP_W10", WordDesc = "Dạ vâng" }, "admin")).Ok);
            var aa = await svc.CreateAudioAnalysisAsync(new SvImpAudioAnalysisDtl { AudioAnalysisCodeSys = "AA_W10", CallId = "CALL_W10", TalkTime = 90 }, "admin");
            Assert.True(aa.Ok);

            // Cascade tx delete
            Assert.True((await svc.DeleteSvImprvAsync("SVIMP_W10")).Ok);
            Assert.Empty(await svc.ListTalkTimesAsync("SVIMP_W10"));
            Assert.Empty(await svc.ListHonorificsAsync("SVIMP_W10"));
            Assert.True((await svc.DeleteAudioAnalysisAsync(aa.Data!.Id)).Ok);
        }
    }

    [Fact]
    public async Task Cluster5_ProductServiceOrder_Crud_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new ProductServiceOrderService(db);

            var badPrd = await svc.CreateProductIdAsync(new PrdProductId { ProductID = "", SpecCode = "" }, "admin");
            Assert.Equal(400, badPrd.HttpStatus);
            Assert.Equal(ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Create, badPrd.ErrorCode);

            var prd = await svc.CreateProductIdAsync(new PrdProductId { ProductID = "SN-W10-01", SpecCode = "SPEC_W10", Buyer = "Khách W10" }, "admin");
            Assert.True(prd.Ok);
            Assert.True((await svc.UpdateProductIdAsync("SN-W10-01", new PrdProductIdUpdateReq(WarrantyDuration: 24), "admin")).Ok);
            Assert.Equal(24, (await svc.GetProductIdAsync("SN-W10-01"))!.WarrantyDuration);

            var bom = await svc.CreateBomAsync(new PrdBom { ProductCodeParent = "P_W10", ProductCode = "C_W10", Qty = 2m }, "admin");
            var cf = await svc.CreateCustomFieldAsync(new ProductCustomField { ProductCustomFieldCode = "CF_W10", ProductCustomFieldName = "Màu vỏ" }, "admin");
            var img = await svc.AddProductImageAsync(new MstProductImage { ProductCode = "P_W10", ProductImageName = "p10.png" }, "admin");
            var part = await svc.AddRoPartAsync(new SerRoProductPart { RONoSys = "RO_W10", ProductCodePart = "PART_W10", Qty = 3m });
            var rsvc = await svc.AddRoServiceAsync(new SerRoProductService { RONoSys = "RO_W10", ProductCodeService = "SVC_W10", Qty = 1m });
            Assert.True(bom.Ok && cf.Ok && img.Ok && part.Ok && rsvc.Ok);

            Assert.True((await svc.DeleteRoServiceAsync(rsvc.Data!.Id)).Ok);
            Assert.True((await svc.DeleteRoPartAsync(part.Data!.Id)).Ok);
            Assert.True((await svc.DeleteProductImageAsync(img.Data!.Id)).Ok);
            Assert.True((await svc.DeleteCustomFieldAsync("CF_W10")).Ok);
            Assert.True((await svc.DeleteBomAsync(bom.Data!.Id)).Ok);
            Assert.True((await svc.DeleteProductIdAsync("SN-W10-01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_And_7_Reports_Crud_Search_And_Negative()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var cSvc = new CallCampaignReportService(db);
            Assert.Equal(400, (await cSvc.CreateCallHistoryAsync(new RptCallHistory { SrcId = "" })).HttpStatus);
            var ch = await cSvc.CreateCallHistoryAsync(new RptCallHistory { SrcId = "CALL_RPT_W10", CallType = "OUTBOUND", RemoteNumber = "0999888777", TalkTime = 75 });
            Assert.True(ch.Ok);
            Assert.Equal(1, (await cSvc.SearchCallHistoryAsync(callType: "OUTBOUND", keyword: "CALL_RPT_W10")).Total);
            Assert.True((await cSvc.CreateCallSummaryAsync(new RptCallSummary { PeriodLabel = "2026-W10", Total = 50, TalkTime_Average = 110m })).Ok);
            Assert.True((await cSvc.CreateCampaignResultCallAsync(new RptCpnCampaignResultCall { CampaignCode = "CPN_W10", QtySumCtm = 20, QtyDone = 15 })).Ok);

            var eSvc = new EticketSlaReportService(db);
            Assert.Equal(400, (await eSvc.CreateSynthesisAsync(new RptEtTicketSynthesis { PeriodLabel = "" })).HttpStatus);
            Assert.True((await eSvc.CreateSynthesisAsync(new RptEtTicketSynthesis { PeriodLabel = "2026-W10", SLAResponseRate = 95.5m })).Ok);
            Assert.True((await eSvc.CreateVolatilityAsync(new RptEtTicketVolatility { TicketID = "ET_W10_01", TicketStatus = "OPEN", TicketName = "Test W10" })).Ok);
            Assert.Equal(1, (await eSvc.SearchVolatilityAsync(ticketId: "ET_W10_01")).Total);
            Assert.True((await eSvc.CreateSlaByOrgAsync(new RptEtTicketSlaByOrg { SrcOrgID = "ORG_W10", OrgName = "Đơn vị W10", RateETMeetSLA = 98m })).Ok);
            Assert.True((await eSvc.CreateCreditFundEticketAsync(new RptCriteriaCreditFundEticket { PeriodType = "CUR", UserName = "Agent W10", Qty = 12 })).Ok);
        }
    }

    [Fact]
    public async Task Cluster8_NetworkSeqRptAdmin_Crud_TxSequence_And_TenantIsolation()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new NetworkSeqRptAdminService(db);

            Assert.Equal(400, (await svc.CreateOrgInNetworkAsync(new MstSvOrgInNetwork { NetworkID = "", MST = "123" })).HttpStatus);
            Assert.Equal(400, (await svc.CreateMstSvUserAsync(new MstSvSysUser { UserCode = "", UserName = "A" }, "admin")).HttpStatus);

            var u = await svc.CreateMstSvUserAsync(new MstSvSysUser { UserCode = "u_w10", UserName = "User W10", UserPassword = "secret" }, "admin");
            Assert.True(u.Ok);
            // Password hidden from JSON serialization
            var json = JsonSerializer.Serialize(u.Data);
            Assert.DoesNotContain("secret", json);

            // Atomic sequence inside transaction
            var s1 = await svc.NextSequenceAsync("W10_SEQ", "W10-");
            var s2 = await svc.NextSequenceAsync("W10_SEQ");
            Assert.True(s1.Ok && s2.Ok);
            Assert.Equal("W10-000001", s1.NextCode);
            Assert.Equal("W10-000002", s2.NextCode);

            // Anti-wipe DetailListJson on OS_Inos_Order
            var ord = await svc.CreateInosOrderAsync(new OsInosOrder { PaymentCode = "ORD_W10", TotalCost = 500000m, DetailListJson = "[{\"pkg\":\"PRO\"}]" }, "admin");
            Assert.True(ord.Ok);
            var updOrd = await svc.UpdateInosOrderAsync(ord.Data!.Id, new OsInosOrderUpdateReq(PaymentStatusDesc: "Đã thanh toán"));
            Assert.True(updOrd.Ok);
            Assert.Contains("PRO", updOrd.Data!.DetailListJson);

            // Multi-tenant isolation check
            var otherOpt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            using var otherDb = new AppDbContext(otherOpt, new TenantContext { OrgId = Guid.NewGuid() });
            var otherSvc = new NetworkSeqRptAdminService(otherDb);
            Assert.Empty(await otherSvc.ListMstSvUsersAsync());
        }
    }

    [Fact]
    public async Task AuditQueueW9_Fixes_Verified()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            // 1) CarCustomerV20 full 71-column update & create DTO
            var carSvc = new CarCustomerV20Service(db);
            var crt = await carSvc.CreateCustomerV20Async(new MstCustomerV20 { CustomerCodeSys = "CUS_W9_AUDIT", CustomerName = "Audit W9" }, null, "admin");
            Assert.True(crt.Ok);
            var upd = await carSvc.UpdateCustomerV20Async("CUS_W9_AUDIT", new MstCustomerV20UpdateReq(
                CustomerAvatarName: "avatar.png",
                GovIDCardPlace: "Hà Nội",
                Fax: "02438889999",
                Coordinates: "21.0285,105.8542",
                CustomerSourceNameActual: "Facebook Ads"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal("avatar.png", upd.Data!.CustomerAvatarName);
            Assert.Equal("Hà Nội", upd.Data.GovIDCardPlace);
            Assert.Equal("02438889999", upd.Data.Fax);
            Assert.Equal("21.0285,105.8542", upd.Data.Coordinates);
            Assert.Equal("Facebook Ads", upd.Data.CustomerSourceNameActual);

            // 2) MstSvInosUser.Password has [JsonIgnore] -> not leaked on GET JSON serialization
            var inosSvc = new InosMasterService(db);
            var inosUsr = await inosSvc.CreateUserAsync(new MstSvInosUser { Email = "sec_w9@cskh.vn", Name = "Sec W9", Password = "PlainPassword123!" }, "admin");
            Assert.True(inosUsr.Ok);
            var usrJson = JsonSerializer.Serialize(inosUsr.Data);
            Assert.DoesNotContain("PlainPassword123!", usrJson);
        }
    }
}
