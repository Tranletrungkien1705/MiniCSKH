using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 7: CCQAgent / CCQMember / CCQNumber / Zalo_User / Zalo_ChatMessage / ZaloWH_Event / Ser_RO / Seq_MsgID):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/iGoss/CCQueue.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Zalo/ZaloModels.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblSer_RO) & Error.idN.SkyCS.Master.cs (Seq_MsgID_GetX)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.OmniChannel.cs &amp; Error.idN.SkyCS.Master.cs.</summary>
public static class CcqAgentZaloWebhookErr
{
    public const string CCQueue_GetAgentNumber = "ErridnSkyCS.CCQueue_GetAgentNumber";
    public const string CCQueue_Update = "ErridnSkyCS.CCQueue_Update";
    public const string CallCenterQueueUpdate_InvalidInput = "ErridnSkyCS.CallCenterQueueUpdate_InvalidInput";
    public const string Seq_MsgID_GetX = "ErridnSkyCS.Seq_MsgID_GetX";
    public const string Zalo_InvalidInput = "ErridnSkyCS.Sys_Access_Save_InvalidInput";
    public const string Ser_RO_InvalidInput = "ErridnSkyCS.OS_PrdCenter_Mst_Spec_Add";
}

/// <summary>Agent trong tổng đài iGoss. Port 1:1 <c>CCQAgent</c> (<c>iGoss/CCQueue.cs:45</c>).</summary>
public class CcqAgent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long SrcAgentId { get; set; }                      // CCQueue.cs:47 (Id -> SrcAgentId)
    public long UserId { get; set; }                          // CCQueue.cs:48
    public long SrcOrgID { get; set; }                        // CCQueue.cs:49 (OrgId -> SrcOrgID)
    public long NetworkId { get; set; }                       // CCQueue.cs:50
    public string Name { get; set; } = "";                    // CCQueue.cs:51
    public string? PhoneNumber { get; set; }                  // CCQueue.cs:52
    public string? AliasNumber { get; set; }                  // CCQueue.cs:53
    public long ExtId { get; set; }                           // CCQueue.cs:54
    public long ExtIdMobile { get; set; }                     // CCQueue.cs:55
    public bool IsActive { get; set; } = true;                // CCQueue.cs:56
    public int Role { get; set; }                             // CCQueue.cs:57
    public bool AllowCallout { get; set; } = true;            // CCQueue.cs:58
    public string? CalloutNumber { get; set; }                // CCQueue.cs:59
    public long TeamId { get; set; }                          // CCQueue.cs:60
}

/// <summary>Thành viên hàng đợi iGoss. Port 1:1 <c>CCQMember</c> (<c>iGoss/CCQueue.cs:32</c>).</summary>
public class CcqMember : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long QueueId { get; set; }                         // CCQueue.cs:34
    public long AgentId { get; set; }                         // CCQueue.cs:35
    public int NumberType { get; set; }                       // CCQueue.cs:36
    public long SrcOrgID { get; set; }                        // CCQueue.cs:37 (OrgId -> SrcOrgID)
    public long NetworkId { get; set; }                       // CCQueue.cs:38
    public int Priority { get; set; } = 1;                    // CCQueue.cs:39
    public int TotalTalkTime { get; set; }                    // CCQueue.cs:40
    public string? LastCallDTime { get; set; }                // CCQueue.cs:41
}

/// <summary>Đầu số tổng đài iGoss. Port 1:1 <c>CCQNumber</c> (<c>iGoss/CCQueue.cs:63</c>).</summary>
public class CcqNumber : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string NumberId { get; set; } = "";                // CCQueue.cs:65 (Id -> NumberId)
    public long SrcOrgID { get; set; }                        // CCQueue.cs:66 (OrgId -> SrcOrgID)
    public long NetworkId { get; set; }                       // CCQueue.cs:67
    public string? Description { get; set; }                  // CCQueue.cs:68
    public bool IsActive { get; set; } = true;                // CCQueue.cs:69
    public bool EnableCallout { get; set; } = true;           // CCQueue.cs:70
    public string? PreferredCalloutPrefix { get; set; }       // CCQueue.cs:71
}

