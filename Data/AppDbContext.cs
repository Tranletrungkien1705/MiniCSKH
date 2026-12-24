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
    public DbSet<MergeAuditRecord> MergeAuditRecords => Set<MergeAuditRecord>();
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
    public DbSet<StoredMediaFile> StoredMediaFiles => Set<StoredMediaFile>();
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

    // ── cụm port 1:1 Wave 10 (56 bảng — 8 cụm) ───────────────────────────────────
    public DbSet<MstVatRate> MstVatRates => Set<MstVatRate>();
    public DbSet<MstPaymentTerm> MstPaymentTerms => Set<MstPaymentTerm>();
    public DbSet<InosMstBizField> InosMstBizFields => Set<InosMstBizField>();
    public DbSet<MstSysConfig> MstSysConfigs => Set<MstSysConfig>();

    public DbSet<MstCustomerDefaultTiket> MstCustomerDefaultTikets => Set<MstCustomerDefaultTiket>();
    public DbSet<MstCustomerUserManager> MstCustomerUserManagers => Set<MstCustomerUserManager>();
    public DbSet<UserOwnerCustomer> UserOwnerCustomers => Set<UserOwnerCustomer>();
    public DbSet<UserOwnerCustomerV20> UserOwnerCustomerV20s => Set<UserOwnerCustomerV20>();
    public DbSet<MstCustomerZaloUserFollower> MstCustomerZaloUserFollowers => Set<MstCustomerZaloUserFollower>();
    public DbSet<MstCustomerSourceImage> MstCustomerSourceImages => Set<MstCustomerSourceImage>();
    public DbSet<MstCustomerTypeImage> MstCustomerTypeImages => Set<MstCustomerTypeImage>();

    public DbSet<MstSvMstOa> MstSvMstOas => Set<MstSvMstOa>();
    public DbSet<ZaloAccount> ZaloAccounts => Set<ZaloAccount>();
    public DbSet<ZaloOaConfig> ZaloOaConfigs => Set<ZaloOaConfig>();
    public DbSet<ZaloTemplateDtlRec> ZaloTemplateDtls => Set<ZaloTemplateDtlRec>();
    public DbSet<MstImagePrivateConfig> MstImagePrivateConfigs => Set<MstImagePrivateConfig>();

    public DbSet<OrgCallConfig> OrgCallConfigs => Set<OrgCallConfig>();
    public DbSet<SvImpSvImprv> SvImpSvImprvs => Set<SvImpSvImprv>();
    public DbSet<SvImpSvImprvCallTalkTime> SvImpSvImprvCallTalkTimes => Set<SvImpSvImprvCallTalkTime>();
    public DbSet<SvImpSvImprvHonorific> SvImpSvImprvHonorifics => Set<SvImpSvImprvHonorific>();
    public DbSet<SvImpAudioAnalysisDtl> SvImpAudioAnalysisDtls => Set<SvImpAudioAnalysisDtl>();

    public DbSet<PrdProductId> PrdProductIds => Set<PrdProductId>();
    public DbSet<PrdBom> PrdBoms => Set<PrdBom>();
    public DbSet<ProductCustomField> ProductCustomFields => Set<ProductCustomField>();
    public DbSet<MstProductImage> MstProductImages => Set<MstProductImage>();
    public DbSet<SerRoProductPart> SerRoProductParts => Set<SerRoProductPart>();
    public DbSet<SerRoProductService> SerRoProductServices => Set<SerRoProductService>();

    public DbSet<RptCallHistory> RptCallHistories => Set<RptCallHistory>();
    public DbSet<RptCallHistoryAgentDtl> RptCallHistoryAgentDtls => Set<RptCallHistoryAgentDtl>();
    public DbSet<RptCallSummary> RptCallSummaries => Set<RptCallSummary>();
    public DbSet<RptCallAnalysisByContentHonorific> RptCallAnalysisByContentHonorifics => Set<RptCallAnalysisByContentHonorific>();
    public DbSet<RptCallAnalysisByTime> RptCallAnalysisByTimes => Set<RptCallAnalysisByTime>();
    public DbSet<RptCampaignAgent> RptCampaignAgents => Set<RptCampaignAgent>();
    public DbSet<RptCpnCampaignResultCall> RptCpnCampaignResultCalls => Set<RptCpnCampaignResultCall>();
    public DbSet<RptCpnCampaignStatisticCall> RptCpnCampaignStatisticCalls => Set<RptCpnCampaignStatisticCall>();

    public DbSet<RptEtTicketSynthesis> RptEtTicketSyntheses => Set<RptEtTicketSynthesis>();
    public DbSet<RptEtTicketVolatility> RptEtTicketVolatilities => Set<RptEtTicketVolatility>();
    public DbSet<RptEtTicketProcessingOverdue> RptEtTicketProcessingOverdues => Set<RptEtTicketProcessingOverdue>();
    public DbSet<RptEtTicketKpiAgent> RptEtTicketKpiAgents => Set<RptEtTicketKpiAgent>();
    public DbSet<RptEtTicketKpiSla> RptEtTicketKpiSlas => Set<RptEtTicketKpiSla>();
    public DbSet<RptEtTicketSlaByOrg> RptEtTicketSlaByOrgs => Set<RptEtTicketSlaByOrg>();
    public DbSet<RptEtTicketCustomType> RptEtTicketCustomTypes => Set<RptEtTicketCustomType>();
    public DbSet<RptEtByTicketTypeHo> RptEtByTicketTypeHos => Set<RptEtByTicketTypeHo>();
    public DbSet<RptTicketReceptionStatus> RptTicketReceptionStatuses => Set<RptTicketReceptionStatus>();
    public DbSet<RptCriteriaEticketOrgNotRelateTk> RptCriteriaEticketOrgNotRelateTks => Set<RptCriteriaEticketOrgNotRelateTk>();
    public DbSet<RptCriteriaEticketOrgViolated> RptCriteriaEticketOrgViolateds => Set<RptCriteriaEticketOrgViolated>();
    public DbSet<RptCriteriaCreditFundCall> RptCriteriaCreditFundCalls => Set<RptCriteriaCreditFundCall>();
    public DbSet<RptCriteriaCreditFundEticket> RptCriteriaCreditFundEtickets => Set<RptCriteriaCreditFundEticket>();

    public DbSet<MstSvOrgInNetwork> MstSvOrgInNetworks => Set<MstSvOrgInNetwork>();
    public DbSet<MstSvSysUser> MstSvSysUsers => Set<MstSvSysUser>();
    public DbSet<SeqCommon> SeqCommons => Set<SeqCommon>();
    public DbSet<RptSvSysGroup> RptSvSysGroups => Set<RptSvSysGroup>();
    public DbSet<RptSvSysObject> RptSvSysObjects => Set<RptSvSysObject>();
    public DbSet<MstCountry> MstCountries => Set<MstCountry>();
    public DbSet<OsInosOrder> OsInosOrders => Set<OsInosOrder>();
    public DbSet<OsInvoiceInvoiceTemp> OsInvoiceInvoiceTemps => Set<OsInvoiceInvoiceTemp>();

    // ── Wave 11 (8 cụm mở rộng 57 bảng) ───────────────────────────────────────────
    public DbSet<ConfigViewETColumn> ConfigViewETColumns => Set<ConfigViewETColumn>();
    public DbSet<ConfigEmailNotiCallNoRecord> ConfigEmailNotiCallNoRecords => Set<ConfigEmailNotiCallNoRecord>();
    public DbSet<EtTicketRated> EtTicketRateds => Set<EtTicketRated>();
    public DbSet<EtTicketRemindWork> EtTicketRemindWorks => Set<EtTicketRemindWork>();
    public DbSet<CpnSurveyTicketGen> CpnSurveyTicketGens => Set<CpnSurveyTicketGen>();

    public DbSet<MstBizType> MstBizTypes => Set<MstBizType>();
    public DbSet<MstBizColumn> MstBizColumns => Set<MstBizColumn>();
    public DbSet<MstChannelEmailConfig> MstChannelEmailConfigs => Set<MstChannelEmailConfig>();
    public DbSet<MstChannelSms> MstChannelSmses => Set<MstChannelSms>();
    public DbSet<MstSourceData> MstSourceDatas => Set<MstSourceData>();
    public DbSet<MstParamSubmissFormType> MstParamSubmissFormTypes => Set<MstParamSubmissFormType>();
    public DbSet<MstParamSubmissForm> MstParamSubmissForms => Set<MstParamSubmissForm>();

    public DbSet<MstCampaignColumnConfig> MstCampaignColumnConfigs => Set<MstCampaignColumnConfig>();
    public DbSet<MstTicketColumnConfig> MstTicketColumnConfigs => Set<MstTicketColumnConfig>();
    public DbSet<MstColumnConfigGroup> MstColumnConfigGroups => Set<MstColumnConfigGroup>();
    public DbSet<MstContactChannel> MstContactChannels => Set<MstContactChannel>();
    public DbSet<MstSatisfactionRating> MstSatisfactionRatings => Set<MstSatisfactionRating>();

    public DbSet<MstCustomerPhone> MstCustomerPhones => Set<MstCustomerPhone>();
    public DbSet<MstCustomerEmail> MstCustomerEmails => Set<MstCustomerEmail>();
    public DbSet<MstCustomerGovId> MstCustomerGovIds => Set<MstCustomerGovId>();
    public DbSet<MstCustomerGroupImage> MstCustomerGroupImages => Set<MstCustomerGroupImage>();
    public DbSet<MstCustomerNnt> MstCustomerNnts => Set<MstCustomerNnt>();
    public DbSet<CustomerDynamicField> CustomerDynamicFields => Set<CustomerDynamicField>();
    public DbSet<CustomerSales> CustomerSaleses => Set<CustomerSales>();
    public DbSet<MdMetaColumn> MdMetaColumns => Set<MdMetaColumn>();

    public DbSet<MstModel> MstModels => Set<MstModel>();
    public DbSet<MstProductType> MstProductTypes => Set<MstProductType>();
    public DbSet<MstUnit> MstUnits => Set<MstUnit>();
    public DbSet<MstSpec> MstSpecs => Set<MstSpec>();
    public DbSet<MstSpecPrice> MstSpecPrices => Set<MstSpecPrice>();
    public DbSet<PrdPrdIdCustomField> PrdPrdIdCustomFields => Set<PrdPrdIdCustomField>();

    public DbSet<SysSolution> SysSolutions => Set<SysSolution>();
    public DbSet<SysObjectInModules> SysObjectInModules => Set<SysObjectInModules>();
    public DbSet<SysUserLicense> SysUserLicenses => Set<SysUserLicense>();
    public DbSet<SysAbilityViewCall> SysAbilityViewCalls => Set<SysAbilityViewCall>();
    public DbSet<OsInosOrg> OsInosOrgs => Set<OsInosOrg>();
    public DbSet<OsInosUser> OsInosUsers => Set<OsInosUser>();
    public DbSet<OsInosUserLicense> OsInosUserLicenses => Set<OsInosUserLicense>();
    public DbSet<OsInosOrgSolution> OsInosOrgSolutions => Set<OsInosOrgSolution>();

    public DbSet<CcqAgent> CcqAgents => Set<CcqAgent>();
    public DbSet<CcqMember> CcqMembers => Set<CcqMember>();
    public DbSet<CcqNumber> CcqNumbers => Set<CcqNumber>();
    public DbSet<ZaloUser> ZaloUsers => Set<ZaloUser>();
    public DbSet<ZaloChatMessage> ZaloChatMessages => Set<ZaloChatMessage>();
    public DbSet<ZaloWhEvent> ZaloWhEvents => Set<ZaloWhEvent>();
    public DbSet<SerRo> SerRos => Set<SerRo>();
    public DbSet<SeqMsgId> SeqMsgIds => Set<SeqMsgId>();

    public DbSet<RptEtTicketDetail> RptEtTicketDetails => Set<RptEtTicketDetail>();
    public DbSet<RptEtTicketSendOrg> RptEtTicketSendOrgs => Set<RptEtTicketSendOrg>();
    public DbSet<RptEticketRiskCoordinateOrg> RptEticketRiskCoordinateOrgs => Set<RptEticketRiskCoordinateOrg>();
    public DbSet<RptCallWithoutRecordFile> RptCallWithoutRecordFiles => Set<RptCallWithoutRecordFile>();
    public DbSet<RptCpnCampaignResultCtmFeedback> RptCpnCampaignResultCtmFeedbacks => Set<RptCpnCampaignResultCtmFeedback>();
    public DbSet<RptCpnCampaignSummaryResult> RptCpnCampaignSummaryResults => Set<RptCpnCampaignSummaryResult>();
    public DbSet<RptCpnSurveyTicketResult> RptCpnSurveyTicketResults => Set<RptCpnSurveyTicketResult>();
    public DbSet<RptCriteriaEticket> RptCriteriaEtickets => Set<RptCriteriaEticket>();

    // ── Wave 12 (8 cụm chốt 100% 2023.8A.SkyCS — 43 bảng) ────────────────────────
    public DbSet<OsMstSvPrdCenterUser> OsMstSvPrdCenterUsers => Set<OsMstSvPrdCenterUser>();
    public DbSet<OsMstSvTvanUser> OsMstSvTvanUsers => Set<OsMstSvTvanUser>();
    public DbSet<OsPrdCenterMstBrand> OsPrdCenterMstBrands => Set<OsPrdCenterMstBrand>();

    public DbSet<MstSpecType1> MstSpecType1s => Set<MstSpecType1>();
    public DbSet<MstSpecType2> MstSpecType2s => Set<MstSpecType2>();
    public DbSet<MstSpecImage> MstSpecImages => Set<MstSpecImage>();
    public DbSet<MstSpecFile> MstSpecFiles => Set<MstSpecFile>();
    public DbSet<MstProductGroup> MstProductGroups => Set<MstProductGroup>();
    public DbSet<MstAttribute> MstAttributes => Set<MstAttribute>();
    public DbSet<PrdAttribute> PrdAttributes => Set<PrdAttribute>();

    public DbSet<MdMetaScreenTemplate> MdMetaScreenTemplates => Set<MdMetaScreenTemplate>();
    public DbSet<MdMetaColGroup> MdMetaColGroups => Set<MdMetaColGroup>();
    public DbSet<EtMetaColumn> EtMetaColumns => Set<EtMetaColumn>();
    public DbSet<CtmMapMetaColumnCtmColumn> CtmMapMetaColumnCtmColumns => Set<CtmMapMetaColumnCtmColumn>();
    public DbSet<ViewGroupView> ViewGroupViews => Set<ViewGroupView>();
    public DbSet<ViewColumnView> ViewColumnViews => Set<ViewColumnView>();
    public DbSet<ViewColumnInGroup> ViewColumnInGroups => Set<ViewColumnInGroup>();

    public DbSet<RptSvSysUser> RptSvSysUsers => Set<RptSvSysUser>();
    public DbSet<RptSvSysAccess> RptSvSysAccesses => Set<RptSvSysAccess>();
    public DbSet<SysUserCks> SysUserCkses => Set<SysUserCks>();
    public DbSet<MstAgent> MstAgents => Set<MstAgent>();
    public DbSet<MstCustomerNntType> MstCustomerNntTypes => Set<MstCustomerNntType>();

    public DbSet<OsInvoiceInvoiceTempDtl> OsInvoiceInvoiceTempDtls => Set<OsInvoiceInvoiceTempDtl>();
    public DbSet<InvoiceTempGroup> InvoiceTempGroups => Set<InvoiceTempGroup>();
    public DbSet<InvoiceCustomField> InvoiceCustomFields => Set<InvoiceCustomField>();
    public DbSet<InvoiceDtlCustomField> InvoiceDtlCustomFields => Set<InvoiceDtlCustomField>();
    public DbSet<MstTemplate> MstTemplates => Set<MstTemplate>();
    public DbSet<MstPaymentMethod> MstPaymentMethods => Set<MstPaymentMethod>();
    public DbSet<MstPmtMethodType> MstPmtMethodTypes => Set<MstPmtMethodType>();
    public DbSet<PmtPaymentOrder> PmtPaymentOrders => Set<PmtPaymentOrder>();

    public DbSet<RptCpnCampaignSummaryCampaignStatus> RptCpnCampaignSummaryCampaignStatuses => Set<RptCpnCampaignSummaryCampaignStatus>();
    public DbSet<RptCriteriaCreditFundTicket> RptCriteriaCreditFundTickets => Set<RptCriteriaCreditFundTicket>();
    public DbSet<RptCriteriaCreditFundUser> RptCriteriaCreditFundUsers => Set<RptCriteriaCreditFundUser>();
    public DbSet<RptMissedCall> RptMissedCalls => Set<RptMissedCall>();
    public DbSet<RptTicketTypeSynthesis> RptTicketTypeSyntheses => Set<RptTicketTypeSynthesis>();

    public DbSet<MstSlaWorkDay> MstSlaWorkDays => Set<MstSlaWorkDay>();
    public DbSet<MstSvImprvItemType> MstSvImprvItemTypes => Set<MstSvImprvItemType>();
    public DbSet<MstSvImprvItem> MstSvImprvItems => Set<MstSvImprvItem>();
    public DbSet<IGossOrgCall> IGossOrgCalls => Set<IGossOrgCall>();

    public DbSet<WhCallSupplierLog> WhCallSupplierLogs => Set<WhCallSupplierLog>();
    public DbSet<WhMailSupplierLog> WhMailSupplierLogs => Set<WhMailSupplierLog>();
    public DbSet<EltsKbPostIndex> EltsKbPostIndices => Set<EltsKbPostIndex>();
    public DbSet<OmniSendLog> OmniSendLogs => Set<OmniSendLog>();

    // Phase 1B Enterprise Workflows: State Machine, SLA Ledger/Holidays, Resolution Codes, Survey Tokens
    public DbSet<EtTicketSlaLedger> EtTicketSlaLedgers => Set<EtTicketSlaLedger>();
    public DbSet<EtTicketTransitionLog> EtTicketTransitionLogs => Set<EtTicketTransitionLog>();
    public DbSet<MstTicketResolutionCode> MstTicketResolutionCodes => Set<MstTicketResolutionCode>();
    public DbSet<MstSlaHoliday> MstSlaHolidays => Set<MstSlaHoliday>();
    public DbSet<CpnSurveyToken> CpnSurveyTokens => Set<CpnSurveyToken>();
    public DbSet<UserSavedView> UserSavedViews => Set<UserSavedView>();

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
            e.Ignore(x => x.IsPausedSla);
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
        b.Entity<MergeAuditRecord>(e =>
        {
            e.Property(x => x.WinnerCode).HasMaxLength(50);
            e.Property(x => x.LoserCode).HasMaxLength(50);
            e.Property(x => x.MergedBy).HasMaxLength(120);
            e.Property(x => x.Note).HasMaxLength(500);
            e.HasIndex(x => new { x.OrgId, x.WinnerCode });
            e.HasIndex(x => new { x.OrgId, x.MergedAtUtc });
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
        b.Entity<StoredMediaFile>(e =>
        {
            e.Property(x => x.FileKey).HasMaxLength(160);
            e.Property(x => x.FileName).HasMaxLength(260);
            e.Property(x => x.ContentType).HasMaxLength(120);
            e.Property(x => x.Md5Hash).HasMaxLength(64);
            e.Property(x => x.LegacyPath).HasMaxLength(500);
            e.HasIndex(x => new { x.OrgId, x.FileKey });
            e.HasIndex(x => new { x.OrgId, x.LegacyPath });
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
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.PlateNoSys).HasMaxLength(80);
            e.Property(x => x.PlateNo).HasMaxLength(50);
            e.Property(x => x.VIN).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.PlateNoSys });
            e.HasIndex(x => new { x.OrgId, x.PlateNo });
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys });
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
        CauHinhWave10(b);
    }

    private void CauHinhWave10(ModelBuilder b)
    {
        // Cụm 1: Thuế suất / ĐK thanh toán / Ngành nghề / Cấu hình gốc
        b.Entity<MstVatRate>(e =>
        {
            e.Property(x => x.VATRateCode).HasMaxLength(50);
            e.Property(x => x.VATRate).HasPrecision(18, 4);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.VATRateCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstPaymentTerm>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.PaymentTermCode).HasMaxLength(50);
            e.Property(x => x.PaymentTermName).HasMaxLength(200);
            e.Property(x => x.CreditLimit).HasPrecision(18, 2);
            e.Property(x => x.DepositPercent).HasPrecision(18, 4);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.PaymentTermCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InosMstBizField>(e =>
        {
            e.Property(x => x.BizFieldCode).HasMaxLength(50);
            e.Property(x => x.BizFieldName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.BizFieldCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSysConfig>(e =>
        {
            e.Property(x => x.NetworkID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.NetworkID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 2: Mở rộng Khách hàng
        b.Entity<MstCustomerDefaultTiket>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SrcOrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerUserManager>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.UserCodeMng).HasMaxLength(100);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.UserCodeMng });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<UserOwnerCustomer>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.CustomerCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<UserOwnerCustomerV20>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.CustomerCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerZaloUserFollower>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.ZaloUserFollowerId).HasMaxLength(80);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.ZaloUserFollowerId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerSourceImage>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerSourceCode).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.CustomerSourceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerTypeImage>(e =>
        {
            e.Property(x => x.CustomerType).HasMaxLength(50);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.CustomerType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 3: Zalo OA & NSGate
        b.Entity<MstSvMstOa>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.OAID).HasMaxLength(80);
            e.Property(x => x.OAName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.OAID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ZaloAccount>(e =>
        {
            e.Property(x => x.User_id).HasMaxLength(80);
            e.Property(x => x.Display_name).HasMaxLength(200);
            e.HasIndex(x => new { x.OrgId, x.User_id });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ZaloOaConfig>(e =>
        {
            e.Property(x => x.ZaloId).HasMaxLength(80);
            e.Property(x => x.Name).HasMaxLength(200);
            e.HasIndex(x => new { x.OrgId, x.ZaloId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ZaloTemplateDtlRec>(e =>
        {
            e.Property(x => x.TemplateId).HasMaxLength(80);
            e.Property(x => x.TemplateName).HasMaxLength(200);
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.TemplateId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstImagePrivateConfig>(e =>
        {
            e.Property(x => x.NetworkID).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.NetworkID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 4: SoundImprove / AudioAnalysis
        b.Entity<OrgCallConfig>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SvImpSvImprv>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SvImprvCodeSys).HasMaxLength(60);
            e.Property(x => x.SvImprvCode).HasMaxLength(60);
            e.Property(x => x.SvImprvName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SvImprvCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SvImpSvImprvCallTalkTime>(e =>
        {
            e.Property(x => x.SvImprvCodeSys).HasMaxLength(60);
            e.Property(x => x.SvImprvItCode).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SvImprvCodeSys, x.SvImprvItCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SvImpSvImprvHonorific>(e =>
        {
            e.Property(x => x.SvImprvCodeSys).HasMaxLength(60);
            e.Property(x => x.WordDesc).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.SvImprvCodeSys, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SvImpAudioAnalysisDtl>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.AudioAnalysisCodeSys).HasMaxLength(60);
            e.Property(x => x.CallId).HasMaxLength(80);
            e.Property(x => x.TalkTimeToMinutes).HasPrecision(18, 4);
            e.HasIndex(x => new { x.OrgId, x.AudioAnalysisCodeSys, x.CallId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 5: Product & ServiceOrder
        b.Entity<PrdProductId>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ProductID).HasMaxLength(80);
            e.Property(x => x.SpecCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ProductID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrdBom>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ProductCode).HasMaxLength(60);
            e.Property(x => x.ProductCodeParent).HasMaxLength(60);
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.Property(x => x.mp_UPBuy).HasPrecision(18, 2);
            e.Property(x => x.mp_UPSell).HasPrecision(18, 2);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ProductCodeParent, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ProductCustomField>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ProductCustomFieldCode).HasMaxLength(60);
            e.Property(x => x.ProductCustomFieldName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ProductCustomFieldCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstProductImage>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ProductCode).HasMaxLength(60);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SerRoProductPart>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.RONoSys).HasMaxLength(60);
            e.Property(x => x.ProductCodePart).HasMaxLength(60);
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.HasIndex(x => new { x.OrgId, x.RONoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SerRoProductService>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.RONoSys).HasMaxLength(60);
            e.Property(x => x.ProductCodeService).HasMaxLength(60);
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.HasIndex(x => new { x.OrgId, x.RONoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 6: Call & Campaign Reports
        b.Entity<RptCallHistory>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SrcId).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.SrcId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCallHistoryAgentDtl>(e =>
        {
            e.Property(x => x.CallId).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.CallId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCallSummary>(e =>
        {
            e.Property(x => x.PeriodLabel).HasMaxLength(60);
            e.Property(x => x.TalkTime_Average).HasPrecision(18, 4);
            e.Property(x => x.HoldTime_Average).HasPrecision(18, 4);
            e.Property(x => x.WaitTime_Average).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCallAnalysisByContentHonorific>(e =>
        {
            e.Property(x => x.RptCallAnalysisCodeSys).HasMaxLength(60);
            e.Property(x => x.CallId).HasMaxLength(80);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCallAnalysisByTime>(e =>
        {
            e.Property(x => x.RptCallAnalysisCodeSys).HasMaxLength(60);
            e.Property(x => x.FailPercent).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCampaignAgent>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CampaignCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCpnCampaignResultCall>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CampaignCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCpnCampaignStatisticCall>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CampaignCode).HasMaxLength(60);
            e.Property(x => x.CallTimeAverage).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 7: eTicket & SLA Reports
        b.Entity<RptEtTicketSynthesis>(e =>
        {
            e.Property(x => x.PeriodLabel).HasMaxLength(60);
            e.Property(x => x.AvgFirstResponse).HasPrecision(18, 4);
            e.Property(x => x.MinProcessTime).HasPrecision(18, 4);
            e.Property(x => x.MaxProcessTime).HasPrecision(18, 4);
            e.Property(x => x.AvgProcessTime).HasPrecision(18, 4);
            e.Property(x => x.SLAResponseRate).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketVolatility>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketProcessingOverdue>(e =>
        {
            e.Property(x => x.TicketType).HasMaxLength(60);
            e.Property(x => x.Percent).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketKpiAgent>(e =>
        {
            e.Property(x => x.AgentName).HasMaxLength(200);
            e.Property(x => x.TotalSuccess).HasPrecision(18, 4);
            e.Property(x => x.PercentRecptTicket).HasPrecision(18, 4);
            e.Property(x => x.PercentProcessedTicket).HasPrecision(18, 4);
            e.Property(x => x.PercentSuccess).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketKpiSla>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketSlaByOrg>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.RateETMeetSLA).HasPrecision(18, 4);
            e.Property(x => x.RateETReceptionVsPrev).HasPrecision(18, 4);
            e.Property(x => x.RateETProcessVsPrev).HasPrecision(18, 4);
            e.Property(x => x.RateETMeetSLAVsPrev).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketCustomType>(e =>
        {
            e.Property(x => x.TicketCustomType).HasMaxLength(60);
            e.Property(x => x.PercentTotal).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtByTicketTypeHo>(e =>
        {
            e.Property(x => x.TicketTypeHO).HasMaxLength(60);
            e.Property(x => x.PercentTKMeetSLA).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptTicketReceptionStatus>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCriteriaEticketOrgNotRelateTk>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCriteriaEticketOrgViolated>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCriteriaCreditFundCall>(e => e.HasQueryFilter(x => x.OrgId == _orgId));
        b.Entity<RptCriteriaCreditFundEticket>(e => e.HasQueryFilter(x => x.OrgId == _orgId));

        // Cụm 8: Network / MstSv User / Seq / RptSv / Country / Order / InvoiceTemp
        b.Entity<MstSvOrgInNetwork>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.NetworkID).HasMaxLength(50);
            e.Property(x => x.MST).HasMaxLength(50);
            e.HasIndex(x => new { x.OrgId, x.NetworkID, x.SrcOrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvSysUser>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.Property(x => x.UserName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SeqCommon>(e =>
        {
            e.Property(x => x.SequenceType).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SequenceType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysGroup>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(60);
            e.Property(x => x.GroupName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.GroupCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysObject>(e =>
        {
            e.Property(x => x.ObjectCode).HasMaxLength(100);
            e.Property(x => x.ObjectName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.HasIndex(x => new { x.OrgId, x.ObjectCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCountry>(e =>
        {
            e.Property(x => x.CountryCode).HasMaxLength(20);
            e.Property(x => x.CountryName).HasMaxLength(200);
            e.Property(x => x.FlagActive).HasMaxLength(5);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CountryCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsInosOrder>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TotalCost).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.PaymentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsInvoiceInvoiceTemp>(e =>
        {
            e.Property(x => x.InvoiceCode).HasMaxLength(60);
            e.Property(x => x.TotalValInvoice).HasPrecision(18, 2);
            e.Property(x => x.TotalValVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalValPmt).HasPrecision(18, 2);
            e.Property(x => x.CurrencyRate).HasPrecision(18, 4);
            e.Property(x => x.ValGoodsNotTaxable).HasPrecision(18, 2);
            e.Property(x => x.ValGoodsNotChargeTax).HasPrecision(18, 2);
            e.Property(x => x.ValGoodsVAT5).HasPrecision(18, 2);
            e.Property(x => x.ValVAT5).HasPrecision(18, 2);
            e.Property(x => x.ValGoodsVAT10).HasPrecision(18, 2);
            e.Property(x => x.ValVAT10).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 11 (8 cụm mở rộng 57 bảng) ───────────────────────────────────────
        // Cụm 1: EtTicketConfigRated
        b.Entity<ConfigViewETColumn>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ColCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ColCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ConfigEmailNotiCallNoRecord>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.SrcOrgID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketRated>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketRemindWork>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnSurveyTicketGen>(e =>
        {
            e.Property(x => x.CpnSvTicketCode).HasMaxLength(60);
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CpnSvTicketCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 2: OmniChannelBiz
        b.Entity<MstBizType>(e =>
        {
            e.Property(x => x.BizType).HasMaxLength(60);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.BizType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstBizColumn>(e =>
        {
            e.Property(x => x.BizType).HasMaxLength(60);
            e.Property(x => x.BizCol).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.BizType, x.BizCol });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstChannelEmailConfig>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.MailFrom).HasMaxLength(200);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstChannelSms>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ChannelSMSCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ChannelSMSCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSourceData>(e =>
        {
            e.Property(x => x.SourceDataType).HasMaxLength(60);
            e.Property(x => x.SourceDataCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SourceDataCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstParamSubmissFormType>(e =>
        {
            e.Property(x => x.ParamSFType).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ParamSFType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstParamSubmissForm>(e =>
        {
            e.Property(x => x.ParamSFCode).HasMaxLength(60);
            e.Property(x => x.ParamSFType).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ParamSFCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 3: ColumnConfigCatalog
        b.Entity<MstCampaignColumnConfig>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CampaignColCfgCodeSys).HasMaxLength(60);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CampaignColCfgCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketColumnConfig>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketColCfgCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketColCfgCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstColumnConfigGroup>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ColumnConfigGrpCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ColumnConfigGrpCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstContactChannel>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ContactChannel).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ContactChannel });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSatisfactionRating>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SatisfactionRatingCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SatisfactionRatingCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 4: CustomerContactExt
        b.Entity<MstCustomerPhone>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerEmail>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerGovId>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerGroupImage>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CustomerGrpCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerNnt>(e =>
        {
            e.Property(x => x.CustomerNNTCode).HasMaxLength(60);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.CustomerNNTCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CustomerDynamicField>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CustomerSales>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.Month).HasMaxLength(20);
            e.Property(x => x.CustomerCodeSys).HasMaxLength(60);
            e.Property(x => x.SalesLevel0).HasPrecision(18, 2);
            e.Property(x => x.ValAwardLevel0).HasPrecision(18, 2);
            e.Property(x => x.SalesLevel1).HasPrecision(18, 2);
            e.Property(x => x.ValAwardLevel1).HasPrecision(18, 2);
            e.Property(x => x.SalesLevel2).HasPrecision(18, 2);
            e.Property(x => x.ValAwardLevel2).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MdMetaColumn>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ColCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ColCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 5: ProductCatalogExt
        b.Entity<MstModel>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ModelCode).HasMaxLength(60);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.ModelCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstProductType>(e =>
        {
            e.Property(x => x.ProductType).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ProductType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstUnit>(e =>
        {
            e.Property(x => x.UnitCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.UnitCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpec>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SpecCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SpecCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpecPrice>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SpecCode).HasMaxLength(60);
            e.Property(x => x.UnitCode).HasMaxLength(60);
            e.Property(x => x.BuyPrice).HasPrecision(18, 2);
            e.Property(x => x.SellPrice).HasPrecision(18, 2);
            e.Property(x => x.DiscountVND).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.SpecCode, x.UnitCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrdPrdIdCustomField>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.PrdCustomFieldCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.PrdCustomFieldCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 6: SysSolutionInosOs
        b.Entity<SysSolution>(e =>
        {
            e.Property(x => x.SolutionCode).HasMaxLength(60);
            e.Ignore(x => x.ActiveText);
            e.HasIndex(x => new { x.OrgId, x.SolutionCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysObjectInModules>(e =>
        {
            e.Property(x => x.ModuleCode).HasMaxLength(60);
            e.Property(x => x.ObjectCode).HasMaxLength(100);
            e.HasIndex(x => new { x.OrgId, x.ModuleCode, x.ObjectCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUserLicense>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.UserCode).HasMaxLength(100);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysAbilityViewCall>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.GroupCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsInosOrg>(e =>
        {
            e.Property(x => x.SrcInosOrgId).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SrcInosOrgId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsInosUser>(e =>
        {
            e.Property(x => x.SrcUserId).HasMaxLength(60);
            e.Property(x => x.Email).HasMaxLength(150);
            e.HasIndex(x => new { x.OrgId, x.Email });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsInosUserLicense>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsInosOrgSolution>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SolutionCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 7: CcqAgentZaloWebhook
        b.Entity<CcqAgent>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.HasIndex(x => new { x.OrgId, x.SrcAgentId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CcqMember>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.HasIndex(x => new { x.OrgId, x.QueueId, x.AgentId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CcqNumber>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID");
            e.Property(x => x.NumberId).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.NumberId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ZaloUser>(e => e.HasQueryFilter(x => x.OrgId == _orgId));
        b.Entity<ZaloChatMessage>(e =>
        {
            e.Property(x => x.message_id).HasMaxLength(100);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ZaloWhEvent>(e =>
        {
            e.Property(x => x.event_name).HasMaxLength(80);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SerRo>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.RONoSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.RONoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SeqMsgId>(e =>
        {
            e.Property(x => x.MsgPrefix).HasMaxLength(30);
            e.HasIndex(x => new { x.OrgId, x.MsgPrefix });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 8: ExtendedAnalyticsRpt
        b.Entity<RptEtTicketDetail>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEtTicketSendOrg>(e =>
        {
            e.Property(x => x.PercentChange).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptEticketRiskCoordinateOrg>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCallWithoutRecordFile>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CallId).HasMaxLength(80);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCpnCampaignResultCtmFeedback>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CampaignCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCpnCampaignSummaryResult>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ValCusFeedback).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCpnSurveyTicketResult>(e =>
        {
            e.Property(x => x.CpnSvTicketCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCriteriaEticket>(e =>
        {
            e.Property(x => x.RateCurrent).HasPrecision(18, 4);
            e.Property(x => x.RateVsPrevPeriod).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Wave 12 (8 cụm chốt 100% 2023.8A.SkyCS — 43 bảng) ────────────────────
        // Cụm 1: OsMstSvUserBrand
        b.Entity<OsMstSvPrdCenterUser>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsMstSvTvanUser>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OsPrdCenterMstBrand>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.BrandCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.BrandCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 2: PrdSpecMediaCatalog
        b.Entity<MstSpecType1>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SpecType1).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SpecType1 });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpecType2>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.SpecType2).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SpecType2 });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpecImage>(e =>
        {
            e.Property(x => x.SpecCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SpecCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSpecFile>(e =>
        {
            e.Property(x => x.SpecCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SpecCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstProductGroup>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ProductGrpCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ProductGrpCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstAttribute>(e =>
        {
            e.Property(x => x.AttributeCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.AttributeCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrdAttribute>(e =>
        {
            e.Property(x => x.ProductCode).HasMaxLength(60);
            e.Property(x => x.AttributeCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ProductCode, x.AttributeCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 3: MdScreenMetaExt
        b.Entity<MdMetaScreenTemplate>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ScrTplCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ScrTplCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MdMetaColGroup>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ColGrpCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ColGrpCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtMetaColumn>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TicketColCfgCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketColCfgCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CtmMapMetaColumnCtmColumn>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.ColCodeSys).HasMaxLength(60);
            e.Property(x => x.CtmCol).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ColCodeSys, x.CtmCol });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ViewGroupView>(e =>
        {
            e.Property(x => x.GroupViewCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.GroupViewCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ViewColumnView>(e =>
        {
            e.Property(x => x.ColumnViewCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ColumnViewCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ViewColumnInGroup>(e =>
        {
            e.Property(x => x.GroupViewCode).HasMaxLength(60);
            e.Property(x => x.ColumnViewCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.GroupViewCode, x.ColumnViewCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 4: RptSvUserCksAgent
        b.Entity<RptSvSysUser>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.UserCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysAccess>(e =>
        {
            e.Property(x => x.GroupCode).HasMaxLength(60);
            e.Property(x => x.ObjectCode).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.ObjectCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUserCks>(e =>
        {
            e.Property(x => x.UserCode).HasMaxLength(80);
            e.Property(x => x.CANumber).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.CANumber });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstAgent>(e =>
        {
            e.Property(x => x.AgentCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.AgentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerNntType>(e =>
        {
            e.Property(x => x.CustomerNNTType).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.CustomerNNTType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 5: InvoiceTempPaymentExt
        b.Entity<OsInvoiceInvoiceTempDtl>(e =>
        {
            e.Property(x => x.InvoiceCode).HasMaxLength(60);
            e.Property(x => x.VATRate).HasPrecision(18, 4);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.Property(x => x.ValInvoice).HasPrecision(18, 2);
            e.Property(x => x.ValTax).HasPrecision(18, 2);
            e.Property(x => x.DiscountRate).HasPrecision(18, 4);
            e.Property(x => x.ValDiscount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceTempGroup>(e =>
        {
            e.Property(x => x.InvoiceTGroupCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.InvoiceTGroupCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceCustomField>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.InvoiceCustomFieldCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceDtlCustomField>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.InvoiceDtlCustomFieldCode).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTemplate>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.TplCodeSys).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TplCodeSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstPaymentMethod>(e =>
        {
            e.Property(x => x.PaymentMethodCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.PaymentMethodCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstPmtMethodType>(e =>
        {
            e.Property(x => x.PmtMethodType).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.PmtMethodType });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PmtPaymentOrder>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.PmtOrdNoSys).HasMaxLength(60);
            e.Property(x => x.PmtVal).HasPrecision(18, 2);
            e.Property(x => x.ExchangeRate).HasPrecision(18, 4);
            e.HasIndex(x => new { x.OrgId, x.PmtOrdNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 6: CampaignCreditRptExt
        b.Entity<RptCpnCampaignSummaryCampaignStatus>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CampaignCode).HasMaxLength(60);
            e.Property(x => x.ValRateCCStatus).HasPrecision(18, 4);
            e.HasIndex(x => new { x.OrgId, x.CampaignCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptCriteriaCreditFundTicket>(e => e.HasQueryFilter(x => x.OrgId == _orgId));
        b.Entity<RptCriteriaCreditFundUser>(e => e.HasQueryFilter(x => x.OrgId == _orgId));
        b.Entity<RptMissedCall>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.CallId).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.CallId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptTicketTypeSynthesis>(e =>
        {
            e.Property(x => x.TicketType).HasMaxLength(60);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Cụm 7: SoundImprvCatalogCall
        b.Entity<MstSlaWorkDay>(e => e.HasQueryFilter(x => x.OrgId == _orgId));
        b.Entity<MstSvImprvItemType>(e =>
        {
            e.Property(x => x.SvImprvItemTypeCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.SvImprvItemTypeCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvImprvItem>(e =>
        {
            e.Property(x => x.SvImprvItemCode).HasMaxLength(60);
            e.Property(x => x.Score).HasPrecision(18, 2);
            e.HasIndex(x => new { x.OrgId, x.SvImprvItemCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<IGossOrgCall>(e => e.HasQueryFilter(x => x.OrgId == _orgId));

        // Cụm 8: WebhookOmniSendExt
        b.Entity<WhCallSupplierLog>(e =>
        {
            e.Property(x => x.CallId).HasMaxLength(80);
            e.HasIndex(x => new { x.OrgId, x.CallId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<WhMailSupplierLog>(e =>
        {
            e.Property(x => x.MessageId).HasMaxLength(120);
            e.HasIndex(x => new { x.OrgId, x.MessageId });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EltsKbPostIndex>(e =>
        {
            e.Property(x => x.SrcOrgID).HasColumnName("SrcOrgID").HasMaxLength(50);
            e.Property(x => x.PostCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.PostCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OmniSendLog>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // Phase 1B Enterprise Workflows
        b.Entity<EtTicketSlaLedger>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.Property(x => x.EventType).HasMaxLength(30);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EtTicketTransitionLog>(e =>
        {
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTicketResolutionCode>(e =>
        {
            e.Property(x => x.ResolutionCode).HasMaxLength(60);
            e.HasIndex(x => new { x.OrgId, x.ResolutionCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSlaHoliday>(e =>
        {
            e.Property(x => x.HolidayDate).HasMaxLength(20);
            e.HasIndex(x => new { x.OrgId, x.HolidayDate });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CpnSurveyToken>(e =>
        {
            e.Property(x => x.Token).HasMaxLength(64);
            e.Property(x => x.TicketID).HasMaxLength(60);
            e.HasIndex(x => x.Token);
            e.HasIndex(x => new { x.OrgId, x.TicketID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<UserSavedView>(e =>
        {
            e.ToTable("VinaSavedViews");
            e.Property(x => x.ViewKey).HasMaxLength(80);
            e.Property(x => x.OwnerKey).HasMaxLength(120);
            e.Property(x => x.AppCode).HasMaxLength(64);
            e.Property(x => x.ScreenKey).HasMaxLength(120);
            e.Property(x => x.Name).HasMaxLength(120);
            e.HasIndex(x => new { x.OrgId, x.AppCode, x.ScreenKey, x.OwnerKey });
            e.HasIndex(x => new { x.OrgId, x.ViewKey });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }

    public override int SaveChanges() { StampOrg(); return base.SaveChanges(); }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { StampOrg(); return base.SaveChangesAsync(ct); }

    private void StampOrg()
    {
        foreach (var e in ChangeTracker.Entries<IOrgOwned>())
            if (e.State == EntityState.Added) e.Entity.OrgId = _orgId;   // không nhận mã tổ chức từ thân yêu cầu
            else if (e.State == EntityState.Modified && e.Property(x => x.OrgId).IsModified) e.Entity.OrgId = e.Property(x => x.OrgId).OriginalValue;
    }
}
