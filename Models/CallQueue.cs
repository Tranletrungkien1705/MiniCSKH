using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 1: Call_Call / Call_CallBizRef / CCQueue):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Call_Call.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Call_CallBizRef.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/iGoss/CCQueue.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Call_Call_UpdateTag*)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.OmniChannel.cs (CCQueue_*, CallCenterQueue*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.idN.SkyCS.OmniChannel.cs.</summary>
public static class CallQueueErr
{
    public const string Call_Call_UpdateTag = "ErridnSkyCS.Call_Call_UpdateTag";
    public const string Call_Call_UpdateTag_InvalidCallID = "ErridnSkyCS.Call_Call_UpdateTag_InvalidCallID";
    public const string Call_Call_UpdateTag_OS_UpdateTag_Error = "ErridnSkyCS.Call_Call_UpdateTag_OS_UpdateTag_Error";

    public const string CCQueue_GetByOrg = "ErridnSkyCS.CCQueue_GetByOrg";
    public const string CCQueue_GetDetail = "ErridnSkyCS.CCQueue_GetDetail";
    public const string CallCenterQueueGetById_InvalidInput = "ErridnSkyCS.CallCenterQueueGetById_InvalidInput";
    public const string CCQueue_GetAgentNumber = "ErridnSkyCS.CCQueue_GetAgentNumber";
    public const string CCQueue_Update = "ErridnSkyCS.CCQueue_Update";
    public const string CallCenterQueueUpdate_InvalidInput = "ErridnSkyCS.CallCenterQueueUpdate_InvalidInput";
}

/// <summary>
/// Nhật ký cuộc gọi tổng đài. Port 1:1 <c>Call_Call.cs</c>.
/// </summary>
public class CallCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallId { get; set; } = "";                  // Call_Call.cs:11 — Mã cuộc gọi
    public string? NetworkID { get; set; }                    // Call_Call.cs:12
    public string? SrcOrgID { get; set; }                     // Call_Call.cs:13 (OrgID -> SrcOrgID tránh đụng IOrgOwned.OrgId)
    public string? CustomerCodeSys { get; set; }              // Call_Call.cs:14
    public string? CallType { get; set; }                     // Call_Call.cs:15 — Loại cuộc gọi (INBOUND/OUTBOUND/INTERNAL)
    public string? ExtId { get; set; }                        // Call_Call.cs:16 — Extension xử lý
    public string? AgentUserId { get; set; }                  // Call_Call.cs:19 — UserId agent xử lý
    public string? RemoteNumber { get; set; }                 // Call_Call.cs:22 — SĐT khách
    public string? State { get; set; }                        // Call_Call.cs:23 — Trạng thái cuộc gọi
    public string? FromExtId { get; set; }                    // Call_Call.cs:24 — Extension gọi
    public string? ToExtId { get; set; }                      // Call_Call.cs:25 — Extension nhận
    public string? FromNumber { get; set; }                   // Call_Call.cs:26 — Số gọi
    public string? ToNumber { get; set; }                     // Call_Call.cs:27 — Số nhận
    public int HoldTime { get; set; }                         // Call_Call.cs:30 — Thời gian hold (giây)
    public int RingTime { get; set; }                         // Call_Call.cs:32 — Thời gian đổ chuông (giây)
    public int WaitTime { get; set; }                         // Call_Call.cs:33 — Thời gian chờ (giây)
    public int TalkTime { get; set; }                         // Call_Call.cs:34 — Thời gian đàm thoại (giây)
    public string? TalkDTime { get; set; }                    // Call_Call.cs:35 — Thời điểm nói chuyện
    public string? StartDTime { get; set; }                   // Call_Call.cs:36 — Thời điểm bắt đầu
    public string? EndReason { get; set; }                    // Call_Call.cs:37 — Lý do kết thúc
    public string? RecFilePath { get; set; }                  // Call_Call.cs:38 — File ghi âm
    public string? RecFilePathFull { get; set; }              // Call_Call.cs:41 — Link file ghi âm đầy đủ
    public string? FromUserId { get; set; }                   // Call_Call.cs:43
    public string? FromUserCode { get; set; }                 // Call_Call.cs:44
    public string? ToUserId { get; set; }                     // Call_Call.cs:45
    public string? ToUserCode { get; set; }                   // Call_Call.cs:46
    public string? CreateDTimeUTC { get; set; }               // Call_Call.cs:47
    public string? CreateBy { get; set; }                     // Call_Call.cs:48
    public string? LUDTimeUTC { get; set; }                   // Call_Call.cs:49
    public string? LUBy { get; set; }                         // Call_Call.cs:50
    public string? LogLUDTimeUTC { get; set; }                // Call_Call.cs:51
    public string? LogLUBy { get; set; }                      // Call_Call.cs:52
    public string? Json_Call_CallBizRef { get; set; }         // Call_Call.cs:54
    public string? sut_UserCode { get; set; }                 // Call_Call.cs:56 — Agent phụ trách đến
    public string? sut_UserName { get; set; }                 // Call_Call.cs:57
    public string? suf_UserCode { get; set; }                 // Call_Call.cs:59 — Agent phụ trách đi
    public string? suf_UserName { get; set; }                 // Call_Call.cs:60
    public string? suag_UserCode { get; set; }                // Call_Call.cs:62 — Agent phụ trách
    public string? suag_UserName { get; set; }                // Call_Call.cs:63
    public string? CustomerName { get; set; }                 // Call_Call.cs:65 — Tên khách hàng
    public string? AudioId { get; set; }                      // Call_Call.cs:67
    public string? AudioName { get; set; }                    // Call_Call.cs:68
    public decimal TalkTimeToMinutes { get; set; }            // Call_Call.cs:71 — Độ dài âm thanh (phút)
    public string? AudioAnalysisStatus { get; set; }          // Call_Call.cs:72
    public string? QueueNumber { get; set; }                  // Call_Call.cs:73 — Nhánh cuộc gọi
}

