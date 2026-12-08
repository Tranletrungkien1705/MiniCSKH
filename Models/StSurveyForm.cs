namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 7: St_SurveyForm / Config_SurveyFormET / Sv_CallSurvey):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/St_SurveyForm.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Config_SurveyFormET.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Sv_CallSurvey.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (St_SurveyForm_*, StSurveyForm*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (St_SurveyForm_*, StSurveyForm*).</summary>
public static class StSurveyFormErr
{
    public const string St_SurveyForm_CheckDB_FrmSurveyNotFound = "ErridnSkyCS.St_SurveyForm_CheckDB_FrmSurveyNotFound";
    public const string St_SurveyForm_CheckDB_FrmSurveyExist = "ErridnSkyCS.St_SurveyForm_CheckDB_FrmSurveyExist";
    public const string St_SurveyForm_Save_InvalidFrmSurveyCode = "ErridnSkyCS.St_SurveyForm_Save_InvalidFrmSurveyCode";
    public const string St_SurveyForm_Save_InvalidFrmSurveyName = "ErridnSkyCS.St_SurveyForm_Save_InvalidFrmSurveyName";
    public const string St_SurveyForm_Save_FrmSurveyCodeUsed = "ErridnSkyCS.St_SurveyForm_Save_FrmSurveyCodeUsed";
    public const string St_SurveyForm_Save_FrmSurveyCodeNotFound = "ErridnSkyCS.St_SurveyForm_Save_FrmSurveyCodeNotFound";
    public const string StSurveyFormCreate_InvalidInput = "ErridnSkyCS.StSurveyFormCreate_InvalidInput";
    public const string StSurveyFormUpdate_InvalidInput = "ErridnSkyCS.StSurveyFormUpdate_InvalidInput";
}

/// <summary>
/// Mẫu khảo sát CSKH. Port 1:1 <c>St_SurveyForm.cs</c> &amp; <c>TblSt_SurveyForm</c> (Const.Main.cs:5580).
/// </summary>
public class StSurveyForm : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string FrmSurveyCode { get; set; } = "";           // St_SurveyForm.cs:11
    public string? OrgID { get; set; }                        // St_SurveyForm.cs:12 -> SrcOrgID
    public string? NetworkID { get; set; }                    // TblSt_SurveyForm.NetworkID
    public string FrmSurveyName { get; set; } = "";           // St_SurveyForm.cs:13
    public string? FrmSurveyDesc { get; set; }                // St_SurveyForm.cs:14
    public string? Remark { get; set; }                       // St_SurveyForm.cs:15
    public string? CreateDTimeUTC { get; set; }               // St_SurveyForm.cs:16
    public string? CreateBy { get; set; }                     // St_SurveyForm.cs:17
    public string? LUDTimeUTC { get; set; }                   // St_SurveyForm.cs:18
    public string? LUBy { get; set; }                         // St_SurveyForm.cs:19
    public string? DTimeUsed { get; set; }                    // St_SurveyForm.cs:20
    public string FlagActive { get; set; } = "1";             // St_SurveyForm.cs:21
    public string? LogLUDTimeUTC { get; set; }                // St_SurveyForm.cs:22
    public string? LogLUBy { get; set; }                      // St_SurveyForm.cs:23

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Cấu hình mẫu khảo sát gắn eTicket theo Org. Port 1:1 <c>Config_SurveyFormET.cs</c> &amp; <c>TblConfig_SurveyFormET</c>.
/// </summary>
public class ConfigSurveyFormET : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string? OrgID { get; set; }                        // Config_SurveyFormET.cs:11 -> SrcOrgID
    public string FrmSurveyCode { get; set; } = "";           // Config_SurveyFormET.cs:12
    public string? NetworkID { get; set; }                    // TblConfig_SurveyFormET.NetworkID
    public string? FrmSurveyName { get; set; }                // Config_SurveyFormET.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Config_SurveyFormET.cs:13
    public string? LogLUBy { get; set; }                      // Config_SurveyFormET.cs:14
    public string? FrmSurveyDesc { get; set; } // Mô tả mẫu khảo sát
    public string? TriggerStatus { get; set; } // Trạng thái kích hoạt
    public string? SendChannel { get; set; } // Kênh gửi khảo sát
    public int DelayMinutes { get; set; } = 5; // Độ trễ gửi (phút)
    public int ExpireHours { get; set; } = 72; // Hiệu lực liên kết (giờ)
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>
/// Khảo sát chất lượng cuộc gọi. Port 1:1 <c>Sv_CallSurvey.cs</c> &amp; <c>TblSv_CallSurvey</c> (Const.Main.cs:5717).
/// </summary>
public class SvCallSurvey : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string SurveyCode { get; set; } = "";              // Sv_CallSurvey.cs:11
    public string SurveyName { get; set; } = "";              // Sv_CallSurvey.cs:12
    public string? CallId { get; set; }                       // Sv_CallSurvey.cs:13
    public string? OrgIDCreate { get; set; }                  // Sv_CallSurvey.cs:14
    public string? AgentCodeCreate { get; set; }              // Sv_CallSurvey.cs:15
    public string? ETScrTplCodeSys { get; set; }              // Sv_CallSurvey.cs:16
    public string? OrgIDSurvey { get; set; }                  // Sv_CallSurvey.cs:17
    public string AgentCodeSurvey { get; set; } = "";         // Sv_CallSurvey.cs:18
    public string? AgentNameSurvey { get; set; }              // Sv_CallSurvey.cs:30
    public string? SurveyDate { get; set; }                   // Sv_CallSurvey.cs:19
    public string? JsonSurveyInfo { get; set; }               // Sv_CallSurvey.cs:20
    public string? CreateDTimeUTC { get; set; }               // Sv_CallSurvey.cs:21
    public string? CreateBy { get; set; }                     // Sv_CallSurvey.cs:22
    public string? SurveyDTimeUTC { get; set; }               // Sv_CallSurvey.cs:23
    public string? SurveyBy { get; set; }                     // Sv_CallSurvey.cs:24
    public string SurveyStatus { get; set; } = "PENDING";     // Sv_CallSurvey.cs:25 (PENDING / SURVEYED)
    public string? cc_StartDTime { get; set; }                // Sv_CallSurvey.cs:28
    public string? cc_RecFilePath { get; set; }               // Sv_CallSurvey.cs:29
    public string? LogLUDTimeUTC { get; set; }                // Sv_CallSurvey.cs:26
    public string? LogLUBy { get; set; }                      // Sv_CallSurvey.cs:27
}
