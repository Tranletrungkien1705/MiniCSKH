namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 3 — Cụm 3: Quản lý Kiến thức / Knowledge Base):
//   - 13.ClientGate/V20/idn.SkyCS.WebAPI/Controllers/KbController.cs
//   - Error.idN.SkyCS.Master.cs:L200 (ErrCode.Kb_PostNotFound)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số chuyên mục mặc định Knowledge Base (KB_Post).</summary>
public static class KbPostConst
{
    public static readonly (string Code, string Name)[] DefaultCategories =
    [
        ("HOA_DON", "Hóa đơn điện tử"),
        ("CHINH_SACH", "Chính sách & Bảo hành"),
        ("VAN_CHUYEN", "Vận chuyển & Giao nhận"),
        ("KY_THUAT", "Hướng dẫn kỹ thuật"),
        ("CHUNG", "Kiến thức chung")
    ];
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L200 & KbController.cs:L65.</summary>
public static class KbPostErr
{
    public const string Kb_PostNotFound = "ErridnSkyCS.Kb_PostNotFound";
    public const string Kb_EmptyTitle = "ErridnSkyCS.Kb_EmptyTitle";
    public const string Kb_TitleTooLong = "ErridnSkyCS.Kb_TitleTooLong";
    public const string Kb_DuplicatePostId = "ErridnSkyCS.Kb_DuplicatePostId";
    public const string InvalidInput = "ErridnSkyCS.Kb_InvalidInput";
}

/// <summary>
/// Bài viết Knowledge Base. Port 1:1 <c>KbController.cs</c> — bảng <c>KB_Post</c>.
/// </summary>
public class KbPost : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string PostId { get; set; } = "";                   // KbController.cs:15 — Mã bài viết (PK nghiệp vụ, tối đa 50)
    public string Title { get; set; } = "";                    // KbController.cs:16 — Tiêu đề (bắt buộc, tối đa 250)
    public string? Summary { get; set; }                       // KbController.cs:17 — Tóm tắt (tối đa 500)
    public string Content { get; set; } = "";                  // KbController.cs:18 — Nội dung chi tiết
    public string CategoryCode { get; set; } = "CHUNG";        // KbController.cs:20 — Mã chuyên mục (tối đa 50)
    public bool IsPublished { get; set; } = true;              // KbController.cs:22 — Trạng thái xuất bản (1/0)
    public int ViewCount { get; set; }                         // Lượt xem hỗ trợ agent

    public string? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
