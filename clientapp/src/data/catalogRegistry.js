// Auto-generated from MiniCSKH Controllers/Api*.cs & enriched 100% SkyCS domain schemas
export const CATALOG_REGISTRY = [
  {
    "id": "attach-survey-file-biz-files",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "AttachSurveyFile",
    "title": "Attach Survey File Biz Files",
    "path": "/attach-survey-file/biz-files",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "bizAttachType",
        "label": "bizAttachType",
        "type": "text"
      },
      {
        "name": "bizAttachCode",
        "label": "bizAttachCode",
        "type": "text"
      },
      {
        "name": "md5",
        "label": "md5",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "fileName",
        "csName": "FileName",
        "label": "FileName",
        "type": "text",
        "required": false
      },
      {
        "name": "fileMD5Hash",
        "csName": "FileMD5Hash",
        "label": "FileMD5Hash",
        "type": "text",
        "required": false
      },
      {
        "name": "filePath",
        "csName": "FilePath",
        "label": "FilePath",
        "type": "text",
        "required": false
      },
      {
        "name": "uploadDTime",
        "csName": "UploadDTime",
        "label": "UploadDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "bizAttachType",
        "csName": "BizAttachType",
        "label": "BizAttachType",
        "type": "text",
        "required": false
      },
      {
        "name": "bizAttachCode",
        "csName": "BizAttachCode",
        "label": "BizAttachCode",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "attach-survey-file-custom-fields",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "AttachSurveyFile",
    "title": "Attach Survey File Custom Fields",
    "path": "/attach-survey-file/custom-fields",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "cpnSvTicketCode",
        "label": "cpnSvTicketCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cpnSvTicketCode",
        "csName": "CpnSvTicketCode",
        "label": "CpnSvTicketCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "ColCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "ColDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "ColCaption",
        "type": "text",
        "required": false
      },
      {
        "name": "jsonListOption",
        "csName": "JsonListOption",
        "label": "JsonListOption",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "OrderIdx",
        "type": "number",
        "required": false
      },
      {
        "name": "flagIsColDynamic",
        "csName": "FlagIsColDynamic",
        "label": "FlagIsColDynamic",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagIsNotNull",
        "csName": "FlagIsNotNull",
        "label": "FlagIsNotNull",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "dTimeUsed",
        "csName": "DTimeUsed",
        "label": "DTimeUsed",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "attach-survey-file-filesv",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "AttachSurveyFile",
    "title": "Attach Survey File Filesv",
    "path": "/attach-survey-file/filesv",
    "keyParam": "fileId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "fileId",
        "label": "fileId",
        "type": "text"
      },
      {
        "name": "refNo",
        "label": "refNo",
        "type": "text"
      },
      {
        "name": "md5",
        "label": "md5",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "fileId",
        "csName": "FileId",
        "label": "FileId",
        "type": "text",
        "required": true
      },
      {
        "name": "nodeID",
        "csName": "NodeID",
        "label": "NodeID",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "fileUrlLocal",
        "csName": "FileUrlLocal",
        "label": "FileUrlLocal",
        "type": "text",
        "required": false
      },
      {
        "name": "fileUrlFS",
        "csName": "FileUrlFS",
        "label": "FileUrlFS",
        "type": "text",
        "required": false
      },
      {
        "name": "fileFullName",
        "csName": "FileFullName",
        "label": "FileFullName",
        "type": "text",
        "required": false
      },
      {
        "name": "fileType",
        "csName": "FileType",
        "label": "FileType",
        "type": "text",
        "required": false
      },
      {
        "name": "fileSize",
        "csName": "FileSize",
        "label": "FileSize",
        "type": "number",
        "required": false
      },
      {
        "name": "fileContent",
        "csName": "FileContent",
        "label": "FileContent",
        "type": "text",
        "required": false
      },
      {
        "name": "refNo",
        "csName": "RefNo",
        "label": "RefNo",
        "type": "text",
        "required": false
      },
      {
        "name": "refType",
        "csName": "RefType",
        "label": "RefType",
        "type": "text",
        "required": false
      },
      {
        "name": "fileIdDelete",
        "csName": "FileIdDelete",
        "label": "FileIdDelete",
        "type": "text",
        "required": false
      },
      {
        "name": "updDTimeUTC",
        "csName": "UpdDTimeUTC",
        "label": "UpdDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "updBy",
        "csName": "UpdBy",
        "label": "UpdBy",
        "type": "text",
        "required": false
      },
      {
        "name": "deleteDTimeUTC",
        "csName": "DeleteDTimeUTC",
        "label": "DeleteDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "deleteBy",
        "csName": "DeleteBy",
        "label": "DeleteBy",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsDeleted",
        "csName": "FlagIsDeleted",
        "label": "FlagIsDeleted",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagIsRecycle",
        "csName": "FlagIsRecycle",
        "label": "FlagIsRecycle",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "attach-survey-file-survey-attachments",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "AttachSurveyFile",
    "title": "Attach Survey File Survey Attachments",
    "path": "/attach-survey-file/survey-attachments",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "cpnSvTicketCode",
        "label": "cpnSvTicketCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cpnSvTicketCode",
        "csName": "CpnSvTicketCode",
        "label": "CpnSvTicketCode",
        "type": "text",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "fileName",
        "csName": "FileName",
        "label": "FileName",
        "type": "text",
        "required": false
      },
      {
        "name": "filePath",
        "csName": "FilePath",
        "label": "FilePath",
        "type": "text",
        "required": false
      },
      {
        "name": "fileType",
        "csName": "FileType",
        "label": "FileType",
        "type": "text",
        "required": false
      },
      {
        "name": "fileSize",
        "csName": "FileSize",
        "label": "FileSize",
        "type": "number",
        "required": false
      },
      {
        "name": "fileMD5Hash",
        "csName": "FileMD5Hash",
        "label": "FileMD5Hash",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "audio-analysis-type-search",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "BulletinShareParam",
    "title": "Audio Analysis Type Search",
    "path": "/audio-analysis-type-search",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "audioAnalysisType",
        "label": "audioAnalysisType",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "audioAnalysisType",
        "csName": "AudioAnalysisType",
        "label": "AudioAnalysisType",
        "type": "text",
        "required": false
      },
      {
        "name": "listAudioAnalysisType",
        "csName": "ListAudioAnalysisType",
        "label": "ListAudioAnalysisType",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "keyWord",
        "csName": "KeyWord",
        "label": "KeyWord",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "fromDate",
        "csName": "FromDate",
        "label": "FromDate",
        "type": "date",
        "required": false
      },
      {
        "name": "toDate",
        "csName": "ToDate",
        "label": "ToDate",
        "type": "date",
        "required": false
      },
      {
        "name": "ft_PageIndex",
        "csName": "Ft_PageIndex",
        "label": "Ft_PageIndex",
        "type": "number",
        "required": false
      },
      {
        "name": "ft_PageSize",
        "csName": "Ft_PageSize",
        "label": "Ft_PageSize",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "call-biz-ref",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "CallQueue",
    "title": "Call Biz Ref",
    "path": "/call-biz-ref",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "callId",
        "label": "callId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "callId",
        "csName": "CallId",
        "label": "Mã cuộc gọi",
        "type": "text",
        "required": false
      },
      {
        "name": "bizRefCode",
        "csName": "BizRefCode",
        "label": "Mã chứng từ liên kết",
        "type": "text",
        "required": false
      },
      {
        "name": "bizType",
        "csName": "BizType",
        "label": "Loại nghiệp vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "Mã KH hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Tên khách hàng",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "Mã eTicket liên kết",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignCode",
        "csName": "CampaignCode",
        "label": "Mã chiến dịch",
        "type": "text",
        "required": false
      },
      {
        "name": "callDirection",
        "csName": "CallDirection",
        "label": "Hướng cuộc gọi",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "Chuyên viên xử lý",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú nghiệp vụ",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "call-call",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "CallQueue",
    "title": "Chi tiết Cuộc gọi (Call_Call)",
    "path": "/call-call",
    "keyParam": "callId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "callId",
        "label": "callId",
        "type": "text"
      },
      {
        "name": "remoteNumber",
        "label": "remoteNumber",
        "type": "text"
      },
      {
        "name": "callType",
        "label": "callType",
        "type": "text"
      },
      {
        "name": "state",
        "label": "state",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "callId",
        "csName": "CallId",
        "label": "CallId",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "callType",
        "csName": "CallType",
        "label": "CallType",
        "type": "text",
        "required": false
      },
      {
        "name": "extId",
        "csName": "ExtId",
        "label": "ExtId",
        "type": "text",
        "required": false
      },
      {
        "name": "agentUserId",
        "csName": "AgentUserId",
        "label": "AgentUserId",
        "type": "text",
        "required": false
      },
      {
        "name": "remoteNumber",
        "csName": "RemoteNumber",
        "label": "RemoteNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "state",
        "csName": "State",
        "label": "State",
        "type": "text",
        "required": false
      },
      {
        "name": "fromExtId",
        "csName": "FromExtId",
        "label": "FromExtId",
        "type": "text",
        "required": false
      },
      {
        "name": "toExtId",
        "csName": "ToExtId",
        "label": "ToExtId",
        "type": "text",
        "required": false
      },
      {
        "name": "fromNumber",
        "csName": "FromNumber",
        "label": "FromNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "toNumber",
        "csName": "ToNumber",
        "label": "ToNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "holdTime",
        "csName": "HoldTime",
        "label": "HoldTime",
        "type": "number",
        "required": false
      },
      {
        "name": "ringTime",
        "csName": "RingTime",
        "label": "RingTime",
        "type": "number",
        "required": false
      },
      {
        "name": "waitTime",
        "csName": "WaitTime",
        "label": "WaitTime",
        "type": "number",
        "required": false
      },
      {
        "name": "talkTime",
        "csName": "TalkTime",
        "label": "TalkTime",
        "type": "number",
        "required": false
      },
      {
        "name": "talkDTime",
        "csName": "TalkDTime",
        "label": "TalkDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "startDTime",
        "csName": "StartDTime",
        "label": "StartDTime",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "car-car",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "CarCustomerV20",
    "title": "Xe khách hàng (Car_Car)",
    "path": "/car-car",
    "keyParam": "plateNoSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "plateNoSys",
        "label": "plateNoSys",
        "type": "text"
      },
      {
        "name": "plateNo",
        "label": "plateNo",
        "type": "text"
      },
      {
        "name": "vin",
        "label": "vin",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "plateNoSys",
        "csName": "PlateNoSys",
        "label": "PlateNoSys",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "plateNo",
        "csName": "PlateNo",
        "label": "PlateNo",
        "type": "text",
        "required": false
      },
      {
        "name": "vin",
        "csName": "VIN",
        "label": "VIN",
        "type": "text",
        "required": false
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colorName",
        "csName": "ColorName",
        "label": "ColorName",
        "type": "text",
        "required": false
      },
      {
        "name": "brandCode",
        "csName": "BrandCode",
        "label": "BrandCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpCode",
        "csName": "ProductGrpCode",
        "label": "ProductGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpName",
        "csName": "ProductGrpName",
        "label": "ProductGrpName",
        "type": "text",
        "required": false
      },
      {
        "name": "productCode",
        "csName": "ProductCode",
        "label": "ProductCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productName",
        "csName": "ProductName",
        "label": "ProductName",
        "type": "text",
        "required": false
      },
      {
        "name": "warrantyDate",
        "csName": "WarrantyDate",
        "label": "WarrantyDate",
        "type": "date",
        "required": false
      },
      {
        "name": "engineNo",
        "csName": "EngineNo",
        "label": "EngineNo",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "flagPlateNo",
        "csName": "FlagPlateNo",
        "label": "FlagPlateNo",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "cc-queue",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "CallQueue",
    "title": "Hàng đợi Tổng đài (CCQueue)",
    "path": "/cc-queue",
    "keyParam": "queueId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "queueId",
        "label": "queueId",
        "type": "number"
      },
      {
        "name": "alias",
        "label": "alias",
        "type": "text"
      },
      {
        "name": "isActive",
        "label": "isActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "queueId",
        "csName": "QueueId",
        "label": "QueueId",
        "type": "number",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "number",
        "required": false
      },
      {
        "name": "alias",
        "csName": "Alias",
        "label": "Alias",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false
      },
      {
        "name": "joinEmpty",
        "csName": "JoinEmpty",
        "label": "JoinEmpty",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "failOverDest",
        "csName": "FailOverDest",
        "label": "FailOverDest",
        "type": "text",
        "required": false
      },
      {
        "name": "calloutNumber",
        "csName": "CalloutNumber",
        "label": "CalloutNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "totalTimeout",
        "csName": "TotalTimeout",
        "label": "TotalTimeout",
        "type": "number",
        "required": false
      },
      {
        "name": "agentTimeout",
        "csName": "AgentTimeout",
        "label": "AgentTimeout",
        "type": "number",
        "required": false
      },
      {
        "name": "strategy",
        "csName": "Strategy",
        "label": "Strategy",
        "type": "text",
        "required": false
      },
      {
        "name": "audioMOH",
        "csName": "AudioMOH",
        "label": "AudioMOH",
        "type": "text",
        "required": false
      },
      {
        "name": "audioBusy",
        "csName": "AudioBusy",
        "label": "AudioBusy",
        "type": "text",
        "required": false
      },
      {
        "name": "webhookUrl",
        "csName": "WebhookUrl",
        "label": "WebhookUrl",
        "type": "text",
        "required": false
      },
      {
        "name": "agentPriorityDays",
        "csName": "AgentPriorityDays",
        "label": "AgentPriorityDays",
        "type": "number",
        "required": false
      },
      {
        "name": "inWorkPriorityLevel",
        "csName": "InWorkPriorityLevel",
        "label": "InWorkPriorityLevel",
        "type": "number",
        "required": false
      },
      {
        "name": "isActive",
        "csName": "IsActive",
        "label": "IsActive",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "isPublic",
        "csName": "IsPublic",
        "label": "IsPublic",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "createdTime",
        "csName": "CreatedTime",
        "label": "CreatedTime",
        "type": "date",
        "required": false
      }
    ]
  },
  {
    "id": "ccq-agent",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "CcqAgentZaloWebhook",
    "title": "Agent Tổng đài (CCQAgent)",
    "path": "/ccq-agent",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcAgentId",
        "csName": "SrcAgentId",
        "label": "SrcAgentId",
        "type": "number",
        "required": false
      },
      {
        "name": "userId",
        "csName": "UserId",
        "label": "UserId",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "number",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "phoneNumber",
        "csName": "PhoneNumber",
        "label": "PhoneNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "aliasNumber",
        "csName": "AliasNumber",
        "label": "AliasNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "extId",
        "csName": "ExtId",
        "label": "ExtId",
        "type": "number",
        "required": false
      },
      {
        "name": "extIdMobile",
        "csName": "ExtIdMobile",
        "label": "ExtIdMobile",
        "type": "number",
        "required": false
      },
      {
        "name": "isActive",
        "csName": "IsActive",
        "label": "IsActive",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "role",
        "csName": "Role",
        "label": "Role",
        "type": "number",
        "required": false
      },
      {
        "name": "allowCallout",
        "csName": "AllowCallout",
        "label": "AllowCallout",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "calloutNumber",
        "csName": "CalloutNumber",
        "label": "CalloutNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "teamId",
        "csName": "TeamId",
        "label": "TeamId",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "ccq-member",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "CcqAgentZaloWebhook",
    "title": "Thành viên Hàng đợi (CCQMember)",
    "path": "/ccq-member",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "queueId",
        "label": "queueId",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "queueId",
        "csName": "QueueId",
        "label": "QueueId",
        "type": "number",
        "required": false
      },
      {
        "name": "agentId",
        "csName": "AgentId",
        "label": "AgentId",
        "type": "number",
        "required": false
      },
      {
        "name": "numberType",
        "csName": "NumberType",
        "label": "NumberType",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "number",
        "required": false
      },
      {
        "name": "priority",
        "csName": "Priority",
        "label": "Priority",
        "type": "number",
        "required": false
      },
      {
        "name": "totalTalkTime",
        "csName": "TotalTalkTime",
        "label": "TotalTalkTime",
        "type": "number",
        "required": false
      },
      {
        "name": "lastCallDTime",
        "csName": "LastCallDTime",
        "label": "LastCallDTime",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "ccq-number",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "CcqAgentZaloWebhook",
    "title": "Đầu số Tổng đài (CCQNumber)",
    "path": "/ccq-number",
    "keyParam": "numberId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "numberId",
        "label": "numberId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "numberId",
        "csName": "NumberId",
        "label": "NumberId",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false
      },
      {
        "name": "isActive",
        "csName": "IsActive",
        "label": "IsActive",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "enableCallout",
        "csName": "EnableCallout",
        "label": "EnableCallout",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "preferredCalloutPrefix",
        "csName": "PreferredCalloutPrefix",
        "label": "PreferredCalloutPrefix",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "config-email-noti-call-norecord",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "EtTicketConfigRated",
    "title": "Config Email Noti Call Norecord",
    "path": "/config-email-noti-call-norecord",
    "keyParam": "srcOrgId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "emailList",
        "csName": "EmailList",
        "label": "Danh sách Email nhận cảnh báo",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "ccEmailList",
        "csName": "CcEmailList",
        "label": "Danh sách Email CC",
        "type": "text",
        "required": false
      },
      {
        "name": "thresholdSeconds",
        "csName": "ThresholdSeconds",
        "label": "Ngưỡng tối thiểu (giây)",
        "type": "number",
        "required": false
      },
      {
        "name": "alertIntervalMinutes",
        "csName": "AlertIntervalMinutes",
        "label": "Chu kỳ gửi cảnh báo (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "queueFilter",
        "csName": "QueueFilter",
        "label": "Lọc hàng đợi tổng đài",
        "type": "text",
        "required": false
      },
      {
        "name": "notifyChannel",
        "csName": "NotifyChannel",
        "label": "Kênh cảnh báo",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "config-survey-form-et",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "StSurveyForm",
    "title": "Gán mẫu khảo sát eTicket",
    "path": "/config-survey-form-et",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "orgID",
        "csName": "OrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "frmSurveyCode",
        "csName": "FrmSurveyCode",
        "label": "Mã mẫu khảo sát",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "frmSurveyName",
        "csName": "FrmSurveyName",
        "label": "Tên mẫu khảo sát",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "frmSurveyDesc",
        "csName": "FrmSurveyDesc",
        "label": "Mô tả mẫu khảo sát",
        "type": "text",
        "required": false
      },
      {
        "name": "triggerStatus",
        "csName": "TriggerStatus",
        "label": "Trạng thái kích hoạt",
        "type": "text",
        "required": false
      },
      {
        "name": "sendChannel",
        "csName": "SendChannel",
        "label": "Kênh gửi khảo sát",
        "type": "text",
        "required": false
      },
      {
        "name": "delayMinutes",
        "csName": "DelayMinutes",
        "label": "Độ trễ gửi (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "expireHours",
        "csName": "ExpireHours",
        "label": "Hiệu lực liên kết (giờ)",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "config-view-et-column",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "EtTicketConfigRated",
    "title": "Config View Et Column",
    "path": "/config-view-et-column",
    "keyParam": "colCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colCodeSys",
        "label": "colCodeSys",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "colCodeSys",
        "csName": "ColCodeSys",
        "label": "ColCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "ColCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "ColCaption",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "OrderIdx",
        "type": "number",
        "required": false
      },
      {
        "name": "flagIsShow",
        "csName": "FlagIsShow",
        "label": "FlagIsShow",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "cpn-campaign-agent",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "CpnCampaignCall",
    "title": "Cpn Campaign Agent",
    "path": "/cpn-campaign-agent",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      },
      {
        "name": "agentCode",
        "label": "agentCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "campaignCode",
        "csName": "CampaignCode",
        "label": "Mã chiến dịch",
        "type": "text",
        "required": false
      },
      {
        "name": "orgID",
        "csName": "OrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "Mã chuyên viên",
        "type": "text",
        "required": false
      },
      {
        "name": "agentName",
        "csName": "AgentName",
        "label": "Tên chuyên viên",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "extensionNo",
        "csName": "ExtensionNo",
        "label": "Số máy nhánh VoIP",
        "type": "text",
        "required": false
      },
      {
        "name": "queueCode",
        "csName": "QueueCode",
        "label": "Hàng đợi tổng đài",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Mã phòng ban",
        "type": "text",
        "required": false
      },
      {
        "name": "assignedQuota",
        "csName": "AssignedQuota",
        "label": "Chỉ tiêu khách hàng",
        "type": "number",
        "required": false
      },
      {
        "name": "completedCount",
        "csName": "CompletedCount",
        "label": "Số khách đã gọi xong",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "cpn-campaign-call-hist",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "CpnCampaignCall",
    "title": "Cpn Campaign Call Hist",
    "path": "/cpn-campaign-call-hist",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "campaignCode",
        "label": "campaignCode",
        "type": "text"
      },
      {
        "name": "agentCode",
        "label": "agentCode",
        "type": "text"
      },
      {
        "name": "phone",
        "label": "phone",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "callOutDTimeUTC",
        "csName": "CallOutDTimeUTC",
        "label": "CallOutDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "AgentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerPhoneNo",
        "csName": "CustomerPhoneNo",
        "label": "CustomerPhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignCode",
        "csName": "CampaignCode",
        "label": "CampaignCode",
        "type": "text",
        "required": false
      },
      {
        "name": "recordFileName",
        "csName": "RecordFileName",
        "label": "RecordFileName",
        "type": "text",
        "required": false
      },
      {
        "name": "recordFilePath",
        "csName": "RecordFilePath",
        "label": "RecordFilePath",
        "type": "text",
        "required": false
      },
      {
        "name": "callTime",
        "csName": "CallTime",
        "label": "CallTime",
        "type": "number",
        "required": false
      },
      {
        "name": "campaignCustomerCallStatus",
        "csName": "CampaignCustomerCallStatus",
        "label": "CampaignCustomerCallStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "customerFeedBack",
        "csName": "CustomerFeedBack",
        "label": "CustomerFeedBack",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCallJsonInfo",
        "csName": "CustomerCallJsonInfo",
        "label": "CustomerCallJsonInfo",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "cpn-survey-ticket-gen",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "EtTicketConfigRated",
    "title": "Cpn Survey Ticket Gen",
    "path": "/cpn-survey-ticket-gen",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "cpnSvTicketCode",
        "label": "cpnSvTicketCode",
        "type": "text"
      },
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cpnSvTicketCode",
        "csName": "CpnSvTicketCode",
        "label": "CpnSvTicketCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mn_NNTFullName",
        "csName": "mn_NNTFullName",
        "label": "mn_NNTFullName",
        "type": "text",
        "required": false
      },
      {
        "name": "md_DepartmentName",
        "csName": "md_DepartmentName",
        "label": "md_DepartmentName",
        "type": "text",
        "required": false
      },
      {
        "name": "su_UserName",
        "csName": "su_UserName",
        "label": "su_UserName",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "TicketID",
        "type": "text",
        "required": false
      },
      {
        "name": "respondDTimeUTC",
        "csName": "RespondDTimeUTC",
        "label": "RespondDTimeUTC",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "ctm-map-meta-column",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "Ctm Map Meta Column",
    "path": "/ctm-map-meta-column",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colCodeSys",
        "label": "colCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "colCodeSys",
        "csName": "ColCodeSys",
        "label": "Mã cột hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "ctmCol",
        "csName": "CtmCol",
        "label": "Cột khách hàng ánh xạ",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "Nhãn cột hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "Kiểu dữ liệu cột",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự hiển thị",
        "type": "number",
        "required": false
      },
      {
        "name": "isRequired",
        "csName": "IsRequired",
        "label": "Bắt buộc nhập",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú ánh xạ",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-contact",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerRelation",
    "title": "Người liên hệ KH (Mst_CustomerContact)",
    "path": "/customer-contact",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "contactName",
        "label": "contactName",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSysContact",
        "csName": "CustomerCodeSysContact",
        "label": "CustomerCodeSysContact",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerCodeSys",
        "csName": "mcc_CustomerCodeSys",
        "label": "mcc_CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerCode",
        "csName": "mcc_CustomerCode",
        "label": "mcc_CustomerCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerName",
        "csName": "mcc_CustomerName",
        "label": "mcc_CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerNameEN",
        "csName": "mcc_CustomerNameEN",
        "label": "mcc_CustomerNameEN",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerAvatarName",
        "csName": "mcc_CustomerAvatarName",
        "label": "mcc_CustomerAvatarName",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerAvatarPath",
        "csName": "mcc_CustomerAvatarPath",
        "label": "mcc_CustomerAvatarPath",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_JsonCustomerInfo",
        "csName": "mcc_JsonCustomerInfo",
        "label": "mcc_JsonCustomerInfo",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerPhoneJson",
        "csName": "mcc_CustomerPhoneJson",
        "label": "mcc_CustomerPhoneJson",
        "type": "text",
        "required": false
      },
      {
        "name": "mcc_CustomerEmailJson",
        "csName": "mcc_CustomerEmailJson",
        "label": "mcc_CustomerEmailJson",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-default-tiket",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "Customer Default Tiket",
    "path": "/customer-default-tiket",
    "keyParam": "srcOrgId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": true
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "Mã KH hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Tên khách hàng mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultTicketType",
        "csName": "DefaultTicketType",
        "label": "Loại phiếu mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultPriority",
        "csName": "DefaultPriority",
        "label": "Mức ưu tiên mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban tiếp nhận",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "Chuyên viên mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "channelCode",
        "csName": "ChannelCode",
        "label": "Kênh tiếp nhận",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-dynamic-field",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "Customer Dynamic Field",
    "path": "/customer-dynamic-field",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "detail",
        "csName": "Detail",
        "label": "Mô tả chi tiết",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "fieldCode",
        "csName": "FieldCode",
        "label": "Mã trường động",
        "type": "text",
        "required": false
      },
      {
        "name": "fieldCaption",
        "csName": "FieldCaption",
        "label": "Tên hiển thị trường",
        "type": "text",
        "required": false
      },
      {
        "name": "fieldDataType",
        "csName": "FieldDataType",
        "label": "Kiểu dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "fieldGroup",
        "csName": "FieldGroup",
        "label": "Nhóm thông tin",
        "type": "text",
        "required": false
      },
      {
        "name": "isRequired",
        "csName": "IsRequired",
        "label": "Bắt buộc nhập",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự sắp xếp",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "customer-hist",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerRelation",
    "title": "Customer Hist",
    "path": "/customer-hist",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoId",
        "csName": "AutoId",
        "label": "AutoId",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "jsonCustomerInfoHist",
        "csName": "JsonCustomerInfoHist",
        "label": "JsonCustomerInfoHist",
        "type": "text",
        "required": false
      },
      {
        "name": "luByName",
        "csName": "LUByName",
        "label": "LUByName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-in-area",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerRelation",
    "title": "Customer In Area",
    "path": "/customer-in-area",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "areaCode",
        "label": "areaCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "Mã KH hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "Mã khu vực",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Tên khách hàng",
        "type": "text",
        "required": false
      },
      {
        "name": "areaName",
        "csName": "AreaName",
        "label": "Tên khu vực / Vùng",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "Mã Tỉnh/TP",
        "type": "text",
        "required": false
      },
      {
        "name": "assignedBranchCode",
        "csName": "AssignedBranchCode",
        "label": "Chi nhánh phụ trách",
        "type": "text",
        "required": false
      },
      {
        "name": "serviceTier",
        "csName": "ServiceTier",
        "label": "Phân hạng phục vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-in-customer-v20",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CarCustomerV20",
    "title": "Customer In Customer V20",
    "path": "/customer-in-customer-v20",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSysOrg",
        "label": "customerCodeSysOrg",
        "type": "text"
      },
      {
        "name": "customerCodeSysPerson",
        "label": "customerCodeSysPerson",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSysPerson",
        "csName": "CustomerCodeSysPerson",
        "label": "Mã KH cá nhân",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSysOrg",
        "csName": "CustomerCodeSysOrg",
        "label": "Mã KH tổ chức",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "personName",
        "csName": "PersonName",
        "label": "Họ tên người liên hệ",
        "type": "text",
        "required": false
      },
      {
        "name": "orgName",
        "csName": "OrgName",
        "label": "Tên doanh nghiệp chủ quản",
        "type": "text",
        "required": false
      },
      {
        "name": "relationRole",
        "csName": "RelationRole",
        "label": "Vai trò liên hệ",
        "type": "text",
        "required": false
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "SĐT liên hệ",
        "type": "text",
        "required": false
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email liên hệ",
        "type": "text",
        "required": false
      },
      {
        "name": "isPrimaryContact",
        "csName": "IsPrimaryContact",
        "label": "Liên hệ chính",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "customer-in-group",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerRelation",
    "title": "Customer In Group",
    "path": "/customer-in-group",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "customerGrpCode",
        "label": "customerGrpCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerGrpCode",
        "csName": "CustomerGrpCode",
        "label": "CustomerGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "mc_CustomerCodeSys",
        "csName": "mc_CustomerCodeSys",
        "label": "mc_CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "mc_CustomerCode",
        "csName": "mc_CustomerCode",
        "label": "mc_CustomerCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mc_CustomerName",
        "csName": "mc_CustomerName",
        "label": "mc_CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "mcg_CustomerGrpCode",
        "csName": "mcg_CustomerGrpCode",
        "label": "mcg_CustomerGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mcg_CustomerGrpName",
        "csName": "mcg_CustomerGrpName",
        "label": "mcg_CustomerGrpName",
        "type": "text",
        "required": false
      },
      {
        "name": "mcg_FlagActive",
        "csName": "mcg_FlagActive",
        "label": "mcg_FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "functionActionType",
        "csName": "FunctionActionType",
        "label": "FunctionActionType",
        "type": "text",
        "required": false
      },
      {
        "name": "codeGuid",
        "csName": "CodeGuid",
        "label": "CodeGuid",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-in-partner-type",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerRelation",
    "title": "Customer In Partner Type",
    "path": "/customer-in-partner-type",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "partnerType",
        "label": "partnerType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "partnerType",
        "csName": "PartnerType",
        "label": "PartnerType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mc_CustomerCodeSys",
        "csName": "mc_CustomerCodeSys",
        "label": "mc_CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "mc_CustomerCode",
        "csName": "mc_CustomerCode",
        "label": "mc_CustomerCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mc_CustomerName",
        "csName": "mc_CustomerName",
        "label": "mc_CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "mpt_PartnerType",
        "csName": "mpt_PartnerType",
        "label": "mpt_PartnerType",
        "type": "text",
        "required": false
      },
      {
        "name": "mpt_PartnerTypeName",
        "csName": "mpt_PartnerTypeName",
        "label": "mpt_PartnerTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "mpt_FlagActive",
        "csName": "mpt_FlagActive",
        "label": "mpt_FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-sales",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "Customer Sales",
    "path": "/customer-sales",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "month",
        "label": "month",
        "type": "text"
      },
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "month",
        "csName": "Month",
        "label": "Month",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "salesLevel0",
        "csName": "SalesLevel0",
        "label": "SalesLevel0",
        "type": "number",
        "required": false
      },
      {
        "name": "valAwardLevel0",
        "csName": "ValAwardLevel0",
        "label": "ValAwardLevel0",
        "type": "number",
        "required": false
      },
      {
        "name": "salesLevel1",
        "csName": "SalesLevel1",
        "label": "SalesLevel1",
        "type": "number",
        "required": false
      },
      {
        "name": "valAwardLevel1",
        "csName": "ValAwardLevel1",
        "label": "ValAwardLevel1",
        "type": "number",
        "required": false
      },
      {
        "name": "salesLevel2",
        "csName": "SalesLevel2",
        "label": "SalesLevel2",
        "type": "number",
        "required": false
      },
      {
        "name": "valAwardLevel2",
        "csName": "ValAwardLevel2",
        "label": "ValAwardLevel2",
        "type": "number",
        "required": false
      },
      {
        "name": "ludTime",
        "csName": "LUDTime",
        "label": "LUDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDateTime",
        "csName": "LogLUDateTime",
        "label": "LogLUDateTime",
        "type": "text",
        "required": false
      },
      {
        "name": "rewardTypes",
        "csName": "RewardTypes",
        "label": "RewardTypes",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-source-images",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "Customer Source Images",
    "path": "/customer-source-images",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerSourceCode",
        "label": "customerSourceCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoID",
        "csName": "AutoID",
        "label": "AutoID",
        "type": "number",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceCode",
        "csName": "CustomerSourceCode",
        "label": "CustomerSourceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "imagePath",
        "csName": "ImagePath",
        "label": "ImagePath",
        "type": "text",
        "required": false
      },
      {
        "name": "imageName",
        "csName": "ImageName",
        "label": "ImageName",
        "type": "text",
        "required": false
      },
      {
        "name": "imageDesc",
        "csName": "ImageDesc",
        "label": "ImageDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagPrimaryImage",
        "csName": "FlagPrimaryImage",
        "label": "FlagPrimaryImage",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "imageSpec",
        "csName": "ImageSpec",
        "label": "ImageSpec",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-type-images",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "Customer Type Images",
    "path": "/customer-type-images",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerType",
        "label": "customerType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoID",
        "csName": "AutoID",
        "label": "AutoID",
        "type": "number",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "customerType",
        "csName": "CustomerType",
        "label": "CustomerType",
        "type": "text",
        "required": false
      },
      {
        "name": "imageSpec",
        "csName": "ImageSpec",
        "label": "ImageSpec",
        "type": "text",
        "required": false
      },
      {
        "name": "imagePath",
        "csName": "ImagePath",
        "label": "ImagePath",
        "type": "text",
        "required": false
      },
      {
        "name": "imageName",
        "csName": "ImageName",
        "label": "ImageName",
        "type": "text",
        "required": false
      },
      {
        "name": "imageDesc",
        "csName": "ImageDesc",
        "label": "ImageDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagPrimaryImage",
        "csName": "FlagPrimaryImage",
        "label": "FlagPrimaryImage",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-user-manager",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "Customer User Manager",
    "path": "/customer-user-manager",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "userCodeMng",
        "label": "userCodeMng",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "Mã KH hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "userCodeMng",
        "csName": "UserCodeMng",
        "label": "Mã quản lý",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Tên khách hàng",
        "type": "text",
        "required": false
      },
      {
        "name": "userNameMng",
        "csName": "UserNameMng",
        "label": "Tên chuyên viên phụ trách",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban",
        "type": "text",
        "required": false
      },
      {
        "name": "assignmentRole",
        "csName": "AssignmentRole",
        "label": "Vai trò chăm sóc",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú phân công",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "customer-zalo-follower",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "Customer Zalo Follower",
    "path": "/customer-zalo-follower",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "followerId",
        "label": "followerId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "zaloUserFollowerId",
        "csName": "ZaloUserFollowerId",
        "label": "ZaloUserFollowerId",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagDefault",
        "csName": "FlagDefault",
        "label": "FlagDefault",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "avatar",
        "csName": "Avatar",
        "label": "Avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "display_Name",
        "csName": "Display_Name",
        "label": "Display_Name",
        "type": "text",
        "required": false
      },
      {
        "name": "birth_Date",
        "csName": "Birth_Date",
        "label": "Birth_Date",
        "type": "date",
        "required": false
      },
      {
        "name": "user_Id_by_App",
        "csName": "User_Id_by_App",
        "label": "User_Id_by_App",
        "type": "text",
        "required": false
      },
      {
        "name": "user_Gender",
        "csName": "User_Gender",
        "label": "User_Gender",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsFollow",
        "csName": "FlagIsFollow",
        "label": "FlagIsFollow",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "departments",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "MstDepartment",
    "title": "Phòng ban (Mst_Department)",
    "path": "/departments",
    "keyParam": "departmentCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "departmentCode",
        "label": "departmentCode",
        "type": "text"
      },
      {
        "name": "departmentName",
        "label": "departmentName",
        "type": "text"
      },
      {
        "name": "parentCode",
        "label": "parentCode",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "orgCode",
        "csName": "OrgCode",
        "label": "OrgCode",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentName",
        "csName": "DepartmentName",
        "label": "DepartmentName",
        "type": "text",
        "required": false
      },
      {
        "name": "parentCode",
        "csName": "ParentCode",
        "label": "ParentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "desc",
        "csName": "Desc",
        "label": "Desc",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "number",
        "required": false
      },
      {
        "name": "nntCode",
        "csName": "NNTCode",
        "label": "NNTCode",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "elts-kb-post",
    "group": "6. Tri thức (KB) & Tin tức",
    "code": "WebhookOmniSendExt",
    "title": "Elts Kb Post",
    "path": "/elts-kb-post",
    "keyParam": "postCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "categoryCode",
        "label": "categoryCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "postCode",
        "csName": "PostCode",
        "label": "PostCode",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "title",
        "csName": "Title",
        "label": "Title",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryCode",
        "csName": "CategoryCode",
        "label": "CategoryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "tagList",
        "csName": "TagList",
        "label": "TagList",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "syncStatus",
        "csName": "SyncStatus",
        "label": "SyncStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "lastSyncDTimeUTC",
        "csName": "LastSyncDTimeUTC",
        "label": "LastSyncDTimeUTC",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "email-batch",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "EmailBatch",
    "title": "Email Batch",
    "path": "/email-batch",
    "keyParam": "batchCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "batchCode",
        "label": "batchCode",
        "type": "text"
      },
      {
        "name": "subject",
        "label": "subject",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "batchCode",
        "csName": "BatchCode",
        "label": "BatchCode",
        "type": "text",
        "required": false
      },
      {
        "name": "subject",
        "csName": "Subject",
        "label": "Subject",
        "type": "text",
        "required": false
      },
      {
        "name": "bodyText",
        "csName": "BodyText",
        "label": "BodyText",
        "type": "text",
        "required": false
      },
      {
        "name": "bodyHTML",
        "csName": "BodyHTML",
        "label": "BodyHTML",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "lst_Email_BatchSendEmailTo",
        "csName": "Lst_Email_BatchSendEmailTo",
        "label": "Lst_Email_BatchSendEmailTo",
        "type": "text",
        "required": false
      },
      {
        "name": "lst_Email_BatchSendEmailBCC",
        "csName": "Lst_Email_BatchSendEmailBCC",
        "label": "Lst_Email_BatchSendEmailBCC",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "establish-allocate",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "EstablishAllocate",
    "title": "Quy trình phân bổ eTicket",
    "path": "/establish-allocate",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "allocateEtCode",
        "label": "allocateEtCode",
        "type": "text"
      },
      {
        "name": "departmentCode",
        "label": "departmentCode",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "allocateETCode",
        "csName": "AllocateETCode",
        "label": "AllocateETCode",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagAllocateEven",
        "csName": "FlagAllocateEven",
        "label": "FlagAllocateEven",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAssignAgent",
        "csName": "FlagAssignAgent",
        "label": "FlagAssignAgent",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllMissedCall",
        "csName": "FlagAllMissedCall",
        "label": "FlagAllMissedCall",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "AgentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "establish-remind",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "EstablishRemind",
    "title": "Quy trình nhắc việc eTicket",
    "path": "/establish-remind",
    "keyParam": "establishId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "establishId",
        "label": "establishId",
        "type": "text"
      },
      {
        "name": "remark",
        "label": "remark",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "establishID",
        "csName": "EstablishID",
        "label": "EstablishID",
        "type": "text",
        "required": false
      },
      {
        "name": "flagNotifySystem",
        "csName": "FlagNotifySystem",
        "label": "FlagNotifySystem",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifyEmail",
        "csName": "FlagNotifyEmail",
        "label": "FlagNotifyEmail",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifySMS",
        "csName": "FlagNotifySMS",
        "label": "FlagNotifySMS",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifyZalo",
        "csName": "FlagNotifyZalo",
        "label": "FlagNotifyZalo",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "subFormCodeEmail",
        "csName": "SubFormCodeEmail",
        "label": "SubFormCodeEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "subFormCodeSMS",
        "csName": "SubFormCodeSMS",
        "label": "SubFormCodeSMS",
        "type": "text",
        "required": false
      },
      {
        "name": "subFormCodeZalo",
        "csName": "SubFormCodeZalo",
        "label": "SubFormCodeZalo",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-meta-column-ext",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "Et Meta Column Ext",
    "path": "/et-meta-column-ext",
    "keyParam": "ticketColCfgCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colDataType",
        "label": "colDataType",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketColCfgCodeSys",
        "csName": "TicketColCfgCodeSys",
        "label": "TicketColCfgCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "ColCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "ColDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "ColCaption",
        "type": "text",
        "required": false
      },
      {
        "name": "dTimeUsed",
        "csName": "DTimeUsed",
        "label": "DTimeUsed",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsColDynamic",
        "csName": "FlagIsColDynamic",
        "label": "FlagIsColDynamic",
        "type": "text",
        "required": false
      },
      {
        "name": "flagExportExcel",
        "csName": "FlagExportExcel",
        "label": "FlagExportExcel",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-meta-column-data-types",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "EtMetaColumn",
    "title": "Et Meta Column Data Types",
    "path": "/et-meta-column/data-types",
    "keyParam": "colDataType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colDataType",
        "label": "colDataType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "Mã kiểu dữ liệu",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataTypeDesc",
        "csName": "ColDataTypeDesc",
        "label": "Mô tả kiểu dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "sqlDataType",
        "csName": "SqlDataType",
        "label": "Kiểu SQL",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "displayFormat",
        "csName": "DisplayFormat",
        "label": "Định dạng hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "maxLength",
        "csName": "MaxLength",
        "label": "Độ dài tối đa",
        "type": "number",
        "required": false
      },
      {
        "name": "supportsFilter",
        "csName": "SupportsFilter",
        "label": "Hỗ trợ lọc tìm kiếm",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "sampleValue",
        "csName": "SampleValue",
        "label": "Giá trị mẫu",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-meta-column-dynamic",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "EtMetaColumn",
    "title": "Et Meta Column Dynamic",
    "path": "/et-meta-column/dynamic",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      },
      {
        "name": "colCfgCode",
        "label": "colCfgCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "Mã phiếu eTicket",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketColCfgCodeSys",
        "csName": "TicketColCfgCodeSys",
        "label": "Mã cấu hình cột eTicket",
        "type": "text",
        "required": false
      },
      {
        "name": "colValue",
        "csName": "ColValue",
        "label": "Giá trị cột động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "Mã cột động",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "Tên trường dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "Kiểu dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Khách hàng trên phiếu",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketStatus",
        "csName": "TicketStatus",
        "label": "Trạng thái eTicket",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-meta-column-operator-types",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "EtMetaColumn",
    "title": "Et Meta Column Operator Types",
    "path": "/et-meta-column/operator-types",
    "keyParam": "colOperatorType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colOperatorType",
        "label": "colOperatorType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "colOperatorType",
        "csName": "ColOperatorType",
        "label": "Mã toán tử lọc",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "colOperatorTypeDesc",
        "csName": "ColOperatorTypeDesc",
        "label": "Mô tả toán tử",
        "type": "text",
        "required": false
      },
      {
        "name": "sqlOperatorType",
        "csName": "SqlOperatorType",
        "label": "Toán tử SQL",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "symbol",
        "csName": "Symbol",
        "label": "Ký hiệu toán tử",
        "type": "text",
        "required": false
      },
      {
        "name": "appliesToTypes",
        "csName": "AppliesToTypes",
        "label": "Áp dụng cho kiểu",
        "type": "text",
        "required": false
      },
      {
        "name": "requiresSecondValue",
        "csName": "RequiresSecondValue",
        "label": "Cần giá trị thứ hai",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "exampleExpr",
        "csName": "ExampleExpr",
        "label": "Ví dụ điều kiện",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-meta-column-options",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "EtMetaColumn",
    "title": "Et Meta Column Options",
    "path": "/et-meta-column/options",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colCfgCode",
        "label": "colCfgCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketColCfgCodeSys",
        "csName": "TicketColCfgCodeSys",
        "label": "Mã cấu hình cột eTicket",
        "type": "text",
        "required": false
      },
      {
        "name": "key",
        "csName": "Key",
        "label": "Mã lựa chọn",
        "type": "text",
        "required": false
      },
      {
        "name": "value",
        "csName": "Value",
        "label": "Nhãn lựa chọn",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự",
        "type": "number",
        "required": false
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "Mã cột danh mục",
        "type": "text",
        "required": false
      },
      {
        "name": "colorHex",
        "csName": "ColorHex",
        "label": "Mã màu hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "isDefault",
        "csName": "IsDefault",
        "label": "Giá trị mặc định",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Ngày cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-meta-screen",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "EtMetaScreen",
    "title": "Et Meta Screen",
    "path": "/et-meta-screen",
    "keyParam": "codeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "codeSys",
        "label": "codeSys",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "etScrTplCodeSys",
        "csName": "ETScrTplCodeSys",
        "label": "ETScrTplCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "scrTplCode",
        "csName": "ScrTplCode",
        "label": "ScrTplCode",
        "type": "text",
        "required": false
      },
      {
        "name": "scrTplName",
        "csName": "ScrTplName",
        "label": "ScrTplName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagDefault",
        "csName": "FlagDefault",
        "label": "FlagDefault",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-ticket-org",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "EtTicketOrg",
    "title": "Et Ticket Org",
    "path": "/et-ticket-org",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      },
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "Mã phiếu eTicket",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "nntFullName",
        "csName": "NNTFullName",
        "label": "Tên đơn vị NNT",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketName",
        "csName": "TicketName",
        "label": "Tiêu đề eTicket",
        "type": "text",
        "required": false
      },
      {
        "name": "orgRole",
        "csName": "OrgRole",
        "label": "Vai trò phối hợp",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban xử lý",
        "type": "text",
        "required": false
      },
      {
        "name": "handlerAgentCode",
        "csName": "HandlerAgentCode",
        "label": "Chuyên viên đầu mối",
        "type": "text",
        "required": false
      },
      {
        "name": "coordStatus",
        "csName": "CoordStatus",
        "label": "Trạng thái phối hợp",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú phối hợp",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-ticket-rated",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "EtTicketConfigRated",
    "title": "Et Ticket Rated",
    "path": "/et-ticket-rated",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "TicketID",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "hstIdx",
        "csName": "HstIdx",
        "label": "HstIdx",
        "type": "number",
        "required": false
      },
      {
        "name": "ratedJsonInfo",
        "csName": "RatedJsonInfo",
        "label": "RatedJsonInfo",
        "type": "text",
        "required": false
      },
      {
        "name": "frmSurveyCode",
        "csName": "FrmSurveyCode",
        "label": "FrmSurveyCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagRated",
        "csName": "FlagRated",
        "label": "FlagRated",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "et-ticket-remind-work",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "EtTicketConfigRated",
    "title": "Et Ticket Remind Work",
    "path": "/et-ticket-remind-work",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      },
      {
        "name": "agentCode",
        "label": "agentCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "TicketID",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "AgentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "remindWork",
        "csName": "RemindWork",
        "label": "RemindWork",
        "type": "text",
        "required": false
      },
      {
        "name": "remindDTimeUTC",
        "csName": "RemindDTimeUTC",
        "label": "RemindDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "flagNotify",
        "csName": "FlagNotify",
        "label": "FlagNotify",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "hst-kb-post",
    "group": "6. Tri thức (KB) & Tin tức",
    "code": "HstKbPost",
    "title": "Lịch sử bài viết KB (Hst_KBPost)",
    "path": "/hst-kb-post",
    "keyParam": "hstPostNo",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "hstPostNo",
        "label": "hstPostNo",
        "type": "text"
      },
      {
        "name": "postCode",
        "label": "postCode",
        "type": "text"
      },
      {
        "name": "title",
        "label": "title",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "hstPostNo",
        "csName": "HstPostNo",
        "label": "HstPostNo",
        "type": "text",
        "required": false
      },
      {
        "name": "postCode",
        "csName": "PostCode",
        "label": "PostCode",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "title",
        "csName": "Title",
        "label": "Title",
        "type": "text",
        "required": false
      },
      {
        "name": "detail",
        "csName": "Detail",
        "label": "Detail",
        "type": "text",
        "required": false
      },
      {
        "name": "detailText",
        "csName": "DetailText",
        "label": "DetailText",
        "type": "text",
        "required": false
      },
      {
        "name": "synopsis",
        "csName": "Synopsis",
        "label": "Synopsis",
        "type": "text",
        "required": false
      },
      {
        "name": "postStatus",
        "csName": "PostStatus",
        "label": "PostStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "shareType",
        "csName": "ShareType",
        "label": "ShareType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagEdit",
        "csName": "FlagEdit",
        "label": "FlagEdit",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagShare",
        "csName": "FlagShare",
        "label": "FlagShare",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "totalView",
        "csName": "TotalView",
        "label": "TotalView",
        "type": "number",
        "required": false
      },
      {
        "name": "kbc_CategoryCode",
        "csName": "kbc_CategoryCode",
        "label": "kbc_CategoryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "kbc_CategoryName",
        "csName": "kbc_CategoryName",
        "label": "kbc_CategoryName",
        "type": "text",
        "required": false
      },
      {
        "name": "effectiveDateFrom",
        "csName": "EffectiveDateFrom",
        "label": "EffectiveDateFrom",
        "type": "text",
        "required": false
      },
      {
        "name": "effectiveDateTo",
        "csName": "EffectiveDateTo",
        "label": "EffectiveDateTo",
        "type": "text",
        "required": false
      },
      {
        "name": "publishDTime",
        "csName": "PublishDTime",
        "label": "PublishDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "hstActionType",
        "csName": "HstActionType",
        "label": "HstActionType",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "igoss-org-call",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SoundImprvCatalogCall",
    "title": "Igoss Org Call",
    "path": "/igoss-org-call",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgCallId",
        "csName": "SrcOrgCallId",
        "label": "ID Tổng đài đơn vị",
        "type": "number",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Tên cấu hình",
        "type": "text",
        "required": false
      },
      {
        "name": "isNetwork",
        "csName": "IsNetwork",
        "label": "Áp dụng toàn mạng",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "sipDomain",
        "csName": "SipDomain",
        "label": "Tên miền SIP PBX",
        "type": "text",
        "required": false
      },
      {
        "name": "trunkCode",
        "csName": "TrunkCode",
        "label": "Mã đường truyền Trunk",
        "type": "text",
        "required": false
      },
      {
        "name": "hotlineNumber",
        "csName": "HotlineNumber",
        "label": "Đầu số Hotline",
        "type": "text",
        "required": false
      },
      {
        "name": "maxConcurrentCalls",
        "csName": "MaxConcurrentCalls",
        "label": "Số cuộc gọi đồng thời",
        "type": "number",
        "required": false
      },
      {
        "name": "recordingRetentionDays",
        "csName": "RecordingRetentionDays",
        "label": "Lưu ghi âm (ngày)",
        "type": "number",
        "required": false
      },
      {
        "name": "regionCode",
        "csName": "RegionCode",
        "label": "Khu vực tổng đài",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "image-private-config",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "ZaloOaChannel",
    "title": "Image Private Config",
    "path": "/image-private-config",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "jsonListImage",
        "csName": "JsonListImage",
        "label": "Cấu hình ảnh JSON",
        "type": "text",
        "required": false
      },
      {
        "name": "storageProvider",
        "csName": "StorageProvider",
        "label": "Nhà cung cấp lưu trữ",
        "type": "text",
        "required": false
      },
      {
        "name": "privateBucketName",
        "csName": "PrivateBucketName",
        "label": "Tên Bucket riêng tư",
        "type": "text",
        "required": false
      },
      {
        "name": "maxFileSizeMb",
        "csName": "MaxFileSizeMb",
        "label": "Dung lượng tối đa (MB)",
        "type": "number",
        "required": false
      },
      {
        "name": "allowedExtensions",
        "csName": "AllowedExtensions",
        "label": "Định dạng cho phép",
        "type": "text",
        "required": false
      },
      {
        "name": "watermarkEnabled",
        "csName": "WatermarkEnabled",
        "label": "Đóng dấu bản quyền",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "retentionDays",
        "csName": "RetentionDays",
        "label": "Thời hạn lưu trữ (ngày)",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Ngày cập nhật",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "inos-biz-field",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "TaxPaymentConfig",
    "title": "Inos Biz Field",
    "path": "/inos-biz-field",
    "keyParam": "bizFieldCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "bizFieldCode",
        "label": "bizFieldCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "bizFieldCode",
        "csName": "BizFieldCode",
        "label": "Mã lĩnh vực",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "bizFieldName",
        "csName": "BizFieldName",
        "label": "Tên lĩnh vực",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "industryGroup",
        "csName": "IndustryGroup",
        "label": "Nhóm ngành nghề",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultSlaTier",
        "csName": "DefaultSlaTier",
        "label": "Hạng SLA khuyến nghị",
        "type": "text",
        "required": false
      },
      {
        "name": "priorityWeight",
        "csName": "PriorityWeight",
        "label": "Trọng số ưu tiên",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả ngành nghề",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "inos-license",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "InosLicense",
    "title": "Quản lý License Inos",
    "path": "/inos-license",
    "keyParam": "licenseCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      },
      {
        "name": "licenseCode",
        "label": "licenseCode",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "licenseCode",
        "csName": "LicenseCode",
        "label": "LicenseCode",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "packageId",
        "csName": "PackageId",
        "label": "PackageId",
        "type": "text",
        "required": false
      },
      {
        "name": "packageName",
        "csName": "PackageName",
        "label": "PackageName",
        "type": "text",
        "required": false
      },
      {
        "name": "startDate",
        "csName": "StartDate",
        "label": "StartDate",
        "type": "date",
        "required": false
      },
      {
        "name": "endDate",
        "csName": "EndDate",
        "label": "EndDate",
        "type": "date",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "orderStatus",
        "csName": "OrderStatus",
        "label": "OrderStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "orderType",
        "csName": "OrderType",
        "label": "OrderType",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "inos-org-invite",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "InosMaster",
    "title": "Inos Org Invite",
    "path": "/inos-org-invite",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      },
      {
        "name": "email",
        "label": "email",
        "type": "text"
      },
      {
        "name": "active",
        "label": "active",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoId",
        "csName": "AutoId",
        "label": "AutoId",
        "type": "number",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "uuid",
        "csName": "UUID",
        "label": "UUID",
        "type": "text",
        "required": false
      },
      {
        "name": "userId",
        "csName": "UserId",
        "label": "UserId",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false
      },
      {
        "name": "orgAdmin",
        "csName": "OrgAdmin",
        "label": "OrgAdmin",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "active",
        "csName": "Active",
        "label": "Active",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "inos-org-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "InosMaster",
    "title": "Inos Org User",
    "path": "/inos-org-user",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      },
      {
        "name": "userId",
        "label": "userId",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "userId",
        "csName": "UserId",
        "label": "UserId",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "role",
        "csName": "Role",
        "label": "Role",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "inos-package",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "InosMaster",
    "title": "Inos Package",
    "path": "/inos-package",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      },
      {
        "name": "packageId",
        "label": "packageId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "mst",
        "csName": "MST",
        "label": "Mã số thuế",
        "type": "text",
        "required": false
      },
      {
        "name": "packageId",
        "csName": "PackageId",
        "label": "Mã gói dịch vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "packageName",
        "csName": "PackageName",
        "label": "Tên gói dịch vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "maxAgents",
        "csName": "MaxAgents",
        "label": "Số Agent tối đa",
        "type": "number",
        "required": false
      },
      {
        "name": "monthlyFeeVnd",
        "csName": "MonthlyFeeVnd",
        "label": "Phí thuê bao/tháng (VNĐ)",
        "type": "number",
        "required": false
      },
      {
        "name": "effectiveDate",
        "csName": "EffectiveDate",
        "label": "Ngày hiệu lực",
        "type": "text",
        "required": false
      },
      {
        "name": "expiredDate",
        "csName": "ExpiredDate",
        "label": "Ngày hết hạn",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "inos-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "InosMaster",
    "title": "Inos User",
    "path": "/inos-user",
    "keyParam": "email",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      },
      {
        "name": "email",
        "label": "email",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "password",
        "csName": "Password",
        "label": "Password",
        "type": "text",
        "required": false
      },
      {
        "name": "language",
        "csName": "Language",
        "label": "Language",
        "type": "text",
        "required": false
      },
      {
        "name": "timeZone",
        "csName": "TimeZone",
        "label": "TimeZone",
        "type": "number",
        "required": false
      },
      {
        "name": "uuid",
        "csName": "UUID",
        "label": "UUID",
        "type": "text",
        "required": false
      },
      {
        "name": "inosUserId",
        "csName": "InosUserId",
        "label": "InosUserId",
        "type": "text",
        "required": false
      },
      {
        "name": "flagEmailActivate",
        "csName": "FlagEmailActivate",
        "label": "FlagEmailActivate",
        "type": "text",
        "required": false
      },
      {
        "name": "flagAdmin",
        "csName": "FlagAdmin",
        "label": "FlagAdmin",
        "type": "text",
        "required": false
      },
      {
        "name": "flagEmailSend",
        "csName": "FlagEmailSend",
        "label": "FlagEmailSend",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "invoice-custom-field",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Invoice Custom Field",
    "path": "/invoice-custom-field",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "invoiceCustomFieldCode",
        "csName": "InvoiceCustomFieldCode",
        "label": "InvoiceCustomFieldCode",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceCustomFieldName",
        "csName": "InvoiceCustomFieldName",
        "label": "InvoiceCustomFieldName",
        "type": "text",
        "required": false
      },
      {
        "name": "dbPhysicalType",
        "csName": "DBPhysicalType",
        "label": "DBPhysicalType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "invoice-dtl-custom-field",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Invoice Dtl Custom Field",
    "path": "/invoice-dtl-custom-field",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "invoiceDtlCustomFieldCode",
        "csName": "InvoiceDtlCustomFieldCode",
        "label": "InvoiceDtlCustomFieldCode",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceDtlCustomFieldName",
        "csName": "InvoiceDtlCustomFieldName",
        "label": "InvoiceDtlCustomFieldName",
        "type": "text",
        "required": false
      },
      {
        "name": "dbPhysicalType",
        "csName": "DBPhysicalType",
        "label": "DBPhysicalType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "invoice-temp-group",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Invoice Temp Group",
    "path": "/invoice-temp-group",
    "keyParam": "grpCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "grpCode",
        "label": "grpCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "invoiceTGroupCode",
        "csName": "InvoiceTGroupCode",
        "label": "InvoiceTGroupCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "vatType",
        "csName": "VATType",
        "label": "VATType",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceTGroupName",
        "csName": "InvoiceTGroupName",
        "label": "InvoiceTGroupName",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceTGroupBody",
        "csName": "InvoiceTGroupBody",
        "label": "InvoiceTGroupBody",
        "type": "text",
        "required": false
      },
      {
        "name": "filePathThumbnail",
        "csName": "FilePathThumbnail",
        "label": "FilePathThumbnail",
        "type": "text",
        "required": false
      },
      {
        "name": "spec_Prd_Type",
        "csName": "Spec_Prd_Type",
        "label": "Spec_Prd_Type",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "kb-category",
    "group": "6. Tri thức (KB) & Tin tức",
    "code": "KbCategory",
    "title": "Danh mục Tri thức (KB_Category)",
    "path": "/kb-category",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "categoryCode",
        "csName": "CategoryCode",
        "label": "CategoryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryParentCode",
        "csName": "CategoryParentCode",
        "label": "CategoryParentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryName",
        "csName": "CategoryName",
        "label": "CategoryName",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryDesc",
        "csName": "CategoryDesc",
        "label": "CategoryDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "slug",
        "csName": "Slug",
        "label": "Slug",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "cateShareType",
        "csName": "CateShareType",
        "label": "CateShareType",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "kb-post-category",
    "group": "6. Tri thức (KB) & Tin tức",
    "code": "KbCategory",
    "title": "Bài viết theo Danh mục KB",
    "path": "/kb-post-category",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "postCode",
        "label": "postCode",
        "type": "text"
      },
      {
        "name": "categoryCode",
        "label": "categoryCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "postCode",
        "csName": "PostCode",
        "label": "Mã bài viết KB",
        "type": "text",
        "required": false
      },
      {
        "name": "orgID",
        "csName": "OrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryCode",
        "csName": "CategoryCode",
        "label": "Mã danh mục",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "kbc_CategoryName",
        "csName": "kbc_CategoryName",
        "label": "Tên danh mục KB",
        "type": "text",
        "required": false
      },
      {
        "name": "postTitle",
        "csName": "PostTitle",
        "label": "Tiêu đề bài viết KB",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự hiển thị",
        "type": "number",
        "required": false
      },
      {
        "name": "isPrimary",
        "csName": "IsPrimary",
        "label": "Danh mục chính",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "kb-post-share-type",
    "group": "6. Tri thức (KB) & Tin tức",
    "code": "KbCategory",
    "title": "Quyền chia sẻ bài viết KB",
    "path": "/kb-post-share-type",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "postCode",
        "label": "postCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "postCode",
        "csName": "PostCode",
        "label": "Mã bài viết KB",
        "type": "text",
        "required": false
      },
      {
        "name": "orgID",
        "csName": "OrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "cateShareType",
        "csName": "CateShareType",
        "label": "Kiểu chia sẻ",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "postTitle",
        "csName": "PostTitle",
        "label": "Tiêu đề bài viết",
        "type": "text",
        "required": false
      },
      {
        "name": "visibilityScope",
        "csName": "VisibilityScope",
        "label": "Phạm vi hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "targetDepartments",
        "csName": "TargetDepartments",
        "label": "Phòng ban áp dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "manage-notify",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "SubmissionOaNotify",
    "title": "Manage Notify",
    "path": "/manage-notify",
    "keyParam": "userCode",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "Mã người dùng",
        "type": "text",
        "required": true
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "Tên người dùng",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "userEmail",
        "csName": "UserEmail",
        "label": "Email nhận thông báo",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban",
        "type": "text",
        "required": false
      },
      {
        "name": "notifyChannels",
        "csName": "NotifyChannels",
        "label": "Kênh nhận cảnh báo",
        "type": "text",
        "required": false
      },
      {
        "name": "receiveSlaBreach",
        "csName": "ReceiveSlaBreach",
        "label": "Cảnh báo vi phạm SLA",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "receiveMissedCall",
        "csName": "ReceiveMissedCall",
        "label": "Cảnh báo cuộc gọi nhỡ",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "md-meta-col-group",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "Md Meta Col Group",
    "path": "/md-meta-col-group",
    "keyParam": "colGrpCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "scrTplCodeSys",
        "label": "scrTplCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "colGrpCodeSys",
        "csName": "ColGrpCodeSys",
        "label": "ColGrpCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "scrTplCodeSys",
        "csName": "ScrTplCodeSys",
        "label": "ScrTplCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "colGrpCode",
        "csName": "ColGrpCode",
        "label": "ColGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colGrpName",
        "csName": "ColGrpName",
        "label": "ColGrpName",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "OrderIdx",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "md-meta-col-group-spec",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "ChannelColumnConfig",
    "title": "Md Meta Col Group Spec",
    "path": "/md-meta-col-group-spec",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colGrpCodeSys",
        "label": "colGrpCodeSys",
        "type": "text"
      },
      {
        "name": "colCodeSys",
        "label": "colCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "colGrpCodeSys",
        "csName": "ColGrpCodeSys",
        "label": "ColGrpCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "colCodeSys",
        "csName": "ColCodeSys",
        "label": "ColCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "colOperatorType",
        "csName": "ColOperatorType",
        "label": "ColOperatorType",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "OrderIdx",
        "type": "number",
        "required": false
      },
      {
        "name": "jsonRenderParams",
        "csName": "JsonRenderParams",
        "label": "JsonRenderParams",
        "type": "text",
        "required": false
      },
      {
        "name": "jsonListOption",
        "csName": "JsonListOption",
        "label": "JsonListOption",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsNotNull",
        "csName": "FlagIsNotNull",
        "label": "FlagIsNotNull",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagIsCheckDuplicate",
        "csName": "FlagIsCheckDuplicate",
        "label": "FlagIsCheckDuplicate",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagIsQuery",
        "csName": "FlagIsQuery",
        "label": "FlagIsQuery",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "ColCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "ColCaption",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "ColDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsColDynamic",
        "csName": "FlagIsColDynamic",
        "label": "FlagIsColDynamic",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "sqlOperatorType",
        "csName": "SqlOperatorType",
        "label": "SqlOperatorType",
        "type": "text",
        "required": false
      },
      {
        "name": "mdmc_JsonListOption",
        "csName": "mdmc_JsonListOption",
        "label": "mdmc_JsonListOption",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "md-meta-column",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "CustomerContactExt",
    "title": "Md Meta Column",
    "path": "/md-meta-column",
    "keyParam": "colCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "colCodeSys",
        "label": "colCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "colCodeSys",
        "csName": "ColCodeSys",
        "label": "ColCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "colCode",
        "csName": "ColCode",
        "label": "ColCode",
        "type": "text",
        "required": false
      },
      {
        "name": "colDataType",
        "csName": "ColDataType",
        "label": "ColDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "colCaption",
        "csName": "ColCaption",
        "label": "ColCaption",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "md-meta-screen-template",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "Md Meta Screen Template",
    "path": "/md-meta-screen-template",
    "keyParam": "scrTplCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "scrTplCodeSys",
        "label": "scrTplCodeSys",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "scrTplCodeSys",
        "csName": "ScrTplCodeSys",
        "label": "ScrTplCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "scrTplCode",
        "csName": "ScrTplCode",
        "label": "ScrTplCode",
        "type": "text",
        "required": false
      },
      {
        "name": "scrTplName",
        "csName": "ScrTplName",
        "label": "ScrTplName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-agent",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "RptSvUserCksAgent",
    "title": "Tổng đài viên (Mst_Agent)",
    "path": "/mst-agent",
    "keyParam": "agentCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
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
    "fields": [
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "AgentCode",
        "type": "text",
        "required": true
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": false
      },
      {
        "name": "agentName",
        "csName": "AgentName",
        "label": "AgentName",
        "type": "text",
        "required": false
      },
      {
        "name": "agentAddress",
        "csName": "AgentAddress",
        "label": "AgentAddress",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-area",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstLocation",
    "title": "Khu vực (Mst_Area)",
    "path": "/mst-area",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "areaCode",
        "label": "areaCode",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "AreaCode",
        "type": "text",
        "required": false
      },
      {
        "name": "areaCodeParent",
        "csName": "AreaCodeParent",
        "label": "AreaCodeParent",
        "type": "text",
        "required": false
      },
      {
        "name": "areaBUCode",
        "csName": "AreaBUCode",
        "label": "AreaBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "areaBUPattern",
        "csName": "AreaBUPattern",
        "label": "AreaBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "areaLevel",
        "csName": "AreaLevel",
        "label": "AreaLevel",
        "type": "text",
        "required": false
      },
      {
        "name": "areaName",
        "csName": "AreaName",
        "label": "AreaName",
        "type": "text",
        "required": false
      },
      {
        "name": "areaDesc",
        "csName": "AreaDesc",
        "label": "AreaDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-attribute",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Mst Attribute",
    "path": "/mst-attribute",
    "keyParam": "attributeCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "attributeCode",
        "label": "attributeCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "attributeCode",
        "csName": "AttributeCode",
        "label": "Mã thuộc tính",
        "type": "text",
        "required": true
      },
      {
        "name": "attributeName",
        "csName": "AttributeName",
        "label": "Tên thuộc tính",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "dataType",
        "csName": "DataType",
        "label": "Kiểu dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "unitOfMeasure",
        "csName": "UnitOfMeasure",
        "label": "Đơn vị đo",
        "type": "text",
        "required": false
      },
      {
        "name": "isVariantAxis",
        "csName": "IsVariantAxis",
        "label": "Trục phân loại biến thể",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "isWarrantyRelevant",
        "csName": "IsWarrantyRelevant",
        "label": "Ảnh hưởng bảo hành",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả thuộc tính",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-biz-column",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "OmniChannelBiz",
    "title": "Mst Biz Column",
    "path": "/mst-biz-column",
    "keyParam": "bizType",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "bizType",
        "label": "bizType",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "bizType",
        "csName": "BizType",
        "label": "BizType",
        "type": "text",
        "required": true
      },
      {
        "name": "bizCol",
        "csName": "BizCol",
        "label": "BizCol",
        "type": "text",
        "required": false
      },
      {
        "name": "bizColType",
        "csName": "BizColType",
        "label": "BizColType",
        "type": "text",
        "required": false
      },
      {
        "name": "bizColName",
        "csName": "BizColName",
        "label": "BizColName",
        "type": "text",
        "required": false
      },
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "CountryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-biz-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "OmniChannelBiz",
    "title": "Mst Biz Type",
    "path": "/mst-biz-type",
    "keyParam": "bizType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "bizType",
        "label": "bizType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "bizType",
        "csName": "BizType",
        "label": "Loại nghiệp vụ",
        "type": "text",
        "required": true
      },
      {
        "name": "bizTypeName",
        "csName": "BizTypeName",
        "label": "Tên loại nghiệp vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "moduleScope",
        "csName": "ModuleScope",
        "label": "Phân hệ áp dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultWorkflowCode",
        "csName": "DefaultWorkflowCode",
        "label": "Quy trình mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "slaEnabled",
        "csName": "SlaEnabled",
        "label": "Áp dụng SLA",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "sortOrder",
        "csName": "SortOrder",
        "label": "Thứ tự hiển thị",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả nghiệp vụ",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-brand",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "MstPartnerDealer",
    "title": "Thương hiệu (Mst_Brand)",
    "path": "/mst-brand",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "brandCode",
        "csName": "BrandCode",
        "label": "BrandCode",
        "type": "text",
        "required": false
      },
      {
        "name": "brandName",
        "csName": "BrandName",
        "label": "BrandName",
        "type": "text",
        "required": false
      },
      {
        "name": "networkBrandCode",
        "csName": "NetworkBrandCode",
        "label": "NetworkBrandCode",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-bulletin-type",
    "group": "6. Tri thức (KB) & Tin tức",
    "code": "BulletinShareParam",
    "title": "Mst Bulletin Type",
    "path": "/mst-bulletin-type",
    "keyParam": "bulletinType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "bulletinType",
        "label": "bulletinType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "bulletinType",
        "csName": "BulletinType",
        "label": "Mã loại bản tin",
        "type": "text",
        "required": true
      },
      {
        "name": "bulletinTypeName",
        "csName": "BulletinTypeName",
        "label": "Tên loại bản tin",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "priorityLevel",
        "csName": "PriorityLevel",
        "label": "Mức ưu tiên bản tin",
        "type": "text",
        "required": false
      },
      {
        "name": "targetAudience",
        "csName": "TargetAudience",
        "label": "Đối tượng nhận tin",
        "type": "text",
        "required": false
      },
      {
        "name": "requireAck",
        "csName": "RequireAck",
        "label": "Yêu cầu xác nhận đã đọc",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "retentionDays",
        "csName": "RetentionDays",
        "label": "Số ngày lưu bản tin",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả loại bản tin",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-campaign-column-config",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "ColumnConfigCatalog",
    "title": "Mst Campaign Column Config",
    "path": "/mst-campaign-column-config",
    "keyParam": "codeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "campaignColCfgCodeSys",
        "csName": "CampaignColCfgCodeSys",
        "label": "CampaignColCfgCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignColCfgCode",
        "csName": "CampaignColCfgCode",
        "label": "CampaignColCfgCode",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignColCfgDataType",
        "csName": "CampaignColCfgDataType",
        "label": "CampaignColCfgDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignColCfgName",
        "csName": "CampaignColCfgName",
        "label": "CampaignColCfgName",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignColCfgDateUse",
        "csName": "CampaignColCfgDateUse",
        "label": "CampaignColCfgDateUse",
        "type": "text",
        "required": false
      },
      {
        "name": "jsonListOption",
        "csName": "JsonListOption",
        "label": "JsonListOption",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsDynamic",
        "csName": "FlagIsDynamic",
        "label": "FlagIsDynamic",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-campaign-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstCampaignType",
    "title": "Loại chiến dịch (Mst_CampaignType)",
    "path": "/mst-campaign-type",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "campaignTypeCode",
        "label": "campaignTypeCode",
        "type": "text"
      },
      {
        "name": "campaignTypeName",
        "label": "campaignTypeName",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "campaignTypeCode",
        "csName": "CampaignTypeCode",
        "label": "CampaignTypeCode",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignTypeName",
        "csName": "CampaignTypeName",
        "label": "CampaignTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "campaignTypeDesc",
        "csName": "CampaignTypeDesc",
        "label": "CampaignTypeDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-cate-share-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "BulletinShareParam",
    "title": "Mst Cate Share Type",
    "path": "/mst-cate-share-type",
    "keyParam": "cateShareType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "cateShareType",
        "label": "cateShareType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cateShareType",
        "csName": "CateShareType",
        "label": "CateShareType",
        "type": "text",
        "required": true
      },
      {
        "name": "cateShareTypeName",
        "csName": "CateShareTypeName",
        "label": "CateShareTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "OrderIdx",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "mst-channel-call",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "ChannelColumnConfig",
    "title": "Mst Channel Call",
    "path": "/mst-channel-call",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": true,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsCreateETIncoming",
        "csName": "FlagIsCreateETIncoming",
        "label": "FlagIsCreateETIncoming",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreETByCancelCall",
        "csName": "FlagCreETByCancelCall",
        "label": "FlagCreETByCancelCall",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreETByRejectCall",
        "csName": "FlagCreETByRejectCall",
        "label": "FlagCreETByRejectCall",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreETByCallOut",
        "csName": "FlagCreETByCallOut",
        "label": "FlagCreETByCallOut",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreETByInternalIn",
        "csName": "FlagCreETByInternalIn",
        "label": "FlagCreETByInternalIn",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreETByInternalOut",
        "csName": "FlagCreETByInternalOut",
        "label": "FlagCreETByInternalOut",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByCallIn",
        "csName": "FlagCreSVByCallIn",
        "label": "FlagCreSVByCallIn",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByCallOut",
        "csName": "FlagCreSVByCallOut",
        "label": "FlagCreSVByCallOut",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByCancelCall",
        "csName": "FlagCreSVByCancelCall",
        "label": "FlagCreSVByCancelCall",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByRejectCall",
        "csName": "FlagCreSVByRejectCall",
        "label": "FlagCreSVByRejectCall",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByInternalIn",
        "csName": "FlagCreSVByInternalIn",
        "label": "FlagCreSVByInternalIn",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByInternalOut",
        "csName": "FlagCreSVByInternalOut",
        "label": "FlagCreSVByInternalOut",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagCreSVByCreditFundFrom",
        "csName": "FlagCreSVByCreditFundFrom",
        "label": "FlagCreSVByCreditFundFrom",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-channel-email-config",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "OmniChannelBiz",
    "title": "Mst Channel Email Config",
    "path": "/mst-channel-email-config",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "mailFrom",
        "label": "mailFrom",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "mailFrom",
        "csName": "MailFrom",
        "label": "MailFrom",
        "type": "text",
        "required": false
      },
      {
        "name": "mailTo",
        "csName": "MailTo",
        "label": "MailTo",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsDelete",
        "csName": "FlagIsDelete",
        "label": "FlagIsDelete",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-channel-sms",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "OmniChannelBiz",
    "title": "Mst Channel Sms",
    "path": "/mst-channel-sms",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "channelSMSCode",
        "csName": "ChannelSMSCode",
        "label": "ChannelSMSCode",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "brandName",
        "csName": "BrandName",
        "label": "BrandName",
        "type": "text",
        "required": false
      },
      {
        "name": "provider",
        "csName": "Provider",
        "label": "Provider",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-channel-type",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "ChannelColumnConfig",
    "title": "Mst Channel Type",
    "path": "/mst-channel-type",
    "keyParam": "channelType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "channelType",
        "label": "channelType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "channelType",
        "csName": "ChannelType",
        "label": "Mã loại kênh",
        "type": "text",
        "required": true
      },
      {
        "name": "channelTypeName",
        "csName": "ChannelTypeName",
        "label": "Tên loại kênh",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryGroup",
        "csName": "CategoryGroup",
        "label": "Nhóm kênh tương tác",
        "type": "text",
        "required": false
      },
      {
        "name": "slaFirstResponseMin",
        "csName": "SlaFirstResponseMin",
        "label": "SLA phản hồi đầu (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "supportsAttachment",
        "csName": "SupportsAttachment",
        "label": "Hỗ trợ tệp đính kèm",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "webhookEndpoint",
        "csName": "WebhookEndpoint",
        "label": "Endpoint Webhook đồng bộ",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả kênh tiếp nhận",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-column-config",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "ChannelColumnConfig",
    "title": "Mst Column Config",
    "path": "/mst-column-config",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "tableName",
        "label": "tableName",
        "type": "text"
      },
      {
        "name": "columnName",
        "label": "columnName",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoId",
        "csName": "AutoId",
        "label": "AutoId",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "columnConfigGrpCode",
        "csName": "ColumnConfigGrpCode",
        "label": "ColumnConfigGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "tableName",
        "csName": "TableName",
        "label": "TableName",
        "type": "text",
        "required": false
      },
      {
        "name": "columnName",
        "csName": "ColumnName",
        "label": "ColumnName",
        "type": "text",
        "required": false
      },
      {
        "name": "columnFormat",
        "csName": "ColumnFormat",
        "label": "ColumnFormat",
        "type": "text",
        "required": false
      },
      {
        "name": "columnDesc",
        "csName": "ColumnDesc",
        "label": "ColumnDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-column-config-group",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "ColumnConfigCatalog",
    "title": "Mst Column Config Group",
    "path": "/mst-column-config-group",
    "keyParam": "grpCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "grpCode",
        "label": "grpCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "columnConfigGrpCode",
        "csName": "ColumnConfigGrpCode",
        "label": "ColumnConfigGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "columnGrpName",
        "csName": "ColumnGrpName",
        "label": "ColumnGrpName",
        "type": "text",
        "required": false
      },
      {
        "name": "columnGrpFormat",
        "csName": "ColumnGrpFormat",
        "label": "ColumnGrpFormat",
        "type": "text",
        "required": false
      },
      {
        "name": "columnGrpDesc",
        "csName": "ColumnGrpDesc",
        "label": "ColumnGrpDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-contact-channel",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "ColumnConfigCatalog",
    "title": "Mst Contact Channel",
    "path": "/mst-contact-channel",
    "keyParam": "channel",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "channel",
        "label": "channel",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "contactChannel",
        "csName": "ContactChannel",
        "label": "ContactChannel",
        "type": "text",
        "required": false
      },
      {
        "name": "agentContactChannelName",
        "csName": "AgentContactChannelName",
        "label": "AgentContactChannelName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerContactChannelName",
        "csName": "CustomerContactChannelName",
        "label": "CustomerContactChannelName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUseType",
        "csName": "FlagUseType",
        "label": "FlagUseType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-country",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "NetworkSeqRptAdmin",
    "title": "Quốc gia (Mst_Country)",
    "path": "/mst-country",
    "keyParam": "countryCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "countryCode",
        "label": "countryCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "Mã quốc gia",
        "type": "text",
        "required": true
      },
      {
        "name": "countryName",
        "csName": "CountryName",
        "label": "Tên quốc gia",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "isoAlpha3",
        "csName": "IsoAlpha3",
        "label": "Mã ISO Alpha-3",
        "type": "text",
        "required": false
      },
      {
        "name": "dialCode",
        "csName": "DialCode",
        "label": "Mã vùng điện thoại",
        "type": "text",
        "required": false
      },
      {
        "name": "currencyCode",
        "csName": "CurrencyCode",
        "label": "Mã tiền tệ",
        "type": "text",
        "required": false
      },
      {
        "name": "timeZoneOffset",
        "csName": "TimeZoneOffset",
        "label": "Múi giờ mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "languageCode",
        "csName": "LanguageCode",
        "label": "Ngôn ngữ chính",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-currency-ex",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "FinanceGovCatalog",
    "title": "Tỷ giá ngoại tệ (Mst_CurrencyEx)",
    "path": "/mst-currency-ex",
    "keyParam": "currencyCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "currencyCode",
        "label": "currencyCode",
        "type": "text"
      },
      {
        "name": "baseCurrencyCode",
        "label": "baseCurrencyCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "currencyCode",
        "csName": "CurrencyCode",
        "label": "CurrencyCode",
        "type": "text",
        "required": true
      },
      {
        "name": "currencyName",
        "csName": "CurrencyName",
        "label": "CurrencyName",
        "type": "text",
        "required": false
      },
      {
        "name": "baseCurrencyCode",
        "csName": "BaseCurrencyCode",
        "label": "BaseCurrencyCode",
        "type": "text",
        "required": false
      },
      {
        "name": "buyRate",
        "csName": "BuyRate",
        "label": "BuyRate",
        "type": "number",
        "required": false
      },
      {
        "name": "sellRate",
        "csName": "SellRate",
        "label": "SellRate",
        "type": "number",
        "required": false
      },
      {
        "name": "updatedTime",
        "csName": "UpdatedTime",
        "label": "UpdatedTime",
        "type": "text",
        "required": false
      },
      {
        "name": "interEx",
        "csName": "InterEx",
        "label": "InterEx",
        "type": "number",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-email",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "Email Khách hàng (Mst_CustomerEmail)",
    "path": "/mst-customer-email",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "ctmEmail",
        "csName": "CtmEmail",
        "label": "CtmEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "flagDefault",
        "csName": "FlagDefault",
        "label": "FlagDefault",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-gov-id",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "Giấy tờ tùy thân KH (Mst_CustomerGovID)",
    "path": "/mst-customer-gov-id",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "govIDType",
        "csName": "GovIDType",
        "label": "GovIDType",
        "type": "text",
        "required": false
      },
      {
        "name": "govID",
        "csName": "GovID",
        "label": "GovID",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-group",
    "group": "3. Khách hàng & Liên hệ",
    "code": "MstCustomerCatalog",
    "title": "Nhóm khách hàng (Mst_CustomerGroup)",
    "path": "/mst-customer-group",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerGrpCode",
        "csName": "CustomerGrpCode",
        "label": "CustomerGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpCodeParent",
        "csName": "CustomerGrpCodeParent",
        "label": "CustomerGrpCodeParent",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpBUCode",
        "csName": "CustomerGrpBUCode",
        "label": "CustomerGrpBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpBUPattern",
        "csName": "CustomerGrpBUPattern",
        "label": "CustomerGrpBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpLevel",
        "csName": "CustomerGrpLevel",
        "label": "CustomerGrpLevel",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpName",
        "csName": "CustomerGrpName",
        "label": "CustomerGrpName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpDesc",
        "csName": "CustomerGrpDesc",
        "label": "CustomerGrpDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-group-images",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "Mst Customer Group Images",
    "path": "/mst-customer-group-images",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "grpCode",
        "label": "grpCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoID",
        "csName": "AutoID",
        "label": "AutoID",
        "type": "number",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpCode",
        "csName": "CustomerGrpCode",
        "label": "CustomerGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "imagePath",
        "csName": "ImagePath",
        "label": "ImagePath",
        "type": "text",
        "required": false
      },
      {
        "name": "imageName",
        "csName": "ImageName",
        "label": "ImageName",
        "type": "text",
        "required": false
      },
      {
        "name": "imageDesc",
        "csName": "ImageDesc",
        "label": "ImageDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagPrimaryImage",
        "csName": "FlagPrimaryImage",
        "label": "FlagPrimaryImage",
        "type": "text",
        "required": false
      },
      {
        "name": "imageSpec",
        "csName": "ImageSpec",
        "label": "ImageSpec",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-nnt",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "Mst Customer Nnt",
    "path": "/mst-customer-nnt",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerNNTCode",
        "csName": "CustomerNNTCode",
        "label": "CustomerNNTCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "accCenterCode",
        "csName": "AccCenterCode",
        "label": "AccCenterCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTName",
        "csName": "CustomerNNTName",
        "label": "CustomerNNTName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTType",
        "csName": "CustomerNNTType",
        "label": "CustomerNNTType",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTAddress",
        "csName": "CustomerNNTAddress",
        "label": "CustomerNNTAddress",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTEmail",
        "csName": "CustomerNNTEmail",
        "label": "CustomerNNTEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTPhone",
        "csName": "CustomerNNTPhone",
        "label": "CustomerNNTPhone",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTFax",
        "csName": "CustomerNNTFax",
        "label": "CustomerNNTFax",
        "type": "text",
        "required": false
      },
      {
        "name": "contactName",
        "csName": "ContactName",
        "label": "ContactName",
        "type": "text",
        "required": false
      },
      {
        "name": "contactPhone",
        "csName": "ContactPhone",
        "label": "ContactPhone",
        "type": "text",
        "required": false
      },
      {
        "name": "contactEmail",
        "csName": "ContactEmail",
        "label": "ContactEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTDOB",
        "csName": "CustomerNNTDOB",
        "label": "CustomerNNTDOB",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": false
      },
      {
        "name": "accNo",
        "csName": "AccNo",
        "label": "AccNo",
        "type": "text",
        "required": false
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "BankName",
        "type": "text",
        "required": false
      },
      {
        "name": "govIDType",
        "csName": "GovIDType",
        "label": "GovIDType",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-nnt-type",
    "group": "3. Khách hàng & Liên hệ",
    "code": "RptSvUserCksAgent",
    "title": "Mst Customer Nnt Type",
    "path": "/mst-customer-nnt-type",
    "keyParam": "typeCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "typeCode",
        "label": "typeCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerNNTType",
        "csName": "CustomerNNTType",
        "label": "Mã loại KH NNT",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTTypeName",
        "csName": "CustomerNNTTypeName",
        "label": "Tên loại KH NNT",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "taxGroupCode",
        "csName": "TaxGroupCode",
        "label": "Nhóm đối tượng thuế",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceRequired",
        "csName": "InvoiceRequired",
        "label": "Bắt buộc xuất HĐĐT",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "defaultPaymentTermDays",
        "csName": "DefaultPaymentTermDays",
        "label": "Hạn thanh toán (ngày)",
        "type": "number",
        "required": false
      },
      {
        "name": "creditLimitVnd",
        "csName": "CreditLimitVnd",
        "label": "Hạn mức công nợ (VNĐ)",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-phone",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerContactExt",
    "title": "SĐT Khách hàng (Mst_CustomerPhone)",
    "path": "/mst-customer-phone",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "ctmPhoneNo",
        "csName": "CtmPhoneNo",
        "label": "CtmPhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "flagDefault",
        "csName": "FlagDefault",
        "label": "FlagDefault",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-source",
    "group": "3. Khách hàng & Liên hệ",
    "code": "MstCustomerCatalog",
    "title": "Nguồn khách hàng (Mst_CustomerSource)",
    "path": "/mst-customer-source",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerSourceCode",
        "csName": "CustomerSourceCode",
        "label": "CustomerSourceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceCodeParent",
        "csName": "CustomerSourceCodeParent",
        "label": "CustomerSourceCodeParent",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceBUCode",
        "csName": "CustomerSourceBUCode",
        "label": "CustomerSourceBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceBUPattern",
        "csName": "CustomerSourceBUPattern",
        "label": "CustomerSourceBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceLevel",
        "csName": "CustomerSourceLevel",
        "label": "CustomerSourceLevel",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceName",
        "csName": "CustomerSourceName",
        "label": "CustomerSourceName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceDesc",
        "csName": "CustomerSourceDesc",
        "label": "CustomerSourceDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "functionActionType",
        "csName": "FunctionActionType",
        "label": "FunctionActionType",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-type",
    "group": "3. Khách hàng & Liên hệ",
    "code": "MstCustomerCatalog",
    "title": "Loại khách hàng (Mst_CustomerType)",
    "path": "/mst-customer-type",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerType",
        "csName": "CustomerType",
        "label": "CustomerType",
        "type": "text",
        "required": false
      },
      {
        "name": "customerTypeName",
        "csName": "CustomerTypeName",
        "label": "CustomerTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerTypeDesc",
        "csName": "CustomerTypeDesc",
        "label": "CustomerTypeDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "functionActionType",
        "csName": "FunctionActionType",
        "label": "FunctionActionType",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-customer-v20",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CarCustomerV20",
    "title": "Khách hàng V20 (Mst_CustomerV20)",
    "path": "/mst-customer-v20",
    "keyParam": "customerCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      },
      {
        "name": "customerType",
        "label": "customerType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCode",
        "csName": "CustomerCode",
        "label": "CustomerCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerType",
        "csName": "CustomerType",
        "label": "CustomerType",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpCode",
        "csName": "CustomerGrpCode",
        "label": "CustomerGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerSourceCode",
        "csName": "CustomerSourceCode",
        "label": "CustomerSourceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNameEN",
        "csName": "CustomerNameEN",
        "label": "CustomerNameEN",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGender",
        "csName": "CustomerGender",
        "label": "CustomerGender",
        "type": "text",
        "required": false
      },
      {
        "name": "customerPhoneNo",
        "csName": "CustomerPhoneNo",
        "label": "CustomerPhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "customerMobilePhone",
        "csName": "CustomerMobilePhone",
        "label": "CustomerMobilePhone",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": false
      },
      {
        "name": "wardCode",
        "csName": "WardCode",
        "label": "WardCode",
        "type": "text",
        "required": false
      },
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "AreaCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerAvatarName",
        "csName": "CustomerAvatarName",
        "label": "CustomerAvatarName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerAvatarSpec",
        "csName": "CustomerAvatarSpec",
        "label": "CustomerAvatarSpec",
        "type": "text",
        "required": false
      },
      {
        "name": "flagCustomerAvatarPath",
        "csName": "FlagCustomerAvatarPath",
        "label": "FlagCustomerAvatarPath",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-dealer",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "MstPartnerDealer",
    "title": "Đại lý (Mst_Dealer)",
    "path": "/mst-dealer",
    "keyParam": "dlCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "dlCode",
        "label": "dlCode",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "provinceCode",
        "label": "provinceCode",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "dlCode",
        "csName": "DLCode",
        "label": "DLCode",
        "type": "text",
        "required": true
      },
      {
        "name": "dlCodeParent",
        "csName": "DLCodeParent",
        "label": "DLCodeParent",
        "type": "text",
        "required": false
      },
      {
        "name": "dlbuCode",
        "csName": "DLBUCode",
        "label": "DLBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "dlbuPattern",
        "csName": "DLBUPattern",
        "label": "DLBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "dlLevel",
        "csName": "DLLevel",
        "label": "DLLevel",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "dlName",
        "csName": "DLName",
        "label": "DLName",
        "type": "text",
        "required": false
      },
      {
        "name": "dlType",
        "csName": "DLType",
        "label": "DLType",
        "type": "text",
        "required": false
      },
      {
        "name": "dlAddress",
        "csName": "DLAddress",
        "label": "DLAddress",
        "type": "text",
        "required": false
      },
      {
        "name": "dlPresentBy",
        "csName": "DLPresentBy",
        "label": "DLPresentBy",
        "type": "text",
        "required": false
      },
      {
        "name": "dlGovIDNumber",
        "csName": "DLGovIDNumber",
        "label": "DLGovIDNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "dlEmail",
        "csName": "DLEmail",
        "label": "DLEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "dlPhoneNo",
        "csName": "DLPhoneNo",
        "label": "DLPhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "flagRoot",
        "csName": "FlagRoot",
        "label": "FlagRoot",
        "type": "text",
        "required": false
      },
      {
        "name": "invCode",
        "csName": "InvCode",
        "label": "InvCode",
        "type": "text",
        "required": false
      },
      {
        "name": "pmType",
        "csName": "PMType",
        "label": "PMType",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-district",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstLocation",
    "title": "Quận / Huyện (Mst_District)",
    "path": "/mst-district",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "provinceCode",
        "label": "provinceCode",
        "type": "text"
      },
      {
        "name": "districtCode",
        "label": "districtCode",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "Mã Quận/Huyện",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "Mã Tỉnh/TP",
        "type": "text",
        "required": false
      },
      {
        "name": "districtName",
        "csName": "DistrictName",
        "label": "Tên Quận/Huyện",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "Tên Tỉnh / Thành phố",
        "type": "text",
        "required": false
      },
      {
        "name": "postalCode",
        "csName": "PostalCode",
        "label": "Mã bưu chính",
        "type": "text",
        "required": false
      },
      {
        "name": "regionCode",
        "csName": "RegionCode",
        "label": "Vùng miền CSKH",
        "type": "text",
        "required": false
      },
      {
        "name": "slaZoneTier",
        "csName": "SlaZoneTier",
        "label": "Phân vùng SLA hiện trường",
        "type": "text",
        "required": false
      },
      {
        "name": "serviceHubCode",
        "csName": "ServiceHubCode",
        "label": "Trạm hỗ trợ phụ trách",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-fund",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "FinanceGovCatalog",
    "title": "Quỹ tài chính (Mst_Fund)",
    "path": "/mst-fund",
    "keyParam": "fundCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "fundCode",
        "label": "fundCode",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "fundCode",
        "csName": "FundCode",
        "label": "Mã quỹ",
        "type": "text",
        "required": true
      },
      {
        "name": "organCode",
        "csName": "OrganCode",
        "label": "Mã cơ quan",
        "type": "text",
        "required": false
      },
      {
        "name": "fundName",
        "csName": "FundName",
        "label": "Tên quỹ",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "organName",
        "csName": "OrganName",
        "label": "Tên đơn vị quản lý quỹ",
        "type": "text",
        "required": false
      },
      {
        "name": "currencyCode",
        "csName": "CurrencyCode",
        "label": "Loại tiền tệ",
        "type": "text",
        "required": false
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "Ngân hàng mở tài khoản",
        "type": "text",
        "required": false
      },
      {
        "name": "bankAccountNo",
        "csName": "BankAccountNo",
        "label": "Số tài khoản quỹ",
        "type": "text",
        "required": false
      },
      {
        "name": "dailyQuotaVnd",
        "csName": "DailyQuotaVnd",
        "label": "Hạn mức chi ngày (VNĐ)",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "mst-gov-id-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "FinanceGovCatalog",
    "title": "Loại giấy tờ (Mst_GovIDType)",
    "path": "/mst-gov-id-type",
    "keyParam": "govIdType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "govIdType",
        "label": "govIdType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "govIDType",
        "csName": "GovIDType",
        "label": "Mã loại giấy tờ",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "govIDTypeName",
        "csName": "GovIDTypeName",
        "label": "Tên loại giấy tờ",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "Quốc gia cấp",
        "type": "text",
        "required": false
      },
      {
        "name": "minLength",
        "csName": "MinLength",
        "label": "Độ dài tối thiểu",
        "type": "number",
        "required": false
      },
      {
        "name": "maxLength",
        "csName": "MaxLength",
        "label": "Độ dài tối đa",
        "type": "number",
        "required": false
      },
      {
        "name": "regexPattern",
        "csName": "RegexPattern",
        "label": "Mẫu kiểm tra định dạng",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-model",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductCatalogExt",
    "title": "Dòng sản phẩm / Model (Mst_Model)",
    "path": "/mst-model",
    "keyParam": "modelCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "modelCode",
        "label": "modelCode",
        "type": "text"
      },
      {
        "name": "brandCode",
        "label": "brandCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true
      },
      {
        "name": "networkModelCode",
        "csName": "NetworkModelCode",
        "label": "NetworkModelCode",
        "type": "text",
        "required": false
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false
      },
      {
        "name": "orgModelCode",
        "csName": "OrgModelCode",
        "label": "OrgModelCode",
        "type": "text",
        "required": false
      },
      {
        "name": "brandCode",
        "csName": "BrandCode",
        "label": "BrandCode",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mb_BrandCode",
        "csName": "mb_BrandCode",
        "label": "mb_BrandCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mb_BrandName",
        "csName": "mb_BrandName",
        "label": "mb_BrandName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-network",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "InosMaster",
    "title": "Mst Network",
    "path": "/mst-network",
    "keyParam": "networkId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      },
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "networkName",
        "csName": "NetworkName",
        "label": "NetworkName",
        "type": "text",
        "required": false
      },
      {
        "name": "groupNetworkID",
        "csName": "GroupNetworkID",
        "label": "GroupNetworkID",
        "type": "text",
        "required": false
      },
      {
        "name": "coreAddr",
        "csName": "CoreAddr",
        "label": "CoreAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "pingAddr",
        "csName": "PingAddr",
        "label": "PingAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "xSysAddr",
        "csName": "XSysAddr",
        "label": "XSysAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "wsUrlAddr",
        "csName": "WSUrlAddr",
        "label": "WSUrlAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "dbUrlAddr",
        "csName": "DBUrlAddr",
        "label": "DBUrlAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "orgIDSln",
        "csName": "OrgIDSln",
        "label": "OrgIDSln",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-nnt",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "MstOrgNnt",
    "title": "Người nộp thuế / Doanh nghiệp (Mst_NNT)",
    "path": "/mst-nnt",
    "keyParam": "mst",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "nntType",
        "label": "nntType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": true
      },
      {
        "name": "nntFullName",
        "csName": "NNTFullName",
        "label": "NNTFullName",
        "type": "text",
        "required": false
      },
      {
        "name": "nntShortName",
        "csName": "NNTShortName",
        "label": "NNTShortName",
        "type": "text",
        "required": false
      },
      {
        "name": "mstParent",
        "csName": "MSTParent",
        "label": "MSTParent",
        "type": "text",
        "required": false
      },
      {
        "name": "mstbuCode",
        "csName": "MSTBUCode",
        "label": "MSTBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mstbuPattern",
        "csName": "MSTBUPattern",
        "label": "MSTBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "mstLevel",
        "csName": "MSTLevel",
        "label": "MSTLevel",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": false
      },
      {
        "name": "nntType",
        "csName": "NNTType",
        "label": "NNTType",
        "type": "text",
        "required": false
      },
      {
        "name": "dlCode",
        "csName": "DLCode",
        "label": "DLCode",
        "type": "text",
        "required": false
      },
      {
        "name": "nntAddress",
        "csName": "NNTAddress",
        "label": "NNTAddress",
        "type": "text",
        "required": false
      },
      {
        "name": "nntMobile",
        "csName": "NNTMobile",
        "label": "NNTMobile",
        "type": "text",
        "required": false
      },
      {
        "name": "nntPhone",
        "csName": "NNTPhone",
        "label": "NNTPhone",
        "type": "text",
        "required": false
      },
      {
        "name": "nntFax",
        "csName": "NNTFax",
        "label": "NNTFax",
        "type": "text",
        "required": false
      },
      {
        "name": "presentBy",
        "csName": "PresentBy",
        "label": "PresentBy",
        "type": "text",
        "required": false
      },
      {
        "name": "businessRegNo",
        "csName": "BusinessRegNo",
        "label": "BusinessRegNo",
        "type": "text",
        "required": false
      },
      {
        "name": "nntPosition",
        "csName": "NNTPosition",
        "label": "NNTPosition",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-nnt-type",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "MstOrgNnt",
    "title": "Loại NNT (Mst_NNTType)",
    "path": "/mst-nnt-type",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "nntType",
        "csName": "NNTType",
        "label": "Mã loại NNT",
        "type": "text",
        "required": false
      },
      {
        "name": "nntTypeName",
        "csName": "NNTTypeName",
        "label": "Tên loại NNT",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "taxScaleTier",
        "csName": "TaxScaleTier",
        "label": "Quy mô đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "requireTaxCode",
        "csName": "RequireTaxCode",
        "label": "Bắt buộc Mã số thuế",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "supportMultiBranch",
        "csName": "SupportMultiBranch",
        "label": "Hỗ trợ đa chi nhánh",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "defaultSlaLevel",
        "csName": "DefaultSlaLevel",
        "label": "Hạng SLA mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả loại tổ chức",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-oa",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "SubmissionOaNotify",
    "title": "Mst Oa",
    "path": "/mst-oa",
    "keyParam": "oaid",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "oaid",
        "label": "oaid",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "oaid",
        "csName": "OAID",
        "label": "Mã Zalo/FB OA",
        "type": "text",
        "required": true
      },
      {
        "name": "oaName",
        "csName": "OAName",
        "label": "Tên tài khoản OA",
        "type": "text",
        "required": false
      },
      {
        "name": "oaAvatar",
        "csName": "OAAvatar",
        "label": "Ảnh đại diện OA",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "oaType",
        "csName": "OaType",
        "label": "Loại tài khoản OA",
        "type": "text",
        "required": false
      },
      {
        "name": "appId",
        "csName": "AppId",
        "label": "Mã ứng dụng tích hợp",
        "type": "text",
        "required": false
      },
      {
        "name": "followerCount",
        "csName": "FollowerCount",
        "label": "Số người theo dõi",
        "type": "number",
        "required": false
      },
      {
        "name": "znsTemplateCount",
        "csName": "ZnsTemplateCount",
        "label": "Số mẫu ZNS đã duyệt",
        "type": "number",
        "required": false
      },
      {
        "name": "webhookStatus",
        "csName": "WebhookStatus",
        "label": "Trạng thái Webhook",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-org",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "MstOrgNnt",
    "title": "Đơn vị / Tổ chức (Mst_Org)",
    "path": "/mst-org",
    "keyParam": "orgId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "orgId",
        "label": "orgId",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "orgParent",
        "csName": "OrgParent",
        "label": "OrgParent",
        "type": "text",
        "required": false
      },
      {
        "name": "orgBUCode",
        "csName": "OrgBUCode",
        "label": "OrgBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "orgBUPattern",
        "csName": "OrgBUPattern",
        "label": "OrgBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "orgLevel",
        "csName": "OrgLevel",
        "label": "OrgLevel",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "mnnt_NNTFullName",
        "csName": "mnnt_NNTFullName",
        "label": "mnnt_NNTFullName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-param-private",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "BulletinShareParam",
    "title": "Mst Param Private",
    "path": "/mst-param-private",
    "keyParam": "paramCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": true,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "paramCode",
        "label": "paramCode",
        "type": "text"
      },
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paramCode",
        "csName": "ParamCode",
        "label": "Mã tham số",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "paramValue",
        "csName": "ParamValue",
        "label": "Giá trị tham số",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "paramGroup",
        "csName": "ParamGroup",
        "label": "Nhóm tham số",
        "type": "text",
        "required": false
      },
      {
        "name": "dataType",
        "csName": "DataType",
        "label": "Kiểu dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultValue",
        "csName": "DefaultValue",
        "label": "Giá trị mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "isSecret",
        "csName": "IsSecret",
        "label": "Tham số bảo mật",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Giải thích công dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-param-submiss-form",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "OmniChannelBiz",
    "title": "Mst Param Submiss Form",
    "path": "/mst-param-submiss-form",
    "keyParam": "paramSfCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "paramSfType",
        "label": "paramSfType",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paramSFCode",
        "csName": "ParamSFCode",
        "label": "ParamSFCode",
        "type": "text",
        "required": true
      },
      {
        "name": "paramSFType",
        "csName": "ParamSFType",
        "label": "ParamSFType",
        "type": "text",
        "required": false
      },
      {
        "name": "paramSFName",
        "csName": "ParamSFName",
        "label": "ParamSFName",
        "type": "text",
        "required": false
      },
      {
        "name": "paramSFValue",
        "csName": "ParamSFValue",
        "label": "ParamSFValue",
        "type": "text",
        "required": false
      },
      {
        "name": "sourceDataType",
        "csName": "SourceDataType",
        "label": "SourceDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "CountryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-param-submiss-form-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "OmniChannelBiz",
    "title": "Mst Param Submiss Form Type",
    "path": "/mst-param-submiss-form-type",
    "keyParam": "paramSfType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "paramSfType",
        "label": "paramSfType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paramSFType",
        "csName": "ParamSFType",
        "label": "Mã loại biến",
        "type": "text",
        "required": true
      },
      {
        "name": "paramSFTypeName",
        "csName": "ParamSFTypeName",
        "label": "Tên loại biến",
        "type": "text",
        "required": false
      },
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "Mã quốc gia",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "channelScope",
        "csName": "ChannelScope",
        "label": "Kênh biểu mẫu áp dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "supportDynamicToken",
        "csName": "SupportDynamicToken",
        "label": "Hỗ trợ biến {{...}}",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "maxVariables",
        "csName": "MaxVariables",
        "label": "Số biến tối đa",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả nhóm tham số",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-partner-type",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "MstPartnerDealer",
    "title": "Loại đối tác (Mst_PartnerType)",
    "path": "/mst-partner-type",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "partnerType",
        "csName": "PartnerType",
        "label": "Mã loại đối tác",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "partnerTypeName",
        "csName": "PartnerTypeName",
        "label": "Tên loại đối tác",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "tierCode",
        "csName": "TierCode",
        "label": "Phân hạng đối tác",
        "type": "text",
        "required": false
      },
      {
        "name": "slaSupportPriority",
        "csName": "SlaSupportPriority",
        "label": "Mức ưu tiên SLA",
        "type": "text",
        "required": false
      },
      {
        "name": "commissionRatePct",
        "csName": "CommissionRatePct",
        "label": "Tỷ lệ chiết khấu (%)",
        "type": "number",
        "required": false
      },
      {
        "name": "warrantyScope",
        "csName": "WarrantyScope",
        "label": "Phạm vi bảo hành",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả nhóm đối tác",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-payment-method",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Mst Payment Method",
    "path": "/mst-payment-method",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentMethodCode",
        "csName": "PaymentMethodCode",
        "label": "Mã PTTT",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "paymentMethodName",
        "csName": "PaymentMethodName",
        "label": "Tên phương thức thanh toán",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtMethodType",
        "csName": "PmtMethodType",
        "label": "Nhóm phương thức",
        "type": "text",
        "required": false
      },
      {
        "name": "integrationGateway",
        "csName": "IntegrationGateway",
        "label": "Cổng thanh toán liên kết",
        "type": "text",
        "required": false
      },
      {
        "name": "feePercent",
        "csName": "FeePercent",
        "label": "Phí giao dịch (%)",
        "type": "number",
        "required": false
      },
      {
        "name": "settlementDays",
        "csName": "SettlementDays",
        "label": "Thời gian đối soát (ngày)",
        "type": "number",
        "required": false
      },
      {
        "name": "supportRefund",
        "csName": "SupportRefund",
        "label": "Hỗ trợ hoàn tiền",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "mst-payment-term",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "TaxPaymentConfig",
    "title": "Điều khoản thanh toán (Mst_PaymentTerm)",
    "path": "/mst-payment-term",
    "keyParam": "paymentTermCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "paymentTermCode",
        "label": "paymentTermCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      },
      {
        "name": "ptType",
        "label": "ptType",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentTermCode",
        "csName": "PaymentTermCode",
        "label": "PaymentTermCode",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "paymentTermName",
        "csName": "PaymentTermName",
        "label": "PaymentTermName",
        "type": "text",
        "required": false
      },
      {
        "name": "ptType",
        "csName": "PTType",
        "label": "PTType",
        "type": "text",
        "required": false
      },
      {
        "name": "ptDesc",
        "csName": "PTDesc",
        "label": "PTDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "owedDay",
        "csName": "OwedDay",
        "label": "OwedDay",
        "type": "number",
        "required": false
      },
      {
        "name": "creditLimit",
        "csName": "CreditLimit",
        "label": "CreditLimit",
        "type": "number",
        "required": false
      },
      {
        "name": "depositPercent",
        "csName": "DepositPercent",
        "label": "DepositPercent",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-pmt-method-type",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Mst Pmt Method Type",
    "path": "/mst-pmt-method-type",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "pmtMethodType",
        "csName": "PmtMethodType",
        "label": "Mã loại PTTT",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtMethodTypeName",
        "csName": "PmtMethodTypeName",
        "label": "Tên loại PTTT",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryGroup",
        "csName": "CategoryGroup",
        "label": "Nhóm thanh toán",
        "type": "text",
        "required": false
      },
      {
        "name": "isInstantConfirm",
        "csName": "IsInstantConfirm",
        "label": "Xác nhận tức thì",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "requiresWebhook",
        "csName": "RequiresWebhook",
        "label": "Cần Webhook đối soát",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "currencySupported",
        "csName": "CurrencySupported",
        "label": "Tiền tệ hỗ trợ",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả chi tiết",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-product-group",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Mst Product Group",
    "path": "/mst-product-group",
    "keyParam": "grpCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      },
      {
        "name": "parentCode",
        "label": "parentCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpCode",
        "csName": "ProductGrpCode",
        "label": "ProductGrpCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpCodeParent",
        "csName": "ProductGrpCodeParent",
        "label": "ProductGrpCodeParent",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpBUCode",
        "csName": "ProductGrpBUCode",
        "label": "ProductGrpBUCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpBUPattern",
        "csName": "ProductGrpBUPattern",
        "label": "ProductGrpBUPattern",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpName",
        "csName": "ProductGrpName",
        "label": "ProductGrpName",
        "type": "text",
        "required": false
      },
      {
        "name": "productGrpLevel",
        "csName": "ProductGrpLevel",
        "label": "ProductGrpLevel",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-product-images",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductServiceOrder",
    "title": "Mst Product Images",
    "path": "/mst-product-images",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "productCode",
        "label": "productCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoID",
        "csName": "AutoID",
        "label": "AutoID",
        "type": "number",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productCode",
        "csName": "ProductCode",
        "label": "ProductCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productImagePath",
        "csName": "ProductImagePath",
        "label": "Đường dẫn / URL Ảnh (PNG/SVG/data:)",
        "type": "text",
        "required": false
      },
      {
        "name": "productImageSpec",
        "csName": "ProductImageSpec",
        "label": "ProductImageSpec",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsImagePath",
        "csName": "FlagIsImagePath",
        "label": "FlagIsImagePath",
        "type": "text",
        "required": false
      },
      {
        "name": "productImageName",
        "csName": "ProductImageName",
        "label": "ProductImageName",
        "type": "text",
        "required": false
      },
      {
        "name": "productImageDesc",
        "csName": "ProductImageDesc",
        "label": "ProductImageDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagPrimaryImage",
        "csName": "FlagPrimaryImage",
        "label": "FlagPrimaryImage",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-product-type",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductCatalogExt",
    "title": "Mst Product Type",
    "path": "/mst-product-type",
    "keyParam": "productType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "productType",
        "label": "productType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "productType",
        "csName": "ProductType",
        "label": "Mã loại sản phẩm",
        "type": "text",
        "required": true
      },
      {
        "name": "productTypeName",
        "csName": "ProductTypeName",
        "label": "Tên loại sản phẩm",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryGroup",
        "csName": "CategoryGroup",
        "label": "Nhóm hàng hóa/dịch vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "trackSerialNo",
        "csName": "TrackSerialNo",
        "label": "Quản lý theo Serial/IMEI",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "defaultWarrantyMonths",
        "csName": "DefaultWarrantyMonths",
        "label": "Bảo hành mặc định (tháng)",
        "type": "number",
        "required": false
      },
      {
        "name": "defaultVatRate",
        "csName": "DefaultVatRate",
        "label": "Thuế suất VAT (%)",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả loại sản phẩm",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-province",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstLocation",
    "title": "Tỉnh / Thành phố (Mst_Province)",
    "path": "/mst-province",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": false
      },
      {
        "name": "postCode",
        "csName": "PostCode",
        "label": "PostCode",
        "type": "text",
        "required": false
      },
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "CountryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-reception-channel",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "MstReceptionChannel",
    "title": "Kênh tiếp nhận (Mst_ReceptionChannel)",
    "path": "/mst-reception-channel",
    "keyParam": "channelCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "receptionChannel",
        "label": "receptionChannel",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "receptionChannel",
        "csName": "ReceptionChannel",
        "label": "ReceptionChannel",
        "type": "text",
        "required": false
      },
      {
        "name": "agentReceptionChannelName",
        "csName": "AgentReceptionChannelName",
        "label": "AgentReceptionChannelName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerReceptionChannelName",
        "csName": "CustomerReceptionChannelName",
        "label": "CustomerReceptionChannelName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUseType",
        "csName": "FlagUseType",
        "label": "FlagUseType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-satisfaction-rating",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "ColumnConfigCatalog",
    "title": "Mst Satisfaction Rating",
    "path": "/mst-satisfaction-rating",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "satisfactionRatingCode",
        "csName": "SatisfactionRatingCode",
        "label": "SatisfactionRatingCode",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "satisfactionRatingName",
        "csName": "SatisfactionRatingName",
        "label": "SatisfactionRatingName",
        "type": "text",
        "required": false
      },
      {
        "name": "ratingScore",
        "csName": "RatingScore",
        "label": "RatingScore",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-sla",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "MstSla",
    "title": "Cấu hình SLA V20 (Mst_SLA)",
    "path": "/mst-sla",
    "keyParam": "slaId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "slaId",
        "label": "slaId",
        "type": "text"
      },
      {
        "name": "slaLevel",
        "label": "slaLevel",
        "type": "text"
      },
      {
        "name": "slaStatus",
        "label": "slaStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "slaid",
        "csName": "SLAID",
        "label": "SLAID",
        "type": "text",
        "required": false
      },
      {
        "name": "slaLevel",
        "csName": "SLALevel",
        "label": "SLALevel",
        "type": "text",
        "required": false
      },
      {
        "name": "slaDesc",
        "csName": "SLADesc",
        "label": "SLADesc",
        "type": "text",
        "required": false
      },
      {
        "name": "firstResTime",
        "csName": "FirstResTime",
        "label": "FirstResTime",
        "type": "number",
        "required": false
      },
      {
        "name": "everyResTime",
        "csName": "EveryResTime",
        "label": "EveryResTime",
        "type": "number",
        "required": false
      },
      {
        "name": "resolutionTime",
        "csName": "ResolutionTime",
        "label": "ResolutionTime",
        "type": "number",
        "required": false
      },
      {
        "name": "slaStatus",
        "csName": "SLAStatus",
        "label": "SLAStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "andConditionDetails",
        "csName": "ANDConditionDetails",
        "label": "ANDConditionDetails",
        "type": "text",
        "required": false
      },
      {
        "name": "orConditionDetails",
        "csName": "ORConditionDetails",
        "label": "ORConditionDetails",
        "type": "text",
        "required": false
      },
      {
        "name": "flagAllTicketCustomType",
        "csName": "FlagAllTicketCustomType",
        "label": "FlagAllTicketCustomType",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllTicketType",
        "csName": "FlagAllTicketType",
        "label": "FlagAllTicketType",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllCustomerCN",
        "csName": "FlagAllCustomerCN",
        "label": "FlagAllCustomerCN",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllCustomerGrpCN",
        "csName": "FlagAllCustomerGrpCN",
        "label": "FlagAllCustomerGrpCN",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllCustomerDN",
        "csName": "FlagAllCustomerDN",
        "label": "FlagAllCustomerDN",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllCustomerGrpDN",
        "csName": "FlagAllCustomerGrpDN",
        "label": "FlagAllCustomerGrpDN",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "mst-sla-workday",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "SoundImprvCatalogCall",
    "title": "Mst Sla Workday",
    "path": "/mst-sla-workday",
    "keyParam": "weekDay",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "weekDay",
        "csName": "WeekDay",
        "label": "WeekDay",
        "type": "number",
        "required": true
      },
      {
        "name": "totalWorkHours",
        "csName": "TotalWorkHours",
        "label": "TotalWorkHours",
        "type": "number",
        "required": false
      },
      {
        "name": "workHoursMorning",
        "csName": "WorkHoursMorning",
        "label": "WorkHoursMorning",
        "type": "number",
        "required": false
      },
      {
        "name": "workHoursAfternoon",
        "csName": "WorkHoursAfternoon",
        "label": "WorkHoursAfternoon",
        "type": "number",
        "required": false
      },
      {
        "name": "morningStart",
        "csName": "MorningStart",
        "label": "MorningStart",
        "type": "number",
        "required": false
      },
      {
        "name": "morningEnd",
        "csName": "MorningEnd",
        "label": "MorningEnd",
        "type": "number",
        "required": false
      },
      {
        "name": "afternoonStart",
        "csName": "AfternoonStart",
        "label": "AfternoonStart",
        "type": "number",
        "required": false
      },
      {
        "name": "afternoonEnd",
        "csName": "AfternoonEnd",
        "label": "AfternoonEnd",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "mst-source-data",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "OmniChannelBiz",
    "title": "Mst Source Data",
    "path": "/mst-source-data",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "sourceDataType",
        "label": "sourceDataType",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "sourceDataType",
        "csName": "SourceDataType",
        "label": "SourceDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "sourceDataCode",
        "csName": "SourceDataCode",
        "label": "SourceDataCode",
        "type": "text",
        "required": false
      },
      {
        "name": "sourceDataName",
        "csName": "SourceDataName",
        "label": "SourceDataName",
        "type": "text",
        "required": false
      },
      {
        "name": "countryCode",
        "csName": "CountryCode",
        "label": "CountryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-spec",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductCatalogExt",
    "title": "Đặc tả / Spec (Mst_Spec)",
    "path": "/mst-spec",
    "keyParam": "specCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specCode",
        "label": "specCode",
        "type": "text"
      },
      {
        "name": "modelCode",
        "label": "modelCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true
      },
      {
        "name": "networkSpecCode",
        "csName": "NetworkSpecCode",
        "label": "NetworkSpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "specName",
        "csName": "SpecName",
        "label": "SpecName",
        "type": "text",
        "required": false
      },
      {
        "name": "specDesc",
        "csName": "SpecDesc",
        "label": "SpecDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": false
      },
      {
        "name": "specType1",
        "csName": "SpecType1",
        "label": "SpecType1",
        "type": "text",
        "required": false
      },
      {
        "name": "specType2",
        "csName": "SpecType2",
        "label": "SpecType2",
        "type": "text",
        "required": false
      },
      {
        "name": "color",
        "csName": "Color",
        "label": "Color",
        "type": "text",
        "required": false
      },
      {
        "name": "flagHasSerial",
        "csName": "FlagHasSerial",
        "label": "FlagHasSerial",
        "type": "text",
        "required": false
      },
      {
        "name": "flagHasLOT",
        "csName": "FlagHasLOT",
        "label": "FlagHasLOT",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultUnitCode",
        "csName": "DefaultUnitCode",
        "label": "DefaultUnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "standardUnitCode",
        "csName": "StandardUnitCode",
        "label": "StandardUnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "customField1",
        "csName": "CustomField1",
        "label": "CustomField1",
        "type": "text",
        "required": false
      },
      {
        "name": "customField2",
        "csName": "CustomField2",
        "label": "CustomField2",
        "type": "text",
        "required": false
      },
      {
        "name": "customField3",
        "csName": "CustomField3",
        "label": "CustomField3",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-spec-file",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Mst Spec File",
    "path": "/mst-spec-file",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specCode",
        "label": "specCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoID",
        "csName": "AutoID",
        "label": "AutoID",
        "type": "number",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "specFilePath",
        "csName": "SpecFilePath",
        "label": "Đường dẫn / URL Tài liệu (PDF/Video MP4)",
        "type": "text",
        "required": false
      },
      {
        "name": "specFileName",
        "csName": "SpecFileName",
        "label": "SpecFileName",
        "type": "text",
        "required": false
      },
      {
        "name": "specFileDesc",
        "csName": "SpecFileDesc",
        "label": "SpecFileDesc",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-spec-image",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Mst Spec Image",
    "path": "/mst-spec-image",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specCode",
        "label": "specCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "autoID",
        "csName": "AutoID",
        "label": "AutoID",
        "type": "number",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "specImagePath",
        "csName": "SpecImagePath",
        "label": "Đường dẫn / URL Ảnh Spec (PNG/SVG/data:)",
        "type": "text",
        "required": false
      },
      {
        "name": "specImageName",
        "csName": "SpecImageName",
        "label": "SpecImageName",
        "type": "text",
        "required": false
      },
      {
        "name": "specImageDesc",
        "csName": "SpecImageDesc",
        "label": "SpecImageDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "flagPrimaryImage",
        "csName": "FlagPrimaryImage",
        "label": "FlagPrimaryImage",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-spec-price",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductCatalogExt",
    "title": "Bảng giá Spec (Mst_SpecPrice)",
    "path": "/mst-spec-price",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specCode",
        "label": "specCode",
        "type": "text"
      },
      {
        "name": "unitCode",
        "label": "unitCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "unitCode",
        "csName": "UnitCode",
        "label": "UnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "buyPrice",
        "csName": "BuyPrice",
        "label": "BuyPrice",
        "type": "number",
        "required": false
      },
      {
        "name": "sellPrice",
        "csName": "SellPrice",
        "label": "SellPrice",
        "type": "number",
        "required": false
      },
      {
        "name": "currencyCode",
        "csName": "CurrencyCode",
        "label": "CurrencyCode",
        "type": "text",
        "required": false
      },
      {
        "name": "discountVND",
        "csName": "DiscountVND",
        "label": "DiscountVND",
        "type": "number",
        "required": false
      },
      {
        "name": "vatRateCode",
        "csName": "VATRateCode",
        "label": "VATRateCode",
        "type": "text",
        "required": false
      },
      {
        "name": "effectDTimeStart",
        "csName": "EffectDTimeStart",
        "label": "EffectDTimeStart",
        "type": "text",
        "required": false
      },
      {
        "name": "effectDTimeEnd",
        "csName": "EffectDTimeEnd",
        "label": "EffectDTimeEnd",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-spec-type1",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Mst Spec Type1",
    "path": "/mst-spec-type1",
    "keyParam": "specType1",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specType1",
        "label": "specType1",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "specType1",
        "csName": "SpecType1",
        "label": "SpecType1",
        "type": "text",
        "required": true
      },
      {
        "name": "specType1Name",
        "csName": "SpecType1Name",
        "label": "SpecType1Name",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-spec-type2",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Mst Spec Type2",
    "path": "/mst-spec-type2",
    "keyParam": "specType2",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specType2",
        "label": "specType2",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "specType2",
        "csName": "SpecType2",
        "label": "SpecType2",
        "type": "text",
        "required": true
      },
      {
        "name": "specType2Name",
        "csName": "SpecType2Name",
        "label": "SpecType2Name",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-svimprv-item",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "SoundImprvCatalogCall",
    "title": "Mst Svimprv Item",
    "path": "/mst-svimprv-item",
    "keyParam": "itemCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "typeCode",
        "label": "typeCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "svImprvItemCode",
        "csName": "SvImprvItemCode",
        "label": "SvImprvItemCode",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvItemTypeCode",
        "csName": "SvImprvItemTypeCode",
        "label": "SvImprvItemTypeCode",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvItemName",
        "csName": "SvImprvItemName",
        "label": "SvImprvItemName",
        "type": "text",
        "required": false
      },
      {
        "name": "score",
        "csName": "Score",
        "label": "Score",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-svimprv-item-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "SoundImprvCatalogCall",
    "title": "Mst Svimprv Item Type",
    "path": "/mst-svimprv-item-type",
    "keyParam": "typeCode",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "typeCode",
        "label": "typeCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "svImprvItemTypeCode",
        "csName": "SvImprvItemTypeCode",
        "label": "Mã nhóm tiêu chí QA",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvItemTypeName",
        "csName": "SvImprvItemTypeName",
        "label": "Tên nhóm tiêu chí QA",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "weightPercent",
        "csName": "WeightPercent",
        "label": "Trọng số chấm điểm (%)",
        "type": "number",
        "required": false
      },
      {
        "name": "maxScore",
        "csName": "MaxScore",
        "label": "Điểm tối đa nhóm",
        "type": "number",
        "required": false
      },
      {
        "name": "evaluationScope",
        "csName": "EvaluationScope",
        "label": "Phạm vi đánh giá",
        "type": "text",
        "required": false
      },
      {
        "name": "autoAlertThreshold",
        "csName": "AutoAlertThreshold",
        "label": "Ngưỡng cảnh báo QA",
        "type": "number",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Tiêu chuẩn QA giọng nói",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-sys-config",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "TaxPaymentConfig",
    "title": "Cấu hình hệ thống Mst_Sys_Config",
    "path": "/mst-sys-config",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagCurrency",
        "csName": "FlagCurrency",
        "label": "Bật đa tiền tệ",
        "type": "text",
        "required": false
      },
      {
        "name": "flagSupportUPDiffer",
        "csName": "FlagSupportUPDiffer",
        "label": "Cho phép chênh lệch đơn giá",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUPVAT",
        "csName": "FlagUPVAT",
        "label": "Đơn giá đã gồm VAT",
        "type": "text",
        "required": false
      },
      {
        "name": "flagColmnConfig",
        "csName": "FlagColmnConfig",
        "label": "Dùng cấu hình cột động",
        "type": "text",
        "required": false
      },
      {
        "name": "flagOrderInvBalanceZero",
        "csName": "FlagOrderInvBalanceZero",
        "label": "Cho phép tồn bằng 0",
        "type": "text",
        "required": false
      },
      {
        "name": "flagInventoryIntergration",
        "csName": "FlagInventoryIntergration",
        "label": "Tích hợp kho",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultLanguage",
        "csName": "DefaultLanguage",
        "label": "Ngôn ngữ hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "slaTimeZone",
        "csName": "SlaTimeZone",
        "label": "Múi giờ tính SLA",
        "type": "text",
        "required": false
      },
      {
        "name": "maxAttachSizeMb",
        "csName": "MaxAttachSizeMb",
        "label": "Giới hạn tệp đính kèm (MB)",
        "type": "number",
        "required": false
      },
      {
        "name": "autoCreateTicketFromCall",
        "csName": "AutoCreateTicketFromCall",
        "label": "Tự tạo phiếu từ cuộc gọi",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "autoSendCsatOnSolved",
        "csName": "AutoSendCsatOnSolved",
        "label": "Tự gửi CSAT khi SOLVED",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "mst-template",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Mst Template",
    "path": "/mst-template",
    "keyParam": "tplCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "catTplType",
        "label": "catTplType",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "tplCodeSys",
        "csName": "TplCodeSys",
        "label": "TplCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "catTplType",
        "csName": "CatTplType",
        "label": "CatTplType",
        "type": "text",
        "required": false
      },
      {
        "name": "tplCode",
        "csName": "TplCode",
        "label": "TplCode",
        "type": "text",
        "required": false
      },
      {
        "name": "tplName",
        "csName": "TplName",
        "label": "TplName",
        "type": "text",
        "required": false
      },
      {
        "name": "tplDesc",
        "csName": "TplDesc",
        "label": "TplDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "tplAvatar",
        "csName": "TplAvatar",
        "label": "TplAvatar",
        "type": "text",
        "required": false
      },
      {
        "name": "flagESign",
        "csName": "FlagESign",
        "label": "FlagESign",
        "type": "text",
        "required": false
      },
      {
        "name": "flagAttachFile",
        "csName": "FlagAttachFile",
        "label": "FlagAttachFile",
        "type": "text",
        "required": false
      },
      {
        "name": "flagSignFlowIdx",
        "csName": "FlagSignFlowIdx",
        "label": "FlagSignFlowIdx",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-ticket-column-config",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "ColumnConfigCatalog",
    "title": "Mst Ticket Column Config",
    "path": "/mst-ticket-column-config",
    "keyParam": "codeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketColCfgCodeSys",
        "csName": "TicketColCfgCodeSys",
        "label": "TicketColCfgCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketColCfgCode",
        "csName": "TicketColCfgCode",
        "label": "TicketColCfgCode",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketColCfgDataType",
        "csName": "TicketColCfgDataType",
        "label": "TicketColCfgDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketColCfgName",
        "csName": "TicketColCfgName",
        "label": "TicketColCfgName",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketColCfgDateUse",
        "csName": "TicketColCfgDateUse",
        "label": "TicketColCfgDateUse",
        "type": "text",
        "required": false
      },
      {
        "name": "jsonListOption",
        "csName": "JsonListOption",
        "label": "JsonListOption",
        "type": "text",
        "required": false
      },
      {
        "name": "flagCheckDuplicate",
        "csName": "FlagCheckDuplicate",
        "label": "FlagCheckDuplicate",
        "type": "text",
        "required": false
      },
      {
        "name": "flagCheckRequire",
        "csName": "FlagCheckRequire",
        "label": "FlagCheckRequire",
        "type": "text",
        "required": false
      },
      {
        "name": "flagIsDynamic",
        "csName": "FlagIsDynamic",
        "label": "FlagIsDynamic",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-ticket-priority",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstTicketCatalog",
    "title": "Mức ưu tiên eTicket (Mst_TicketPriority)",
    "path": "/mst-ticket-priority",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "code",
        "csName": "Code",
        "label": "Code",
        "type": "text",
        "required": false
      },
      {
        "name": "agentName",
        "csName": "AgentName",
        "label": "AgentName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUseType",
        "csName": "FlagUseType",
        "label": "FlagUseType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-ticket-source",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstTicketCatalog",
    "title": "Nguồn tạo eTicket (Mst_TicketSource)",
    "path": "/mst-ticket-source",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "code",
        "csName": "Code",
        "label": "Code",
        "type": "text",
        "required": false
      },
      {
        "name": "agentName",
        "csName": "AgentName",
        "label": "AgentName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUseType",
        "csName": "FlagUseType",
        "label": "FlagUseType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-ticket-status",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstTicketCatalog",
    "title": "Trạng thái eTicket (Mst_TicketStatus)",
    "path": "/mst-ticket-status",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "code",
        "csName": "Code",
        "label": "Code",
        "type": "text",
        "required": false
      },
      {
        "name": "agentName",
        "csName": "AgentName",
        "label": "AgentName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUseType",
        "csName": "FlagUseType",
        "label": "FlagUseType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-ticket-type",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstTicketType",
    "title": "Loại eTicket (Mst_TicketType)",
    "path": "/mst-ticket-type",
    "keyParam": "ticketType",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "ticketType",
        "label": "ticketType",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "ticketType",
        "csName": "TicketType",
        "label": "TicketType",
        "type": "text",
        "required": false
      },
      {
        "name": "agentTicketTypeName",
        "csName": "AgentTicketTypeName",
        "label": "AgentTicketTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerTicketTypeName",
        "csName": "CustomerTicketTypeName",
        "label": "CustomerTicketTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagUseType",
        "csName": "FlagUseType",
        "label": "FlagUseType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "businessType",
        "csName": "BusinessType",
        "label": "BusinessType",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-unit",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductCatalogExt",
    "title": "Đơn vị tính (Mst_Unit)",
    "path": "/mst-unit",
    "keyParam": "unitCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "unitCode",
        "label": "unitCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "unitCode",
        "csName": "UnitCode",
        "label": "Mã ĐVT",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "unitName",
        "csName": "UnitName",
        "label": "Tên đơn vị tính",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "unitGroup",
        "csName": "UnitGroup",
        "label": "Nhóm đơn vị tính",
        "type": "text",
        "required": false
      },
      {
        "name": "conversionFactor",
        "csName": "ConversionFactor",
        "label": "Hệ số quy đổi chuẩn",
        "type": "number",
        "required": false
      },
      {
        "name": "decimalPlaces",
        "csName": "DecimalPlaces",
        "label": "Số lẻ thập phân",
        "type": "number",
        "required": false
      },
      {
        "name": "isBaseUnit",
        "csName": "IsBaseUnit",
        "label": "Đơn vị gốc",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "mst-vat-rate",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "TaxPaymentConfig",
    "title": "Thuế suất VAT (Mst_VATRate)",
    "path": "/mst-vat-rate",
    "keyParam": "vatRateCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "vatRateCode",
        "label": "vatRateCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "vatRateCode",
        "csName": "VATRateCode",
        "label": "VATRateCode",
        "type": "text",
        "required": true
      },
      {
        "name": "vatRate",
        "csName": "VATRate",
        "label": "VATRate",
        "type": "number",
        "required": false
      },
      {
        "name": "vatDesc",
        "csName": "VATDesc",
        "label": "VATDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mst-ward",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstLocation",
    "title": "Phường / Xã (Mst_Ward)",
    "path": "/mst-ward",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "provinceCode",
        "label": "provinceCode",
        "type": "text"
      },
      {
        "name": "districtCode",
        "label": "districtCode",
        "type": "text"
      },
      {
        "name": "wardCode",
        "label": "wardCode",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "wardCode",
        "csName": "WardCode",
        "label": "WardCode",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": false
      },
      {
        "name": "wardName",
        "csName": "WardName",
        "label": "WardName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mstsv-mst-oa",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "ZaloOaChannel",
    "title": "Mstsv Mst Oa",
    "path": "/mstsv-mst-oa",
    "keyParam": "oaId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "oaId",
        "label": "oaId",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "oaid",
        "csName": "OAID",
        "label": "OAID",
        "type": "text",
        "required": true
      },
      {
        "name": "oaName",
        "csName": "OAName",
        "label": "OAName",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "coreAddr",
        "csName": "CoreAddr",
        "label": "CoreAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "pingAddr",
        "csName": "PingAddr",
        "label": "PingAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "xSysAddr",
        "csName": "XSysAddr",
        "label": "XSysAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "wsUrlAddr",
        "csName": "WSUrlAddr",
        "label": "WSUrlAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "dbUrlAddr",
        "csName": "DBUrlAddr",
        "label": "DBUrlAddr",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mstsv-org-in-network",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "NetworkSeqRptAdmin",
    "title": "Mstsv Org In Network",
    "path": "/mstsv-org-in-network",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      },
      {
        "name": "mst",
        "label": "mst",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "Mã số thuế",
        "type": "text",
        "required": false
      },
      {
        "name": "orgIDSln",
        "csName": "OrgIDSln",
        "label": "Mã giải pháp",
        "type": "text",
        "required": false
      },
      {
        "name": "orgParent",
        "csName": "OrgParent",
        "label": "Đơn vị cha",
        "type": "text",
        "required": false
      },
      {
        "name": "orgName",
        "csName": "OrgName",
        "label": "Tên đơn vị thành viên",
        "type": "text",
        "required": false
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "Mã Tỉnh/TP",
        "type": "text",
        "required": false
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "Hotline đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "tierLevel",
        "csName": "TierLevel",
        "label": "Cấp tổ chức",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "mstsv-sys-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "NetworkSeqRptAdmin",
    "title": "Mstsv Sys User",
    "path": "/mstsv-sys-user",
    "keyParam": "userCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": false
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "UserName",
        "type": "text",
        "required": false
      },
      {
        "name": "userPassword",
        "csName": "UserPassword",
        "label": "UserPassword",
        "type": "text",
        "required": false
      },
      {
        "name": "userEmail",
        "csName": "UserEmail",
        "label": "UserEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "effDTimeUTC",
        "csName": "EffDTimeUTC",
        "label": "EffDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "notifications",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "Notification",
    "title": "Thông báo hệ thống (Notification)",
    "path": "/notifications",
    "keyParam": "notifyId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "title",
        "label": "title",
        "type": "text"
      },
      {
        "name": "isRead",
        "label": "isRead",
        "type": "text"
      },
      {
        "name": "fromDate",
        "label": "fromDate",
        "type": "text"
      },
      {
        "name": "toDate",
        "label": "toDate",
        "type": "text"
      },
      {
        "name": "receiverCode",
        "label": "receiverCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "notifyID",
        "csName": "NotifyID",
        "label": "NotifyID",
        "type": "text",
        "required": false
      },
      {
        "name": "title",
        "csName": "Title",
        "label": "Title",
        "type": "text",
        "required": false
      },
      {
        "name": "content",
        "csName": "Content",
        "label": "Content",
        "type": "text",
        "required": false
      },
      {
        "name": "sendDate",
        "csName": "SendDate",
        "label": "SendDate",
        "type": "date",
        "required": false
      },
      {
        "name": "senderCode",
        "csName": "SenderCode",
        "label": "SenderCode",
        "type": "text",
        "required": false
      },
      {
        "name": "receiverCode",
        "csName": "ReceiverCode",
        "label": "ReceiverCode",
        "type": "text",
        "required": false
      },
      {
        "name": "isRead",
        "csName": "IsRead",
        "label": "IsRead",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "number",
        "required": false
      },
      {
        "name": "nntCode",
        "csName": "NNTCode",
        "label": "NNTCode",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "notify-integration-map-biz-col",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "NotifyIntegrationMap",
    "title": "Notify Integration Map Biz Col",
    "path": "/notify-integration-map/biz-col",
    "keyParam": "bizType",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "bizType",
        "label": "bizType",
        "type": "text"
      },
      {
        "name": "bizCol",
        "label": "bizCol",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "bizType",
        "csName": "BizType",
        "label": "BizType",
        "type": "text",
        "required": true
      },
      {
        "name": "bizCol",
        "csName": "BizCol",
        "label": "BizCol",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "colCodeSys",
        "csName": "ColCodeSys",
        "label": "ColCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mbt_BizType",
        "csName": "mbt_BizType",
        "label": "mbt_BizType",
        "type": "text",
        "required": false
      },
      {
        "name": "mbt_BizTypeName",
        "csName": "mbt_BizTypeName",
        "label": "mbt_BizTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "mbc_BizType",
        "csName": "mbc_BizType",
        "label": "mbc_BizType",
        "type": "text",
        "required": false
      },
      {
        "name": "mbc_BizCol",
        "csName": "mbc_BizCol",
        "label": "mbc_BizCol",
        "type": "text",
        "required": false
      },
      {
        "name": "mbc_BizColType",
        "csName": "mbc_BizColType",
        "label": "mbc_BizColType",
        "type": "text",
        "required": false
      },
      {
        "name": "mbc_BizColName",
        "csName": "mbc_BizColName",
        "label": "mbc_BizColName",
        "type": "text",
        "required": false
      },
      {
        "name": "mdmc_OrgID",
        "csName": "mdmc_OrgID",
        "label": "mdmc_OrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "mdmc_ColCodeSys",
        "csName": "mdmc_ColCodeSys",
        "label": "mdmc_ColCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "mdmc_ColCaption",
        "csName": "mdmc_ColCaption",
        "label": "mdmc_ColCaption",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "notify-integration-map-network-sys-outside",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "NotifyIntegrationMap",
    "title": "Notify Integration Map Network Sys Outside",
    "path": "/notify-integration-map/network-sys-outside",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      },
      {
        "name": "sysOsCode",
        "label": "sysOsCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "sysOSCode",
        "csName": "SysOSCode",
        "label": "Mã hệ thống ngoài",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "sysOSName",
        "csName": "SysOSName",
        "label": "Tên hệ thống tích hợp ngoài",
        "type": "text",
        "required": false
      },
      {
        "name": "integrationType",
        "csName": "IntegrationType",
        "label": "Giao thức kết nối",
        "type": "text",
        "required": false
      },
      {
        "name": "baseEndpointUrl",
        "csName": "BaseEndpointUrl",
        "label": "Địa chỉ Endpoint API",
        "type": "text",
        "required": false
      },
      {
        "name": "syncDirection",
        "csName": "SyncDirection",
        "label": "Chiều đồng bộ",
        "type": "text",
        "required": false
      },
      {
        "name": "retryMaxCount",
        "csName": "RetryMaxCount",
        "label": "Số lần thử lại tối đa",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "notify-integration-map-user-notify",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "NotifyIntegrationMap",
    "title": "Notify Integration Map User Notify",
    "path": "/notify-integration-map/user-notify",
    "keyParam": "userCode",
    "canCreate": false,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      },
      {
        "name": "notifyType",
        "label": "notifyType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "Mã người dùng",
        "type": "text",
        "required": false
      },
      {
        "name": "notifyType",
        "csName": "NotifyType",
        "label": "Loại thông báo",
        "type": "text",
        "required": false
      },
      {
        "name": "flagNotify",
        "csName": "FlagNotify",
        "label": "Bật thông báo",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "Họ tên chuyên viên",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban",
        "type": "text",
        "required": false
      },
      {
        "name": "channelEmail",
        "csName": "ChannelEmail",
        "label": "Gửi qua Email",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "channelZalo",
        "csName": "ChannelZalo",
        "label": "Gửi qua Zalo OA",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "channelWebPush",
        "csName": "ChannelWebPush",
        "label": "Thông báo trên Web SPA",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "priorityFilter",
        "csName": "PriorityFilter",
        "label": "Ngưỡng ưu tiên nhận tin",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "omni-send-log",
    "group": "11. Webhook, Sequence & Tích hợp",
    "code": "WebhookOmniSendExt",
    "title": "Omni Send Log",
    "path": "/omni-send-log",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "sendType",
        "label": "sendType",
        "type": "text"
      },
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "sendType",
        "csName": "SendType",
        "label": "SendType",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "TicketID",
        "type": "text",
        "required": false
      },
      {
        "name": "recipient",
        "csName": "Recipient",
        "label": "Recipient",
        "type": "text",
        "required": false
      },
      {
        "name": "subFormCode",
        "csName": "SubFormCode",
        "label": "SubFormCode",
        "type": "text",
        "required": false
      },
      {
        "name": "templateId",
        "csName": "TemplateId",
        "label": "TemplateId",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "resultJson",
        "csName": "ResultJson",
        "label": "ResultJson",
        "type": "text",
        "required": false
      },
      {
        "name": "sendDTimeUTC",
        "csName": "SendDTimeUTC",
        "label": "SendDTimeUTC",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "org-call",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SoundImprove",
    "title": "Org Call",
    "path": "/org-call",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "srcOrgCallId",
        "csName": "SrcOrgCallId",
        "label": "ID Tổng đài đơn vị",
        "type": "number",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Tên cấu hình",
        "type": "text",
        "required": false
      },
      {
        "name": "isNetwork",
        "csName": "IsNetwork",
        "label": "Áp dụng toàn mạng",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "sipServerHost",
        "csName": "SipServerHost",
        "label": "Máy chủ SIP/WebRTC",
        "type": "text",
        "required": false
      },
      {
        "name": "hotlineOut",
        "csName": "HotlineOut",
        "label": "Số gọi ra mặc định",
        "type": "text",
        "required": false
      },
      {
        "name": "autoRecord",
        "csName": "AutoRecord",
        "label": "Tự động ghi âm 100%",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "autoPopupTicket",
        "csName": "AutoPopupTicket",
        "label": "Tự bật Screen-pop Ticket",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "maxWaitSeconds",
        "csName": "MaxWaitSeconds",
        "label": "Thời gian chờ tối đa (s)",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-inos-order",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "NetworkSeqRptAdmin",
    "title": "Os Inos Order",
    "path": "/os-inos-order",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "paymentCode",
        "label": "paymentCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrderId",
        "csName": "SrcOrderId",
        "label": "SrcOrderId",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "discountCode",
        "csName": "DiscountCode",
        "label": "DiscountCode",
        "type": "text",
        "required": false
      },
      {
        "name": "totalCost",
        "csName": "TotalCost",
        "label": "TotalCost",
        "type": "number",
        "required": false
      },
      {
        "name": "paymentCode",
        "csName": "PaymentCode",
        "label": "PaymentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "paymentStatusDesc",
        "csName": "PaymentStatusDesc",
        "label": "PaymentStatusDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "number",
        "required": false
      },
      {
        "name": "createDTime",
        "csName": "CreateDTime",
        "label": "CreateDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "approveDTime",
        "csName": "ApproveDTime",
        "label": "ApproveDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "createUserId",
        "csName": "CreateUserId",
        "label": "CreateUserId",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "detailListJson",
        "csName": "DetailListJson",
        "label": "DetailListJson",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-inos-org",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Os Inos Org",
    "path": "/os-inos-org",
    "keyParam": "srcInosOrgId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcInosOrgId",
        "csName": "SrcInosOrgId",
        "label": "SrcInosOrgId",
        "type": "text",
        "required": true
      },
      {
        "name": "parentId",
        "csName": "ParentId",
        "label": "ParentId",
        "type": "text",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "bizType",
        "csName": "BizType",
        "label": "BizType",
        "type": "text",
        "required": false
      },
      {
        "name": "bizField",
        "csName": "BizField",
        "label": "BizField",
        "type": "text",
        "required": false
      },
      {
        "name": "orgSize",
        "csName": "OrgSize",
        "label": "OrgSize",
        "type": "text",
        "required": false
      },
      {
        "name": "contactName",
        "csName": "ContactName",
        "label": "ContactName",
        "type": "text",
        "required": false
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false
      },
      {
        "name": "enable",
        "csName": "Enable",
        "label": "Enable",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "currentUserRole",
        "csName": "CurrentUserRole",
        "label": "CurrentUserRole",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "flagNetworkExist",
        "csName": "FlagNetworkExist",
        "label": "FlagNetworkExist",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-inos-org-solution",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Os Inos Org Solution",
    "path": "/os-inos-org-solution",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "srcOrgId",
        "label": "srcOrgId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "Mã giải pháp",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionName",
        "csName": "SolutionName",
        "label": "Tên giải pháp phần mềm",
        "type": "text",
        "required": false
      },
      {
        "name": "licenseTier",
        "csName": "LicenseTier",
        "label": "Gói bản quyền",
        "type": "text",
        "required": false
      },
      {
        "name": "seatQuota",
        "csName": "SeatQuota",
        "label": "Số chỗ ngồi cấp phép",
        "type": "number",
        "required": false
      },
      {
        "name": "expiredDTimeUTC",
        "csName": "ExpiredDTimeUTC",
        "label": "Ngày hết hạn bản quyền",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-inos-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Os Inos User",
    "path": "/os-inos-user",
    "keyParam": "email",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "email",
        "label": "email",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcUserId",
        "csName": "SrcUserId",
        "label": "SrcUserId",
        "type": "text",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false
      },
      {
        "name": "language",
        "csName": "Language",
        "label": "Language",
        "type": "text",
        "required": false
      },
      {
        "name": "timeZone",
        "csName": "TimeZone",
        "label": "TimeZone",
        "type": "number",
        "required": false
      },
      {
        "name": "avatar",
        "csName": "Avatar",
        "label": "Avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "password",
        "csName": "Password",
        "label": "Password",
        "type": "text",
        "required": false
      },
      {
        "name": "verificationCode",
        "csName": "VerificationCode",
        "label": "VerificationCode",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-inos-user-license",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Os Inos User License",
    "path": "/os-inos-user-license",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "userId",
        "label": "userId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "userId",
        "csName": "UserId",
        "label": "Mã User Inos",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "Mã giải pháp",
        "type": "text",
        "required": false
      },
      {
        "name": "modulesJson",
        "csName": "ModulesJson",
        "label": "Danh sách phân hệ JSON",
        "type": "text",
        "required": false
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "Tên người dùng",
        "type": "text",
        "required": false
      },
      {
        "name": "roleLevel",
        "csName": "RoleLevel",
        "label": "Vai trò cấp phép",
        "type": "text",
        "required": false
      },
      {
        "name": "assignedModulesCount",
        "csName": "AssignedModulesCount",
        "label": "Số phân hệ được cấp",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "grantedDTimeUTC",
        "csName": "GrantedDTimeUTC",
        "label": "Ngày cấp phép",
        "type": "text",
        "required": false
      },
      {
        "name": "expiredDTimeUTC",
        "csName": "ExpiredDTimeUTC",
        "label": "Ngày hết hạn",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-invoice-temp",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "NetworkSeqRptAdmin",
    "title": "Os Invoice Temp",
    "path": "/os-invoice-temp",
    "keyParam": "invoiceCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "invoiceCode",
        "label": "invoiceCode",
        "type": "text"
      },
      {
        "name": "invoiceStatus",
        "label": "invoiceStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "invoiceCode",
        "csName": "InvoiceCode",
        "label": "InvoiceCode",
        "type": "text",
        "required": true
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "refNo",
        "csName": "RefNo",
        "label": "RefNo",
        "type": "text",
        "required": false
      },
      {
        "name": "formNo",
        "csName": "FormNo",
        "label": "FormNo",
        "type": "text",
        "required": false
      },
      {
        "name": "sign",
        "csName": "Sign",
        "label": "Sign",
        "type": "text",
        "required": false
      },
      {
        "name": "sourceInvoiceCode",
        "csName": "SourceInvoiceCode",
        "label": "SourceInvoiceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceAdjType",
        "csName": "InvoiceAdjType",
        "label": "InvoiceAdjType",
        "type": "text",
        "required": false
      },
      {
        "name": "paymentMethodCode",
        "csName": "PaymentMethodCode",
        "label": "PaymentMethodCode",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceType2",
        "csName": "InvoiceType2",
        "label": "InvoiceType2",
        "type": "text",
        "required": false
      },
      {
        "name": "invoiceDateUTC",
        "csName": "InvoiceDateUTC",
        "label": "InvoiceDateUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTCode",
        "csName": "CustomerNNTCode",
        "label": "CustomerNNTCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTName",
        "csName": "CustomerNNTName",
        "label": "CustomerNNTName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTAddress",
        "csName": "CustomerNNTAddress",
        "label": "CustomerNNTAddress",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTPhone",
        "csName": "CustomerNNTPhone",
        "label": "CustomerNNTPhone",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTBankName",
        "csName": "CustomerNNTBankName",
        "label": "CustomerNNTBankName",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTEmail",
        "csName": "CustomerNNTEmail",
        "label": "CustomerNNTEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTAccNo",
        "csName": "CustomerNNTAccNo",
        "label": "CustomerNNTAccNo",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNNTBuyerName",
        "csName": "CustomerNNTBuyerName",
        "label": "CustomerNNTBuyerName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-invoice-temp-dtl",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Os Invoice Temp Dtl",
    "path": "/os-invoice-temp-dtl",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "invoiceCode",
        "label": "invoiceCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "invoiceCode",
        "csName": "InvoiceCode",
        "label": "InvoiceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "specName",
        "csName": "SpecName",
        "label": "SpecName",
        "type": "text",
        "required": false
      },
      {
        "name": "productID",
        "csName": "ProductID",
        "label": "ProductID",
        "type": "text",
        "required": false
      },
      {
        "name": "productName",
        "csName": "ProductName",
        "label": "ProductName",
        "type": "text",
        "required": false
      },
      {
        "name": "vatRateCode",
        "csName": "VATRateCode",
        "label": "VATRateCode",
        "type": "text",
        "required": false
      },
      {
        "name": "vatRate",
        "csName": "VATRate",
        "label": "VATRate",
        "type": "number",
        "required": false
      },
      {
        "name": "unitCode",
        "csName": "UnitCode",
        "label": "UnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "unitName",
        "csName": "UnitName",
        "label": "UnitName",
        "type": "text",
        "required": false
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": false
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": false
      },
      {
        "name": "valInvoice",
        "csName": "ValInvoice",
        "label": "ValInvoice",
        "type": "number",
        "required": false
      },
      {
        "name": "valTax",
        "csName": "ValTax",
        "label": "ValTax",
        "type": "number",
        "required": false
      },
      {
        "name": "inventoryCode",
        "csName": "InventoryCode",
        "label": "InventoryCode",
        "type": "text",
        "required": false
      },
      {
        "name": "discountRate",
        "csName": "DiscountRate",
        "label": "DiscountRate",
        "type": "number",
        "required": false
      },
      {
        "name": "valDiscount",
        "csName": "ValDiscount",
        "label": "ValDiscount",
        "type": "number",
        "required": false
      },
      {
        "name": "invoiceDtlStatus",
        "csName": "InvoiceDtlStatus",
        "label": "InvoiceDtlStatus",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-prdcenter-brand",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "OsMstSvUserBrand",
    "title": "Os Prdcenter Brand",
    "path": "/os-prdcenter-brand",
    "keyParam": "brandCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "brandCode",
        "label": "brandCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "brandCode",
        "csName": "BrandCode",
        "label": "BrandCode",
        "type": "text",
        "required": true
      },
      {
        "name": "brandName",
        "csName": "BrandName",
        "label": "BrandName",
        "type": "text",
        "required": false
      },
      {
        "name": "networkBrandCode",
        "csName": "NetworkBrandCode",
        "label": "NetworkBrandCode",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-prdcenter-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "OsMstSvUserBrand",
    "title": "Os Prdcenter User",
    "path": "/os-prdcenter-user",
    "keyParam": "userCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": true
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "UserName",
        "type": "text",
        "required": false
      },
      {
        "name": "userPassword",
        "csName": "UserPassword",
        "label": "UserPassword",
        "type": "text",
        "required": false
      },
      {
        "name": "userPasswordNew",
        "csName": "UserPasswordNew",
        "label": "UserPasswordNew",
        "type": "text",
        "required": false
      },
      {
        "name": "userEmail",
        "csName": "UserEmail",
        "label": "UserEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "effDTimeUTC",
        "csName": "EffDTimeUTC",
        "label": "EffDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "os-tvan-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "OsMstSvUserBrand",
    "title": "Os Tvan User",
    "path": "/os-tvan-user",
    "keyParam": "userCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "networkId",
        "label": "networkId",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": true
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "UserName",
        "type": "text",
        "required": false
      },
      {
        "name": "userPassword",
        "csName": "UserPassword",
        "label": "UserPassword",
        "type": "text",
        "required": false
      },
      {
        "name": "userPasswordNew",
        "csName": "UserPasswordNew",
        "label": "UserPasswordNew",
        "type": "text",
        "required": false
      },
      {
        "name": "userEmail",
        "csName": "UserEmail",
        "label": "UserEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "effDTimeUTC",
        "csName": "EffDTimeUTC",
        "label": "EffDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "pmt-payment-order",
    "group": "10. Hóa đơn, Thuế & Thanh toán",
    "code": "InvoiceTempPaymentExt",
    "title": "Lệnh thanh toán (Pmt_PaymentOrder)",
    "path": "/pmt-payment-order",
    "keyParam": "pmtOrdNoSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "pmtStatus",
        "label": "pmtStatus",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "pmtOrdNoSys",
        "csName": "PmtOrdNoSys",
        "label": "PmtOrdNoSys",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSysUser",
        "csName": "CustomerCodeSysUser",
        "label": "CustomerCodeSysUser",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeUser",
        "csName": "CustomerCodeUser",
        "label": "CustomerCodeUser",
        "type": "text",
        "required": false
      },
      {
        "name": "customerNameUser",
        "csName": "CustomerNameUser",
        "label": "CustomerNameUser",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtOrdType",
        "csName": "PmtOrdType",
        "label": "PmtOrdType",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtOrdNoPayGate",
        "csName": "PmtOrdNoPayGate",
        "label": "PmtOrdNoPayGate",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtPayGateOSCode",
        "csName": "PmtPayGateOSCode",
        "label": "PmtPayGateOSCode",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtMethodType",
        "csName": "PmtMethodType",
        "label": "PmtMethodType",
        "type": "text",
        "required": false
      },
      {
        "name": "orderNoSys",
        "csName": "OrderNoSys",
        "label": "OrderNoSys",
        "type": "text",
        "required": false
      },
      {
        "name": "orderSysType",
        "csName": "OrderSysType",
        "label": "OrderSysType",
        "type": "text",
        "required": false
      },
      {
        "name": "userCodeOwner",
        "csName": "UserCodeOwner",
        "label": "UserCodeOwner",
        "type": "text",
        "required": false
      },
      {
        "name": "pmtVal",
        "csName": "PmtVal",
        "label": "PmtVal",
        "type": "number",
        "required": false
      },
      {
        "name": "currencyCode",
        "csName": "CurrencyCode",
        "label": "CurrencyCode",
        "type": "text",
        "required": false
      },
      {
        "name": "exchangeRate",
        "csName": "ExchangeRate",
        "label": "ExchangeRate",
        "type": "number",
        "required": false
      },
      {
        "name": "createByCustomerCodeSys",
        "csName": "CreateByCustomerCodeSys",
        "label": "CreateByCustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "createByCustomerCode",
        "csName": "CreateByCustomerCode",
        "label": "CreateByCustomerCode",
        "type": "text",
        "required": false
      },
      {
        "name": "createByCustomerName",
        "csName": "CreateByCustomerName",
        "label": "CreateByCustomerName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "prd-attribute",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "PrdSpecMediaCatalog",
    "title": "Prd Attribute",
    "path": "/prd-attribute",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "productCode",
        "label": "productCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "productCode",
        "csName": "ProductCode",
        "label": "Mã sản phẩm",
        "type": "text",
        "required": false
      },
      {
        "name": "attributeCode",
        "csName": "AttributeCode",
        "label": "Mã thuộc tính",
        "type": "text",
        "required": false
      },
      {
        "name": "attributeValue",
        "csName": "AttributeValue",
        "label": "Giá trị thuộc tính",
        "type": "text",
        "required": false
      },
      {
        "name": "productName",
        "csName": "ProductName",
        "label": "Tên sản phẩm / Gói dịch vụ",
        "type": "text",
        "required": false
      },
      {
        "name": "attributeName",
        "csName": "AttributeName",
        "label": "Tên thuộc tính",
        "type": "text",
        "required": false
      },
      {
        "name": "unitOfMeasure",
        "csName": "UnitOfMeasure",
        "label": "Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự hiển thị",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "prd-bom",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductServiceOrder",
    "title": "Định mức vật tư (Prd_BOM)",
    "path": "/prd-bom",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "productCodeParent",
        "label": "productCodeParent",
        "type": "text"
      },
      {
        "name": "productCode",
        "label": "productCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productCode",
        "csName": "ProductCode",
        "label": "ProductCode",
        "type": "text",
        "required": false
      },
      {
        "name": "orgIDParent",
        "csName": "OrgIDParent",
        "label": "OrgIDParent",
        "type": "text",
        "required": false
      },
      {
        "name": "productCodeParent",
        "csName": "ProductCodeParent",
        "label": "ProductCodeParent",
        "type": "text",
        "required": false
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "mp_ProductCode",
        "csName": "mp_ProductCode",
        "label": "mp_ProductCode",
        "type": "text",
        "required": false
      },
      {
        "name": "mp_ProductName",
        "csName": "mp_ProductName",
        "label": "mp_ProductName",
        "type": "text",
        "required": false
      },
      {
        "name": "mp_UPBuy",
        "csName": "mp_UPBuy",
        "label": "mp_UPBuy",
        "type": "number",
        "required": false
      },
      {
        "name": "mp_UPSell",
        "csName": "mp_UPSell",
        "label": "mp_UPSell",
        "type": "number",
        "required": false
      },
      {
        "name": "mp_ProductCodeUser",
        "csName": "mp_ProductCodeUser",
        "label": "mp_ProductCodeUser",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "prd-prdid-custom-field",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductCatalogExt",
    "title": "Prd Prdid Custom Field",
    "path": "/prd-prdid-custom-field",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "prdCustomFieldCode",
        "csName": "PrdCustomFieldCode",
        "label": "PrdCustomFieldCode",
        "type": "text",
        "required": false
      },
      {
        "name": "prdCustomFieldName",
        "csName": "PrdCustomFieldName",
        "label": "PrdCustomFieldName",
        "type": "text",
        "required": false
      },
      {
        "name": "dbPhysicalType",
        "csName": "DBPhysicalType",
        "label": "DBPhysicalType",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "prd-product-id",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductServiceOrder",
    "title": "Sản phẩm (Prd_ProductID)",
    "path": "/prd-product-id",
    "keyParam": "productId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "productId",
        "label": "productId",
        "type": "text"
      },
      {
        "name": "specCode",
        "label": "specCode",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productID",
        "csName": "ProductID",
        "label": "ProductID",
        "type": "text",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "prdCustomFieldCode",
        "csName": "PrdCustomFieldCode",
        "label": "PrdCustomFieldCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productionDate",
        "csName": "ProductionDate",
        "label": "ProductionDate",
        "type": "date",
        "required": false
      },
      {
        "name": "lotNo",
        "csName": "LOTNo",
        "label": "LOTNo",
        "type": "text",
        "required": false
      },
      {
        "name": "buyDate",
        "csName": "BuyDate",
        "label": "BuyDate",
        "type": "date",
        "required": false
      },
      {
        "name": "secretNo",
        "csName": "SecretNo",
        "label": "SecretNo",
        "type": "text",
        "required": false
      },
      {
        "name": "warrantyStartDate",
        "csName": "WarrantyStartDate",
        "label": "WarrantyStartDate",
        "type": "date",
        "required": false
      },
      {
        "name": "warrantyExpiredDate",
        "csName": "WarrantyExpiredDate",
        "label": "WarrantyExpiredDate",
        "type": "date",
        "required": false
      },
      {
        "name": "warrantyDuration",
        "csName": "WarrantyDuration",
        "label": "WarrantyDuration",
        "type": "number",
        "required": false
      },
      {
        "name": "refNo1",
        "csName": "RefNo1",
        "label": "RefNo1",
        "type": "text",
        "required": false
      },
      {
        "name": "refBiz1",
        "csName": "RefBiz1",
        "label": "RefBiz1",
        "type": "text",
        "required": false
      },
      {
        "name": "refNo2",
        "csName": "RefNo2",
        "label": "RefNo2",
        "type": "text",
        "required": false
      },
      {
        "name": "refBiz2",
        "csName": "RefBiz2",
        "label": "RefBiz2",
        "type": "text",
        "required": false
      },
      {
        "name": "refNo3",
        "csName": "RefNo3",
        "label": "RefNo3",
        "type": "text",
        "required": false
      },
      {
        "name": "refBiz3",
        "csName": "RefBiz3",
        "label": "RefBiz3",
        "type": "text",
        "required": false
      },
      {
        "name": "buyer",
        "csName": "Buyer",
        "label": "Buyer",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "product-custom-field",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductServiceOrder",
    "title": "Product Custom Field",
    "path": "/product-custom-field",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productCustomFieldCode",
        "csName": "ProductCustomFieldCode",
        "label": "ProductCustomFieldCode",
        "type": "text",
        "required": false
      },
      {
        "name": "productCustomFieldName",
        "csName": "ProductCustomFieldName",
        "label": "ProductCustomFieldName",
        "type": "text",
        "required": false
      },
      {
        "name": "dbPhysicalType",
        "csName": "DBPhysicalType",
        "label": "DBPhysicalType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "rptsv-sys-access",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "RptSvUserCksAgent",
    "title": "Rptsv Sys Access",
    "path": "/rptsv-sys-access",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "groupCode",
        "label": "groupCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "csName": "GroupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "required": false
      },
      {
        "name": "objectCode",
        "csName": "ObjectCode",
        "label": "Mã chức năng",
        "type": "text",
        "required": false
      },
      {
        "name": "groupName",
        "csName": "GroupName",
        "label": "Tên nhóm quyền báo cáo",
        "type": "text",
        "required": false
      },
      {
        "name": "objectName",
        "csName": "ObjectName",
        "label": "Tên báo cáo / Chức năng",
        "type": "text",
        "required": false
      },
      {
        "name": "canView",
        "csName": "CanView",
        "label": "Quyền xem",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "canExportExcel",
        "csName": "CanExportExcel",
        "label": "Quyền xuất Excel/PDF",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "dataScope",
        "csName": "DataScope",
        "label": "Phạm vi dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "rptsv-sys-group",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "NetworkSeqRptAdmin",
    "title": "Rptsv Sys Group",
    "path": "/rptsv-sys-group",
    "keyParam": "groupCode",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "groupCode",
        "label": "groupCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "csName": "GroupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "required": true
      },
      {
        "name": "groupName",
        "csName": "GroupName",
        "label": "Tên nhóm",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "groupDesc",
        "csName": "GroupDesc",
        "label": "Mô tả nhóm báo cáo",
        "type": "text",
        "required": false
      },
      {
        "name": "memberCount",
        "csName": "MemberCount",
        "label": "Số thành viên",
        "type": "number",
        "required": false
      },
      {
        "name": "reportCount",
        "csName": "ReportCount",
        "label": "Số báo cáo được cấp",
        "type": "number",
        "required": false
      },
      {
        "name": "dataScope",
        "csName": "DataScope",
        "label": "Phạm vi dữ liệu",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "rptsv-sys-object",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "NetworkSeqRptAdmin",
    "title": "Rptsv Sys Object",
    "path": "/rptsv-sys-object",
    "keyParam": "objectCode",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "objectCode",
        "label": "objectCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "objectCode",
        "csName": "ObjectCode",
        "label": "ObjectCode",
        "type": "text",
        "required": true
      },
      {
        "name": "objectName",
        "csName": "ObjectName",
        "label": "ObjectName",
        "type": "text",
        "required": false
      },
      {
        "name": "serviceCode",
        "csName": "ServiceCode",
        "label": "ServiceCode",
        "type": "text",
        "required": false
      },
      {
        "name": "objectType",
        "csName": "ObjectType",
        "label": "ObjectType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagExecModal",
        "csName": "FlagExecModal",
        "label": "FlagExecModal",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "rptsv-sys-user",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "RptSvUserCksAgent",
    "title": "Rptsv Sys User",
    "path": "/rptsv-sys-user",
    "keyParam": "userCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": true
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "UserName",
        "type": "text",
        "required": false
      },
      {
        "name": "dlCode",
        "csName": "DLCode",
        "label": "DLCode",
        "type": "text",
        "required": false
      },
      {
        "name": "userPassword",
        "csName": "UserPassword",
        "label": "UserPassword",
        "type": "text",
        "required": false
      },
      {
        "name": "userPasswordNew",
        "csName": "UserPasswordNew",
        "label": "UserPasswordNew",
        "type": "text",
        "required": false
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "userID",
        "csName": "UserID",
        "label": "UserID",
        "type": "text",
        "required": false
      },
      {
        "name": "flagSysAdmin",
        "csName": "FlagSysAdmin",
        "label": "FlagSysAdmin",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "seq-common",
    "group": "11. Webhook, Sequence & Tích hợp",
    "code": "NetworkSeqRptAdmin",
    "title": "Seq Common",
    "path": "/seq-common",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [
      "next"
    ],
    "filters": [
      {
        "name": "sequenceType",
        "label": "sequenceType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "sequenceType",
        "csName": "SequenceType",
        "label": "Loại bộ đếm",
        "type": "text",
        "required": false
      },
      {
        "name": "param_Prefix",
        "csName": "Param_Prefix",
        "label": "Tiền tố mã",
        "type": "text",
        "required": false
      },
      {
        "name": "param_Postfix",
        "csName": "Param_Postfix",
        "label": "Hậu tố mã",
        "type": "text",
        "required": false
      },
      {
        "name": "sequenceAmount",
        "csName": "SequenceAmount",
        "label": "Giá trị hiện tại",
        "type": "number",
        "required": false
      },
      {
        "name": "sequenceName",
        "csName": "SequenceName",
        "label": "Tên bộ sinh mã",
        "type": "text",
        "required": false
      },
      {
        "name": "resetPeriod",
        "csName": "ResetPeriod",
        "label": "Chu kỳ reset bộ đếm",
        "type": "text",
        "required": false
      },
      {
        "name": "paddingLength",
        "csName": "PaddingLength",
        "label": "Độ dài đệm số",
        "type": "number",
        "required": false
      },
      {
        "name": "lastGeneratedCode",
        "csName": "LastGeneratedCode",
        "label": "Mã cấp gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "moduleScope",
        "csName": "ModuleScope",
        "label": "Phân hệ sử dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "seq-msg-id",
    "group": "11. Webhook, Sequence & Tích hợp",
    "code": "CcqAgentZaloWebhook",
    "title": "Seq Msg Id",
    "path": "/seq-msg-id",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [
      "next"
    ],
    "filters": [],
    "fields": [
      {
        "name": "msgPrefix",
        "csName": "MsgPrefix",
        "label": "Tiền tố MsgID",
        "type": "text",
        "required": false
      },
      {
        "name": "currentSeq",
        "csName": "CurrentSeq",
        "label": "Số thứ tự hiện tại",
        "type": "number",
        "required": false
      },
      {
        "name": "lastMsgId",
        "csName": "LastMsgId",
        "label": "MsgID gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "channelCode",
        "csName": "ChannelCode",
        "label": "Kênh tin nhắn",
        "type": "text",
        "required": false
      },
      {
        "name": "oaId",
        "csName": "OaId",
        "label": "Mã tài khoản OA/Page",
        "type": "text",
        "required": false
      },
      {
        "name": "dailyCount",
        "csName": "DailyCount",
        "label": "Số tin trong ngày",
        "type": "number",
        "required": false
      },
      {
        "name": "retryQueueSize",
        "csName": "RetryQueueSize",
        "label": "Hàng đợi gửi lại",
        "type": "number",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Trạng thái luồng",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "ser-ro",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "CcqAgentZaloWebhook",
    "title": "Lệnh sửa chữa Dịch vụ (Ser_RO)",
    "path": "/ser-ro",
    "keyParam": "roNoSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "roNoSys",
        "label": "roNoSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "roNoSys",
        "csName": "RONoSys",
        "label": "RONoSys",
        "type": "text",
        "required": true
      },
      {
        "name": "plateNoSys",
        "csName": "PlateNoSys",
        "label": "PlateNoSys",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "roStatus",
        "csName": "ROStatus",
        "label": "ROStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "ser-ro-part",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductServiceOrder",
    "title": "Ser Ro Part",
    "path": "/ser-ro-part",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "roNoSys",
        "label": "roNoSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "roNoSys",
        "csName": "RONoSys",
        "label": "RONoSys",
        "type": "text",
        "required": false
      },
      {
        "name": "idxPrdPart",
        "csName": "IdxPrdPart",
        "label": "IdxPrdPart",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productCodePart",
        "csName": "ProductCodePart",
        "label": "ProductCodePart",
        "type": "text",
        "required": false
      },
      {
        "name": "productCodeUserPart",
        "csName": "ProductCodeUserPart",
        "label": "ProductCodeUserPart",
        "type": "text",
        "required": false
      },
      {
        "name": "productNamePart",
        "csName": "ProductNamePart",
        "label": "ProductNamePart",
        "type": "text",
        "required": false
      },
      {
        "name": "unitCode",
        "csName": "UnitCode",
        "label": "UnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "repairType",
        "csName": "RepairType",
        "label": "RepairType",
        "type": "text",
        "required": false
      },
      {
        "name": "objectType",
        "csName": "ObjectType",
        "label": "ObjectType",
        "type": "text",
        "required": false
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "motp_ObjectTypeName",
        "csName": "motp_ObjectTypeName",
        "label": "motp_ObjectTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "sro_RONo",
        "csName": "sro_RONo",
        "label": "sro_RONo",
        "type": "text",
        "required": false
      },
      {
        "name": "groupRepairType",
        "csName": "GroupRepairType",
        "label": "GroupRepairType",
        "type": "text",
        "required": false
      },
      {
        "name": "groupRepairTypeName",
        "csName": "GroupRepairTypeName",
        "label": "GroupRepairTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "mu_UnitName",
        "csName": "mu_UnitName",
        "label": "mu_UnitName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "ser-ro-service",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "ProductServiceOrder",
    "title": "Ser Ro Service",
    "path": "/ser-ro-service",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "roNoSys",
        "label": "roNoSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "roNoSys",
        "csName": "RONoSys",
        "label": "RONoSys",
        "type": "text",
        "required": false
      },
      {
        "name": "idxPrdService",
        "csName": "IdxPrdService",
        "label": "IdxPrdService",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "productCodeService",
        "csName": "ProductCodeService",
        "label": "ProductCodeService",
        "type": "text",
        "required": false
      },
      {
        "name": "productCodeUserService",
        "csName": "ProductCodeUserService",
        "label": "ProductCodeUserService",
        "type": "text",
        "required": false
      },
      {
        "name": "productNameService",
        "csName": "ProductNameService",
        "label": "ProductNameService",
        "type": "text",
        "required": false
      },
      {
        "name": "unitCode",
        "csName": "UnitCode",
        "label": "UnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "repairType",
        "csName": "RepairType",
        "label": "RepairType",
        "type": "text",
        "required": false
      },
      {
        "name": "objectType",
        "csName": "ObjectType",
        "label": "ObjectType",
        "type": "text",
        "required": false
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "motp_ObjectTypeName",
        "csName": "motp_ObjectTypeName",
        "label": "motp_ObjectTypeName",
        "type": "text",
        "required": false
      },
      {
        "name": "sropst_GroupRepairType",
        "csName": "sropst_GroupRepairType",
        "label": "sropst_GroupRepairType",
        "type": "text",
        "required": false
      },
      {
        "name": "groupRepairType",
        "csName": "GroupRepairType",
        "label": "GroupRepairType",
        "type": "text",
        "required": false
      },
      {
        "name": "groupRepairTypeName",
        "csName": "GroupRepairTypeName",
        "label": "GroupRepairTypeName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "settings",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "SystemSetting",
    "title": "Cấu hình hệ thống (SystemSetting)",
    "path": "/settings",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "category",
        "label": "category",
        "type": "text"
      },
      {
        "name": "q",
        "label": "q",
        "type": "text"
      },
      {
        "name": "isActive",
        "label": "isActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "settingKey",
        "csName": "SettingKey",
        "label": "SettingKey",
        "type": "text",
        "required": false
      },
      {
        "name": "category",
        "csName": "Category",
        "label": "Category",
        "type": "text",
        "required": false
      },
      {
        "name": "displayName",
        "csName": "DisplayName",
        "label": "DisplayName",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultSlaId",
        "csName": "DefaultSlaId",
        "label": "DefaultSlaId",
        "type": "number",
        "required": false
      },
      {
        "name": "warnBeforeMinutes",
        "csName": "WarnBeforeMinutes",
        "label": "WarnBeforeMinutes",
        "type": "number",
        "required": false
      },
      {
        "name": "maxConcurrentTickets",
        "csName": "MaxConcurrentTickets",
        "label": "MaxConcurrentTickets",
        "type": "number",
        "required": false
      },
      {
        "name": "channelCode",
        "csName": "ChannelCode",
        "label": "ChannelCode",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCode",
        "csName": "AgentCode",
        "label": "AgentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "autoAssignMode",
        "csName": "AutoAssignMode",
        "label": "AutoAssignMode",
        "type": "text",
        "required": false
      },
      {
        "name": "flagAllocateEven",
        "csName": "FlagAllocateEven",
        "label": "FlagAllocateEven",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAssignAgent",
        "csName": "FlagAssignAgent",
        "label": "FlagAssignAgent",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagAllMissedCall",
        "csName": "FlagAllMissedCall",
        "label": "FlagAllMissedCall",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifySystem",
        "csName": "FlagNotifySystem",
        "label": "FlagNotifySystem",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifyEmail",
        "csName": "FlagNotifyEmail",
        "label": "FlagNotifyEmail",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifySMS",
        "csName": "FlagNotifySMS",
        "label": "FlagNotifySMS",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagNotifyZalo",
        "csName": "FlagNotifyZalo",
        "label": "FlagNotifyZalo",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "sla-customer-group-cn",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "SlaSpec",
    "title": "Sla Customer Group Cn",
    "path": "/sla-customer-group-cn",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "slaid",
        "label": "slaid",
        "type": "text"
      },
      {
        "name": "customerGrpCode",
        "label": "customerGrpCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "customerGrpCode",
        "csName": "CustomerGrpCode",
        "label": "Mã nhóm khách hàng",
        "type": "text",
        "required": false
      },
      {
        "name": "slaid",
        "csName": "SLAID",
        "label": "Mã cấu hình SLA",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "customerGrpName",
        "csName": "CustomerGrpName",
        "label": "Tên nhóm khách hàng",
        "type": "text",
        "required": false
      },
      {
        "name": "slaLevel",
        "csName": "SLALevel",
        "label": "Hạng cam kết SLA",
        "type": "text",
        "required": false
      },
      {
        "name": "firstResponseMin",
        "csName": "FirstResponseMin",
        "label": "Phản hồi đầu (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "resolutionMin",
        "csName": "ResolutionMin",
        "label": "Giải quyết tối đa (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú chính sách",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sla-ticket-custom-type",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "SlaSpec",
    "title": "Sla Ticket Custom Type",
    "path": "/sla-ticket-custom-type",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "slaid",
        "label": "slaid",
        "type": "text"
      },
      {
        "name": "ticketCustomType",
        "label": "ticketCustomType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "slaid",
        "csName": "SLAID",
        "label": "Mã cấu hình SLA",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketCustomType",
        "csName": "TicketCustomType",
        "label": "Mã loại phiếu tùy chỉnh",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketCustomTypeName",
        "csName": "TicketCustomTypeName",
        "label": "Tên phân loại phiếu",
        "type": "text",
        "required": false
      },
      {
        "name": "slaLevel",
        "csName": "SLALevel",
        "label": "Hạng SLA áp dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "firstResponseMin",
        "csName": "FirstResponseMin",
        "label": "Phản hồi đầu (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "resolutionMin",
        "csName": "ResolutionMin",
        "label": "Giải quyết tối đa (phút)",
        "type": "number",
        "required": false
      },
      {
        "name": "businessHourMode",
        "csName": "BusinessHourMode",
        "label": "Lịch làm việc tính SLA",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "slas",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "SkyCs",
    "title": "Cấu hình SLA SkyCS (SLA)",
    "path": "/slas",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [],
    "fields": [
      {
        "name": "level",
        "csName": "Level",
        "label": "Level",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false
      },
      {
        "name": "businessHourId",
        "csName": "BusinessHourId",
        "label": "BusinessHourId",
        "type": "number",
        "required": false
      },
      {
        "name": "firstResponseTimeDesc",
        "csName": "FirstResponseTimeDesc",
        "label": "FirstResponseTimeDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "everyResponseTimeDesc",
        "csName": "EveryResponseTimeDesc",
        "label": "EveryResponseTimeDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "resolutionTimeDesc",
        "csName": "ResolutionTimeDesc",
        "label": "ResolutionTimeDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "andConditionDetails",
        "csName": "ANDConditionDetails",
        "label": "ANDConditionDetails",
        "type": "text",
        "required": false
      },
      {
        "name": "orConditionDetails",
        "csName": "ORConditionDetails",
        "label": "ORConditionDetails",
        "type": "text",
        "required": false
      },
      {
        "name": "isActive",
        "csName": "IsActive",
        "label": "IsActive",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "spec-custom-field",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "SlaSpec",
    "title": "Spec Custom Field",
    "path": "/spec-custom-field",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "specCustomFieldCode",
        "csName": "SpecCustomFieldCode",
        "label": "SpecCustomFieldCode",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "specCustomFieldName",
        "csName": "SpecCustomFieldName",
        "label": "SpecCustomFieldName",
        "type": "text",
        "required": false
      },
      {
        "name": "dbPhysicalType",
        "csName": "DBPhysicalType",
        "label": "DBPhysicalType",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "spec-unit",
    "group": "7. Sản phẩm, Xe & Dịch vụ (RO)",
    "code": "SlaSpec",
    "title": "Spec Unit",
    "path": "/spec-unit",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "specCode",
        "label": "specCode",
        "type": "text"
      },
      {
        "name": "unitCode",
        "label": "unitCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false
      },
      {
        "name": "unitCode",
        "csName": "UnitCode",
        "label": "UnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "standardUnitCode",
        "csName": "StandardUnitCode",
        "label": "StandardUnitCode",
        "type": "text",
        "required": false
      },
      {
        "name": "specUnitDesc",
        "csName": "SpecUnitDesc",
        "label": "SpecUnitDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": false
      },
      {
        "name": "length",
        "csName": "Length",
        "label": "Length",
        "type": "number",
        "required": false
      },
      {
        "name": "width",
        "csName": "Width",
        "label": "Width",
        "type": "number",
        "required": false
      },
      {
        "name": "height",
        "csName": "Height",
        "label": "Height",
        "type": "number",
        "required": false
      },
      {
        "name": "volume",
        "csName": "Volume",
        "label": "Volume",
        "type": "number",
        "required": false
      },
      {
        "name": "weight",
        "csName": "Weight",
        "label": "Weight",
        "type": "number",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "st-survey-form",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "StSurveyForm",
    "title": "Mẫu khảo sát (St_SurveyForm)",
    "path": "/st-survey-form",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "code",
        "label": "code",
        "type": "text"
      },
      {
        "name": "name",
        "label": "name",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "frmSurveyCode",
        "csName": "FrmSurveyCode",
        "label": "FrmSurveyCode",
        "type": "text",
        "required": false
      },
      {
        "name": "frmSurveyName",
        "csName": "FrmSurveyName",
        "label": "FrmSurveyName",
        "type": "text",
        "required": false
      },
      {
        "name": "frmSurveyDesc",
        "csName": "FrmSurveyDesc",
        "label": "FrmSurveyDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "dTimeUsed",
        "csName": "DTimeUsed",
        "label": "DTimeUsed",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "submission-form-message",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "SubmissionOaNotify",
    "title": "Submission Form Message",
    "path": "/submission-form-message",
    "keyParam": "subFormCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "subFormCode",
        "label": "subFormCode",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "subFormCode",
        "csName": "SubFormCode",
        "label": "SubFormCode",
        "type": "text",
        "required": false
      },
      {
        "name": "message",
        "csName": "Message",
        "label": "Message",
        "type": "text",
        "required": false
      },
      {
        "name": "subTitle",
        "csName": "SubTitle",
        "label": "SubTitle",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "subTitleSend",
        "csName": "SubTitleSend",
        "label": "SubTitleSend",
        "type": "text",
        "required": false
      },
      {
        "name": "messageSend",
        "csName": "MessageSend",
        "label": "MessageSend",
        "type": "text",
        "required": false
      },
      {
        "name": "emailFrom",
        "csName": "EmailFrom",
        "label": "EmailFrom",
        "type": "text",
        "required": false
      },
      {
        "name": "emailTo",
        "csName": "EmailTo",
        "label": "EmailTo",
        "type": "text",
        "required": false
      },
      {
        "name": "lst_Mst_SubmissionFormZNS",
        "csName": "Lst_Mst_SubmissionFormZNS",
        "label": "Lst_Mst_SubmissionFormZNS",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "submission-form-zns",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "SubmissionOaNotify",
    "title": "Submission Form Zns",
    "path": "/submission-form-zns",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "subFormCode",
        "label": "subFormCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "subFormCode",
        "csName": "SubFormCode",
        "label": "SubFormCode",
        "type": "text",
        "required": false
      },
      {
        "name": "paramSFCodeZNS",
        "csName": "ParamSFCodeZNS",
        "label": "ParamSFCodeZNS",
        "type": "text",
        "required": false
      },
      {
        "name": "sourceDataType",
        "csName": "SourceDataType",
        "label": "SourceDataType",
        "type": "text",
        "required": false
      },
      {
        "name": "paramSFCode",
        "csName": "ParamSFCode",
        "label": "ParamSFCode",
        "type": "text",
        "required": false
      },
      {
        "name": "paramValue",
        "csName": "ParamValue",
        "label": "ParamValue",
        "type": "text",
        "required": false
      },
      {
        "name": "paramSFName",
        "csName": "ParamSFName",
        "label": "ParamSFName",
        "type": "text",
        "required": false
      },
      {
        "name": "paramSFType",
        "csName": "ParamSFType",
        "label": "ParamSFType",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sv-call-survey",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "StSurveyForm",
    "title": "Khảo sát cuộc gọi (Sv_CallSurvey)",
    "path": "/sv-call-survey",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "status",
        "label": "status",
        "type": "text"
      },
      {
        "name": "agentCode",
        "label": "agentCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "surveyCode",
        "csName": "SurveyCode",
        "label": "SurveyCode",
        "type": "text",
        "required": false
      },
      {
        "name": "surveyName",
        "csName": "SurveyName",
        "label": "SurveyName",
        "type": "text",
        "required": false
      },
      {
        "name": "callId",
        "csName": "CallId",
        "label": "CallId",
        "type": "text",
        "required": false
      },
      {
        "name": "orgIDCreate",
        "csName": "OrgIDCreate",
        "label": "OrgIDCreate",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCodeCreate",
        "csName": "AgentCodeCreate",
        "label": "AgentCodeCreate",
        "type": "text",
        "required": false
      },
      {
        "name": "etScrTplCodeSys",
        "csName": "ETScrTplCodeSys",
        "label": "ETScrTplCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "orgIDSurvey",
        "csName": "OrgIDSurvey",
        "label": "OrgIDSurvey",
        "type": "text",
        "required": false
      },
      {
        "name": "agentCodeSurvey",
        "csName": "AgentCodeSurvey",
        "label": "AgentCodeSurvey",
        "type": "text",
        "required": false
      },
      {
        "name": "agentNameSurvey",
        "csName": "AgentNameSurvey",
        "label": "AgentNameSurvey",
        "type": "text",
        "required": false
      },
      {
        "name": "surveyDate",
        "csName": "SurveyDate",
        "label": "SurveyDate",
        "type": "date",
        "required": false
      },
      {
        "name": "jsonSurveyInfo",
        "csName": "JsonSurveyInfo",
        "label": "JsonSurveyInfo",
        "type": "text",
        "required": false
      },
      {
        "name": "surveyDTimeUTC",
        "csName": "SurveyDTimeUTC",
        "label": "SurveyDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "surveyBy",
        "csName": "SurveyBy",
        "label": "SurveyBy",
        "type": "text",
        "required": false
      },
      {
        "name": "surveyStatus",
        "csName": "SurveyStatus",
        "label": "SurveyStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "cc_StartDTime",
        "csName": "cc_StartDTime",
        "label": "cc_StartDTime",
        "type": "text",
        "required": false
      },
      {
        "name": "cc_RecFilePath",
        "csName": "cc_RecFilePath",
        "label": "cc_RecFilePath",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "svimp-audio-analysis",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SoundImprove",
    "title": "Svimp Audio Analysis",
    "path": "/svimp-audio-analysis",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "audioAnalysisCodeSys",
        "label": "audioAnalysisCodeSys",
        "type": "text"
      },
      {
        "name": "callId",
        "label": "callId",
        "type": "text"
      },
      {
        "name": "statusDtl",
        "label": "statusDtl",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "audioAnalysisCodeSys",
        "csName": "AudioAnalysisCodeSys",
        "label": "AudioAnalysisCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "callId",
        "csName": "CallId",
        "label": "CallId",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "callType",
        "csName": "CallType",
        "label": "CallType",
        "type": "text",
        "required": false
      },
      {
        "name": "extId",
        "csName": "ExtId",
        "label": "ExtId",
        "type": "text",
        "required": false
      },
      {
        "name": "remoteNumber",
        "csName": "RemoteNumber",
        "label": "RemoteNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "audioId",
        "csName": "AudioId",
        "label": "AudioId",
        "type": "text",
        "required": false
      },
      {
        "name": "audioName",
        "csName": "AudioName",
        "label": "AudioName",
        "type": "text",
        "required": false
      },
      {
        "name": "talkTime",
        "csName": "TalkTime",
        "label": "TalkTime",
        "type": "number",
        "required": false
      },
      {
        "name": "talkTimeToMinutes",
        "csName": "TalkTimeToMinutes",
        "label": "TalkTimeToMinutes",
        "type": "number",
        "required": false
      },
      {
        "name": "audioAnalysisStatus",
        "csName": "AudioAnalysisStatus",
        "label": "AudioAnalysisStatus",
        "type": "text",
        "required": false
      },
      {
        "name": "processDTimeUTC",
        "csName": "ProcessDTimeUTC",
        "label": "ProcessDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "processBy",
        "csName": "ProcessBy",
        "label": "ProcessBy",
        "type": "text",
        "required": false
      },
      {
        "name": "analysisDTimeUTC",
        "csName": "AnalysisDTimeUTC",
        "label": "AnalysisDTimeUTC",
        "type": "text",
        "required": false
      },
      {
        "name": "analysisBy",
        "csName": "AnalysisBy",
        "label": "AnalysisBy",
        "type": "text",
        "required": false
      },
      {
        "name": "analysisError",
        "csName": "AnalysisError",
        "label": "AnalysisError",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "svimp-honorific",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SoundImprove",
    "title": "Svimp Honorific",
    "path": "/svimp-honorific",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "svImprvCodeSys",
        "label": "svImprvCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "svImprvCodeSys",
        "csName": "SvImprvCodeSys",
        "label": "SvImprvCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "idx",
        "csName": "Idx",
        "label": "Idx",
        "type": "number",
        "required": false
      },
      {
        "name": "wordDesc",
        "csName": "WordDesc",
        "label": "WordDesc",
        "type": "text",
        "required": false
      },
      {
        "name": "qtyStd",
        "csName": "QtyStd",
        "label": "QtyStd",
        "type": "number",
        "required": false
      },
      {
        "name": "flagIsRequire",
        "csName": "FlagIsRequire",
        "label": "FlagIsRequire",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "svimp-svimprv",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SoundImprove",
    "title": "Svimp Svimprv",
    "path": "/svimp-svimprv",
    "keyParam": "svImprvCodeSys",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "svImprvCodeSys",
        "label": "svImprvCodeSys",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "svImprvCodeSys",
        "csName": "SvImprvCodeSys",
        "label": "SvImprvCodeSys",
        "type": "text",
        "required": true
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvCode",
        "csName": "SvImprvCode",
        "label": "SvImprvCode",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvItType",
        "csName": "SvImprvItType",
        "label": "SvImprvItType",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvName",
        "csName": "SvImprvName",
        "label": "SvImprvName",
        "type": "text",
        "required": false
      },
      {
        "name": "dtimeUsed",
        "csName": "DtimeUsed",
        "label": "DtimeUsed",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "msiitp_SvImprvItType",
        "csName": "msiitp_SvImprvItType",
        "label": "msiitp_SvImprvItType",
        "type": "text",
        "required": false
      },
      {
        "name": "msiitp_SvImprvItTypeName",
        "csName": "msiitp_SvImprvItTypeName",
        "label": "msiitp_SvImprvItTypeName",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "svimp-talktime",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SoundImprove",
    "title": "Svimp Talktime",
    "path": "/svimp-talktime",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "svImprvCodeSys",
        "label": "svImprvCodeSys",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "svImprvCodeSys",
        "csName": "SvImprvCodeSys",
        "label": "SvImprvCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "svImprvItCode",
        "csName": "SvImprvItCode",
        "label": "SvImprvItCode",
        "type": "text",
        "required": false
      },
      {
        "name": "talkTimeMinValue",
        "csName": "TalkTimeMinValue",
        "label": "TalkTimeMinValue",
        "type": "number",
        "required": false
      },
      {
        "name": "talkTimeMaxValue",
        "csName": "TalkTimeMaxValue",
        "label": "TalkTimeMaxValue",
        "type": "number",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "talkTimeMinValueToTime",
        "csName": "TalkTimeMinValueToTime",
        "label": "TalkTimeMinValueToTime",
        "type": "text",
        "required": false
      },
      {
        "name": "talkTimeMaxValueToTime",
        "csName": "TalkTimeMaxValueToTime",
        "label": "TalkTimeMaxValueToTime",
        "type": "text",
        "required": false
      },
      {
        "name": "msii_SvImprvItCode",
        "csName": "msii_SvImprvItCode",
        "label": "msii_SvImprvItCode",
        "type": "text",
        "required": false
      },
      {
        "name": "msii_SvImprvItName",
        "csName": "msii_SvImprvItName",
        "label": "msii_SvImprvItName",
        "type": "text",
        "required": false
      },
      {
        "name": "msii_SvImprvItDesc",
        "csName": "msii_SvImprvItDesc",
        "label": "msii_SvImprvItDesc",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sys-ability-view-call",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "SysSolutionInosOs",
    "title": "Sys Ability View Call",
    "path": "/sys-ability-view-call",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "groupCode",
        "label": "groupCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "csName": "GroupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagViewUserAction",
        "csName": "FlagViewUserAction",
        "label": "Xem theo cá nhân",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagViewDepartment",
        "csName": "FlagViewDepartment",
        "label": "Xem theo phòng ban",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagViewCompany",
        "csName": "FlagViewCompany",
        "label": "Xem toàn công ty",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagViewAll",
        "csName": "FlagViewAll",
        "label": "Xem toàn hệ thống",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "groupName",
        "csName": "GroupName",
        "label": "Tên nhóm quyền tổng đài",
        "type": "text",
        "required": false
      },
      {
        "name": "canListenRecording",
        "csName": "CanListenRecording",
        "label": "Nghe lại file ghi âm",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "canDownloadRecording",
        "csName": "CanDownloadRecording",
        "label": "Tải file ghi âm (.wav)",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "canMonitorLive",
        "csName": "CanMonitorLive",
        "label": "Giám sát cuộc gọi trực tiếp",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "sys-access",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysAccess",
    "title": "Phân quyền Access (Sys_Access)",
    "path": "/sys-access",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "groupCode",
        "label": "groupCode",
        "type": "text"
      },
      {
        "name": "objectCode",
        "label": "objectCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "csName": "GroupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "required": false
      },
      {
        "name": "objectCode",
        "csName": "ObjectCode",
        "label": "Mã chức năng",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "groupName",
        "csName": "GroupName",
        "label": "Tên nhóm người dùng",
        "type": "text",
        "required": false
      },
      {
        "name": "objectName",
        "csName": "ObjectName",
        "label": "Tên chức năng / Màn hình",
        "type": "text",
        "required": false
      },
      {
        "name": "moduleCode",
        "csName": "ModuleCode",
        "label": "Mã phân hệ",
        "type": "text",
        "required": false
      },
      {
        "name": "canView",
        "csName": "CanView",
        "label": "Quyền xem",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "canCreate",
        "csName": "CanCreate",
        "label": "Quyền thêm mới",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "canUpdate",
        "csName": "CanUpdate",
        "label": "Quyền cập nhật",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "canExport",
        "csName": "CanExport",
        "label": "Quyền xuất Excel/PDF",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "sys-groups",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysGroup",
    "title": "Nhóm người dùng & Quyền (Sys_Group)",
    "path": "/sys-groups",
    "keyParam": "groupCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "groupCode",
        "label": "groupCode",
        "type": "text"
      },
      {
        "name": "groupName",
        "label": "groupName",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "csName": "GroupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "groupName",
        "csName": "GroupName",
        "label": "Tên nhóm",
        "type": "text",
        "required": false
      },
      {
        "name": "groupDesc",
        "csName": "GroupDesc",
        "label": "Mô tả nhóm",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "qtyUser",
        "csName": "QtyUser",
        "label": "Số thành viên",
        "type": "number",
        "required": false
      },
      {
        "name": "groupType",
        "csName": "GroupType",
        "label": "Loại nhóm phân quyền",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban chủ quản",
        "type": "text",
        "required": false
      },
      {
        "name": "scopeLevel",
        "csName": "ScopeLevel",
        "label": "Phạm vi dữ liệu",
        "type": "text",
        "required": false
      },
      {
        "name": "permissionCount",
        "csName": "PermissionCount",
        "label": "Số quyền chức năng",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "sys-object-in-modules",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Sys Object In Modules",
    "path": "/sys-object-in-modules",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "moduleCode",
        "label": "moduleCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "moduleCode",
        "csName": "ModuleCode",
        "label": "Mã phân hệ",
        "type": "text",
        "required": false
      },
      {
        "name": "objectCode",
        "csName": "ObjectCode",
        "label": "Mã chức năng",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "moduleName",
        "csName": "ModuleName",
        "label": "Tên phân hệ chức năng",
        "type": "text",
        "required": false
      },
      {
        "name": "objectName",
        "csName": "ObjectName",
        "label": "Tên đối tượng chức năng",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự menu",
        "type": "number",
        "required": false
      },
      {
        "name": "isMenuVisible",
        "csName": "IsMenuVisible",
        "label": "Hiển thị trên Menu",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái hoạt động",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sys-solution",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Sys Solution",
    "path": "/sys-solution",
    "keyParam": "solutionCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "solutionCode",
        "label": "solutionCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "Mã giải pháp",
        "type": "text",
        "required": true
      },
      {
        "name": "solutionName",
        "csName": "SolutionName",
        "label": "Tên giải pháp",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "versionTag",
        "csName": "VersionTag",
        "label": "Phiên bản phát hành",
        "type": "text",
        "required": false
      },
      {
        "name": "categoryGroup",
        "csName": "CategoryGroup",
        "label": "Nhóm giải pháp",
        "type": "text",
        "required": false
      },
      {
        "name": "baseUrl",
        "csName": "BaseUrl",
        "label": "Đường dẫn truy cập",
        "type": "text",
        "required": false
      },
      {
        "name": "supportEmail",
        "csName": "SupportEmail",
        "label": "Email hỗ trợ kỹ thuật",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Mô tả giải pháp",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sys-user-cks",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "RptSvUserCksAgent",
    "title": "Sys User Cks",
    "path": "/sys-user-cks",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": false
      },
      {
        "name": "caNumber",
        "csName": "CANumber",
        "label": "CANumber",
        "type": "text",
        "required": false
      },
      {
        "name": "caOrg",
        "csName": "CAOrg",
        "label": "CAOrg",
        "type": "text",
        "required": false
      },
      {
        "name": "caEffDTimeUTCStart",
        "csName": "CAEffDTimeUTCStart",
        "label": "CAEffDTimeUTCStart",
        "type": "text",
        "required": false
      },
      {
        "name": "caEffDTimeUTCEnd",
        "csName": "CAEffDTimeUTCEnd",
        "label": "CAEffDTimeUTCEnd",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sys-user-license",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysSolutionInosOs",
    "title": "Sys User License",
    "path": "/sys-user-license",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "text",
        "required": false
      },
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": false
      },
      {
        "name": "solutionCode",
        "csName": "SolutionCode",
        "label": "SolutionCode",
        "type": "text",
        "required": false
      },
      {
        "name": "licenseKey",
        "csName": "LicenseKey",
        "label": "LicenseKey",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "sys-users",
    "group": "9. Hệ thống, Phân quyền & Inos",
    "code": "SysUser",
    "title": "Người dùng hệ thống (Sys_User)",
    "path": "/sys-users",
    "keyParam": "userCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      },
      {
        "name": "userName",
        "label": "userName",
        "type": "text"
      },
      {
        "name": "departmentCode",
        "label": "departmentCode",
        "type": "text"
      },
      {
        "name": "flagActive",
        "label": "flagActive",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "UserCode",
        "type": "text",
        "required": false
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "UserName",
        "type": "text",
        "required": false
      },
      {
        "name": "eMail",
        "csName": "EMail",
        "label": "EMail",
        "type": "text",
        "required": false
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false
      },
      {
        "name": "organCode",
        "csName": "OrganCode",
        "label": "OrganCode",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": false
      },
      {
        "name": "position",
        "csName": "Position",
        "label": "Position",
        "type": "text",
        "required": false
      },
      {
        "name": "avatar",
        "csName": "Avatar",
        "label": "Avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "uuid",
        "csName": "UUID",
        "label": "UUID",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "CustomerCodeSys",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCode",
        "csName": "CustomerCode",
        "label": "CustomerCode",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "CustomerName",
        "type": "text",
        "required": false
      },
      {
        "name": "flagSysAdmin",
        "csName": "FlagSysAdmin",
        "label": "FlagSysAdmin",
        "type": "text",
        "required": false
      },
      {
        "name": "flagDLAdmin",
        "csName": "FlagDLAdmin",
        "label": "FlagDLAdmin",
        "type": "text",
        "required": false
      },
      {
        "name": "flagNNTAdmin",
        "csName": "FlagNNTAdmin",
        "label": "FlagNNTAdmin",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false
      },
      {
        "name": "flagCreditFund",
        "csName": "FlagCreditFund",
        "label": "FlagCreditFund",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "tags",
    "group": "12. Danh mục Chung (Mst*)",
    "code": "MstTag",
    "title": "Nhãn / Tag (Mst_Tag)",
    "path": "/tags",
    "keyParam": "tagCode",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "tagCode",
        "label": "tagCode",
        "type": "text"
      },
      {
        "name": "tagName",
        "label": "tagName",
        "type": "text"
      },
      {
        "name": "tagType",
        "label": "tagType",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "tagCode",
        "csName": "TagCode",
        "label": "TagCode",
        "type": "text",
        "required": false
      },
      {
        "name": "tagName",
        "csName": "TagName",
        "label": "TagName",
        "type": "text",
        "required": false
      },
      {
        "name": "tagType",
        "csName": "TagType",
        "label": "TagType",
        "type": "text",
        "required": false
      },
      {
        "name": "color",
        "csName": "Color",
        "label": "Color",
        "type": "text",
        "required": false
      },
      {
        "name": "desc",
        "csName": "Desc",
        "label": "Desc",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "number",
        "required": false
      },
      {
        "name": "nntCode",
        "csName": "NNTCode",
        "label": "NNTCode",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "user-owner-customer",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "User Owner Customer",
    "path": "/user-owner-customer",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "Mã người dùng",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "Mã KH hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "Tên nhân viên sở hữu",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Tên khách hàng",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban",
        "type": "text",
        "required": false
      },
      {
        "name": "ownerRole",
        "csName": "OwnerRole",
        "label": "Vai trò sở hữu",
        "type": "text",
        "required": false
      },
      {
        "name": "shareScope",
        "csName": "ShareScope",
        "label": "Phạm vi chia sẻ",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "user-owner-customer-v20",
    "group": "3. Khách hàng & Liên hệ",
    "code": "CustomerExt",
    "title": "User Owner Customer V20",
    "path": "/user-owner-customer-v20",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "customerCodeSys",
        "label": "customerCodeSys",
        "type": "text"
      },
      {
        "name": "userCode",
        "label": "userCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "userCode",
        "csName": "UserCode",
        "label": "Mã người dùng",
        "type": "text",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "Mã Đơn vị",
        "type": "text",
        "required": false
      },
      {
        "name": "customerCodeSys",
        "csName": "CustomerCodeSys",
        "label": "Mã KH hệ thống",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      },
      {
        "name": "logLUBy",
        "csName": "LogLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "required": false
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "Tên chuyên viên V20",
        "type": "text",
        "required": false
      },
      {
        "name": "customerName",
        "csName": "CustomerName",
        "label": "Tên khách hàng 360°",
        "type": "text",
        "required": false
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "Phòng ban",
        "type": "text",
        "required": false
      },
      {
        "name": "ownerRole",
        "csName": "OwnerRole",
        "label": "Vai trò phụ trách",
        "type": "text",
        "required": false
      },
      {
        "name": "effectiveFromUTC",
        "csName": "EffectiveFromUTC",
        "label": "Hiệu lực từ ngày",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "view-column-in-group",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "View Column In Group",
    "path": "/view-column-in-group",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "groupViewCode",
        "label": "groupViewCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupViewCode",
        "csName": "GroupViewCode",
        "label": "Mã nhóm hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "columnViewCode",
        "csName": "ColumnViewCode",
        "label": "Mã cột hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "columnViewName",
        "csName": "ColumnViewName",
        "label": "Tên cột hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "orderIdx",
        "csName": "OrderIdx",
        "label": "Thứ tự cột",
        "type": "number",
        "required": false
      },
      {
        "name": "widthPx",
        "csName": "WidthPx",
        "label": "Độ rộng mặc định (px)",
        "type": "number",
        "required": false
      },
      {
        "name": "isPinned",
        "csName": "IsPinned",
        "label": "Cố định cột trái",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "view-column-view",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "View Column View",
    "path": "/view-column-view",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "columnViewCode",
        "label": "columnViewCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "columnViewCode",
        "csName": "ColumnViewCode",
        "label": "Mã cột hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "columnViewName",
        "csName": "ColumnViewName",
        "label": "Tên cột hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "fieldKey",
        "csName": "FieldKey",
        "label": "Trường dữ liệu JSON",
        "type": "text",
        "required": false
      },
      {
        "name": "dataType",
        "csName": "DataType",
        "label": "Kiểu định dạng",
        "type": "text",
        "required": false
      },
      {
        "name": "align",
        "csName": "Align",
        "label": "Căn lề cột",
        "type": "text",
        "required": false
      },
      {
        "name": "isSortable",
        "csName": "IsSortable",
        "label": "Cho phép sắp xếp",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "view-group-view",
    "group": "8. Màn hình động & Cấu hình cột",
    "code": "MdScreenMetaExt",
    "title": "View Group View",
    "path": "/view-group-view",
    "keyParam": "groupViewCode",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "groupViewCode",
        "label": "groupViewCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "groupViewCode",
        "csName": "GroupViewCode",
        "label": "Mã nhóm hiển thị",
        "type": "text",
        "required": true
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "Mã Mạng",
        "type": "text",
        "required": false
      },
      {
        "name": "groupViewName",
        "csName": "GroupViewName",
        "label": "Tên nhóm hiển thị",
        "type": "text",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1/0)",
        "type": "text",
        "required": false
      },
      {
        "name": "screenCode",
        "csName": "ScreenCode",
        "label": "Mã màn hình áp dụng",
        "type": "text",
        "required": false
      },
      {
        "name": "layoutMode",
        "csName": "LayoutMode",
        "label": "Kiểu bố cục bảng",
        "type": "text",
        "required": false
      },
      {
        "name": "defaultPageSize",
        "csName": "DefaultPageSize",
        "label": "Số dòng mặc định",
        "type": "number",
        "required": false
      },
      {
        "name": "isDefaultView",
        "csName": "IsDefaultView",
        "label": "Giao diện mặc định",
        "type": "checkbox",
        "required": false
      },
      {
        "name": "logLUDTimeUTC",
        "csName": "LogLUDTimeUTC",
        "label": "Cập nhật gần nhất",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "wh-call-supplier",
    "group": "5. Tổng đài, Cuộc gọi & Âm thanh",
    "code": "WebhookOmniSendExt",
    "title": "Wh Call Supplier",
    "path": "/wh-call-supplier",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "supplierCode",
        "label": "supplierCode",
        "type": "text"
      },
      {
        "name": "callId",
        "label": "callId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "callId",
        "csName": "CallId",
        "label": "CallId",
        "type": "text",
        "required": false
      },
      {
        "name": "supplierCode",
        "csName": "SupplierCode",
        "label": "SupplierCode",
        "type": "text",
        "required": false
      },
      {
        "name": "eventType",
        "csName": "EventType",
        "label": "EventType",
        "type": "text",
        "required": false
      },
      {
        "name": "direction",
        "csName": "Direction",
        "label": "Direction",
        "type": "text",
        "required": false
      },
      {
        "name": "fromNumber",
        "csName": "FromNumber",
        "label": "FromNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "toNumber",
        "csName": "ToNumber",
        "label": "ToNumber",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "payloadJson",
        "csName": "PayloadJson",
        "label": "PayloadJson",
        "type": "text",
        "required": false
      },
      {
        "name": "syncDTimeUTC",
        "csName": "SyncDTimeUTC",
        "label": "SyncDTimeUTC",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "wh-mail-supplier",
    "group": "11. Webhook, Sequence & Tích hợp",
    "code": "WebhookOmniSendExt",
    "title": "Wh Mail Supplier",
    "path": "/wh-mail-supplier",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "ticketId",
        "label": "ticketId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "messageId",
        "csName": "MessageId",
        "label": "MessageId",
        "type": "text",
        "required": false
      },
      {
        "name": "supplierCode",
        "csName": "SupplierCode",
        "label": "SupplierCode",
        "type": "text",
        "required": false
      },
      {
        "name": "fromEmail",
        "csName": "FromEmail",
        "label": "FromEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "toEmail",
        "csName": "ToEmail",
        "label": "ToEmail",
        "type": "text",
        "required": false
      },
      {
        "name": "subject",
        "csName": "Subject",
        "label": "Subject",
        "type": "text",
        "required": false
      },
      {
        "name": "ticketID",
        "csName": "TicketID",
        "label": "TicketID",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "payloadJson",
        "csName": "PayloadJson",
        "label": "PayloadJson",
        "type": "text",
        "required": false
      },
      {
        "name": "syncDTimeUTC",
        "csName": "SyncDTimeUTC",
        "label": "SyncDTimeUTC",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "works",
    "group": "2. eTicket, SLA & Quy trình",
    "code": "SkyCs",
    "title": "Quản lý Công việc (Work)",
    "path": "/works",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "status",
        "label": "status",
        "type": "text"
      },
      {
        "name": "userId",
        "label": "userId",
        "type": "number"
      },
      {
        "name": "q",
        "label": "q",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false
      },
      {
        "name": "start",
        "csName": "Start",
        "label": "Start",
        "type": "text",
        "required": false
      },
      {
        "name": "end",
        "csName": "End",
        "label": "End",
        "type": "text",
        "required": false
      },
      {
        "name": "deadline",
        "csName": "Deadline",
        "label": "Deadline",
        "type": "text",
        "required": false
      },
      {
        "name": "typeId",
        "csName": "TypeId",
        "label": "TypeId",
        "type": "number",
        "required": false
      },
      {
        "name": "productId",
        "csName": "ProductId",
        "label": "ProductId",
        "type": "number",
        "required": false
      },
      {
        "name": "wuId",
        "csName": "WUId",
        "label": "WUId",
        "type": "number",
        "required": false
      },
      {
        "name": "teamId",
        "csName": "TeamId",
        "label": "TeamId",
        "type": "number",
        "required": false
      },
      {
        "name": "convId",
        "csName": "ConvId",
        "label": "ConvId",
        "type": "number",
        "required": false
      },
      {
        "name": "parentId",
        "csName": "ParentId",
        "label": "ParentId",
        "type": "number",
        "required": false
      },
      {
        "name": "stdTime",
        "csName": "StdTime",
        "label": "StdTime",
        "type": "number",
        "required": false
      },
      {
        "name": "duration",
        "csName": "Duration",
        "label": "Duration",
        "type": "number",
        "required": false
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false
      },
      {
        "name": "workPlace",
        "csName": "WorkPlace",
        "label": "WorkPlace",
        "type": "text",
        "required": false
      },
      {
        "name": "priority",
        "csName": "Priority",
        "label": "Priority",
        "type": "text",
        "required": false
      },
      {
        "name": "userId",
        "csName": "UserId",
        "label": "UserId",
        "type": "number",
        "required": false
      },
      {
        "name": "inchargeId",
        "csName": "InchargeId",
        "label": "InchargeId",
        "type": "number",
        "required": false
      }
    ]
  },
  {
    "id": "zalo-account",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "ZaloOaChannel",
    "title": "Zalo Account",
    "path": "/zalo-account",
    "keyParam": "userId",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "userId",
        "label": "userId",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "user_id",
        "csName": "User_id",
        "label": "User_id",
        "type": "text",
        "required": false
      },
      {
        "name": "user_id_by_app",
        "csName": "User_id_by_app",
        "label": "User_id_by_app",
        "type": "text",
        "required": false
      },
      {
        "name": "avatar",
        "csName": "Avatar",
        "label": "Avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "user_gender",
        "csName": "User_gender",
        "label": "User_gender",
        "type": "text",
        "required": false
      },
      {
        "name": "display_name",
        "csName": "Display_name",
        "label": "Display_name",
        "type": "text",
        "required": false
      },
      {
        "name": "birth_date",
        "csName": "Birth_date",
        "label": "Birth_date",
        "type": "date",
        "required": false
      },
      {
        "name": "isfollow",
        "csName": "Isfollow",
        "label": "Isfollow",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "zalo-chat-message",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "CcqAgentZaloWebhook",
    "title": "Tin nhắn Zalo Chat",
    "path": "/zalo-chat-message",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "src",
        "csName": "src",
        "label": "src",
        "type": "number",
        "required": false
      },
      {
        "name": "time",
        "csName": "time",
        "label": "time",
        "type": "number",
        "required": false
      },
      {
        "name": "type",
        "csName": "type",
        "label": "type",
        "type": "text",
        "required": false
      },
      {
        "name": "message",
        "csName": "message",
        "label": "message",
        "type": "text",
        "required": false
      },
      {
        "name": "message_id",
        "csName": "message_id",
        "label": "message_id",
        "type": "text",
        "required": false
      },
      {
        "name": "from_id",
        "csName": "from_id",
        "label": "from_id",
        "type": "text",
        "required": false
      },
      {
        "name": "to_id",
        "csName": "to_id",
        "label": "to_id",
        "type": "text",
        "required": false
      },
      {
        "name": "from_display_name",
        "csName": "from_display_name",
        "label": "from_display_name",
        "type": "text",
        "required": false
      },
      {
        "name": "from_avatar",
        "csName": "from_avatar",
        "label": "from_avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "to_display_name",
        "csName": "to_display_name",
        "label": "to_display_name",
        "type": "text",
        "required": false
      },
      {
        "name": "to_avatar",
        "csName": "to_avatar",
        "label": "to_avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "thumb",
        "csName": "thumb",
        "label": "thumb",
        "type": "text",
        "required": false
      },
      {
        "name": "url",
        "csName": "url",
        "label": "url",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "zalo-oa",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "ZaloOaChannel",
    "title": "Cấu hình Zalo OA (ZaloOA)",
    "path": "/zalo-oa",
    "keyParam": "zaloId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "zaloId",
        "label": "zaloId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "srcZaloOaId",
        "csName": "SrcZaloOaId",
        "label": "SrcZaloOaId",
        "type": "number",
        "required": false
      },
      {
        "name": "srcOrgID",
        "csName": "SrcOrgID",
        "label": "SrcOrgID",
        "type": "number",
        "required": false
      },
      {
        "name": "zaloId",
        "csName": "ZaloId",
        "label": "ZaloId",
        "type": "text",
        "required": false
      },
      {
        "name": "accessToken",
        "csName": "AccessToken",
        "label": "AccessToken",
        "type": "text",
        "required": false
      },
      {
        "name": "name",
        "csName": "Name",
        "label": "Name",
        "type": "text",
        "required": false
      },
      {
        "name": "image",
        "csName": "Image",
        "label": "Image",
        "type": "text",
        "required": false
      },
      {
        "name": "detail",
        "csName": "Detail",
        "label": "Detail",
        "type": "text",
        "required": false
      },
      {
        "name": "isActive",
        "csName": "IsActive",
        "label": "IsActive",
        "type": "checkbox",
        "required": false
      }
    ]
  },
  {
    "id": "zalo-template-dtl",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "ZaloOaChannel",
    "title": "Mẫu tin ZNS (ZaloTemplateDtl)",
    "path": "/zalo-template-dtl",
    "keyParam": "templateId",
    "canCreate": true,
    "canEdit": true,
    "editNoKey": false,
    "canDelete": true,
    "actions": [],
    "filters": [
      {
        "name": "templateId",
        "label": "templateId",
        "type": "text"
      },
      {
        "name": "status",
        "label": "status",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "templateId",
        "csName": "TemplateId",
        "label": "TemplateId",
        "type": "text",
        "required": true
      },
      {
        "name": "templateName",
        "csName": "TemplateName",
        "label": "TemplateName",
        "type": "text",
        "required": false
      },
      {
        "name": "status",
        "csName": "Status",
        "label": "Status",
        "type": "text",
        "required": false
      },
      {
        "name": "listParamsJson",
        "csName": "ListParamsJson",
        "label": "ListParamsJson",
        "type": "text",
        "required": false
      },
      {
        "name": "timeout",
        "csName": "Timeout",
        "label": "Timeout",
        "type": "number",
        "required": false
      },
      {
        "name": "previewUrl",
        "csName": "PreviewUrl",
        "label": "PreviewUrl",
        "type": "text",
        "required": false
      },
      {
        "name": "templateQuality",
        "csName": "TemplateQuality",
        "label": "TemplateQuality",
        "type": "text",
        "required": false
      },
      {
        "name": "templateTag",
        "csName": "TemplateTag",
        "label": "TemplateTag",
        "type": "text",
        "required": false
      },
      {
        "name": "price",
        "csName": "Price",
        "label": "Price",
        "type": "number",
        "required": false
      },
      {
        "name": "applyTemplateQuota",
        "csName": "ApplyTemplateQuota",
        "label": "ApplyTemplateQuota",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "zalo-user",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "CcqAgentZaloWebhook",
    "title": "Người dùng Zalo (Zalo_User)",
    "path": "/zalo-user",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "keyword",
        "label": "keyword",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "user_id",
        "csName": "user_id",
        "label": "user_id",
        "type": "number",
        "required": false
      },
      {
        "name": "user_gender",
        "csName": "user_gender",
        "label": "user_gender",
        "type": "number",
        "required": false
      },
      {
        "name": "user_id_by_app",
        "csName": "user_id_by_app",
        "label": "user_id_by_app",
        "type": "number",
        "required": false
      },
      {
        "name": "avatar",
        "csName": "avatar",
        "label": "avatar",
        "type": "text",
        "required": false
      },
      {
        "name": "display_name",
        "csName": "display_name",
        "label": "display_name",
        "type": "text",
        "required": false
      }
    ]
  },
  {
    "id": "zalo-wh-event",
    "group": "4. Chiến dịch, Khảo sát & OmniChannel",
    "code": "CcqAgentZaloWebhook",
    "title": "Sự kiện Webhook Zalo",
    "path": "/zalo-wh-event",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "editNoKey": false,
    "canDelete": false,
    "actions": [],
    "filters": [
      {
        "name": "eventName",
        "label": "eventName",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "app_id",
        "csName": "app_id",
        "label": "app_id",
        "type": "text",
        "required": false
      },
      {
        "name": "oa_id",
        "csName": "oa_id",
        "label": "oa_id",
        "type": "text",
        "required": false
      },
      {
        "name": "event_name",
        "csName": "event_name",
        "label": "event_name",
        "type": "text",
        "required": false
      },
      {
        "name": "user_id_by_app",
        "csName": "user_id_by_app",
        "label": "user_id_by_app",
        "type": "text",
        "required": false
      },
      {
        "name": "timestamp",
        "csName": "timestamp",
        "label": "timestamp",
        "type": "text",
        "required": false
      },
      {
        "name": "source",
        "csName": "source",
        "label": "source",
        "type": "text",
        "required": false
      },
      {
        "name": "sender_id",
        "csName": "sender_id",
        "label": "sender_id",
        "type": "text",
        "required": false
      },
      {
        "name": "recipient_id",
        "csName": "recipient_id",
        "label": "recipient_id",
        "type": "text",
        "required": false
      },
      {
        "name": "msg_id",
        "csName": "msg_id",
        "label": "msg_id",
        "type": "text",
        "required": false
      },
      {
        "name": "message_text",
        "csName": "message_text",
        "label": "message_text",
        "type": "text",
        "required": false
      },
      {
        "name": "rawPayloadJson",
        "csName": "RawPayloadJson",
        "label": "RawPayloadJson",
        "type": "text",
        "required": false
      }
    ]
  }
];
