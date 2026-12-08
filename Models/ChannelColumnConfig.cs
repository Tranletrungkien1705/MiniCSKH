using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 4: Kênh gọi & Cấu hình cột):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Mst_ChannelCall.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/OminiChannel/Mst_ChannelType.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_ColumnConfig.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/MD_MetaColGroupSpec.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.OmniChannel.cs & Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.OmniChannel.cs &amp; Error.idN.SkyCS.Master.cs.</summary>
public static class ChannelColumnConfigErr
{
    public const string Mst_ChannelCall_CheckDB_OrgIDNotFound = "ErridQContract.Mst_ChannelCall_CheckDB_OrgIDNotFound";
    public const string Mst_ChannelCall_CheckDB_OrgIDExist = "ErridQContract.Mst_ChannelCall_CheckDB_OrgIDExist";
    public const string Mst_ChannelCall_CheckDB_FlagActiveNotMatched = "ErridQContract.Mst_ChannelCall_CheckDB_FlagActiveNotMatched";

    public const string Mst_ChannelType_CheckDB_ChannelTypeNotFound = "ErridnSkyCS.Mst_ChannelType_CheckDB_ChannelTypeNotFound";
    public const string Mst_ChannelType_CheckDB_ChannelTypeExist = "ErridnSkyCS.Mst_ChannelType_CheckDB_ChannelTypeExist";
    public const string Mst_ChannelType_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_ChannelType_CheckDB_FlagActiveNotMatched";

    public const string Mst_TicketColumnConfig_Create_InvalidInput = "ErridnSkyCS.Mst_TicketColumnConfig_Create_InvalidInput";
    public const string Mst_TicketColumnConfig_Update_InvalidInput = "ErridnSkyCS.Mst_TicketColumnConfig_Update_InvalidInput";

    public const string ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecNotFound = "ErridnSkyCS.ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecNotFound";
    public const string ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecExist = "ErridnSkyCS.ET_MetaColGroupSpec_CheckDB_MetaColGroupSpecExist";
    public const string ET_MetaColGroupSpec_Create_InvalidOrgID = "ErridnSkyCS.ET_MetaColGroupSpec_Create_InvalidOrgID";
}

/// <summary>
/// Cấu hình tự động tạo eTicket / Khảo sát cho kênh gọi. Port 1:1 <c>Mst_ChannelCall.cs</c>.
/// </summary>
public class MstChannelCall : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // Mst_ChannelCall.cs:11 (OrgID -> SrcOrgID)
    public bool FlagIsCreateETIncoming { get; set; }          // Mst_ChannelCall.cs:12 — Tự tạo eTicket cuộc gọi đến
    public bool FlagCreETByCancelCall { get; set; }           // Mst_ChannelCall.cs:13 — Tự tạo eTicket cuộc gọi Cancel
    public bool FlagCreETByRejectCall { get; set; }           // Mst_ChannelCall.cs:14 — Tự tạo eTicket cuộc gọi Reject
    public bool FlagCreETByCallOut { get; set; }              // Mst_ChannelCall.cs:15 — Tự tạo eTicket cuộc gọi ra
    public bool FlagCreETByInternalIn { get; set; }           // Mst_ChannelCall.cs:16 — Tự tạo eTicket nội bộ vào
    public bool FlagCreETByInternalOut { get; set; }          // Mst_ChannelCall.cs:17 — Tự tạo eTicket nội bộ ra
    public bool FlagCreSVByCallIn { get; set; }               // Mst_ChannelCall.cs:18 — Tự tạo Khảo sát cuộc gọi đến
    public bool FlagCreSVByCallOut { get; set; }              // Mst_ChannelCall.cs:19 — Tự tạo Khảo sát cuộc gọi ra
    public bool FlagCreSVByCancelCall { get; set; }           // Mst_ChannelCall.cs:20 — Tự tạo Khảo sát cuộc gọi Cancel
    public bool FlagCreSVByRejectCall { get; set; }           // Mst_ChannelCall.cs:21 — Tự tạo Khảo sát cuộc gọi Reject
    public bool FlagCreSVByInternalIn { get; set; }           // Mst_ChannelCall.cs:22 — Tự tạo Khảo sát nội bộ vào
    public bool FlagCreSVByInternalOut { get; set; }          // Mst_ChannelCall.cs:23 — Tự tạo Khảo sát nội bộ ra
    public bool FlagCreSVByCreditFundFrom { get; set; }       // Mst_ChannelCall.cs:24 — Chỉ sinh khảo sát từ quỹ
    public string FlagActive { get; set; } = "1";             // Mst_ChannelCall.cs:25
    public string? LogLUDTimeUTC { get; set; }                // Mst_ChannelCall.cs:26
    public string? LogLUBy { get; set; }                      // Mst_ChannelCall.cs:27
}

