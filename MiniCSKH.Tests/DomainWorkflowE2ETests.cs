using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniCSKH.Controllers;
using MiniCSKH.Data;
using MiniCSKH.Endpoints;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// E2E Domain Workflow &amp; Security tests cho MiniCSKH:
/// 1. Guest 401 tren cac controller noi bo (SEC-05) &amp; AllowAnonymous cho Public Portal / Survey.
/// 2. Luong nghiep vu day du: Customer Care Ticket -> Campaign -> Survey -> Escalate -> Resolve -> SLA Verify + Export (.xlsx PK / .pdf %PDF-).
/// </summary>
public class DomainWorkflowE2ETests
{
    private static async Task<(WebApplication app, HttpClient guestClient, HttpClient authClient, AppDbContext db, SlaAutomationStore slaStore, SqliteConnection conn, string slaDbPath)> StartTestServerAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);

        var slaDbPath = Path.Combine(Path.GetTempPath(), $"minicskh_e2e_sla_{Guid.NewGuid():N}.db");
        var slaStore = new SlaAutomationStore($"DataSource={slaDbPath}");
        await slaStore.EnsureInitializedAsync();

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddDataProtection();
        builder.Services.AddSingleton<ITenantContext>(tenant);
        builder.Services.AddSingleton(db);
        builder.Services.AddSingleton(slaStore);
        builder.Services.AddScoped<IAuthSessionService, AuthSessionService>();
        builder.Services.AddScoped<ITicketService, TicketService>();
        builder.Services.AddSingleton<PortalWrongVerifyLimit>();
        builder.Services.AddScoped<ISkyCsService, SkyCsService>();
        builder.Services.AddScoped<IEtTicketService, EtTicketService>();
        builder.Services.AddScoped<IReportService, ReportService>();
        builder.Services.AddScoped<ISystemSettingService, SystemSettingService>();
        builder.Services.AddScoped<IMstCustomerService, MstCustomerService>();
        builder.Services.AddScoped<ICpnCampaignService, CpnCampaignService>();
        builder.Services.AddScoped<IKbPostService, KbPostService>();
        builder.Services.AddScoped<ICpnSurveyZaloService, CpnSurveyZaloService>();
        builder.Services.AddScoped<ICskhExportService, CskhExportService>();
        builder.Services.AddScoped<EtTicketWorkflowEngine>();
        builder.Services.AddScoped<IEtTicketStateMachine>(sp => sp.GetRequiredService<EtTicketWorkflowEngine>());
        builder.Services.AddScoped<ISlaEscalationEngine>(sp => sp.GetRequiredService<EtTicketWorkflowEngine>());
        builder.Services.AddScoped<ISurveyAnalyticsService, SurveyAnalyticsService>();
        builder.Services.AddSingleton<ICskhErrorCodeRegistry, CskhErrorCodeRegistry>();
        builder.Services.AddScoped<IEticketSlaReportService, EticketSlaReportService>();
        builder.Services.AddScoped<ICampaignCreditRptExtService, CampaignCreditRptExtService>();
        builder.Services.AddScoped<IExtendedAnalyticsRptService, ExtendedAnalyticsRptService>();
        builder.Services.AddScoped<ISoundImprvCatalogCallService, SoundImprvCatalogCallService>();
        builder.Services.AddScoped<IWebhookOmniSendExtService, WebhookOmniSendExtService>();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        builder.Services.AddSingleton<IAuthorizationHandler, E2eAuthOrPublicPathHandler>();
        builder.Services.AddAuthorization(o =>
        {
            var policy = new AuthorizationPolicyBuilder().AddRequirements(new E2eAuthOrPublicPathRequirement()).Build();
            o.DefaultPolicy = policy;
            o.FallbackPolicy = policy;
        });
        builder.Services.AddControllers(o =>
            o.Filters.Add(new AuthorizeFilter(new AuthorizationPolicyBuilder().AddRequirements(new E2eAuthOrPublicPathRequirement()).Build())))
            .AddApplicationPart(typeof(ApiEtTicketController).Assembly);

        var app = builder.Build();
        app.UseAuthentication();
        app.Use(async (ctx, next) =>
        {
            if (!(ctx.User?.Identity?.IsAuthenticated ?? false)
                && ctx.Request.Cookies.TryGetValue(ApiAuthController.UserCookieName, out var raw)
                && !string.IsNullOrWhiteSpace(raw))
            {
                var authSvc = ctx.RequestServices.GetRequiredService<IAuthSessionService>();
                var session = await authSvc.GetCurrentSessionAsync(raw);
                if (session.Authenticated)
                {
                    var claims = new List<Claim>
                    {
                        new(ClaimTypes.Name, session.UserName ?? session.UserCode ?? "user"),
                        new("sub", session.UserCode ?? ""),
                        new("email", session.Email ?? session.UserCode ?? ""),
                        new("name", session.UserName ?? session.UserCode ?? ""),
                        new("role", session.Role ?? "Agent"),
                        new("dept", session.DepartmentCode ?? "CSKH"),
                        new("tenant", session.OrgName ?? "VinaCore")
                    };
                    ctx.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "CskhCookie"));
                }
            }
            await next();
        });
        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();

        var baseUri = new Uri(app.Urls.First());
        var guestClient = new HttpClient { BaseAddress = baseUri };
        var authHandler = new HttpClientHandler { UseCookies = true, CookieContainer = new CookieContainer() };
        var authClient = new HttpClient(authHandler) { BaseAddress = baseUri };

        var loginResp = await authClient.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@cskh.vn", password = "123456" });
        loginResp.EnsureSuccessStatusCode();

        return (app, guestClient, authClient, db, slaStore, conn, slaDbPath);
    }

    [Fact]
    public async Task SecurityGate_BlocksGuest401_OnProtectedEndpoints_WhilePreservingPublicPortal()
    {
        var (app, guest, auth, _, slaStore, conn, slaDbPath) = await StartTestServerAsync();
        using (conn)
        {
            try
            {
                // Khóa API của tổ chức không được lộ cho khách; phiên cookie chỉ thấy tổ chức hiện tại.
                Assert.DoesNotContain(TenantContext.DefaultApiKey, await guest.GetStringAsync("/api/v1/auth/orgs"));
                Assert.DoesNotContain(TenantContext.DefaultApiKey, await guest.GetStringAsync("/api/v1/auth/me"));
                var ownOrgs = await auth.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/v1/auth/orgs");
                Assert.All(ownOrgs.GetProperty("items").EnumerateArray(),
                    o => Assert.Equal(TenantContext.DefaultOrgId, o.GetProperty("id").GetGuid()));

                // Protected SEC-05 mutating endpoints must reject Guest with 401
                var protectedReqs = new[]
                {
                    new HttpRequestMessage(HttpMethod.Post, "/api/v1/sla/evaluate") { Content = JsonContent.Create(new { }) },
                    new HttpRequestMessage(HttpMethod.Post, "/api/v1/slas") { Content = JsonContent.Create(new { level = "VIP", description = "Test" }) },
                    new HttpRequestMessage(HttpMethod.Post, "/api/v1/error-codes/resolve") { Content = JsonContent.Create(new { errorCode = "Blt_BulletinNo_Exist" }) },
                    new HttpRequestMessage(HttpMethod.Post, "/api/v1/export/table.pdf") { Content = JsonContent.Create(new { title = "Test" }) },
                    new HttpRequestMessage(HttpMethod.Post, "/api/v1/rpt-et-synthesis") { Content = JsonContent.Create(new { }) },
                    new HttpRequestMessage(HttpMethod.Post, "/api/v1/wh-call-supplier") { Content = JsonContent.Create(new { }) }
                };

                foreach (var req in protectedReqs)
                {
                    var resp = await guest.SendAsync(req);
                    Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
                }

                // Public Portal KB & Create Ticket must remain AllowAnonymous (200 OK)
                var kbResp = await guest.GetAsync("/api/v1/portal/kb");
                Assert.Equal(HttpStatusCode.OK, kbResp.StatusCode);

                var portalTicketResp = await guest.PostAsJsonAsync("/api/v1/portal/tickets", new
                {
                    customerName = "Công ty Minh Khang E2E",
                    subject = "Cần kiểm tra đồng bộ hóa đơn Portal",
                    description = "Khách hàng gửi từ cổng công khai",
                    customerPhone = "0909888777",
                    customerEmail = "minhkhang@corp.vn",
                    ticketType = "SUPPORT",
                    priority = "HIGH"
                });
                Assert.Equal(HttpStatusCode.OK, portalTicketResp.StatusCode);

                // Authenticated agent can resolve error code & evaluate SLA
                var resolveResp = await auth.PostAsJsonAsync("/api/v1/error-codes/resolve", new { errorCode = "Blt_BulletinNo_Exist" });
                Assert.Equal(HttpStatusCode.OK, resolveResp.StatusCode);

                var slaEvalResp = await auth.PostAsJsonAsync("/api/v1/sla/evaluate", new { });
                Assert.Equal(HttpStatusCode.OK, slaEvalResp.StatusCode);
            }
            finally
            {
                guest.Dispose();
                auth.Dispose();
                await app.StopAsync();
                await slaStore.DisposeAsync();
                SqliteConnection.ClearAllPools();
                if (File.Exists(slaDbPath)) File.Delete(slaDbPath);
            }
        }
    }

    [Fact]
    public async Task EndToEnd_Ticket_Campaign_Survey_Escalate_Resolve_SlaVerify_And_Export()
    {
        var (app, guest, auth, db, slaStore, conn, slaDbPath) = await StartTestServerAsync();
        using (conn)
        {
            try
            {
                // 1. Customer submits Customer Care Ticket via Public Portal
                var createPortalResp = await guest.PostAsJsonAsync("/api/v1/portal/tickets", new
                {
                    customerName = "Siêu thị Gia Bảo",
                    subject = "Lỗi kết nối máy chủ hóa đơn điện tử",
                    description = "Cần xử lý khẩn cấp trong ca sáng",
                    customerPhone = "0912345678",
                    customerEmail = "giabao@retail.vn",
                    ticketType = "INCIDENT",
                    priority = "URGENT"
                });
                createPortalResp.EnsureSuccessStatusCode();
                using var createDoc = JsonDocument.Parse(await createPortalResp.Content.ReadAsStringAsync());
                var ticketId = createDoc.RootElement.GetProperty("ticketID").GetString()!;
                Assert.False(string.IsNullOrWhiteSpace(ticketId));

                // 2. Create CSKH Campaign + assign customer + record campaign call survey
                var cpnCode = $"CPN_E2E_{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
                var cpnCreateResp = await auth.PostAsJsonAsync("/api/v1/cpn-campaigns", new
                {
                    campaignCode = cpnCode,
                    campaignName = "Chiến dịch Chăm sóc Sau Sự cố E2E",
                    campaignType = "CALL",
                    status = 1,
                    description = "Gọi xác nhận khắc phục sự cố"
                });
                cpnCreateResp.EnsureSuccessStatusCode();

                var assignResp = await auth.PostAsJsonAsync($"/api/v1/cpn-campaigns/{cpnCode}/assign", new
                {
                    customerCode = "KH_E2E_GB",
                    customerName = "Siêu thị Gia Bảo",
                    phone = "0912345678",
                    email = "giabao@retail.vn",
                    agentCode = "ha@cskh.vn"
                });
                assignResp.EnsureSuccessStatusCode();

                var cpnSurveyResp = await auth.PostAsJsonAsync($"/api/v1/cpn-campaigns/{cpnCode}/customers/KH_E2E_GB/survey", new
                {
                    callStatus = 1,
                    surveyScore = 5,
                    surveyComment = "Tổng đài phản hồi nhanh"
                });
                cpnSurveyResp.EnsureSuccessStatusCode();

                var cpnStatsResp = await auth.GetAsync($"/api/v1/cpn-campaigns/{cpnCode}/stats");
                cpnStatsResp.EnsureSuccessStatusCode();
                using var statsDoc = JsonDocument.Parse(await cpnStatsResp.Content.ReadAsStringAsync());
                Assert.Equal(1, statsDoc.RootElement.GetProperty("surveyedCount").GetInt32());

                // 3. Escalate Ticket (NEW -> PROCESSING -> ESCALATED) & run SLA Watchdog
                var toProcResp = await auth.PostAsJsonAsync($"/api/v1/etickets/{ticketId}/transition", new
                {
                    targetStatus = EtTicketConst.STATUS_PROCESSING,
                    reason = "Tổng đài viên tiếp nhận xử lý"
                });
                toProcResp.EnsureSuccessStatusCode();

                var toEscResp = await auth.PostAsJsonAsync($"/api/v1/etickets/{ticketId}/transition", new
                {
                    targetStatus = EtTicketConst.STATUS_ESCALATED,
                    targetDepartmentCode = "TECH",
                    reason = "Leo thang tổ kỹ thuật cấp 2 do mức URGENT"
                });
                toEscResp.EnsureSuccessStatusCode();

                var (_, watchdogAlerts, _) = await slaStore.RunWatchdogAsync(
                    [(ticketId, "Lỗi kết nối máy chủ hóa đơn điện tử", "Siêu thị Gia Bảo", "URGENT", "INCIDENT", EtTicketConst.STATUS_ESCALATED, 120)],
                    "admin@cskh.vn", "Admin");
                Assert.NotEmpty(watchdogAlerts);

                // 4. Resolve Ticket (ESCALATED -> SOLVED) & verify SurveyToken + SLA Ledgers
                var toSolvedResp = await auth.PostAsJsonAsync($"/api/v1/etickets/{ticketId}/transition", new
                {
                    targetStatus = EtTicketConst.STATUS_SOLVED,
                    resolutionCode = "RES_FIXED_CONFIG",
                    rootCauseCode = "CONFIG_ISSUE",
                    reason = "Đã cấu hình lại chứng thư số và kiểm tra kết nối thành công"
                });
                toSolvedResp.EnsureSuccessStatusCode();
                using var solvedDoc = JsonDocument.Parse(await toSolvedResp.Content.ReadAsStringAsync());
                var surveyToken = solvedDoc.RootElement.GetProperty("data").GetProperty("surveyToken").GetString()!;
                Assert.False(string.IsNullOrWhiteSpace(surveyToken));

                // 5. Customer submits Public CSAT/NPS Survey & confirms ticket closed
                var getSurveyResp = await guest.GetAsync($"/api/v1/public/surveys/{surveyToken}");
                getSurveyResp.EnsureSuccessStatusCode();

                var submitSurveyResp = await guest.PostAsJsonAsync($"/api/v1/public/surveys/{surveyToken}", new
                {
                    csatScore = 5,
                    npsScore = 10,
                    comment = "Rất hài lòng với tốc độ leo thang và xử lý."
                });
                submitSurveyResp.EnsureSuccessStatusCode();

                Assert.Equal(HttpStatusCode.Forbidden, (await guest.PostAsJsonAsync($"/api/v1/portal/tickets/{ticketId}/confirm-closed", new { })).StatusCode);
                var confirmClosedResp = await guest.PostAsJsonAsync($"/api/v1/portal/tickets/{ticketId}/confirm-closed", new { verifyPhoneOrEmail = "0912345678" });
                confirmClosedResp.EnsureSuccessStatusCode();

                // 6. SLA Verify (Workflow info + Ledgers + Evaluation + Report)
                var wfInfoResp = await auth.GetAsync($"/api/v1/etickets/{ticketId}/workflow");
                wfInfoResp.EnsureSuccessStatusCode();
                var ledgers = await db.EtTicketSlaLedgers.AsNoTracking().Where(l => l.TicketID == ticketId).ToListAsync();
                Assert.Contains(ledgers, l => l.EventType == "ESCALATE_L1");
                Assert.Contains(ledgers, l => l.EventType == "SOLVED");

                var slaEvalResp = await auth.PostAsJsonAsync("/api/v1/sla/evaluate", new { });
                slaEvalResp.EnsureSuccessStatusCode();

                var ticketInDb = await db.EtTickets.AsNoTracking().FirstAsync(t => t.TicketID == ticketId);
                Assert.Equal(EtTicketConst.STATUS_CLOSED, ticketInDb.TicketStatus);
                Assert.Equal(1, ticketInDb.EscalationLevel);

                // 7. Export Verification: Excel (PK) & PDF (%PDF-) & Ticket Slip PDF (%PDF-)
                var xlsxResp = await auth.GetAsync("/api/v1/export/cskh.xlsx");
                xlsxResp.EnsureSuccessStatusCode();
                var xlsxBytes = await xlsxResp.Content.ReadAsByteArrayAsync();
                Assert.Equal(new byte[] { (byte)'P', (byte)'K', 0x03, 0x04 }, xlsxBytes[..4]);
                using (var ms = new MemoryStream(xlsxBytes))
                using (var wb = new XLWorkbook(ms))
                {
                    Assert.True(wb.Worksheets.Count >= 3);
                }

                var pdfResp = await auth.GetAsync("/api/v1/export/cskh.pdf");
                pdfResp.EnsureSuccessStatusCode();
                var pdfBytes = await pdfResp.Content.ReadAsByteArrayAsync();
                Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdfBytes, 0, 5));

                var slipResp = await auth.GetAsync($"/api/v1/export/tickets/{ticketId}/slip.pdf");
                slipResp.EnsureSuccessStatusCode();
                var slipBytes = await slipResp.Content.ReadAsByteArrayAsync();
                Assert.Equal("%PDF-", Encoding.ASCII.GetString(slipBytes, 0, 5));
            }
            finally
            {
                guest.Dispose();
                auth.Dispose();
                await app.StopAsync();
                await slaStore.DisposeAsync();
                SqliteConnection.ClearAllPools();
                if (File.Exists(slaDbPath)) File.Delete(slaDbPath);
            }
        }
    }

    private sealed class E2eAuthOrPublicPathRequirement : IAuthorizationRequirement { }

    private sealed class E2eAuthOrPublicPathHandler(IHttpContextAccessor accessor)
        : AuthorizationHandler<E2eAuthOrPublicPathRequirement>
    {
        private static readonly string[] PublicPrefixes =
            ["/health", "/healthz", "/api/auth", "/api/v1/auth", "/api/v1/consent", "/api/v1/copilot", "/api/v1/portal", "/api/v1/public/surveys", "/favicon.ico"];

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, E2eAuthOrPublicPathRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }
            var http = accessor.HttpContext;
            var path = http?.Request.Path ?? default;
            if (PublicPrefixes.Any(p => path.StartsWithSegments(p)))
                context.Succeed(requirement);
            return Task.CompletedTask;
        }
    }
}
