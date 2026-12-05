using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Controllers;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Final Polish: 3/3 fix W11, 1/1 fix W12, và 6 nhóm endpoint tiện ích Postman cuối 2023.8A.SkyCS
/// (positive + negative 400 + transaction rollback + anti-wipe + [JsonIgnore] + tenant isolation).
/// </summary>
public class FinalPolishTests
{
    private static async Task<(AppDbContext dbA, AppDbContext dbB, SqliteConnection conn)> NewMultiTenantDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;

        var dbA = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(dbA);

        var orgBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        dbA.Orgs.Add(new Org { Id = orgBId, Name = "Tenant B", ApiKey = "csk_tenant_b" });
        await dbA.SaveChangesAsync();

        var dbB = new AppDbContext(opt, new TenantContext { OrgId = orgBId });
        return (dbA, dbB, conn);
    }

    [Fact]
    public async Task W11_FixQueue_3Items_CanonicalErrorCodes()
    {
        var (dbA, _, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            // 1. Cụm 2 OmniChannelBiz: CreateParamFormAsync 409 trả Exist (không trả NotFound)
            var omni = new OmniChannelBizService(dbA);
            Assert.True((await omni.CreateParamFormAsync(new MstParamSubmissForm
            {
                ParamSFCode = "PF_DUP_TEST",
                ParamSFType = "COMMON",
                ParamSFName = "Form Test"
            }, "admin")).Ok);
            var dupPf = await omni.CreateParamFormAsync(new MstParamSubmissForm
            {
                ParamSFCode = "PF_DUP_TEST",
                ParamSFType = "COMMON",
                ParamSFName = "Form Dup"
            }, "admin");
            Assert.Equal(409, dupPf.HttpStatus);
            Assert.Equal(OmniChannelBizErr.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormExist, dupPf.ErrorCode);
            Assert.Equal("ErridnSkyCS.Mst_ParamSubmissForm_CheckDB_ParamSubmissFormExist", dupPf.ErrorCode);

            // 2. Cụm 4 CustomerContactExt: 5 mã lỗi thật từ Error.idN.SkyCS.Master.cs / TVAN.VN.Cloud.cs
            var custExt = new CustomerContactExtService(dbA);
            var badPhone = await custExt.AddPhoneAsync(new MstCustomerPhone { CustomerCodeSys = "", CtmPhoneNo = "090" }, "admin");
            Assert.Equal(400, badPhone.HttpStatus);
            Assert.Equal("ErridnSkyCS.Cpn_Campaign_Import_InvalidCustomerPhoneNo1", badPhone.ErrorCode);

            var badEmail = await custExt.AddEmailAsync(new MstCustomerEmail { CustomerCodeSys = "", CtmEmail = "a@b.vn" }, "admin");
            Assert.Equal(400, badEmail.HttpStatus);
            Assert.Equal("ErridnSkyCS.Mst_CustomerNNT_Create_InvalidContactEmail", badEmail.ErrorCode);

            var badMetaCode = await custExt.CreateMdMetaColumnAsync(new MdMetaColumn { ColCodeSys = "", ColCaption = "Cap" });
            Assert.Equal(400, badMetaCode.HttpStatus);
            Assert.Equal("ErridnSkyCS.ET_MetaColumn_Create_InvalidInput", badMetaCode.ErrorCode);

            var badMetaCap = await custExt.CreateMdMetaColumnAsync(new MdMetaColumn { ColCodeSys = "MC_1", ColCaption = "" });
            Assert.Equal(400, badMetaCap.HttpStatus);
            Assert.Equal("ErridnSkyCS.ET_MetaColumn_Update_InvalidColCaption", badMetaCap.ErrorCode);

            Assert.True((await custExt.CreateMdMetaColumnAsync(new MdMetaColumn { ColCodeSys = "MC_1", ColCaption = "Cột 1" })).Ok);
            var dupMeta = await custExt.CreateMdMetaColumnAsync(new MdMetaColumn { ColCodeSys = "MC_1", ColCaption = "Dup" });
            Assert.Equal(409, dupMeta.HttpStatus);
            Assert.Equal("ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnExist", dupMeta.ErrorCode);

            var missMeta = await custExt.UpdateMdMetaColumnAsync("NO_SUCH_META", new MdMetaColumnUpdateReq(ColCaption: "X"));
            Assert.Equal(404, missMeta.HttpStatus);
            Assert.Equal("ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnNotFound", missMeta.ErrorCode);

            var missImg = await custExt.DeleteGroupImageAsync(999999);
            Assert.Equal(404, missImg.HttpStatus);
            Assert.Equal("ErridnSkyCS.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound", missImg.ErrorCode);

            // 3. Cụm 5 ProductCatalogExt: thay mã bịa ProductType_Create bằng SpecType1_Create / _Get
            var prd = new ProductCatalogExtService(dbA);
            var badPt = await prd.CreateProductTypeAsync(new MstProductType { ProductType = "", ProductTypeName = "" });
            Assert.Equal(400, badPt.HttpStatus);
            Assert.Equal("ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Create", badPt.ErrorCode);

            var missPt = await prd.UpdateProductTypeAsync("NO_PT", new MstProductTypeUpdateReq(ProductTypeName: "X"));
            Assert.Equal(404, missPt.HttpStatus);
            Assert.Equal("ErridnSkyCS.OS_PrdCenter_Mst_SpecType1_Get", missPt.ErrorCode);
        }
    }

    [Fact]
    public async Task W12_FixQueue_PmtPaymentOrder_CanonicalStatus_ApproveAndPaid()
    {
        var (dbA, _, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var seeded = await dbA.PmtPaymentOrders.FirstOrDefaultAsync(x => x.PmtOrdNoSys == "PMT26120001");
            Assert.NotNull(seeded);
            Assert.Equal("APPROVE", seeded!.PmtStatus);

            var svc = new InvoiceTempPaymentExtService(dbA);
            Assert.True((await svc.CreatePaymentOrderAsync(new PmtPaymentOrder
            {
                PmtOrdNoSys = "PMT_FP_01",
                CustomerNameUser = "KH Final",
                PmtVal = 100000m
            }, "agent1")).Ok);

            var appr = await svc.UpdatePaymentOrderAsync("PMT_FP_01", new PmtPaymentOrderUpdateReq(PmtStatus: "APPROVE"), "checker1");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.PmtStatus);
            Assert.Equal("checker1", appr.Data.ApprBy);
            Assert.False(string.IsNullOrWhiteSpace(appr.Data.ApprDTimeUTC));

            // Alias APPROVED -> chuẩn hóa lưu APPROVE; PAID giữ nguyên PAID
            var alias = await svc.UpdatePaymentOrderAsync("PMT_FP_01", new PmtPaymentOrderUpdateReq(PmtStatus: "APPROVED"), "checker2");
            Assert.Equal("APPROVE", alias.Data!.PmtStatus);

            var paid = await svc.UpdatePaymentOrderAsync("PMT_FP_01", new PmtPaymentOrderUpdateReq(PmtStatus: "PAID"), "cashier");
            Assert.Equal("PAID", paid.Data!.PmtStatus);
        }
    }

    [Fact]
    public async Task Endpoint1_MstCustomerExcel_ImportExport_TransactionRollback_And_TenantIsolation()
    {
        var (dbA, dbB, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var svcA = new PostmanUtilityService(dbA);
            var svcB = new PostmanUtilityService(dbB);

            // Negative 400 + Transaction Rollback: dòng 1 hợp lệ, dòng 2 lỗi Email -> rollback cả dòng 1!
            var csvBad = "CustomerCode,CustomerName,Phone,Email,Address,Status\n" +
                         "KH_ROLLBACK_1,Khách Hợp Lệ,0988111222,ok@cskh.vn,Hà Nội,1\n" +
                         "KH_ROLLBACK_2,Khách Lỗi Email,0988111333,invalid-email,Hà Nội,1\n";
            var badRes = await svcA.ImportCustomersCsvAsync(csvBad, "admin");
            Assert.False(badRes.Ok);
            Assert.Equal(400, badRes.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Mst_CustomerNNT_Create_InvalidContactEmail, badRes.ErrorCode);
            Assert.False(await dbA.MstCustomers.AnyAsync(x => x.CustomerCode == "KH_ROLLBACK_1"));

            // Negative 400: CSV rỗng
            var emptyRes = await svcA.ImportCustomersCsvAsync("   ", "admin");
            Assert.Equal(400, emptyRes.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFileEmpty, emptyRes.ErrorCode);

            // Positive CSV import + Export CSV round-trip
            var csvGood = "CustomerCode,CustomerName,Phone,Email,Address,Status\n" +
                          "KH_IMP_01,Công ty Alpha,0988222333,alpha@cskh.vn,Hà Nội,1\n" +
                          "KH_IMP_02,Công ty Beta,0988222444,beta@cskh.vn,Đà Nẵng,1\n";
            var okRes = await svcA.ImportCustomersCsvAsync(csvGood, "admin");
            Assert.True(okRes.Ok);
            Assert.Equal(2, okRes.Data.Count);

            var expA = await svcA.ExportCustomersAsync(new MstCustomerExportFilter(Keyword: "KH_IMP_"));
            Assert.Equal(2, expA.Items.Count);
            var csvText = Encoding.UTF8.GetString(expA.CsvBytes);
            Assert.Contains("KH_IMP_01", csvText);
            Assert.Contains("Công ty Beta", csvText);

            // Tenant Isolation: Tenant B không thấy dữ liệu Tenant A
            var expB = await svcB.ExportCustomersAsync(new MstCustomerExportFilter(Keyword: "KH_IMP_"));
            Assert.Empty(expB.Items);
        }
    }

    [Fact]
    public async Task Endpoint2_RptSLA_SearchAndExport_Negative400_And_TenantIsolation()
    {
        var (dbA, dbB, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var svcA = new PostmanUtilityService(dbA);
            var svcB = new PostmanUtilityService(dbB);

            // Negative 400: ngày sai định dạng / khoảng ngày ngược
            var badFrom = await svcA.SearchRptSlaAsync(new RptSlaSearchReq(CreateDTimeUTCFrom: "not-a-date"));
            Assert.Equal(400, badFrom.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Rpt_SLA_InvalidCreateDTimeFrom, badFrom.ErrorCode);

            var badRange = await svcA.SearchRptSlaAsync(new RptSlaSearchReq(CreateDTimeUTCFrom: "2026-12-10", CreateDTimeUTCTo: "2026-12-01"));
            Assert.Equal(400, badRange.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Rpt_SLA_InvalidCreateDTimePeriodFromTo, badRange.ErrorCode);

            // Positive Search & Export
            var resA = await svcA.SearchRptSlaAsync(new RptSlaSearchReq());
            Assert.True(resA.Ok);
            Assert.True(resA.Total > 0);
            Assert.NotNull(resA.Summary);

            var expA = await svcA.ExportRptSlaAsync(new RptSlaSearchReq());
            Assert.True(expA.Ok);
            Assert.Contains("TicketID,TicketName", Encoding.UTF8.GetString(expA.CsvBytes));

            // Tenant Isolation: Tenant B chưa có EtTicket nào
            var resB = await svcB.SearchRptSlaAsync(new RptSlaSearchReq());
            Assert.True(resB.Ok);
            Assert.Equal(0, resB.Total);
        }
    }

    [Fact]
    public async Task Endpoint3_RptMissedCalls_Export_Negative400_And_TenantIsolation()
    {
        var (dbA, dbB, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var svcA = new PostmanUtilityService(dbA);
            var svcB = new PostmanUtilityService(dbB);

            // Negative 400
            var bad = await svcA.ExportMissedCallsAsync(new RptMissedCallsExportReq(CreateDTimeUTCFrom: "bad-date"));
            Assert.Equal(400, bad.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Rpt_CriteriaCreditFund_InvalidCreateDateFrom, bad.ErrorCode);

            // Positive Export from seeded RptMissedCall
            var expA = await svcA.ExportMissedCallsAsync(new RptMissedCallsExportReq());
            Assert.True(expA.Ok);
            var textA = Encoding.UTF8.GetString(expA.CsvBytes);
            Assert.Contains("MISS_2612_01", textA);
            Assert.Contains("0988112233", textA);

            // Tenant Isolation
            var expB = await svcB.ExportMissedCallsAsync(new RptMissedCallsExportReq());
            Assert.True(expB.Ok);
            Assert.DoesNotContain("MISS_2612_01", Encoding.UTF8.GetString(expB.CsvBytes));
        }
    }

    [Fact]
    public async Task Endpoint4_RptETTicketProcessingOverdueByAgent_Search_Negative400_And_TenantIsolation()
    {
        var (dbA, dbB, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var svcA = new PostmanUtilityService(dbA);
            var svcB = new PostmanUtilityService(dbB);

            // Negative 400: ViolateOrgType sai
            var badType = await svcA.SearchOverdueByAgentAsync(new RptOverdueByAgentSearchReq(ViolateOrgType: "INVALID_TYPE"));
            Assert.Equal(400, badType.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidViolateOrgType, badType.ErrorCode);

            // Negative 400: ProcessTimeFrom > ProcessTimeTo
            var badProc = await svcA.SearchOverdueByAgentAsync(new RptOverdueByAgentSearchReq(ProcessTimeFrom: 100, ProcessTimeTo: 10));
            Assert.Equal(400, badProc.HttpStatus);
            Assert.Equal(PostmanUtilityErr.Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidOrgIDCondition, badProc.ErrorCode);

            // Positive: tạo 1 ticket quá hạn rõ ràng cho Agent ha@cskh.vn
            dbA.EtTickets.Add(new EtTicket
            {
                TicketID = "ET_OVERDUE_FP",
                TicketName = "Ticket Quá Hạn Test",
                TicketStatus = EtTicketConst.STATUS_OPEN,
                TicketType = "SUPPORT",
                CustomerCodeSys = "KH0001",
                DepartmentCode = "CSKH",
                AgentCode = "ha@cskh.vn",
                AgentName = "Nguyễn Thu Hà",
                TicketDeadline = "2020-01-01 00:00",
                ProcessTime = 120,
                CreateDTimeUTC = "2026-12-01 08:00"
            });
            await dbA.SaveChangesAsync();

            var ok = await svcA.SearchOverdueByAgentAsync(new RptOverdueByAgentSearchReq(FlagProcessingOverdue: "1"));
            Assert.True(ok.Ok);
            Assert.Contains(ok.ByAgent, a => a.AgentCode == "ha@cskh.vn" && a.OverdueTickets >= 1);
            Assert.Contains(ok.Items, t => t.TicketID == "ET_OVERDUE_FP");

            // Tenant Isolation
            var resB = await svcB.SearchOverdueByAgentAsync(new RptOverdueByAgentSearchReq(FlagProcessingOverdue: "1"));
            Assert.True(resB.Ok);
            Assert.Empty(resB.Items);
        }
    }

    [Fact]
    public async Task Endpoint5_Guest_SearchGuest_LikeEscape_And_TenantIsolation()
    {
        var (dbA, dbB, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            dbA.MstCustomers.Add(new MstCustomer
            {
                CustomerCode = "GUEST_A_01",
                CustomerName = "Khách Hàng 100% VIP",
                Phone = "0912345678",
                Email = "vip100@cskh.vn",
                Status = 1
            });
            dbB.MstCustomers.Add(new MstCustomer
            {
                CustomerCode = "GUEST_B_01",
                CustomerName = "Khách Tenant B",
                Phone = "0999888777",
                Email = "tb@cskh.vn",
                Status = 1
            });
            await dbA.SaveChangesAsync();
            await dbB.SaveChangesAsync();

            var svcA = new PostmanUtilityService(dbA);
            var svcB = new PostmanUtilityService(dbB);

            // Exact code ==
            var byCode = await svcA.SearchGuestAsync(new GuestSearchReq(GuestCode: "GUEST_A_01"));
            Assert.Single(byCode.Items);
            Assert.Equal("GUEST_A_01", byCode.Items[0].GuestCode);

            // LIKE escape '%' literal
            var byPct = await svcA.SearchGuestAsync(new GuestSearchReq(GuestName: "100%"));
            Assert.Single(byPct.Items);
            Assert.Equal("GUEST_A_01", byPct.Items[0].GuestCode);

            // Tenant Isolation: A không thấy B, B không thấy A
            var crossA = await svcA.SearchGuestAsync(new GuestSearchReq(GuestCode: "GUEST_B_01"));
            Assert.Empty(crossA.Items);
            var crossB = await svcB.SearchGuestAsync(new GuestSearchReq(GuestCode: "GUEST_A_01"));
            Assert.Empty(crossB.Items);
        }
    }

    [Fact]
    public async Task Endpoint6_AccInosAccount_Update_PartialAntiWipe_JsonIgnorePassword_And_TenantIsolation()
    {
        var (dbA, dbB, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var sysSvcA = new SysSolutionInosOsService(dbA);
            await sysSvcA.CreateOsUserAsync(new OsInosUser
            {
                SrcUserId = "8426897000",
                Email = "inos_fp@cskh.vn",
                Name = "Tên Ban Đầu",
                Language = "vi",
                TimeZone = 7,
                Avatar = "https://cdn/avt.png",
                Password = "UltraSecretPassword!99",
                VerificationCode = "778899"
            }, "admin");

            var svcA = new PostmanUtilityService(dbA);
            var svcB = new PostmanUtilityService(dbB);

            // Negative 400: thiếu định danh
            var bad400 = await svcA.UpdateAccInosAccountAsync(new AccInosAccountUpdateReq(Name: "NoId"), "admin");
            Assert.Equal(400, bad400.HttpStatus);
            Assert.Equal(SysSolutionInosOsErr.Inos_AccountService_EditProfile, bad400.ErrorCode);

            // Negative 404: không tồn tại
            var bad404 = await svcA.UpdateAccInosAccountAsync(new AccInosAccountUpdateReq(Email: "missing@cskh.vn", Name: "X"), "admin");
            Assert.Equal(404, bad404.HttpStatus);
            Assert.Equal(SysSolutionInosOsErr.Inos_AccountService_GetUser, bad404.ErrorCode);

            // Positive Partial Update + Anti-Wipe (chỉ gửi Name & Phone -> Avatar/Language/TimeZone/Password giữ nguyên)
            var upd = await svcA.UpdateAccInosAccountAsync(new AccInosAccountUpdateReq(
                SrcUserId: "8426897000",
                Name: "Tên Đã Cập Nhật",
                Phone: "0909123456",
                Ft_Cols_Upd: "ACName,ACPhone"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal("Tên Đã Cập Nhật", upd.Data!.Name);
            Assert.Equal("0909123456", upd.Data.Phone);
            Assert.Equal("https://cdn/avt.png", upd.Data.Avatar);
            Assert.Equal("vi", upd.Data.Language);
            Assert.Equal(7, upd.Data.TimeZone);
            Assert.Equal("UltraSecretPassword!99", upd.Data.Password);

            // [JsonIgnore] Password & VerificationCode không lọt ra JSON
            var json = JsonSerializer.Serialize(upd.Data);
            Assert.DoesNotContain("UltraSecretPassword!99", json);
            Assert.DoesNotContain("778899", json);

            // Tenant Isolation: Tenant B không thể update user của Tenant A
            var crossUpd = await svcB.UpdateAccInosAccountAsync(new AccInosAccountUpdateReq(Email: "inos_fp@cskh.vn", Name: "Hack"), "hacker");
            Assert.Equal(404, crossUpd.HttpStatus);
        }
    }

    [Fact]
    public async Task FinalPolish2_4Items_JsonException_MissedCallPeriod_ExportLimit2000_CustomerCompany()
    {
        var (dbA, _, conn) = await NewMultiTenantDbAsync();
        using (conn)
        {
            var svc = new PostmanUtilityService(dbA);
            var rptSvc = new CampaignCreditRptExtService(dbA);

            // 1. JsonException -> HTTP 400 Cpn_Campaign_Import_InvalidExcelFile + ChangeTracker.Clear sau rollback
            foreach (var badBody in new[] { "{ bad json", "[ { \"CustomerCode\": 123" })
            {
                var ctrl = new PostmanUtilityController(svc, rptSvc)
                {
                    ControllerContext = new ControllerContext
                    {
                        HttpContext = new DefaultHttpContext
                        {
                            User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("email", "admin@cskh.vn")])),
                            Request =
                            {
                                ContentType = "application/json",
                                Body = new MemoryStream(Encoding.UTF8.GetBytes(badBody))
                            }
                        }
                    }
                };
                var actionRes = await ctrl.ImportCustomers();
                var badObj = Assert.IsType<BadRequestObjectResult>(actionRes);
                Assert.Equal(400, badObj.StatusCode);
                var payloadJson = JsonSerializer.Serialize(badObj.Value);
                Assert.Contains(PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFile, payloadJson);
            }

            var rollbackRes = await svc.ImportCustomersAsync(
            [
                new MstCustomerImportItem("KH_CT_OK", "Hợp lệ", "0988777666", "ok@cskh.vn"),
                new MstCustomerImportItem("KH_CT_BAD", "Lỗi email", "0988777667", "bad-email")
            ], "admin");
            Assert.Equal(400, rollbackRes.HttpStatus);
            Assert.DoesNotContain(dbA.ChangeTracker.Entries<MstCustomer>(), e => e.State == EntityState.Added);

            // 2. RptMissedCalls: fromDt > toDt -> 400 + AgentCodeConditionList fallback
            var badPeriod = await svc.ExportMissedCallsAsync(new RptMissedCallsExportReq(
                CreateDTimeUTCFrom: "2026-12-15",
                CreateDTimeUTCTo: "2026-12-01"));
            Assert.Equal(400, badPeriod.HttpStatus);
            Assert.Equal("ErridnSkyCS.Rpt_CriteriaCreditFund_InvalidCreateDatePeriodFromTo", badPeriod.ErrorCode);

            dbA.RptMissedCalls.Add(new RptMissedCall
            {
                CallId = "MISS_COND_01",
                RemoteNumber = "0909000111",
                AgentCode = "agent_cond@cskh.vn",
                AgentName = "Agent Cond",
                CallType = "INBOUND",
                StartDTime = "2026-12-05 10:00"
            });
            await dbA.SaveChangesAsync();

            var mcCtrl = new PostmanUtilityController(svc, rptSvc)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        Request = { QueryString = new QueryString("?AgentCodeConditionList=agent_cond@cskh.vn") }
                    }
                }
            };
            var mcFile = Assert.IsType<FileContentResult>(await mcCtrl.ExportMissedCalls());
            var mcCsv = Encoding.UTF8.GetString(mcFile.FileContents);
            Assert.Contains("MISS_COND_01", mcCsv);

            // 3 & 4. ExportRptSla > 200 dòng (forExport: 2000) + CustomerCompany filter
            var bulkTickets = new List<EtTicket>();
            for (int i = 1; i <= 205; i++)
            {
                bulkTickets.Add(new EtTicket
                {
                    TicketID = $"ET_BULK_{i:000}",
                    TicketName = $"Ticket Bulk {i}",
                    TicketStatus = EtTicketConst.STATUS_OPEN,
                    TicketType = "SUPPORT",
                    CustomerCodeSys = i == 1 ? "CUS_COMP_1" : $"CUS_BULK_{i:000}",
                    CustomerName = i == 1 ? "Đại diện 1" : $"Khách {i}",
                    DepartmentCode = "CSKH",
                    AgentCode = "ha@cskh.vn",
                    TicketDeadline = "2026-12-31 12:00",
                    CreateDTimeUTC = "2026-12-05 09:00"
                });
            }
            dbA.EtTickets.AddRange(bulkTickets);
            dbA.EtTicketCustomers.Add(new EtTicketCustomer
            {
                TicketID = "ET_BULK_001",
                CustomerCodeSys = "CUS_COMP_1",
                CustomerName = "Đại diện 1",
                CustomerCompany = "Tập đoàn Alpha 100%"
            });
            await dbA.SaveChangesAsync();

            var searchClamped = await svc.SearchRptSlaAsync(new RptSlaSearchReq(Page: 1, PageSize: 500));
            Assert.Equal(200, searchClamped.Items.Count);

            var exportFull = await svc.ExportRptSlaAsync(new RptSlaSearchReq());
            Assert.True(exportFull.Ok);
            var slaLines = Encoding.UTF8.GetString(exportFull.CsvBytes)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries);
            Assert.True(slaLines.Length - 1 >= 205);

            var compFiltered = await svc.SearchRptSlaAsync(new RptSlaSearchReq(CustomerCompany: "Alpha 100%"));
            Assert.True(compFiltered.Ok);
            Assert.Single(compFiltered.Items);
            Assert.Equal("ET_BULK_001", compFiltered.Items[0].TicketID);
        }
    }
}
