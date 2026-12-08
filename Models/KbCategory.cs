namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 5: KB_Category / KB_PostCategory / KB_PostShareType):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/KB_Category.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/KB_PostCategory.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/KB_PostShareType.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (KB_Category_*, KB_Post_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (KB_Category_*, KB_Post_*).</summary>
public static class KbCategoryErr
{
    public const string KB_Category_CheckDB_CategoryCodeNotFound = "ErridnSkyCS.KB_Category_CheckDB_CategoryCodeNotFound";
    public const string KB_Category_CheckDB_CategoryCodeExist = "ErridnSkyCS.KB_Category_CheckDB_CategoryCodeExist";
    public const string KB_Category_Create_InvalidCategoryCode = "ErridnSkyCS.KB_Category_Create_InvalidCategoryCode";
    public const string KB_Category_Create_InvalidCategoryName = "ErridnSkyCS.KB_Category_Create_InvalidCategoryName";
    public const string KB_Category_Create_InvalidInput = "ErridnSkyCS.KB_Category_Create_InvalidInput";
    public const string KB_Category_Update_InvalidCategoryName = "ErridnSkyCS.KB_Category_Update_InvalidCategoryName";
    public const string KB_Category_Update_InvalidCategoryParentCode = "ErridnSkyCS.KB_Category_Update_InvalidCategoryParentCode";
    public const string KB_Category_Update_InvalidInput = "ErridnSkyCS.KB_Category_Update_InvalidInput";
    public const string KB_Category_Delete_InvalidInput = "ErridnSkyCS.KB_Category_Delete_InvalidInput";
    public const string KB_Category_Save_CateShareTypeInvalid = "ErridnSkyCS.KB_Category_Save_CateShareTypeInvalid";
    public const string KB_Post_Save_Input_KB_PostCategoryTblNotFound = "ErridnSkyCS.KB_Post_Save_Input_KB_PostCategoryTblNotFound";
    public const string KB_Post_Save_Input_KB_PostShareTypeTblInvalid = "ErridnSkyCS.KB_Post_Save_Input_KB_PostShareTypeTblInvalid";
}

/// <summary>
/// Danh mục Knowledge Base. Port 1:1 <c>KB_Category.cs</c> &amp; <c>TblKB_Category</c> (Const.Main.cs:4913).
/// </summary>
public class KbCategory : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string CategoryCode { get; set; } = "";            // KB_Category.cs:11
    public string? OrgID { get; set; }                        // KB_Category.cs:12 -> SrcOrgID
    public string? CategoryParentCode { get; set; }           // KB_Category.cs:13
    public string? NetworkID { get; set; }                    // KB_Category.cs:14
    public string CategoryName { get; set; } = "";            // KB_Category.cs:15
    public string? CategoryDesc { get; set; }                 // KB_Category.cs:16
    public string? Slug { get; set; }                         // KB_Category.cs:17
    public string FlagActive { get; set; } = "1";             // KB_Category.cs:18
    public string? CreateDTimeUTC { get; set; }               // KB_Category.cs:19
    public string? CreateBy { get; set; }                     // KB_Category.cs:20
    public string? LogLUDTimeUTC { get; set; }                // KB_Category.cs:21
    public string? LogLUBy { get; set; }                      // KB_Category.cs:22
    public string? CateShareType { get; set; }                // KB_Category.cs:28

    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Ánh xạ Bài viết KB ↔ Danh mục. Port 1:1 <c>KB_PostCategory.cs</c> &amp; <c>TblKB_PostCategory</c> (Const.Main.cs:4582).
/// </summary>
public class KbPostCategory : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string PostCode { get; set; } = "";                // KB_PostCategory.cs:11
    public string? OrgID { get; set; }                        // KB_PostCategory.cs:12 -> SrcOrgID
    public string CategoryCode { get; set; } = "";            // KB_PostCategory.cs:13
    public string? NetworkID { get; set; }                    // KB_PostCategory.cs:14
    public string? LogLUDTimeUTC { get; set; }                // KB_PostCategory.cs:15
    public string? LogLUBy { get; set; }                      // KB_PostCategory.cs:16
    public string? kbc_CategoryName { get; set; }             // KB_PostCategory.cs:17
    public string? PostTitle { get; set; } // Tiêu đề bài viết KB
    public int OrderIdx { get; set; } = 1; // Thứ tự hiển thị
    public bool IsPrimary { get; set; } = true; // Danh mục chính
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>
/// Phân quyền chia sẻ bài viết KB. Port 1:1 <c>KB_PostShareType.cs</c> &amp; <c>TblKB_PostShareType</c> (Const.Main.cs:4601).
/// </summary>
public class KbPostShareType : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string PostCode { get; set; } = "";                // KB_PostShareType.cs:11
    public string? OrgID { get; set; }                        // KB_PostShareType.cs:12 -> SrcOrgID
    public string CateShareType { get; set; } = "PUBLIC";     // KB_PostShareType.cs:13 (PUBLIC / INTERNAL / PARTNER)
    public string? NetworkID { get; set; }                    // KB_PostShareType.cs:14
    public string? Remark { get; set; }                       // KB_PostShareType.cs:15
    public string? LogLUDTimeUTC { get; set; }                // KB_PostShareType.cs:16
    public string? LogLUBy { get; set; }                      // KB_PostShareType.cs:17
    public string? PostTitle { get; set; } // Tiêu đề bài viết
    public string? VisibilityScope { get; set; } // Phạm vi hiển thị
    public string? TargetDepartments { get; set; } // Phòng ban áp dụng
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}
