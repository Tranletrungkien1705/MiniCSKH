using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniCSKH.Data;
using MiniCSKH.Endpoints;
using MiniCSKH.Services;
using Serilog;
using VinaCore.Core;
using VinaCore.Core.Auth;
using VinaCore.Core.Copilot;

JwtSecurityTokenHandler.DefaultMapInboundClaims = false;   // giữ claim gốc từ MiniSSO
// Npgsql: DateTime (Kind Local/Unspecified) '' timestamp without time zone (khong phai timestamptz)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

FleetObs.ConfigureLogger("minicskh");
var builder = WebApplication.CreateBuilder(args);
// Thiếu biến này thì ASP.NET chạy Production, nhưng Seeder lại tưởng là dev và dùng mật khẩu mẫu: ghi lại giá trị thật.
Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName);
builder.Host.UseSerilog();
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=minicskh.db";
var usePostgres = DbUtil.IsPostgres(conn);
builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (usePostgres) o.UseNpgsql(DbUtil.ToNpgsql(conn));
    else o.UseSqlite(conn);
});
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddSingleton<MiniCSKH.Controllers.PortalWrongVerifyLimit>();
builder.Services.AddScoped<ISkyCsService, SkyCsService>();   // cụm port 1:1 từ 2023.8A.SkyCS (SLA/Conversation/Work)
builder.Services.AddScoped<IEtTicketService, EtTicketService>(); // cụm port 1:1 eTicket V20 (ETTicketController.cs)
builder.Services.AddScoped<IReportService, ReportService>(); // cụm port 1:1 Báo cáo KPI/SLA (ReportController.cs)
builder.Services.AddScoped<ISystemSettingService, SystemSettingService>(); // cụm port 1:1 Cấu hình CSKH (SystemSettingController.cs)
builder.Services.AddScoped<IMstCustomerService, MstCustomerService>(); // cụm port 1:1 Wave 3: Khách hàng 360 (CustomerController.cs)
builder.Services.AddScoped<ICpnCampaignService, CpnCampaignService>(); // cụm port 1:1 Wave 3: Chiến dịch CSKH (CpnCampaignController.cs)
builder.Services.AddScoped<IKbPostService, KbPostService>(); // cụm port 1:1 Wave 3: Knowledge Base (KbController.cs)
builder.Services.AddScoped<IMstTagService, MstTagService>(); // cụm port 1:1 Wave 4: Nhãn/Tag (Mst_TagController.cs)
builder.Services.AddScoped<IMstDepartmentService, MstDepartmentService>(); // cụm port 1:1 Wave 4: Phòng ban (Mst_DepartmentController.cs)
builder.Services.AddScoped<INotificationService, NotificationService>(); // cụm port 1:1 Wave 4: Thông báo (NotificationController.cs)
builder.Services.AddScoped<ICpnSurveyZaloService, CpnSurveyZaloService>(); // cụm port 1:1 Wave 5: Cpn_SurveyTicket & Cpn_ZaloCampaign
builder.Services.AddScoped<ISysUserGroupService, SysUserGroupService>(); // cụm port 1:1 Wave 5: Sys_User & Sys_Group
builder.Services.AddScoped<IEstablishWorkflowService, EstablishWorkflowService>(); // cụm port 1:1 Wave 5: Mst_EstablishAllocateETicket & Mst_EstablishRemindETicket
builder.Services.AddScoped<IMstSlaService, MstSlaService>(); // cụm port 1:1 Wave 6: Mst_SLA V20
builder.Services.AddScoped<IMstTicketTypeService, MstTicketTypeService>(); // cụm port 1:1 Wave 6: Mst_TicketType & CustomType
builder.Services.AddScoped<IMstTicketCatalogService, MstTicketCatalogService>(); // cụm port 1:1 Wave 6: Mst_TicketStatus/Priority/Source
builder.Services.AddScoped<IMstReceptionChannelService, MstReceptionChannelService>(); // cụm port 1:1 Wave 6: Mst_ReceptionChannel
builder.Services.AddScoped<IMstCampaignTypeService, MstCampaignTypeService>(); // cụm port 1:1 Wave 6: Mst_CampaignType
builder.Services.AddScoped<ISysAccessService, SysAccessService>(); // cụm port 1:1 Wave 6: Sys_Access / Sys_Object / Sys_Modules
builder.Services.AddScoped<IMstCustomerCatalogService, MstCustomerCatalogService>(); // cụm port 1:1 Wave 7: Mst_CustomerGroup/Source/Type
builder.Services.AddScoped<IMstLocationService, MstLocationService>(); // cụm port 1:1 Wave 7: Mst_Province/District/Ward/Area
builder.Services.AddScoped<IMstOrgNntService, MstOrgNntService>(); // cụm port 1:1 Wave 7: Mst_Org/NNT/NNTType
builder.Services.AddScoped<ICpnCampaignCallService, CpnCampaignCallService>(); // cụm port 1:1 Wave 7: Cpn_CampaignAgent/CallHist
builder.Services.AddScoped<IKbCategoryService, KbCategoryService>(); // cụm port 1:1 Wave 7: KB_Category/PostCategory/PostShareType
builder.Services.AddScoped<IMstPartnerDealerService, MstPartnerDealerService>(); // cụm port 1:1 Wave 7: Mst_PartnerType/Brand/Dealer
builder.Services.AddScoped<IStSurveyFormService, StSurveyFormService>(); // cụm port 1:1 Wave 7: St_SurveyForm/Config_SurveyFormET/Sv_CallSurvey
builder.Services.AddScoped<IEtMetaScreenService, EtMetaScreenService>(); // cụm port 1:1 Wave 7: ET_MetaScreenTemplate/ColGroup/Spec
builder.Services.AddScoped<ICallQueueService, CallQueueService>(); // cụm port 1:1 Wave 8: Call_Call/Call_CallBizRef/CCQueue
builder.Services.AddScoped<IEtTicketOrgService, EtTicketOrgService>(); // cụm port 1:1 Wave 8: ET_TicketOrg/Follow/TalkTime/MessageCall
builder.Services.AddScoped<IEtMetaColumnService, EtMetaColumnService>(); // cụm port 1:1 Wave 8: ET_DynamicColumns/MetaColumn*/OptionValue
builder.Services.AddScoped<IEmailBatchService, EmailBatchService>(); // cụm port 1:1 Wave 8: Email_BatchSendEmail/To/BCC
builder.Services.AddScoped<IHstKbPostService, HstKbPostService>(); // cụm port 1:1 Wave 8: Hst_KBPost/Category/Tag
builder.Services.AddScoped<IInosLicenseService, InosLicenseService>(); // cụm port 1:1 Wave 8: Inos_OrgLicense/Invoice_licenseCreHist
builder.Services.AddScoped<IAttachSurveyFileService, AttachSurveyFileService>(); // cụm port 1:1 Wave 8: Cpn_SurveyTicketCustomField/Attach/Biz_AttachFile/FileSv_File
builder.Services.AddScoped<INotifyIntegrationMapService, NotifyIntegrationMapService>(); // cụm port 1:1 Wave 8: Map_UserInNotifyType/BizCol/SysOutSide
builder.Services.AddScoped<ICarCustomerV20Service, CarCustomerV20Service>(); // cụm port 1:1 Wave 9: Car_Car/Mst_CustomerV20/Customer_InCustomerV20
builder.Services.AddScoped<IInosMasterService, InosMasterService>(); // cụm port 1:1 Wave 9: MstSv_Inos_*/MstSv_Mst_Network
builder.Services.AddScoped<ICustomerRelationService, CustomerRelationService>(); // cụm port 1:1 Wave 9: Mst_CustomerContact/Hist/InArea/InGroup/InPartnerType
builder.Services.AddScoped<IChannelColumnConfigService, ChannelColumnConfigService>(); // cụm port 1:1 Wave 9: Mst_ChannelCall/ChannelType/ColumnConfig/MD_MetaColGroupSpec
builder.Services.AddScoped<ISlaSpecService, SlaSpecService>(); // cụm port 1:1 Wave 9: Mst_SLACustomerGroupCN/SLATicketCustomType/SpecCustomField/SpecUnit
builder.Services.AddScoped<ISubmissionOaNotifyService, SubmissionOaNotifyService>(); // cụm port 1:1 Wave 9: Mst_SubmissionForm*/Mst_OA/Mst_ManageNotify
builder.Services.AddScoped<IFinanceGovCatalogService, FinanceGovCatalogService>(); // cụm port 1:1 Wave 9: Mst_CurrencyEx/Fund/GovIDType
builder.Services.AddScoped<IBulletinShareParamService, BulletinShareParamService>(); // cụm port 1:1 Wave 9: Mst_BulletinType/CateShareType/AudioAnalysisTypeSearch/ParamPrivate
builder.Services.AddScoped<ITaxPaymentConfigService, TaxPaymentConfigService>(); // cụm port 1:1 Wave 10: Mst_VATRate/Mst_PaymentTerm/iNOS_Mst_BizField/Mst_Sys_Config
builder.Services.AddScoped<ICustomerExtService, CustomerExtService>(); // cụm port 1:1 Wave 10: Mst_CustomerDefaultTiket/UserManager/UserOwner/ZaloFollower/Images
builder.Services.AddScoped<IZaloOaChannelService, ZaloOaChannelService>(); // cụm port 1:1 Wave 10: MstSv_Mst_OA/Zalo_Account/ZaloOA/ZaloTemplateDtl/Mst_ImagePrivateConfig
builder.Services.AddScoped<ISoundImproveService, SoundImproveService>(); // cụm port 1:1 Wave 10: OrgCall/SvImp_*/AudioAnalysisDtl
builder.Services.AddScoped<IProductServiceOrderService, ProductServiceOrderService>(); // cụm port 1:1 Wave 10: Prd_ProductID/Prd_BOM/Product_CustomField/Mst_ProductImages/Ser_RO*
builder.Services.AddScoped<ICallCampaignReportService, CallCampaignReportService>(); // cụm port 1:1 Wave 10: Rpt_Call*/Rpt_Campaign*/Rpt_Cpn_*
builder.Services.AddScoped<IEticketSlaReportService, EticketSlaReportService>(); // cụm port 1:1 Wave 10: Rpt_ET_*/Rpt_Criteria*/Rpt_TicketReceptionStatus
builder.Services.AddScoped<INetworkSeqRptAdminService, NetworkSeqRptAdminService>(); // cụm port 1:1 Wave 10: MstSv_OrgInNetwork/Sys_User/Seq_Common/RptSv_*/Mst_Country/OS_*
builder.Services.AddScoped<IEtTicketConfigRatedService, EtTicketConfigRatedService>(); // cụm port 1:1 Wave 11: Config_ViewETColumn/Config_EmailNotiCallNoRecord/ET_TicketRated/ET_TicketRemindWork/Cpn_SurveyTicketGen
builder.Services.AddScoped<IOmniChannelBizService, OmniChannelBizService>(); // cụm port 1:1 Wave 11: Mst_BizType/BizColumn/ChannelEmailConfig/ChannelSMS/SourceData/ParamSubmissForm*
builder.Services.AddScoped<IColumnConfigCatalogService, ColumnConfigCatalogService>(); // cụm port 1:1 Wave 11: Mst_CampaignColumnConfig/TicketColumnConfig/ColumnConfigGroup/ContactChannel/SatisfactionRating
builder.Services.AddScoped<ICustomerContactExtService, CustomerContactExtService>(); // cụm port 1:1 Wave 11: Mst_CustomerPhone/Email/GovID/GroupImages/NNT/DynamicField/Sales/MD_MetaColumn
builder.Services.AddScoped<IProductCatalogExtService, ProductCatalogExtService>(); // cụm port 1:1 Wave 11: Mst_Model/ProductType/Unit/Spec/SpecPrice/Prd_PrdIDCustomField
builder.Services.AddScoped<ISysSolutionInosOsService, SysSolutionInosOsService>(); // cụm port 1:1 Wave 11: Sys_Solution/ObjectInModules/UserLicense/AbilityViewCall/OS_Inos_*
builder.Services.AddScoped<ICcqAgentZaloWebhookService, CcqAgentZaloWebhookService>(); // cụm port 1:1 Wave 11: CCQAgent/Member/Number/Zalo_User/ChatMessage/ZaloWH_Event/Ser_RO/Seq_MsgID
builder.Services.AddScoped<IExtendedAnalyticsRptService, ExtendedAnalyticsRptService>(); // cụm port 1:1 Wave 11: Rpt_ET_Ticket_Detail/SendOrg/RiskCoordinateOrg/CallWithoutRecordFile/Cpn_*
builder.Services.AddScoped<IOsMstSvUserBrandService, OsMstSvUserBrandService>(); // cụm port 1:1 Wave 12: OS_MstSvPrdCenter/TVAN SysUser & OS_PrdCenter_Mst_Brand
builder.Services.AddScoped<IPrdSpecMediaCatalogService, PrdSpecMediaCatalogService>(); // cụm port 1:1 Wave 12: Mst_SpecType1/2, SpecImage/Files, ProductGroup, Attribute
builder.Services.AddScoped<IMdScreenMetaExtService, MdScreenMetaExtService>(); // cụm port 1:1 Wave 12: MD_MetaScreenTemplate/ColGroup, ET_MetaColumn, CtmMap, View_*
builder.Services.AddScoped<IRptSvUserCksAgentService, RptSvUserCksAgentService>(); // cụm port 1:1 Wave 12: RptSv_Sys_User/Access, Sys_UserCKS, Mst_Agent, Mst_CustomerNNTType
builder.Services.AddScoped<IInvoiceTempPaymentExtService, InvoiceTempPaymentExtService>(); // cụm port 1:1 Wave 12: OS_Invoice_InvoiceTempDtl, TempGroup, CustomField, Mst_Template, Payment*
builder.Services.AddScoped<ICampaignCreditRptExtService, CampaignCreditRptExtService>(); // cụm port 1:1 Wave 12: Rpt_Cpn_CampaignSummaryCampaignStatus, CriteriaCreditFund*, RptMissedCalls, RptTicketTypeSynthesis
builder.Services.AddScoped<ISoundImprvCatalogCallService, SoundImprvCatalogCallService>(); // cụm port 1:1 Wave 12: Mst_SLAWorkDay, Mst_SvImprvItem*, iGoss/OrgCall
builder.Services.AddScoped<IWebhookOmniSendExtService, WebhookOmniSendExtService>(); // cụm port 1:1 Wave 12: WHCallSupplier, WHMailSupplier, ELTS KB_Post, OmniSendLog
builder.Services.AddScoped<IPostmanUtilityService, PostmanUtilityService>(); // Final Polish: 6 nhóm endpoint tiện ích Postman cuối 2023.8A.SkyCS
builder.Services.AddDataProtection();
builder.Services.AddScoped<IAuthSessionService, AuthSessionService>(); // Tầng xác thực phiên & chuyển tổ chức (SOLID SRP/DIP)
builder.Services.AddScoped<ITenantContext, TenantContext>();   // multi-tenant: ngữ cảnh org/request
builder.Services.AddScoped<ICskhExportService, CskhExportService>();
builder.Services.AddScoped<EtTicketWorkflowEngine>();
builder.Services.AddScoped<IEtTicketStateMachine>(sp => sp.GetRequiredService<EtTicketWorkflowEngine>());
builder.Services.AddScoped<ISlaEscalationEngine>(sp => sp.GetRequiredService<EtTicketWorkflowEngine>());
builder.Services.AddScoped<ISurveyAnalyticsService, SurveyAnalyticsService>();
builder.Services.AddScoped<ISavedViewFilterService, SavedViewFilterService>();
builder.Services.AddSingleton<ICskhErrorCodeRegistry, CskhErrorCodeRegistry>();
builder.Services.AddHostedService<SlaEscalationHostedService>();
builder.Services.AddSingleton<IVinaCopilotTool, ListSlaAtRiskTicketsTool>();
builder.Services.AddSingleton<IVinaCopilotTool, LookupCustomer360Tool>();
builder.Services.AddSingleton<IVinaCopilotTool, CreateEticketDraftTool>();
builder.Services.AddSingleton<IVinaCopilotTool, LookupErrorCodeTool>();
builder.Services.AddHttpClient();
builder.Services.AddSingleton(new SlaAutomationStore(usePostgres ? DbUtil.ToNpgsql(conn) : conn));
builder.Services.AddSingleton(new SkillRoutingStore(usePostgres ? DbUtil.ToNpgsql(conn) : conn));
builder.Services.AddVinaCorePlatform(opts =>
{
    opts.ConnectionString = usePostgres ? DbUtil.ToNpgsql(conn) : conn;
    opts.SystemCode = "MiniCSKH";
    opts.ResolveActor = CskhCopilotHelper.ResolveActor;
    opts.Persona = new VinaCopilotPersona(
        BotName: "CskhCopilot",
        SystemCode: "MiniCSKH",
        RoleTitle: "Tổng đài viên, Trưởng nhóm CSKH & Admin",
        WelcomeMessage: "Xin chào! Tôi là CskhCopilot — trợ lý AI vận hành CSKH 360°. Tôi có thể liệt kê eTicket rủi ro SLA, tra cứu Khách hàng 360°, tra mã lỗi SkyCS hoặc tạo eTicket mới (qua Thẻ Xác Nhận).",
        SuggestedPrompts:
        [
            "Danh sách eTicket rủi ro SLA sắp trễ hạn",
            "Tra cứu hồ sơ khách hàng 360",
            "Tra mã lỗi ErridnSkyCS.ET_Ticket_CheckDB_TicketStatusNotMatched",
            "Tạo eTicket cho khách hàng Minh Anh về lỗi đăng nhập mức cao"
        ],
        SystemInstruction: "Bạn là CskhCopilot — trợ lý AI nghiệp vụ Tổng đài & Chăm sóc Khách hàng (MiniCSKH). Luôn đối chiếu SLA eTicket, hồ sơ Khách hàng 360°, danh mục 493+ mã lỗi SkyCS và bắt buộc qua Thẻ Xác Nhận trước khi tạo eTicket.");
});
// SSO chung: tin token MiniSSO (OIDC RS256).
var rawSsoAuth = Environment.GetEnvironmentVariable("SSO_AUTHORITY")?.Trim();
var ssoAuthority = string.IsNullOrWhiteSpace(rawSsoAuth) || rawSsoAuth.Contains("minisso.onrender.com", StringComparison.OrdinalIgnoreCase)
    ? "https://minisso-pw2f.onrender.com"
    : rawSsoAuth.TrimEnd('/');
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.Authority = ssoAuthority;
    o.RequireHttpsMetadata = ssoAuthority.StartsWith("https");
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuers = new[] { ssoAuthority, "https://vinacore-minisso.vercel.app", "https://minisso-pw2f.onrender.com" },
        ValidateAudience = false, ValidateLifetime = true, NameClaimType = "name", RoleClaimType = "role"
    };
    o.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            if (string.IsNullOrEmpty(ctx.Token)
                && ctx.Request.Cookies.TryGetValue("vc_access_token", out var tok)
                && !string.IsNullOrWhiteSpace(tok))
            {
                ctx.Token = tok;
            }
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IAuthorizationHandler, AuthenticatedOrPublicPathHandler>();
builder.Services.AddAuthorization(o =>
{
    // Khóa toàn bộ endpoint mặc định; chỉ cho phép ẩn danh trên đường dẫn công khai (health, auth).
    var secured = new AuthorizationPolicyBuilder()
        .AddRequirements(new AuthenticatedOrPublicPathRequirement())
        .Build();
    o.FallbackPolicy = secured;
    o.DefaultPolicy = secured;
});
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .SetIsOriginAllowed(origin =>
        Uri.TryCreate(origin, UriKind.Absolute, out var u)
        && (u.Host is "localhost" or "127.0.0.1"
            ? !builder.Environment.IsProduction()
            : u.Scheme == "https" && u.Host == "minicskh-2afa.onrender.com"))
    .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
});
builder.Services.AddFleetObs();
builder.Services.AddControllers(o =>
    o.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(
        new AuthorizationPolicyBuilder().AddRequirements(new AuthenticatedOrPublicPathRequirement()).Build())));
