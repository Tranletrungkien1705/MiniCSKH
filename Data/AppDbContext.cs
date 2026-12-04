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
