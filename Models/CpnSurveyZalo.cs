namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 5 — Cụm 1: Cpn_SurveyTicket & Cpn_ZaloCampaign):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_SurveyTicket.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_TicketCpnSurvey.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_ZaloCampaign.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_ZaloCampaignDtl.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (Client_Status, TblCpn_SurveyTicket, TblCpn_ZaloCampaign, TblCpn_ZaloCampaignDtl)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs:L1863-2072 & Error.idN.SkyCS.ETicket.cs:L60-84
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số trạng thái và phạm vi chuẩn Const.Main.cs (Client_Status) cho Survey/Zalo.</summary>
public static class CpnSurveyZaloConst
{
    public const string STATUS_PENDING = "PENDING";
    public const string STATUS_APPROVE = "APPROVE";
    public const string STATUS_FINISH = "FINISH";
    public const string STATUS_CANCEL = "CANCEL";

    public static readonly string[] ValidStatuses = [STATUS_PENDING, STATUS_APPROVE, STATUS_FINISH, STATUS_CANCEL];

    public const string SCOPE_ALL = "ALL";
    public const string SCOPE_SOLVED = "SOLVED_TICKET";
    public const string SCOPE_DEPARTMENT = "DEPARTMENT";
    public const string SCOPE_TICKET_TYPE = "TICKET_TYPE";

    public static readonly (string Code, string Name)[] SurveyScopes =
    [
        (SCOPE_ALL, "Toàn bộ eTicket"),
        (SCOPE_SOLVED, "eTicket đã giải quyết (SOLVED/CLOSED)"),
        (SCOPE_DEPARTMENT, "Theo phòng ban"),
        (SCOPE_TICKET_TYPE, "Theo phân loại nghiệp vụ")
    ];

    public const string ZALO_SEND_ZNS = "ZaloZNS";
    public const string ZALO_SEND_ID = "ZaloID";

    public static readonly (string Code, string Name)[] ZaloSendTypes =
    [
        (ZALO_SEND_ZNS, "Zalo ZNS (SĐT)"),
        (ZALO_SEND_ID, "Zalo OA ID (Follower)")
    ];

    public static string StatusName(string? status) => status switch
    {
        STATUS_PENDING => "Chờ duyệt",
        STATUS_APPROVE => "Đã duyệt / Đang chạy",
        STATUS_FINISH => "Hoàn thành",
        STATUS_CANCEL => "Đã hủy",
        _ => string.IsNullOrWhiteSpace(status) ? "—" : status
    };
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L1863-2072 &amp; Error.idN.SkyCS.ETicket.cs:L60-84.</summary>
public static class CpnSurveyZaloErr
{
    // Cpn_SurveyTicket (Error.idN.SkyCS.Master.cs:L1998-2072)
    public const string Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound = "ErridnSkyCS.Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound";
    public const string Cpn_SurveyTicket_CheckDB_FrmSurveyExist = "ErridnSkyCS.Cpn_SurveyTicket_CheckDB_FrmSurveyExist";
    public const string Cpn_SurveyTicket_CheckDB_CpnSvTKStatusNotMatched = "ErridnSkyCS.Cpn_SurveyTicket_CheckDB_CpnSvTKStatusNotMatched";
    public const string Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode";
    public const string Cpn_SurveyTicket_Save_InvalidCpnSvTicketName = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidCpnSvTicketName";
    public const string Cpn_SurveyTicket_Save_InvalidSurveyScope = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidSurveyScope";
    public const string Cpn_SurveyTicket_Save_InvalidCompleteDate = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidCompleteDate";
    public const string Cpn_SurveyTicket_Save_InvalidCpnSvTKStatus = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidCpnSvTKStatus";
    public const string Cpn_SurveyTicket_Save_InvalidTicketType = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidTicketType";
    public const string CpnSurveyTicketCreate_InvalidInput = "ErridnSkyCS.CpnSurveyTicketCreate_InvalidInput";
    public const string CpnSurveyTicketUpdate_InvalidInput = "ErridnSkyCS.CpnSurveyTicketUpdate_InvalidInput";

    // ET_TicketCpnSurvey (Error.idN.SkyCS.ETicket.cs:L60-84)
    public const string ET_TicketCpnSurvey_CheckDB_TicketCpnSurveyNotFound = "ErridnSkyCS.ET_TicketCpnSurvey_CheckDB_TicketCpnSurveyNotFound";
    public const string ET_TicketCpnSurvey_CheckDB_TicketCpnSurveyExist = "ErridnSkyCS.ET_TicketCpnSurvey_CheckDB_TicketCpnSurveyExist";
    public const string ET_TicketCpnSurvey_Add_InvalidTicketID = "ErridnSkyCS.ET_TicketCpnSurvey_Add_InvalidTicketID";
    public const string ET_TicketCpnSurvey_Add_ColCodeInvalid = "ErridnSkyCS.ET_TicketCpnSurvey_Add_ColCodeInvalid";

