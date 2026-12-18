namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 3 — Cụm 1: Quản trị Khách hàng 360°):
//   - 11.BackEnd/V10/05.Refs.Biz/Biz/idn.igoss_v1/idn.igoss.web/Controllers/CustomerController.cs
//   - Error.idN.SkyCS.Master.cs:L45, L102-103 (ErrCode.Customer_NotFound, Customer_Existed)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số trạng thái khách hàng Mst_Customer.</summary>
public static class MstCustomerConst
{
    public const int STATUS_INACTIVE = 0;
    public const int STATUS_ACTIVE = 1;

    public static readonly int[] ValidStatuses = [STATUS_INACTIVE, STATUS_ACTIVE];

    public static string StatusName(int status) => status switch
    {
        STATUS_ACTIVE => "Hoạt động",
        STATUS_INACTIVE => "Ngưng hoạt động",
        _ => $"Khác ({status})"
    };
}

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L45, L102-103 & CustomerController.cs:L88.</summary>
public static class MstCustomerErr
{
    public const string Customer_NotFound = "ErridnSkyCS.Customer_NotFound";
    public const string Customer_Existed = "ErridnSkyCS.Customer_Existed";
    public const string Customer_EmptyCode = "ErridnSkyCS.Customer_EmptyCode";
    public const string Customer_EmptyName = "ErridnSkyCS.Customer_EmptyName";
    public const string Customer_InvalidPhone = "ErridnSkyCS.Customer_InvalidPhone";
    public const string Customer_InvalidEmail = "ErridnSkyCS.Customer_InvalidEmail";
    public const string Customer_InvalidStatus = "ErridnSkyCS.Customer_InvalidStatus";
    public const string InvalidInput = "ErridnSkyCS.Customer_InvalidInput";
}

/// <summary>
/// Khách hàng trung tâm (Customer 360°). Port 1:1 <c>CustomerController.cs</c> — bảng <c>Mst_Customer</c>.
/// Khóa nghiệp vụ <c>CustomerCode</c> duy nhất trong mỗi Org (<c>IOrgOwned</c>).
/// </summary>
public class MstCustomer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string CustomerCode { get; set; } = "";             // CustomerController.cs:12 — Mã KH (duy nhất theo Org, tối đa 50)
    public string CustomerName { get; set; } = "";             // CustomerController.cs:13 — Tên khách hàng (tối đa 250)
    public string? Phone { get; set; }                         // CustomerController.cs:14 — Số điện thoại (tối đa 50)
    public string? Email { get; set; }                         // CustomerController.cs:15 — Email (tối đa 150)
    public string? Address { get; set; }                       // CustomerController.cs:16 — Địa chỉ (tối đa 500)
    public int Status { get; set; } = MstCustomerConst.STATUS_ACTIVE; // CustomerController.cs:18 — Trạng thái (1=Hoạt động, 0=Ngưng)

    public string? CreatedBy { get; set; }                     // CustomerController.cs:20 — Người tạo
    public DateTime CreatedDate { get; set; } = DateTime.Now;  // CustomerController.cs:21 — Ngày tạo
    public string? ModifiedBy { get; set; }                    // CustomerController.cs:23 — Người sửa cuối
    public DateTime? ModifiedDate { get; set; }                // CustomerController.cs:25 — Ngày sửa cuối

    public string StatusText => MstCustomerConst.StatusName(Status);
}

/// <summary>
/// Nhật ký kiểm toán gộp hồ sơ Khách hàng 360° (lưu trạng thái trước/sau và thống kê relink FK).
/// </summary>
public class MergeAuditRecord : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int WinnerId { get; set; }
    public string WinnerCode { get; set; } = "";
    public int LoserId { get; set; }
    public string LoserCode { get; set; } = "";
    public string MergedFieldsJson { get; set; } = "{}";
    public string RelinkSummaryJson { get; set; } = "{}";
    public string BeforeJson { get; set; } = "{}";
    public string AfterJson { get; set; } = "{}";
    public string? Note { get; set; }
    public string MergedBy { get; set; } = "system";
    public DateTime MergedAtUtc { get; set; } = DateTime.UtcNow;
}
