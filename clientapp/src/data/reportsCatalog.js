// Enriched 34 SkyCS Reports Catalog with Vietnamese columns & chart bindings
export const REPORTS_CATALOG = [
  {
    "id": "rpt-call-analysis-honorific",
    "code": "RPT_CALL_ANALYSIS_HONORIFIC",
    "category": "Tổng đài & Ghi âm",
    "title": "Phân tích Kịch bản & Xưng hô Cuộc gọi",
    "description": "Đánh giá tần suất dùng từ ngữ chuẩn mực, xưng hô và lỗi kịch bản qua Audio Analysis.",
    "path": "/rpt-call-analysis-honorific",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "callId",
        "label": "Mã cuộc gọi",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "rptCallAnalysisCodeSys",
        "header": "Mã phân tích",
        "type": "mono",
        "width": 18
      },
      {
        "key": "callId",
        "header": "Mã cuộc gọi",
        "type": "mono",
        "width": 16
      },
      {
        "key": "userCode",
        "header": "Chuyên viên",
        "type": "text",
        "width": 18
      },
      {
        "key": "extId",
        "header": "Máy nhánh",
        "type": "mono",
        "width": 10
      },
      {
        "key": "wordDesc",
        "header": "Cụm từ / Tiêu chí chuẩn",
        "type": "text",
        "width": 30
      },
      {
        "key": "qtyMathCount",
        "header": "Số lần đạt",
        "type": "number",
        "width": 12
      },
      {
        "key": "qtyStd",
        "header": "Chỉ tiêu chuẩn",
        "type": "number",
        "width": 13
      },
      {
        "key": "flagIsFail",
        "header": "Vi phạm",
        "type": "badge",
        "width": 11
      },
      {
        "key": "logLUDTimeUTC",
        "header": "Thời gian cập nhật",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "wordDesc",
      "valueKey": "qtyMathCount",
      "barTitle": "Tần suất đạt chuẩn theo tiêu chí xưng hô",
      "donutGroupKey": "userCode",
      "donutValueKey": "qtyMathCount",
      "donutTitle": "Phân bổ lượt đạt chuẩn theo Chuyên viên"
    }
  },
  {
    "id": "rpt-call-analysis-time",
    "code": "RPT_CALL_ANALYSIS_TIME",
    "category": "Tổng đài & Ghi âm",
    "title": "Phân tích Thời lượng Cuộc gọi theo Chuyên viên",
    "description": "Theo dõi ngưỡng thời lượng đàm thoại tối thiểu/tối đa và tỷ lệ cuộc gọi không đạt chuẩn.",
    "path": "/rpt-call-analysis-time",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "userCode",
        "label": "Mã chuyên viên",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "rptCallAnalysisCodeSys",
        "header": "Mã phân tích",
        "type": "mono",
        "width": 16
      },
      {
        "key": "userCode",
        "header": "Mã chuyên viên",
        "type": "mono",
        "width": 18
      },
      {
        "key": "userName",
        "header": "Họ tên Chuyên viên",
        "type": "text",
        "width": 22
      },
      {
        "key": "extId",
        "header": "Máy nhánh",
        "type": "mono",
        "width": 10
      },
      {
        "key": "timeMinValue",
        "header": "Ngưỡng min (s)",
        "type": "number",
        "width": 13
      },
      {
        "key": "timeMaxValue",
        "header": "Ngưỡng max (s)",
        "type": "number",
        "width": 13
      },
      {
        "key": "totalCall",
        "header": "Tổng cuộc gọi",
        "type": "number",
        "width": 14
      },
      {
        "key": "totalFail",
        "header": "Không đạt",
        "type": "number",
        "width": 12
      },
      {
        "key": "failPercent",
        "header": "Tỷ lệ lỗi (%)",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "userName",
      "valueKey": "totalCall",
      "barTitle": "Tổng số cuộc gọi phân tích theo Chuyên viên",
      "donutGroupKey": "userName",
      "donutValueKey": "totalFail",
      "donutTitle": "Phân bổ cuộc gọi vượt ngưỡng thời lượng"
    }
  },
  {
    "id": "rpt-call-history",
    "code": "RPT_CALL_HISTORY",
    "category": "Tổng đài & Ghi âm",
    "title": "Lịch sử Cuộc gọi Tổng đài Chi tiết",
    "description": "Nhật ký cuộc gọi đến/đi, thời gian chờ, đàm thoại, giữ máy và chuyên viên tiếp nhận.",
    "path": "/rpt-call-history",
    "hasPost": true,
    "canDelete": true,
    "filters": [
      {
        "name": "callType",
        "label": "Loại cuộc gọi",
        "type": "text"
      },
      {
        "name": "status",
        "label": "Trạng thái",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "Từ khóa / SĐT",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "srcId",
        "header": "Mã cuộc gọi",
        "type": "mono",
        "width": 16
      },
      {
        "key": "callType",
        "header": "Hướng gọi",
        "type": "badge",
        "width": 12
      },
      {
        "key": "status",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "remoteNumber",
        "header": "SĐT Khách hàng",
        "type": "mono",
        "width": 15
      },
      {
        "key": "customerName",
        "header": "Khách hàng",
        "type": "text",
        "width": 24
      },
      {
        "key": "acf_Name",
        "header": "Chuyên viên",
        "type": "text",
        "width": 20
      },
      {
        "key": "waitTime",
        "header": "Chờ (s)",
        "type": "number",
        "width": 10
      },
      {
        "key": "talkTime",
        "header": "Đàm thoại (s)",
        "type": "number",
        "width": 13
      },
      {
        "key": "totalTime",
        "header": "Tổng (s)",
        "type": "number",
        "width": 11
      },
      {
        "key": "startDTime",
        "header": "Bắt đầu",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "customerName",
      "valueKey": "talkTime",
      "barTitle": "Thời lượng đàm thoại theo Khách hàng (giây)",
      "donutGroupKey": "callType",
      "donutValueKey": "_count",
      "donutTitle": "Tỷ trọng cuộc gọi Inbound / Outbound"
    }
  },
  {
    "id": "rpt-call-history-agent",
    "code": "RPT_CALL_HISTORY_AGENT",
    "category": "Tổng đài & Ghi âm",
    "title": "Chi tiết Đổ chuông & Xử lý theo Agent",
    "description": "Phân rã thời gian đổ chuông, đàm thoại và giữ máy tại từng máy nhánh của Agent.",
    "path": "/rpt-call-history-agent",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "callId",
        "label": "Mã cuộc gọi",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "callId",
        "header": "Mã cuộc gọi",
        "type": "mono",
        "width": 16
      },
      {
        "key": "extId",
        "header": "Máy nhánh",
        "type": "mono",
        "width": 11
      },
      {
        "key": "agentId",
        "header": "Mã Agent",
        "type": "mono",
        "width": 13
      },
      {
        "key": "name",
        "header": "Chuyên viên",
        "type": "text",
        "width": 22
      },
      {
        "key": "ringTime",
        "header": "Đổ chuông (s)",
        "type": "number",
        "width": 13
      },
      {
        "key": "talkTime",
        "header": "Đàm thoại (s)",
        "type": "number",
        "width": 13
      },
      {
        "key": "holdTime",
        "header": "Giữ máy (s)",
        "type": "number",
        "width": 12
      },
      {
        "key": "talkDTime",
        "header": "Thời điểm nghe máy",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "name",
      "valueKey": "talkTime",
      "barTitle": "Thời lượng đàm thoại theo Chuyên viên (giây)",
      "donutGroupKey": "name",
      "donutValueKey": "ringTime",
      "donutTitle": "Phân bổ thời gian đổ chuông theo Agent"
    }
  },
  {
    "id": "rpt-call-summary",
    "code": "RPT_CALL_SUMMARY",
    "category": "Tổng đài & Ghi âm",
    "title": "Tổng hợp Lưu lượng Tổng đài theo Kỳ",
    "description": "Thống kê tổng cuộc gọi vào/ra, thành công, gọi nhỡ và thời lượng trung bình theo tháng.",
    "path": "/rpt-call-summary",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodLabel",
        "label": "Kỳ (YYYY-MM)",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "periodLabel",
        "header": "Kỳ báo cáo",
        "type": "mono",
        "width": 13
      },
      {
        "key": "total",
        "header": "Tổng cuộc gọi",
        "type": "number",
        "width": 13
      },
      {
        "key": "incoming",
        "header": "Gọi vào",
        "type": "number",
        "width": 11
      },
      {
        "key": "incoming_Succeed",
        "header": "Vào thành công",
        "type": "number",
        "width": 14
      },
      {
        "key": "incoming_Missed",
        "header": "Vào nhỡ",
        "type": "number",
        "width": 11
      },
      {
        "key": "outgoing",
        "header": "Gọi ra",
        "type": "number",
        "width": 11
      },
      {
        "key": "outgoing_Succeed",
        "header": "Ra thành công",
        "type": "number",
        "width": 14
      },
      {
        "key": "talkTime_Average",
        "header": "Đàm thoại TB (s)",
        "type": "number",
        "width": 15
      },
      {
        "key": "waitTime_Average",
        "header": "Chờ TB (s)",
        "type": "number",
        "width": 12
      }
    ],
    "chart": {
      "labelKey": "periodLabel",
      "valueKey": "total",
      "barTitle": "Tổng lưu lượng cuộc gọi theo Kỳ",
      "donutGroupKey": "periodLabel",
      "donutValueKey": "incoming_Succeed",
      "donutTitle": "Cuộc gọi vào thành công theo Kỳ"
    }
  },
  {
    "id": "rpt-call-without-record",
    "code": "RPT_CALL_WITHOUT_RECORD",
    "category": "Tổng đài & Ghi âm",
    "title": "Kiểm soát Cuộc gọi Thiếu File Ghi âm",
    "description": "Theo dõi các cuộc gọi có đàm thoại nhưng chưa đồng bộ được tệp ghi âm để xử lý QA.",
    "path": "/rpt-call-without-record",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "agentCode",
        "label": "Chuyên viên",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "callId",
        "header": "Mã cuộc gọi",
        "type": "mono",
        "width": 18
      },
      {
        "key": "agentCode",
        "header": "Chuyên viên",
        "type": "mono",
        "width": 18
      },
      {
        "key": "remoteNumber",
        "header": "SĐT Khách hàng",
        "type": "mono",
        "width": 15
      },
      {
        "key": "callType",
        "header": "Hướng gọi",
        "type": "badge",
        "width": 12
      },
      {
        "key": "talkTime",
        "header": "Đàm thoại (s)",
        "type": "number",
        "width": 13
      },
      {
        "key": "startDTime",
        "header": "Thời điểm gọi",
        "type": "text",
        "width": 18
      },
      {
        "key": "remark",
        "header": "Nguyên nhân thiếu file",
        "type": "text",
        "width": 32
      }
    ],
    "chart": {
      "labelKey": "agentCode",
      "valueKey": "talkTime",
      "barTitle": "Thời lượng cuộc gọi thiếu ghi âm theo Agent (giây)",
      "donutGroupKey": "callType",
      "donutValueKey": "_count",
      "donutTitle": "Phân bổ theo hướng cuộc gọi"
    }
  },
  {
    "id": "rpt-missed-call",
    "code": "RPT_MISSED_CALL",
    "category": "Tổng đài & Ghi âm",
    "title": "Báo cáo Cuộc gọi Nhỡ & Thời gian Chờ",
    "description": "Danh sách cuộc gọi nhỡ cần gọi lại ngay kèm thời gian chờ của khách trước khi cúp máy.",
    "path": "/rpt-missed-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "agentCode",
        "label": "Chuyên viên",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "Từ khóa / SĐT",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs",
    "columns": [
      {
        "key": "callId",
        "header": "Mã cuộc gọi",
        "type": "mono",
        "width": 16
      },
      {
        "key": "remoteNumber",
        "header": "SĐT Khách hàng",
        "type": "mono",
        "width": 15
      },
      {
        "key": "agentName",
        "header": "Chuyên viên tiếp nhận",
        "type": "text",
        "width": 22
      },
      {
        "key": "agentCode",
        "header": "Mã Agent",
        "type": "mono",
        "width": 18
      },
      {
        "key": "callType",
        "header": "Hướng gọi",
        "type": "badge",
        "width": 12
      },
      {
        "key": "waitTime",
        "header": "Thời gian chờ (s)",
        "type": "number",
        "width": 15
      },
      {
        "key": "endReason",
        "header": "Lý do kết thúc",
        "type": "badge",
        "width": 14
      },
      {
        "key": "startDTime",
        "header": "Thời điểm gọi",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "agentName",
      "valueKey": "waitTime",
      "barTitle": "Thời gian khách chờ cuộc gọi nhỡ (giây)",
      "donutGroupKey": "endReason",
      "donutValueKey": "_count",
      "donutTitle": "Phân loại nguyên nhân nhỡ cuộc gọi"
    }
  },
  {
    "id": "rpt-campaign-agent",
    "code": "RPT_CAMPAIGN_AGENT",
    "category": "Chiến dịch & Khảo sát",
    "title": "Hiệu suất Chuyên viên theo Chiến dịch",
    "description": "So sánh số lượng khách hàng được phân bổ và số khách hoàn tất tương tác trên từng chiến dịch.",
    "path": "/rpt-campaign-agent",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "Mã chiến dịch",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "campaignCode",
        "header": "Mã chiến dịch",
        "type": "mono",
        "width": 15
      },
      {
        "key": "campaignName",
        "header": "Tên chiến dịch",
        "type": "text",
        "width": 28
      },
      {
        "key": "campaignStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 12
      },
      {
        "key": "userName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 22
      },
      {
        "key": "extension",
        "header": "Máy nhánh",
        "type": "mono",
        "width": 11
      },
      {
        "key": "qtyCustomer",
        "header": "KH được giao",
        "type": "number",
        "width": 13
      },
      {
        "key": "qtyCustomerSuccess",
        "header": "KH hoàn tất",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "userName",
      "valueKey": "qtyCustomerSuccess",
      "barTitle": "Số khách hàng hoàn tất theo Chuyên viên",
      "donutGroupKey": "campaignName",
      "donutValueKey": "qtyCustomer",
      "donutTitle": "Phân bổ khách hàng theo Chiến dịch"
    }
  },
  {
    "id": "rpt-campaign-result-call",
    "code": "RPT_CAMPAIGN_RESULT_CALL",
    "category": "Chiến dịch & Khảo sát",
    "title": "Kết quả Liên hệ Khách hàng Chiến dịch Call",
    "description": "Theo dõi chi tiết trạng thái khách hàng: Mới, Chờ gọi, Đã xong, Không nghe máy, Thất bại.",
    "path": "/rpt-campaign-result-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "Mã chiến dịch",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "campaignCode",
        "header": "Mã chiến dịch",
        "type": "mono",
        "width": 15
      },
      {
        "key": "campaignName",
        "header": "Tên chiến dịch",
        "type": "text",
        "width": 28
      },
      {
        "key": "campaignStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 12
      },
      {
        "key": "qtySumCtm",
        "header": "Tổng KH",
        "type": "number",
        "width": 11
      },
      {
        "key": "qtyCtmNew",
        "header": "KH mới",
        "type": "number",
        "width": 10
      },
      {
        "key": "qtyPending",
        "header": "Đang chờ",
        "type": "number",
        "width": 10
      },
      {
        "key": "qtyDone",
        "header": "Hoàn tất",
        "type": "number",
        "width": 11
      },
      {
        "key": "qtyNoAnswer",
        "header": "Không nghe máy",
        "type": "number",
        "width": 14
      },
      {
        "key": "qtyFailed",
        "header": "Thất bại",
        "type": "number",
        "width": 11
      }
    ],
    "chart": {
      "labelKey": "campaignName",
      "valueKey": "qtyDone",
      "barTitle": "Số khách hàng hoàn tất theo Chiến dịch",
      "donutGroupKey": "campaignName",
      "donutValueKey": "qtySumCtm",
      "donutTitle": "Quy mô khách hàng từng Chiến dịch"
    }
  },
  {
    "id": "rpt-campaign-statistic-call",
    "code": "RPT_CAMPAIGN_STATISTIC_CALL",
    "category": "Chiến dịch & Khảo sát",
    "title": "Thống kê Sản lượng & Thời lượng Gọi Chiến dịch",
    "description": "Tổng số cuộc gọi phát sinh, cuộc gọi thành công, tổng giây đàm thoại và thời lượng trung bình.",
    "path": "/rpt-campaign-statistic-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "Mã chiến dịch",
        "type": "text"
      }
    ],
    "controller": "ApiCallCampaignReportController.cs",
    "columns": [
      {
        "key": "campaignCode",
        "header": "Mã chiến dịch",
        "type": "mono",
        "width": 15
      },
      {
        "key": "campaignName",
        "header": "Tên chiến dịch",
        "type": "text",
        "width": 28
      },
      {
        "key": "campaignStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 12
      },
      {
        "key": "qtySumCtm",
        "header": "Tổng KH",
        "type": "number",
        "width": 10
      },
      {
        "key": "qtySumCall",
        "header": "Tổng lượt gọi",
        "type": "number",
        "width": 13
      },
      {
        "key": "qtyCallDone",
        "header": "Kết nối thành công",
        "type": "number",
        "width": 15
      },
      {
        "key": "qtyCallFailed",
        "header": "Không thành công",
        "type": "number",
        "width": 14
      },
      {
        "key": "qtySumCallTime",
        "header": "Tổng đàm thoại (s)",
        "type": "number",
        "width": 15
      },
      {
        "key": "callTimeAverage",
        "header": "TB cuộc gọi (s)",
        "type": "number",
        "width": 14
      }
    ],
    "chart": {
      "labelKey": "campaignName",
      "valueKey": "qtySumCall",
      "barTitle": "Tổng số cuộc gọi phát sinh theo Chiến dịch",
      "donutGroupKey": "campaignName",
      "donutValueKey": "qtyCallDone",
      "donutTitle": "Cuộc gọi thành công theo Chiến dịch"
    }
  },
  {
    "id": "rpt-cpn-feedback",
    "code": "RPT_CPN_FEEDBACK",
    "category": "Chiến dịch & Khảo sát",
    "title": "Tổng hợp Phản hồi Khách hàng Chiến dịch",
    "description": "Tỷ lệ tiếp nhận phản hồi khách hàng theo từng chiến dịch chăm sóc và khảo sát.",
    "path": "/rpt-cpn-feedback",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "Mã chiến dịch",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "campaignCode",
        "header": "Mã chiến dịch",
        "type": "mono",
        "width": 15
      },
      {
        "key": "campaignName",
        "header": "Tên chiến dịch",
        "type": "text",
        "width": 30
      },
      {
        "key": "campaignStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "qtySumCtm",
        "header": "Tổng khách hàng",
        "type": "number",
        "width": 14
      },
      {
        "key": "qtyCtmNew",
        "header": "Chưa phản hồi",
        "type": "number",
        "width": 14
      },
      {
        "key": "qtyDone",
        "header": "Đã thu phản hồi",
        "type": "number",
        "width": 15
      },
      {
        "key": "createDTimeUTC",
        "header": "Ngày tạo",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "campaignName",
      "valueKey": "qtyDone",
      "barTitle": "Số lượng phản hồi đã thu theo Chiến dịch",
      "donutGroupKey": "campaignName",
      "donutValueKey": "qtySumCtm",
      "donutTitle": "Phân bổ khách hàng chiến dịch"
    }
  },
  {
    "id": "rpt-cpn-summary-result",
    "code": "RPT_CPN_SUMMARY_RESULT",
    "category": "Chiến dịch & Khảo sát",
    "title": "Phân tích Nhóm Kết quả Phản hồi Chiến dịch",
    "description": "Phân loại mức độ hài lòng / phản hồi của khách hàng sau chiến dịch CSKH.",
    "path": "/rpt-cpn-summary-result",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "Mã chiến dịch",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "campaignCode",
        "header": "Mã chiến dịch",
        "type": "mono",
        "width": 15
      },
      {
        "key": "campaignTypeCode",
        "header": "Loại chiến dịch",
        "type": "badge",
        "width": 14
      },
      {
        "key": "cusFBCode",
        "header": "Mã phản hồi",
        "type": "mono",
        "width": 15
      },
      {
        "key": "cusFBName",
        "header": "Nhóm phản hồi KH",
        "type": "text",
        "width": 24
      },
      {
        "key": "qtyFeedback",
        "header": "Số lượt",
        "type": "number",
        "width": 12
      },
      {
        "key": "valCusFeedback",
        "header": "Tỷ trọng (%)",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "cusFBName",
      "valueKey": "qtyFeedback",
      "barTitle": "Số lượt theo Nhóm phản hồi Khách hàng",
      "donutGroupKey": "cusFBName",
      "donutValueKey": "qtyFeedback",
      "donutTitle": "Tỷ trọng mức độ phản hồi"
    }
  },
  {
    "id": "rpt-cpn-summary-status",
    "code": "RPT_CPN_SUMMARY_STATUS",
    "category": "Chiến dịch & Khảo sát",
    "title": "Thống kê Trạng thái Khách hàng trong Chiến dịch",
    "description": "Cơ cấu trạng thái DONE / PENDING / NO_ANSWER của danh sách khách hàng mục tiêu.",
    "path": "/rpt-cpn-summary-status",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "campaignCode",
        "label": "Mã chiến dịch",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs",
    "columns": [
      {
        "key": "campaignCode",
        "header": "Mã chiến dịch",
        "type": "mono",
        "width": 16
      },
      {
        "key": "srcOrgID",
        "header": "Đơn vị",
        "type": "mono",
        "width": 14
      },
      {
        "key": "campaignCustomerStatus",
        "header": "Trạng thái KH",
        "type": "badge",
        "width": 18
      },
      {
        "key": "qtyCCStatus",
        "header": "Số lượng KH",
        "type": "number",
        "width": 14
      },
      {
        "key": "valRateCCStatus",
        "header": "Tỷ lệ (%)",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "campaignCustomerStatus",
      "valueKey": "qtyCCStatus",
      "barTitle": "Số lượng khách hàng theo Trạng thái",
      "donutGroupKey": "campaignCustomerStatus",
      "donutValueKey": "qtyCCStatus",
      "donutTitle": "Tỷ lệ trạng thái xử lý chiến dịch"
    }
  },
  {
    "id": "rpt-cpn-survey-result",
    "code": "RPT_CPN_SURVEY_RESULT",
    "category": "Chiến dịch & Khảo sát",
    "title": "Kết quả Phiếu Khảo sát CSAT / NPS",
    "description": "Điểm CSAT (1–5★) và NPS (0–10) gắn với từng phiếu hỗ trợ và chuyên viên xử lý.",
    "path": "/rpt-cpn-survey-result",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "cpnSvTicketCode",
        "label": "Mã phiếu khảo sát",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "cpnSvTicketCode",
        "header": "Mã khảo sát",
        "type": "mono",
        "width": 15
      },
      {
        "key": "ticketID",
        "header": "Mã eTicket",
        "type": "mono",
        "width": 15
      },
      {
        "key": "customerName",
        "header": "Khách hàng",
        "type": "text",
        "width": 24
      },
      {
        "key": "agentName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 20
      },
      {
        "key": "csatScore",
        "header": "Điểm CSAT",
        "type": "number",
        "width": 11
      },
      {
        "key": "npsScore",
        "header": "Điểm NPS",
        "type": "number",
        "width": 11
      },
      {
        "key": "surveyStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "respondDTime",
        "header": "Thời điểm phản hồi",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "agentName",
      "valueKey": "npsScore",
      "barTitle": "Điểm NPS theo Chuyên viên",
      "donutGroupKey": "agentName",
      "donutValueKey": "csatScore",
      "donutTitle": "Tổng điểm CSAT theo Chuyên viên"
    }
  },
  {
    "id": "rpt-et-detail",
    "code": "RPT_ET_DETAIL",
    "category": "eTicket & SLA",
    "title": "Báo cáo Chi tiết Phiếu Hỗ trợ eTicket",
    "description": "Theo dõi chi tiết thời gian phản hồi đầu, thời gian xử lý thực tế và cảnh báo SLA từng phiếu.",
    "path": "/rpt-et-detail",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketStatus",
        "label": "Trạng thái",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "Từ khóa",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "ticketID",
        "header": "Mã eTicket",
        "type": "mono",
        "width": 15
      },
      {
        "key": "ticketName",
        "header": "Tiêu đề yêu cầu",
        "type": "text",
        "width": 28
      },
      {
        "key": "customerName",
        "header": "Khách hàng",
        "type": "text",
        "width": 22
      },
      {
        "key": "agentName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 19
      },
      {
        "key": "ticketStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "firstResTime",
        "header": "PH đầu (p)",
        "type": "number",
        "width": 11
      },
      {
        "key": "processTime",
        "header": "Thực tế (p)",
        "type": "number",
        "width": 11
      },
      {
        "key": "resolutionTime",
        "header": "Cam kết (p)",
        "type": "number",
        "width": 12
      },
      {
        "key": "ticketWarning",
        "header": "Cảnh báo SLA",
        "type": "badge",
        "width": 14
      }
    ],
    "chart": {
      "labelKey": "ticketID",
      "valueKey": "processTime",
      "barTitle": "Thời gian xử lý thực tế từng eTicket (phút)",
      "donutGroupKey": "ticketStatus",
      "donutValueKey": "_count",
      "donutTitle": "Phân bổ trạng thái eTicket"
    }
  },
  {
    "id": "rpt-et-kpi-agent",
    "code": "RPT_ET_KPI_AGENT",
    "category": "eTicket & SLA",
    "title": "KPI Tiếp nhận & Xử lý eTicket theo Chuyên viên",
    "description": "Đo lường khối lượng tiếp nhận, tỷ lệ xử lý thành công và hiệu suất từng Agent.",
    "path": "/rpt-et-kpi-agent",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "idx",
        "header": "STT",
        "type": "number",
        "width": 8
      },
      {
        "key": "agentName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 24
      },
      {
        "key": "totalRecptTicket",
        "header": "Phiếu tiếp nhận",
        "type": "number",
        "width": 14
      },
      {
        "key": "totalProcessedTicket",
        "header": "Phiếu đã xử lý",
        "type": "number",
        "width": 14
      },
      {
        "key": "totalSuccess",
        "header": "Tỷ lệ thành công (%)",
        "type": "number",
        "width": 16
      },
      {
        "key": "percentRecptTicket",
        "header": "% Tiếp nhận",
        "type": "number",
        "width": 13
      },
      {
        "key": "percentProcessedTicket",
        "header": "% Đã xử lý",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "agentName",
      "valueKey": "totalProcessedTicket",
      "barTitle": "Số phiếu đã xử lý theo Chuyên viên",
      "donutGroupKey": "agentName",
      "donutValueKey": "totalRecptTicket",
      "donutTitle": "Cơ cấu tiếp nhận eTicket theo Chuyên viên"
    }
  },
  {
    "id": "rpt-et-kpi-sla",
    "code": "RPT_ET_KPI_SLA",
    "category": "eTicket & SLA",
    "title": "Chi tiết Phiếu Vi phạm Cam kết KPI / SLA",
    "description": "Truy vết các phiếu vi phạm tiêu chí FirstResTime hoặc ResolutionTime kèm đơn vị/cá nhân liên đới.",
    "path": "/rpt-et-kpi-sla",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketId",
        "label": "Mã eTicket",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "idx",
        "header": "STT",
        "type": "number",
        "width": 8
      },
      {
        "key": "ticketID",
        "header": "Mã eTicket",
        "type": "mono",
        "width": 15
      },
      {
        "key": "ticketName",
        "header": "Tiêu đề phiếu",
        "type": "text",
        "width": 28
      },
      {
        "key": "agentTicketTypeName",
        "header": "Loại phiếu",
        "type": "text",
        "width": 16
      },
      {
        "key": "ticketStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "orgName",
        "header": "Phòng ban / Đơn vị",
        "type": "text",
        "width": 18
      },
      {
        "key": "violateAgentName",
        "header": "Chuyên viên vi phạm",
        "type": "text",
        "width": 20
      },
      {
        "key": "violateCriteria",
        "header": "Tiêu chí vi phạm",
        "type": "badge",
        "width": 16
      }
    ],
    "chart": {
      "labelKey": "violateAgentName",
      "valueKey": "_count",
      "barTitle": "Số lần vi phạm SLA theo Chuyên viên",
      "donutGroupKey": "violateCriteria",
      "donutValueKey": "_count",
      "donutTitle": "Phân bổ theo tiêu chí vi phạm SLA"
    }
  },
  {
    "id": "rpt-et-overdue",
    "code": "RPT_ET_OVERDUE",
    "category": "eTicket & SLA",
    "title": "Thống kê eTicket Quá hạn theo Loại Phiếu",
    "description": "Phân tích số lượng và tỷ trọng eTicket quá hạn xử lý theo từng loại dịch vụ.",
    "path": "/rpt-et-overdue",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketType",
        "label": "Loại phiếu",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "ticketType",
        "header": "Mã loại phiếu",
        "type": "mono",
        "width": 15
      },
      {
        "key": "agentTicketTypeName",
        "header": "Tên loại phiếu",
        "type": "text",
        "width": 26
      },
      {
        "key": "qtyTicket",
        "header": "Số phiếu quá hạn",
        "type": "number",
        "width": 15
      },
      {
        "key": "totalQtyTicket",
        "header": "Tổng phiếu cùng loại",
        "type": "number",
        "width": 16
      },
      {
        "key": "percent",
        "header": "Tỷ trọng quá hạn (%)",
        "type": "number",
        "width": 16
      }
    ],
    "chart": {
      "labelKey": "agentTicketTypeName",
      "valueKey": "qtyTicket",
      "barTitle": "Số phiếu quá hạn theo Loại yêu cầu",
      "donutGroupKey": "agentTicketTypeName",
      "donutValueKey": "qtyTicket",
      "donutTitle": "Tỷ trọng quá hạn giữa các loại phiếu"
    }
  },
  {
    "id": "rpt-et-risk-coordinate",
    "code": "RPT_ET_RISK_COORDINATE",
    "category": "eTicket & SLA",
    "title": "Cảnh báo Rủi ro Phối hợp Nhiều Vòng (Ping-Pong)",
    "description": "Phát hiện các eTicket phải luân chuyển nhiều vòng giữa các phòng ban/chi nhánh.",
    "path": "/rpt-et-risk-coordinate",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketStatus",
        "label": "Trạng thái",
        "type": "text"
      }
    ],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "ticketID",
        "header": "Mã eTicket",
        "type": "mono",
        "width": 15
      },
      {
        "key": "ticketName",
        "header": "Tiêu đề phiếu",
        "type": "text",
        "width": 26
      },
      {
        "key": "orgNameCreate",
        "header": "Đơn vị tạo",
        "type": "text",
        "width": 18
      },
      {
        "key": "ticketTypeName",
        "header": "Loại phiếu",
        "type": "text",
        "width": 16
      },
      {
        "key": "qtyCycle",
        "header": "Số vòng luân chuyển",
        "type": "number",
        "width": 15
      },
      {
        "key": "ticketStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "processPeriod",
        "header": "Thời gian treo",
        "type": "text",
        "width": 15
      },
      {
        "key": "etDescription",
        "header": "Ghi chú rủi ro",
        "type": "text",
        "width": 26
      }
    ],
    "chart": {
      "labelKey": "ticketID",
      "valueKey": "qtyCycle",
      "barTitle": "Số vòng luân chuyển xử lý trên từng eTicket",
      "donutGroupKey": "orgNameCreate",
      "donutValueKey": "qtyCycle",
      "donutTitle": "Tổng vòng chuyển tiếp theo Đơn vị khởi tạo"
    }
  },
  {
    "id": "rpt-et-send-org",
    "code": "RPT_ET_SEND_ORG",
    "category": "eTicket & SLA",
    "title": "Thống kê Phiếu Khởi tạo & Liên đới theo Đơn vị",
    "description": "Tổng hợp khối lượng phiếu tạo mới và phối hợp xử lý của từng chi nhánh / đơn vị.",
    "path": "/rpt-et-send-org",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "idx",
        "header": "STT",
        "type": "number",
        "width": 8
      },
      {
        "key": "nntFullName",
        "header": "Tên Đơn vị / Chi nhánh",
        "type": "text",
        "width": 28
      },
      {
        "key": "totalTicketCreate",
        "header": "Phiếu tự tạo",
        "type": "number",
        "width": 14
      },
      {
        "key": "totalTicketInvolved",
        "header": "Phiếu phối hợp",
        "type": "number",
        "width": 14
      },
      {
        "key": "totalAll",
        "header": "Tổng khối lượng",
        "type": "number",
        "width": 14
      },
      {
        "key": "percentChange",
        "header": "Biến động (%)",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "nntFullName",
      "valueKey": "totalAll",
      "barTitle": "Tổng khối lượng eTicket theo Chi nhánh",
      "donutGroupKey": "nntFullName",
      "donutValueKey": "totalTicketCreate",
      "donutTitle": "Tỷ trọng phiếu khởi tạo theo Đơn vị"
    }
  },
  {
    "id": "rpt-et-sla-org",
    "code": "RPT_ET_SLA_ORG",
    "category": "eTicket & SLA",
    "title": "Tỷ lệ Đạt SLA eTicket theo Đơn vị",
    "description": "So sánh số phiếu tiếp nhận, đã xử lý và đạt cam kết SLA giữa các trung tâm/chi nhánh.",
    "path": "/rpt-et-sla-org",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "srcOrgId",
        "label": "Mã đơn vị",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "srcOrgID",
        "header": "Mã Đơn vị",
        "type": "mono",
        "width": 13
      },
      {
        "key": "orgName",
        "header": "Tên Trung tâm / Chi nhánh",
        "type": "text",
        "width": 26
      },
      {
        "key": "qtyETReception",
        "header": "Tiếp nhận",
        "type": "number",
        "width": 12
      },
      {
        "key": "qtyETProcess",
        "header": "Đã xử lý",
        "type": "number",
        "width": 12
      },
      {
        "key": "qtyETMeetSLA",
        "header": "Đạt SLA",
        "type": "number",
        "width": 12
      },
      {
        "key": "rateETMeetSLA",
        "header": "Tỷ lệ đạt SLA (%)",
        "type": "number",
        "width": 15
      },
      {
        "key": "rateETMeetSLAVsPrev",
        "header": "Chênh kỳ trước (%)",
        "type": "number",
        "width": 15
      }
    ],
    "chart": {
      "labelKey": "orgName",
      "valueKey": "rateETMeetSLA",
      "barTitle": "Tỷ lệ đạt SLA (%) theo Đơn vị",
      "donutGroupKey": "orgName",
      "donutValueKey": "qtyETMeetSLA",
      "donutTitle": "Số phiếu đạt chuẩn SLA theo Đơn vị"
    }
  },
  {
    "id": "rpt-et-synthesis",
    "code": "RPT_ET_SYNTHESIS",
    "category": "eTicket & SLA",
    "title": "Tổng hợp Thời gian Phản hồi & Xử lý eTicket",
    "description": "Xu hướng thời gian phản hồi đầu, min/max/trung bình xử lý và tỷ lệ đáp ứng SLA theo tháng.",
    "path": "/rpt-et-synthesis",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodLabel",
        "label": "Kỳ (YYYY-MM)",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "periodLabel",
        "header": "Kỳ báo cáo",
        "type": "mono",
        "width": 14
      },
      {
        "key": "avgFirstResponse",
        "header": "PH đầu TB (p)",
        "type": "number",
        "width": 14
      },
      {
        "key": "minProcessTime",
        "header": "Xử lý nhanh nhất (p)",
        "type": "number",
        "width": 16
      },
      {
        "key": "maxProcessTime",
        "header": "Xử lý lâu nhất (p)",
        "type": "number",
        "width": 16
      },
      {
        "key": "avgProcessTime",
        "header": "Xử lý TB (p)",
        "type": "number",
        "width": 14
      },
      {
        "key": "slaResponseRate",
        "header": "Tỷ lệ đạt SLA (%)",
        "type": "number",
        "width": 15
      }
    ],
    "chart": {
      "labelKey": "periodLabel",
      "valueKey": "slaResponseRate",
      "barTitle": "Tỷ lệ đáp ứng SLA (%) qua các kỳ",
      "donutGroupKey": "periodLabel",
      "donutValueKey": "avgProcessTime",
      "donutTitle": "Thời gian xử lý trung bình theo kỳ (phút)"
    }
  },
  {
    "id": "rpt-et-custom-type",
    "code": "RPT_ET_CUSTOM_TYPE",
    "category": "eTicket & SLA",
    "title": "Cơ cấu eTicket theo Nhóm Nghiệp vụ Tùy chỉnh",
    "description": "Phân bổ tỷ trọng yêu cầu hỗ trợ theo từng nhóm nghiệp vụ đặc thù (HĐĐT, VoIP, Zalo, Bảo hành).",
    "path": "/rpt-et-custom-type",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "idx",
        "header": "STT",
        "type": "number",
        "width": 8
      },
      {
        "key": "ticketCustomType",
        "header": "Mã phân loại",
        "type": "mono",
        "width": 16
      },
      {
        "key": "agentTicketCustomTypeName",
        "header": "Tên phân loại nghiệp vụ",
        "type": "text",
        "width": 28
      },
      {
        "key": "totalETicket",
        "header": "Tổng số phiếu",
        "type": "number",
        "width": 14
      },
      {
        "key": "percentTotal",
        "header": "Tỷ trọng (%)",
        "type": "number",
        "width": 13
      }
    ],
    "chart": {
      "labelKey": "agentTicketCustomTypeName",
      "valueKey": "totalETicket",
      "barTitle": "Số lượng eTicket theo Phân loại tùy chỉnh",
      "donutGroupKey": "agentTicketCustomTypeName",
      "donutValueKey": "totalETicket",
      "donutTitle": "Cơ cấu eTicket theo nhóm nghiệp vụ"
    }
  },
  {
    "id": "rpt-et-type-ho",
    "code": "RPT_ET_TYPE_HO",
    "category": "eTicket & SLA",
    "title": "Báo cáo eTicket Trụ sở chính (HO) theo Loại Phiếu",
    "description": "Tổng hợp tiếp nhận, tỷ lệ đạt SLA và số vòng phản hồi tại cấp Trụ sở chính.",
    "path": "/rpt-et-type-ho",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "orgIDHO",
        "header": "Mã HO",
        "type": "mono",
        "width": 12
      },
      {
        "key": "ticketTypeHO",
        "header": "Mã loại phiếu",
        "type": "mono",
        "width": 14
      },
      {
        "key": "ticketTypeNameHO",
        "header": "Tên loại phiếu HO",
        "type": "text",
        "width": 24
      },
      {
        "key": "qtyTKTotal",
        "header": "Tổng phiếu",
        "type": "number",
        "width": 12
      },
      {
        "key": "qtyTKMeetSLA",
        "header": "Đạt SLA",
        "type": "number",
        "width": 12
      },
      {
        "key": "percentTKMeetSLA",
        "header": "Tỷ lệ SLA (%)",
        "type": "number",
        "width": 14
      },
      {
        "key": "qtyOrgCre",
        "header": "Đơn vị gửi",
        "type": "number",
        "width": 12
      },
      {
        "key": "qtyTKRespondRound",
        "header": "Vòng PH TB",
        "type": "number",
        "width": 12
      }
    ],
    "chart": {
      "labelKey": "ticketTypeNameHO",
      "valueKey": "qtyTKTotal",
      "barTitle": "Khối lượng phiếu Trụ sở chính theo Loại",
      "donutGroupKey": "ticketTypeNameHO",
      "donutValueKey": "qtyTKMeetSLA",
      "donutTitle": "Phiếu đạt SLA theo Loại tại HO"
    }
  },
  {
    "id": "rpt-et-volatility",
    "code": "RPT_ET_VOLATILITY",
    "category": "eTicket & SLA",
    "title": "Biến động Trạng thái & Tiến độ SLA eTicket",
    "description": "Giám sát biến động xử lý theo thời gian thực (đã loại trừ dữ liệu JSON thô khỏi bảng/xuất).",
    "path": "/rpt-et-volatility",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketId",
        "label": "Mã eTicket",
        "type": "text"
      },
      {
        "name": "ticketStatus",
        "label": "Trạng thái",
        "type": "text"
      },
      {
        "name": "keyword",
        "label": "Từ khóa",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "ticketID",
        "header": "Mã eTicket",
        "type": "mono",
        "width": 15
      },
      {
        "key": "ticketName",
        "header": "Tiêu đề phiếu",
        "type": "text",
        "width": 28
      },
      {
        "key": "customerName",
        "header": "Khách hàng",
        "type": "text",
        "width": 22
      },
      {
        "key": "agentName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 19
      },
      {
        "key": "ticketStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 13
      },
      {
        "key": "firstResTime",
        "header": "PH đầu (p)",
        "type": "number",
        "width": 11
      },
      {
        "key": "processTime",
        "header": "Thực tế (p)",
        "type": "number",
        "width": 11
      },
      {
        "key": "resolutionTime",
        "header": "Cam kết (p)",
        "type": "number",
        "width": 12
      },
      {
        "key": "ticketWarning",
        "header": "Mức cảnh báo",
        "type": "badge",
        "width": 14
      }
    ],
    "chart": {
      "labelKey": "ticketID",
      "valueKey": "processTime",
      "barTitle": "Thời gian xử lý thực tế theo eTicket (phút)",
      "donutGroupKey": "ticketStatus",
      "donutValueKey": "_count",
      "donutTitle": "Phân bổ trạng thái biến động"
    }
  },
  {
    "id": "rpt-ticket-reception",
    "code": "RPT_TICKET_RECEPTION",
    "category": "eTicket & SLA",
    "title": "Theo dõi Tình trạng Tiếp nhận & Xem Phiếu",
    "description": "Kiểm soát mốc thời gian tiếp nhận, đã xem (Seen) và phản hồi đầu giữa đơn vị gửi & xử lý.",
    "path": "/rpt-ticket-reception",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketId",
        "label": "Mã eTicket",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "ticketID",
        "header": "Mã eTicket",
        "type": "mono",
        "width": 15
      },
      {
        "key": "ticketName",
        "header": "Tiêu đề phiếu",
        "type": "text",
        "width": 26
      },
      {
        "key": "orgNameCreate",
        "header": "Đơn vị gửi",
        "type": "text",
        "width": 16
      },
      {
        "key": "departmentName",
        "header": "Phòng tiếp nhận",
        "type": "text",
        "width": 16
      },
      {
        "key": "userName",
        "header": "Người xử lý",
        "type": "text",
        "width": 19
      },
      {
        "key": "ticketStatus",
        "header": "Trạng thái",
        "type": "badge",
        "width": 12
      },
      {
        "key": "receptionStatus",
        "header": "Tình trạng nhận",
        "type": "badge",
        "width": 15
      },
      {
        "key": "receptionDTime",
        "header": "Thời điểm nhận",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "departmentName",
      "valueKey": "_count",
      "barTitle": "Số lượng phiếu tiếp nhận theo Phòng ban",
      "donutGroupKey": "receptionStatus",
      "donutValueKey": "_count",
      "donutTitle": "Tỷ lệ tiếp nhận & phản hồi phiếu"
    }
  },
  {
    "id": "rpt-ticket-type-synthesis",
    "code": "RPT_TICKET_TYPE_SYNTHESIS",
    "category": "eTicket & SLA",
    "title": "Tổng hợp Tồn đọng & Đóng Phiếu theo Loại",
    "description": "Phân tích tồn mở (Open), đang xử lý (Processing), đã đóng và quá hạn theo từng loại eTicket.",
    "path": "/rpt-ticket-type-synthesis",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "ticketType",
        "label": "Loại phiếu",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs",
    "columns": [
      {
        "key": "ticketType",
        "header": "Mã loại phiếu",
        "type": "mono",
        "width": 14
      },
      {
        "key": "ticketTypeName",
        "header": "Tên loại yêu cầu",
        "type": "text",
        "width": 24
      },
      {
        "key": "qtyTotal",
        "header": "Tổng số",
        "type": "number",
        "width": 11
      },
      {
        "key": "qtyOpen",
        "header": "Đang mở",
        "type": "number",
        "width": 11
      },
      {
        "key": "qtyProcessing",
        "header": "Đang xử lý",
        "type": "number",
        "width": 12
      },
      {
        "key": "qtyClosed",
        "header": "Đã đóng",
        "type": "number",
        "width": 11
      },
      {
        "key": "qtyOverdue",
        "header": "Quá hạn SLA",
        "type": "number",
        "width": 12
      }
    ],
    "chart": {
      "labelKey": "ticketTypeName",
      "valueKey": "qtyTotal",
      "barTitle": "Tổng khối lượng eTicket theo Loại yêu cầu",
      "donutGroupKey": "ticketTypeName",
      "donutValueKey": "qtyClosed",
      "donutTitle": "Số lượng phiếu đã đóng theo Loại"
    }
  },
  {
    "id": "rpt-criteria-eticket",
    "code": "RPT_CRITERIA_ETICKET",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Bảng Chỉ tiêu Chất lượng eTicket (KPI Scorecard)",
    "description": "Tổng hợp các chỉ số KPI cốt lõi (SLA, PH đầu, FCR, CSAT) so sánh tăng trưởng kỳ trước.",
    "path": "/rpt-criteria-eticket",
    "hasPost": true,
    "canDelete": false,
    "filters": [],
    "controller": "ApiExtendedAnalyticsRptController.cs",
    "columns": [
      {
        "key": "idx",
        "header": "STT",
        "type": "number",
        "width": 8
      },
      {
        "key": "criteriaName",
        "header": "Tên chỉ tiêu chất lượng",
        "type": "text",
        "width": 34
      },
      {
        "key": "qtyCurrent",
        "header": "Sản lượng đạt",
        "type": "number",
        "width": 14
      },
      {
        "key": "rateCurrent",
        "header": "Tỷ lệ kỳ này (%)",
        "type": "number",
        "width": 15
      },
      {
        "key": "rateVsPrevPeriod",
        "header": "So với kỳ trước (%)",
        "type": "number",
        "width": 16
      }
    ],
    "chart": {
      "labelKey": "criteriaName",
      "valueKey": "rateCurrent",
      "barTitle": "Tỷ lệ đạt chuẩn (%) theo từng Tiêu chí KPI",
      "donutGroupKey": "criteriaName",
      "donutValueKey": "qtyCurrent",
      "donutTitle": "Số lượng hồ sơ đạt chuẩn theo Chỉ tiêu"
    }
  },
  {
    "id": "rpt-criteria-org-not-relate",
    "code": "RPT_CRITERIA_ORG_NOT_RELATE",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Đơn vị Không Phát sinh eTicket Liên đới",
    "description": "Rà soát các chi nhánh/đơn vị không phát sinh phiếu khiếu nại hoặc chuyển tiếp liên đới trong kỳ.",
    "path": "/rpt-criteria-org-not-relate",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "Kỳ đánh giá",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "periodType",
        "header": "Kỳ",
        "type": "mono",
        "width": 10
      },
      {
        "key": "srcOrgID",
        "header": "Mã Đơn vị",
        "type": "mono",
        "width": 14
      },
      {
        "key": "orgName",
        "header": "Tên Chi nhánh / Đơn vị",
        "type": "text",
        "width": 24
      },
      {
        "key": "regionName",
        "header": "Khu vực",
        "type": "text",
        "width": 16
      },
      {
        "key": "activeAgentCount",
        "header": "Số nhân sự",
        "type": "number",
        "width": 12
      },
      {
        "key": "totalCallsMonth",
        "header": "Cuộc gọi kỳ",
        "type": "number",
        "width": 13
      },
      {
        "key": "auditNote",
        "header": "Nhận xét kiểm toán",
        "type": "text",
        "width": 30
      }
    ],
    "chart": {
      "labelKey": "orgName",
      "valueKey": "totalCallsMonth",
      "barTitle": "Lưu lượng cuộc gọi tại các đơn vị không lỗi liên đới",
      "donutGroupKey": "regionName",
      "donutValueKey": "activeAgentCount",
      "donutTitle": "Phân bổ nhân sự theo Khu vực"
    }
  },
  {
    "id": "rpt-criteria-org-violated",
    "code": "RPT_CRITERIA_ORG_VIOLATED",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Xếp hạng Đơn vị có Phiếu Vi phạm SLA",
    "description": "Thống kê số phiếu vi phạm SLA, tỷ lệ vi phạm và nguyên nhân gốc tại từng chi nhánh.",
    "path": "/rpt-criteria-org-violated",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "Kỳ đánh giá",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "periodType",
        "header": "Kỳ",
        "type": "mono",
        "width": 10
      },
      {
        "key": "srcOrgID",
        "header": "Mã Đơn vị",
        "type": "mono",
        "width": 13
      },
      {
        "key": "orgName",
        "header": "Tên Đơn vị",
        "type": "text",
        "width": 24
      },
      {
        "key": "qtyET",
        "header": "Số phiếu vi phạm",
        "type": "number",
        "width": 15
      },
      {
        "key": "totalTickets",
        "header": "Tổng phiếu",
        "type": "number",
        "width": 12
      },
      {
        "key": "violationRatePct",
        "header": "Tỷ lệ vi phạm (%)",
        "type": "number",
        "width": 15
      },
      {
        "key": "escalatedCount",
        "header": "Leo thang L2",
        "type": "number",
        "width": 13
      },
      {
        "key": "mainCause",
        "header": "Nguyên nhân chính",
        "type": "text",
        "width": 26
      }
    ],
    "chart": {
      "labelKey": "orgName",
      "valueKey": "qtyET",
      "barTitle": "Số lượng phiếu vi phạm SLA theo Đơn vị",
      "donutGroupKey": "orgName",
      "donutValueKey": "escalatedCount",
      "donutTitle": "Phân bổ leo thang L2 theo Đơn vị"
    }
  },
  {
    "id": "rpt-criteria-credit-call",
    "code": "RPT_CRITERIA_CREDIT_CALL",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Chỉ tiêu Tổng đài Khối Tín dụng / Quỹ",
    "description": "Đánh giá số cuộc gọi tiếp nhận, kết nối thành công và tỷ lệ bắt máy theo chuyên viên.",
    "path": "/rpt-criteria-credit-call",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "Kỳ đánh giá",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "periodType",
        "header": "Kỳ",
        "type": "mono",
        "width": 10
      },
      {
        "key": "userName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 22
      },
      {
        "key": "departmentName",
        "header": "Đơn vị / Nhóm",
        "type": "text",
        "width": 24
      },
      {
        "key": "qty",
        "header": "Tổng cuộc gọi",
        "type": "number",
        "width": 13
      },
      {
        "key": "succeedQty",
        "header": "Thành công",
        "type": "number",
        "width": 12
      },
      {
        "key": "missedQty",
        "header": "Gọi nhỡ",
        "type": "number",
        "width": 11
      },
      {
        "key": "avgTalkSeconds",
        "header": "TB đàm thoại (s)",
        "type": "number",
        "width": 14
      },
      {
        "key": "answerRatePct",
        "header": "Tỷ lệ bắt máy (%)",
        "type": "number",
        "width": 15
      }
    ],
    "chart": {
      "labelKey": "userName",
      "valueKey": "qty",
      "barTitle": "Sản lượng cuộc gọi theo Chuyên viên",
      "donutGroupKey": "departmentName",
      "donutValueKey": "succeedQty",
      "donutTitle": "Cuộc gọi thành công theo Tổ"
    }
  },
  {
    "id": "rpt-criteria-credit-eticket",
    "code": "RPT_CRITERIA_CREDIT_ETICKET",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Chỉ tiêu Xử lý eTicket Khối Tín dụng / Quỹ",
    "description": "Theo dõi khối lượng xử lý phiếu, tỷ lệ đạt SLA và điểm CSAT trung bình từng nhân sự.",
    "path": "/rpt-criteria-credit-eticket",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "periodType",
        "label": "Kỳ đánh giá",
        "type": "text"
      }
    ],
    "controller": "ApiEticketSlaReportController.cs",
    "columns": [
      {
        "key": "periodType",
        "header": "Kỳ",
        "type": "mono",
        "width": 10
      },
      {
        "key": "userName",
        "header": "Chuyên viên",
        "type": "text",
        "width": 22
      },
      {
        "key": "departmentName",
        "header": "Phòng ban",
        "type": "text",
        "width": 24
      },
      {
        "key": "qty",
        "header": "Tổng phiếu",
        "type": "number",
        "width": 12
      },
      {
        "key": "solvedQty",
        "header": "Đã giải quyết",
        "type": "number",
        "width": 13
      },
      {
        "key": "overdueQty",
        "header": "Quá hạn",
        "type": "number",
        "width": 11
      },
      {
        "key": "slaRatePct",
        "header": "Đạt SLA (%)",
        "type": "number",
        "width": 13
      },
      {
        "key": "avgCsat",
        "header": "CSAT TB",
        "type": "number",
        "width": 11
      }
    ],
    "chart": {
      "labelKey": "userName",
      "valueKey": "solvedQty",
      "barTitle": "Số phiếu giải quyết xong theo Chuyên viên",
      "donutGroupKey": "departmentName",
      "donutValueKey": "qty",
      "donutTitle": "Phân bổ khối lượng theo Phòng ban"
    }
  },
  {
    "id": "rpt-credit-fund-ticket",
    "code": "RPT_CREDIT_FUND_TICKET",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Thống kê eTicket theo Quỹ Tín dụng Nhân dân",
    "description": "Giám sát sản lượng phiếu hỗ trợ, định mức tháng, tỷ lệ đạt SLA và tốc độ xử lý từng QTDND.",
    "path": "/rpt-credit-fund-ticket",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "keyword",
        "label": "Tên QTDND",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs",
    "columns": [
      {
        "key": "userName",
        "header": "Đơn vị Quỹ Tín dụng",
        "type": "text",
        "width": 24
      },
      {
        "key": "periodLabel",
        "header": "Kỳ báo cáo",
        "type": "mono",
        "width": 12
      },
      {
        "key": "departmentCode",
        "header": "Cụm khu vực",
        "type": "mono",
        "width": 13
      },
      {
        "key": "qty",
        "header": "Số phiếu thực tế",
        "type": "number",
        "width": 14
      },
      {
        "key": "targetQuota",
        "header": "Chỉ tiêu tháng",
        "type": "number",
        "width": 13
      },
      {
        "key": "slaComplianceRate",
        "header": "Đạt SLA (%)",
        "type": "number",
        "width": 13
      },
      {
        "key": "avgProcessMinutes",
        "header": "Xử lý TB (p)",
        "type": "number",
        "width": 13
      },
      {
        "key": "status",
        "header": "Xếp loại",
        "type": "badge",
        "width": 14
      }
    ],
    "chart": {
      "labelKey": "userName",
      "valueKey": "qty",
      "barTitle": "Số lượng eTicket theo từng Quỹ Tín dụng",
      "donutGroupKey": "departmentCode",
      "donutValueKey": "qty",
      "donutTitle": "Tỷ trọng phiếu theo Cụm khu vực"
    }
  },
  {
    "id": "rpt-credit-fund-user",
    "code": "RPT_CREDIT_FUND_USER",
    "category": "Hiệu suất & Chỉ tiêu",
    "title": "Giám sát Tài khoản & Hiệu suất User QTDND",
    "description": "Theo dõi danh sách chuyên viên Quỹ Tín dụng đang kích hoạt, số phiếu phụ trách và điểm CSAT.",
    "path": "/rpt-credit-fund-user",
    "hasPost": true,
    "canDelete": false,
    "filters": [
      {
        "name": "keyword",
        "label": "Tên QTDND",
        "type": "text"
      }
    ],
    "controller": "ApiCampaignCreditRptExtController.cs",
    "columns": [
      {
        "key": "userCode",
        "header": "Mã tài khoản",
        "type": "mono",
        "width": 22
      },
      {
        "key": "userName",
        "header": "Tên tài khoản / QTDND",
        "type": "text",
        "width": 24
      },
      {
        "key": "departmentName",
        "header": "Đơn vị chủ quản",
        "type": "text",
        "width": 22
      },
      {
        "key": "activeTickets",
        "header": "Phiếu đang giữ",
        "type": "number",
        "width": 13
      },
      {
        "key": "avgCsat",
        "header": "CSAT TB",
        "type": "number",
        "width": 11
      },
      {
        "key": "status",
        "header": "Trạng thái",
        "type": "badge",
        "width": 12
      },
      {
        "key": "authorizeDTimeStart",
        "header": "Ngày cấp quyền",
        "type": "text",
        "width": 18
      }
    ],
    "chart": {
      "labelKey": "userName",
      "valueKey": "activeTickets",
      "barTitle": "Số phiếu đang xử lý theo Tài khoản QTDND",
      "donutGroupKey": "status",
      "donutValueKey": "_count",
      "donutTitle": "Trạng thái hoạt động tài khoản"
    }
  }
];