    // Cpn_ZaloCampaign (Error.idN.SkyCS.Master.cs:L1863-1965)
    public const string Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound = "ErridnSkyCS.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound";
    public const string Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeExist = "ErridnSkyCS.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeExist";
    public const string Cpn_ZaloCampaign_CheckDB_ZaloCpnStatusNotMatched = "ErridnSkyCS.Cpn_ZaloCampaign_CheckDB_ZaloCpnStatusNotMatched";
    public const string Cpn_ZaloCampaign_Add_InvalidZaloCpnCode = "ErridnSkyCS.Cpn_ZaloCampaign_Add_InvalidZaloCpnCode";
    public const string Cpn_ZaloCampaign_Add_InvalidZaloCpnName = "ErridnSkyCS.Cpn_ZaloCampaign_Add_InvalidZaloCpnName";
    public const string CpnZaloCampaignAdd_InvalidInput = "ErridnSkyCS.CpnZaloCampaignAdd_InvalidInput";
    public const string Cpn_ZaloCampaign_Update_InvalidZaloCpnCode = "ErridnSkyCS.Cpn_ZaloCampaign_Update_InvalidZaloCpnCode";
    public const string Cpn_ZaloCampaign_Update_InvalidZaloCpnName = "ErridnSkyCS.Cpn_ZaloCampaign_Update_InvalidZaloCpnName";
    public const string Cpn_ZaloCampaign_Delete_InvalidZaloCpnCode = "ErridnSkyCS.Cpn_ZaloCampaign_Delete_InvalidZaloCpnCode";
    public const string Cpn_ZaloCampaignDtl_CheckDB_ZaloCampaignDtlNotFound = "ErridnSkyCS.Cpn_ZaloCampaignDtl_CheckDB_ZaloCampaignDtlNotFound";
    public const string CpnZaloCampaignDtlImport_InvalidCustomerPhone = "ErridnSkyCS.CpnZaloCampaignDtlImport_InvalidCustomerPhone";
    public const string CpnZaloCampaignDtlImport_CustomerPhoneDuplicate = "ErridnSkyCS.CpnZaloCampaignDtlImport_CustomerPhoneDuplicate";
}

/// <summary>
/// Chiến dịch khảo sát eTicket. Port 1:1 <c>Cpn_SurveyTicket.cs</c> &amp; <c>TblCpn_SurveyTicket</c>.
/// </summary>
public class CpnSurveyTicket : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string CpnSvTicketCode { get; set; } = "";          // Cpn_SurveyTicket.cs:11 — Mã chiến dịch khảo sát eTicket (PK nghiệp vụ)
    public string? NetworkID { get; set; }                     // Cpn_SurveyTicket.cs:12
    public string CpnSvTicketName { get; set; } = "";          // Cpn_SurveyTicket.cs:14 — Tên chiến dịch
    public string SurveyScope { get; set; } = CpnSurveyZaloConst.SCOPE_ALL; // Cpn_SurveyTicket.cs:15 — Phạm vi khảo sát
    public string? CompleteDate { get; set; }                  // Cpn_SurveyTicket.cs:16 — Ngày hoàn thành (yyyy-MM-dd)
    public int QtyTicket { get; set; }                         // Cpn_SurveyTicket.cs:17 — SL eTicket
    public int QtySent { get; set; }                           // Cpn_SurveyTicket.cs:18 — SL đã gửi
    public int QtyRespond { get; set; }                        // Cpn_SurveyTicket.cs:19 — SL phản hồi
    public decimal DeploySuccessRate { get; set; }             // Cpn_SurveyTicket.cs:20 — Tỷ lệ triển khai thành công (%)
    public decimal SatisfactionRate { get; set; }              // Cpn_SurveyTicket.cs:21 — Tỷ lệ hài lòng (%)
    public string? TicketType { get; set; }                    // Cpn_SurveyTicket.cs:22 — Phân loại nghiệp vụ
    public string? OrgIDCreate { get; set; } = "ORG_DEFAULT";  // Cpn_SurveyTicket.cs:23 — Đơn vị tạo
    public string CreateDTimeUTC { get; set; } = "";           // Cpn_SurveyTicket.cs:24 — Thời điểm tạo
    public string? CreateBy { get; set; }                      // Cpn_SurveyTicket.cs:25
    public string? LUDTimeUTC { get; set; }                    // Cpn_SurveyTicket.cs:26
    public string? LUBy { get; set; }                          // Cpn_SurveyTicket.cs:27
    public string? ApproveDTimeUTC { get; set; }               // Cpn_SurveyTicket.cs:28 — Thời điểm duyệt
    public string? ApproveBy { get; set; }                     // Cpn_SurveyTicket.cs:29
    public string CpnSvTKStatus { get; set; } = CpnSurveyZaloConst.STATUS_PENDING; // Cpn_SurveyTicket.cs:30 — Trạng thái
    public string? LogLUDTimeUTC { get; set; }                 // Cpn_SurveyTicket.cs:31
    public string? LogLUBy { get; set; }                       // Cpn_SurveyTicket.cs:32
    public string? CreateByName { get; set; }                  // Cpn_SurveyTicket.cs:33 — Tên người tạo chiến dịch
    public string? ApproveByName { get; set; }                 // Cpn_SurveyTicket.cs:34 — Tên người duyệt chiến dịch
    public string? OrgNameCreate { get; set; }                 // Cpn_SurveyTicket.cs:35 — Tên đơn vị tạo
    public string? AgentTicketTypeName { get; set; }           // Cpn_SurveyTicket.cs:36 — Tên TicketType (Agent)
    public string? CustomerTicketTypeName { get; set; }        // Cpn_SurveyTicket.cs:37 — Tên TicketType (Khách hàng)

