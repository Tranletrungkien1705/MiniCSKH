using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 12 (8 cụm chốt 100% 2023.8A.SkyCS — 43 bảng).
/// </summary>
public class Wave12Tests
{
    private static async Task<(AppDbContext db, SqliteConnection conn)> NewDbAsync(Guid? orgId = null)
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = orgId ?? TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, conn);
    }

    [Fact]
    public async Task Cluster1_OsMstSvUserBrand_Crud_JsonIgnore_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new OsMstSvUserBrandService(db);

            // Negative 400 + canonical error
            var bad = await svc.CreatePrdCenterUserAsync(new OsMstSvPrdCenterUserCreateReq("", "Ten"), "admin");
            Assert.Equal(400, bad.HttpStatus);
            Assert.Equal(OsMstSvUserBrandErr.MstSv_Sys_User_Add_InvalidUserCode, bad.ErrorCode);

            // Create + JsonIgnore password check
            var prd = await svc.CreatePrdCenterUserAsync(new OsMstSvPrdCenterUserCreateReq("u_w12@cskh.vn", "User W12", "SECRET_PW_1", "SECRET_PW_NEW", "u@w12.vn"), "admin");
            Assert.True(prd.Ok);
            Assert.Equal(409, (await svc.CreatePrdCenterUserAsync(new OsMstSvPrdCenterUserCreateReq("u_w12@cskh.vn", "Dup"), "admin")).HttpStatus);

            var tvan = await svc.CreateTvanUserAsync(new OsMstSvTvanUserCreateReq("tv_w12@cskh.vn", "TVAN W12", "NW12", "TVAN_SECRET_PW"), "admin");
            Assert.True(tvan.Ok);

            var prdJson = JsonSerializer.Serialize((await svc.SearchPrdCenterUsersAsync("u_w12")).Items);
            var tvanJson = JsonSerializer.Serialize(await svc.ListTvanUsersAsync("NW12"));
            Assert.DoesNotContain("SECRET_PW_1", prdJson);
            Assert.DoesNotContain("SECRET_PW_NEW", prdJson);
            Assert.DoesNotContain("TVAN_SECRET_PW", tvanJson);

            // Anti-wipe Brand update
            Assert.True((await svc.CreateBrandAsync(new OsPrdCenterMstBrand { BrandCode = "BR_W12", BrandName = "Brand W12", Remark = "KeepMe", NetworkBrandCode = "NB12" }, "admin")).Ok);
            var bUpd = await svc.UpdateBrandAsync("BR_W12", new OsPrdCenterMstBrandUpdateReq(BrandName: "Brand W12 V2"), "admin");
            Assert.Equal("KeepMe", bUpd.Data!.Remark);
            Assert.Equal("NB12", bUpd.Data.NetworkBrandCode);

            Assert.True((await svc.DeleteBrandAsync("BR_W12")).Ok);
            Assert.True((await svc.DeleteTvanUserAsync("tv_w12@cskh.vn")).Ok);
            Assert.True((await svc.DeletePrdCenterUserAsync("u_w12@cskh.vn")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_PrdSpecMediaCatalog_Crud_And_CascadeDelete()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new PrdSpecMediaCatalogService(db);

            Assert.Equal(400, (await svc.CreateSpecType1Async(new MstSpecType1 { SpecType1 = "", SpecType1Name = "" }, "admin")).HttpStatus);
            Assert.True((await svc.CreateSpecType1Async(new MstSpecType1 { SpecType1 = "ST1_W12", SpecType1Name = "Loại 1", Remark = "R1" }, "admin")).Ok);
            var upd1 = await svc.UpdateSpecType1Async("ST1_W12", new MstSpecType1UpdateReq(SpecType1Name: "Loại 1 V2"), "admin");
            Assert.Equal("R1", upd1.Data!.Remark);

            Assert.True((await svc.CreateSpecType2Async(new MstSpecType2 { SpecType2 = "ST2_W12", SpecType2Name = "Loại 2" }, "admin")).Ok);
            var img = await svc.CreateSpecImageAsync(new MstSpecImage { SpecCode = "SP_W12", SpecImageName = "img.png", FlagPrimaryImage = "1" }, "admin");
            var fil = await svc.CreateSpecFileAsync(new MstSpecFile { SpecCode = "SP_W12", SpecFileName = "doc.pdf" }, "admin");
            Assert.True(img.Ok && fil.Ok);

            Assert.True((await svc.CreateProductGroupAsync(new MstProductGroup { ProductGrpCode = "PG_W12", ProductGrpName = "Nhóm W12", ProductGrpBUCode = "BU12", ProductGrpLevel = 2 })).Ok);
            var pgUpd = await svc.UpdateProductGroupAsync("PG_W12", new MstProductGroupUpdateReq(ProductGrpName: "Nhóm W12 V2"));
            Assert.Equal("BU12", pgUpd.Data!.ProductGrpBUCode);

            // Cascade delete Attribute -> PrdAttribute
            Assert.True((await svc.CreateAttributeAsync(new MstAttribute { AttributeCode = "AT_W12", AttributeName = "Màu sắc" })).Ok);
            Assert.True((await svc.SavePrdAttributeAsync(new PrdAttribute { ProductCode = "SP_W12", AttributeCode = "AT_W12", AttributeValue = "Xanh" })).Ok);
            Assert.True((await svc.DeleteAttributeAsync("AT_W12")).Ok);
            Assert.Empty(await svc.ListPrdAttributesAsync("SP_W12"));

            Assert.True((await svc.DeleteProductGroupAsync("PG_W12")).Ok);
            Assert.True((await svc.DeleteSpecFileAsync(fil.Data!.Id)).Ok);
            Assert.True((await svc.DeleteSpecImageAsync(img.Data!.Id)).Ok);
            Assert.True((await svc.DeleteSpecType2Async("ST2_W12")).Ok);
            Assert.True((await svc.DeleteSpecType1Async("ST1_W12")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_MdScreenMetaExt_Crud_LikeEscape_And_Cascade()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new MdScreenMetaExtService(db);

            Assert.True((await svc.CreateScreenTemplateAsync(new MdMetaScreenTemplate { ScrTplCodeSys = "TPL_W12", ScrTplName = "Màn W12", SolutionCode = "SKYCS" }, "admin")).Ok);
            Assert.True((await svc.CreateColGroupAsync(new MdMetaColGroup { ColGrpCodeSys = "GRP_W12", ScrTplCodeSys = "TPL_W12", ColGrpName = "Nhóm W12" }, "admin")).Ok);

            // Escaped LIKE with literal underscore
            Assert.True((await svc.CreateEtMetaColumnAsync(new EtMetaColumn { TicketColCfgCodeSys = "COL_W12_X", ColCaption = "Cột_Đặc_Biệt", ColDataType = "TEXT" }, "admin")).Ok);
            var likeRes = await svc.SearchEtMetaColumnsAsync(keyword: "Cột_Đặc");
            Assert.Single(likeRes.Items);
            Assert.Equal("COL_W12_X", likeRes.Items[0].TicketColCfgCodeSys);

            var colUpd = await svc.UpdateEtMetaColumnAsync("COL_W12_X", new EtMetaColumnUpdateReq(ColCaption: "Cột Mới"), "admin");
            Assert.Equal("TEXT", colUpd.Data!.ColDataType);

            var map = await svc.CreateCtmMapAsync(new CtmMapMetaColumnCtmColumn { ColCodeSys = "COL_W12_X", CtmCol = "Custom1" }, "admin");
            Assert.True(map.Ok);

            // Cascade GroupView -> ViewColumnInGroup
            Assert.True((await svc.CreateGroupViewAsync(new ViewGroupView { GroupViewCode = "GV_W12", GroupViewName = "Group W12" })).Ok);
            Assert.True((await svc.CreateColumnViewAsync(new ViewColumnView { ColumnViewCode = "CV_W12", ColumnViewName = "Col W12" })).Ok);
            Assert.True((await svc.AddColumnInGroupAsync(new ViewColumnInGroup { GroupViewCode = "GV_W12", ColumnViewCode = "CV_W12" })).Ok);
            Assert.True((await svc.DeleteGroupViewAsync("GV_W12")).Ok);
            Assert.Empty(await svc.ListColumnInGroupsAsync("GV_W12"));

            Assert.True((await svc.DeleteScreenTemplateAsync("TPL_W12")).Ok);
            Assert.Empty(await svc.ListColGroupsAsync("TPL_W12"));
            Assert.True((await svc.DeleteCtmMapAsync(map.Data!.Id)).Ok);
            Assert.True((await svc.DeleteEtMetaColumnAsync("COL_W12_X")).Ok);
        }
    }

    [Fact]
    public async Task Cluster4_RptSvUserCksAgent_Crud_JsonIgnore_And_Cascade()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new RptSvUserCksAgentService(db);

            var u = await svc.CreateRptSvUserAsync(new RptSvSysUserCreateReq("r_w12@cskh.vn", "Rpt User", "NW1", "DL1", "RPTSV_SECRET_999"), "admin");
            Assert.True(u.Ok);
            Assert.True((await svc.CreateUserCksAsync(new SysUserCks { UserCode = "r_w12@cskh.vn", CANumber = "CA-W12", CAOrg = "VNPT" })).Ok);

            var json = JsonSerializer.Serialize((await svc.SearchRptSvUsersAsync("r_w12")).Items);
            Assert.DoesNotContain("RPTSV_SECRET_999", json);

            // Cascade delete user -> CKS
            Assert.True((await svc.DeleteRptSvUserAsync("r_w12@cskh.vn")).Ok);
            Assert.Empty(await svc.ListUserCksAsync("r_w12@cskh.vn"));

            var acc = await svc.SaveRptSvAccessAsync(new RptSvSysAccess { GroupCode = "G_W12", ObjectCode = "O_W12" });
            Assert.True(acc.Ok);
            Assert.True((await svc.DeleteRptSvAccessAsync(acc.Data!.Id)).Ok);

            Assert.True((await svc.CreateAgentAsync(new MstAgent { AgentCode = "AG_W12", AgentName = "Đại lý W12", AgentAddress = "Addr1" })).Ok);
            var agUpd = await svc.UpdateAgentAsync("AG_W12", new MstAgentUpdateReq(AgentName: "Đại lý W12 V2"));
            Assert.Equal("Addr1", agUpd.Data!.AgentAddress);
            Assert.True((await svc.DeleteAgentAsync("AG_W12")).Ok);

            Assert.True((await svc.CreateCustomerNntTypeAsync(new MstCustomerNntType { CustomerNNTType = "NT_W12", CustomerNNTTypeName = "NNT W12" }, "admin")).Ok);
            Assert.True((await svc.DeleteCustomerNntTypeAsync("NT_W12")).Ok);
        }
    }

    [Fact]
    public async Task Cluster5_InvoiceTempPaymentExt_Crud_And_AntiWipe()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new InvoiceTempPaymentExtService(db);

            var dtl = await svc.CreateInvoiceTempDtlAsync(new OsInvoiceInvoiceTempDtl { InvoiceCode = "INV_W12", Idx = 1, SpecName = "Gói W12", UnitPrice = 100000m, Qty = 2m, InvoiceDCF1 = "DCF1_KEEP" }, "admin");
            Assert.True(dtl.Ok);
            var dtlUpd = await svc.UpdateInvoiceTempDtlAsync(dtl.Data!.Id, new OsInvoiceTempDtlUpdateReq(Qty: 3m), "admin");
            Assert.Equal("DCF1_KEEP", dtlUpd.Data!.InvoiceDCF1);
            Assert.Equal(3m, dtlUpd.Data.Qty);

            Assert.Equal(400, (await svc.CreateTempGroupAsync(new InvoiceTempGroup { InvoiceTGroupCode = "", InvoiceTGroupName = "X" })).HttpStatus);
            Assert.True((await svc.CreateTempGroupAsync(new InvoiceTempGroup { InvoiceTGroupCode = "TG_W12", InvoiceTGroupName = "Nhóm HĐ W12", VATType = "GTGT" })).Ok);
            Assert.True((await svc.CreateInvoiceCustomFieldAsync(new InvoiceCustomField { InvoiceCustomFieldCode = "ICF_W12", InvoiceCustomFieldName = "CF W12" })).Ok);
            Assert.True((await svc.CreateInvoiceDtlCustomFieldAsync(new InvoiceDtlCustomField { InvoiceDtlCustomFieldCode = "IDCF_W12", InvoiceDtlCustomFieldName = "DCF W12" })).Ok);
            Assert.True((await svc.CreateTemplateAsync(new MstTemplate { TplCodeSys = "TPL_INV_W12", TplName = "Mẫu W12", FlagESign = "1" }, "admin")).Ok);
            Assert.True((await svc.CreatePaymentMethodAsync(new MstPaymentMethod { PaymentMethodCode = "PM_W12", PaymentMethodName = "Ví W12" }, "admin")).Ok);
            Assert.True((await svc.CreatePmtMethodTypeAsync(new MstPmtMethodType { PmtMethodType = "PMT_W12", PmtMethodTypeName = "Ví điện tử" })).Ok);

            var po = await svc.CreatePaymentOrderAsync(new PmtPaymentOrder { PmtOrdNoSys = "PMT_W12", CustomerNameUser = "KH W12", PmtVal = 250000m, OrderNoSys = "ORD_KEEP", ct_CustomerName = "CT Keep" }, "admin");
            Assert.True(po.Ok);
            var poUpd = await svc.UpdatePaymentOrderAsync("PMT_W12", new PmtPaymentOrderUpdateReq(PmtStatus: "APPROVE"), "admin");
            Assert.Equal("ORD_KEEP", poUpd.Data!.OrderNoSys);
            Assert.Equal("CT Keep", poUpd.Data.ct_CustomerName);
            Assert.Equal("APPROVE", poUpd.Data.PmtStatus);
            Assert.Equal("admin", poUpd.Data.ApprBy);
            Assert.False(string.IsNullOrWhiteSpace(poUpd.Data.ApprDTimeUTC));

            var poPaid = await svc.UpdatePaymentOrderAsync("PMT_W12", new PmtPaymentOrderUpdateReq(PmtStatus: "PAID"), "admin");
            Assert.Equal("PAID", poPaid.Data!.PmtStatus);

            Assert.True((await svc.DeletePaymentOrderAsync("PMT_W12")).Ok);
            Assert.True((await svc.DeletePaymentMethodAsync("PM_W12")).Ok);
            Assert.True((await svc.DeleteTemplateAsync("TPL_INV_W12")).Ok);
            Assert.True((await svc.DeleteTempGroupAsync("TG_W12")).Ok);
            Assert.True((await svc.DeleteInvoiceTempDtlAsync(dtl.Data.Id)).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_CampaignCreditRptExt_Crud_And_ExactFilters()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new CampaignCreditRptExtService(db);

            Assert.True((await svc.CreateCampaignSummaryStatusAsync(new RptCpnCampaignSummaryCampaignStatus { CampaignCode = "CPN_W12", CampaignCustomerStatus = "DONE", QtyCCStatus = 10, ValRateCCStatus = 50.5m })).Ok);
            Assert.True((await svc.CreateCreditFundTicketAsync(new RptCriteriaCreditFundTicket { UserName = "QTD_W12", Qty = 12 })).Ok);
            Assert.True((await svc.CreateCreditFundUserAsync(new RptCriteriaCreditFundUser { UserName = "QTD_W12", AuthorizeDTimeStart = "2026-12-05 10:00:00" })).Ok);

            var badMc = await svc.CreateMissedCallAsync(new RptMissedCall { CallId = "", RemoteNumber = "" });
            Assert.Equal(400, badMc.HttpStatus);
            Assert.True((await svc.CreateMissedCallAsync(new RptMissedCall { CallId = "MC_W12", RemoteNumber = "0909111222", AgentCode = "AG_EXACT" })).Ok);
            Assert.Empty((await svc.SearchMissedCallsAsync(agentCode: "AG_EXAC")).Items);
            Assert.Single((await svc.SearchMissedCallsAsync(agentCode: "AG_EXACT")).Items);

            Assert.True((await svc.CreateTicketTypeSynthesisAsync(new RptTicketTypeSynthesis { TicketType = "TT_W12", TicketTypeName = "Loại W12", QtyTotal = 15 })).Ok);
            Assert.Single(await svc.ListTicketTypeSynthesesAsync("TT_W12"));
        }
    }

    [Fact]
    public async Task Cluster7_SoundImprvCatalogCall_Crud_And_Cascade()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new SoundImprvCatalogCallService(db);

            Assert.Equal(400, (await svc.UpsertSlaWorkDayAsync(new MstSlaWorkDay { WeekDay = 9 })).HttpStatus);
            Assert.True((await svc.UpsertSlaWorkDayAsync(new MstSlaWorkDay { WeekDay = 5, TotalWorkHours = 8 })).Ok);
            var wdUpd = await svc.UpdateSlaWorkDayAsync(5, new MstSlaWorkDayUpdateReq(TotalWorkHours: 6));
            Assert.Equal(6, wdUpd.Data!.TotalWorkHours);

            Assert.True((await svc.CreateSvImprvItemTypeAsync(new MstSvImprvItemType { SvImprvItemTypeCode = "IT_W12", SvImprvItemTypeName = "Loại W12" })).Ok);
            Assert.True((await svc.CreateSvImprvItemAsync(new MstSvImprvItem { SvImprvItemCode = "II_W12", SvImprvItemTypeCode = "IT_W12", SvImprvItemName = "Tiêu chí W12", Score = 9.5m })).Ok);
            var itUpd = await svc.UpdateSvImprvItemAsync("II_W12", new MstSvImprvItemUpdateReq(SvImprvItemName: "Tiêu chí V2"));
            Assert.Equal(9.5m, itUpd.Data!.Score);

            // Cascade delete ItemType -> Items
            Assert.True((await svc.DeleteSvImprvItemTypeAsync("IT_W12")).Ok);
            Assert.Empty((await svc.SearchSvImprvItemsAsync(typeCode: "IT_W12")).Items);

            var oc = await svc.CreateIGossOrgCallAsync(new IGossOrgCall { SrcOrgCallId = 9001, Name = "Call Center W12", IsNetwork = true });
            Assert.True(oc.Ok && oc.Data!.IsNetwork);
            Assert.True((await svc.DeleteIGossOrgCallAsync(oc.Data.Id)).Ok);
            Assert.True((await svc.DeleteSlaWorkDayAsync(5)).Ok);
        }
    }

    [Fact]
    public async Task Cluster8_WebhookOmniSendExt_Crud_And_TenantIsolation()
    {
        var (db, conn) = await NewDbAsync();
        using (conn)
        {
            var svc = new WebhookOmniSendExtService(db);

            Assert.True((await svc.RecordWhCallAsync(new WhCallSupplierLog { CallId = "WH_W12", SupplierCode = "SUP_W12", FromNumber = "0901", ToNumber = "1900" })).Ok);
            Assert.True((await svc.RecordWhMailAsync(new WhMailSupplierLog { MessageId = "<m-w12@cskh.vn>", FromEmail = "kh@cskh.vn", Subject = "Test W12", TicketID = "ET_W12" })).Ok);

            Assert.True((await svc.SyncEltsKbPostAsync(new EltsKbPostIndex { PostCode = "KB_W12", Title = "Bài viết W12", CategoryCode = "CAT_W12", TagList = "w12,elts" })).Ok);
            var eltsUpd = await svc.UpdateEltsKbPostAsync("KB_W12", new EltsKbPostIndexUpdateReq(Title: "Bài viết W12 V2"));
            Assert.Equal("CAT_W12", eltsUpd.Data!.CategoryCode);

            Assert.Equal(400, (await svc.SendOmniAsync(new OmniSendLog { SendType = "EMAIL", TicketID = "", Recipient = "" })).HttpStatus);
            Assert.True((await svc.SendOmniAsync(new OmniSendLog { SendType = "ZNS", TicketID = "ET_W12", Recipient = "0901234567", TemplateId = "TPL_1" })).Ok);

            // Tenant isolation check via HasQueryFilter (no IgnoreQueryFilters)
            var otherOrg = Guid.NewGuid();
            var opt2 = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            using var dbOther = new AppDbContext(opt2, new TenantContext { OrgId = otherOrg });
            Assert.Empty(await dbOther.EltsKbPostIndices.ToListAsync());
            Assert.Empty(await dbOther.OmniSendLogs.ToListAsync());

            Assert.True((await svc.DeleteEltsKbPostAsync("KB_W12")).Ok);
        }
    }
}
