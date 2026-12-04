namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 4 — Cụm 2: Quản lý Phòng ban / Đơn vị):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_Department.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/RT_Mst_Department.cs
//   - Error.idN.SkyCS.Master.cs:L81-110 (Mst_Department_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng số trạng thái phòng ban chuẩn Mst_Department.</summary>
public static class MstDepartmentConst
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

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs:L81-110.</summary>
public static class MstDepartmentErr
{
    public const string Mst_Department_CheckDB_DepartmentCodeNotFound = "ErridnSkyCS.Mst_Department_CheckDB_DepartmentCodeNotFound";
    public const string Mst_Department_CheckDB_DepartmentCodeExist = "ErridnSkyCS.Mst_Department_CheckDB_DepartmentCodeExist";
    public const string Mst_Department_Create_InvalidOrgID = "ErridnSkyCS.Mst_Department_Create_InvalidOrgID";
    public const string Mst_Department_Create_InvalidInput = "ErridnSkyCS.Mst_Department_Create_InvalidInput";
    public const string Mst_Department_Update_InvalidDepartmentCodeParent = "ErridnSkyCS.Mst_Department_Update_InvalidDepartmentCodeParent";
    public const string Mst_Department_Update_InvalidDepartmentName = "ErridnSkyCS.Mst_Department_Update_InvalidDepartmentName";
    public const string Mst_Department_Update_InvalidInput = "ErridnSkyCS.Mst_Department_Update_InvalidInput";
    public const string Mst_Department_Delete_InvalidInput = "ErridnSkyCS.Mst_Department_Delete_InvalidInput";
    public const string Mst_Department_Delete_DepartmentCode_IsDepartmentCodeParent = "ErridnSkyCS.Mst_Department_Delete_DepartmentCode_IsDepartmentCodeParent";
    public const string Mst_Department_Delete_DepartmentCode_DtimeUsedExist = "ErridnSkyCS.Mst_Department_Delete_DepartmentCode_DtimeUsedExist";
}

/// <summary>
/// Phòng ban / Đơn vị CSKH. Port 1:1 <c>Mst_DepartmentController.cs</c> — bảng <c>Mst_Department</c>.
/// </summary>
public class MstDepartment : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string OrgCode { get; set; } = "ORG_DEFAULT";       // Mst_Department.cs:23 — Mã tổ chức (OrgID/OrgCode, varchar 50)
    public string DepartmentCode { get; set; } = "";           // Mst_Department.cs:10 — Mã phòng ban (PK nghiệp vụ, varchar 50)
    public string DepartmentName { get; set; } = "";           // Mst_Department.cs:25 — Tên phòng ban (nvarchar 250)
    public string? ParentCode { get; set; }                    // Mst_Department.cs:14 — Mã phòng ban cấp trên (DepartmentCodeParent, varchar 50)
    public string? Desc { get; set; }                          // Mst_Department.cs:26 — Mô tả phòng ban (DepartmentDesc, nvarchar 500)
    public int Status { get; set; } = MstDepartmentConst.STATUS_ACTIVE; // Mst_Department.cs:28 — Trạng thái (1=Hoạt động, 0=Ngưng)

    public string? CreatedBy { get; set; }                     // Người tạo
    public DateTime CreatedDate { get; set; } = DateTime.Now;  // Ngày tạo
    public string? ModifiedBy { get; set; }                    // Người sửa cuối
    public DateTime? ModifiedDate { get; set; }                // Ngày sửa cuối
    public string? NNTCode { get; set; }                       // Mã tổ chức/chi nhánh NNT (varchar 50)

    public string StatusText => MstDepartmentConst.StatusName(Status);
}

/// <summary>Request DTO chuẩn SkyCS cho Mst_Department.</summary>
public class RQ_Mst_Department
{
    public MstDepartment? Mst_Department { get; set; }
}

/// <summary>Response DTO chuẩn SkyCS cho Mst_Department.</summary>
public class RT_Mst_Department
{
    public List<MstDepartment> Lst_Mst_Department { get; set; } = [];
}
