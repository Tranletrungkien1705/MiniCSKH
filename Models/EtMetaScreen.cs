namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 8: ET_MetaScreenTemplate / ET_MetaColGroup / ET_MetaColGroupSpec):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_MetaScreenTemplate.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_MetaColGroup.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/ET_MetaColGroupSpec.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (ET_MetaScreenTemplate_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (ET_MetaScreenTemplate_*).</summary>
public static class EtMetaScreenErr
{
    public const string ET_MetaScreenTemplate_Get = "ErridnSkyCS.ET_MetaScreenTemplate_Get";
    public const string ET_MetaScreenTemplate_Save_InvalidScrTplCodeSysCode = "ErridnSkyCS.ET_MetaScreenTemplate_Save_InvalidScrTplCodeSysCode";
    public const string ET_MetaScreenTemplate_Save_InvalidScrTplCode = "ErridnSkyCS.ET_MetaScreenTemplate_Save_InvalidScrTplCode";
    public const string ET_MetaScreenTemplate_Save_InvalidScrTplName = "ErridnSkyCS.ET_MetaScreenTemplate_Save_InvalidScrTplName";
    public const string ET_MetaScreenTemplate_Save_InvalidColGrpName = "ErridnSkyCS.ET_MetaScreenTemplate_Save_InvalidColGrpName";
    public const string ET_MetaScreenTemplate_Save_InvalidOrderIdx = "ErridnSkyCS.ET_MetaScreenTemplate_Save_InvalidOrderIdx";
    public const string ET_MetaScreenTemplate_Save_ScrTplCodeSysCodeIsUsed = "ErridnSkyCS.ET_MetaScreenTemplate_Save_ScrTplCodeSysCodeIsUsed";
    public const string ET_MetaScreenTemplate_Create_InvalidInput = "ErridnSkyCS.ET_MetaScreenTemplate_Create_InvalidInput";
    public const string ET_MetaScreenTemplate_Update_InvalidInput = "ErridnSkyCS.ET_MetaScreenTemplate_Update_InvalidInput";
    public const string ET_MetaScreenTemplate_Delete_InvalidInput = "ErridnSkyCS.ET_MetaScreenTemplate_Delete_InvalidInput";
}

/// <summary>
/// Template màn hình động eTicket. Port 1:1 <c>ET_MetaScreenTemplate.cs</c>.
/// </summary>
public class EtMetaScreenTemplate : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // ET_MetaScreenTemplate.cs:11 -> SrcOrgID
    public string ETScrTplCodeSys { get; set; } = "";         // ET_MetaScreenTemplate.cs:12
    public string? NetworkID { get; set; }                    // ET_MetaScreenTemplate.cs:13
    public string ScrTplCode { get; set; } = "";              // ET_MetaScreenTemplate.cs:14
    public string ScrTplName { get; set; } = "";              // ET_MetaScreenTemplate.cs:15
    public bool FlagDefault { get; set; }                     // ET_MetaScreenTemplate.cs:16
    public string FlagActive { get; set; } = "1";             // ET_MetaScreenTemplate.cs:17
    public string? CreateDTimeUTC { get; set; }               // ET_MetaScreenTemplate.cs:18
    public string? CreateBy { get; set; }                     // ET_MetaScreenTemplate.cs:19
    public string? LogLUDTimeUTC { get; set; }                // ET_MetaScreenTemplate.cs:20
    public string? LogLUBy { get; set; }                      // ET_MetaScreenTemplate.cs:21

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Nhóm trường thông tin trong Template màn hình eTicket. Port 1:1 <c>ET_MetaColGroup.cs</c>.
/// </summary>
public class EtMetaColGroup : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // ET_MetaColGroup.cs:11 -> SrcOrgID
    public string ETScrTplCodeSys { get; set; } = "";         // ET_MetaColGroup.cs:12
    public string? NetworkID { get; set; }                    // ET_MetaColGroup.cs:13
    public string TicketColGrpCode { get; set; } = "";        // ET_MetaColGroup.cs:14
    public string ColGrpName { get; set; } = "";              // ET_MetaColGroup.cs:15
    public int OrderIdx { get; set; }                         // ET_MetaColGroup.cs:16
    public string? LogLUDTimeUTC { get; set; }                // ET_MetaColGroup.cs:17
    public string? LogLUBy { get; set; }                      // ET_MetaColGroup.cs:18
}

/// <summary>
/// Chi tiết trường động thuộc Nhóm trường trong Template eTicket. Port 1:1 <c>ET_MetaColGroupSpec.cs</c>.
/// </summary>
public class EtMetaColGroupSpec : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // ET_MetaColGroupSpec.cs:11 -> SrcOrgID
    public string ETScrTplCodeSys { get; set; } = "";         // ET_MetaColGroupSpec.cs:12
    public string TicketColGrpCode { get; set; } = "";        // ET_MetaColGroupSpec.cs:13
    public string TicketColCfgCodeSys { get; set; } = "";     // ET_MetaColGroupSpec.cs:14
    public string? NetworkID { get; set; }                    // ET_MetaColGroupSpec.cs:15
    public string? ColOperatorType { get; set; }              // ET_MetaColGroupSpec.cs:16
    public int OrderIdx { get; set; }                         // ET_MetaColGroupSpec.cs:17
    public int ColWidth { get; set; } = 6;                    // ET_MetaColGroupSpec.cs:18
    public string? JsonRenderParams { get; set; }             // ET_MetaColGroupSpec.cs:19
    public string? JsonListOption { get; set; }               // ET_MetaColGroupSpec.cs:20
    public bool FlagIsNotNull { get; set; }                   // ET_MetaColGroupSpec.cs:21
    public bool FlagIsCheckDuplicate { get; set; }            // ET_MetaColGroupSpec.cs:22
    public bool FlagIsQuery { get; set; }                     // ET_MetaColGroupSpec.cs:23
    public string? ColCode { get; set; }                      // ET_MetaColGroupSpec.cs:27
    public string? ColCaption { get; set; }                   // ET_MetaColGroupSpec.cs:28
    public string? ColDataType { get; set; }                  // ET_MetaColGroupSpec.cs:29
    public bool FlagIsColDynamic { get; set; }                // ET_MetaColGroupSpec.cs:31
    public string? LogLUDTimeUTC { get; set; }                // ET_MetaColGroupSpec.cs:24
    public string? LogLUBy { get; set; }                      // ET_MetaColGroupSpec.cs:25
}
