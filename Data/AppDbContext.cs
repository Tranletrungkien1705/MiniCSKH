using Microsoft.EntityFrameworkCore;
using MiniCSKH.Models;

namespace MiniCSKH.Data;

public class AppDbContext : DbContext
{
    private readonly Guid _orgId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant) : base(options)
        => _orgId = tenant.OrgId;

    public DbSet<Org> Orgs => Set<Org>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<TicketCategory> Categories => Set<TicketCategory>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> Comments => Set<TicketComment>();
    public DbSet<KbArticle> KbArticles => Set<KbArticle>();
    public DbSet<CallLog> Calls => Set<CallLog>();
    public DbSet<SurveyResponse> Surveys => Set<SurveyResponse>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<CampaignTarget> CampaignTargets => Set<CampaignTarget>();

    // ── cụm port 1:1 từ 2023.8A.SkyCS — xem Models/SkyCs.cs ─────────────────────────
    public DbSet<Sla> Slas => Set<Sla>();
    public DbSet<BizHour> BizHours => Set<BizHour>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CsCustomer> CsCustomers => Set<CsCustomer>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<UserInTeam> UserInTeams => Set<UserInTeam>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ConvLookup> ConvLookups => Set<ConvLookup>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<WorkType> WorkTypes => Set<WorkType>();
    public DbSet<WorkUnit> WorkUnits => Set<WorkUnit>();
    public DbSet<Work> Works => Set<Work>();
    public DbSet<WorkFollow> WorkFollows => Set<WorkFollow>();
    public DbSet<ConvMessage> ConvMessages => Set<ConvMessage>();
    public DbSet<ConvFollow> ConvFollows => Set<ConvFollow>();

    // ── cụm port 1:1 eTicket V20 từ 2023.8A.SkyCS (ETTicketController.cs) ───────────
    public DbSet<EtTicket> EtTickets => Set<EtTicket>();
    public DbSet<EtTicketMessage> EtTicketMessages => Set<EtTicketMessage>();
    public DbSet<EtTicketFollower> EtTicketFollowers => Set<EtTicketFollower>();
    public DbSet<EtTicketAttachFile> EtTicketAttachFiles => Set<EtTicketAttachFile>();
    public DbSet<EtTicketCustomer> EtTicketCustomers => Set<EtTicketCustomer>();

    // ── cụm port 1:1 Cấu hình hệ thống CSKH (SystemSettingController.cs) ────────────
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    // ── cụm port 1:1 Wave 3 (CustomerController / CpnCampaignController / KbController) ─
    public DbSet<MstCustomer> MstCustomers => Set<MstCustomer>();
    public DbSet<CpnCampaign> CpnCampaigns => Set<CpnCampaign>();
    public DbSet<CpnCampaignCustomer> CpnCampaignCustomers => Set<CpnCampaignCustomer>();
    public DbSet<KbPost> KbPosts => Set<KbPost>();

    // ── cụm port 1:1 Wave 4 (Mst_Tag / Mst_Department / Notification) ────────────────
    public DbSet<MstTag> MstTags => Set<MstTag>();
    public DbSet<MstDepartment> MstDepartments => Set<MstDepartment>();
    public DbSet<Notification> Notifications => Set<Notification>();

    // ── cụm port 1:1 Wave 5 (Cpn_SurveyTicket/ZaloCampaign, Sys_User/Group, Mst_Establish*) ─
    public DbSet<CpnSurveyTicket> CpnSurveyTickets => Set<CpnSurveyTicket>();
    public DbSet<EtTicketCpnSurvey> EtTicketCpnSurveys => Set<EtTicketCpnSurvey>();
    public DbSet<CpnZaloCampaign> CpnZaloCampaigns => Set<CpnZaloCampaign>();
    public DbSet<CpnZaloCampaignDtl> CpnZaloCampaignDtls => Set<CpnZaloCampaignDtl>();
    public DbSet<SysUser> SysUsers => Set<SysUser>();
    public DbSet<SysGroup> SysGroups => Set<SysGroup>();
    public DbSet<SysUserInGroup> SysUserInGroups => Set<SysUserInGroup>();
    public DbSet<SysAbilityViewEticket> SysAbilityViewEtickets => Set<SysAbilityViewEticket>();
    public DbSet<SysAbilityViewCustomer> SysAbilityViewCustomers => Set<SysAbilityViewCustomer>();
    public DbSet<MstEstablishAllocateETicket> MstEstablishAllocateETickets => Set<MstEstablishAllocateETicket>();
    public DbSet<SysUserAutoAssignTicket> SysUserAutoAssignTickets => Set<SysUserAutoAssignTicket>();
    public DbSet<MstEstablishRemindETicket> MstEstablishRemindETickets => Set<MstEstablishRemindETicket>();
    public DbSet<MstEstablishReceiveNotifyETicket> MstEstablishReceiveNotifyETickets => Set<MstEstablishReceiveNotifyETicket>();

    // ── cụm port 1:1 Wave 6 (Mst_SLA, Mst_TicketType, Mst_TicketStatus/Priority/Source, Mst_ReceptionChannel, Mst_CampaignType, Sys_Access) ──
    public DbSet<MstSla> MstSlas => Set<MstSla>();
    public DbSet<MstSlaTicketType> MstSlaTicketTypes => Set<MstSlaTicketType>();
    public DbSet<MstSlaWorkingDay> MstSlaWorkingDays => Set<MstSlaWorkingDay>();
    public DbSet<MstTicketType> MstTicketTypes => Set<MstTicketType>();
    public DbSet<MstTicketCustomType> MstTicketCustomTypes => Set<MstTicketCustomType>();
    public DbSet<MstTicketTypeMapCustom> MstTicketTypeMapCustoms => Set<MstTicketTypeMapCustom>();
    public DbSet<MapTicketTypeDepartment> MapTicketTypeDepartments => Set<MapTicketTypeDepartment>();
    public DbSet<MstTicketStatus> MstTicketStatuses => Set<MstTicketStatus>();
    public DbSet<MstTicketPriority> MstTicketPriorities => Set<MstTicketPriority>();
    public DbSet<MstTicketSource> MstTicketSources => Set<MstTicketSource>();
    public DbSet<MstReceptionChannel> MstReceptionChannels => Set<MstReceptionChannel>();
    public DbSet<MstCampaignType> MstCampaignTypes => Set<MstCampaignType>();
    public DbSet<SysModule> SysModules => Set<SysModule>();
    public DbSet<SysObject> SysObjects => Set<SysObject>();
    public DbSet<SysAccess> SysAccesses => Set<SysAccess>();

    // ── cụm port 1:1 Wave 7 (CustomerGroup/Source/Type, Province/District/Ward/Area, Org/NNT/NNTType, CampaignAgent/CallHist, KB_Category, PartnerType/Brand/Dealer, St_SurveyForm, ET_MetaScreenTemplate) ──
    public DbSet<MstCustomerGroup> MstCustomerGroups => Set<MstCustomerGroup>();
    public DbSet<MstCustomerSource> MstCustomerSources => Set<MstCustomerSource>();
    public DbSet<MstCustomerType> MstCustomerTypes => Set<MstCustomerType>();
    public DbSet<MstProvince> MstProvinces => Set<MstProvince>();
    public DbSet<MstDistrict> MstDistricts => Set<MstDistrict>();
    public DbSet<MstWard> MstWards => Set<MstWard>();
    public DbSet<MstArea> MstAreas => Set<MstArea>();
    public DbSet<MstOrg> MstOrgs => Set<MstOrg>();
    public DbSet<MstNnt> MstNnts => Set<MstNnt>();
    public DbSet<MstNntType> MstNntTypes => Set<MstNntType>();
    public DbSet<CpnCampaignAgent> CpnCampaignAgents => Set<CpnCampaignAgent>();
    public DbSet<CpnCampaignCustomerCallHist> CpnCampaignCustomerCallHists => Set<CpnCampaignCustomerCallHist>();
    public DbSet<KbCategory> KbCategories => Set<KbCategory>();
    public DbSet<KbPostCategory> KbPostCategories => Set<KbPostCategory>();
    public DbSet<KbPostShareType> KbPostShareTypes => Set<KbPostShareType>();
    public DbSet<MstPartnerType> MstPartnerTypes => Set<MstPartnerType>();
    public DbSet<MstBrand> MstBrands => Set<MstBrand>();
    public DbSet<MstDealer> MstDealers => Set<MstDealer>();
    public DbSet<StSurveyForm> StSurveyForms => Set<StSurveyForm>();
    public DbSet<ConfigSurveyFormET> ConfigSurveyFormEts => Set<ConfigSurveyFormET>();
    public DbSet<SvCallSurvey> SvCallSurveys => Set<SvCallSurvey>();
    public DbSet<EtMetaScreenTemplate> EtMetaScreenTemplates => Set<EtMetaScreenTemplate>();
    public DbSet<EtMetaColGroup> EtMetaColGroups => Set<EtMetaColGroup>();
    public DbSet<EtMetaColGroupSpec> EtMetaColGroupSpecs => Set<EtMetaColGroupSpec>();

    // ── cụm port 1:1 Wave 8 (Call_Call/CCQueue, ET_TicketOrg/TalkTime, ET_DynamicColumns/MetaColumn*, Email_Batch*, Hst_KBPost*, Inos_License*, Attach/FileSv, Map_UserInNotifyType/BizCol/SysOutSide) ──
    public DbSet<CallCall> CallCalls => Set<CallCall>();
    public DbSet<CallCallBizRef> CallCallBizRefs => Set<CallCallBizRef>();
    public DbSet<CcQueue> CcQueues => Set<CcQueue>();
    public DbSet<EtTicketOrg> EtTicketOrgs => Set<EtTicketOrg>();
    public DbSet<EtTicketOrgFollow> EtTicketOrgFollows => Set<EtTicketOrgFollow>();
    public DbSet<EtTicketTalkTime> EtTicketTalkTimes => Set<EtTicketTalkTime>();
    public DbSet<EtTicketMessageCall> EtTicketMessageCalls => Set<EtTicketMessageCall>();
    public DbSet<EtDynamicColumn> EtDynamicColumns => Set<EtDynamicColumn>();
    public DbSet<EtMetaColumnDataType> EtMetaColumnDataTypes => Set<EtMetaColumnDataType>();
    public DbSet<EtMetaColumnOperatorType> EtMetaColumnOperatorTypes => Set<EtMetaColumnOperatorType>();
    public DbSet<EtOptionValue> EtOptionValues => Set<EtOptionValue>();
    public DbSet<EmailBatchSendEmail> EmailBatchSendEmails => Set<EmailBatchSendEmail>();
    public DbSet<EmailBatchSendEmailTo> EmailBatchSendEmailTos => Set<EmailBatchSendEmailTo>();
    public DbSet<EmailBatchSendEmailBcc> EmailBatchSendEmailBccs => Set<EmailBatchSendEmailBcc>();
    public DbSet<HstKbPost> HstKbPosts => Set<HstKbPost>();
    public DbSet<HstKbPostCategory> HstKbPostCategories => Set<HstKbPostCategory>();
    public DbSet<HstKbPostTag> HstKbPostTags => Set<HstKbPostTag>();
    public DbSet<InosOrgLicense> InosOrgLicenses => Set<InosOrgLicense>();
    public DbSet<InvoiceLicenseCreHist> InvoiceLicenseCreHists => Set<InvoiceLicenseCreHist>();
    public DbSet<CpnSurveyTicketCustomField> CpnSurveyTicketCustomFields => Set<CpnSurveyTicketCustomField>();
    public DbSet<CpnSurveyTicketETAttachFile> CpnSurveyTicketETAttachFiles => Set<CpnSurveyTicketETAttachFile>();
    public DbSet<BizAttachFile> BizAttachFiles => Set<BizAttachFile>();
    public DbSet<FileSvFile> FileSvFiles => Set<FileSvFile>();
    public DbSet<MapUserInNotifyType> MapUserInNotifyTypes => Set<MapUserInNotifyType>();
    public DbSet<MapBizColCustomerCol> MapBizColCustomerCols => Set<MapBizColCustomerCol>();
    public DbSet<MapNetworkSysOutSide> MapNetworkSysOutSides => Set<MapNetworkSysOutSide>();

    // ── cụm port 1:1 Wave 9 (32 bảng — 8 cụm) ────────────────────────────────────
    public DbSet<CarCar> CarCars => Set<CarCar>();
    public DbSet<MstCustomerV20> MstCustomerV20s => Set<MstCustomerV20>();
    public DbSet<CustomerInCustomerV20> CustomerInCustomerV20s => Set<CustomerInCustomerV20>();
    public DbSet<MstSvInosOrgInvite> MstSvInosOrgInvites => Set<MstSvInosOrgInvite>();
    public DbSet<MstSvInosOrgUser> MstSvInosOrgUsers => Set<MstSvInosOrgUser>();
    public DbSet<MstSvInosPackage> MstSvInosPackages => Set<MstSvInosPackage>();
    public DbSet<MstSvInosUser> MstSvInosUsers => Set<MstSvInosUser>();
    public DbSet<MstSvMstNetwork> MstSvMstNetworks => Set<MstSvMstNetwork>();
    public DbSet<MstCustomerContact> MstCustomerContacts => Set<MstCustomerContact>();
    public DbSet<MstCustomerHist> MstCustomerHists => Set<MstCustomerHist>();
    public DbSet<MstCustomerInArea> MstCustomerInAreas => Set<MstCustomerInArea>();
    public DbSet<MstCustomerInCustomerGroup> MstCustomerInCustomerGroups => Set<MstCustomerInCustomerGroup>();
    public DbSet<MstCustomerInPartnerType> MstCustomerInPartnerTypes => Set<MstCustomerInPartnerType>();
    public DbSet<MstChannelCall> MstChannelCalls => Set<MstChannelCall>();
    public DbSet<MstChannelType> MstChannelTypes => Set<MstChannelType>();
    public DbSet<MstColumnConfig> MstColumnConfigs => Set<MstColumnConfig>();
    public DbSet<MdMetaColGroupSpec> MdMetaColGroupSpecs => Set<MdMetaColGroupSpec>();
    public DbSet<MstSlaCustomerGroupCn> MstSlaCustomerGroupCns => Set<MstSlaCustomerGroupCn>();
    public DbSet<MstSlaTicketCustomType> MstSlaTicketCustomTypes => Set<MstSlaTicketCustomType>();
    public DbSet<MstSpecCustomField> MstSpecCustomFields => Set<MstSpecCustomField>();
    public DbSet<MstSpecUnit> MstSpecUnits => Set<MstSpecUnit>();
    public DbSet<MstSubmissionFormMessage> MstSubmissionFormMessages => Set<MstSubmissionFormMessage>();
    public DbSet<MstSubmissionFormZns> MstSubmissionFormZnses => Set<MstSubmissionFormZns>();
    public DbSet<MstOa> MstOas => Set<MstOa>();
    public DbSet<MstManageNotify> MstManageNotifies => Set<MstManageNotify>();
    public DbSet<MstCurrencyEx> MstCurrencyExes => Set<MstCurrencyEx>();
    public DbSet<MstFund> MstFunds => Set<MstFund>();
    public DbSet<MstGovIdType> MstGovIdTypes => Set<MstGovIdType>();
    public DbSet<MstBulletinType> MstBulletinTypes => Set<MstBulletinType>();
    public DbSet<MstCateShareType> MstCateShareTypes => Set<MstCateShareType>();
    public DbSet<MstAudioAnalysisTypeSearch> MstAudioAnalysisTypeSearches => Set<MstAudioAnalysisTypeSearch>();
    public DbSet<MstParamPrivate> MstParamPrivates => Set<MstParamPrivate>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        if (Database.IsNpgsql()) b.HasDefaultSchema("minicskh");
        b.Entity<Org>().HasIndex(x => x.ApiKey).IsUnique();
        b.Entity<Agent>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<TicketCategory>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<KbArticle>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<CallLog>(e =>
        {
            e.Ignore(x => x.DurationText);
            e.HasOne(x => x.Agent).WithMany().HasForeignKey(x => x.AgentId);
            e.HasOne(x => x.Ticket).WithMany().HasForeignKey(x => x.TicketId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Ticket>(e =>
        {
            e.Property(x => x.Code).HasMaxLength(20);
            e.Property(x => x.Subject).HasMaxLength(300);
            e.HasIndex(x => x.Code);
            e.Ignore(x => x.IsOpen);
            e.Ignore(x => x.IsOverdue);
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId);
            e.HasOne(x => x.AssignedAgent).WithMany().HasForeignKey(x => x.AssignedAgentId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<TicketComment>(e =>
        {
            e.HasOne(x => x.Ticket).WithMany(x => x.Comments).HasForeignKey(x => x.TicketId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SurveyResponse>(e =>
        {
            e.Ignore(x => x.Responded);
            e.HasIndex(x => x.Code);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Campaign>(e =>
        {
            e.Ignore(x => x.Total); e.Ignore(x => x.Reached);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CampaignTarget>(e =>
        {
            e.HasOne(x => x.Campaign).WithMany(x => x.Targets).HasForeignKey(x => x.CampaignId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        CauHinhSkyCs(b);
    }

    /// <summary>
    /// Cấu hình cho cụm port 1:1 từ 2023.8A.SkyCS. Mọi bảng đều lọc theo tenant giống mẫu nhà.
    /// Các thuộc tính CHỈ-TÍNH (không phải cột nguồn) phải Ignore, nếu không EF sinh cột thừa
    /// ⇒ lệch 1:1 về cột. Danh sách: Sla.IsActive/*Desc (ánh xạ của AvailableStatus + phút),
    /// Conversation.TagList, WorkUnit.Duration, Work.StatusDesc.
    ///
    /// KHÔNG dựng khóa ngoại thật cho các cột *Id của cụm này, và các thuộc tính điều hướng
    /// (Customer/Team/Product/SLA/Pic/WorkType/WorkUnit) đều Ignore — có LÝ DO 1:1, không phải cho tiện:
    ///  • Nguồn coi giá trị <c>0</c> là "không chọn" (ConvEdit.cshtml:96/130 và AddWork.cshtml:118/204
    ///    đều có &lt;option value="0"&gt; rỗng). Dựng ràng buộc FK thì 0 vi phạm ngay ⇒ lưu là lỗi.
    ///    Đã sập thật: SQLite Error 19 'FOREIGN KEY constraint failed' khi tạo công việc không chọn loại.
    ///  • Thuộc tính <c>[ForeignKey]</c> ở nguồn (vd Models/Work.cs:64, Conversation.cs:57) là siêu dữ liệu
    ///    của tầng mbiz để join, KHÔNG sinh ràng buộc trong DB.
    ///  • Nguồn cũng nạp đối tượng liên quan bằng lệnh Get RIÊNG, không join sẵn:
    ///    <c>WorkManager.cs:GetDetail</c> gọi WorkTypeManager.Get / WorkUnitManager.Get / ProductManager.Get,
    ///    <c>ConversationController.cs:1101</c> gọi CustomerManager.Get.
    ///    Vì vậy Services/SkyCsService.cs cũng nạp tay — đúng đường đi của nguồn.
    /// </summary>
    private void CauHinhSkyCs(ModelBuilder b)
    {
        b.Entity<Sla>(e =>
        {
            e.Ignore(x => x.IsActive);
            e.Ignore(x => x.FirstResponseTimeDesc);
            e.Ignore(x => x.EveryResponseTimeDesc);
            e.Ignore(x => x.ResolutionTimeDesc);
            e.Property(x => x.Level).HasMaxLength(10);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<BizHour>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<Company>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<CsCustomer>(e =>
        {
            e.Ignore(x => x.Company);            // xem ghi chú "KHÔNG dựng khóa ngoại" ở dưới
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Team>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<UserInTeam>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<Product>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<ConvLookup>(e =>
        {
            e.HasIndex(x => new { x.Kind, x.Code });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Conversation>(e =>
        {
            e.Ignore(x => x.TagList);
            e.Ignore(x => x.IsSlaSatisfied);       // nguồn Conversation.cs:217 — tính bởi CalcSlaSatisfaction, không lưu
            e.Property(x => x.Title).HasMaxLength(300);
            // KHÔNG dựng khóa ngoại cho CustomerId/TeamId/ProductId/SLAId/PicId — xem ghi chú ở dưới.
            e.Ignore(x => x.Customer);
            e.Ignore(x => x.Team);
            e.Ignore(x => x.Product);
            e.Ignore(x => x.SLA);
            e.Ignore(x => x.Pic);
            e.Ignore(x => x.Messages);
            e.Ignore(x => x.Followers);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ConvMessage>(e =>
        {
            e.HasIndex(x => x.ConvId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ConvFollow>(e =>
        {
            e.HasIndex(x => new { x.ConvId, x.UserId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── eTicket V20 (ETTicketController.cs — ET_Ticket*) ────────────────────────
        b.Entity<EtTicket>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.Property(x => x.TicketName).HasMaxLength(400);
            e.HasIndex(x => x.TicketID);
            e.HasIndex(x => x.TicketStatus);
            e.Ignore(x => x.TagList);
            e.Ignore(x => x.IsClosedOrCancelled);
            e.Ignore(x => x.FlagOutOfDate);
            e.Ignore(x => x.FlagNotRespondingSLA);
            e.Ignore(x => x.Messages);
            e.Ignore(x => x.Followers);
            e.Ignore(x => x.AttachFiles);
            e.Ignore(x => x.Customers);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketMessage>(e =>
        {
            e.HasIndex(x => x.TicketID);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketFollower>(e =>
        {
            e.HasIndex(x => new { x.TicketID, x.AgentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketAttachFile>(e =>
        {
            e.HasIndex(x => x.TicketID);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketCustomer>(e =>
        {
            e.HasIndex(x => x.TicketID);
            e.HasIndex(x => x.CustomerCodeSys);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SystemSetting>(e =>
        {
            e.Property(x => x.SettingKey).HasMaxLength(80);
            e.Property(x => x.Category).HasMaxLength(40);
            e.HasIndex(x => new { x.OrgId, x.SettingKey });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 3: Mst_Customer / CpnCampaign / KB_Post ────────────────────────────
        b.Entity<MstCustomer>(e =>
        {
            e.Property(x => x.CustomerCode).HasMaxLength(50);
            e.Property(x => x.CustomerName).HasMaxLength(250);
            e.Property(x => x.Phone).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.Address).HasMaxLength(500);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.CustomerCode });
            e.HasIndex(x => x.Phone);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnCampaign>(e =>
        {
            e.Property(x => x.CampaignCode).HasMaxLength(50);
            e.Property(x => x.CampaignName).HasMaxLength(250);
            e.Property(x => x.CampaignType).HasMaxLength(50);
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.CampaignCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnCampaignCustomer>(e =>
        {
            e.Property(x => x.CampaignCode).HasMaxLength(50);
            e.Property(x => x.CustomerCode).HasMaxLength(50);
            e.Property(x => x.CustomerName).HasMaxLength(250);
            e.Ignore(x => x.CallStatusText);
            e.HasIndex(x => new { x.OrgId, x.CampaignCode, x.CustomerCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<KbPost>(e =>
        {
            e.Property(x => x.PostId).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(250);
            e.Property(x => x.Summary).HasMaxLength(500);
            e.Property(x => x.CategoryCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.PostId });
            e.HasIndex(x => x.CategoryCode);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 4: Mst_Tag / Mst_Department / Notification ─────────────────────────
        b.Entity<MstTag>(e =>
        {
            e.Property(x => x.TagCode).HasMaxLength(50);
            e.Property(x => x.TagName).HasMaxLength(250);
            e.Property(x => x.TagType).HasMaxLength(50);
            e.Property(x => x.Color).HasMaxLength(50);
            e.Property(x => x.Desc).HasMaxLength(500);
            e.Property(x => x.NNTCode).HasMaxLength(50);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.TagCode });
            e.HasIndex(x => x.TagType);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDepartment>(e =>
        {
            e.Property(x => x.OrgCode).HasMaxLength(50);
            e.Property(x => x.DepartmentCode).HasMaxLength(50);
            e.Property(x => x.DepartmentName).HasMaxLength(250);
            e.Property(x => x.ParentCode).HasMaxLength(50);
            e.Property(x => x.Desc).HasMaxLength(500);
            e.Property(x => x.NNTCode).HasMaxLength(50);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.DepartmentCode });
            e.HasIndex(x => x.ParentCode);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Notification>(e =>
        {
            e.Property(x => x.NotifyID).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(250);
            e.Property(x => x.SenderCode).HasMaxLength(100);
            e.Property(x => x.ReceiverCode).HasMaxLength(100);
            e.Property(x => x.NNTCode).HasMaxLength(50);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.NotifyID });
            e.HasIndex(x => x.ReceiverCode);
            e.HasIndex(x => x.SendDate);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 5: Cpn_SurveyTicket / Cpn_ZaloCampaign / Sys_User / Sys_Group / Mst_Establish* ──
        b.Entity<CpnSurveyTicket>(e =>
        {
            e.Property(x => x.CpnSvTicketCode).HasMaxLength(50);
            e.Property(x => x.CpnSvTicketName).HasMaxLength(250);
            e.Property(x => x.SurveyScope).HasMaxLength(50);
            e.Property(x => x.CpnSvTKStatus).HasMaxLength(30);
            e.Property(x => x.TicketType).HasMaxLength(50);
            e.Property(x => x.OrgIDCreate).HasMaxLength(50);
            e.Property(x => x.DeploySuccessRate).HasPrecision(5, 2);
            e.Property(x => x.SatisfactionRate).HasPrecision(5, 2);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.CpnSvTicketCode });
            e.HasIndex(x => x.CpnSvTKStatus);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketCpnSurvey>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.Property(x => x.ColCode).HasMaxLength(50);
            e.Property(x => x.CpnSvTicketCode).HasMaxLength(50);
            e.Property(x => x.ColValue).HasMaxLength(1000);
            e.HasIndex(x => new { x.OrgId, x.CpnSvTicketCode, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnZaloCampaign>(e =>
        {
            e.Property(x => x.ZaloCpnCode).HasMaxLength(50);
            e.Property(x => x.ZaloCpnName).HasMaxLength(250);
            e.Property(x => x.CampaignTypeCode).HasMaxLength(50);
            e.Property(x => x.ZaloSendType).HasMaxLength(30);
            e.Property(x => x.SubFormCode).HasMaxLength(50);
            e.Property(x => x.SubFormName).HasMaxLength(250);
            e.Property(x => x.ZaloCpnStatus).HasMaxLength(30);
            e.Property(x => x.IDZNS).HasMaxLength(50);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.ZaloCpnCode });
            e.HasIndex(x => x.ZaloCpnStatus);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnZaloCampaignDtl>(e =>
        {
            e.Property(x => x.ZaloCpnCode).HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(50);
            e.Property(x => x.CustomerCode).HasMaxLength(50);
            e.Property(x => x.CustomerName).HasMaxLength(250);
            e.Property(x => x.CustomerPhone).HasMaxLength(50);
            e.Property(x => x.ZaloCpnDtlStatus).HasMaxLength(30);
            e.HasIndex(x => new { x.OrgId, x.ZaloCpnCode, x.CustomerPhone });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUser>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.Property(x => x.UserName).HasMaxLength(250);
            e.Property(x => x.EMail).HasMaxLength(150);
            e.Property(x => x.PhoneNo).HasMaxLength(50);
            e.Property(x => x.DepartmentCode).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.UserCode });
            e.HasIndex(x => x.DepartmentCode);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysGroup>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(50);
            e.Property(x => x.GroupName).HasMaxLength(250);
            e.Property(x => x.GroupDesc).HasMaxLength(500);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.GroupCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUserInGroup>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(50);
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysAbilityViewEticket>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.GroupCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysAbilityViewCustomer>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.GroupCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstEstablishAllocateETicket>(e =>
        {
            e.Property(x => x.AllocateETCode).HasMaxLength(50);
            e.Property(x => x.DepartmentCode).HasMaxLength(50);
            e.Property(x => x.AgentCode).HasMaxLength(100);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.HasIndex(x => new { x.OrgId, x.AllocateETCode });
            e.HasIndex(x => x.DepartmentCode);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUserAutoAssignTicket>(e =>
        {
            e.Property(x => x.DepartmentCode).HasMaxLength(50);
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.HasIndex(x => new { x.OrgId, x.DepartmentCode, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstEstablishRemindETicket>(e =>
        {
            e.Property(x => x.EstablishID).HasMaxLength(50);
            e.Property(x => x.SubFormCodeEmail).HasMaxLength(50);
            e.Property(x => x.SubFormCodeSMS).HasMaxLength(50);
            e.Property(x => x.SubFormCodeZalo).HasMaxLength(50);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.HasIndex(x => new { x.OrgId, x.EstablishID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstEstablishReceiveNotifyETicket>(e =>
        {
            e.Property(x => x.AgentCode).HasMaxLength(100);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.HasIndex(x => new { x.OrgId, x.AgentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 6: Mst_SLA / Mst_TicketType / Mst_TicketCatalog / Mst_ReceptionChannel / Mst_CampaignType / Sys_Access ──
        b.Entity<MstSla>(e =>
        {
            e.Property(x => x.SLAID).HasMaxLength(50);
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.SLALevel).HasMaxLength(50);
            e.Property(x => x.SLADesc).HasMaxLength(500);
            e.Property(x => x.SLAStatus).HasMaxLength(20);
            e.Ignore(x => x.StatusText);
            e.HasIndex(x => new { x.OrgId, x.SLAID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSlaTicketType>(e =>
        {
            e.Property(x => x.SLAID).HasMaxLength(50);
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketType).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.SLAID, x.TicketType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSlaWorkingDay>(e =>
        {
            e.Property(x => x.SLAID).HasMaxLength(50);
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.SLAWorkingDayCode).HasMaxLength(20);
            e.Property(x => x.SLAWorkingDayName).HasMaxLength(100);
            e.HasIndex(x => new { x.OrgId, x.SLAID, x.SLAWorkingDayCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketType>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketType).HasMaxLength(50);
            e.Property(x => x.AgentTicketTypeName).HasMaxLength(250);
            e.Property(x => x.CustomerTicketTypeName).HasMaxLength(250);
            e.Property(x => x.FlagUseType).HasMaxLength(20);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Property(x => x.BusinessType).HasMaxLength(50);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.TicketType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketCustomType>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketCustomType).HasMaxLength(50);
            e.Property(x => x.AgentTicketCustomTypeName).HasMaxLength(250);
            e.Property(x => x.CustomerTicketCustomTypeName).HasMaxLength(250);
            e.Property(x => x.FlagUseType).HasMaxLength(20);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.TicketCustomType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketTypeMapCustom>(e =>
        {
            e.Property(x => x.TicketType).HasMaxLength(50);
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketCustomType).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.TicketType, x.TicketCustomType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MapTicketTypeDepartment>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.DepartmentCode).HasMaxLength(50);
            e.Property(x => x.TicketType).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.DepartmentCode, x.TicketType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketStatus>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketStatus).HasMaxLength(50);
            e.Property(x => x.AgentTicketStatusName).HasMaxLength(250);
            e.Property(x => x.CustomerTicketStatusName).HasMaxLength(250);
            e.Property(x => x.FlagUseType).HasMaxLength(20);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.TicketStatus });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketPriority>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketPriority).HasMaxLength(50);
            e.Property(x => x.AgentTicketPriorityName).HasMaxLength(250);
            e.Property(x => x.CustomerTicketPriorityName).HasMaxLength(250);
            e.Property(x => x.FlagUseType).HasMaxLength(20);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.TicketPriority });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketSource>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.TicketSource).HasMaxLength(50);
            e.Property(x => x.AgentTicketSourceName).HasMaxLength(250);
            e.Property(x => x.CustomerTicketSourceName).HasMaxLength(250);
            e.Property(x => x.FlagUseType).HasMaxLength(20);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.TicketSource });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstReceptionChannel>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.ReceptionChannel).HasMaxLength(50);
            e.Property(x => x.AgentReceptionChannelName).HasMaxLength(250);
            e.Property(x => x.CustomerReceptionChannelName).HasMaxLength(250);
            e.Property(x => x.FlagUseType).HasMaxLength(20);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ReceptionChannel });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCampaignType>(e =>
        {
            e.Property(x => x.CampaignTypeCode).HasMaxLength(50);
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CampaignTypeName).HasMaxLength(250);
            e.Property(x => x.CampaignTypeDesc).HasMaxLength(500);
            e.Property(x => x.Remark).HasMaxLength(500);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CampaignTypeCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysModule>(e =>
        {
            e.Property(x => x.ModuleCode).HasMaxLength(50);
            e.Property(x => x.ModuleName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ModuleCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysObject>(e =>
        {
            e.Property(x => x.ObjectCode).HasMaxLength(100);
            e.Property(x => x.ObjectName).HasMaxLength(250);
            e.Property(x => x.ObjectType).HasMaxLength(30);
            e.Property(x => x.FlagExecModal).HasMaxLength(5);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ObjectCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysAccess>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(50);
            e.Property(x => x.ObjectCode).HasMaxLength(100);
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.ObjectCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 7: 8 cụm mới ─────────────────────────────────────────────────────
        b.Entity<MstCustomerGroup>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CustomerGrpCode).HasMaxLength(50);
            e.Property(x => x.CustomerGrpName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CustomerGrpCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerSource>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CustomerSourceCode).HasMaxLength(50);
            e.Property(x => x.CustomerSourceName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CustomerSourceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerType>(e =>
        {
            e.Property(x => x.CustomerType).HasMaxLength(50);
            e.Property(x => x.CustomerTypeName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CustomerType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstProvince>(e =>
        {
            e.Property(x => x.ProvinceCode).HasMaxLength(50);
            e.Property(x => x.ProvinceName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ProvinceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDistrict>(e =>
        {
            e.Property(x => x.DistrictCode).HasMaxLength(50);
            e.Property(x => x.ProvinceCode).HasMaxLength(50);
            e.Property(x => x.DistrictName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.DistrictCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstWard>(e =>
        {
            e.Property(x => x.WardCode).HasMaxLength(50);
            e.Property(x => x.ProvinceCode).HasMaxLength(50);
            e.Property(x => x.DistrictCode).HasMaxLength(50);
            e.Property(x => x.WardName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.WardCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstArea>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.AreaCode).HasMaxLength(50);
            e.Property(x => x.AreaName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.AreaCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstOrg>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.OrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstNnt>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.MST).HasMaxLength(50);
            e.Property(x => x.NNTFullName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.MST });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstNntType>(e =>
        {
            e.Property(x => x.NNTType).HasMaxLength(50);
            e.Property(x => x.NNTTypeName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.NNTType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnCampaignAgent>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CampaignCode).HasMaxLength(50);
            e.Property(x => x.AgentCode).HasMaxLength(100);
            e.HasIndex(x => new { x.OrgId, x.CampaignCode, x.AgentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnCampaignCustomerCallHist>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CampaignCode).HasMaxLength(50);
            e.Property(x => x.AgentCode).HasMaxLength(100);
            e.Property(x => x.CustomerPhoneNo).HasMaxLength(50);
            e.Property(x => x.CampaignCustomerCallStatus).HasMaxLength(30);
            e.HasIndex(x => new { x.OrgId, x.CampaignCode, x.CustomerPhoneNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<KbCategory>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CategoryCode).HasMaxLength(50);
            e.Property(x => x.CategoryName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CategoryCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<KbPostCategory>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.PostCode).HasMaxLength(50);
            e.Property(x => x.CategoryCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.PostCode, x.CategoryCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<KbPostShareType>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.PostCode).HasMaxLength(50);
            e.Property(x => x.CateShareType).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.PostCode, x.CateShareType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstPartnerType>(e =>
        {
            e.Property(x => x.PartnerType).HasMaxLength(50);
            e.Property(x => x.PartnerTypeName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.PartnerType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstBrand>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.BrandCode).HasMaxLength(50);
            e.Property(x => x.BrandName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.BrandCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDealer>(e =>
        {
            e.Property(x => x.DLCode).HasMaxLength(50);
            e.Property(x => x.DLName).HasMaxLength(250);
            e.Property(x => x.ProvinceCode).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.DLCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<StSurveyForm>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.FrmSurveyCode).HasMaxLength(50);
            e.Property(x => x.FrmSurveyName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.FrmSurveyCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ConfigSurveyFormET>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.FrmSurveyCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.FrmSurveyCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SvCallSurvey>(e =>
        {
            e.Property(x => x.SurveyCode).HasMaxLength(50);
            e.Property(x => x.SurveyName).HasMaxLength(250);
            e.Property(x => x.AgentCodeSurvey).HasMaxLength(100);
            e.Property(x => x.SurveyStatus).HasMaxLength(30);
            e.HasIndex(x => new { x.OrgId, x.SurveyCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtMetaScreenTemplate>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.ETScrTplCodeSys).HasMaxLength(50);
            e.Property(x => x.ScrTplCode).HasMaxLength(50);
            e.Property(x => x.ScrTplName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ETScrTplCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtMetaColGroup>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.ETScrTplCodeSys).HasMaxLength(50);
            e.Property(x => x.TicketColGrpCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.ETScrTplCodeSys, x.TicketColGrpCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtMetaColGroupSpec>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.ETScrTplCodeSys).HasMaxLength(50);
            e.Property(x => x.TicketColGrpCode).HasMaxLength(50);
            e.Property(x => x.TicketColCfgCodeSys).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.ETScrTplCodeSys, x.TicketColGrpCode, x.TicketColCfgCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        // ── Wave 8: 26 DbSet (8 cụm) ─────────────────────────────────────────────────
        b.Entity<CallCall>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CallId).HasMaxLength(80);
            e.Property(x => x.TalkTimeToMinutes).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.CallId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CallCallBizRef>(e =>
        {
            e.Property(x => x.CallId).HasMaxLength(80);
            e.Property(x => x.BizRefCode).HasMaxLength(80);
            e.Property(x => x.BizType).HasMaxLength(40);
            e.HasIndex(x => new { x.OrgId, x.CallId, x.BizRefCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CcQueue>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.Alias).HasMaxLength(150);
            e.Property(x => x.Strategy).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.QueueId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketOrg>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.TicketID, x.SrcOrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketOrgFollow>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.TicketID, x.SrcOrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketTalkTime>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketMessageCall>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.Property(x => x.CallID).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.TicketID, x.CallID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtDynamicColumn>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(50);
            e.Property(x => x.TicketColCfgCodeSys).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.TicketID, x.TicketColCfgCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtMetaColumnDataType>(e =>
        {
            e.Property(x => x.ColDataType).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ColDataType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtMetaColumnOperatorType>(e =>
        {
            e.Property(x => x.ColOperatorType).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ColOperatorType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtOptionValue>(e =>
        {
            e.Property(x => x.TicketColCfgCodeSys).HasMaxLength(50);
            e.Property(x => x.Key).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.TicketColCfgCodeSys, x.Key });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EmailBatchSendEmail>(e =>
        {
            e.Property(x => x.BatchCode).HasMaxLength(50);
            e.Property(x => x.Subject).HasMaxLength(300);
            e.Property(x => x.Status).HasMaxLength(30);
            e.HasIndex(x => new { x.OrgId, x.BatchCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EmailBatchSendEmailTo>(e =>
        {
            e.Property(x => x.BatchCode).HasMaxLength(50);
            e.Property(x => x.EmailCode).HasMaxLength(150);
            e.HasIndex(x => new { x.OrgId, x.BatchCode, x.EmailCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EmailBatchSendEmailBcc>(e =>
        {
            e.Property(x => x.BatchCode).HasMaxLength(50);
            e.Property(x => x.EmailCode).HasMaxLength(150);
            e.HasIndex(x => new { x.OrgId, x.BatchCode, x.EmailCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<HstKbPost>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.HstPostNo).HasMaxLength(50);
            e.Property(x => x.PostCode).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(300);
            e.HasIndex(x => new { x.OrgId, x.HstPostNo });
            e.HasIndex(x => new { x.OrgId, x.PostCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<HstKbPostCategory>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.HstPostNo).HasMaxLength(50);
            e.Property(x => x.CategoryCode).HasMaxLength(50);
            e.Property(x => x.PostCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.HstPostNo, x.CategoryCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<HstKbPostTag>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.HstPostNo).HasMaxLength(50);
            e.Property(x => x.TagID).HasMaxLength(50);
            e.Property(x => x.PostCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.HstPostNo, x.TagID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InosOrgLicense>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.LicenseCode).HasMaxLength(50);
            e.Property(x => x.PackageId).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.LicenseCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceLicenseCreHist>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.PackageId).HasMaxLength(50);
            e.Property(x => x.osip_Price).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.SrcOrgID, x.PackageId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnSurveyTicketCustomField>(e =>
        {
            e.Property(x => x.CpnSvTicketCode).HasMaxLength(50);
            e.Property(x => x.ColCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.CpnSvTicketCode, x.ColCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnSurveyTicketETAttachFile>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.CpnSvTicketCode).HasMaxLength(50);
            e.Property(x => x.FileName).HasMaxLength(250);
            e.HasIndex(x => new { x.OrgId, x.CpnSvTicketCode, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<BizAttachFile>(e =>
        {
            e.Property(x => x.FileName).HasMaxLength(250);
            e.Property(x => x.FileMD5Hash).HasMaxLength(100);
            e.Property(x => x.BizAttachType).HasMaxLength(40);
            e.Property(x => x.BizAttachCode).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.FileMD5Hash });
            e.HasIndex(x => new { x.OrgId, x.BizAttachType, x.BizAttachCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<FileSvFile>(e =>
        {
            e.Property(x => x.FileId).HasMaxLength(80);
            e.Property(x => x.FileFullName).HasMaxLength(250);
            e.Property(x => x.FileType).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.FileId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MapUserInNotifyType>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.Property(x => x.NotifyType).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.NotifyType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MapBizColCustomerCol>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.BizType).HasMaxLength(50);
            e.Property(x => x.BizCol).HasMaxLength(80);
            e.Property(x => x.ColCodeSys).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.BizType, x.BizCol });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MapNetworkSysOutSide>(e =>
        {
            e.Property(x => x.NetworkID).HasMaxLength(50);
            e.Property(x => x.SysOSCode).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.NetworkID, x.SysOSCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        // ── Wave 9: 32 DbSet (8 cụm) ─────────────────────────────────────────────────
        b.Entity<CarCar>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.PlateNoSys).HasMaxLength(80);
            e.Property(x => x.PlateNo).HasMaxLength(50);
            e.Property(x => x.VIN).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.PlateNoSys });
            e.HasIndex(x => new { x.OrgId, x.PlateNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerV20>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.CustomerCode).HasMaxLength(60);
            e.Property(x => x.CustomerName).HasMaxLength(250);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys });
            e.HasIndex(x => new { x.OrgId, x.CustomerPhoneNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CustomerInCustomerV20>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSysPerson).HasMaxLength(60);
            e.Property(x => x.CustomerCodeSysOrg).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSysPerson, x.CustomerCodeSysOrg });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvInosOrgInvite>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.MST).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.MST, x.Email });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvInosOrgUser>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.MST).HasMaxLength(50);
            e.Property(x => x.UserId).HasMaxLength(80);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.MST, x.UserId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvInosPackage>(e =>
        {
            e.Property(x => x.MST).HasMaxLength(50);
            e.Property(x => x.PackageId).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.MST, x.PackageId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvInosUser>(e =>
        {
            e.Property(x => x.MST).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.InosUserId).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.Email });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvMstNetwork>(e =>
        {
            e.Property(x => x.NetworkID).HasMaxLength(50);
            e.Property(x => x.NetworkName).HasMaxLength(250);
            e.Property(x => x.MST).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.NetworkID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerContact>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.CustomerCodeSysContact).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.CustomerCodeSysContact });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerHist>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerInArea>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.AreaCode).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.AreaCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerInCustomerGroup>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerGrpCode).HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.CustomerGrpCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerInPartnerType>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.PartnerType).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.PartnerType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstChannelCall>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SrcOrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstChannelType>(e =>
        {
            e.Property(x => x.ChannelType).HasMaxLength(50);
            e.Property(x => x.ChannelTypeName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ChannelType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstColumnConfig>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TableName).HasMaxLength(80);
            e.Property(x => x.ColumnName).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.TableName, x.ColumnName });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MdMetaColGroupSpec>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ColGrpCodeSys).HasMaxLength(60);
            e.Property(x => x.ColCodeSys).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ColGrpCodeSys, x.ColCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSlaCustomerGroupCn>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerGrpCode).HasMaxLength(50);
            e.Property(x => x.SLAID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.SLAID, x.CustomerGrpCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSlaTicketCustomType>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SLAID).HasMaxLength(50);
            e.Property(x => x.TicketCustomType).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.SLAID, x.TicketCustomType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpecCustomField>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SpecCustomFieldCode).HasMaxLength(60);
            e.Property(x => x.SpecCustomFieldName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.SpecCustomFieldCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpecUnit>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SpecCode).HasMaxLength(60);
            e.Property(x => x.UnitCode).HasMaxLength(50);
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.Property(x => x.Length).HasPrecision(18, 4);
            e.Property(x => x.Width).HasPrecision(18, 4);
            e.Property(x => x.Height).HasPrecision(18, 4);
            e.Property(x => x.Volume).HasPrecision(18, 4);
            e.Property(x => x.Weight).HasPrecision(18, 4);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SpecCode, x.UnitCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSubmissionFormMessage>(e =>
        {
            e.Property(x => x.SubFormCode).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SubFormCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSubmissionFormZns>(e =>
        {
            e.Property(x => x.SubFormCode).HasMaxLength(60);
            e.Property(x => x.ParamSFCodeZNS).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SubFormCode, x.ParamSFCodeZNS });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstOa>(e =>
        {
            e.Property(x => x.OAID).HasMaxLength(80);
            e.Property(x => x.OAName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.OAID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstManageNotify>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.Property(x => x.UserName).HasMaxLength(200);
            e.HasIndex(x => new { x.OrgId, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCurrencyEx>(e =>
        {
            e.Property(x => x.CurrencyCode).HasMaxLength(20);
            e.Property(x => x.CurrencyName).HasMaxLength(150);
            e.Property(x => x.BaseCurrencyCode).HasMaxLength(20);
            e.Property(x => x.BuyRate).HasPrecision(18, 4);
            e.Property(x => x.SellRate).HasPrecision(18, 4);
            e.Property(x => x.InterEx).HasPrecision(18, 4);
            e.HasIndex(x => new { x.OrgId, x.CurrencyCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstFund>(e =>
        {
            e.Property(x => x.FundCode).HasMaxLength(60);
            e.Property(x => x.OrganCode).HasMaxLength(60);
            e.Property(x => x.FundName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.FundCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstGovIdType>(e =>
        {
            e.Property(x => x.GovIDType).HasMaxLength(50);
            e.Property(x => x.GovIDTypeName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.GovIDType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstBulletinType>(e =>
        {
            e.Property(x => x.BulletinType).HasMaxLength(50);
            e.Property(x => x.BulletinTypeName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.BulletinType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCateShareType>(e =>
        {
            e.Property(x => x.CateShareType).HasMaxLength(50);
            e.Property(x => x.CateShareTypeName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CateShareType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstAudioAnalysisTypeSearch>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.AudioAnalysisType).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.AudioAnalysisType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstParamPrivate>(e =>
        {
            e.Property(x => x.ParamCode).HasMaxLength(80);
            e.Property(x => x.NetworkID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.ParamCode, x.NetworkID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<WorkType>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<WorkUnit>(e =>
        {
            e.Ignore(x => x.Duration);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Work>(e =>
        {
            e.Ignore(x => x.StatusDesc);
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Ignore(x => x.WorkType);           // xem ghi chú "KHÔNG dựng khóa ngoại" ở dưới
            e.Ignore(x => x.WorkUnit);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<WorkFollow>(e =>
        {
            e.HasOne(x => x.Work).WithMany(x => x.Followers).HasForeignKey(x => x.WorkId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }

    public override int SaveChanges() { StampOrg(); return base.SaveChanges(); }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { StampOrg(); return base.SaveChangesAsync(ct); }

    private void StampOrg()
    {
        foreach (var entry in ChangeTracker.Entries<IOrgOwned>())
            if (entry.State == EntityState.Added && entry.Entity.OrgId == Guid.Empty)
                entry.Entity.OrgId = _orgId;
    }
}