    public string StatusText => CpnSurveyZaloConst.StatusName(CpnSvTKStatus);
}

/// <summary>
/// Chi tiết phản hồi khảo sát eTicket theo từng phiếu. Port 1:1 <c>ET_TicketCpnSurvey.cs</c>.
/// </summary>
public class EtTicketCpnSurvey : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string TicketID { get; set; } = "";                 // ET_TicketCpnSurvey.cs:11 — Mã eTicket
    public string ColCode { get; set; } = "SATISFACTION";      // ET_TicketCpnSurvey.cs:12 — Mã trường khảo sát
    public string? NetworkID { get; set; }                     // ET_TicketCpnSurvey.cs:13
    public string CpnSvTicketCode { get; set; } = "";          // ET_TicketCpnSurvey.cs:14 — Mã chiến dịch
    public string? ColValue { get; set; }                      // ET_TicketCpnSurvey.cs:15 — Giá trị trường / điểm
    public string CreateDTimeUTC { get; set; } = "";           // ET_TicketCpnSurvey.cs:16
    public string? CreateBy { get; set; }                      // ET_TicketCpnSurvey.cs:17
    public string? RespondDTimeUTC { get; set; }               // ET_TicketCpnSurvey.cs:18 — Thời điểm phản hồi
    public string? RespondBy { get; set; }                     // ET_TicketCpnSurvey.cs:19
    public string? LogLUDTimeUTC { get; set; }                 // ET_TicketCpnSurvey.cs:20
    public string? LogLUBy { get; set; }                       // ET_TicketCpnSurvey.cs:21
    public string? ColCaption { get; set; }                    // ET_TicketCpnSurvey.cs:22
    public string? ColDataType { get; set; } = "NUMBER";       // ET_TicketCpnSurvey.cs:23
    public int OrderIdx { get; set; }                          // ET_TicketCpnSurvey.cs:24
    public bool FlagIsColDynamic { get; set; }                 // ET_TicketCpnSurvey.cs:25
    public bool FlagIsNotNull { get; set; }                    // ET_TicketCpnSurvey.cs:26
    public string? JsonListOption { get; set; }                // ET_TicketCpnSurvey.cs:27
}

/// <summary>
/// Chiến dịch Zalo OA / ZNS. Port 1:1 <c>Cpn_ZaloCampaign.cs</c> &amp; <c>TblCpn_ZaloCampaign</c>.
/// </summary>
public class CpnZaloCampaign : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string ZaloCpnCode { get; set; } = "";              // Cpn_ZaloCampaign.cs:11 — Mã chiến dịch Zalo (PK nghiệp vụ)
    public string ZaloCpnName { get; set; } = "";              // Cpn_ZaloCampaign.cs:13 — Tên chiến dịch
    public string? CampaignTypeCode { get; set; }              // Cpn_ZaloCampaign.cs:14 — Loại chiến dịch
    public string ZaloSendType { get; set; } = CpnSurveyZaloConst.ZALO_SEND_ZNS; // Cpn_ZaloCampaign.cs:15 — ZaloZNS / ZaloID
    public string? SubFormCode { get; set; }                   // Cpn_ZaloCampaign.cs:16 — Mã mẫu gửi
    public string? SubFormName { get; set; }                   // Cpn_ZaloCampaign.cs:17 — Tên mẫu gửi
    public string CreateDTimeUTC { get; set; } = "";           // Cpn_ZaloCampaign.cs:18
    public string? CreateBy { get; set; }                      // Cpn_ZaloCampaign.cs:19
    public string? LUDTimeUTC { get; set; }                    // Cpn_ZaloCampaign.cs:20
    public string? LUBy { get; set; }                          // Cpn_ZaloCampaign.cs:21
    public string? ApproveDTimeUTC { get; set; }               // Cpn_ZaloCampaign.cs:22
    public string? AprroveBy { get; set; }                     // Cpn_ZaloCampaign.cs:23 (giữ nguyên chính tả gốc "AprroveBy")
    public string ZaloCpnStatus { get; set; } = CpnSurveyZaloConst.STATUS_PENDING; // Cpn_ZaloCampaign.cs:24 — Pending/Approve/Finish/Cancel
    public string? LogLUDTimeUTC { get; set; }                 // Cpn_ZaloCampaign.cs:25
    public string? LogLUBy { get; set; }                       // Cpn_ZaloCampaign.cs:26
    public string? IDZNS { get; set; }                         // Cpn_ZaloCampaign.cs:27 — Mã ZNS
    public int QtyMsg { get; set; }                            // Cpn_ZaloCampaign.cs:28 — SL tin nhắn / khách hàng
    public int QtySent { get; set; }                           // Cpn_ZaloCampaign.cs:29 — Đã gửi
    public int QtyNotSent { get; set; }                        // Cpn_ZaloCampaign.cs:30 — Chưa gửi
    public int QtySuccess { get; set; }                        // Cpn_ZaloCampaign.cs:31 — Gửi thành công
    public int QtyNotSuccess { get; set; }                     // Cpn_ZaloCampaign.cs:32 — Gửi không thành công

    public string StatusText => CpnSurveyZaloConst.StatusName(ZaloCpnStatus);
}