/// <summary>
/// Tham chiếu nghiệp vụ gắn với cuộc gọi (eTicket/Customer/Tag). Port 1:1 <c>Call_CallBizRef.cs</c>.
/// </summary>
public class CallCallBizRef : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallId { get; set; } = "";                  // Call_CallBizRef.cs:11
    public string BizRefCode { get; set; } = "";              // Call_CallBizRef.cs:12 — Mã chứng từ/ticket/tag
    public string BizType { get; set; } = "";                 // Call_CallBizRef.cs:13 — ETICKET / CUSTOMER / TAG
    public string? LogLUDTimeUTC { get; set; }                // Call_CallBizRef.cs:14
    public string? LogLUBy { get; set; }                      // Call_CallBizRef.cs:15
    public string? CustomerCodeSys { get; set; } // Mã KH hệ thống
    public string? CustomerName { get; set; } // Tên khách hàng
    public string? TicketID { get; set; } // Mã eTicket liên kết
    public string? CampaignCode { get; set; } // Mã chiến dịch
    public string? CallDirection { get; set; } // Hướng cuộc gọi
    public string? AgentCode { get; set; } // Chuyên viên xử lý
    public string? Remark { get; set; } // Ghi chú nghiệp vụ
}

/// <summary>
/// Hàng đợi cuộc gọi tổng đài (iGoss Call Center Queue). Port 1:1 <c>CCQueue.cs</c>.
/// </summary>
public class CcQueue : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long QueueId { get; set; }                         // CCQueue.cs:11 — Id hàng đợi iGoss
    public long SrcOrgID { get; set; }                        // CCQueue.cs:12 (OrgId -> SrcOrgID)
    public string? NetworkID { get; set; }                    // NetworkEntityBase
    public string Alias { get; set; } = "";                   // CCQueue.cs:13 — Tên/Bí danh hàng đợi
    public string? Description { get; set; }                  // CCQueue.cs:14
    public bool JoinEmpty { get; set; }                       // CCQueue.cs:15 — Cho vào hàng đợi khi trống agent
    public string? FailOverDest { get; set; }                 // CCQueue.cs:16 — Đích chuyển tiếp khi lỗi/quá tải
    public string? CalloutNumber { get; set; }                // CCQueue.cs:17 — Đầu số gọi ra
    public int TotalTimeout { get; set; } = 60;               // CCQueue.cs:18 — Tổng timeout (giây)
    public int AgentTimeout { get; set; } = 20;               // CCQueue.cs:19 — Timeout mỗi agent (giây)
    public string? Strategy { get; set; } = "ringall";        // CCQueue.cs:20 — Chiến lược phân phối (ringall/rrmemory/leastrecent)
    public string? AudioMOH { get; set; }                     // CCQueue.cs:21 — Nhạc chờ
    public string? AudioBusy { get; set; }                    // CCQueue.cs:22 — Âm báo bận
    public string? WebhookUrl { get; set; }                   // CCQueue.cs:23 — Webhook sự kiện
    public int AgentPriorityDays { get; set; }                // CCQueue.cs:24
    public int InWorkPriorityLevel { get; set; }              // CCQueue.cs:25
    public bool IsActive { get; set; } = true;                // CCQueue.cs:26
    public bool IsPublic { get; set; }                        // CCQueue.cs:27
    public DateTime CreatedTime { get; set; } = DateTime.UtcNow; // CCQueue.cs:28
    public DateTime UpdatedTime { get; set; } = DateTime.UtcNow; // CCQueue.cs:29
}
