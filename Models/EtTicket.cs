namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (V20 ClientGate & Common):
//   - ETTicketController.cs (13.ClientGate/V20/idn.SkyCS.WebAPI & HCC V10)
//   - Const.Main.cs:4470-4562 (TblET_Ticket, TblET_TicketFollower, TblET_TicketMessage, TblET_TicketCustomer)
//   - Error.idN.SkyCS.ETicket.cs (ErridnSkyCS.*)
//   - Models/SkyCS/ET_Ticket.cs, ET_TicketMessage.cs, ET_TicketFollower.cs, ET_TicketAttachFile.cs, ET_TicketCustomer.cs
//   - Models/RQ_ET_Ticket.cs (RQ_ET_Ticket, RQ_ET_Ticket_Merge, RQ_ET_Ticket_Split, RQ_ET_Ticket_UpdateCustomer)
//   - ModelsUI/ET_TicketSearch.cs
//
//  Quy ước tenant: đích dùng 1 tầng Guid OrgId (IOrgOwned), giữ thêm cột chuỗi OrgIDCreate/OrgIDPrevious
//  theo bảng nguồn để đối chiếu đơn vị tạo / đơn vị xử lý trước.
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số nghiệp vụ eTicket V20 từ Const.Main.cs & Mst_TicketStatus/Priority.</summary>
public static class EtTicketConst
{
    // Trạng thái chuẩn SkyCS ET_Ticket.TicketStatus + mở rộng State Machine
    public const string STATUS_NEW = "NEW";
    public const string STATUS_OPEN = "OPEN";
    public const string STATUS_ASSIGNED = "ASSIGNED";
    public const string STATUS_PROCESSING = "PROCESSING";
    public const string STATUS_ONHOLD = "ONHOLD";
    public const string STATUS_ONHOLD_CUSTOMER = "ONHOLD_CUSTOMER";
    public const string STATUS_ONHOLD_3RD = "ONHOLD_3RD";
    public const string STATUS_PENDING = "PENDING";
    public const string STATUS_ESCALATED = "ESCALATED";
    public const string STATUS_SOLVED = "SOLVED";
    public const string STATUS_REOPENED = "REOPENED";
    public const string STATUS_CLOSED = "CLOSED";
    public const string STATUS_CANCEL = "CANCEL";
    public const string STATUS_CANCELLED = "CANCELLED";

    public static readonly string[] ValidStatuses =
    [
        STATUS_NEW, STATUS_OPEN, STATUS_ASSIGNED, STATUS_PROCESSING,
        STATUS_ONHOLD, STATUS_ONHOLD_CUSTOMER, STATUS_ONHOLD_3RD, STATUS_PENDING,
        STATUS_ESCALATED, STATUS_SOLVED, STATUS_REOPENED, STATUS_CLOSED, STATUS_CANCEL, STATUS_CANCELLED
    ];

    // Mức ưu tiên chuẩn SkyCS Mst_TicketPriority
    public const string PRIORITY_LOW = "LOW";
    public const string PRIORITY_NORMAL = "NORMAL";
    public const string PRIORITY_HIGH = "HIGH";
    public const string PRIORITY_URGENT = "URGENT";

    public static readonly string[] ValidPriorities = [PRIORITY_LOW, PRIORITY_NORMAL, PRIORITY_HIGH, PRIORITY_URGENT];

    // Phân loại ticket mặc định
    public static readonly (string Code, string Name)[] DefaultTicketTypes =
    [
        ("SUPPORT", "Yêu cầu hỗ trợ"),
        ("COMPLAINT", "Khiếu nại"),
        ("CONSULT", "Tư vấn"),
        ("INCIDENT", "Sự cố kỹ thuật"),
        ("BILLING", "Hóa đơn / Thanh toán"),
        ("WARRANTY", "Bảo hành")
    ];

    // Kênh tiếp nhận / liên hệ chuẩn SkyCS
    public static readonly (string Code, string Name)[] DefaultChannels =
    [
        ("CALL", "Cuộc gọi"),
        ("EMAIL", "Email"),
        ("ZALO", "Zalo"),
        ("FACEBOOK", "Facebook"),
        ("CHAT", "Live Chat"),
        ("PORTAL", "Cổng khách hàng"),
        ("SMS", "SMS"),
        ("DIRECT", "Trực tiếp")
    ];