builder.Services.AddSignalR();   // kênh signaling WebRTC (SDP/ICE) cho gọi trình duyệt↔trình duyệt

var app = builder.Build();

static async Task InitializeDatabaseAsync(IServiceProvider services, Microsoft.Extensions.Logging.ILogger logger, string conn)
{
    await using var startupLock = await VinaCore.Core.Data.VinaSafeMigrator.LockStartupAsync(conn, "minicskh");
    using var scope = services.CreateScope();
    await Seeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), includeRichEnterpriseDemo: true);
    logger.LogInformation("Khởi tạo cơ sở dữ liệu MiniCSKH hoàn tất.");
}

if (usePostgres && !app.Environment.IsEnvironment("Testing"))
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async () =>
        {
            for (var attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    await InitializeDatabaseAsync(app.Services, app.Logger, conn);
                    return;
                }
                catch (Exception ex)
                {
                    app.Logger.LogError(ex, "Lỗi khi seed dữ liệu PostgreSQL trên nền (lần {Attempt}/2).", attempt);
                    if (attempt < 2)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(3));
                    }
                }
            }
        });
    });
}
else
{
    await InitializeDatabaseAsync(app.Services, app.Logger, conn);
}

app.UseForwardedHeaders();
app.UseFleetObs();
FleetObs.ReportLicense(ssoAuthority, "minicskh");
app.UseAuthentication();
// Khôi phục danh tính từ cookie phiên cskh_user khi không dùng Bearer JWT
app.Use(async (ctx, next) =>
{
    if (!(ctx.User?.Identity?.IsAuthenticated ?? false)
        && ctx.Request.Cookies.TryGetValue(MiniCSKH.Controllers.ApiAuthController.UserCookieName, out var raw)
        && !string.IsNullOrWhiteSpace(raw))
    {
        // Scope riêng: AppDbContext của request chốt tổ chức ngay khi dựng, nên chỉ được dựng sau khi biết tổ chức.
        using var lookup = ctx.RequestServices.CreateScope();
        var authSvc = lookup.ServiceProvider.GetRequiredService<IAuthSessionService>();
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
            ctx.RequestServices.GetRequiredService<ITenantContext>().OrgId = session.OrgId;
        }
    }
    await next();
});
app.UseLegacyReadOnlyGuard();
app.UseAccountAdminGuard();
app.UseCors();
app.UseAuthorization();
app.Use(MiniCSKH.Services.AccountGate.InvokeAsync);

