// Auto-generated from MiniCSKH Report Controllers
export const REPORTS_CATALOG = [
  {
    "id": "rpt-call-analysis-honorific",
    "code": "RPT_CALL_ANALYSIS_HONORIFIC",
    "title": "Rpt Call Analysis Honorific",
    "path": "/rpt-call-analysis-honorific",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "callId",
        "label": "callId",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-call-analysis-time",
    "code": "RPT_CALL_ANALYSIS_TIME",
    "title": "Rpt Call Analysis Time",
    "path": "/rpt-call-analysis-time",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-call-history",
    "code": "RPT_CALL_HISTORY",
    "title": "Rpt Call History",
    "path": "/rpt-call-history",
    "hasPost": true,
    "canDelete": true,
    "filters": [
      {
        "name": "callType",
        "label": "callType",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-call-history-agent",
    "code": "RPT_CALL_HISTORY_AGENT",
    "title": "Rpt Call History Agent",
    "path": "/rpt-call-history-agent",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "callId",
        "label": "callId",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-call-summary",
    "code": "RPT_CALL_SUMMARY",
    "title": "Rpt Call Summary",
    "path": "/rpt-call-summary",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodLabel",
        "label": "periodLabel",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-call-without-record",
    "code": "RPT_CALL_WITHOUT_RECORD",
    "title": "Rpt Call Without Record",
    "path": "/rpt-call-without-record",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "agentCode",
        "label": "agentCode",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-campaign-agent",
    "code": "RPT_CAMPAIGN_AGENT",
    "title": "Rpt Campaign Agent",
    "path": "/rpt-campaign-agent",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-campaign-result-call",
    "code": "RPT_CAMPAIGN_RESULT_CALL",
    "title": "Rpt Campaign Result Call",
    "path": "/rpt-campaign-result-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-campaign-statistic-call",
    "code": "RPT_CAMPAIGN_STATISTIC_CALL",
    "title": "Rpt Campaign Statistic Call",
    "path": "/rpt-campaign-statistic-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs"
  },
  {
    "id": "rpt-cpn-feedback",
    "code": "RPT_CPN_FEEDBACK",
    "title": "Rpt Cpn Feedback",
    "path": "/rpt-cpn-feedback",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-cpn-summary-result",
    "code": "RPT_CPN_SUMMARY_RESULT",
    "title": "Rpt Cpn Summary Result",
    "path": "/rpt-cpn-summary-result",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-cpn-summary-status",
    "code": "RPT_CPN_SUMMARY_STATUS",
    "title": "Rpt Cpn Summary Status",
    "path": "/rpt-cpn-summary-status",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs"
  },
  {
    "id": "rpt-cpn-survey-result",
    "code": "RPT_CPN_SURVEY_RESULT",
    "title": "Rpt Cpn Survey Result",
    "path": "/rpt-cpn-survey-result",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "cpnSvTicketCode",
        "label": "cpnSvTicketCode",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-credit-fund-ticket",
    "code": "RPT_CREDIT_FUND_TICKET",
    "title": "Rpt Credit Fund Ticket",
    "path": "/rpt-credit-fund-ticket",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs"
  },
  {
    "id": "rpt-credit-fund-user",
    "code": "RPT_CREDIT_FUND_USER",
    "title": "Rpt Credit Fund User",
    "path": "/rpt-credit-fund-user",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs"
  },
  {
    "id": "rpt-criteria-credit-call",
    "code": "RPT_CRITERIA_CREDIT_CALL",
    "title": "Rpt Criteria Credit Call",
    "path": "/rpt-criteria-credit-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "periodType",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-criteria-credit-eticket",
    "code": "RPT_CRITERIA_CREDIT_ETICKET",
    "title": "Rpt Criteria Credit Eticket",
    "path": "/rpt-criteria-credit-eticket",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "periodType",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-criteria-eticket",
    "code": "RPT_CRITERIA_ETICKET",
    "title": "Rpt Criteria Eticket",
    "path": "/rpt-criteria-eticket",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-criteria-org-not-relate",
    "code": "RPT_CRITERIA_ORG_NOT_RELATE",
    "title": "Rpt Criteria Org Not Relate",
    "path": "/rpt-criteria-org-not-relate",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "periodType",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-criteria-org-violated",
    "code": "RPT_CRITERIA_ORG_VIOLATED",
    "title": "Rpt Criteria Org Violated",
    "path": "/rpt-criteria-org-violated",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "periodType",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-custom-type",
    "code": "RPT_ET_CUSTOM_TYPE",
    "title": "Rpt Et Custom Type",
    "path": "/rpt-et-custom-type",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-detail",
    "code": "RPT_ET_DETAIL",
    "title": "Rpt Et Detail",
    "path": "/rpt-et-detail",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketStatus",
        "label": "ticketStatus",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-et-kpi-agent",
    "code": "RPT_ET_KPI_AGENT",
    "title": "Rpt Et Kpi Agent",
    "path": "/rpt-et-kpi-agent",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-kpi-sla",
    "code": "RPT_ET_KPI_SLA",
    "title": "Rpt Et Kpi Sla",
    "path": "/rpt-et-kpi-sla",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-overdue",
    "code": "RPT_ET_OVERDUE",
    "title": "Rpt Et Overdue",
    "path": "/rpt-et-overdue",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketType",
        "label": "ticketType",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-risk-coordinate",
    "code": "RPT_ET_RISK_COORDINATE",
    "title": "Rpt Et Risk Coordinate",
    "path": "/rpt-et-risk-coordinate",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketStatus",
        "label": "ticketStatus",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-et-send-org",
    "code": "RPT_ET_SEND_ORG",
    "title": "Rpt Et Send Org",
    "path": "/rpt-et-send-org",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiExtendedAnalyticsRptController.cs"
  },
  {
    "id": "rpt-et-sla-org",
    "code": "RPT_ET_SLA_ORG",
    "title": "Rpt Et Sla Org",
    "path": "/rpt-et-sla-org",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-synthesis",
    "code": "RPT_ET_SYNTHESIS",
    "title": "Rpt Et Synthesis",
    "path": "/rpt-et-synthesis",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodLabel",
        "label": "periodLabel",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-type-ho",
    "code": "RPT_ET_TYPE_HO",
    "title": "Rpt Et Type Ho",
    "path": "/rpt-et-type-ho",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-et-volatility",
    "code": "RPT_ET_VOLATILITY",
    "title": "Rpt Et Volatility",
    "path": "/rpt-et-volatility",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      },
      {
        "name": "ticketStatus",
        "label": "ticketStatus",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-missed-call",
    "code": "RPT_MISSED_CALL",
    "title": "Rpt Missed Call",
    "path": "/rpt-missed-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "agentCode",
        "label": "agentCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs"
  },
  {
    "id": "rpt-ticket-reception",
    "code": "RPT_TICKET_RECEPTION",
    "title": "Rpt Ticket Reception",
    "path": "/rpt-ticket-reception",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs"
  },
  {
    "id": "rpt-ticket-type-synthesis",
    "code": "RPT_TICKET_TYPE_SYNTHESIS",
    "title": "Rpt Ticket Type Synthesis",
    "path": "/rpt-ticket-type-synthesis",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketType",
        "label": "ticketType",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs"
  }
];