    // Nguồn tạo ticket
    public static readonly (string Code, string Name)[] DefaultSources =
    [
        ("HOTLINE", "Tổng đài"),
        ("EMAIL", "Email"),
        ("ZALO_OA", "Zalo OA"),
        ("FANPAGE", "Facebook Fanpage"),
        ("WEB_PORTAL", "Cổng tự phục vụ"),
        ("AGENT", "Agent tạo tay")
    ];

    // Loại tin nhắn trao đổi (ET_TicketMessage.ConvMessageType)
    public const string MSG_NOTE = "NOTE";
    public const string MSG_EMAIL = "EMAIL";
    public const string MSG_CALL = "CALL";
    public const string MSG_ZALO = "ZALO";
    public const string MSG_FACEBOOK = "FACEBOOK";
    public const string MSG_CHAT = "CHAT";
    public const string MSG_SMS = "SMS";
    public const string MSG_SYSTEM = "SYSTEM";

    // Loại người theo dõi (ET_TicketFollower.FollowType)
    public const string FOLLOW_AGENT = "FOLLOWER";
    public const string FOLLOW_CC = "CC";
    public const string FOLLOW_ORG = "ORG";
    public const string FOLLOW_DEPT = "DEPARTMENT";
}

/// <summary>Mã lỗi canonical port 1:1 từ Error.idN.SkyCS.Master.cs:824-1070, Error.idN.SkyCS.ETicket.cs và ETTicketController.cs.</summary>
public static class EtTicketErr
{
    // Canonical Error.idN.SkyCS.Master.cs:824-1070
    public const string ET_Ticket_CheckDB_TicketIDNotFound = "ErridnSkyCS.ET_Ticket_CheckDB_TicketIDNotFound";
    public const string ET_Ticket_CheckDB_TicketStatusNotMatched = "ErridnSkyCS.ET_Ticket_CheckDB_TicketStatusNotMatched";
    public const string ET_Ticket_Save_InvalidTicketStatus = "ErridnSkyCS.ET_Ticket_Save_InvalidTicketStatus";
    public const string ET_Ticket_UpdateStatus_CheckValidStatus_InvalidTicketStatus = "ErridnSkyCS.ET_Ticket_UpdateStatus_CheckValidStatus_InvalidTicketStatus";
    public const string ET_Ticket_Merge_InvalidTicketID = "ErridnSkyCS.ET_Ticket_Merge_InvalidTicketID";
    public const string ET_Ticket_Merge_InvalidCustomerCodeSysMerge = "ErridnSkyCS.ET_Ticket_Merge_InvalidCustomerCodeSysMerge";
    public const string ET_Ticket_Merge_InvalidTicketStatus = "ErridnSkyCS.ET_Ticket_Merge_InvalidTicketStatus";
    public const string ET_Ticket_Split_InvalidTicketIDRoot = "ErridnSkyCS.ET_Ticket_Split_InvalidTicketIDRoot";
    public const string ET_Ticket_Split_Input_ET_TicketMessageTblNotFound = "ErridnSkyCS.ET_Ticket_Split_Input_ET_TicketMessageTblNotFound";
    public const string ET_Ticket_Split_InvalidTicketStatus = "ErridnSkyCS.ET_Ticket_Split_InvalidTicketStatus";
    public const string ET_Ticket_UpdateCustomer_InvalidTicketStatus = "ErridnSkyCS.ET_Ticket_UpdateCustomer_InvalidTicketStatus";
    public const string ET_TicketMessage_UpdatePin_TicketMessageNotFound = "ErridnSkyCS.ET_TicketMessage_UpdatePin_TicketMessageNotFound";

    public const string InvalidInput = "ErridnSkyCS.ETTicketCreate_InvalidInput";
    public const string InvalidTicketType = "ErridnSkyCS.ETTicketCreate_InvalidInputTicketType";
    public const string InvalidCustomerCodeSys = "ErridnSkyCS.ETTicketCreate_InvalidCustomerCodeSys";
    public const string InvalidTicketName = "ErridnSkyCS.ETTicketCreate_InvalidInputTicketName";
    public const string InvalidDepartmentCode = "ErridnSkyCS.ETTicketCreate_InvalidInputDepartmentCode";
    public const string InvalidAgentCode = "ErridnSkyCS.ETTicketCreate_InvalidInputAgentCode";
    public const string InvalidTicketPriority = "ErridnSkyCS.ETTicketCreate_InvalidInputTicketPriority";
    public const string InvalidTicketDeadline = "ErridnSkyCS.ETTicketCreate_InvalidInputTicketDeadline";
    public const string InvalidTicketStatus = ET_Ticket_Save_InvalidTicketStatus;
    public const string TicketNotFound = ET_Ticket_CheckDB_TicketIDNotFound;
    public const string TicketClosedImmutable = ET_Ticket_CheckDB_TicketStatusNotMatched;