/// <summary>Thông tin người dùng Zalo OA. Port 1:1 <c>Zalo_User</c> (<c>Zalo/ZaloModels.cs:33</c>).</summary>
public class ZaloUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long user_id { get; set; }                         // ZaloModels.cs:35
    public int user_gender { get; set; }                      // ZaloModels.cs:37
    public long user_id_by_app { get; set; }                  // ZaloModels.cs:38
    public string? avatar { get; set; }                       // ZaloModels.cs:39
    public string display_name { get; set; } = "";            // ZaloModels.cs:40
}

/// <summary>Tin nhắn hội thoại Zalo OA. Port 1:1 <c>Zalo_ChatMessage</c> (<c>Zalo/ZaloModels.cs:44</c>).</summary>
public class ZaloChatMessage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public int src { get; set; }                              // ZaloModels.cs:46 (0: OA gửi, 1: KH gửi)
    public long time { get; set; }                            // ZaloModels.cs:47
    public string? type { get; set; }                         // ZaloModels.cs:49
    public string message { get; set; } = "";                 // ZaloModels.cs:50
    public string message_id { get; set; } = "";              // ZaloModels.cs:51
    public string? from_id { get; set; }                      // ZaloModels.cs:53
    public string? to_id { get; set; }                        // ZaloModels.cs:54
    public string? from_display_name { get; set; }            // ZaloModels.cs:55
    public string? from_avatar { get; set; }                  // ZaloModels.cs:56
    public string? to_display_name { get; set; }              // ZaloModels.cs:57
    public string? to_avatar { get; set; }                    // ZaloModels.cs:58
    public string? thumb { get; set; }                        // ZaloModels.cs:59
    public string? url { get; set; }                          // ZaloModels.cs:60
}

/// <summary>Sự kiện Webhook Zalo OA. Port 1:1 <c>ZaloWH_Event</c> (<c>Zalo/ZaloModels.cs:167</c>).</summary>
public class ZaloWhEvent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string app_id { get; set; } = "";                  // ZaloModels.cs:169
    public string oa_id { get; set; } = "";                   // ZaloModels.cs:170
    public string event_name { get; set; } = "";              // ZaloModels.cs:171
    public string? user_id_by_app { get; set; }               // ZaloModels.cs:172
    public string? timestamp { get; set; }                    // ZaloModels.cs:173
    public string? source { get; set; }                       // ZaloModels.cs:175
    public string? sender_id { get; set; }                    // sender.id
    public string? recipient_id { get; set; }                 // recipient.id
    public string? msg_id { get; set; }                       // message.msg_id
    public string? message_text { get; set; }                 // message.text
    public string? RawPayloadJson { get; set; }               // Payload JSON gốc webhook
}

/// <summary>Lệnh sửa chữa xe VelocaDV (Header). Port 1:1 <c>TblSer_RO</c> (Const.Main.cs:5574).</summary>
public class SerRo : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string RONoSys { get; set; } = "";                 // Const.Main.cs:5576
    public string PlateNoSys { get; set; } = "";              // Const.Main.cs:5577
    public string? SrcOrgID { get; set; }                     // OrgID -> SrcOrgID
    public string? NetworkID { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string ROStatus { get; set; } = "OPEN";
    public string? Remark { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>Bộ đếm sinh mã MsgID. Port 1:1 <c>Seq_MsgID</c> (<c>Error.idN.SkyCS.Master.cs:Seq_MsgID_GetX</c>).</summary>
public class SeqMsgId : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string MsgPrefix { get; set; } = "MSG";            // Tiền tố MsgID
    public long CurrentSeq { get; set; }                      // Giá trị hiện tại
    public string? LastMsgId { get; set; }                    // Mã MsgID gần nhất
    public string? LogLUDTimeUTC { get; set; }
    public string? ChannelCode { get; set; } // Kênh tin nhắn
    public string? OaId { get; set; } // Mã tài khoản OA/Page
    public int DailyCount { get; set; } = 0; // Số tin trong ngày
    public int RetryQueueSize { get; set; } = 0; // Hàng đợi gửi lại
    public string? Status { get; set; } // Trạng thái luồng
}
