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
/// Kiểm thử Wave 11 (8 cụm 1:1 — 57 bảng) + 4 mục AUDIT_FIX_QUEUE_MiniCSKH_W10.
/// </summary>
public class Wave11Tests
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
    public async Task Cluster1_EtTicketConfigRated_Crud_Negative_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new EtTicketConfigRatedService(db);

            // Negative 400
            var badCol = await svc.UpsertViewColumnAsync(new ConfigViewETColumn { ColCodeSys = "" }, "admin");
            Assert.Equal(400, badCol.HttpStatus);
            Assert.Equal(EtTicketConfigRatedErr.ConfigViewETColumnUpdate_InvalidInput, badCol.ErrorCode);

            // Upsert + Partial Update + Delete
            Assert.True((await svc.UpsertViewColumnAsync(new ConfigViewETColumn { ColCodeSys = "COL_W11", ColCode = "W11", ColCaption = "Cột W11", OrderIdx = 5 }, "admin")).Ok);
            Assert.True((await svc.UpdateViewColumnAsync("COL_W11", new ConfigViewETColumnUpdateReq(ColCaption: "Cột W11 Mới"), "admin")).Ok);
            Assert.Equal(404, (await svc.UpdateViewColumnAsync("NO_COL", new ConfigViewETColumnUpdateReq(), "admin")).HttpStatus);

            // Rated anti-wipe RatedJsonInfo
            var rated = await svc.SaveTicketRatedAsync(new EtTicketRated { TicketID = "ET_W11", RatedJsonInfo = "{\"SCORE\":5}" }, "admin");
            Assert.True(rated.Ok);
            var upd = await svc.UpdateTicketRatedAsync(rated.Data!.Id, new EtTicketRatedUpdateReq(FlagRated: "1"), "admin");
            Assert.Equal("{\"SCORE\":5}", upd.Data!.RatedJsonInfo);

            // RemindWork + SurveyTicketGen + EmailNoti
            Assert.Equal(400, (await svc.AddRemindWorkAsync(new EtTicketRemindWork { TicketID = "ET_W11", AgentCode = "" }, "admin")).HttpStatus);
            var rw = await svc.AddRemindWorkAsync(new EtTicketRemindWork { TicketID = "ET_W11", AgentCode = "ha@cskh.vn", RemindWork = "Gọi lại KH" }, "admin");
            Assert.True(rw.Ok);
            Assert.True((await svc.CreateSurveyTicketGenAsync(new CpnSurveyTicketGen { CpnSvTicketCode = "SV_W11", TicketID = "ET_W11" })).Ok);
            Assert.True((await svc.UpsertEmailNotiConfigAsync(new ConfigEmailNotiCallNoRecord { SrcOrgID = "ORG_W11", EmailList = "a@b.vn" }, "admin")).Ok);

            Assert.True((await svc.DeleteRemindWorkAsync(rw.Data!.Id)).Ok);
            Assert.True((await svc.DeleteTicketRatedAsync(rated.Data.Id)).Ok);
            Assert.True((await svc.DeleteViewColumnAsync("COL_W11")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_OmniChannelBiz_Crud_Negative_And_ExactFilter()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new OmniChannelBizService(db);

            Assert.Equal(400, (await svc.CreateBizTypeAsync(new MstBizType { BizType = "", BizTypeName = "" }, "admin")).HttpStatus);
            Assert.True((await svc.CreateBizTypeAsync(new MstBizType { BizType = "SURVEY_W11", BizTypeName = "Khảo sát W11" }, "admin")).Ok);
            Assert.Equal(409, (await svc.CreateBizTypeAsync(new MstBizType { BizType = "SURVEY_W11", BizTypeName = "Dup" }, "admin")).HttpStatus);

            Assert.True((await svc.CreateBizColumnAsync(new MstBizColumn { BizType = "SURVEY_W11", BizCol = "Score", BizColName = "Điểm" }, "admin")).Ok);
            Assert.True((await svc.SaveChannelEmailConfigAsync(new MstChannelEmailConfig { MailFrom = "w11@cskh.vn", MailTo = "to@cskh.vn" }, "admin")).Ok);
            Assert.True((await svc.CreateChannelSmsAsync(new MstChannelSms { ChannelSMSCode = "SMS_W11", BrandName = "W11BRAND" }, "admin")).Ok);
            Assert.True((await svc.CreateSourceDataAsync(new MstSourceData { SourceDataCode = "SD_W11", SourceDataName = "Nguồn W11" }, "admin")).Ok);
            Assert.True((await svc.CreateParamFormTypeAsync(new MstParamSubmissFormType { ParamSFType = "TYPE_W11", ParamSFTypeName = "Loại W11" }, "admin")).Ok);
            var pf = await svc.CreateParamFormAsync(new MstParamSubmissForm { ParamSFCode = "PF_W11", ParamSFType = "TYPE_W11", ParamSFName = "Tham số W11", ParamSFValue = "{{X}}" }, "admin");
            Assert.True(pf.Ok);

            // Exact == filter check
            Assert.Empty(await svc.ListBizTypesAsync("SURVEY_W1"));
            Assert.Single(await svc.ListBizTypesAsync("SURVEY_W11"));

            Assert.True((await svc.DeleteParamFormAsync("PF_W11")).Ok);
            Assert.True((await svc.DeleteParamFormTypeAsync("TYPE_W11")).Ok);
            Assert.True((await svc.DeleteSourceDataAsync("SD_W11")).Ok);
            Assert.True((await svc.DeleteChannelSmsAsync("SMS_W11")).Ok);
            Assert.True((await svc.DeleteBizColumnAsync("SURVEY_W11", "Score")).Ok);
            Assert.True((await svc.DeleteBizTypeAsync("SURVEY_W11")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_ColumnConfigCatalog_Crud_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new ColumnConfigCatalogService(db);

            Assert.Equal(400, (await svc.CreateCampaignColAsync(new MstCampaignColumnConfig { CampaignColCfgCode = "", CampaignColCfgName = "X" }, "admin")).HttpStatus);
            var cc = await svc.CreateCampaignColAsync(new MstCampaignColumnConfig { CampaignColCfgCode = "CCF_W11", CampaignColCfgName = "Cột W11", JsonListOption = "[{\"Key\":\"A\"}]" }, "admin");
            Assert.True(cc.Ok);
            var upd = await svc.UpdateCampaignColAsync("CCF_W11", new MstCampaignColCfgUpdateReq(CampaignColCfgName: "Cột W11 V2"), "admin");
            Assert.Equal("[{\"Key\":\"A\"}]", upd.Data!.JsonListOption); // Anti-wipe

            Assert.True((await svc.CreateTicketColAsync(new MstTicketColumnConfig { TicketColCfgCode = "TCF_W11", TicketColCfgName = "Cột Ticket W11" }, "admin")).Ok);
            Assert.True((await svc.CreateColGroupAsync(new MstColumnConfigGroup { ColumnConfigGrpCode = "GRP_W11", ColumnGrpName = "Nhóm W11" })).Ok);
            Assert.True((await svc.CreateContactChannelAsync(new MstContactChannel { ContactChannel = "VIBER_W11", AgentContactChannelName = "Viber", CustomerContactChannelName = "Viber" }, "admin")).Ok);
            Assert.True((await svc.CreateSatisfactionRatingAsync(new MstSatisfactionRating { SatisfactionRatingCode = "EXCELLENT_W11", SatisfactionRatingName = "Xuất sắc", RatingScore = 5 }, "admin")).Ok);

            Assert.Equal(404, (await svc.DeleteSatisfactionRatingAsync("NO_SUCH")).HttpStatus);
            Assert.True((await svc.DeleteSatisfactionRatingAsync("EXCELLENT_W11")).Ok);
            Assert.True((await svc.DeleteContactChannelAsync("VIBER_W11")).Ok);
            Assert.True((await svc.DeleteColGroupAsync("GRP_W11")).Ok);
            Assert.True((await svc.DeleteTicketColAsync("TCF_W11")).Ok);
            Assert.True((await svc.DeleteCampaignColAsync("CCF_W11")).Ok);
        }
    }

    [Fact]
    public async Task Cluster4_CustomerContactExt_Crud_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CustomerContactExtService(db);

            Assert.Equal(400, (await svc.AddPhoneAsync(new MstCustomerPhone { CustomerCodeSys = "", CtmPhoneNo = "090" }, "admin")).HttpStatus);
            var ph = await svc.AddPhoneAsync(new MstCustomerPhone { CustomerCodeSys = "CUS_W11", CtmPhoneNo = "0988777666" }, "admin");
            var em = await svc.AddEmailAsync(new MstCustomerEmail { CustomerCodeSys = "CUS_W11", CtmEmail = "w11@cus.vn" }, "admin");
            var gv = await svc.AddGovIdAsync(new MstCustomerGovId { CustomerCodeSys = "CUS_W11", GovID = "001099001122" }, "admin");
            var im = await svc.AddGroupImageAsync(new MstCustomerGroupImage { CustomerGrpCode = "VIP", ImageName = "vip2.png" }, "admin");
            Assert.True(ph.Ok && em.Ok && gv.Ok && im.Ok);

            var nnt = await svc.CreateCustomerNntAsync(new MstCustomerNnt { CustomerNNTCode = "CNNT_W11", CustomerNNTName = "Cty W11", MST = "0109998887" }, "admin");
            Assert.True(nnt.Ok);
            Assert.Equal(409, (await svc.CreateCustomerNntAsync(new MstCustomerNnt { CustomerNNTCode = "CNNT_W11", CustomerNNTName = "Dup" }, "admin")).HttpStatus);
            Assert.True((await svc.UpdateCustomerNntAsync("CNNT_W11", new MstCustomerNntUpdateReq(CustomerNNTName: "Cty W11 V2"), "admin")).Ok);

            Assert.True((await svc.UpsertDynamicFieldAsync(new CustomerDynamicField { SrcOrgID = "ORG_W11", Detail = "[{\"k\":\"v\"}]" }, "admin")).Ok);
            Assert.Equal("[{\"k\":\"v\"}]", (await svc.UpsertDynamicFieldAsync(new CustomerDynamicField { SrcOrgID = "ORG_W11", FlagActive = "1" }, "admin")).Data!.Detail);

            Assert.True((await svc.CreateCustomerSalesAsync(new CustomerSales { Month = "2026-12", CustomerCodeSys = "CUS_W11", SalesLevel0 = 5000000m }, "admin")).Ok);
            Assert.True((await svc.CreateMdMetaColumnAsync(new MdMetaColumn { ColCodeSys = "MD_W11", ColCaption = "Trường W11" })).Ok);

            Assert.True((await svc.DeleteMdMetaColumnAsync("MD_W11")).Ok);
            Assert.True((await svc.DeleteCustomerNntAsync("CNNT_W11")).Ok);
            Assert.True((await svc.DeleteGroupImageAsync(im.Data!.Id)).Ok);
            Assert.True((await svc.DeleteGovIdAsync(gv.Data!.Id)).Ok);
            Assert.True((await svc.DeleteEmailAsync(em.Data!.Id)).Ok);
            Assert.True((await svc.DeletePhoneAsync(ph.Data!.Id)).Ok);
        }
    }

    [Fact]
    public async Task Cluster5_ProductCatalogExt_Crud_And_TxCascadeDelete()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new ProductCatalogExtService(db);

            Assert.Equal(400, (await svc.CreateSpecPriceAsync(new MstSpecPrice { SpecCode = "S", UnitCode = "U", BuyPrice = -10 }, "admin")).HttpStatus);
            Assert.True((await svc.CreateModelAsync(new MstModel { ModelCode = "MDL_W11", ModelName = "Model W11" }, "admin")).Ok);
            Assert.True((await svc.CreateProductTypeAsync(new MstProductType { ProductType = "PT_W11", ProductTypeName = "Loại W11" })).Ok);
            Assert.True((await svc.CreateUnitAsync(new MstUnit { UnitCode = "UNIT_W11", UnitName = "Hộp W11" }, "admin")).Ok);
            Assert.True((await svc.CreateSpecAsync(new MstSpec { SpecCode = "SPEC_W11", SpecName = "Spec W11", ModelCode = "MDL_W11" }, "admin")).Ok);
            Assert.True((await svc.CreateSpecPriceAsync(new MstSpecPrice { SpecCode = "SPEC_W11", UnitCode = "UNIT_W11", BuyPrice = 100m, SellPrice = 200m }, "admin")).Ok);
            Assert.True((await svc.CreatePrdIdCustomFieldAsync(new PrdPrdIdCustomField { PrdCustomFieldCode = "CF_W11", PrdCustomFieldName = "Thuộc tính W11" }, "admin")).Ok);

            // Cascade tx delete Spec -> deletes SpecPrice
            Assert.True((await svc.DeleteSpecAsync("SPEC_W11")).Ok);
            Assert.Empty(await svc.ListSpecPricesAsync(specCode: "SPEC_W11"));

            Assert.True((await svc.DeletePrdIdCustomFieldAsync("CF_W11")).Ok);
            Assert.True((await svc.DeleteUnitAsync("UNIT_W11")).Ok);
            Assert.True((await svc.DeleteProductTypeAsync("PT_W11")).Ok);
            Assert.True((await svc.DeleteModelAsync("MDL_W11")).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_SysSolutionInosOs_NoSecretLeak_And_Crud()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new SysSolutionInosOsService(db);

            Assert.True((await svc.CreateSolutionAsync(new SysSolution { SolutionCode = "SLN_W11", SolutionName = "Giải pháp W11" }, "admin")).Ok);
            var om = await svc.AddObjectInModuleAsync(new SysObjectInModules { ModuleCode = "MOD_W11", ObjectCode = "OBJ_W11" }, "admin");
            Assert.True(om.Ok);

            // Secret [JsonIgnore] check on SysUserLicense & OsInosUser
            var lic = await svc.CreateUserLicenseAsync(new SysUserLicense { UserCode = "u_w11@cskh.vn", LicenseKey = "SECRET-LIC-999" }, "admin");
            var usr = await svc.CreateOsUserAsync(new OsInosUser { Email = "os_w11@cskh.vn", Name = "OS W11", Password = "SecretPassword!1", VerificationCode = "999888" }, "admin");
            Assert.True(lic.Ok && usr.Ok);

            var licJson = JsonSerializer.Serialize(await svc.ListUserLicensesAsync("u_w11@cskh.vn"));
            var usrJson = JsonSerializer.Serialize(await svc.ListOsUsersAsync("os_w11@cskh.vn"));
            Assert.DoesNotContain("SECRET-LIC-999", licJson);
            Assert.DoesNotContain("SecretPassword!1", usrJson);
            Assert.DoesNotContain("999888", usrJson);

            // OsInosUserLicense anti-wipe
            var olic = await svc.UpsertOsUserLicenseAsync(new OsInosUserLicense { UserId = "U1", SolutionCode = "SLN_W11", ModulesJson = "[\"M1\"]" });
            Assert.Equal("[\"M1\"]", (await svc.UpdateOsUserLicenseAsync(olic.Data!.Id, new OsInosUserLicenseUpdateReq())).Data!.ModulesJson);

            Assert.True((await svc.UpsertAbilityViewCallAsync(new SysAbilityViewCall { GroupCode = "GRP_W11", FlagViewAll = true }, "admin")).Ok);
            Assert.True((await svc.CreateOsOrgAsync(new OsInosOrg { SrcInosOrgId = "ORG_W11", Name = "Org W11" }, "admin")).Ok);
            Assert.True((await svc.CreateOsOrgSolutionAsync(new OsInosOrgSolution { SrcOrgID = "ORG_W11", SolutionCode = "SLN_W11" }, "admin")).Ok);

            Assert.True((await svc.DeleteUserLicenseAsync(lic.Data!.Id)).Ok);
            Assert.True((await svc.DeleteObjectInModuleAsync(om.Data!.Id)).Ok);
            Assert.True((await svc.DeleteSolutionAsync("SLN_W11")).Ok);
        }
    }

    [Fact]
    public async Task Cluster7_CcqAgentZaloWebhook_And_SeqMsgId_Tx()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CcqAgentZaloWebhookService(db);

            Assert.Equal(400, (await svc.CreateCcqAgentAsync(new CcqAgent { Name = "" })).HttpStatus);
            var ag = await svc.CreateCcqAgentAsync(new CcqAgent { SrcAgentId = 777, Name = "Agent W11", ExtId = 777 });
            Assert.True(ag.Ok);
            var mem = await svc.AddCcqMemberAsync(new CcqMember { QueueId = 1, AgentId = 777, Priority = 1 });
            Assert.True(mem.Ok);
            Assert.True((await svc.CreateCcqNumberAsync(new CcqNumber { NumberId = "19008888", Description = "Hotline W11" })).Ok);
            Assert.True((await svc.UpsertZaloUserAsync(new ZaloUser { user_id = 84999888777, display_name = "Zalo W11" })).Ok);
            Assert.True((await svc.AddZaloMessageAsync(new ZaloChatMessage { message_id = "ZM_W11", message = "Hello W11" })).Ok);
            Assert.True((await svc.RecordZaloWhEventAsync(new ZaloWhEvent { app_id = "APP", oa_id = "OA", event_name = "user_send_text", message_text = "Ping" })).Ok);
            Assert.True((await svc.CreateSerRoAsync(new SerRo { RONoSys = "RO_W11", PlateNoSys = "30F-123.45" }, "admin")).Ok);

            var seq1 = await svc.NextMsgIdAsync("W11MSG");
            var seq2 = await svc.NextMsgIdAsync("W11MSG");
            Assert.True(seq1.Ok && seq2.Ok);
            Assert.Equal("W11MSG-00000001", seq1.MsgId);
            Assert.Equal("W11MSG-00000002", seq2.MsgId);

            // Cascade delete CcqAgent -> removes CcqMember
            Assert.True((await svc.DeleteCcqAgentAsync(ag.Data!.Id)).Ok);
            Assert.DoesNotContain(await svc.ListCcqMembersAsync(1), m => m.AgentId == 777);
        }
    }

    [Fact]
    public async Task Cluster8_ExtendedAnalyticsRpt_And_AuditFixQueueW10()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var rpt = new ExtendedAnalyticsRptService(db);
            Assert.Equal(400, (await rpt.CreateTicketDetailAsync(new RptEtTicketDetail { TicketID = "" })).HttpStatus);
            Assert.True((await rpt.CreateTicketDetailAsync(new RptEtTicketDetail { TicketID = "ET_W11", TicketName = "Detail W11" })).Ok);
            Assert.True((await rpt.CreateSendOrgAsync(new RptEtTicketSendOrg { Idx = 2, NNTFullName = "CN Đà Nẵng", TotalTicketCreate = 10 })).Ok);
            Assert.True((await rpt.CreateRiskCoordinateAsync(new RptEticketRiskCoordinateOrg { TicketID = "ET_W11", TicketName = "Rủi ro W11", QtyCycle = 7 })).Ok);
            Assert.True((await rpt.AddCallWithoutRecordAsync(new RptCallWithoutRecordFile { CallId = "CALL_NOREC_W11" })).Ok);
            Assert.True((await rpt.CreateCampaignFeedbackAsync(new RptCpnCampaignResultCtmFeedback { CampaignCode = "CPN_W11", CampaignName = "Chiến dịch W11" })).Ok);
            Assert.True((await rpt.CreateCampaignSummaryResultAsync(new RptCpnCampaignSummaryResult { CampaignCode = "CPN_W11", CusFBCode = "GOOD", CusFBName = "Tốt", QtyFeedback = 12 })).Ok);
            Assert.True((await rpt.CreateSurveyTicketResultAsync(new RptCpnSurveyTicketResult { CpnSvTicketCode = "SV_W11", AgentCode = "ha@cskh.vn", AgentName = "Hà" })).Ok);
            Assert.True((await rpt.CreateCriteriaEticketAsync(new RptCriteriaEticket { Idx = 2, CriteriaName = "SLA Phản hồi", QtyCurrent = 95, RateCurrent = 96.5m })).Ok);

            // AUDIT FIX QUEUE W10 #1: ZaloOaConfig.AccessToken [JsonIgnore]
            var zSvc = new ZaloOaChannelService(db);
            Assert.True((await zSvc.CreateZaloOaConfigAsync(new ZaloOaConfig { ZaloId = "ZOA_SEC_W11", Name = "OA Test", AccessToken = "SUPER_SECRET_OA_TOKEN" })).Ok);
            var zJson = JsonSerializer.Serialize(await zSvc.ListZaloOaConfigsAsync("ZOA_SEC_W11"));
            Assert.DoesNotContain("SUPER_SECRET_OA_TOKEN", zJson);

            // AUDIT FIX QUEUE W10 #2: PrdProductId.SecretNo [JsonIgnore] + 39-col Create + 36-col anti-wipe Update + RO motp/sropst
            var pSvc = new ProductServiceOrderService(db);
            var prd = await pSvc.CreateProductIdAsync(new PrdProductId
            {
                ProductID = "PRD_W11_39", SpecCode = "SPEC_1", SecretNo = "PIN_SECRET_777",
                RefNo2 = "R2", RefBiz2 = "B2", RefNo3 = "R3", RefBiz3 = "B3",
                CustomField3 = "CF3", CustomField4 = "CF4", CustomField5 = "CF5",
                FlagExist = "1", ms_SpecCode = "SP1", mm_ModelCode = "M1", msp_UnitCode = "GOI", msp_UnitName = "Gói"
            }, "admin");
            Assert.True(prd.Ok);
            var prdJson = JsonSerializer.Serialize(await pSvc.GetProductIdAsync("PRD_W11_39"));
            Assert.DoesNotContain("PIN_SECRET_777", prdJson);
            var prdUpd = await pSvc.UpdateProductIdAsync("PRD_W11_39", new PrdProductIdUpdateReq(Buyer: "Buyer V2"), "admin");
            Assert.Equal("CF5", prdUpd.Data!.CustomField5);
            Assert.Equal("R3", prdUpd.Data.RefNo3);

            var roPart = await pSvc.AddRoPartAsync(new SerRoProductPart { RONoSys = "RO_1", ProductCodePart = "P1", motp_ObjectTypeName = "Bảo hành" });
            var roSvc = await pSvc.AddRoServiceAsync(new SerRoProductService { RONoSys = "RO_1", ProductCodeService = "S1", motp_ObjectTypeName = "Bảo hành", sropst_GroupRepairType = "BD" });
            Assert.Equal("Bảo hành", roPart.Data!.motp_ObjectTypeName);
            Assert.Equal("BD", roSvc.Data!.sropst_GroupRepairType);

            // AUDIT FIX QUEUE W10 #3: RptCallHistory 6 columns + Id = 0 reset
            var cSvc = new CallCampaignReportService(db);
            var ch = await cSvc.CreateCallHistoryAsync(new RptCallHistory
            {
                SrcId = "CALL_W11", FromAgentId = "FA1", ToAgentId = "TA1",
                acf_OrgID = "O1", acf_Alias = "101", act_OrgId = "O2", act_Alias = "102"
            });
            Assert.True(ch.Ok);
            Assert.Equal("FA1", ch.Data!.FromAgentId);
            Assert.Equal("102", ch.Data.act_Alias);
            var cs = await cSvc.CreateCallSummaryAsync(new RptCallSummary { Id = 9999, PeriodLabel = "2026-12-W11", Total = 1 });
            Assert.True(cs.Ok && cs.Data!.Id != 9999);

            // AUDIT FIX QUEUE W10 #4: OsInvoiceInvoiceTemp 93 columns + OsInosOrder ApproveDTime
            var nSvc = new NetworkSeqRptAdminService(db);
            var inv = await nSvc.CreateInvoiceTempAsync(new OsInvoiceInvoiceTemp
            {
                InvoiceCode = "INV_W11_93", CustomerNNTBankName = "VCB", CustomerNNTAccNo = "001100",
                InvoiceVerifyCQTCode = "CQT_99", CurrencyCode = "USD", CurrencyRate = 25000m,
                ValGoodsVAT10 = 1000m, ValVAT10 = 100m, InvoiceCF10 = "CF10_VAL", NNTProvinceName = "Hà Nội"
            }, "admin");
            Assert.True(inv.Ok);
            var invUpd = await nSvc.UpdateInvoiceTempAsync("INV_W11_93", new OsInvoiceTempUpdateReq(InvoiceStatus: "ISSUED"), "admin");
            Assert.Equal("CF10_VAL", invUpd.Data!.InvoiceCF10);
            Assert.Equal("CQT_99", invUpd.Data.InvoiceVerifyCQTCode);
            var ord = await nSvc.CreateInosOrderAsync(new OsInosOrder { PaymentCode = "PAY_W11", ApproveDTime = "2026-12-05 10:00:00" }, "admin");
            Assert.Equal("2026-12-05 10:00:00", ord.Data!.ApproveDTime);
        }
    }
}