    // CreateByEU — Error.idN.SkyCS.ETicket.cs:30-33
    public const string CreateByEU_NWOrgIDInvalid = "ErridnSkyCS.ETTicketCreateByEU_NWOrgIDInvalid";
    public const string CreateByEU_MSTInvalid = "ErridnSkyCS.ETTicketCreateByEU_MSTInvalid";
    public const string CreateByEU_CustomerNameInvalid = "ErridnSkyCS.ETTicketCreateByEU_CustomerNameInvalid";
    public const string CreateByEU_TicketTypeInvalid = "ErridnSkyCS.ETTicketCreateByEU_TicketTypeInvalid";

    // CalcProcessTime — Error.idN.SkyCS.ETicket.cs:39-40
    public const string CalcProcessTime_InvalidSLAID = "ErridnSkyCS.ET_TicketCalcProcessTime_InvalidSLAID";

    // Message — Error.idN.SkyCS.ETicket.cs:13-22
    public const string MessageAddInvalid = "ErridnSkyCS.ET_TicketMessage_Add";
    public const string MessageNotFound = ET_TicketMessage_UpdatePin_TicketMessageNotFound;

    // Merge / Split
    public const string MergeInvalidInput = ET_Ticket_Merge_InvalidTicketID;
    public const string SplitInvalidInput = ET_Ticket_Split_Input_ET_TicketMessageTblNotFound;
    public const string DeleteClosedBlocked = "ErridnSkyCS.ET_Ticket_Delete_ClosedBlocked";
}

