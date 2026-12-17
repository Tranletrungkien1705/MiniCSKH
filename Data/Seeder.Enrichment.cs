using System.Data;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Data;

public static partial class Seeder
{
    /// <summary>
    /// Bổ sung cột mở rộng trên Neon PostgreSQL qua ADO.NET DbCommand (tuyệt đối không dùng ExecuteSqlRawAsync).
    /// </summary>
    private static async Task MigratePostgresEnrichedColumnsAsync(AppDbContext db)
    {
        if (!db.Database.IsNpgsql()) return;
        var alterSqls = new[]
        {
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"CustomerCodeSys\" text",
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"TicketID\" text",
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"CampaignCode\" text",
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"CallDirection\" text",
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"AgentCode\" text",
            "ALTER TABLE minicskh.\"CallCallBizRefs\" ADD COLUMN IF NOT EXISTS \"Remark\" text",
            "ALTER TABLE minicskh.\"ConfigEmailNotiCallNoRecords\" ADD COLUMN IF NOT EXISTS \"CcEmailList\" text",
            "ALTER TABLE minicskh.\"ConfigEmailNotiCallNoRecords\" ADD COLUMN IF NOT EXISTS \"ThresholdSeconds\" integer NOT NULL DEFAULT 15",
            "ALTER TABLE minicskh.\"ConfigEmailNotiCallNoRecords\" ADD COLUMN IF NOT EXISTS \"AlertIntervalMinutes\" integer NOT NULL DEFAULT 60",
            "ALTER TABLE minicskh.\"ConfigEmailNotiCallNoRecords\" ADD COLUMN IF NOT EXISTS \"QueueFilter\" text",
            "ALTER TABLE minicskh.\"ConfigEmailNotiCallNoRecords\" ADD COLUMN IF NOT EXISTS \"NotifyChannel\" text",
            "ALTER TABLE minicskh.\"ConfigSurveyFormEts\" ADD COLUMN IF NOT EXISTS \"FrmSurveyDesc\" text",
            "ALTER TABLE minicskh.\"ConfigSurveyFormEts\" ADD COLUMN IF NOT EXISTS \"TriggerStatus\" text",
            "ALTER TABLE minicskh.\"ConfigSurveyFormEts\" ADD COLUMN IF NOT EXISTS \"SendChannel\" text",
            "ALTER TABLE minicskh.\"ConfigSurveyFormEts\" ADD COLUMN IF NOT EXISTS \"DelayMinutes\" integer NOT NULL DEFAULT 5",
            "ALTER TABLE minicskh.\"ConfigSurveyFormEts\" ADD COLUMN IF NOT EXISTS \"ExpireHours\" integer NOT NULL DEFAULT 72",
            "ALTER TABLE minicskh.\"ConfigSurveyFormEts\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"CpnCampaignAgents\" ADD COLUMN IF NOT EXISTS \"ExtensionNo\" text",
            "ALTER TABLE minicskh.\"CpnCampaignAgents\" ADD COLUMN IF NOT EXISTS \"QueueCode\" text",
            "ALTER TABLE minicskh.\"CpnCampaignAgents\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"CpnCampaignAgents\" ADD COLUMN IF NOT EXISTS \"AssignedQuota\" integer NOT NULL DEFAULT 50",
            "ALTER TABLE minicskh.\"CpnCampaignAgents\" ADD COLUMN IF NOT EXISTS \"CompletedCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"CpnCampaignAgents\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"CtmMapMetaColumnCtmColumns\" ADD COLUMN IF NOT EXISTS \"ColCaption\" text",
            "ALTER TABLE minicskh.\"CtmMapMetaColumnCtmColumns\" ADD COLUMN IF NOT EXISTS \"ColDataType\" text",
            "ALTER TABLE minicskh.\"CtmMapMetaColumnCtmColumns\" ADD COLUMN IF NOT EXISTS \"OrderIdx\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"CtmMapMetaColumnCtmColumns\" ADD COLUMN IF NOT EXISTS \"IsRequired\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"CtmMapMetaColumnCtmColumns\" ADD COLUMN IF NOT EXISTS \"Remark\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"DefaultTicketType\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"DefaultPriority\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"AgentCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"ChannelCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstCustomerDefaultTikets\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"CustomerDynamicFields\" ADD COLUMN IF NOT EXISTS \"FieldCode\" text",
            "ALTER TABLE minicskh.\"CustomerDynamicFields\" ADD COLUMN IF NOT EXISTS \"FieldCaption\" text",
            "ALTER TABLE minicskh.\"CustomerDynamicFields\" ADD COLUMN IF NOT EXISTS \"FieldDataType\" text",
            "ALTER TABLE minicskh.\"CustomerDynamicFields\" ADD COLUMN IF NOT EXISTS \"FieldGroup\" text",
            "ALTER TABLE minicskh.\"CustomerDynamicFields\" ADD COLUMN IF NOT EXISTS \"IsRequired\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"CustomerDynamicFields\" ADD COLUMN IF NOT EXISTS \"OrderIdx\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"MstCustomerInAreas\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"MstCustomerInAreas\" ADD COLUMN IF NOT EXISTS \"AreaName\" text",
            "ALTER TABLE minicskh.\"MstCustomerInAreas\" ADD COLUMN IF NOT EXISTS \"ProvinceCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerInAreas\" ADD COLUMN IF NOT EXISTS \"AssignedBranchCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerInAreas\" ADD COLUMN IF NOT EXISTS \"ServiceTier\" text",
            "ALTER TABLE minicskh.\"MstCustomerInAreas\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"CustomerInCustomerV20s\" ADD COLUMN IF NOT EXISTS \"PersonName\" text",
            "ALTER TABLE minicskh.\"CustomerInCustomerV20s\" ADD COLUMN IF NOT EXISTS \"OrgName\" text",
            "ALTER TABLE minicskh.\"CustomerInCustomerV20s\" ADD COLUMN IF NOT EXISTS \"RelationRole\" text",
            "ALTER TABLE minicskh.\"CustomerInCustomerV20s\" ADD COLUMN IF NOT EXISTS \"PhoneNo\" text",
            "ALTER TABLE minicskh.\"CustomerInCustomerV20s\" ADD COLUMN IF NOT EXISTS \"Email\" text",
            "ALTER TABLE minicskh.\"CustomerInCustomerV20s\" ADD COLUMN IF NOT EXISTS \"IsPrimaryContact\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstCustomerUserManagers\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"MstCustomerUserManagers\" ADD COLUMN IF NOT EXISTS \"UserNameMng\" text",
            "ALTER TABLE minicskh.\"MstCustomerUserManagers\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerUserManagers\" ADD COLUMN IF NOT EXISTS \"AssignmentRole\" text",
            "ALTER TABLE minicskh.\"MstCustomerUserManagers\" ADD COLUMN IF NOT EXISTS \"Remark\" text",
            "ALTER TABLE minicskh.\"EtMetaColumnDataTypes\" ADD COLUMN IF NOT EXISTS \"DisplayFormat\" text",
            "ALTER TABLE minicskh.\"EtMetaColumnDataTypes\" ADD COLUMN IF NOT EXISTS \"MaxLength\" integer NOT NULL DEFAULT 255",
            "ALTER TABLE minicskh.\"EtMetaColumnDataTypes\" ADD COLUMN IF NOT EXISTS \"SupportsFilter\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"EtMetaColumnDataTypes\" ADD COLUMN IF NOT EXISTS \"SampleValue\" text",
            "ALTER TABLE minicskh.\"EtDynamicColumns\" ADD COLUMN IF NOT EXISTS \"ColCode\" text",
            "ALTER TABLE minicskh.\"EtDynamicColumns\" ADD COLUMN IF NOT EXISTS \"ColCaption\" text",
            "ALTER TABLE minicskh.\"EtDynamicColumns\" ADD COLUMN IF NOT EXISTS \"ColDataType\" text",
            "ALTER TABLE minicskh.\"EtDynamicColumns\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"EtDynamicColumns\" ADD COLUMN IF NOT EXISTS \"TicketStatus\" text",
            "ALTER TABLE minicskh.\"EtMetaColumnOperatorTypes\" ADD COLUMN IF NOT EXISTS \"Symbol\" text",
            "ALTER TABLE minicskh.\"EtMetaColumnOperatorTypes\" ADD COLUMN IF NOT EXISTS \"AppliesToTypes\" text",
            "ALTER TABLE minicskh.\"EtMetaColumnOperatorTypes\" ADD COLUMN IF NOT EXISTS \"RequiresSecondValue\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"EtMetaColumnOperatorTypes\" ADD COLUMN IF NOT EXISTS \"ExampleExpr\" text",
            "ALTER TABLE minicskh.\"EtOptionValues\" ADD COLUMN IF NOT EXISTS \"ColCode\" text",
            "ALTER TABLE minicskh.\"EtOptionValues\" ADD COLUMN IF NOT EXISTS \"ColorHex\" text",
            "ALTER TABLE minicskh.\"EtOptionValues\" ADD COLUMN IF NOT EXISTS \"IsDefault\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"EtOptionValues\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"EtOptionValues\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"EtOptionValues\" ADD COLUMN IF NOT EXISTS \"LogLUBy\" text",
            "ALTER TABLE minicskh.\"EtTicketOrgs\" ADD COLUMN IF NOT EXISTS \"TicketName\" text",
            "ALTER TABLE minicskh.\"EtTicketOrgs\" ADD COLUMN IF NOT EXISTS \"OrgRole\" text",
            "ALTER TABLE minicskh.\"EtTicketOrgs\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"EtTicketOrgs\" ADD COLUMN IF NOT EXISTS \"HandlerAgentCode\" text",
            "ALTER TABLE minicskh.\"EtTicketOrgs\" ADD COLUMN IF NOT EXISTS \"CoordStatus\" text",
            "ALTER TABLE minicskh.\"EtTicketOrgs\" ADD COLUMN IF NOT EXISTS \"Remark\" text",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"SipDomain\" text",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"TrunkCode\" text",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"HotlineNumber\" text",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"MaxConcurrentCalls\" integer NOT NULL DEFAULT 30",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"RecordingRetentionDays\" integer NOT NULL DEFAULT 180",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"RegionCode\" text",
            "ALTER TABLE minicskh.\"IGossOrgCalls\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"StorageProvider\" text",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"PrivateBucketName\" text",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"MaxFileSizeMb\" integer NOT NULL DEFAULT 10",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"AllowedExtensions\" text",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"WatermarkEnabled\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"RetentionDays\" integer NOT NULL DEFAULT 365",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstImagePrivateConfigs\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"InosMstBizFields\" ADD COLUMN IF NOT EXISTS \"IndustryGroup\" text",
            "ALTER TABLE minicskh.\"InosMstBizFields\" ADD COLUMN IF NOT EXISTS \"DefaultSlaTier\" text",
            "ALTER TABLE minicskh.\"InosMstBizFields\" ADD COLUMN IF NOT EXISTS \"PriorityWeight\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"InosMstBizFields\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstSvInosPackages\" ADD COLUMN IF NOT EXISTS \"PackageName\" text",
            "ALTER TABLE minicskh.\"MstSvInosPackages\" ADD COLUMN IF NOT EXISTS \"MaxAgents\" integer NOT NULL DEFAULT 20",
            "ALTER TABLE minicskh.\"MstSvInosPackages\" ADD COLUMN IF NOT EXISTS \"MonthlyFeeVnd\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstSvInosPackages\" ADD COLUMN IF NOT EXISTS \"EffectiveDate\" text",
            "ALTER TABLE minicskh.\"MstSvInosPackages\" ADD COLUMN IF NOT EXISTS \"ExpiredDate\" text",
            "ALTER TABLE minicskh.\"KbPostCategories\" ADD COLUMN IF NOT EXISTS \"PostTitle\" text",
            "ALTER TABLE minicskh.\"KbPostCategories\" ADD COLUMN IF NOT EXISTS \"OrderIdx\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"KbPostCategories\" ADD COLUMN IF NOT EXISTS \"IsPrimary\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"KbPostCategories\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"KbPostShareTypes\" ADD COLUMN IF NOT EXISTS \"PostTitle\" text",
            "ALTER TABLE minicskh.\"KbPostShareTypes\" ADD COLUMN IF NOT EXISTS \"VisibilityScope\" text",
            "ALTER TABLE minicskh.\"KbPostShareTypes\" ADD COLUMN IF NOT EXISTS \"TargetDepartments\" text",
            "ALTER TABLE minicskh.\"KbPostShareTypes\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstManageNotifies\" ADD COLUMN IF NOT EXISTS \"UserEmail\" text",
            "ALTER TABLE minicskh.\"MstManageNotifies\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"MstManageNotifies\" ADD COLUMN IF NOT EXISTS \"NotifyChannels\" text",
            "ALTER TABLE minicskh.\"MstManageNotifies\" ADD COLUMN IF NOT EXISTS \"ReceiveSlaBreach\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstManageNotifies\" ADD COLUMN IF NOT EXISTS \"ReceiveMissedCall\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstManageNotifies\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstAttributes\" ADD COLUMN IF NOT EXISTS \"DataType\" text",
            "ALTER TABLE minicskh.\"MstAttributes\" ADD COLUMN IF NOT EXISTS \"UnitOfMeasure\" text",
            "ALTER TABLE minicskh.\"MstAttributes\" ADD COLUMN IF NOT EXISTS \"IsVariantAxis\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstAttributes\" ADD COLUMN IF NOT EXISTS \"IsWarrantyRelevant\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstAttributes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstAttributes\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"MstBizTypes\" ADD COLUMN IF NOT EXISTS \"ModuleScope\" text",
            "ALTER TABLE minicskh.\"MstBizTypes\" ADD COLUMN IF NOT EXISTS \"DefaultWorkflowCode\" text",
            "ALTER TABLE minicskh.\"MstBizTypes\" ADD COLUMN IF NOT EXISTS \"SlaEnabled\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstBizTypes\" ADD COLUMN IF NOT EXISTS \"SortOrder\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"MstBizTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstBulletinTypes\" ADD COLUMN IF NOT EXISTS \"PriorityLevel\" text",
            "ALTER TABLE minicskh.\"MstBulletinTypes\" ADD COLUMN IF NOT EXISTS \"TargetAudience\" text",
            "ALTER TABLE minicskh.\"MstBulletinTypes\" ADD COLUMN IF NOT EXISTS \"RequireAck\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstBulletinTypes\" ADD COLUMN IF NOT EXISTS \"RetentionDays\" integer NOT NULL DEFAULT 90",
            "ALTER TABLE minicskh.\"MstBulletinTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstChannelTypes\" ADD COLUMN IF NOT EXISTS \"CategoryGroup\" text",
            "ALTER TABLE minicskh.\"MstChannelTypes\" ADD COLUMN IF NOT EXISTS \"SlaFirstResponseMin\" integer NOT NULL DEFAULT 15",
            "ALTER TABLE minicskh.\"MstChannelTypes\" ADD COLUMN IF NOT EXISTS \"SupportsAttachment\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstChannelTypes\" ADD COLUMN IF NOT EXISTS \"WebhookEndpoint\" text",
            "ALTER TABLE minicskh.\"MstChannelTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstCountries\" ADD COLUMN IF NOT EXISTS \"IsoAlpha3\" text",
            "ALTER TABLE minicskh.\"MstCountries\" ADD COLUMN IF NOT EXISTS \"DialCode\" text",
            "ALTER TABLE minicskh.\"MstCountries\" ADD COLUMN IF NOT EXISTS \"CurrencyCode\" text",
            "ALTER TABLE minicskh.\"MstCountries\" ADD COLUMN IF NOT EXISTS \"TimeZoneOffset\" text",
            "ALTER TABLE minicskh.\"MstCountries\" ADD COLUMN IF NOT EXISTS \"LanguageCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerNntTypes\" ADD COLUMN IF NOT EXISTS \"TaxGroupCode\" text",
            "ALTER TABLE minicskh.\"MstCustomerNntTypes\" ADD COLUMN IF NOT EXISTS \"InvoiceRequired\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstCustomerNntTypes\" ADD COLUMN IF NOT EXISTS \"DefaultPaymentTermDays\" integer NOT NULL DEFAULT 15",
            "ALTER TABLE minicskh.\"MstCustomerNntTypes\" ADD COLUMN IF NOT EXISTS \"CreditLimitVnd\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstDistricts\" ADD COLUMN IF NOT EXISTS \"ProvinceName\" text",
            "ALTER TABLE minicskh.\"MstDistricts\" ADD COLUMN IF NOT EXISTS \"PostalCode\" text",
            "ALTER TABLE minicskh.\"MstDistricts\" ADD COLUMN IF NOT EXISTS \"RegionCode\" text",
            "ALTER TABLE minicskh.\"MstDistricts\" ADD COLUMN IF NOT EXISTS \"SlaZoneTier\" text",
            "ALTER TABLE minicskh.\"MstDistricts\" ADD COLUMN IF NOT EXISTS \"ServiceHubCode\" text",
            "ALTER TABLE minicskh.\"MstFunds\" ADD COLUMN IF NOT EXISTS \"OrganName\" text",
            "ALTER TABLE minicskh.\"MstFunds\" ADD COLUMN IF NOT EXISTS \"CurrencyCode\" text",
            "ALTER TABLE minicskh.\"MstFunds\" ADD COLUMN IF NOT EXISTS \"BankName\" text",
            "ALTER TABLE minicskh.\"MstFunds\" ADD COLUMN IF NOT EXISTS \"BankAccountNo\" text",
            "ALTER TABLE minicskh.\"MstFunds\" ADD COLUMN IF NOT EXISTS \"DailyQuotaVnd\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstGovIdTypes\" ADD COLUMN IF NOT EXISTS \"CountryCode\" text",
            "ALTER TABLE minicskh.\"MstGovIdTypes\" ADD COLUMN IF NOT EXISTS \"MinLength\" integer NOT NULL DEFAULT 9",
            "ALTER TABLE minicskh.\"MstGovIdTypes\" ADD COLUMN IF NOT EXISTS \"MaxLength\" integer NOT NULL DEFAULT 15",
            "ALTER TABLE minicskh.\"MstGovIdTypes\" ADD COLUMN IF NOT EXISTS \"RegexPattern\" text",
            "ALTER TABLE minicskh.\"MstNntTypes\" ADD COLUMN IF NOT EXISTS \"TaxScaleTier\" text",
            "ALTER TABLE minicskh.\"MstNntTypes\" ADD COLUMN IF NOT EXISTS \"RequireTaxCode\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstNntTypes\" ADD COLUMN IF NOT EXISTS \"SupportMultiBranch\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstNntTypes\" ADD COLUMN IF NOT EXISTS \"DefaultSlaLevel\" text",
            "ALTER TABLE minicskh.\"MstNntTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstOas\" ADD COLUMN IF NOT EXISTS \"OaType\" text",
            "ALTER TABLE minicskh.\"MstOas\" ADD COLUMN IF NOT EXISTS \"AppId\" text",
            "ALTER TABLE minicskh.\"MstOas\" ADD COLUMN IF NOT EXISTS \"FollowerCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstOas\" ADD COLUMN IF NOT EXISTS \"ZnsTemplateCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstOas\" ADD COLUMN IF NOT EXISTS \"WebhookStatus\" text",
            "ALTER TABLE minicskh.\"MstParamPrivates\" ADD COLUMN IF NOT EXISTS \"ParamGroup\" text",
            "ALTER TABLE minicskh.\"MstParamPrivates\" ADD COLUMN IF NOT EXISTS \"DataType\" text",
            "ALTER TABLE minicskh.\"MstParamPrivates\" ADD COLUMN IF NOT EXISTS \"DefaultValue\" text",
            "ALTER TABLE minicskh.\"MstParamPrivates\" ADD COLUMN IF NOT EXISTS \"IsSecret\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstParamPrivates\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstParamPrivates\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstParamSubmissFormTypes\" ADD COLUMN IF NOT EXISTS \"ChannelScope\" text",
            "ALTER TABLE minicskh.\"MstParamSubmissFormTypes\" ADD COLUMN IF NOT EXISTS \"SupportDynamicToken\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstParamSubmissFormTypes\" ADD COLUMN IF NOT EXISTS \"MaxVariables\" integer NOT NULL DEFAULT 10",
            "ALTER TABLE minicskh.\"MstParamSubmissFormTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstPartnerTypes\" ADD COLUMN IF NOT EXISTS \"TierCode\" text",
            "ALTER TABLE minicskh.\"MstPartnerTypes\" ADD COLUMN IF NOT EXISTS \"SlaSupportPriority\" text",
            "ALTER TABLE minicskh.\"MstPartnerTypes\" ADD COLUMN IF NOT EXISTS \"CommissionRatePct\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstPartnerTypes\" ADD COLUMN IF NOT EXISTS \"WarrantyScope\" text",
            "ALTER TABLE minicskh.\"MstPartnerTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstPaymentMethods\" ADD COLUMN IF NOT EXISTS \"PmtMethodType\" text",
            "ALTER TABLE minicskh.\"MstPaymentMethods\" ADD COLUMN IF NOT EXISTS \"IntegrationGateway\" text",
            "ALTER TABLE minicskh.\"MstPaymentMethods\" ADD COLUMN IF NOT EXISTS \"FeePercent\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstPaymentMethods\" ADD COLUMN IF NOT EXISTS \"SettlementDays\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"MstPaymentMethods\" ADD COLUMN IF NOT EXISTS \"SupportRefund\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstPmtMethodTypes\" ADD COLUMN IF NOT EXISTS \"CategoryGroup\" text",
            "ALTER TABLE minicskh.\"MstPmtMethodTypes\" ADD COLUMN IF NOT EXISTS \"IsInstantConfirm\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstPmtMethodTypes\" ADD COLUMN IF NOT EXISTS \"RequiresWebhook\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstPmtMethodTypes\" ADD COLUMN IF NOT EXISTS \"CurrencySupported\" text",
            "ALTER TABLE minicskh.\"MstPmtMethodTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstPmtMethodTypes\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"MstProductTypes\" ADD COLUMN IF NOT EXISTS \"CategoryGroup\" text",
            "ALTER TABLE minicskh.\"MstProductTypes\" ADD COLUMN IF NOT EXISTS \"TrackSerialNo\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"MstProductTypes\" ADD COLUMN IF NOT EXISTS \"DefaultWarrantyMonths\" integer NOT NULL DEFAULT 12",
            "ALTER TABLE minicskh.\"MstProductTypes\" ADD COLUMN IF NOT EXISTS \"DefaultVatRate\" numeric(18,2) NOT NULL DEFAULT 8",
            "ALTER TABLE minicskh.\"MstProductTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstProductTypes\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"MstSvImprvItemTypes\" ADD COLUMN IF NOT EXISTS \"WeightPercent\" numeric(18,2) NOT NULL DEFAULT 25",
            "ALTER TABLE minicskh.\"MstSvImprvItemTypes\" ADD COLUMN IF NOT EXISTS \"MaxScore\" numeric(18,2) NOT NULL DEFAULT 10",
            "ALTER TABLE minicskh.\"MstSvImprvItemTypes\" ADD COLUMN IF NOT EXISTS \"EvaluationScope\" text",
            "ALTER TABLE minicskh.\"MstSvImprvItemTypes\" ADD COLUMN IF NOT EXISTS \"AutoAlertThreshold\" numeric(18,2) NOT NULL DEFAULT 6",
            "ALTER TABLE minicskh.\"MstSvImprvItemTypes\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"MstSysConfigs\" ADD COLUMN IF NOT EXISTS \"DefaultLanguage\" text",
            "ALTER TABLE minicskh.\"MstSysConfigs\" ADD COLUMN IF NOT EXISTS \"SlaTimeZone\" text",
            "ALTER TABLE minicskh.\"MstSysConfigs\" ADD COLUMN IF NOT EXISTS \"MaxAttachSizeMb\" integer NOT NULL DEFAULT 20",
            "ALTER TABLE minicskh.\"MstSysConfigs\" ADD COLUMN IF NOT EXISTS \"AutoCreateTicketFromCall\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstSysConfigs\" ADD COLUMN IF NOT EXISTS \"AutoSendCsatOnSolved\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstUnits\" ADD COLUMN IF NOT EXISTS \"UnitGroup\" text",
            "ALTER TABLE minicskh.\"MstUnits\" ADD COLUMN IF NOT EXISTS \"ConversionFactor\" numeric(18,4) NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"MstUnits\" ADD COLUMN IF NOT EXISTS \"DecimalPlaces\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"MstUnits\" ADD COLUMN IF NOT EXISTS \"IsBaseUnit\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MstSvOrgInNetworks\" ADD COLUMN IF NOT EXISTS \"OrgName\" text",
            "ALTER TABLE minicskh.\"MstSvOrgInNetworks\" ADD COLUMN IF NOT EXISTS \"ProvinceCode\" text",
            "ALTER TABLE minicskh.\"MstSvOrgInNetworks\" ADD COLUMN IF NOT EXISTS \"PhoneNo\" text",
            "ALTER TABLE minicskh.\"MstSvOrgInNetworks\" ADD COLUMN IF NOT EXISTS \"TierLevel\" text",
            "ALTER TABLE minicskh.\"MstSvOrgInNetworks\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstSvOrgInNetworks\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"MapNetworkSysOutSides\" ADD COLUMN IF NOT EXISTS \"SysOSName\" text",
            "ALTER TABLE minicskh.\"MapNetworkSysOutSides\" ADD COLUMN IF NOT EXISTS \"IntegrationType\" text",
            "ALTER TABLE minicskh.\"MapNetworkSysOutSides\" ADD COLUMN IF NOT EXISTS \"BaseEndpointUrl\" text",
            "ALTER TABLE minicskh.\"MapNetworkSysOutSides\" ADD COLUMN IF NOT EXISTS \"SyncDirection\" text",
            "ALTER TABLE minicskh.\"MapNetworkSysOutSides\" ADD COLUMN IF NOT EXISTS \"RetryMaxCount\" integer NOT NULL DEFAULT 3",
            "ALTER TABLE minicskh.\"MapNetworkSysOutSides\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MapUserInNotifyTypes\" ADD COLUMN IF NOT EXISTS \"UserName\" text",
            "ALTER TABLE minicskh.\"MapUserInNotifyTypes\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"MapUserInNotifyTypes\" ADD COLUMN IF NOT EXISTS \"ChannelEmail\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MapUserInNotifyTypes\" ADD COLUMN IF NOT EXISTS \"ChannelZalo\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MapUserInNotifyTypes\" ADD COLUMN IF NOT EXISTS \"ChannelWebPush\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"MapUserInNotifyTypes\" ADD COLUMN IF NOT EXISTS \"PriorityFilter\" text",
            "ALTER TABLE minicskh.\"OrgCallConfigs\" ADD COLUMN IF NOT EXISTS \"SipServerHost\" text",
            "ALTER TABLE minicskh.\"OrgCallConfigs\" ADD COLUMN IF NOT EXISTS \"HotlineOut\" text",
            "ALTER TABLE minicskh.\"OrgCallConfigs\" ADD COLUMN IF NOT EXISTS \"AutoRecord\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"OrgCallConfigs\" ADD COLUMN IF NOT EXISTS \"AutoPopupTicket\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"OrgCallConfigs\" ADD COLUMN IF NOT EXISTS \"MaxWaitSeconds\" integer NOT NULL DEFAULT 45",
            "ALTER TABLE minicskh.\"OrgCallConfigs\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"OsInosOrgSolutions\" ADD COLUMN IF NOT EXISTS \"SolutionName\" text",
            "ALTER TABLE minicskh.\"OsInosOrgSolutions\" ADD COLUMN IF NOT EXISTS \"LicenseTier\" text",
            "ALTER TABLE minicskh.\"OsInosOrgSolutions\" ADD COLUMN IF NOT EXISTS \"SeatQuota\" integer NOT NULL DEFAULT 25",
            "ALTER TABLE minicskh.\"OsInosOrgSolutions\" ADD COLUMN IF NOT EXISTS \"ExpiredDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInosUserLicenses\" ADD COLUMN IF NOT EXISTS \"UserName\" text",
            "ALTER TABLE minicskh.\"OsInosUserLicenses\" ADD COLUMN IF NOT EXISTS \"RoleLevel\" text",
            "ALTER TABLE minicskh.\"OsInosUserLicenses\" ADD COLUMN IF NOT EXISTS \"AssignedModulesCount\" integer NOT NULL DEFAULT 5",
            "ALTER TABLE minicskh.\"OsInosUserLicenses\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"OsInosUserLicenses\" ADD COLUMN IF NOT EXISTS \"GrantedDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInosUserLicenses\" ADD COLUMN IF NOT EXISTS \"ExpiredDTimeUTC\" text",
            "ALTER TABLE minicskh.\"PrdAttributes\" ADD COLUMN IF NOT EXISTS \"ProductName\" text",
            "ALTER TABLE minicskh.\"PrdAttributes\" ADD COLUMN IF NOT EXISTS \"AttributeName\" text",
            "ALTER TABLE minicskh.\"PrdAttributes\" ADD COLUMN IF NOT EXISTS \"UnitOfMeasure\" text",
            "ALTER TABLE minicskh.\"PrdAttributes\" ADD COLUMN IF NOT EXISTS \"OrderIdx\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"PrdAttributes\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"PrdAttributes\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"GroupName\" text",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"ObjectName\" text",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"CanView\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"CanExportExcel\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"DataScope\" text",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"RptSvSysAccesses\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"RptSvSysGroups\" ADD COLUMN IF NOT EXISTS \"GroupDesc\" text",
            "ALTER TABLE minicskh.\"RptSvSysGroups\" ADD COLUMN IF NOT EXISTS \"MemberCount\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"RptSvSysGroups\" ADD COLUMN IF NOT EXISTS \"ReportCount\" integer NOT NULL DEFAULT 10",
            "ALTER TABLE minicskh.\"RptSvSysGroups\" ADD COLUMN IF NOT EXISTS \"DataScope\" text",
            "ALTER TABLE minicskh.\"SeqCommons\" ADD COLUMN IF NOT EXISTS \"SequenceName\" text",
            "ALTER TABLE minicskh.\"SeqCommons\" ADD COLUMN IF NOT EXISTS \"ResetPeriod\" text",
            "ALTER TABLE minicskh.\"SeqCommons\" ADD COLUMN IF NOT EXISTS \"PaddingLength\" integer NOT NULL DEFAULT 6",
            "ALTER TABLE minicskh.\"SeqCommons\" ADD COLUMN IF NOT EXISTS \"LastGeneratedCode\" text",
            "ALTER TABLE minicskh.\"SeqCommons\" ADD COLUMN IF NOT EXISTS \"ModuleScope\" text",
            "ALTER TABLE minicskh.\"SeqCommons\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"SeqMsgIds\" ADD COLUMN IF NOT EXISTS \"ChannelCode\" text",
            "ALTER TABLE minicskh.\"SeqMsgIds\" ADD COLUMN IF NOT EXISTS \"OaId\" text",
            "ALTER TABLE minicskh.\"SeqMsgIds\" ADD COLUMN IF NOT EXISTS \"DailyCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"SeqMsgIds\" ADD COLUMN IF NOT EXISTS \"RetryQueueSize\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"SeqMsgIds\" ADD COLUMN IF NOT EXISTS \"Status\" text",
            "ALTER TABLE minicskh.\"MstSlaCustomerGroupCns\" ADD COLUMN IF NOT EXISTS \"CustomerGrpName\" text",
            "ALTER TABLE minicskh.\"MstSlaCustomerGroupCns\" ADD COLUMN IF NOT EXISTS \"SLALevel\" text",
            "ALTER TABLE minicskh.\"MstSlaCustomerGroupCns\" ADD COLUMN IF NOT EXISTS \"FirstResponseMin\" integer NOT NULL DEFAULT 30",
            "ALTER TABLE minicskh.\"MstSlaCustomerGroupCns\" ADD COLUMN IF NOT EXISTS \"ResolutionMin\" integer NOT NULL DEFAULT 240",
            "ALTER TABLE minicskh.\"MstSlaCustomerGroupCns\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"MstSlaCustomerGroupCns\" ADD COLUMN IF NOT EXISTS \"Remark\" text",
            "ALTER TABLE minicskh.\"MstSlaTicketCustomTypes\" ADD COLUMN IF NOT EXISTS \"TicketCustomTypeName\" text",
            "ALTER TABLE minicskh.\"MstSlaTicketCustomTypes\" ADD COLUMN IF NOT EXISTS \"SLALevel\" text",
            "ALTER TABLE minicskh.\"MstSlaTicketCustomTypes\" ADD COLUMN IF NOT EXISTS \"FirstResponseMin\" integer NOT NULL DEFAULT 30",
            "ALTER TABLE minicskh.\"MstSlaTicketCustomTypes\" ADD COLUMN IF NOT EXISTS \"ResolutionMin\" integer NOT NULL DEFAULT 240",
            "ALTER TABLE minicskh.\"MstSlaTicketCustomTypes\" ADD COLUMN IF NOT EXISTS \"BusinessHourMode\" text",
            "ALTER TABLE minicskh.\"MstSlaTicketCustomTypes\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"SysAbilityViewCalls\" ADD COLUMN IF NOT EXISTS \"GroupName\" text",
            "ALTER TABLE minicskh.\"SysAbilityViewCalls\" ADD COLUMN IF NOT EXISTS \"CanListenRecording\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"SysAbilityViewCalls\" ADD COLUMN IF NOT EXISTS \"CanDownloadRecording\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"SysAbilityViewCalls\" ADD COLUMN IF NOT EXISTS \"CanMonitorLive\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"GroupName\" text",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"ObjectName\" text",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"ModuleCode\" text",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"CanView\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"CanCreate\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"CanUpdate\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"SysAccesses\" ADD COLUMN IF NOT EXISTS \"CanExport\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"SysGroups\" ADD COLUMN IF NOT EXISTS \"GroupType\" text",
            "ALTER TABLE minicskh.\"SysGroups\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"SysGroups\" ADD COLUMN IF NOT EXISTS \"ScopeLevel\" text",
            "ALTER TABLE minicskh.\"SysGroups\" ADD COLUMN IF NOT EXISTS \"PermissionCount\" integer NOT NULL DEFAULT 12",
            "ALTER TABLE minicskh.\"SysObjectInModules\" ADD COLUMN IF NOT EXISTS \"ModuleName\" text",
            "ALTER TABLE minicskh.\"SysObjectInModules\" ADD COLUMN IF NOT EXISTS \"ObjectName\" text",
            "ALTER TABLE minicskh.\"SysObjectInModules\" ADD COLUMN IF NOT EXISTS \"OrderIdx\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"SysObjectInModules\" ADD COLUMN IF NOT EXISTS \"IsMenuVisible\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"SysObjectInModules\" ADD COLUMN IF NOT EXISTS \"FlagActive\" varchar(5) NOT NULL DEFAULT '1'",
            "ALTER TABLE minicskh.\"SysSolutions\" ADD COLUMN IF NOT EXISTS \"VersionTag\" text",
            "ALTER TABLE minicskh.\"SysSolutions\" ADD COLUMN IF NOT EXISTS \"CategoryGroup\" text",
            "ALTER TABLE minicskh.\"SysSolutions\" ADD COLUMN IF NOT EXISTS \"BaseUrl\" text",
            "ALTER TABLE minicskh.\"SysSolutions\" ADD COLUMN IF NOT EXISTS \"SupportEmail\" text",
            "ALTER TABLE minicskh.\"SysSolutions\" ADD COLUMN IF NOT EXISTS \"Description\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomers\" ADD COLUMN IF NOT EXISTS \"UserName\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomers\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomers\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomers\" ADD COLUMN IF NOT EXISTS \"OwnerRole\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomers\" ADD COLUMN IF NOT EXISTS \"ShareScope\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomerV20s\" ADD COLUMN IF NOT EXISTS \"UserName\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomerV20s\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomerV20s\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomerV20s\" ADD COLUMN IF NOT EXISTS \"OwnerRole\" text",
            "ALTER TABLE minicskh.\"UserOwnerCustomerV20s\" ADD COLUMN IF NOT EXISTS \"EffectiveFromUTC\" text",
            "ALTER TABLE minicskh.\"ViewColumnInGroups\" ADD COLUMN IF NOT EXISTS \"ColumnViewName\" text",
            "ALTER TABLE minicskh.\"ViewColumnInGroups\" ADD COLUMN IF NOT EXISTS \"OrderIdx\" integer NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"ViewColumnInGroups\" ADD COLUMN IF NOT EXISTS \"WidthPx\" integer NOT NULL DEFAULT 140",
            "ALTER TABLE minicskh.\"ViewColumnInGroups\" ADD COLUMN IF NOT EXISTS \"IsPinned\" boolean NOT NULL DEFAULT false",
            "ALTER TABLE minicskh.\"ViewColumnInGroups\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"ViewColumnViews\" ADD COLUMN IF NOT EXISTS \"FieldKey\" text",
            "ALTER TABLE minicskh.\"ViewColumnViews\" ADD COLUMN IF NOT EXISTS \"DataType\" text",
            "ALTER TABLE minicskh.\"ViewColumnViews\" ADD COLUMN IF NOT EXISTS \"Align\" text",
            "ALTER TABLE minicskh.\"ViewColumnViews\" ADD COLUMN IF NOT EXISTS \"IsSortable\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"ViewColumnViews\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"ViewGroupViews\" ADD COLUMN IF NOT EXISTS \"ScreenCode\" text",
            "ALTER TABLE minicskh.\"ViewGroupViews\" ADD COLUMN IF NOT EXISTS \"LayoutMode\" text",
            "ALTER TABLE minicskh.\"ViewGroupViews\" ADD COLUMN IF NOT EXISTS \"DefaultPageSize\" integer NOT NULL DEFAULT 15",
            "ALTER TABLE minicskh.\"ViewGroupViews\" ADD COLUMN IF NOT EXISTS \"IsDefaultView\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"ViewGroupViews\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"RptCpnSurveyTicketResults\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text",
            "ALTER TABLE minicskh.\"RptCpnSurveyTicketResults\" ADD COLUMN IF NOT EXISTS \"TicketID\" text",
            "ALTER TABLE minicskh.\"RptCpnSurveyTicketResults\" ADD COLUMN IF NOT EXISTS \"CsatScore\" integer NOT NULL DEFAULT 5",
            "ALTER TABLE minicskh.\"RptCpnSurveyTicketResults\" ADD COLUMN IF NOT EXISTS \"NpsScore\" integer NOT NULL DEFAULT 9",
            "ALTER TABLE minicskh.\"RptCpnSurveyTicketResults\" ADD COLUMN IF NOT EXISTS \"SurveyStatus\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundTickets\" ADD COLUMN IF NOT EXISTS \"PeriodLabel\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundTickets\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundTickets\" ADD COLUMN IF NOT EXISTS \"TargetQuota\" integer NOT NULL DEFAULT 40",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundTickets\" ADD COLUMN IF NOT EXISTS \"SlaComplianceRate\" numeric(18,2) NOT NULL DEFAULT 92.5",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundTickets\" ADD COLUMN IF NOT EXISTS \"AvgProcessMinutes\" integer NOT NULL DEFAULT 45",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundTickets\" ADD COLUMN IF NOT EXISTS \"Status\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundUsers\" ADD COLUMN IF NOT EXISTS \"UserCode\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundUsers\" ADD COLUMN IF NOT EXISTS \"DepartmentName\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundUsers\" ADD COLUMN IF NOT EXISTS \"ActiveTickets\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundUsers\" ADD COLUMN IF NOT EXISTS \"AvgCsat\" numeric(18,2) NOT NULL DEFAULT 4.7",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundUsers\" ADD COLUMN IF NOT EXISTS \"Status\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundUsers\" ADD COLUMN IF NOT EXISTS \"LogLUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundCalls\" ADD COLUMN IF NOT EXISTS \"DepartmentName\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundCalls\" ADD COLUMN IF NOT EXISTS \"SucceedQty\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundCalls\" ADD COLUMN IF NOT EXISTS \"MissedQty\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundCalls\" ADD COLUMN IF NOT EXISTS \"AvgTalkSeconds\" integer NOT NULL DEFAULT 150",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundCalls\" ADD COLUMN IF NOT EXISTS \"AnswerRatePct\" numeric(18,2) NOT NULL DEFAULT 95.0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundEtickets\" ADD COLUMN IF NOT EXISTS \"DepartmentName\" text",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundEtickets\" ADD COLUMN IF NOT EXISTS \"SolvedQty\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundEtickets\" ADD COLUMN IF NOT EXISTS \"OverdueQty\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundEtickets\" ADD COLUMN IF NOT EXISTS \"SlaRatePct\" numeric(18,2) NOT NULL DEFAULT 94.0",
            "ALTER TABLE minicskh.\"RptCriteriaCreditFundEtickets\" ADD COLUMN IF NOT EXISTS \"AvgCsat\" numeric(18,2) NOT NULL DEFAULT 4.8",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgNotRelateTks\" ADD COLUMN IF NOT EXISTS \"RegionName\" text",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgNotRelateTks\" ADD COLUMN IF NOT EXISTS \"ActiveAgentCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgNotRelateTks\" ADD COLUMN IF NOT EXISTS \"TotalCallsMonth\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgNotRelateTks\" ADD COLUMN IF NOT EXISTS \"LastAuditDTime\" text",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgNotRelateTks\" ADD COLUMN IF NOT EXISTS \"AuditNote\" text",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgViolateds\" ADD COLUMN IF NOT EXISTS \"TotalTickets\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgViolateds\" ADD COLUMN IF NOT EXISTS \"ViolationRatePct\" numeric(18,2) NOT NULL DEFAULT 5.0",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgViolateds\" ADD COLUMN IF NOT EXISTS \"MainCause\" text",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgViolateds\" ADD COLUMN IF NOT EXISTS \"EscalatedCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"RptCriteriaEticketOrgViolateds\" ADD COLUMN IF NOT EXISTS \"LastIncidentDTime\" text",
        };

        var conn = db.Database.GetDbConnection();
        var needClose = conn.State != ConnectionState.Open;
        if (needClose) await conn.OpenAsync();
        try
        {
            foreach (var ddl in alterSqls)
            {
                try
                {
                    await using var cmd = conn.CreateCommand();
                    cmd.CommandText = ddl;
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    // Bỏ qua nếu bảng chưa được tạo ở DB cũ hơn
                    Serilog.Log.Debug(ex, "Bỏ qua DDL bổ sung cột enrichment khi bảng chưa tồn tại.");
                }
            }
        }
        finally
        {
            if (needClose) await conn.CloseAsync();
        }
    }