/// <summary>
/// Chi tiết khách hàng gửi tin Zalo theo chiến dịch. Port 1:1 <c>Cpn_ZaloCampaignDtl.cs</c> &amp; <c>TblCpn_ZaloCampaignDtl</c>.
/// </summary>
public class CpnZaloCampaignDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string ZaloCpnCode { get; set; } = "";              // Cpn_ZaloCampaignDtl.cs:11
    public int Idx { get; set; }                               // Cpn_ZaloCampaignDtl.cs:12
    public string? CustomerCodeSys { get; set; }               // Cpn_ZaloCampaignDtl.cs:14
    public string? CustomerCode { get; set; }                  // Cpn_ZaloCampaignDtl.cs:15
    public string? CustomerName { get; set; }                  // Cpn_ZaloCampaignDtl.cs:16
    public string CustomerPhone { get; set; } = "";            // Cpn_ZaloCampaignDtl.cs:17
    public string? ZaloUserID { get; set; }                    // Cpn_ZaloCampaignDtl.cs:18
    public string? SendError { get; set; }                     // Cpn_ZaloCampaignDtl.cs:19
    public string? SendJson { get; set; }                      // Cpn_ZaloCampaignDtl.cs:20
    public bool FlagSentZalo { get; set; }                     // Cpn_ZaloCampaignDtl.cs:21
    public bool FlagSentSuccess { get; set; }                  // Cpn_ZaloCampaignDtl.cs:22
    public string? SentDTimeUTC { get; set; }                  // Cpn_ZaloCampaignDtl.cs:23
    public string? SentBy { get; set; }                        // Cpn_ZaloCampaignDtl.cs:24
    public string? LogLUDTimeUTC { get; set; }                 // Cpn_ZaloCampaignDtl.cs:25
    public string? LogLUBy { get; set; }                       // Cpn_ZaloCampaignDtl.cs:26
    public string ZaloCpnDtlStatus { get; set; } = "PENDING";  // Cpn_ZaloCampaignDtl.cs:27
    public string? TrackingId { get; set; }                    // TblCpn_ZaloCampaignDtl.TrackingId
}

/// <summary>Request DTO chuẩn SkyCS cho Cpn_SurveyTicket.</summary>
public class RQ_Cpn_SurveyTicket
{
    public CpnSurveyTicket? Cpn_SurveyTicket { get; set; }
    public List<EtTicketCpnSurvey>? Lst_ET_TicketCpnSurvey { get; set; }
}

/// <summary>Response DTO chuẩn SkyCS cho Cpn_SurveyTicket.</summary>
public class RT_Cpn_SurveyTicket
{
    public List<CpnSurveyTicket> Lst_Cpn_SurveyTicket { get; set; } = [];
}

/// <summary>Request DTO chuẩn SkyCS cho Cpn_ZaloCampaign.</summary>
public class RQ_Cpn_ZaloCampaign
{
    public CpnZaloCampaign? Cpn_ZaloCampaign { get; set; }
    public List<CpnZaloCampaignDtl>? Lst_Cpn_ZaloCampaignDtl { get; set; }
}

/// <summary>Response DTO chuẩn SkyCS cho Cpn_ZaloCampaign.</summary>
public class RT_Cpn_ZaloCampaign
{
    public List<CpnZaloCampaign> Lst_Cpn_ZaloCampaign { get; set; } = [];
}