// SSO chung: endpoint xác thực bằng token MiniSSO.
app.MapGet("/api/whoami", (ClaimsPrincipal u) => Results.Ok(new
{
    app = "minicskh",
    sub = u.FindFirst("sub")?.Value, name = u.Identity?.Name ?? u.FindFirst("name")?.Value,
    email = u.FindFirst("email")?.Value, tenant = u.FindFirst("tenant")?.Value,
    roles = u.FindAll("role").Select(c => c.Value)
})).RequireAuthorization();

// Multi-tenant: org của request = cookie org_key (UI) hoặc header X-Api-Key (API). Đặt TRƯỚC khi dựng AppDbContext.
// Phiên đăng nhập bằng mật khẩu thuộc đúng một tổ chức, không đổi được bằng cookie hay header.
app.Use(async (ctx, next) =>
{
    if (!ctx.Request.Path.StartsWithSegments("/healthz") && ctx.User.Identity?.AuthenticationType != "CskhCookie")
    {
        var key = ctx.Request.Headers["X-Api-Key"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(key)) ctx.Request.Cookies.TryGetValue(TenantContext.CookieName, out key);
        if (!string.IsNullOrWhiteSpace(key))
        {
            using var lookup = app.Services.CreateScope();
            var ldb = lookup.ServiceProvider.GetRequiredService<AppDbContext>();
            var org = await ldb.Orgs.AsNoTracking().FirstOrDefaultAsync(o => o.ApiKey == key);
            if (org != null) ctx.RequestServices.GetRequiredService<ITenantContext>().OrgId = org.Id;
        }
    }
    await next();
});
app.Use(MiniCSKH.Services.SessionTenant.InvokeAsync);

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.Equals("/index.html", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.Redirect("/" + ctx.Request.QueryString.Value, permanent: true);
        return;
    }
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/healthz", () => "ok").AllowAnonymous();
app.MapGet("/health", () => "ok").AllowAnonymous();
app.MapGet("/favicon.ico", () => Results.NoContent()).AllowAnonymous();

