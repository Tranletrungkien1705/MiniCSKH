using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 8 — Cụm 6: Inos_OrgLicense / Inos_LicOrderStatuses / Inos_LicOrderTypes / Inos_LicenseStatuses / Invoice_licenseCreHist):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Inos_OrgLicense.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Inos_LicOrderStatuses.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Inos_LicOrderTypes.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Inos_LicenseStatuses.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Invoice_licenseCreHist.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVANMasterServer.Cloud.cs (OS_Inos_OrgLicense_*, Inos_OrderService_*)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.TVANMasterServer.Cloud.cs.</summary>
public static class InosLicenseErr
{
    public const string OS_Inos_OrgLicense_GetAndSave = "ErridnSkyCS.OS_Inos_OrgLicense_GetAndSave";
    public const string WAS_OS_Inos_OrgLicense_GetAndSave = "ErridnSkyCS.WAS_OS_Inos_OrgLicense_GetAndSave";
    public const string Inos_OrderService_CheckOrderStatus = "ErridnSkyCS.Inos_OrderService_CheckOrderStatus";
    public const string Inos_OrderService_CreateOrder = "ErridnSkyCS.Inos_OrderService_CreateOrder";
    public const string MstSv_OrgInNetwork_Create_InvalidOrgID = "ErridnSkyCS.MstSv_OrgInNetwork_Create_InvalidOrgID";
}

/// <summary>Trạng thái đơn hàng License Inos. Port 1:1 <c>Inos_LicOrderStatuses.cs</c>.</summary>
public enum InosLicOrderStatuses
{
    Pending = 1,
    Processing = 2,
    NotPaid = 3,
    Cancel = 4,
    Approved = 10
}

/// <summary>Loại đơn hàng License Inos. Port 1:1 <c>Inos_LicOrderTypes.cs</c>.</summary>
public enum InosLicOrderTypes
{
    RegisterLic = 1
}

/// <summary>Trạng thái License Inos. Port 1:1 <c>Inos_LicenseStatuses.cs</c>.</summary>
public enum InosLicenseStatuses
{
    Pending = 0,
    Active = 1,
    Expired = 2,
    Deactived = 3
}

/// <summary>
/// License gói dịch vụ của tổ chức. Port 1:1 <c>Inos_OrgLicense.cs</c> &amp; <c>TblOS_Inos_OrgLicense</c>.
/// </summary>
public class InosOrgLicense : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string LicenseCode { get; set; } = "";             // Mã định danh license
    public string SrcOrgID { get; set; } = "";                // Inos_OrgLicense.cs:12 (OrgId -> SrcOrgID)
    public string PackageId { get; set; } = "";               // Inos_OrgLicense.cs:13 — Mã gói
    public string? PackageName { get; set; }                  // Tên gói dịch vụ
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date; // Inos_OrgLicense.cs:14
    public DateTime EndDate { get; set; } = DateTime.UtcNow.Date.AddYears(1); // Inos_OrgLicense.cs:15
    public InosLicenseStatuses Status { get; set; } = InosLicenseStatuses.Active; // Inos_OrgLicense.cs:16
    public InosLicOrderStatuses OrderStatus { get; set; } = InosLicOrderStatuses.Approved;
    public InosLicOrderTypes OrderType { get; set; } = InosLicOrderTypes.RegisterLic;
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Lịch sử cấp phát / gia hạn License. Port 1:1 <c>Invoice_licenseCreHist.cs</c>.
/// </summary>
public class InvoiceLicenseCreHist : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // Invoice_licenseCreHist.cs:14 (OrgID -> SrcOrgID)
    public string PackageId { get; set; } = "";               // Invoice_licenseCreHist.cs:16 — Mã package
    public string LicStatus { get; set; } = "Active";         // Invoice_licenseCreHist.cs:18 — Trạng thái license
    public string? StartDate { get; set; }                    // Invoice_licenseCreHist.cs:20 — Ngày hiệu lực
    public string? EndDate { get; set; }                      // Invoice_licenseCreHist.cs:22 — Ngày hết hiệu lực
    public string? osip_PackageId { get; set; }               // Invoice_licenseCreHist.cs:24
    public string? osip_PackageName { get; set; }             // Invoice_licenseCreHist.cs:26 — Tên package
    public decimal osip_Price { get; set; }                   // Invoice_licenseCreHist.cs:28 — Giá gói
    public string? osip_Subscription { get; set; }            // Invoice_licenseCreHist.cs:30 — Kiểu thanh toán
    public int ModuleQtyInvoice { get; set; }                 // Invoice_licenseCreHist.cs:32 — Số lượng HĐ/extension
    public InosLicOrderStatuses OrderStatus { get; set; } = InosLicOrderStatuses.Approved;
    public InosLicOrderTypes OrderType { get; set; } = InosLicOrderTypes.RegisterLic;
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}
