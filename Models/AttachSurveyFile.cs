using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 7: Cpn_SurveyTicketCustomField / Cpn_SurveyTicketETAttachFile / Biz_AttachFile / FileSv_File):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_SurveyTicketCustomField.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_SurveyTicketETAttachFile.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Biz_AttachFile.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/FileServer/FileSv_File.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs & Error.FileServer.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.FileServer.cs.</summary>
public static class AttachSurveyFileErr
{
    public const string Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode";
    public const string Cpn_SurveyTicket_Save_Cpn_SurveyTicketCustomFieldTblNotFound = "ErridnSkyCS.Cpn_SurveyTicket_Save_Cpn_SurveyTicketCustomFieldTblNotFound";
    public const string Cpn_SurveyTicket_Save_Cpn_SurveyTicketCustomFieldTblInvalid = "ErridnSkyCS.Cpn_SurveyTicket_Save_Cpn_SurveyTicketCustomFieldTblInvalid";
    public const string Cpn_SurveyTicket_Save_Cpn_SurveyTicketETAttachFileTblNotFound = "ErridnSkyCS.Cpn_SurveyTicket_Save_Cpn_SurveyTicketETAttachFileTblNotFound";
    public const string Cpn_SurveyTicket_Save_InvalidFileName = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidFileName";
    public const string Cpn_SurveyTicket_Save_InvalidFilePath = "ErridnSkyCS.Cpn_SurveyTicket_Save_InvalidFilePath";

    public const string Biz_AttachFile_GetByFileMD5Hash = "ErridnSkyCS.Biz_AttachFile_GetByFileMD5Hash";
    public const string Biz_AttachFile_GetByFileMD5Hash_Input_BizAttachFileTblNotFound = "ErridnSkyCS.Biz_AttachFile_GetByFileMD5Hash_Input_BizAttachFileTblNotFound";

    public const string FileSv_File_CheckDB_FileNotFound = "ErridNFileServer.FileSv_File_CheckDB_FileNotFound";
    public const string FileSv_File_CheckDB_FileExist = "ErridNFileServer.FileSv_File_CheckDB_FileExist";
    public const string FileSv_File_Create_InvalidFileId = "ErridNFileServer.FileSv_File_Create_InvalidFileId";
    public const string FileSv_File_Create_InvalidFileFullName = "ErridNFileServer.FileSv_File_Create_InvalidFileFullName";
    public const string FileSv_File_Create_InvalidFileType = "ErridNFileServer.FileSv_File_Create_InvalidFileType";
    public const string FileSv_File_Update = "ErridNFileServer.FileSv_File_Update";
    public const string FileSv_File_Delete = "ErridNFileServer.FileSv_File_Delete";
}

/// <summary>
/// Trường tùy chỉnh trong chiến dịch khảo sát eTicket. Port 1:1 <c>Cpn_SurveyTicketCustomField.cs</c>.
/// </summary>
public class CpnSurveyTicketCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CpnSvTicketCode { get; set; } = "";         // Cpn_SurveyTicketCustomField.cs:11
    public string ColCode { get; set; } = "";                 // Cpn_SurveyTicketCustomField.cs:12
    public string? NetworkID { get; set; }                    // Cpn_SurveyTicketCustomField.cs:13
    public string? ColDataType { get; set; } = "TEXT";        // Cpn_SurveyTicketCustomField.cs:14
    public string ColCaption { get; set; } = "";              // Cpn_SurveyTicketCustomField.cs:15
    public string? JsonListOption { get; set; }               // Cpn_SurveyTicketCustomField.cs:16
    public int OrderIdx { get; set; }                         // Cpn_SurveyTicketCustomField.cs:17
    public bool FlagIsColDynamic { get; set; } = true;        // Cpn_SurveyTicketCustomField.cs:18
    public bool FlagIsNotNull { get; set; }                   // Cpn_SurveyTicketCustomField.cs:19
    public bool FlagActive { get; set; } = true;              // Cpn_SurveyTicketCustomField.cs:20
    public string? DTimeUsed { get; set; }                    // Cpn_SurveyTicketCustomField.cs:21
    public string? LogLUDTimeUTC { get; set; }                // Cpn_SurveyTicketCustomField.cs:22
    public string? LogLUBy { get; set; }                      // Cpn_SurveyTicketCustomField.cs:23
}