// Đăng ký tổ chức mới (nhận khách) — trả về ApiKey; dữ liệu CSKH cô lập theo tổ chức.
app.MapPost("/api/orgs/register", async (RegisterOrgDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Name)) return Results.BadRequest(new { error = "Cần Name." });
    var apiKey = "csk_" + Guid.NewGuid().ToString("N");
    var org = new MiniCSKH.Models.Org { Name = dto.Name.Trim(), ApiKey = apiKey };
    db.Orgs.Add(org);
    await db.SaveChangesAsync();
    return Results.Ok(new { orgId = org.Id, apiKey, note = "Header X-Api-Key (API) hoặc cookie org_key (UI qua /Org)." });
}).RequireAuthorization();   // khóa: chỉ người dùng đã đăng nhập mới tạo được tổ chức

app.MapControllers();
app.MapSlaAutomationEndpoints();
app.MapSkillRoutingEndpoints();
app.MapVinaSsoAuthEndpoints(o =>
{
    o.Authority = ssoAuthority;
});
app.UseVinaCorePlatform();
app.MapHub<MiniCSKH.Hubs.WebRtcSignalingHub>("/hubs/webrtc");
app.MapFallbackToFile("index.html").AllowAnonymous();   // SPA fallback công khai
app.Run();

record RegisterOrgDto(string Name);

sealed class AuthenticatedOrPublicPathRequirement : IAuthorizationRequirement { }

sealed class AuthenticatedOrPublicPathHandler(IHttpContextAccessor accessor)
    : AuthorizationHandler<AuthenticatedOrPublicPathRequirement>
{
    private static readonly string[] PublicPrefixes =
        ["/health", "/healthz", "/api/auth", "/api/v1/auth", "/api/v1/consent", "/api/v1/copilot", "/api/v1/portal", "/api/v1/public/surveys", "/favicon.ico"];

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthenticatedOrPublicPathRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true) { context.Succeed(requirement); return Task.CompletedTask; }
        var http = accessor.HttpContext;
        var path = http?.Request.Path ?? default;
        var isSpaOrStatic = http is not null
            && HttpMethods.IsGet(http.Request.Method)
            && !path.StartsWithSegments("/api") && !path.StartsWithSegments("/hubs");
        if (isSpaOrStatic || PublicPrefixes.Any(p => path.StartsWithSegments(p)))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

public partial class Program;
