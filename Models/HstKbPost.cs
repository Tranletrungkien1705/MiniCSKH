using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 5: Hst_KBPost / Hst_KBPostCategory / Hst_KBPostTag):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Hst_KBPost.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Hst_KBPostCategory.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Hst_KBPostTag.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Hst_KBPost_*, KB_Post_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Hst_KBPost_*, KB_Post_*).</summary>
public static class HstKbPostErr
{
    public const string Hst_KBPost_Get = "ErridnSkyCS.Hst_KBPost_Get";
    public const string KB_Post_CheckDB_PostCodeNotFound = "ErridnSkyCS.KB_Post_CheckDB_PostCodeNotFound";
    public const string KB_Post_Save_InvalidPostCode = "ErridnSkyCS.KB_Post_Save_InvalidPostCode";
    public const string KB_Post_Save_InvalidPostName = "ErridnSkyCS.KB_Post_Save_InvalidPostName";
    public const string KB_Post_Save_Input_KB_PostCategoryTblNotFound = "ErridnSkyCS.KB_Post_Save_Input_KB_PostCategoryTblNotFound";
    public const string KB_Post_Save_Input_KB_PostTagTblNotFound = "ErridnSkyCS.KB_Post_Save_Input_KB_PostTagTblNotFound";
    public const string KB_Post_Create_InvalidInput = "ErridnSkyCS.KB_Post_Create_InvalidInput";
    public const string KB_Post_Update_InvalidInput = "ErridnSkyCS.KB_Post_Update_InvalidInput";
    public const string KB_Post_Delete_InvalidInput = "ErridnSkyCS.KB_Post_Delete_InvalidInput";
}

/// <summary>
/// Lịch sử phiên bản bài viết Knowledge Base. Port 1:1 <c>Hst_KBPost.cs</c> &amp; <c>TblHst_KBPost</c>.
/// </summary>
public class HstKbPost : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string HstPostNo { get; set; } = "";               // Hst_KBPost.cs:11 — Mã lịch sử bài viết
    public string PostCode { get; set; } = "";                // Hst_KBPost.cs:12 — Mã bài viết
    public string? SrcOrgID { get; set; }                     // Hst_KBPost.cs:13 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Hst_KBPost.cs:14
    public string Title { get; set; } = "";                   // Hst_KBPost.cs:15 — Tiêu đề
    public string? Detail { get; set; }                       // Hst_KBPost.cs:16 — Nội dung HTML
    public string? DetailText { get; set; }                   // Hst_KBPost.cs:17 — Nội dung text thuần
    public string? Synopsis { get; set; }                     // Hst_KBPost.cs:18 — Tóm tắt nội dung
    public string? PostStatus { get; set; } = "PUBLISHED";    // Hst_KBPost.cs:19 — Trạng thái bài viết
    public string? ShareType { get; set; } = "PUBLIC";        // Hst_KBPost.cs:20 — Kiểu chia sẻ
    public bool FlagEdit { get; set; }                        // Hst_KBPost.cs:21 — Cờ cần chỉnh sửa
    public bool FlagShare { get; set; }                       // Hst_KBPost.cs:22 — Cờ chia sẻ
    public int TotalView { get; set; }                        // Hst_KBPost.cs:23 — Tổng lượt xem
    public string? LastViewDTimeUTC { get; set; }             // Hst_KBPost.cs:24
    public string? CreateDTimeUTC { get; set; }               // Hst_KBPost.cs:25
    public string? CreateBy { get; set; }                     // Hst_KBPost.cs:26
    public string? su_UserName { get; set; }                  // Hst_KBPost.cs:27 — Tên user tạo bài
    public string? LogLUDTimeUTC { get; set; }                // Hst_KBPost.cs:28
    public string? LogLUBy { get; set; }                      // Hst_KBPost.cs:29
    public string? kbc_CategoryCode { get; set; }             // Hst_KBPost.cs:30 — List mã danh mục
    public string? kbc_CategoryName { get; set; }             // Hst_KBPost.cs:31 — List tên danh mục
    public string? EffectiveDateFrom { get; set; }            // Hst_KBPost.cs:32
    public string? EffectiveDateTo { get; set; }              // Hst_KBPost.cs:33
    public string? PublishDTime { get; set; }                 // Hst_KBPost.cs:34
    public string? HstActionType { get; set; } = "CREATE";    // Hst_KBPost.cs:35 — CREATE / UPDATE
    public string? HstDTimeUTC { get; set; }                  // Hst_KBPost.cs:36 — Thời điểm lưu lịch sử
    public string? HstBy { get; set; }                        // Hst_KBPost.cs:37 — User lưu lịch sử
}

/// <summary>
/// Lịch sử danh mục gắn với phiên bản bài viết KB. Port 1:1 <c>Hst_KBPostCategory.cs</c>.
/// </summary>
public class HstKbPostCategory : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string HstPostNo { get; set; } = "";               // Hst_KBPostCategory.cs:11
    public string CategoryCode { get; set; } = "";            // Hst_KBPostCategory.cs:12
    public string PostCode { get; set; } = "";                // Hst_KBPostCategory.cs:13
    public string? SrcOrgID { get; set; }                     // Hst_KBPostCategory.cs:14 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Hst_KBPostCategory.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Hst_KBPostCategory.cs:16
    public string? LogLUBy { get; set; }                      // Hst_KBPostCategory.cs:17
    public string? kbc_CategoryName { get; set; }             // Hst_KBPostCategory.cs:18
}

/// <summary>
/// Lịch sử Tag gắn với phiên bản bài viết KB. Port 1:1 <c>Hst_KBPostTag.cs</c>.
/// </summary>
public class HstKbPostTag : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string HstPostNo { get; set; } = "";               // Hst_KBPostTag.cs:11
    public string TagID { get; set; } = "";                   // Hst_KBPostTag.cs:12
    public string PostCode { get; set; } = "";                // Hst_KBPostTag.cs:13
    public string? SrcOrgID { get; set; }                     // Hst_KBPostTag.cs:14 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Hst_KBPostTag.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Hst_KBPostTag.cs:16
    public string? LogLUBy { get; set; }                      // Hst_KBPostTag.cs:17
    public string? mt_TagName { get; set; }                   // Hst_KBPostTag.cs:18
}