/// <summary>
/// File đính kèm của chiến dịch khảo sát eTicket. Port 1:1 <c>Cpn_SurveyTicketETAttachFile.cs</c>.
/// </summary>
public class CpnSurveyTicketETAttachFile : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CpnSvTicketCode { get; set; } = "";         // Cpn_SurveyTicketETAttachFile.cs:11
    public int Idx { get; set; }                              // Cpn_SurveyTicketETAttachFile.cs:12
    public string? NetworkID { get; set; }                    // Cpn_SurveyTicketETAttachFile.cs:13
    public string? SrcOrgID { get; set; }                     // Cpn_SurveyTicketETAttachFile.cs:14 (OrgID -> SrcOrgID)
    public string FileName { get; set; } = "";                // Cpn_SurveyTicketETAttachFile.cs:15
    public string FilePath { get; set; } = "";                // Cpn_SurveyTicketETAttachFile.cs:16
    public string? FileType { get; set; }                     // Cpn_SurveyTicketETAttachFile.cs:17
    public long FileSize { get; set; }                        // Cpn_SurveyTicketETAttachFile.cs:18
    public string? FileMD5Hash { get; set; }                  // Cpn_SurveyTicketETAttachFile.cs:19
    public string? LogLUDTimeUTC { get; set; }                // Cpn_SurveyTicketETAttachFile.cs:20
    public string? LogLUBy { get; set; }                      // Cpn_SurveyTicketETAttachFile.cs:21
}

/// <summary>
/// File đính kèm gắn nghiệp vụ SkyCS (eTicket / KB_Post). Port 1:1 <c>Biz_AttachFile.cs</c>.
/// </summary>
public class BizAttachFile : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string FileName { get; set; } = "";                // Biz_AttachFile.cs:11
    public string FileMD5Hash { get; set; } = "";             // Biz_AttachFile.cs:12 — Định danh MD5 của file
    public string FilePath { get; set; } = "";                // Biz_AttachFile.cs:13
    public string? UploadDTime { get; set; }                  // Biz_AttachFile.cs:14
    public string BizAttachType { get; set; } = "ATTICKET";   // Biz_AttachFile.cs:15 — ATTICKET / ATPOST
    public string BizAttachCode { get; set; } = "";           // Biz_AttachFile.cs:16 — Mã nghiệp vụ
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Metadata file lưu trữ trên FileServer. Port 1:1 <c>FileSv_File.cs</c>.
/// </summary>
public class FileSvFile : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string FileId { get; set; } = "";                  // FileSv_File.cs:12
    public string? NodeID { get; set; }                       // FileSv_File.cs:13
    public string? NetworkID { get; set; }                    // FileSv_File.cs:14
    public string? SolutionCode { get; set; }                 // FileSv_File.cs:16
    public string? FileUrlLocal { get; set; }                 // FileSv_File.cs:18
    public string? FileUrlFS { get; set; }                    // FileSv_File.cs:19
    public string FileFullName { get; set; } = "";            // FileSv_File.cs:20
    public string FileType { get; set; } = "";                // FileSv_File.cs:21
    public long FileSize { get; set; }                        // FileSv_File.cs:22
    public string? FileContent { get; set; }                  // FileSv_File.cs:23
    public string? RefNo { get; set; }                        // FileSv_File.cs:24
    public string? RefType { get; set; }                      // FileSv_File.cs:25
    public string? FileIdDelete { get; set; }                 // FileSv_File.cs:27
    public string? CreateDTimeUTC { get; set; }               // FileSv_File.cs:29
    public string? CreateBy { get; set; }                     // FileSv_File.cs:31
    public string? LUDTimeUTC { get; set; }                   // FileSv_File.cs:33
    public string? LUBy { get; set; }                         // FileSv_File.cs:35
    public string? UpdDTimeUTC { get; set; }                  // FileSv_File.cs:37
    public string? UpdBy { get; set; }                        // FileSv_File.cs:39
    public string? DeleteDTimeUTC { get; set; }               // FileSv_File.cs:41
    public string? DeleteBy { get; set; }                     // FileSv_File.cs:43
    public bool FlagIsDeleted { get; set; }                   // FileSv_File.cs:45
    public bool FlagIsRecycle { get; set; }                   // FileSv_File.cs:47
    public string? LogLUDTimeUTC { get; set; }                // FileSv_File.cs:49
    public string? LogLUBy { get; set; }                      // FileSv_File.cs:51
    public string? FileUrl { get; set; }                      // FileSv_File.cs:52
    public int Idx { get; set; }                              // FileSv_File.cs:53
    public string? FileMD5Hash { get; set; }                  // FileSv_File.cs:54
}