    /// <summary>
    /// Nạp đầy đủ giá trị cột nghiệp vụ SkyCS cho 72 model đã làm giàu và 34 báo cáo phân tích.
    /// </summary>
    private static async Task SeedEnrichedCatalogsAndReportsAsync(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        // Bổ sung đa dòng phân tích sống cho toàn bộ 34 Báo cáo trong REPORTS_CATALOG
        if (await db.RptCallHistories.CountAsync() < 4)
        {
            var existing = (await db.RptCallHistories.Select(x => x.SrcId).ToListAsync()).ToHashSet();
            var more = new[]
            {
                new RptCallHistory { SrcId = "CALL_2612_002", SrcOrgID = "ORG_DEFAULT", CallType = "OUTBOUND", AgentUserId = "minh@cskh.vn", RemoteNumber = "0938112233", CCNumber = "19001000", Status = "COMPLETE", StartDTime = nowStr, EndDTime = nowStr, WaitTime = 4, TalkTime = 215, HoldTime = 8, TotalTime = 227, CustomerName = "CP Logistics Biển Đông", acf_Name = "Trần Văn Minh" },
                new RptCallHistory { SrcId = "CALL_2612_003", SrcOrgID = "ORG_DEFAULT", CallType = "INBOUND", AgentUserId = "lan@cskh.vn", RemoteNumber = "0914567890", CCNumber = "19001000", Status = "COMPLETE", StartDTime = nowStr, EndDTime = nowStr, WaitTime = 6, TalkTime = 180, HoldTime = 0, TotalTime = 186, CustomerName = "Nhà thuốc An Khang Phát", acf_Name = "Lê Thị Lan" },
                new RptCallHistory { SrcId = "CALL_2612_004", SrcOrgID = "ORG_DEFAULT", CallType = "INBOUND", AgentUserId = "ha@cskh.vn", RemoteNumber = "0945667788", CCNumber = "19001000", Status = "MISSED", StartDTime = nowStr, EndDTime = nowStr, WaitTime = 28, TalkTime = 0, HoldTime = 0, TotalTime = 28, CustomerName = "Nội thất Gia Hưng", acf_Name = "Nguyễn Thu Hà" },
                new RptCallHistory { SrcId = "CALL_2612_005", SrcOrgID = "ORG_DEFAULT", CallType = "OUTBOUND", AgentUserId = "minh@cskh.vn", RemoteNumber = "0962334455", CCNumber = "19001000", Status = "COMPLETE", StartDTime = nowStr, EndDTime = nowStr, WaitTime = 3, TalkTime = 310, HoldTime = 12, TotalTime = 325, CustomerName = "CP Công nghệ Tân Tiến", acf_Name = "Trần Văn Minh" }
            };
            foreach (var r in more) if (existing.Add(r.SrcId)) db.RptCallHistories.Add(r);
        }
        if (await db.RptCallHistoryAgentDtls.CountAsync() < 3)
        {
            db.RptCallHistoryAgentDtls.AddRange(
                new RptCallHistoryAgentDtl { CallId = "CALL_2612_002", ExtId = "102", AgentId = "AG_MINH", Number = "102", Name = "Trần Văn Minh", RingDTime = nowStr, TalkDTime = nowStr, EndDTime = nowStr, RingTime = 4, TalkTime = 215, HoldTime = 8 },
                new RptCallHistoryAgentDtl { CallId = "CALL_2612_003", ExtId = "103", AgentId = "AG_LAN", Number = "103", Name = "Lê Thị Lan", RingDTime = nowStr, TalkDTime = nowStr, EndDTime = nowStr, RingTime = 6, TalkTime = 180, HoldTime = 0 }
            );
        }
        if (await db.RptCallSummaries.CountAsync() < 4)
        {
            var existing = (await db.RptCallSummaries.Select(x => x.PeriodLabel).ToListAsync()).ToHashSet();
            var more = new[]
            {
                new RptCallSummary { PeriodLabel = "2026-09", Total = 98, Incoming = 64, Incoming_Succeed = 58, Incoming_Missed = 6, Outgoing = 34, Outgoing_Succeed = 30, Outgoing_Missed = 4, TalkTime = 12400, TalkTime_Incomming = 8100, TalkTime_Outgoing = 4300, TalkTime_Average = 132m, HoldTime_Average = 4.1m, WaitTime_Average = 7.4m },
                new RptCallSummary { PeriodLabel = "2026-10", Total = 110, Incoming = 72, Incoming_Succeed = 67, Incoming_Missed = 5, Outgoing = 38, Outgoing_Succeed = 34, Outgoing_Missed = 4, TalkTime = 13900, TalkTime_Incomming = 9100, TalkTime_Outgoing = 4800, TalkTime_Average = 136m, HoldTime_Average = 3.8m, WaitTime_Average = 6.9m },
                new RptCallSummary { PeriodLabel = "2026-11", Total = 115, Incoming = 76, Incoming_Succeed = 71, Incoming_Missed = 5, Outgoing = 39, Outgoing_Succeed = 35, Outgoing_Missed = 4, TalkTime = 14800, TalkTime_Incomming = 9800, TalkTime_Outgoing = 5000, TalkTime_Average = 139m, HoldTime_Average = 3.6m, WaitTime_Average = 6.4m }
            };
            foreach (var r in more) if (existing.Add(r.PeriodLabel)) db.RptCallSummaries.Add(r);
        }
        if (await db.RptCallAnalysisByContentHonorifics.CountAsync() < 4)
        {
            db.RptCallAnalysisByContentHonorifics.AddRange(
                new RptCallAnalysisByContentHonorific { RptCallAnalysisCodeSys = "AA_2612_002", UserCode = "minh@cskh.vn", ExtId = "102", CallId = "CALL_2612_002", SvImprvCodeSys = "SVIMP_02", Idx = 2, WordDesc = "Em có thể hỗ trợ gì cho anh/chị ạ", QtyMathCount = 3, QtyStd = 3, FlagIsRequire = "1", FlagActive = "1", FlagIsFail = "0", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new RptCallAnalysisByContentHonorific { RptCallAnalysisCodeSys = "AA_2612_003", UserCode = "lan@cskh.vn", ExtId = "103", CallId = "CALL_2612_003", SvImprvCodeSys = "SVIMP_03", Idx = 3, WordDesc = "Vui lòng giữ máy giúp em trong giây lát", QtyMathCount = 2, QtyStd = 2, FlagIsRequire = "1", FlagActive = "1", FlagIsFail = "0", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new RptCallAnalysisByContentHonorific { RptCallAnalysisCodeSys = "AA_2612_004", UserCode = "ha@cskh.vn", ExtId = "101", CallId = "CALL_2612_004", SvImprvCodeSys = "SVIMP_04", Idx = 4, WordDesc = "Cảm ơn quý khách đã liên hệ VinaCore", QtyMathCount = 4, QtyStd = 4, FlagIsRequire = "1", FlagActive = "1", FlagIsFail = "0", LogLUDTimeUTC = nowStr, LogLUBy = "system" }
            );
        }
        if (await db.RptCallAnalysisByTimes.CountAsync() < 3)
        {
            db.RptCallAnalysisByTimes.AddRange(
                new RptCallAnalysisByTime { RptCallAnalysisCodeSys = "AA_TIME_02", UserCode = "minh@cskh.vn", ExtId = "102", UserName = "Trần Văn Minh", TimeMinValue = 45, TimeMaxValue = 360, TotalCall = 62, TotalFail = 1, FailPercent = 1.6m, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new RptCallAnalysisByTime { RptCallAnalysisCodeSys = "AA_TIME_03", UserCode = "lan@cskh.vn", ExtId = "103", UserName = "Lê Thị Lan", TimeMinValue = 35, TimeMaxValue = 280, TotalCall = 55, TotalFail = 1, FailPercent = 1.8m, LogLUDTimeUTC = nowStr, LogLUBy = "system" }
            );
        }
        if (await db.RptCampaignAgents.CountAsync() < 3)
        {
            db.RptCampaignAgents.AddRange(
                new RptCampaignAgent { CampaignCode = "CPN2612004", SrcOrgID = "ORG_DEFAULT", CampaignName = "Xác nhận hài lòng sau triển khai", CampaignStatus = "RUNNING", UserName = "Trần Văn Minh", Extension = "102", QtyCustomer = 45, QtyCustomerSuccess = 39 },
                new RptCampaignAgent { CampaignCode = "CPN2612003", SrcOrgID = "ORG_DEFAULT", CampaignName = "Tri ân khách hàng VIP 2026", CampaignStatus = "RUNNING", UserName = "Lê Thị Lan", Extension = "103", QtyCustomer = 60, QtyCustomerSuccess = 54 }
            );
        }
        if (await db.RptCpnCampaignResultCalls.CountAsync() < 3)
        {
            db.RptCpnCampaignResultCalls.AddRange(
                new RptCpnCampaignResultCall { CampaignCode = "CPN2612003", SrcOrgID = "ORG_DEFAULT", CampaignName = "Tri ân khách hàng VIP 2026", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 60, QtyCtmNew = 4, QtyPending = 2, QtyDone = 54, QtyFailed = 0, QtyNoAnswer = 0 },
                new RptCpnCampaignResultCall { CampaignCode = "CPN2612004", SrcOrgID = "ORG_DEFAULT", CampaignName = "Xác nhận hài lòng sau triển khai", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 45, QtyCtmNew = 3, QtyPending = 3, QtyDone = 37, QtyFailed = 1, QtyNoAnswer = 1 }
            );
        }
        if (await db.RptCpnCampaignStatisticCalls.CountAsync() < 3)
        {
            db.RptCpnCampaignStatisticCalls.AddRange(
                new RptCpnCampaignStatisticCall { CampaignCode = "CPN2612003", SrcOrgID = "ORG_DEFAULT", CampaignName = "Tri ân khách hàng VIP 2026", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 60, QtySumCall = 66, QtyCallDone = 54, QtyCallFailed = 12, QtySumCallTime = 7800, CallTimeAverage = 144m },
                new RptCpnCampaignStatisticCall { CampaignCode = "CPN2612004", SrcOrgID = "ORG_DEFAULT", CampaignName = "Xác nhận hài lòng sau triển khai", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 45, QtySumCall = 51, QtyCallDone = 39, QtyCallFailed = 12, QtySumCallTime = 5900, CallTimeAverage = 151m }
            );
        }
        if (await db.RptEtTicketSyntheses.CountAsync() < 4)
        {
            var existing = (await db.RptEtTicketSyntheses.Select(x => x.PeriodLabel).ToListAsync()).ToHashSet();
            var more = new[]
            {
                new RptEtTicketSynthesis { PeriodLabel = "2026-09", AvgFirstResponse = 18.2m, MinProcessTime = 12m, MaxProcessTime = 380m, AvgProcessTime = 112.0m, SLAResponseRate = 89.4m },
                new RptEtTicketSynthesis { PeriodLabel = "2026-10", AvgFirstResponse = 16.4m, MinProcessTime = 10m, MaxProcessTime = 350m, AvgProcessTime = 104.5m, SLAResponseRate = 91.2m },
                new RptEtTicketSynthesis { PeriodLabel = "2026-11", AvgFirstResponse = 15.1m, MinProcessTime = 11m, MaxProcessTime = 330m, AvgProcessTime = 98.8m, SLAResponseRate = 92.1m }
            };
            foreach (var r in more) if (existing.Add(r.PeriodLabel)) db.RptEtTicketSyntheses.Add(r);
        }
        if (await db.RptEtTicketVolatilities.CountAsync() < 4)
        {
            db.RptEtTicketVolatilities.AddRange(
                new RptEtTicketVolatility { TicketID = "ETDEMO260004", SrcOrgID = "ORG_DEFAULT", TicketStatus = "OPEN", TicketName = "Kích hoạt chữ ký số HSM Đà Nẵng", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", CustomerName = "Nhà thuốc An Khang Phát", FirstResTime = 10, ResolutionTime = 120, ProcessTime = 32, FlagSLAResponding = "1", TicketWarning = "NORMAL" },
                new RptEtTicketVolatility { TicketID = "ETDEMO260005", SrcOrgID = "ORG_DEFAULT", TicketStatus = "PROCESSING", TicketName = "Lỗi đồng bộ ghi âm VoIP Hải Phòng", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh", CustomerName = "CP Logistics Biển Đông", FirstResTime = 14, ResolutionTime = 120, ProcessTime = 180, FlagSLANotResponding = "1", FlagTicketOutOfDate = "1", TicketWarning = "BREACH_100" },
                new RptEtTicketVolatility { TicketID = "ETDEMO260007", SrcOrgID = "ORG_DEFAULT", TicketStatus = "SOLVED", TicketName = "Cấu hình mẫu ZNS nhắc lịch giao hàng", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh", CustomerName = "Nội thất Gia Hưng", FirstResTime = 16, ResolutionTime = 240, ProcessTime = 110, FlagSLAResponding = "1", TicketWarning = "NORMAL" }
            );
        }
        if (await db.RptEtTicketProcessingOverdues.CountAsync() < 4)
        {
            db.RptEtTicketProcessingOverdues.AddRange(
                new RptEtTicketProcessingOverdue { TicketType = "INCIDENT", QtyTicket = 3, Percent = 18.8m, TotalQtyTicket = 16, AgentTicketTypeName = "Sự cố kỹ thuật" },
                new RptEtTicketProcessingOverdue { TicketType = "SUPPORT", QtyTicket = 4, Percent = 25.0m, TotalQtyTicket = 16, AgentTicketTypeName = "Yêu cầu hỗ trợ" },
                new RptEtTicketProcessingOverdue { TicketType = "BILLING", QtyTicket = 2, Percent = 12.5m, TotalQtyTicket = 16, AgentTicketTypeName = "Hóa đơn / Thanh toán" }
            );
        }
        if (await db.RptEtTicketKpiAgents.CountAsync() < 3)
        {
            db.RptEtTicketKpiAgents.AddRange(
                new RptEtTicketKpiAgent { Idx = 2, AgentName = "Trần Văn Minh", TotalRecptTicket = 32, TotalProcessedTicket = 29, TotalSuccess = 90.6m, PercentRecptTicket = 10.5m, PercentProcessedTicket = 9.5m, PercentSuccess = 1.9m },
                new RptEtTicketKpiAgent { Idx = 3, AgentName = "Lê Thị Lan", TotalRecptTicket = 41, TotalProcessedTicket = 39, TotalSuccess = 95.1m, PercentRecptTicket = 13.0m, PercentProcessedTicket = 12.0m, PercentSuccess = 2.4m }
            );
        }
        if (await db.RptEtTicketKpiSlas.CountAsync() < 3)
        {
            db.RptEtTicketKpiSlas.AddRange(
                new RptEtTicketKpiSla { Idx = 2, TicketID = "ETDEMO260005", TicketName = "Lỗi đồng bộ ghi âm VoIP Hải Phòng", NNTFullName = "Trung tâm CSKH", AgentTicketTypeName = "Sự cố kỹ thuật", TicketStatus = "PROCESSING", OrgName = "Phòng Kỹ thuật", ViolateAgentName = "Trần Văn Minh", ViolateCriteria = "ResolutionTime", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh" },
                new RptEtTicketKpiSla { Idx = 3, TicketID = "ETDEMO260011", TicketName = "Trễ phản hồi kênh Facebook Fanpage", NNTFullName = "Trung tâm CSKH", AgentTicketTypeName = "Sự cố kỹ thuật", TicketStatus = "PROCESSING", OrgName = "Phòng Kỹ thuật", ViolateAgentName = "Lê Thị Lan", ViolateCriteria = "FirstResTime", AgentCode = "lan@cskh.vn", AgentName = "Lê Thị Lan" }
            );
        }
        if (await db.RptEtTicketSlaByOrgs.CountAsync() < 3)
        {
            db.RptEtTicketSlaByOrgs.AddRange(
                new RptEtTicketSlaByOrg { SrcOrgID = "ORG_HCM", OrgName = "Trung tâm CSKH TP.HCM", QtyETReception = 95, QtyETProcess = 90, QtyETMeetSLA = 85, RateETMeetSLA = 94.4m, RateETReceptionVsPrev = 6.1m, RateETProcessVsPrev = 5.8m, RateETMeetSLAVsPrev = 1.4m },
                new RptEtTicketSlaByOrg { SrcOrgID = "ORG_DN", OrgName = "Chi nhánh CSKH Đà Nẵng", QtyETReception = 58, QtyETProcess = 56, QtyETMeetSLA = 54, RateETMeetSLA = 96.4m, RateETReceptionVsPrev = 9.4m, RateETProcessVsPrev = 8.8m, RateETMeetSLAVsPrev = 2.6m }
            );
        }
        if (await db.RptEtTicketCustomTypes.CountAsync() < 4)
        {
            db.RptEtTicketCustomTypes.AddRange(
                new RptEtTicketCustomType { Idx = 2, TicketCustomType = "VOIP_WEBRTC", AgentTicketCustomTypeName = "Tổng đài VoIP / Ghi âm", TotalETicket = 31, PercentTotal = 25.8m },
                new RptEtTicketCustomType { Idx = 3, TicketCustomType = "ZALO_OMNI", AgentTicketCustomTypeName = "Kênh Zalo OA / ZNS", TotalETicket = 26, PercentTotal = 21.7m },
                new RptEtTicketCustomType { Idx = 4, TicketCustomType = "WARRANTY_3S", AgentTicketCustomTypeName = "Bảo hành & Đại lý", TotalETicket = 19, PercentTotal = 15.8m }
            );
        }
        if (await db.RptEtByTicketTypeHos.CountAsync() < 4)
        {
            db.RptEtByTicketTypeHos.AddRange(
                new RptEtByTicketTypeHo { OrgIDHO = "ORG_HO", TicketTypeHO = "SUPPORT", TicketTypeNameHO = "Yêu cầu hỗ trợ", QtyTKTotal = 92, QtyTKMeetSLA = 87, PercentTKMeetSLA = 94.6m, QtyOrgCre = 18, QtyTKRespondRound = 2 },
                new RptEtByTicketTypeHo { OrgIDHO = "ORG_HO", TicketTypeHO = "COMPLAINT", TicketTypeNameHO = "Khiếu nại dịch vụ", QtyTKTotal = 34, QtyTKMeetSLA = 29, PercentTKMeetSLA = 85.3m, QtyOrgCre = 9, QtyTKRespondRound = 5 },
                new RptEtByTicketTypeHo { OrgIDHO = "ORG_HO", TicketTypeHO = "BILLING", TicketTypeNameHO = "Hóa đơn / Công nợ", QtyTKTotal = 48, QtyTKMeetSLA = 46, PercentTKMeetSLA = 95.8m, QtyOrgCre = 14, QtyTKRespondRound = 2 }
            );
        }
        if (await db.RptTicketReceptionStatuses.CountAsync() < 3)
        {
            db.RptTicketReceptionStatuses.AddRange(
                new RptTicketReceptionStatus { TicketID = "ETDEMO260004", TicketName = "Kích hoạt chữ ký số HSM", OrgNameCreate = "CN Đà Nẵng", DepartmentNameCreate = "CSKH", UserNameCrate = "Nguyễn Thu Hà", TicketStatus = "OPEN", NNTFullName = "Trung tâm CSKH", DepartmentName = "Kỹ thuật", UserName = "Trần Văn Minh", ReceptionStatus = "RESPONDED", ReceptionDTime = nowStr, SeenDTime = nowStr, RespondDTime = nowStr },
                new RptTicketReceptionStatus { TicketID = "ETDEMO260005", TicketName = "Lỗi đồng bộ ghi âm VoIP", OrgNameCreate = "CN Hải Phòng", DepartmentNameCreate = "CSKH", UserNameCrate = "Lê Thị Lan", TicketStatus = "PROCESSING", NNTFullName = "Trung tâm CSKH", DepartmentName = "Kỹ thuật", UserName = "Trần Văn Minh", ReceptionStatus = "SEEN", ReceptionDTime = nowStr, SeenDTime = nowStr }
            );
        }
        if (await db.RptEtTicketDetails.CountAsync() < 4)
        {
            db.RptEtTicketDetails.AddRange(
                new RptEtTicketDetail { TicketID = "ETDEMO260004", CustomerCodeSys = "KH0006", CustomerName = "Nhà thuốc An Khang Phát", TicketName = "Kích hoạt chữ ký số HSM", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", TicketStatus = "OPEN", FirstResTime = 10, ResolutionTime = 120, ProcessTime = 35, TicketWarning = "NORMAL" },
                new RptEtTicketDetail { TicketID = "ETDEMO260005", CustomerCodeSys = "KH0007", CustomerName = "CP Logistics Biển Đông", TicketName = "Lỗi đồng bộ ghi âm VoIP", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh", TicketStatus = "PROCESSING", FirstResTime = 14, ResolutionTime = 120, ProcessTime = 180, TicketWarning = "BREACH_100" },
                new RptEtTicketDetail { TicketID = "ETDEMO260007", CustomerCodeSys = "KH0008", CustomerName = "Nội thất Gia Hưng", TicketName = "Cấu hình mẫu ZNS giao hàng", AgentCode = "lan@cskh.vn", AgentName = "Lê Thị Lan", TicketStatus = "SOLVED", FirstResTime = 16, ResolutionTime = 240, ProcessTime = 110, TicketWarning = "NORMAL" }
            );
        }
        if (await db.RptEtTicketSendOrgs.CountAsync() < 3)
        {
            db.RptEtTicketSendOrgs.AddRange(
                new RptEtTicketSendOrg { Idx = 2, NNTFullName = "Chi nhánh TP.HCM", TotalTicketCreate = 42, TotalTicketInvolved = 18, TotalAll = 60, PercentChange = 6.5m },
                new RptEtTicketSendOrg { Idx = 3, NNTFullName = "Chi nhánh Đà Nẵng", TotalTicketCreate = 28, TotalTicketInvolved = 14, TotalAll = 42, PercentChange = 4.2m }
            );
        }
        if (await db.RptEticketRiskCoordinateOrgs.CountAsync() < 3)
        {
            db.RptEticketRiskCoordinateOrgs.AddRange(
                new RptEticketRiskCoordinateOrg { TicketID = "ETDEMO260005", TicketName = "Lỗi đồng bộ ghi âm VoIP", OrgIDCreate = "ORG_HP", OrgNameCreate = "CN Hải Phòng", TicketType = "INCIDENT", TicketTypeName = "Sự cố kỹ thuật", QtyCycle = 4, TicketStatus = "PROCESSING", CreateDTimeUTC = nowStr, ProcessPeriod = "1 ngày 2 giờ", ETDescription = "Chuyển qua 4 vòng phối hợp" },
                new RptEticketRiskCoordinateOrg { TicketID = "ETDEMO260011", TicketName = "Trễ phản hồi kênh Facebook", OrgIDCreate = "ORG_HN", OrgNameCreate = "CN Hà Nội", TicketType = "INCIDENT", TicketTypeName = "Sự cố kỹ thuật", QtyCycle = 3, TicketStatus = "PROCESSING", CreateDTimeUTC = nowStr, ProcessPeriod = "7 giờ", ETDescription = "Đang chờ token webhook" }
            );
        }
        if (await db.RptCallWithoutRecordFiles.CountAsync() < 3)
        {
            db.RptCallWithoutRecordFiles.AddRange(
                new RptCallWithoutRecordFile { CallId = "CALL_NOREC_002", SrcOrgID = "ORG_DEFAULT", AgentCode = "minh@cskh.vn", RemoteNumber = "0938112233", CallType = "INBOUND", StartDTime = nowStr, TalkTime = 65, Remark = "Timeout đồng bộ từ PBX Node 01", LogLUDTimeUTC = nowStr },
                new RptCallWithoutRecordFile { CallId = "CALL_NOREC_003", SrcOrgID = "ORG_DEFAULT", AgentCode = "lan@cskh.vn", RemoteNumber = "0914567890", CallType = "OUTBOUND", StartDTime = nowStr, TalkTime = 38, Remark = "Cuộc gọi bị ngắt đột ngột phía khách", LogLUDTimeUTC = nowStr }
            );
        }
        if (await db.RptCpnCampaignResultCtmFeedbacks.CountAsync() < 3)
        {
            db.RptCpnCampaignResultCtmFeedbacks.AddRange(
                new RptCpnCampaignResultCtmFeedback { CampaignCode = "CPN2612003", SrcOrgID = "ORG_DEFAULT", CampaignName = "Tri ân khách hàng VIP 2026", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 60, QtyCtmNew = 4, QtyDone = 54 },
                new RptCpnCampaignResultCtmFeedback { CampaignCode = "CPN2612004", SrcOrgID = "ORG_DEFAULT", CampaignName = "Xác nhận hài lòng sau triển khai", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 45, QtyCtmNew = 3, QtyDone = 39 }
            );
        }
        if (await db.RptCpnCampaignSummaryResults.CountAsync() < 3)
        {
            db.RptCpnCampaignSummaryResults.AddRange(
                new RptCpnCampaignSummaryResult { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignTypeCode = "CALL", CusFBCode = "NEUTRAL", CusFBName = "Bình thường", QtyFeedback = 8, ValCusFeedback = 16.0m },
                new RptCpnCampaignSummaryResult { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignTypeCode = "CALL", CusFBCode = "UNSATISFIED", CusFBName = "Chưa hài lòng", QtyFeedback = 4, ValCusFeedback = 8.0m }
            );
        }
        if (await db.RptCpnSurveyTicketResults.CountAsync() < 3)
        {
            db.RptCpnSurveyTicketResults.AddRange(
                new RptCpnSurveyTicketResult { CpnSvTicketCode = "SVT2612002", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh", RespondDTime = nowStr, CustomerName = "Công ty TNHH Hoàng Gia", TicketID = "ETDEMO260006", CsatScore = 4, NpsScore = 8, SurveyStatus = "RESPONDED" },
                new RptCpnSurveyTicketResult { CpnSvTicketCode = "SVT2612003", AgentCode = "lan@cskh.vn", AgentName = "Lê Thị Lan", RespondDTime = nowStr, CustomerName = "Nhà thuốc An Khang Phát", TicketID = "ETDEMO260004", CsatScore = 5, NpsScore = 10, SurveyStatus = "RESPONDED" }
            );
        }
        if (await db.RptCriteriaEtickets.CountAsync() < 4)
        {
            db.RptCriteriaEtickets.AddRange(
                new RptCriteriaEticket { Idx = 2, CriteriaName = "Tỷ lệ phản hồi lần đầu đúng hạn", QtyCurrent = 114, RateCurrent = 96.2m, RateVsPrevPeriod = 1.8m },
                new RptCriteriaEticket { Idx = 3, CriteriaName = "Tỷ lệ giải quyết ngay lần đầu (FCR)", QtyCurrent = 92, RateCurrent = 84.5m, RateVsPrevPeriod = 3.2m },
                new RptCriteriaEticket { Idx = 4, CriteriaName = "Chỉ số hài lòng khách hàng (CSAT)", QtyCurrent = 86, RateCurrent = 93.4m, RateVsPrevPeriod = 1.5m }
            );
        }
        if (await db.RptCriteriaEticketOrgNotRelateTks.CountAsync() < 3)
        {
            db.RptCriteriaEticketOrgNotRelateTks.AddRange(
                new RptCriteriaEticketOrgNotRelateTk { PeriodType = "CUR", SrcOrgID = "ORG_SUB_03", OrgName = "Chi nhánh Tây Nguyên", RegionName = "Tây Nguyên", ActiveAgentCount = 3, TotalCallsMonth = 22, LastAuditDTime = nowStr, AuditNote = "Không phát sinh eTicket liên đới" },
                new RptCriteriaEticketOrgNotRelateTk { PeriodType = "CUR", SrcOrgID = "ORG_SUB_04", OrgName = "Chi nhánh Đông Bắc", RegionName = "Đông Bắc Bộ", ActiveAgentCount = 4, TotalCallsMonth = 35, LastAuditDTime = nowStr, AuditNote = "Hoạt động bình thường" }
            );
        }
        if (await db.RptCriteriaEticketOrgViolateds.CountAsync() < 3)
        {
            db.RptCriteriaEticketOrgViolateds.AddRange(
                new RptCriteriaEticketOrgViolated { PeriodType = "CUR", SrcOrgID = "ORG_HCM", OrgName = "Trung tâm CSKH TP.HCM", QtyET = 4, TotalTickets = 95, ViolationRatePct = 4.2m, MainCause = "Thiếu chứng từ gốc", EscalatedCount = 2, LastIncidentDTime = nowStr },
                new RptCriteriaEticketOrgViolated { PeriodType = "CUR", SrcOrgID = "ORG_DN", OrgName = "Chi nhánh CSKH Đà Nẵng", QtyET = 2, TotalTickets = 58, ViolationRatePct = 3.4m, MainCause = "Cao điểm giờ trưa", EscalatedCount = 1, LastIncidentDTime = nowStr }
            );
        }
        if (await db.RptCriteriaCreditFundCalls.CountAsync() < 3)
        {
            db.RptCriteriaCreditFundCalls.AddRange(
                new RptCriteriaCreditFundCall { PeriodType = "CUR", UserName = "Trần Văn Minh", Qty = 32, DepartmentName = "Tổ Kỹ thuật Hotline", SucceedQty = 31, MissedQty = 1, AvgTalkSeconds = 210, AnswerRatePct = 96.9m },
                new RptCriteriaCreditFundCall { PeriodType = "CUR", UserName = "Lê Thị Lan", Qty = 26, DepartmentName = "Tổ Chăm sóc VIP", SucceedQty = 26, MissedQty = 0, AvgTalkSeconds = 185, AnswerRatePct = 100.0m }
            );
        }
        if (await db.RptCriteriaCreditFundEtickets.CountAsync() < 3)
        {
            db.RptCriteriaCreditFundEtickets.AddRange(
                new RptCriteriaCreditFundEticket { PeriodType = "CUR", UserName = "Nguyễn Thu Hà", Qty = 36, DepartmentName = "Phòng Tiếp nhận & Tổng đài", SolvedQty = 34, OverdueQty = 2, SlaRatePct = 94.4m, AvgCsat = 4.8m },
                new RptCriteriaCreditFundEticket { PeriodType = "CUR", UserName = "Lê Thị Lan", Qty = 19, DepartmentName = "Tổ Chăm sóc VIP", SolvedQty = 19, OverdueQty = 0, SlaRatePct = 100.0m, AvgCsat = 4.9m }
            );
        }
        if (await db.RptCriteriaCreditFundTickets.CountAsync() < 3)
        {
            db.RptCriteriaCreditFundTickets.AddRange(
                new RptCriteriaCreditFundTicket { UserName = "QTDND Bình Thạnh", Qty = 28, PeriodLabel = "2026-12", DepartmentCode = "QTD_MN", TargetQuota = 35, SlaComplianceRate = 91.8m, AvgProcessMinutes = 44, Status = "DAT_CHUAN" },
                new RptCriteriaCreditFundTicket { UserName = "QTDND Hòa Vang", Qty = 22, PeriodLabel = "2026-12", DepartmentCode = "QTD_MT", TargetQuota = 25, SlaComplianceRate = 96.0m, AvgProcessMinutes = 32, Status = "VUOT_CHUAN" }
            );
        }
        if (await db.RptCriteriaCreditFundUsers.CountAsync() < 3)
        {
            db.RptCriteriaCreditFundUsers.AddRange(
                new RptCriteriaCreditFundUser { UserName = "QTDND Bình Thạnh", AuthorizeDTimeStart = nowStr, UserCode = "qtd_binhthanh@cskh.vn", DepartmentName = "QTDND Bình Thạnh", ActiveTickets = 11, AvgCsat = 4.70m, Status = "ACTIVE", LogLUDTimeUTC = nowStr },
                new RptCriteriaCreditFundUser { UserName = "QTDND Hòa Vang", AuthorizeDTimeStart = nowStr, UserCode = "qtd_hoavang@cskh.vn", DepartmentName = "QTDND Hòa Vang", ActiveTickets = 9, AvgCsat = 4.92m, Status = "ACTIVE", LogLUDTimeUTC = nowStr }
            );
        }
        if (await db.RptCpnCampaignSummaryCampaignStatuses.CountAsync() < 4)
        {
            db.RptCpnCampaignSummaryCampaignStatuses.AddRange(
                new RptCpnCampaignSummaryCampaignStatus { CampaignCode = "CPN2612003", SrcOrgID = "ORG_DEFAULT", CampaignCustomerStatus = "DONE", QtyCCStatus = 54, ValRateCCStatus = 90.0m },
                new RptCpnCampaignSummaryCampaignStatus { CampaignCode = "CPN2612003", SrcOrgID = "ORG_DEFAULT", CampaignCustomerStatus = "NO_ANSWER", QtyCCStatus = 6, ValRateCCStatus = 10.0m }
            );
        }
        if (await db.RptMissedCalls.CountAsync() < 3)
        {
            db.RptMissedCalls.AddRange(
                new RptMissedCall { CallId = "MISS_2612_02", SrcOrgID = "ORG_DEFAULT", RemoteNumber = "0945667788", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh", CallType = "INBOUND", StartDTime = nowStr, WaitTime = 35, EndReason = "NO_ANSWER" },
                new RptMissedCall { CallId = "MISS_2612_03", SrcOrgID = "ORG_DEFAULT", RemoteNumber = "0886554433", AgentCode = "lan@cskh.vn", AgentName = "Lê Thị Lan", CallType = "INBOUND", StartDTime = nowStr, WaitTime = 19, EndReason = "BUSY" }
            );
        }
        if (await db.RptTicketTypeSyntheses.CountAsync() < 4)
        {
            db.RptTicketTypeSyntheses.AddRange(
                new RptTicketTypeSynthesis { TicketType = "COMPLAINT", TicketTypeName = "Khiếu nại dịch vụ", QtyTotal = 34, QtyOpen = 5, QtyProcessing = 9, QtyClosed = 20, QtyOverdue = 2 },
                new RptTicketTypeSynthesis { TicketType = "INCIDENT", TicketTypeName = "Sự cố kỹ thuật", QtyTotal = 45, QtyOpen = 6, QtyProcessing = 12, QtyClosed = 27, QtyOverdue = 3 },
                new RptTicketTypeSynthesis { TicketType = "BILLING", TicketTypeName = "Hóa đơn / Thanh toán", QtyTotal = 52, QtyOpen = 4, QtyProcessing = 8, QtyClosed = 40, QtyOverdue = 1 }
            );
        }

        foreach (var row in await db.CallCallBizRefs.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CustomerCodeSys)) row.CustomerCodeSys = idx == 0 ? "KH0001" : idx == 1 ? "KH0002" : "KH0005";
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Cửa hàng Minh Anh" : idx == 1 ? "Công ty ABC" : "Công ty TNHH Hoàng Gia";
            if (string.IsNullOrWhiteSpace(row.TicketID)) row.TicketID = idx == 0 ? "ET26120001" : idx == 1 ? "ET26120002" : "ETDEMO260004";
            if (string.IsNullOrWhiteSpace(row.CampaignCode)) row.CampaignCode = idx == 0 ? "CPN2612001" : idx == 1 ? "CPN2612004" : "CPN2612003";
            if (string.IsNullOrWhiteSpace(row.CallDirection)) row.CallDirection = idx == 0 ? "INBOUND" : idx == 1 ? "OUTBOUND" : "INBOUND";
            if (string.IsNullOrWhiteSpace(row.AgentCode)) row.AgentCode = idx == 0 ? "ha@cskh.vn" : idx == 1 ? "minh@cskh.vn" : "lan@cskh.vn";
            if (string.IsNullOrWhiteSpace(row.Remark)) row.Remark = idx == 0 ? "Gắn phiếu hỗ trợ hóa đơn" : idx == 1 ? "Theo dõi phản hồi sau gọi" : "Khách VIP ưu tiên";
        }
        foreach (var row in await db.ConfigEmailNotiCallNoRecords.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CcEmailList)) row.CcEmailList = idx == 0 ? "supervisor@cskh.vn" : idx == 1 ? "it-ops@cskh.vn" : "qa-lead@cskh.vn";
            if (row.ThresholdSeconds == 0) row.ThresholdSeconds = idx == 0 ? 15 : idx == 1 ? 30 : 10;
            if (row.AlertIntervalMinutes == 0) row.AlertIntervalMinutes = idx == 0 ? 60 : idx == 1 ? 30 : 120;
            if (string.IsNullOrWhiteSpace(row.QueueFilter)) row.QueueFilter = idx == 0 ? "ALL_QUEUES" : idx == 1 ? "QUEUE_VIP" : "QUEUE_TECH";
            if (string.IsNullOrWhiteSpace(row.NotifyChannel)) row.NotifyChannel = idx == 0 ? "EMAIL+ZALO" : idx == 1 ? "EMAIL" : "EMAIL+WEBHOOK";
        }
        foreach (var row in await db.ConfigSurveyFormEts.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.FrmSurveyDesc)) row.FrmSurveyDesc = idx == 0 ? "Đo mức độ hài lòng sau khi đóng eTicket" : idx == 1 ? "Khảo sát NPS đa kênh Zalo/Email" : "Đánh giá SLA kỹ thuật";
            if (string.IsNullOrWhiteSpace(row.TriggerStatus)) row.TriggerStatus = idx == 0 ? "SOLVED" : idx == 1 ? "CLOSED" : "SOLVED";
            if (string.IsNullOrWhiteSpace(row.SendChannel)) row.SendChannel = idx == 0 ? "ZALO_ZNS+EMAIL" : idx == 1 ? "EMAIL" : "ZALO_ZNS";
            if (row.DelayMinutes == 0) row.DelayMinutes = idx == 0 ? 5 : idx == 1 ? 15 : 10;
            if (row.ExpireHours == 0) row.ExpireHours = idx == 0 ? 72 : idx == 1 ? 48 : 96;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.CpnCampaignAgents.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ExtensionNo)) row.ExtensionNo = idx == 0 ? "101" : idx == 1 ? "102" : "103";
            if (string.IsNullOrWhiteSpace(row.QueueCode)) row.QueueCode = idx == 0 ? "Q_CSKH_OUT" : idx == 1 ? "Q_TECH_VIP" : "Q_SURVEY";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (row.AssignedQuota == 0) row.AssignedQuota = idx == 0 ? 50 : idx == 1 ? 40 : 60;
            if (row.CompletedCount == 0) row.CompletedCount = idx == 0 ? 42 : idx == 1 ? 35 : 51;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.CtmMapMetaColumnCtmColumns.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ColCaption)) row.ColCaption = idx == 0 ? "Phân hạng khách hàng" : idx == 1 ? "Ngày sinh nhật KH" : "Kênh liên hệ ưu tiên";
            if (string.IsNullOrWhiteSpace(row.ColDataType)) row.ColDataType = idx == 0 ? "TEXT" : idx == 1 ? "DATE" : "SELECT";
            if (row.OrderIdx == 0) row.OrderIdx = idx == 0 ? 1 : idx == 1 ? 2 : 3;
            if (!row.IsRequired && idx == 0) row.IsRequired = true;
            if (string.IsNullOrWhiteSpace(row.Remark)) row.Remark = idx == 0 ? "Ánh xạ trường mở rộng Khách hàng 360" : idx == 1 ? "Hiển thị tại form tiếp nhận eTicket" : "Đồng bộ từ CRM";
        }
        foreach (var row in await db.MstCustomerDefaultTikets.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Khách hàng Vãng lai Tổng đài" : idx == 1 ? "Cửa hàng Minh Anh" : "Khách Portal Tự phục vụ";
            if (string.IsNullOrWhiteSpace(row.DefaultTicketType)) row.DefaultTicketType = idx == 0 ? "SUPPORT" : idx == 1 ? "CONSULT" : "COMPLAINT";
            if (string.IsNullOrWhiteSpace(row.DefaultPriority)) row.DefaultPriority = idx == 0 ? "NORMAL" : idx == 1 ? "HIGH" : "URGENT";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (string.IsNullOrWhiteSpace(row.AgentCode)) row.AgentCode = idx == 0 ? "ha@cskh.vn" : idx == 1 ? "minh@cskh.vn" : "lan@cskh.vn";
            if (string.IsNullOrWhiteSpace(row.ChannelCode)) row.ChannelCode = idx == 0 ? "CALL" : idx == 1 ? "PORTAL" : "ZALO";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.CustomerDynamicFields.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.FieldCode)) row.FieldCode = idx == 0 ? "CF_LOYALTY_TIER" : idx == 1 ? "CF_INDUSTRY" : "CF_ZALO_OA_ID";
            if (string.IsNullOrWhiteSpace(row.FieldCaption)) row.FieldCaption = idx == 0 ? "Hạng hội viên CSKH" : idx == 1 ? "Lĩnh vực kinh doanh" : "Mã liên kết Zalo OA";
            if (string.IsNullOrWhiteSpace(row.FieldDataType)) row.FieldDataType = idx == 0 ? "SELECT" : idx == 1 ? "TEXT" : "TEXT";
            if (string.IsNullOrWhiteSpace(row.FieldGroup)) row.FieldGroup = idx == 0 ? "CHĂM SÓC VIP" : idx == 1 ? "DOANH NGHIỆP" : "OMNICHANNEL";
            if (!row.IsRequired && idx == 0) row.IsRequired = false;
            if (row.OrderIdx == 0) row.OrderIdx = idx == 0 ? 1 : idx == 1 ? 2 : 3;
        }
        foreach (var row in await db.MstCustomerInAreas.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Cửa hàng Minh Anh" : idx == 1 ? "Công ty TNHH Hoàng Gia" : "Chuỗi Nhà thuốc An Khang Phát";
            if (string.IsNullOrWhiteSpace(row.AreaName)) row.AreaName = idx == 0 ? "Miền Bắc — Hà Nội" : idx == 1 ? "Miền Nam — TP.HCM" : "Miền Trung — Đà Nẵng";
            if (string.IsNullOrWhiteSpace(row.ProvinceCode)) row.ProvinceCode = idx == 0 ? "HN" : idx == 1 ? "HCM" : "DN";
            if (string.IsNullOrWhiteSpace(row.AssignedBranchCode)) row.AssignedBranchCode = idx == 0 ? "CN_HANOI" : idx == 1 ? "CN_HCM" : "CN_DANANG";
            if (string.IsNullOrWhiteSpace(row.ServiceTier)) row.ServiceTier = idx == 0 ? "GOLD" : idx == 1 ? "VIP_DIAMOND" : "STANDARD";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.CustomerInCustomerV20s.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PersonName)) row.PersonName = idx == 0 ? "Nguyễn Minh Tuấn" : idx == 1 ? "Trần Thị Hương" : "Lê Quang Huy";
            if (string.IsNullOrWhiteSpace(row.OrgName)) row.OrgName = idx == 0 ? "Công ty TNHH Thương mại Hoàng Gia" : idx == 1 ? "Công ty CP Công nghệ Tân Tiến" : "Công ty CP Logistics Biển Đông";
            if (string.IsNullOrWhiteSpace(row.RelationRole)) row.RelationRole = idx == 0 ? "Kế toán trưởng" : idx == 1 ? "Giám đốc CNTT" : "Trưởng phòng Vận hành";
            if (string.IsNullOrWhiteSpace(row.PhoneNo)) row.PhoneNo = idx == 0 ? "0903456789" : idx == 1 ? "0962334455" : "0938112233";
            if (string.IsNullOrWhiteSpace(row.Email)) row.Email = idx == 0 ? "tuan.ketoan@hoanggia.vn" : idx == 1 ? "huong.it@tantien.com.vn" : "huy.ops@biendonglog.vn";
            if (!row.IsPrimaryContact && idx == 0) row.IsPrimaryContact = true;
        }
        foreach (var row in await db.MstCustomerUserManagers.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Cửa hàng Minh Anh" : idx == 1 ? "Công ty TNHH Hoàng Gia" : "Công ty CP Công nghệ Tân Tiến";
            if (string.IsNullOrWhiteSpace(row.UserNameMng)) row.UserNameMng = idx == 0 ? "Nguyễn Thu Hà" : idx == 1 ? "Trần Văn Minh" : "Lê Thị Lan";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (string.IsNullOrWhiteSpace(row.AssignmentRole)) row.AssignmentRole = idx == 0 ? "PRIMARY_AM" : idx == 1 ? "TECH_LEAD" : "BACKUP_CS";
            if (string.IsNullOrWhiteSpace(row.Remark)) row.Remark = idx == 0 ? "Phụ trách gia hạn & SLA định kỳ" : idx == 1 ? "Hỗ trợ tích hợp API & VoIP" : "Hỗ trợ ngoài giờ";
        }
        foreach (var row in await db.EtMetaColumnDataTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.DisplayFormat)) row.DisplayFormat = idx == 0 ? "plain-text" : idx == 1 ? "#,##0" : "dd/MM/yyyy HH:mm";
            if (row.MaxLength == 0) row.MaxLength = idx == 0 ? 255 : idx == 1 ? 18 : 30;
            if (!row.SupportsFilter && idx == 0) row.SupportsFilter = true;
            if (string.IsNullOrWhiteSpace(row.SampleValue)) row.SampleValue = idx == 0 ? "Hỗ trợ hóa đơn VAT" : idx == 1 ? "1500000" : "2026-12-08 09:00";
        }
        foreach (var row in await db.EtDynamicColumns.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ColCode)) row.ColCode = idx == 0 ? "CF_CONTRACT_NO" : idx == 1 ? "CF_SERIAL_NO" : "CF_DEALER_CODE";
            if (string.IsNullOrWhiteSpace(row.ColCaption)) row.ColCaption = idx == 0 ? "Số hợp đồng liên quan" : idx == 1 ? "Số Serial thiết bị" : "Mã Đại lý phụ trách";
            if (string.IsNullOrWhiteSpace(row.ColDataType)) row.ColDataType = idx == 0 ? "TEXT" : idx == 1 ? "TEXT" : "SELECT";
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Cửa hàng Minh Anh" : idx == 1 ? "Công ty CP Logistics Biển Đông" : "Cửa hàng Điện máy Tuấn Kiệt";
            if (string.IsNullOrWhiteSpace(row.TicketStatus)) row.TicketStatus = idx == 0 ? "OPEN" : idx == 1 ? "PROCESSING" : "ONHOLD";
        }
        foreach (var row in await db.EtMetaColumnOperatorTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.Symbol)) row.Symbol = idx == 0 ? "=" : idx == 1 ? "LIKE" : ">=";
            if (string.IsNullOrWhiteSpace(row.AppliesToTypes)) row.AppliesToTypes = idx == 0 ? "TEXT,NUMBER,DATE" : idx == 1 ? "TEXT" : "NUMBER,DATE";
            if (string.IsNullOrWhiteSpace(row.ExampleExpr)) row.ExampleExpr = idx == 0 ? "TicketStatus = 'OPEN'" : idx == 1 ? "TicketName LIKE '%hóa đơn%'" : "ProcessTime >= 60";
        }
        foreach (var row in await db.EtOptionValues.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ColCode)) row.ColCode = idx == 0 ? "TCF01" : idx == 1 ? "TCF02" : "TCF03";
            if (string.IsNullOrWhiteSpace(row.ColorHex)) row.ColorHex = idx == 0 ? "#0F766E" : idx == 1 ? "#D97706" : "#DC2626";
            if (!row.IsDefault && idx == 0) row.IsDefault = true;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
            if (string.IsNullOrWhiteSpace(row.LogLUBy)) row.LogLUBy = idx == 0 ? "system" : idx == 1 ? "ha@cskh.vn" : "admin@cskh.vn";
        }
        foreach (var row in await db.EtTicketOrgs.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.TicketName)) row.TicketName = idx == 0 ? "Lỗi xuất hóa đơn PDF" : idx == 1 ? "Lỗi đồng bộ ghi âm VoIP" : "Hỗ trợ kích hoạt HSM";
            if (string.IsNullOrWhiteSpace(row.OrgRole)) row.OrgRole = idx == 0 ? "OWNER" : idx == 1 ? "COORDINATOR" : "ESCALATED_L2";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (string.IsNullOrWhiteSpace(row.HandlerAgentCode)) row.HandlerAgentCode = idx == 0 ? "ha@cskh.vn" : idx == 1 ? "minh@cskh.vn" : "lan@cskh.vn";
            if (string.IsNullOrWhiteSpace(row.CoordStatus)) row.CoordStatus = idx == 0 ? "PROCESSING" : idx == 1 ? "PENDING" : "SOLVED";
            if (string.IsNullOrWhiteSpace(row.Remark)) row.Remark = idx == 0 ? "Đầu mối tiếp nhận chính" : idx == 1 ? "Chuyển kỹ thuật kiểm tra SIP" : "Đã xác nhận hoàn tất";
        }
        foreach (var row in await db.IGossOrgCalls.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.SipDomain)) row.SipDomain = idx == 0 ? "sip-hn.vinacore.vn" : idx == 1 ? "sip-hcm.vinacore.vn" : "sip-dn.vinacore.vn";
            if (string.IsNullOrWhiteSpace(row.TrunkCode)) row.TrunkCode = idx == 0 ? "TRUNK_VNPT_01" : idx == 1 ? "TRUNK_VIETTEL_02" : "TRUNK_FPT_03";
            if (string.IsNullOrWhiteSpace(row.HotlineNumber)) row.HotlineNumber = idx == 0 ? "19001000" : idx == 1 ? "19002026" : "02473008899";
            if (row.MaxConcurrentCalls == 0) row.MaxConcurrentCalls = idx == 0 ? 60 : idx == 1 ? 120 : 30;
            if (row.RecordingRetentionDays == 0) row.RecordingRetentionDays = idx == 0 ? 365 : idx == 1 ? 180 : 90;
            if (string.IsNullOrWhiteSpace(row.RegionCode)) row.RegionCode = idx == 0 ? "MIEN_BAC" : idx == 1 ? "MIEN_NAM" : "MIEN_TRUNG";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.MstImagePrivateConfigs.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.StorageProvider)) row.StorageProvider = idx == 0 ? "MINIO_PRIVATE_S3" : idx == 1 ? "LOCAL_VAULT" : "AZURE_BLOB";
            if (string.IsNullOrWhiteSpace(row.PrivateBucketName)) row.PrivateBucketName = idx == 0 ? "skycs-private-media" : idx == 1 ? "skycs-cskh-attachments" : "skycs-warranty-img";
            if (row.MaxFileSizeMb == 0) row.MaxFileSizeMb = idx == 0 ? 15 : idx == 1 ? 10 : 25;
            if (string.IsNullOrWhiteSpace(row.AllowedExtensions)) row.AllowedExtensions = idx == 0 ? "jpg,png,webp,pdf" : idx == 1 ? "jpg,png,pdf,xlsx" : "jpg,png,mp4";
            if (!row.WatermarkEnabled && idx == 0) row.WatermarkEnabled = true;
            if (row.RetentionDays == 0) row.RetentionDays = idx == 0 ? 730 : idx == 1 ? 365 : 180;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.InosMstBizFields.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.IndustryGroup)) row.IndustryGroup = idx == 0 ? "THƯƠNG MẠI & BÁN LẺ" : idx == 1 ? "CÔNG NGHỆ & PHẦN MỀM" : "DƯỢC PHẨM & Y TẾ";
            if (string.IsNullOrWhiteSpace(row.DefaultSlaTier)) row.DefaultSlaTier = idx == 0 ? "SLA_STANDARD" : idx == 1 ? "SLA_VIP" : "SLA_URGENT";
            if (row.PriorityWeight == 0) row.PriorityWeight = idx == 0 ? 2 : idx == 1 ? 3 : 3;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Khối bán lẻ, chuỗi cửa hàng & TMĐT" : idx == 1 ? "Doanh nghiệp công nghệ, tích hợp ERP/API" : "Phòng khám, nhà thuốc & thiết bị y tế";
        }
        foreach (var row in await db.MstSvInosPackages.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PackageName)) row.PackageName = idx == 0 ? "SkyCS Enterprise 360°" : idx == 1 ? "SkyCS Contact Center Pro" : "SkyCS OmniChannel Starter";
            if (row.MaxAgents == 0) row.MaxAgents = idx == 0 ? 50 : idx == 1 ? 25 : 10;
            if (row.MonthlyFeeVnd == 0) row.MonthlyFeeVnd = idx == 0 ? 4500000m : idx == 1 ? 2800000m : 1200000m;
            if (string.IsNullOrWhiteSpace(row.EffectiveDate)) row.EffectiveDate = idx == 0 ? "2026-01-01" : idx == 1 ? "2026-06-01" : "2026-09-01";
            if (string.IsNullOrWhiteSpace(row.ExpiredDate)) row.ExpiredDate = idx == 0 ? "2027-01-01" : idx == 1 ? "2027-06-01" : "2027-09-01";
        }
        foreach (var row in await db.KbPostCategories.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PostTitle)) row.PostTitle = idx == 0 ? "Quy trình lập biên bản điều chỉnh hóa đơn" : idx == 1 ? "Cấu hình SLA theo hạng khách hàng" : "Khắc phục lỗi WebRTC tổng đài";
            if (row.OrderIdx == 0) row.OrderIdx = idx == 0 ? 1 : idx == 1 ? 2 : 3;
            if (!row.IsPrimary && idx == 0) row.IsPrimary = true;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.KbPostShareTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PostTitle)) row.PostTitle = idx == 0 ? "Hướng dẫn tra cứu hóa đơn điện tử" : idx == 1 ? "Quy định phân cấp khiếu nại URGENT" : "Đăng ký mẫu Zalo ZNS";
            if (string.IsNullOrWhiteSpace(row.VisibilityScope)) row.VisibilityScope = idx == 0 ? "PUBLIC_PORTAL" : idx == 1 ? "INTERNAL_AGENT" : "DEALER_ONLY";
            if (string.IsNullOrWhiteSpace(row.TargetDepartments)) row.TargetDepartments = idx == 0 ? "ALL" : idx == 1 ? "CSKH,TECH" : "VIP,CSKH";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.MstManageNotifies.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UserEmail)) row.UserEmail = idx == 0 ? "ha@cskh.vn" : idx == 1 ? "minh@cskh.vn" : "lan@cskh.vn";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (string.IsNullOrWhiteSpace(row.NotifyChannels)) row.NotifyChannels = idx == 0 ? "WEB+EMAIL+ZALO" : idx == 1 ? "WEB+EMAIL" : "WEB+SMS";
            if (!row.ReceiveSlaBreach && idx == 0) row.ReceiveSlaBreach = true;
            if (!row.ReceiveMissedCall && idx == 0) row.ReceiveMissedCall = true;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.MstAttributes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.DataType)) row.DataType = idx == 0 ? "TEXT" : idx == 1 ? "NUMBER" : "SELECT";
            if (string.IsNullOrWhiteSpace(row.UnitOfMeasure)) row.UnitOfMeasure = idx == 0 ? "Màu" : idx == 1 ? "Tháng" : "Kênh";
            if (!row.IsVariantAxis && idx == 0) row.IsVariantAxis = true;
            if (!row.IsWarrantyRelevant && idx == 0) row.IsWarrantyRelevant = false;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Thuộc tính nhận diện phiên bản sản phẩm" : idx == 1 ? "Thời hạn bảo hành tiêu chuẩn" : "Chuẩn kết nối hỗ trợ kỹ thuật";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.MstBizTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ModuleScope)) row.ModuleScope = idx == 0 ? "ETICKET_V20" : idx == 1 ? "CAMPAIGN_OUTREACH" : "OMNI_ZALO";
            if (string.IsNullOrWhiteSpace(row.DefaultWorkflowCode)) row.DefaultWorkflowCode = idx == 0 ? "WF_ET_STANDARD" : idx == 1 ? "WF_CPN_CALL" : "WF_ZNS_SURVEY";
            if (!row.SlaEnabled && idx == 0) row.SlaEnabled = true;
            if (row.SortOrder == 0) row.SortOrder = idx == 0 ? 1 : idx == 1 ? 2 : 3;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Luồng tiếp nhận và xử lý phiếu eTicket đa kênh" : idx == 1 ? "Luồng gọi ra và khảo sát CSAT chiến dịch" : "Luồng đồng bộ tin nhắn Zalo OA";
        }
        foreach (var row in await db.MstBulletinTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PriorityLevel)) row.PriorityLevel = idx == 0 ? "URGENT" : idx == 1 ? "NORMAL" : "HIGH";
            if (string.IsNullOrWhiteSpace(row.TargetAudience)) row.TargetAudience = idx == 0 ? "ALL_AGENTS" : idx == 1 ? "SUPERVISORS" : "DEALERS";
            if (!row.RequireAck && idx == 0) row.RequireAck = true;
            if (row.RetentionDays == 0) row.RetentionDays = idx == 0 ? 180 : idx == 1 ? 90 : 365;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Thông báo sự cố tổng đài hoặc bảo trì khẩn cấp" : idx == 1 ? "Cập nhật chính sách CSKH & KB nội bộ" : "Thông báo chính sách bảo hành đại lý";
        }
        foreach (var row in await db.MstChannelTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CategoryGroup)) row.CategoryGroup = idx == 0 ? "VOICE" : idx == 1 ? "MESSAGING" : "EMAIL_WEB";
            if (row.SlaFirstResponseMin == 0) row.SlaFirstResponseMin = idx == 0 ? 5 : idx == 1 ? 15 : 60;
            if (!row.SupportsAttachment && idx == 0) row.SupportsAttachment = false;
            if (string.IsNullOrWhiteSpace(row.WebhookEndpoint)) row.WebhookEndpoint = idx == 0 ? "/api/v1/cti/inbound-call" : idx == 1 ? "/api/v1/zalo/webhook" : "/api/v1/wh-mail-supplier";
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Kênh tổng đài thoại VoIP/WebRTC ghi âm" : idx == 1 ? "Kênh Zalo OA & Facebook Messenger" : "Kênh Email & Cổng hỗ trợ Portal";
        }
        foreach (var row in await db.MstCountries.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.IsoAlpha3)) row.IsoAlpha3 = idx == 0 ? "VNM" : idx == 1 ? "JPN" : "USA";
            if (string.IsNullOrWhiteSpace(row.DialCode)) row.DialCode = idx == 0 ? "+84" : idx == 1 ? "+81" : "+1";
            if (string.IsNullOrWhiteSpace(row.CurrencyCode)) row.CurrencyCode = idx == 0 ? "VND" : idx == 1 ? "JPY" : "USD";
            if (string.IsNullOrWhiteSpace(row.TimeZoneOffset)) row.TimeZoneOffset = idx == 0 ? "UTC+07:00" : idx == 1 ? "UTC+09:00" : "UTC-05:00";
            if (string.IsNullOrWhiteSpace(row.LanguageCode)) row.LanguageCode = idx == 0 ? "vi" : idx == 1 ? "ja" : "en";
        }
        foreach (var row in await db.MstCustomerNntTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.TaxGroupCode)) row.TaxGroupCode = idx == 0 ? "DN_VAT" : idx == 1 ? "HKD_KHOAN" : "CA_NHAN";
            if (!row.InvoiceRequired && idx == 0) row.InvoiceRequired = true;
            if (row.DefaultPaymentTermDays == 0) row.DefaultPaymentTermDays = idx == 0 ? 30 : idx == 1 ? 15 : 0;
            if (row.CreditLimitVnd == 0) row.CreditLimitVnd = idx == 0 ? 200000000m : idx == 1 ? 50000000m : 0m;
        }
        foreach (var row in await db.MstDistricts.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ProvinceName)) row.ProvinceName = idx == 0 ? "Thành phố Hà Nội" : idx == 1 ? "Thành phố Hồ Chí Minh" : "Thành phố Đà Nẵng";
            if (string.IsNullOrWhiteSpace(row.PostalCode)) row.PostalCode = idx == 0 ? "100000" : idx == 1 ? "700000" : "550000";
            if (string.IsNullOrWhiteSpace(row.RegionCode)) row.RegionCode = idx == 0 ? "MIEN_BAC" : idx == 1 ? "MIEN_NAM" : "MIEN_TRUNG";
            if (string.IsNullOrWhiteSpace(row.SlaZoneTier)) row.SlaZoneTier = idx == 0 ? "NOI_THANH_2H" : idx == 1 ? "NOI_THANH_2H" : "TRUNG_TAM_4H";
            if (string.IsNullOrWhiteSpace(row.ServiceHubCode)) row.ServiceHubCode = idx == 0 ? "HUB_HN_01" : idx == 1 ? "HUB_HCM_01" : "HUB_DN_01";
        }
        foreach (var row in await db.MstFunds.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.OrganName)) row.OrganName = idx == 0 ? "Trung tâm CSKH Hà Nội" : idx == 1 ? "Chi nhánh TP.HCM" : "Khối Bảo hành Toàn quốc";
            if (string.IsNullOrWhiteSpace(row.CurrencyCode)) row.CurrencyCode = idx == 0 ? "VND" : idx == 1 ? "VND" : "VND";
            if (string.IsNullOrWhiteSpace(row.BankName)) row.BankName = idx == 0 ? "Vietcombank Sở Giao Dịch" : idx == 1 ? "Techcombank TP.HCM" : "BIDV Cầu Giấy";
            if (string.IsNullOrWhiteSpace(row.BankAccountNo)) row.BankAccountNo = idx == 0 ? "0011009988776" : idx == 1 ? "1903344556677" : "2151000889900";
            if (row.DailyQuotaVnd == 0) row.DailyQuotaVnd = idx == 0 ? 50000000m : idx == 1 ? 30000000m : 20000000m;
        }
        foreach (var row in await db.MstGovIdTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CountryCode)) row.CountryCode = idx == 0 ? "VN" : idx == 1 ? "VN" : "ALL";
            if (row.MinLength == 0) row.MinLength = idx == 0 ? 12 : idx == 1 ? 8 : 10;
            if (row.MaxLength == 0) row.MaxLength = idx == 0 ? 12 : idx == 1 ? 12 : 14;
            if (string.IsNullOrWhiteSpace(row.RegexPattern)) row.RegexPattern = idx == 0 ? "^\\d{12}$" : idx == 1 ? "^[A-Z]\\d{7,8}$" : "^\\d{10}(-\\d{3})?$";
        }
        foreach (var row in await db.MstNntTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.TaxScaleTier)) row.TaxScaleTier = idx == 0 ? "ENTERPRISE" : idx == 1 ? "SME" : "DEALER_BRANCH";
            if (!row.RequireTaxCode && idx == 0) row.RequireTaxCode = true;
            if (!row.SupportMultiBranch && idx == 0) row.SupportMultiBranch = true;
            if (string.IsNullOrWhiteSpace(row.DefaultSlaLevel)) row.DefaultSlaLevel = idx == 0 ? "A" : idx == 1 ? "B" : "A";
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Doanh nghiệp trụ sở chính đa điểm bán" : idx == 1 ? "Hộ kinh doanh & Doanh nghiệp vừa" : "Đại lý ủy quyền dịch vụ";
        }
        foreach (var row in await db.MstOas.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.OaType)) row.OaType = idx == 0 ? "ZALO_OA_GOLD" : idx == 1 ? "FACEBOOK_PAGE" : "ZALO_ZNS_APP";
            if (string.IsNullOrWhiteSpace(row.AppId)) row.AppId = idx == 0 ? "APP_ZALO_2026_01" : idx == 1 ? "FB_APP_889900" : "ZNS_APP_2026_02";
            if (row.FollowerCount == 0) row.FollowerCount = idx == 0 ? 24850 : idx == 1 ? 18400 : 9200;
            if (row.ZnsTemplateCount == 0) row.ZnsTemplateCount = idx == 0 ? 14 : idx == 1 ? 0 : 8;
            if (string.IsNullOrWhiteSpace(row.WebhookStatus)) row.WebhookStatus = idx == 0 ? "CONNECTED" : idx == 1 ? "CONNECTED" : "CONNECTED";
        }
        foreach (var row in await db.MstParamPrivates.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ParamGroup)) row.ParamGroup = idx == 0 ? "SLA_ENGINE" : idx == 1 ? "CALL_CENTER" : "OMNI_ZALO";
            if (string.IsNullOrWhiteSpace(row.DataType)) row.DataType = idx == 0 ? "NUMBER" : idx == 1 ? "STRING" : "BOOLEAN";
            if (string.IsNullOrWhiteSpace(row.DefaultValue)) row.DefaultValue = idx == 0 ? "75" : idx == 1 ? "19001000" : "true";
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Ngưỡng % cảnh báo sớm SLA (WARN_75)" : idx == 1 ? "Đầu số Hotline tổng đài gọi ra mặc định" : "Tự động mở eTicket khi có cuộc gọi nhỡ";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.MstParamSubmissFormTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ChannelScope)) row.ChannelScope = idx == 0 ? "ALL_CHANNELS" : idx == 1 ? "ZALO_ZNS" : "EMAIL_HTML";
            if (!row.SupportDynamicToken && idx == 0) row.SupportDynamicToken = true;
            if (row.MaxVariables == 0) row.MaxVariables = idx == 0 ? 15 : idx == 1 ? 8 : 20;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Biến chung khách hàng & mã phiếu eTicket" : idx == 1 ? "Biến chuẩn hóa kiểm duyệt Zalo ZNS" : "Biến chữ ký chuyên viên & SLA";
        }
        foreach (var row in await db.MstPartnerTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.TierCode)) row.TierCode = idx == 0 ? "TIER_PLATINUM" : idx == 1 ? "TIER_GOLD" : "TIER_SILVER";
            if (string.IsNullOrWhiteSpace(row.SlaSupportPriority)) row.SlaSupportPriority = idx == 0 ? "URGENT" : idx == 1 ? "HIGH" : "NORMAL";
            if (row.CommissionRatePct == 0) row.CommissionRatePct = idx == 0 ? 12.5m : idx == 1 ? 8.0m : 5.0m;
            if (string.IsNullOrWhiteSpace(row.WarrantyScope)) row.WarrantyScope = idx == 0 ? "TOAN_QUOC_3S" : idx == 1 ? "KHU_VUC" : "TIEU_CHUAN";
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Đại lý ủy quyền chính hãng 3S" : idx == 1 ? "Trung tâm bảo hành liên kết vùng" : "Nhà cung cấp thiết bị & linh kiện";
        }
        foreach (var row in await db.MstPaymentMethods.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PmtMethodType)) row.PmtMethodType = idx == 0 ? "BANK_TRANSFER" : idx == 1 ? "E_WALLET" : "CARD_GATEWAY";
            if (string.IsNullOrWhiteSpace(row.IntegrationGateway)) row.IntegrationGateway = idx == 0 ? "VIETQR_NAPAS" : idx == 1 ? "VNPAY_QR" : "MOMO_BUSINESS";
            if (row.FeePercent == 0) row.FeePercent = idx == 0 ? 0.0m : idx == 1 ? 1.1m : 1.5m;
            if (row.SettlementDays == 0) row.SettlementDays = idx == 0 ? 0 : idx == 1 ? 1 : 2;
            if (!row.SupportRefund && idx == 0) row.SupportRefund = true;
        }
        foreach (var row in await db.MstPmtMethodTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CategoryGroup)) row.CategoryGroup = idx == 0 ? "ONLINE" : idx == 1 ? "OFFLINE" : "INSTALLMENT";
            if (!row.IsInstantConfirm && idx == 0) row.IsInstantConfirm = true;
            if (!row.RequiresWebhook && idx == 0) row.RequiresWebhook = true;
            if (string.IsNullOrWhiteSpace(row.CurrencySupported)) row.CurrencySupported = idx == 0 ? "VND" : idx == 1 ? "VND,USD" : "VND";
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Cổng thanh toán trực tuyến QR/Thẻ" : idx == 1 ? "Chuyển khoản ngân hàng & thu hộ COD" : "Thanh toán định kỳ theo hợp đồng";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.MstProductTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CategoryGroup)) row.CategoryGroup = idx == 0 ? "PHAN_MEM_SAAS" : idx == 1 ? "PHAN_CUNG" : "DICH_VU_BAO_HANH";
            if (!row.TrackSerialNo && idx == 0) row.TrackSerialNo = false;
            if (row.DefaultWarrantyMonths == 0) row.DefaultWarrantyMonths = idx == 0 ? 12 : idx == 1 ? 24 : 6;
            if (row.DefaultVatRate == 0) row.DefaultVatRate = idx == 0 ? 0m : idx == 1 ? 8m : 10m;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Gói bản quyền phần mềm CSKH & Hóa đơn" : idx == 1 ? "Thiết bị máy in, đầu đọc mã vạch, tổng đài" : "Gói bảo trì, nâng cấp & đào tạo";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.MstSvImprvItemTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (row.WeightPercent == 0) row.WeightPercent = idx == 0 ? 20m : idx == 1 ? 40m : 40m;
            if (row.MaxScore == 0) row.MaxScore = idx == 0 ? 10m : idx == 1 ? 10m : 10m;
            if (string.IsNullOrWhiteSpace(row.EvaluationScope)) row.EvaluationScope = idx == 0 ? "INBOUND+OUTBOUND" : idx == 1 ? "INBOUND" : "COMPLAINT_CALL";
            if (row.AutoAlertThreshold == 0) row.AutoAlertThreshold = idx == 0 ? 7m : idx == 1 ? 6m : 8m;
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Chuẩn chào hỏi & xác minh thông tin khách hàng" : idx == 1 ? "Kỹ năng lắng nghe và giải quyết vấn đề FCR" : "Tuân thủ cam kết SLA và tạm biệt";
        }
        foreach (var row in await db.MstSysConfigs.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.DefaultLanguage)) row.DefaultLanguage = idx == 0 ? "vi-VN" : idx == 1 ? "vi-VN" : "en-US";
            if (string.IsNullOrWhiteSpace(row.SlaTimeZone)) row.SlaTimeZone = idx == 0 ? "Asia/Ho_Chi_Minh" : idx == 1 ? "Asia/Ho_Chi_Minh" : "UTC+07:00";
            if (row.MaxAttachSizeMb == 0) row.MaxAttachSizeMb = idx == 0 ? 20 : idx == 1 ? 25 : 15;
            if (!row.AutoCreateTicketFromCall && idx == 0) row.AutoCreateTicketFromCall = true;
            if (!row.AutoSendCsatOnSolved && idx == 0) row.AutoSendCsatOnSolved = true;
        }
        foreach (var row in await db.MstUnits.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UnitGroup)) row.UnitGroup = idx == 0 ? "SERVICE_TIME" : idx == 1 ? "QUANTITY" : "LICENSE_SEAT";
            if (row.ConversionFactor == 0) row.ConversionFactor = idx == 0 ? 1m : idx == 1 ? 12m : 1m;
            if (row.DecimalPlaces == 0) row.DecimalPlaces = idx == 0 ? 0 : idx == 1 ? 2 : 0;
            if (!row.IsBaseUnit && idx == 0) row.IsBaseUnit = true;
        }
        foreach (var row in await db.MstSvOrgInNetworks.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.OrgName)) row.OrgName = idx == 0 ? "Trung tâm CSKH Hà Nội" : idx == 1 ? "Chi nhánh CSKH TP.HCM" : "Trạm Bảo hành Đà Nẵng";
            if (string.IsNullOrWhiteSpace(row.ProvinceCode)) row.ProvinceCode = idx == 0 ? "HN" : idx == 1 ? "HCM" : "DN";
            if (string.IsNullOrWhiteSpace(row.PhoneNo)) row.PhoneNo = idx == 0 ? "02473001122" : idx == 1 ? "02873003344" : "02367300556";
            if (string.IsNullOrWhiteSpace(row.TierLevel)) row.TierLevel = idx == 0 ? "HQ" : idx == 1 ? "REGION_SOUTH" : "REGION_CENTRAL";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.MapNetworkSysOutSides.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.SysOSName)) row.SysOSName = idx == 0 ? "Cổng Hóa đơn Điện tử Qinvoice" : idx == 1 ? "Hệ thống ERP Kế toán" : "Cổng Bảo hành Đại lý DMS";
            if (string.IsNullOrWhiteSpace(row.IntegrationType)) row.IntegrationType = idx == 0 ? "REST_WEBHOOK" : idx == 1 ? "OAUTH2_SYNC" : "REST_API";
            if (string.IsNullOrWhiteSpace(row.BaseEndpointUrl)) row.BaseEndpointUrl = idx == 0 ? "https://api-qinvoice.internal/v1" : idx == 1 ? "https://erp-sync.internal/api" : "https://dms-gateway.internal/v2";
            if (string.IsNullOrWhiteSpace(row.SyncDirection)) row.SyncDirection = idx == 0 ? "BIDIRECTIONAL" : idx == 1 ? "OUTBOUND" : "INBOUND";
            if (row.RetryMaxCount == 0) row.RetryMaxCount = idx == 0 ? 3 : idx == 1 ? 5 : 3;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.MapUserInNotifyTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UserName)) row.UserName = idx == 0 ? "Nguyễn Thu Hà" : idx == 1 ? "Trần Văn Minh" : "Lê Thị Lan";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (!row.ChannelEmail && idx == 0) row.ChannelEmail = true;
            if (!row.ChannelZalo && idx == 0) row.ChannelZalo = true;
            if (!row.ChannelWebPush && idx == 0) row.ChannelWebPush = true;
            if (string.IsNullOrWhiteSpace(row.PriorityFilter)) row.PriorityFilter = idx == 0 ? "ALL" : idx == 1 ? "HIGH_URGENT" : "URGENT_ONLY";
        }
        foreach (var row in await db.OrgCallConfigs.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.SipServerHost)) row.SipServerHost = idx == 0 ? "wss://webrtc-hn.vinacore.vn" : idx == 1 ? "wss://webrtc-hcm.vinacore.vn" : "wss://webrtc-dn.vinacore.vn";
            if (string.IsNullOrWhiteSpace(row.HotlineOut)) row.HotlineOut = idx == 0 ? "19001000" : idx == 1 ? "19002026" : "02367300556";
            if (!row.AutoRecord && idx == 0) row.AutoRecord = true;
            if (!row.AutoPopupTicket && idx == 0) row.AutoPopupTicket = true;
            if (row.MaxWaitSeconds == 0) row.MaxWaitSeconds = idx == 0 ? 45 : idx == 1 ? 60 : 30;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.OsInosOrgSolutions.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.SolutionName)) row.SolutionName = idx == 0 ? "SkyCS Contact Center 360°" : idx == 1 ? "SkyCS OmniChannel Zalo/FB" : "SkyCS BI & SLA Analytics";
            if (string.IsNullOrWhiteSpace(row.LicenseTier)) row.LicenseTier = idx == 0 ? "ENTERPRISE" : idx == 1 ? "PRO" : "STANDARD";
            if (row.SeatQuota == 0) row.SeatQuota = idx == 0 ? 50 : idx == 1 ? 30 : 15;
            if (string.IsNullOrWhiteSpace(row.ExpiredDTimeUTC)) row.ExpiredDTimeUTC = idx == 0 ? "2027-12-31 23:59:59" : idx == 1 ? "2027-06-30 23:59:59" : "2027-03-31 23:59:59";
        }
        foreach (var row in await db.OsInosUserLicenses.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UserName)) row.UserName = idx == 0 ? "Nguyễn Thu Hà" : idx == 1 ? "Trần Văn Minh" : "Lê Thị Lan";
            if (string.IsNullOrWhiteSpace(row.RoleLevel)) row.RoleLevel = idx == 0 ? "SUPERVISOR" : idx == 1 ? "TECH_AGENT" : "AGENT";
            if (row.AssignedModulesCount == 0) row.AssignedModulesCount = idx == 0 ? 12 : idx == 1 ? 8 : 6;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.GrantedDTimeUTC)) row.GrantedDTimeUTC = idx == 0 ? "2026-01-15 09:00:00" : idx == 1 ? "2026-02-01 09:00:00" : "2026-03-10 09:00:00";
            if (string.IsNullOrWhiteSpace(row.ExpiredDTimeUTC)) row.ExpiredDTimeUTC = idx == 0 ? "2027-12-31 23:59:59" : idx == 1 ? "2027-12-31 23:59:59" : "2027-12-31 23:59:59";
        }
        foreach (var row in await db.PrdAttributes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ProductName)) row.ProductName = idx == 0 ? "Gói SkyCS Contact Center 360" : idx == 1 ? "Thiết bị VoIP IP-Phone X5" : "Gói Tích hợp Zalo OA + ZNS";
            if (string.IsNullOrWhiteSpace(row.AttributeName)) row.AttributeName = idx == 0 ? "Thời hạn bảo hành" : idx == 1 ? "Chuẩn kết nối VoIP" : "Hỗ trợ đa kênh";
            if (string.IsNullOrWhiteSpace(row.UnitOfMeasure)) row.UnitOfMeasure = idx == 0 ? "Tháng" : idx == 1 ? "Giao thức" : "Kênh";
            if (row.OrderIdx == 0) row.OrderIdx = idx == 0 ? 1 : idx == 1 ? 2 : 3;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.RptSvSysAccesses.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.GroupName)) row.GroupName = idx == 0 ? "Quản trị Báo cáo BI" : idx == 1 ? "Trưởng ca Tổng đài" : "Kiểm soát chất lượng QA";
            if (string.IsNullOrWhiteSpace(row.ObjectName)) row.ObjectName = idx == 0 ? "Báo cáo KPI/SLA eTicket" : idx == 1 ? "Báo cáo Lịch sử Cuộc gọi" : "Báo cáo Khảo sát CSAT/NPS";
            if (!row.CanView && idx == 0) row.CanView = true;
            if (!row.CanExportExcel && idx == 0) row.CanExportExcel = true;
            if (string.IsNullOrWhiteSpace(row.DataScope)) row.DataScope = idx == 0 ? "ALL_ORG" : idx == 1 ? "DEPARTMENT" : "TEAM";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.RptSvSysGroups.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.GroupDesc)) row.GroupDesc = idx == 0 ? "Toàn quyền xem và xuất 34 báo cáo BI & SLA" : idx == 1 ? "Xem báo cáo hiệu suất tổng đài và Agent" : "Xem báo cáo khảo sát CSAT & cứu hộ Detractor";
            if (row.MemberCount == 0) row.MemberCount = idx == 0 ? 3 : idx == 1 ? 5 : 4;
            if (row.ReportCount == 0) row.ReportCount = idx == 0 ? 35 : idx == 1 ? 18 : 12;
            if (string.IsNullOrWhiteSpace(row.DataScope)) row.DataScope = idx == 0 ? "TOAN_HE_THONG" : idx == 1 ? "PHONG_CSKH" : "TO_QA";
        }
        foreach (var row in await db.SeqCommons.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.SequenceName)) row.SequenceName = idx == 0 ? "Sinh mã phiếu hỗ trợ eTicket" : idx == 1 ? "Sinh mã Khách hàng 360°" : "Sinh mã Chiến dịch CSKH";
            if (string.IsNullOrWhiteSpace(row.ResetPeriod)) row.ResetPeriod = idx == 0 ? "MONTHLY" : idx == 1 ? "YEARLY" : "NEVER";
            if (row.PaddingLength == 0) row.PaddingLength = idx == 0 ? 6 : idx == 1 ? 5 : 4;
            if (string.IsNullOrWhiteSpace(row.LastGeneratedCode)) row.LastGeneratedCode = idx == 0 ? "ET26-000010" : idx == 1 ? "KH-00100" : "CPN26-0006";
            if (string.IsNullOrWhiteSpace(row.ModuleScope)) row.ModuleScope = idx == 0 ? "ETICKET" : idx == 1 ? "CUSTOMER" : "CAMPAIGN";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.SeqMsgIds.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ChannelCode)) row.ChannelCode = idx == 0 ? "ZALO_OA" : idx == 1 ? "FACEBOOK_PAGE" : "OMNI_CHAT";
            if (string.IsNullOrWhiteSpace(row.OaId)) row.OaId = idx == 0 ? "OA_VINACORE_01" : idx == 1 ? "FB_VINACORE_01" : "CHAT_PORTAL";
            if (row.DailyCount == 0) row.DailyCount = idx == 0 ? 342 : idx == 1 ? 185 : 96;
            if (row.RetryQueueSize == 0) row.RetryQueueSize = idx == 0 ? 0 : idx == 1 ? 1 : 0;
            if (string.IsNullOrWhiteSpace(row.Status)) row.Status = idx == 0 ? "ACTIVE" : idx == 1 ? "ACTIVE" : "ACTIVE";
        }
        foreach (var row in await db.MstSlaCustomerGroupCns.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CustomerGrpName)) row.CustomerGrpName = idx == 0 ? "Khách hàng Doanh nghiệp VIP" : idx == 1 ? "Đại lý chiến lược 3S" : "Khách hàng Tiêu chuẩn";
            if (string.IsNullOrWhiteSpace(row.SLALevel)) row.SLALevel = idx == 0 ? "A" : idx == 1 ? "A" : "B";
            if (row.FirstResponseMin == 0) row.FirstResponseMin = idx == 0 ? 15 : idx == 1 ? 30 : 60;
            if (row.ResolutionMin == 0) row.ResolutionMin = idx == 0 ? 120 : idx == 1 ? 240 : 480;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
            if (string.IsNullOrWhiteSpace(row.Remark)) row.Remark = idx == 0 ? "Ưu tiên xử lý ngay cả cuối tuần" : idx == 1 ? "Chuyển thẳng Tổ VIP nếu quá 75% SLA" : "Áp dụng giờ hành chính chuẩn";
        }
        foreach (var row in await db.MstSlaTicketCustomTypes.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.TicketCustomTypeName)) row.TicketCustomTypeName = idx == 0 ? "Sự cố xuất hóa đơn hàng loạt" : idx == 1 ? "Khiếu nại chất lượng cuộc gọi" : "Yêu cầu bảo hành thiết bị";
            if (string.IsNullOrWhiteSpace(row.SLALevel)) row.SLALevel = idx == 0 ? "A" : idx == 1 ? "A" : "B";
            if (row.FirstResponseMin == 0) row.FirstResponseMin = idx == 0 ? 15 : idx == 1 ? 20 : 60;
            if (row.ResolutionMin == 0) row.ResolutionMin = idx == 0 ? 120 : idx == 1 ? 180 : 480;
            if (string.IsNullOrWhiteSpace(row.BusinessHourMode)) row.BusinessHourMode = idx == 0 ? "24X7_CRITICAL" : idx == 1 ? "OFFICE_MON_SAT" : "OFFICE_MON_FRI";
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.SysAbilityViewCalls.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.GroupName)) row.GroupName = idx == 0 ? "Quản trị & Giám sát Tổng đài" : idx == 1 ? "Trưởng ca CSKH" : "Chuyên viên Tổng đài";
            if (!row.CanListenRecording && idx == 0) row.CanListenRecording = true;
            if (!row.CanDownloadRecording && idx == 0) row.CanDownloadRecording = true;
            if (!row.CanMonitorLive && idx == 0) row.CanMonitorLive = true;
        }
        foreach (var row in await db.SysAccesses.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.GroupName)) row.GroupName = idx == 0 ? "Quản trị Hệ thống" : idx == 1 ? "Trưởng nhóm CSKH" : "Chuyên viên Hỗ trợ";
            if (string.IsNullOrWhiteSpace(row.ObjectName)) row.ObjectName = idx == 0 ? "Quản lý Phiếu eTicket" : idx == 1 ? "Khách hàng 360°" : "Trung tâm Báo cáo BI";
            if (string.IsNullOrWhiteSpace(row.ModuleCode)) row.ModuleCode = idx == 0 ? "ETICKET" : idx == 1 ? "CUSTOMER" : "REPORT";
            if (!row.CanView && idx == 0) row.CanView = true;
            if (!row.CanCreate && idx == 0) row.CanCreate = true;
            if (!row.CanUpdate && idx == 0) row.CanUpdate = true;
            if (!row.CanExport && idx == 0) row.CanExport = true;
        }
        foreach (var row in await db.SysGroups.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.GroupType)) row.GroupType = idx == 0 ? "ADMIN_SYSTEM" : idx == 1 ? "CSKH_SUPERVISOR" : "CSKH_AGENT";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "IT_OPS" : idx == 1 ? "CSKH" : "TECH";
            if (string.IsNullOrWhiteSpace(row.ScopeLevel)) row.ScopeLevel = idx == 0 ? "COMPANY_ALL" : idx == 1 ? "DEPARTMENT" : "OWN_TICKETS";
            if (row.PermissionCount == 0) row.PermissionCount = idx == 0 ? 45 : idx == 1 ? 28 : 16;
        }
        foreach (var row in await db.SysObjectInModules.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ModuleName)) row.ModuleName = idx == 0 ? "Quản lý Phiếu eTicket & SLA" : idx == 1 ? "Tổng đài VoIP & Hàng đợi" : "Khách hàng 360° & OmniChannel";
            if (string.IsNullOrWhiteSpace(row.ObjectName)) row.ObjectName = idx == 0 ? "Tạo & Phân công eTicket" : idx == 1 ? "Giám sát cuộc gọi WebRTC" : "Tra cứu Khách hàng 360°";
            if (row.OrderIdx == 0) row.OrderIdx = idx == 0 ? 1 : idx == 1 ? 2 : 3;
            if (!row.IsMenuVisible && idx == 0) row.IsMenuVisible = true;
            if (string.IsNullOrWhiteSpace(row.FlagActive)) row.FlagActive = idx == 0 ? "1" : idx == 1 ? "1" : "1";
        }
        foreach (var row in await db.SysSolutions.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.VersionTag)) row.VersionTag = idx == 0 ? "v2026.12.0" : idx == 1 ? "v2026.12.0" : "v2026.10.2";
            if (string.IsNullOrWhiteSpace(row.CategoryGroup)) row.CategoryGroup = idx == 0 ? "CONTACT_CENTER" : idx == 1 ? "CRM_360" : "BI_ANALYTICS";
            if (string.IsNullOrWhiteSpace(row.BaseUrl)) {
                var appBase = (Environment.GetEnvironmentVariable("APP_BASE_URL") ?? "").TrimEnd('/');
                var ssoBase = (Environment.GetEnvironmentVariable("SSO_AUTHORITY") ?? "").TrimEnd('/');
                row.BaseUrl = idx == 0 ? appBase : idx == 1 ? ssoBase : (appBase.Length > 0 ? appBase + "/reports" : "");
            }
            if (string.IsNullOrWhiteSpace(row.SupportEmail)) row.SupportEmail = idx == 0 ? "support@vinacore.vn" : idx == 1 ? "ops@vinacore.vn" : "bi@vinacore.vn";
            if (string.IsNullOrWhiteSpace(row.Description)) row.Description = idx == 0 ? "Nền tảng Chăm sóc Khách hàng Đa kênh Hợp nhất" : idx == 1 ? "Quản trị Danh tính & Khách hàng 360°" : "Phân tích KPI, SLA & Khảo sát NPS";
        }
        foreach (var row in await db.UserOwnerCustomers.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UserName)) row.UserName = idx == 0 ? "Nguyễn Thu Hà" : idx == 1 ? "Trần Văn Minh" : "Lê Thị Lan";
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Cửa hàng Minh Anh" : idx == 1 ? "Công ty CP Công nghệ Tân Tiến" : "Chuỗi Nhà thuốc An Khang Phát";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (string.IsNullOrWhiteSpace(row.OwnerRole)) row.OwnerRole = idx == 0 ? "ACCOUNT_OWNER" : idx == 1 ? "TECHNICAL_OWNER" : "VIP_CARE";
            if (string.IsNullOrWhiteSpace(row.ShareScope)) row.ShareScope = idx == 0 ? "DEPARTMENT" : idx == 1 ? "COMPANY" : "OWNER_ONLY";
        }
        foreach (var row in await db.UserOwnerCustomerV20s.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UserName)) row.UserName = idx == 0 ? "Nguyễn Thu Hà" : idx == 1 ? "Trần Văn Minh" : "Lê Thị Lan";
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Công ty TNHH Thương mại Hoàng Gia" : idx == 1 ? "Công ty CP Logistics Biển Đông" : "Khách sạn Hải Âu Nha Trang";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "CSKH" : idx == 1 ? "TECH" : "VIP";
            if (string.IsNullOrWhiteSpace(row.OwnerRole)) row.OwnerRole = idx == 0 ? "PRIMARY_CS" : idx == 1 ? "ESCALATION_OWNER" : "RENEWAL_AM";
            if (string.IsNullOrWhiteSpace(row.EffectiveFromUTC)) row.EffectiveFromUTC = idx == 0 ? "2026-01-01 00:00:00" : idx == 1 ? "2026-03-01 00:00:00" : "2026-06-01 00:00:00";
        }
        foreach (var row in await db.ViewColumnInGroups.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ColumnViewName)) row.ColumnViewName = idx == 0 ? "Mã phiếu eTicket" : idx == 1 ? "Tên khách hàng" : "Mức SLA & Hạn xử lý";
            if (row.OrderIdx == 0) row.OrderIdx = idx == 0 ? 1 : idx == 1 ? 2 : 3;
            if (row.WidthPx == 0) row.WidthPx = idx == 0 ? 130 : idx == 1 ? 220 : 160;
            if (!row.IsPinned && idx == 0) row.IsPinned = true;
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.ViewColumnViews.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.FieldKey)) row.FieldKey = idx == 0 ? "ticketID" : idx == 1 ? "customerName" : "slaWarningLevel";
            if (string.IsNullOrWhiteSpace(row.DataType)) row.DataType = idx == 0 ? "MONO_CODE" : idx == 1 ? "TEXT" : "BADGE";
            if (string.IsNullOrWhiteSpace(row.Align)) row.Align = idx == 0 ? "left" : idx == 1 ? "left" : "center";
            if (!row.IsSortable && idx == 0) row.IsSortable = true;
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.ViewGroupViews.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.ScreenCode)) row.ScreenCode = idx == 0 ? "ETICKET_INBOX" : idx == 1 ? "CUSTOMER_360" : "SLA_MONITOR";
            if (string.IsNullOrWhiteSpace(row.LayoutMode)) row.LayoutMode = idx == 0 ? "ENTERPRISE_GRID" : idx == 1 ? "COMPACT_LIST" : "SPLIT_MASTER";
            if (row.DefaultPageSize == 0) row.DefaultPageSize = idx == 0 ? 15 : idx == 1 ? 25 : 15;
            if (!row.IsDefaultView && idx == 0) row.IsDefaultView = true;
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
        }
        foreach (var row in await db.RptCpnSurveyTicketResults.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.CustomerName)) row.CustomerName = idx == 0 ? "Cửa hàng Minh Anh" : idx == 1 ? "Công ty TNHH Hoàng Gia" : "Chuỗi Nhà thuốc An Khang Phát";
            if (string.IsNullOrWhiteSpace(row.TicketID)) row.TicketID = idx == 0 ? "ET26120001" : idx == 1 ? "ETDEMO260006" : "ETDEMO260004";
            if (row.CsatScore == 0) row.CsatScore = idx == 0 ? 5 : idx == 1 ? 4 : 5;
            if (row.NpsScore == 0) row.NpsScore = idx == 0 ? 10 : idx == 1 ? 8 : 9;
            if (string.IsNullOrWhiteSpace(row.SurveyStatus)) row.SurveyStatus = idx == 0 ? "RESPONDED" : idx == 1 ? "RESPONDED" : "RESPONDED";
        }
        foreach (var row in await db.RptCriteriaCreditFundTickets.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.PeriodLabel)) row.PeriodLabel = idx == 0 ? "2026-12" : idx == 1 ? "2026-12" : "2026-12";
            if (string.IsNullOrWhiteSpace(row.DepartmentCode)) row.DepartmentCode = idx == 0 ? "QTD_MB" : idx == 1 ? "QTD_MN" : "QTD_MT";
            if (row.TargetQuota == 0) row.TargetQuota = idx == 0 ? 40 : idx == 1 ? 35 : 30;
            if (row.SlaComplianceRate == 0) row.SlaComplianceRate = idx == 0 ? 94.1m : idx == 1 ? 91.8m : 96.0m;
            if (row.AvgProcessMinutes == 0) row.AvgProcessMinutes = idx == 0 ? 38 : idx == 1 ? 44 : 32;
            if (string.IsNullOrWhiteSpace(row.Status)) row.Status = idx == 0 ? "DAT_CHUAN" : idx == 1 ? "DAT_CHUAN" : "VUOT_CHUAN";
        }
        foreach (var row in await db.RptCriteriaCreditFundUsers.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.UserCode)) row.UserCode = idx == 0 ? "qtd_donganh@cskh.vn" : idx == 1 ? "qtd_binhthanh@cskh.vn" : "qtd_hoavang@cskh.vn";
            if (string.IsNullOrWhiteSpace(row.DepartmentName)) row.DepartmentName = idx == 0 ? "QTDND Đông Anh" : idx == 1 ? "QTDND Bình Thạnh" : "QTDND Hòa Vang";
            if (row.ActiveTickets == 0) row.ActiveTickets = idx == 0 ? 14 : idx == 1 ? 11 : 9;
            if (row.AvgCsat == 0) row.AvgCsat = idx == 0 ? 4.85m : idx == 1 ? 4.70m : 4.92m;
            if (string.IsNullOrWhiteSpace(row.Status)) row.Status = idx == 0 ? "ACTIVE" : idx == 1 ? "ACTIVE" : "ACTIVE";
            if (string.IsNullOrWhiteSpace(row.LogLUDTimeUTC)) row.LogLUDTimeUTC = idx == 0 ? "2026-12-08 08:30:00" : idx == 1 ? "2026-12-08 08:15:00" : "2026-12-08 07:50:00";
        }
        foreach (var row in await db.RptCriteriaCreditFundCalls.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.DepartmentName)) row.DepartmentName = idx == 0 ? "Tổ Tổng đài CSKH" : idx == 1 ? "Tổ Kỹ thuật Hotline" : "Tổ Chăm sóc VIP";
            if (row.SucceedQty == 0) row.SucceedQty = idx == 0 ? 43 : idx == 1 ? 31 : 26;
            if (row.MissedQty == 0) row.MissedQty = idx == 0 ? 2 : idx == 1 ? 1 : 0;
            if (row.AvgTalkSeconds == 0) row.AvgTalkSeconds = idx == 0 ? 162 : idx == 1 ? 210 : 185;
            if (row.AnswerRatePct == 0) row.AnswerRatePct = idx == 0 ? 95.6m : idx == 1 ? 96.9m : 100.0m;
        }
        foreach (var row in await db.RptCriteriaCreditFundEtickets.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.DepartmentName)) row.DepartmentName = idx == 0 ? "Phòng Hỗ trợ Kỹ thuật" : idx == 1 ? "Phòng Tiếp nhận & Tổng đài" : "Tổ Chăm sóc VIP";
            if (row.SolvedQty == 0) row.SolvedQty = idx == 0 ? 26 : idx == 1 ? 34 : 19;
            if (row.OverdueQty == 0) row.OverdueQty = idx == 0 ? 1 : idx == 1 ? 2 : 0;
            if (row.SlaRatePct == 0) row.SlaRatePct = idx == 0 ? 96.4m : idx == 1 ? 94.4m : 100.0m;
            if (row.AvgCsat == 0) row.AvgCsat = idx == 0 ? 4.8m : idx == 1 ? 4.7m : 4.9m;
        }
        foreach (var row in await db.RptCriteriaEticketOrgNotRelateTks.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (string.IsNullOrWhiteSpace(row.RegionName)) row.RegionName = idx == 0 ? "Miền Tây" : idx == 1 ? "Miền Trung" : "Đông Bắc Bộ";
            if (row.ActiveAgentCount == 0) row.ActiveAgentCount = idx == 0 ? 4 : idx == 1 ? 3 : 5;
            if (row.TotalCallsMonth == 0) row.TotalCallsMonth = idx == 0 ? 28 : idx == 1 ? 19 : 41;
            if (string.IsNullOrWhiteSpace(row.LastAuditDTime)) row.LastAuditDTime = idx == 0 ? "2026-12-08 08:00:00" : idx == 1 ? "2026-12-08 08:00:00" : "2026-12-08 08:00:00";
            if (string.IsNullOrWhiteSpace(row.AuditNote)) row.AuditNote = idx == 0 ? "Không phát sinh eTicket liên đới trong kỳ" : idx == 1 ? "Đơn vị mới mở rộng, chưa có phiếu chuyển tiếp" : "Hoạt động ổn định không lỗi phát sinh";
        }
        foreach (var row in await db.RptCriteriaEticketOrgViolateds.ToListAsync())
        {
            var idx = Math.Abs(row.Id) % 3;
            if (row.TotalTickets == 0) row.TotalTickets = idx == 0 ? 120 : idx == 1 ? 85 : 64;
            if (row.ViolationRatePct == 0) row.ViolationRatePct = idx == 0 ? 5.0m : idx == 1 ? 8.2m : 3.1m;
            if (string.IsNullOrWhiteSpace(row.MainCause)) row.MainCause = idx == 0 ? "Chờ phản hồi đối tác L3 quá hạn" : idx == 1 ? "Thiếu thông tin chứng từ ban đầu" : "Cao điểm giờ trưa";
            if (row.EscalatedCount == 0) row.EscalatedCount = idx == 0 ? 3 : idx == 1 ? 4 : 1;
            if (string.IsNullOrWhiteSpace(row.LastIncidentDTime)) row.LastIncidentDTime = idx == 0 ? "2026-12-08 09:15:00" : idx == 1 ? "2026-12-07 16:40:00" : "2026-12-06 11:20:00";
        }
        await db.SaveChangesAsync();
    }
}
