namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 4 — Cụm 1: Quản lý Nhãn/Tag):
//   - Error.idN.SkyCS.Master.cs:L1345-1363 (Mst_Tag_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số trạng thái và loại nhãn chuẩn Mst_Tag.</summary>
public static class MstTagConst
{
    public const int STATUS_INACTIVE = 0;
    public const int STATUS_ACTIVE = 1;

    public static readonly int[] ValidStatuses = [STATUS_INACTIVE, STATUS_ACTIVE];

    public static readonly (string Code, string Name)[] DefaultTypes =
    [
        ("GENERAL", "Dùng chung"),
        ("ETICKET", "Phiếu hỗ trợ (eTicket)"),
        ("CUSTOMER", "Khách hàng"),
        ("CONVERSATION", "Hội thoại"),
        ("KB", "Tri thức (KB)")
    ];

    public static readonly string[] DefaultColors =
        ["#6d28d9", "#2563eb", "#059669", "#d97706", "#dc2626", "#64748b"];

    public static string StatusName(int status) => status switch
    {
        STATUS_ACTIVE => "Hoạt động",
        STATUS_INACTIVE => "Ngưng hoạt động",
        _ => $"Khác ({status})"
    };
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L1345-1363.</summary>
public static class MstTagErr
{
    public const string Mst_Tag_CheckDB_TagIDNotFound = "ErridnSkyCS.Mst_Tag_CheckDB_TagIDNotFound";
    public const string Mst_Tag_CheckDB_TagIDExist = "ErridnSkyCS.Mst_Tag_CheckDB_TagIDExist";
    public const string Mst_Tag_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_Tag_CheckDB_FlagActiveNotMatched";
    public const string Mst_Tag_Create_InvalidTagID = "ErridnSkyCS.Mst_Tag_Create_InvalidTagID";
    public const string Mst_Tag_Create_InvalidTagName = "ErridnSkyCS.Mst_Tag_Create_InvalidTagName";
    public const string Mst_Tag_Create_InvalidInput = "ErridnSkyCS.Mst_Tag_Create_InvalidInput";
}

/// <summary>
/// Quản lý Nhãn/Tag phân loại nghiệp vụ CSKH. Port 1:1 <c>Mst_TagController.cs</c> — bảng <c>Mst_Tag</c>.
/// </summary>
public class MstTag : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string TagCode { get; set; } = "";                  // Mã nhãn (PK nghiệp vụ, varchar 50)
    public string TagName { get; set; } = "";                  // Tên nhãn (nvarchar 250)
    public string TagType { get; set; } = "GENERAL";           // Loại nhãn (varchar 50)
    public string Color { get; set; } = "#6d28d9";             // Màu hiển thị (varchar 50)
    public string? Desc { get; set; }                          // Mô tả nhãn (nvarchar 500)
    public int Status { get; set; } = MstTagConst.STATUS_ACTIVE; // Trạng thái (1=Hoạt động, 0=Ngưng)

    public string? CreatedBy { get; set; }                     // Người tạo
    public DateTime CreatedDate { get; set; } = DateTime.Now;  // Ngày tạo
    public string? ModifiedBy { get; set; }                    // Người sửa cuối
    public DateTime? ModifiedDate { get; set; }                // Ngày sửa cuối
    public string? NNTCode { get; set; }                       // Mã tổ chức/chi nhánh NNT (varchar 50)

    public string StatusText => MstTagConst.StatusName(Status);
}

/// <summary>Request DTO chuẩn SkyCS cho Mst_Tag.</summary>
public class RQ_Mst_Tag
{
    public MstTag? Mst_Tag { get; set; }
}

/// <summary>Response DTO chuẩn SkyCS cho Mst_Tag.</summary>
public class RT_Mst_Tag
{
    public List<MstTag> Lst_Mst_Tag { get; set; } = [];
}
