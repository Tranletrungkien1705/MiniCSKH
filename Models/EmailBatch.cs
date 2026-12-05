using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 4: Email_BatchSendEmail / Email_BatchSendEmailTo / Email_BatchSendEmailBCC):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Email_BatchSendEmail.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Email_BatchSendEmailTo.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Email_BatchSendEmailBCC.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVAN.Cloud.cs (Email_BatchSendEmail_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.TVAN.Cloud.cs (Email_BatchSendEmail_*).</summary>
public static class EmailBatchErr
{
    public const string Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound = "ErridnSkyCS.Email_BatchSendEmail_CheckDB_BatchSendEmailNotFound";
    public const string Email_BatchSendEmail_CheckDB_BatchSendEmailExist = "ErridnSkyCS.Email_BatchSendEmail_CheckDB_BatchSendEmailExist";
    public const string Email_BatchSendEmail_CheckDB_StatusNotMatched = "ErridnSkyCS.Email_BatchSendEmail_CheckDB_StatusNotMatched";
    public const string Email_BatchSendEmail_Send = "ErridnSkyCS.Email_BatchSendEmail_Send";
    public const string Email_BatchSendEmail_SaveAndSend = "ErridnSkyCS.Email_BatchSendEmail_SaveAndSend";
    public const string Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailToTblNotFound = "ErridnSkyCS.Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailToTblNotFound";
    public const string Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailToTblInvalid = "ErridnSkyCS.Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailToTblInvalid";
    public const string Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailBCCTblNotFound = "ErridnSkyCS.Email_BatchSendEmail_SaveX_Input_Email_BatchSendEmailBCCTblNotFound";
}

/// <summary>
/// Lô gửi Email hàng loạt. Port 1:1 <c>Email_BatchSendEmail.cs</c>.
/// </summary>
public class EmailBatchSendEmail : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BatchCode { get; set; } = "";               // Mã lô email (PK nghiệp vụ liên kết To/BCC)
    public string Subject { get; set; } = "";                 // Email_BatchSendEmail.cs:11 — Tiêu đề email
    public string? BodyText { get; set; }                     // Email_BatchSendEmail.cs:13 — Nội dung text thuần
    public string? BodyHTML { get; set; }                     // Email_BatchSendEmail.cs:15 — Nội dung HTML
    public string Status { get; set; } = "PENDING";           // PENDING / SENT
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Người nhận chính (To) trong lô Email hàng loạt. Port 1:1 <c>Email_BatchSendEmailTo.cs</c>.
/// </summary>
public class EmailBatchSendEmailTo : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BatchCode { get; set; } = "";               // Mã lô email
    public string EmailCode { get; set; } = "";               // Email_BatchSendEmailTo.cs:11 — Địa chỉ email nhận
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Người nhận ẩn danh (BCC) trong lô Email hàng loạt. Port 1:1 <c>Email_BatchSendEmailBCC.cs</c>.
/// </summary>
public class EmailBatchSendEmailBcc : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string BatchCode { get; set; } = "";               // Mã lô email
    public string EmailCode { get; set; } = "";               // Email_BatchSendEmailBCC.cs:11 — Địa chỉ email BCC
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}