/// <summary>
/// Phiếu hỗ trợ eTicket V20. Port 1:1 từ Const.Main.cs:4470 (TblET_Ticket) + Models/SkyCS/ET_Ticket.cs.
/// </summary>
public class EtTicket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Định danh & mẫu màn hình (ET_Ticket.cs:11-15, 80-81, 100-101) ─────────────────
    public string TicketID { get; set; } = "";                 // Mã ticket nghiệp vụ (vd ET26120001)
    public string? ETScrTplCodeSys { get; set; }               // Mã mẫu màn hình eTicket
    public string? ScrTplCreateCodeSys { get; set; }           // Mã mẫu màn hình tạo
    public string? ScrTplDetailCodeSys { get; set; }           // Mã mẫu màn hình chi tiết
    public string? ProcessCode { get; set; }                   // Mã nghiệp vụ (ETTicketController.cs:153)
    public string? ProcessType { get; set; }                   // Loại nghiệp vụ (ETTicketController.cs:154)

    // ── Trạng thái, phân loại, nội dung (ET_Ticket.cs:15-35) ─────────────────────────
    public string TicketStatus { get; set; } = EtTicketConst.STATUS_OPEN; // Trạng thái (OPEN/PROCESSING/SOLVED/CLOSED/...)
    public string TicketName { get; set; } = "";               // Tiêu đề ticket (bắt buộc)
    public string? TicketDetail { get; set; }                  // Nội dung chi tiết
    public string TicketType { get; set; } = "";               // Phân loại (bắt buộc)
    public string? TicketCustomType { get; set; }              // Phân loại tùy chọn
    public string TicketPriority { get; set; } = EtTicketConst.PRIORITY_NORMAL; // Mức ưu tiên (bắt buộc)
    public string? TicketSource { get; set; }                  // Nguồn ticket
    public string? ReceptionChannel { get; set; }              // Kênh tiếp nhận
    public string? ContactChannel { get; set; }                // Kênh liên hệ mong muốn
    public string? Tags { get; set; }                          // Nhãn phân tách dấu phẩy
    public string? TicketJsonInfo { get; set; }                // Thông tin động JSON
    public string? RemindWork { get; set; }                    // Nội dung nhắc việc
    public string? RemindDTimeUTC { get; set; }                // Thời điểm nhắc việc UTC
    public string? TicketEvaluate { get; set; }                // Đánh giá ticket
    public string? TicketWarning { get; set; }                 // Cảnh báo quá hạn xử lý

    // ── Khách hàng trên phiếu (ET_Ticket.cs:16, 51-52, 74-76, 82-87, 99) ──────────────
    public string CustomerCodeSys { get; set; } = "";          // Mã KH hệ thống (bắt buộc khi Agent tạo)
    public string? CustomerCode { get; set; }                  // Mã KH hiển thị
    public string? CustomerName { get; set; }                  // Tên khách hàng
    public string? CustomerPhoneNo { get; set; }               // SĐT khách hàng
    public string? CustomerEmail { get; set; }                 // Email khách hàng
    public string? CustomerCIFCode { get; set; }               // Mã CIF khách hàng
    public string? ZaloUserFollowerId { get; set; }            // Zalo follower ID khách hàng
    public string? TicketPhoneNo { get; set; }                 // SĐT liên hệ trên ticket
    public string? PhoneNoUseService { get; set; }             // SĐT sử dụng dịch vụ
    public string? CustomerDateOfBirth { get; set; }           // Ngày sinh KH
    public string? IdentityPaper { get; set; }                 // Số GTTT (CCCD/CMND)
    public string? IdentityPaperDate { get; set; }             // Ngày cấp GTTT
    public string? AccountNumber { get; set; }                 // Số tài khoản ngân hàng

    // ── Phân công, đơn vị tạo / trước & SLA (ET_Ticket.cs:19-22, 31, 66-73, 79, 88-98) ─
    public string DepartmentCode { get; set; } = "";           // Phòng ban xử lý (bắt buộc)
    public string? DepartmentName { get; set; }                // Tên phòng ban xử lý
    public string AgentCode { get; set; } = "";                // Agent phụ trách (bắt buộc)
    public string? AgentName { get; set; }                     // Tên Agent phụ trách
    public int? SLAID { get; set; }                            // Liên kết SLA (Slas.Id)
    public string? SLALevel { get; set; }                      // Mức SLA (A/B/C)
    public string TicketDeadline { get; set; } = "";           // Hạn xử lý "yyyy-MM-dd HH:mm" (bắt buộc)
    public string? ReceptionDTimeUTC { get; set; }             // Thời điểm tiếp nhận
    public int FirstResTime { get; set; }                      // Thời gian phản hồi đầu (phút)
    public int ResolutionTime { get; set; }                    // Thời gian cam kết giải quyết SLA (phút)
    public int ProcessTime { get; set; }                       // Thời gian xử lý thực tế (phút)
    public int QtyMissCall { get; set; }                       // Số lượng cuộc gọi nhỡ

    public string? OrgIDCreate { get; set; }                   // Đơn vị tạo ban đầu
    public string? DepartmentCodeCreate { get; set; }          // Phòng ban tạo ban đầu
    public string? OrgIDPrevious { get; set; }                 // Đơn vị xử lý trước
    public string? DepartmentCodePrevious { get; set; }        // Phòng ban xử lý trước
    public string? AgentCodePrevious { get; set; }             // Agent xử lý trước

    // ── Tóm tắt tin nhắn & người/đơn vị theo dõi (Const.Main.cs:4506-4514) ────────────
    public string? ChannelId { get; set; }                     // Kênh thực hiện mới nhất
    public string? MsgDTime { get; set; }                      // Thời gian gửi tin mới nhất
    public string? Description { get; set; }                   // Mô tả tin mới nhất
    public string? FistTicketMessage { get; set; }             // Tin nhắn đầu tiên (giữ nguyên chính tả nguồn "FistTicketMessage")
    public string? ListFollowerAgentCode { get; set; }         // Danh sách mã agent theo dõi
    public string? ListFollowerAgentName { get; set; }         // Danh sách tên agent theo dõi
    public string? ListOrgFollow { get; set; }                 // Danh sách đơn vị theo dõi
    public int QtyOrgFollow { get; set; }                      // Số lượng đơn vị theo dõi
    public string? ListDepartmentFollow { get; set; }          // Danh sách phòng ban theo dõi
    public int QtyDepartmentFollow { get; set; }               // Số lượng phòng ban theo dõi

    // ── Dấu vết tạo / xử lý / đóng / cập nhật (ET_Ticket.cs:38-47) ────────────────────
    public string CreateDTimeUTC { get; set; } = "";           // Thời gian tạo
    public string? CreateBy { get; set; }                      // Người tạo
    public string? LUDTimeUTC { get; set; }                    // Ngày cập nhật (Client)
    public string? LUBy { get; set; }                          // Người cập nhật (Client)
    public string? ProcessDTimeUTC { get; set; }               // Thời gian bắt đầu xử lý
    public string? ProcessBy { get; set; }                     // Người xử lý
    public string? CloseDTimeUTC { get; set; }                 // Thời gian đóng
    public string? CloseBy { get; set; }                       // Người đóng
    public string? LogLUDTimeUTC { get; set; }                 // Thời gian ghi log gần nhất
    public string? LogLUBy { get; set; }                       // Người ghi log gần nhất

    // ── State Machine, SLA Pause/Escalation & Survey ─────────────────────────────────
    public string? ResolutionCode { get; set; }                // Mã giải pháp khi SOLVED
    public string? RootCauseCode { get; set; }                 // Mã nguyên nhân gốc
    public int SlaPausedMinutes { get; set; }                  // Tổng phút tạm dừng SLA (ONHOLD)
    public string? SlaPauseStartedUtc { get; set; }            // Thời điểm bắt đầu Pause SLA
    public string? FirstResponseDueUtc { get; set; }           // Hạn phản hồi đầu (giờ làm việc)
    public string? ResolutionDueUtc { get; set; }              // Hạn giải quyết (giờ làm việc)
    public int EscalationLevel { get; set; }                   // Cấp leo thang (0, 1, 2...)
    public int ReopenCount { get; set; }                       // Số lần mở lại
    public int TransferCount { get; set; }                     // Số lần chuyển phòng/Agent
    public bool FirstContactResolved { get; set; } = true;     // FCR
    public string? SlaWarningLevel { get; set; }               // NONE | WARN_75 | ESCALATED_90 | BREACH_100
    public string? SurveyToken { get; set; }                   // Token khảo sát /survey/:token

    // ── Thuộc tính tính toán & điều hướng (Ignore trong EF) ───────────────────────────
    public List<string> TagList => string.IsNullOrWhiteSpace(Tags)
        ? []
        : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
              .Select(x => x.ToLowerInvariant()).Distinct().ToList();

    public bool IsClosedOrCancelled =>
        TicketStatus is EtTicketConst.STATUS_CLOSED or EtTicketConst.STATUS_CANCEL or EtTicketConst.STATUS_CANCELLED or EtTicketConst.STATUS_SOLVED;

    public bool IsPausedSla =>
        TicketStatus is EtTicketConst.STATUS_ONHOLD or EtTicketConst.STATUS_ONHOLD_CUSTOMER or EtTicketConst.STATUS_ONHOLD_3RD or EtTicketConst.STATUS_PENDING;

    public bool FlagOutOfDate
    {
        get
        {
            if (IsClosedOrCancelled || IsPausedSla || string.IsNullOrWhiteSpace(TicketDeadline)) return false;
            return DateTime.TryParse(TicketDeadline, out var dl) && DateTime.Now > dl;
        }
    }

    public bool FlagNotRespondingSLA =>
        (ResolutionTime > 0 && ProcessTime > ResolutionTime) || FlagOutOfDate;

    public List<EtTicketMessage> Messages { get; set; } = [];
    public List<EtTicketFollower> Followers { get; set; } = [];
    public List<EtTicketAttachFile> AttachFiles { get; set; } = [];
    public List<EtTicketCustomer> Customers { get; set; } = [];
}