/// <summary>
/// Danh mục loại kênh Omnichannel. Port 1:1 <c>Mst_ChannelType.cs</c>.
/// </summary>
public class MstChannelType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ChannelType { get; set; } = "";             // Mst_ChannelType.cs:11 — Mã loại kênh
    public string ChannelTypeName { get; set; } = "";         // Mst_ChannelType.cs:12 — Tên loại kênh
    public string FlagActive { get; set; } = "1";             // Mst_ChannelType.cs:13
    public string? LogLUDTimeUTC { get; set; }                // Mst_ChannelType.cs:14
    public string? LogLUBy { get; set; }                      // Mst_ChannelType.cs:15
    public string? CategoryGroup { get; set; } // Nhóm kênh tương tác
    public int SlaFirstResponseMin { get; set; } = 15; // SLA phản hồi đầu (phút)
    public bool SupportsAttachment { get; set; } = true; // Hỗ trợ tệp đính kèm
    public string? WebhookEndpoint { get; set; } // Endpoint Webhook đồng bộ
    public string? Description { get; set; } // Mô tả kênh tiếp nhận

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Cấu hình định dạng cột hiển thị bảng. Port 1:1 <c>Mst_ColumnConfig.cs</c> &amp; <c>TblMst_ColumnConfig</c>.
/// </summary>
public class MstColumnConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoId { get; set; }                          // Mst_ColumnConfig.cs:11
    public string? SrcOrgID { get; set; }                     // Mst_ColumnConfig.cs:12 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Mst_ColumnConfig.cs:13
    public string? ColumnConfigGrpCode { get; set; }          // Mst_ColumnConfig.cs:14 — Nhóm cột
    public string TableName { get; set; } = "";               // Mst_ColumnConfig.cs:15
    public string ColumnName { get; set; } = "";              // Mst_ColumnConfig.cs:16
    public string? ColumnFormat { get; set; }                 // Mst_ColumnConfig.cs:17
    public string? ColumnDesc { get; set; }                   // Mst_ColumnConfig.cs:18
    public string FlagActive { get; set; } = "1";             // Mst_ColumnConfig.cs:19
    public string? LogLUDTimeUTC { get; set; }                // Mst_ColumnConfig.cs:20
    public string? LogLUBy { get; set; }                      // Mst_ColumnConfig.cs:21
}

/// <summary>
/// Đặc tả cột động khách hàng (MasterData). Port 1:1 <c>MD_MetaColGroupSpec.cs</c> &amp; <c>Tbl_MD_MetaColGroupSpec</c>.
/// </summary>
public class MdMetaColGroupSpec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // MD_MetaColGroupSpec.cs:11 (OrgID -> SrcOrgID)
    public string ColGrpCodeSys { get; set; } = "";           // MD_MetaColGroupSpec.cs:12
    public string ColCodeSys { get; set; } = "";              // MD_MetaColGroupSpec.cs:13
    public string? NetworkID { get; set; }                    // MD_MetaColGroupSpec.cs:14
    public string? ColOperatorType { get; set; }              // MD_MetaColGroupSpec.cs:15
    public int OrderIdx { get; set; }                         // MD_MetaColGroupSpec.cs:16
    public string? JsonRenderParams { get; set; }             // MD_MetaColGroupSpec.cs:17
    public string? JsonListOption { get; set; }               // MD_MetaColGroupSpec.cs:18
    public bool FlagIsNotNull { get; set; }                   // MD_MetaColGroupSpec.cs:19
    public bool FlagIsCheckDuplicate { get; set; }            // MD_MetaColGroupSpec.cs:20
    public bool FlagIsQuery { get; set; }                     // MD_MetaColGroupSpec.cs:21
    public string FlagActive { get; set; } = "1";             // MD_MetaColGroupSpec.cs:22
    public string? LogLUDTimeUTC { get; set; }                // MD_MetaColGroupSpec.cs:23
    public string? LogLUBy { get; set; }                      // MD_MetaColGroupSpec.cs:24
    public string? ColCode { get; set; }                      // MD_MetaColGroupSpec.cs:26
    public string? ColCaption { get; set; }                   // MD_MetaColGroupSpec.cs:27
    public string? ColDataType { get; set; }                  // MD_MetaColGroupSpec.cs:28
    public bool FlagIsColDynamic { get; set; }                // MD_MetaColGroupSpec.cs:29
    public string? SqlOperatorType { get; set; }              // MD_MetaColGroupSpec.cs:31
    public string? mdmc_JsonListOption { get; set; }          // MD_MetaColGroupSpec.cs:33
}