/// <summary>
/// Tin nhắn / trao đổi trên eTicket. Port 1:1 Const.Main.cs:4530 (TblET_TicketMessage) + ET_TicketMessage.cs.
/// </summary>
public class EtTicketMessage : IOrgOwned
{
    public int Id { get; set; }                                // nguồn AutoId
    public Guid OrgId { get; set; }
    public string TicketID { get; set; } = "";                 // Mã ticket
    public string ConvMessageType { get; set; } = EtTicketConst.MSG_NOTE; // Loại tin (NOTE/EMAIL/CALL/ZALO/CHAT/SYSTEM)
    public string? ObjectId { get; set; }                      // Mã đối tượng tin nhắn kênh ngoài
    public string? ObjectParentId { get; set; }                // Mã tin nhắn cha (reply thread)
    public string? PageId { get; set; }                        // Page/OA ID
    public string? ObjectSenderId { get; set; }                // Người gửi
    public string? ObjectReceiveId { get; set; }               // Người nhận
    public string? UserId { get; set; }                        // Mã user thao tác
    public string? ChannelId { get; set; }                     // Kênh trao đổi
    public string? Description { get; set; }                   // Mô tả ngắn
    public string Detail { get; set; } = "";                   // Nội dung chi tiết
    public bool IsIncoming { get; set; }                       // true = Khách gửi đến (1), false = Agent gửi đi (0)
    public string Status { get; set; } = "SENT";               // Trạng thái gửi/nhận
    public string MsgDTime { get; set; } = "";                 // Thời gian trao đổi
    public string? AttachmentDetails { get; set; }             // JSON đính kèm
    public bool IsPin { get; set; }                            // Ghim tin nhắn quan trọng
    public string? AgentName { get; set; }                     // Tên Agent hiển thị
    public string CreateDTimeUTC { get; set; } = "";
    public string? CreateBy { get; set; }
    public string? LUDTimeUTC { get; set; }
    public string? LUBy { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Người theo dõi eTicket. Port 1:1 Const.Main.cs:4519 (TblET_TicketFollower) + ET_TicketFollower.cs.
/// </summary>
public class EtTicketFollower : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string TicketID { get; set; } = "";
    public string AgentCode { get; set; } = "";                // Mã người theo dõi
    public string? AgentName { get; set; }                     // Tên người theo dõi
    public string FollowType { get; set; } = EtTicketConst.FOLLOW_AGENT; // FOLLOWER / CC / ORG / DEPARTMENT
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Tệp đính kèm trên eTicket. Port 1:1 ET_TicketAttachFile.cs.
/// </summary>
public class EtTicketAttachFile : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string TicketID { get; set; } = "";
    public int Idx { get; set; }                               // Số thứ tự tệp
    public string FileName { get; set; } = "";                 // Tên tệp
    public string FilePath { get; set; } = "";                 // Đường dẫn/URL tệp
    public string? FileType { get; set; }                      // Loại tệp (pdf/png/docx...)
    public long FileSize { get; set; }                         // Kích thước (bytes)
    public int? MessageAutoId { get; set; }                    // Gắn với mã tin nhắn (nếu có)
    public string UploadDTimeUTC { get; set; } = "";           // Thời điểm tải lên
    public string? UploadBy { get; set; }                      // Người tải lên
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thông tin khách hàng liên kết eTicket. Port 1:1 ET_TicketCustomer.cs (37 cột).
/// </summary>
public class EtTicketCustomer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string TicketID { get; set; } = "";
    public string CustomerCodeSys { get; set; } = "";          // Mã KH hệ thống
    public string? CustomerCode { get; set; }                  // Mã KH
    public string CustomerName { get; set; } = "";             // Tên KH
    public string? CustomerPhoneNo { get; set; }               // SĐT
    public string? CustomerEmail { get; set; }                 // Email
    public string? ZaloUserFollowerId { get; set; }            // ZaloFollowerId
    public string? ZaloUserID { get; set; }                    // ZaloID
    public string? CustomerAvatarPath { get; set; }            // Avatar
    public string? PartnerType { get; set; }                   // Đối tác
    public string? CustomerType { get; set; }                  // Loại KH (CANHAN/TOCHUC)
    public string? CustomerGender { get; set; }                // Giới tính
    public string? CustomerDateOfBirth { get; set; }           // Ngày sinh
    public string? CustomerPosition { get; set; }              // Chức vụ
    public string? CustomerCompany { get; set; }               // Công ty
    public string? CustomerGrpCode { get; set; }               // Mã nhóm KH
    public string? CustomerSourceCode { get; set; }            // Nguồn KH
    public string? NationCode { get; set; }                    // Quốc gia
    public string? ProvinceCode { get; set; }                  // Tỉnh/TP
    public string? DistrictCode { get; set; }                  // Quận/Huyện
    public string? WardCode { get; set; }                      // Phường/Xã
    public string? AreaCode { get; set; }                      // Vùng/Khu vực
    public string? CustomerAddress { get; set; }               // Địa chỉ
    public string? PostalCode { get; set; }                    // Mã bưu chính
    public string? CustomerCIFCode { get; set; }               // Mã CIF
    public string? PhoneNoUseService { get; set; }             // SĐT sử dụng DV
    public string? IdentityPaper { get; set; }                 // Số GTTT
    public string? IdentityPaperDate { get; set; }             // Ngày cấp GTTT
    public string? AccountNumber { get; set; }                 // Số TK ngân hàng
    public string? MST { get; set; }                           // Mã số thuế
    public bool FlagActive { get; set; } = true;               // Còn hoạt động
    public string? Remark { get; set; }                        // Ghi chú
    public string CreateDTimeUTC { get; set; } = "";
    public string? CreateBy { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}
