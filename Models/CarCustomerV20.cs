using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 9 — Cụm 1: Car_Car / Mst_CustomerV20 / Customer_InCustomerV20):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/VelocaDV/Car_Car.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrerV20/Mst_CustomerV20.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrerV20/Customer_InCustomerV20.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class CarCustomerV20Err
{
    public const string MstCustomerV20SearchCarByPhone_InvalidInput = "ErridnSkyCS.MstCustomerV20SearchCarByPhone_InvalidInput";
    public const string MstCustomerV20SearchROByCar_PlateNoSysInvalid = "ErridnSkyCS.MstCustomerV20SearchROByCar_PlateNoSysInvalid";
    public const string MstCustomerV20GetROByID_RONoSysInvalid = "ErridnSkyCS.MstCustomerV20GetROByID_RONoSysInvalid";
    public const string Mst_CarIntegrationConfig_Update = "ErridnSkyCS.Mst_CarIntegrationConfig_Update";
    public const string Mst_CustomerGroup_Create_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Create_InvalidInput";
    public const string Mst_CustomerGroup_Update_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Update_InvalidInput";
    public const string Mst_CustomerDefaultTiket_Update_InvalidInput = "ErridnSkyCS.Mst_CustomerDefaultTiket_Update_InvalidInput";
}

/// <summary>
/// Thông tin xe khách hàng (VelocaDV). Port 1:1 <c>Car_Car.cs</c>.
/// </summary>
public class CarCar : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PlateNoSys { get; set; } = "";              // Car_Car.cs:11 — Mã xe hệ thống
    public string? CustomerCodeSys { get; set; }              // Mã KH sở hữu xe (Customer 360°)
    public string? SrcOrgID { get; set; }                     // Car_Car.cs:13 (OrgID -> SrcOrgID)
    public string PlateNo { get; set; } = "";                 // Car_Car.cs:15 — Biển số
    public string? VIN { get; set; }                          // Car_Car.cs:17 — Số khung
    public string? ColorCode { get; set; }                    // Car_Car.cs:19 — Mã màu
    public string? ColorName { get; set; }                    // Car_Car.cs:21 — Tên màu
    public string? BrandCode { get; set; }                    // Car_Car.cs:23 — Hiệu xe
    public string? ProductGrpCode { get; set; }               // Car_Car.cs:25 — Mã model
    public string? ProductGrpName { get; set; }               // Car_Car.cs:27 — Tên model
    public string? ProductCode { get; set; }                  // Car_Car.cs:29 — Mã mô tả xe
    public string? ProductName { get; set; }                  // Car_Car.cs:31 — Mô tả xe
    public string? WarrantyDate { get; set; }                 // Car_Car.cs:33 — Ngày bảo hành
    public string? EngineNo { get; set; }                     // Car_Car.cs:35 — Số máy
    public string? Remark { get; set; }                       // Car_Car.cs:37
    public string FlagActive { get; set; } = "1";             // Car_Car.cs:39
    public string? FlagPlateNo { get; set; }                  // Car_Car.cs:41
    public string? LogLUDTimeUTC { get; set; }                // Car_Car.cs:43
    public string? LogLUBy { get; set; }                      // Car_Car.cs:45
}

/// <summary>
/// Khách hàng chuẩn V20 (CustomerCentrerV20). Port 1:1 <c>Mst_CustomerV20.cs</c>.
/// </summary>
public class MstCustomerV20 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Mst_CustomerV20.cs:13 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerV20.cs:14 — Mã KH hệ thống
    public string? NetworkID { get; set; }                    // Mst_CustomerV20.cs:15
    public string CustomerCode { get; set; } = "";            // Mst_CustomerV20.cs:16 — Mã KH
    public string? CustomerType { get; set; }                 // Mst_CustomerV20.cs:17 — TOCHUC / CANHAN
    public string? CustomerGrpCode { get; set; }              // Mst_CustomerV20.cs:18
    public string? CustomerSourceCode { get; set; }           // Mst_CustomerV20.cs:19
    public string CustomerName { get; set; } = "";            // Mst_CustomerV20.cs:20
    public string? CustomerNameEN { get; set; }               // Mst_CustomerV20.cs:21
    public string? CustomerGender { get; set; }               // Mst_CustomerV20.cs:22
    public string? CustomerPhoneNo { get; set; }              // Mst_CustomerV20.cs:23
    public string? CustomerMobilePhone { get; set; }          // Mst_CustomerV20.cs:24
    public string? ProvinceCode { get; set; }                 // Mst_CustomerV20.cs:25
    public string? DistrictCode { get; set; }                 // Mst_CustomerV20.cs:26
    public string? WardCode { get; set; }                     // Mst_CustomerV20.cs:27
    public string? AreaCode { get; set; }                     // Mst_CustomerV20.cs:28
    public string? CustomerAvatarName { get; set; }           // Mst_CustomerV20.cs:29
    public string? CustomerAvatarSpec { get; set; }           // Mst_CustomerV20.cs:30
    public string? FlagCustomerAvatarPath { get; set; }       // Mst_CustomerV20.cs:31
    public string? CustomerAvatarPath { get; set; }           // Mst_CustomerV20.cs:32
    public string? CustomerAddress { get; set; }              // Mst_CustomerV20.cs:33
    public string? CustomerEmail { get; set; }                // Mst_CustomerV20.cs:34
    public string? CustomerDateOfBirth { get; set; }          // Mst_CustomerV20.cs:35
    public string? GovIDType { get; set; }                    // Mst_CustomerV20.cs:36
    public string? GovIDCardNo { get; set; }                  // Mst_CustomerV20.cs:37
    public string? GovIDCardDate { get; set; }                // Mst_CustomerV20.cs:38
    public string? GovIDCardPlace { get; set; }               // Mst_CustomerV20.cs:39
    public string? TaxCode { get; set; }                      // Mst_CustomerV20.cs:40
    public string? BankCode { get; set; }                     // Mst_CustomerV20.cs:41
    public string? BankName { get; set; }                     // Mst_CustomerV20.cs:42
    public string? BankAccountNo { get; set; }                // Mst_CustomerV20.cs:43
    public string? RepresentName { get; set; }                // Mst_CustomerV20.cs:44
    public string? RepresentPosition { get; set; }            // Mst_CustomerV20.cs:45
    public string? UserCodeOwner { get; set; }                // Mst_CustomerV20.cs:46
    public string? ContactName { get; set; }                  // Mst_CustomerV20.cs:47
    public string? ContactPhone { get; set; }                 // Mst_CustomerV20.cs:48
    public string? ContactEmail { get; set; }                 // Mst_CustomerV20.cs:49
    public string? Fax { get; set; }                          // Mst_CustomerV20.cs:50
    public string? Facebook { get; set; }                     // Mst_CustomerV20.cs:51
    public string? InvoiceCustomerName { get; set; }          // Mst_CustomerV20.cs:52
    public string? InvoiceCustomerAddress { get; set; }       // Mst_CustomerV20.cs:53
    public string? InvoiceOrgName { get; set; }               // Mst_CustomerV20.cs:54
    public string? InvoiceEmailSend { get; set; }             // Mst_CustomerV20.cs:55
    public string? MST { get; set; }                          // Mst_CustomerV20.cs:56
    public string? ListOfCustDynamicFieldValue { get; set; }  // Mst_CustomerV20.cs:57 — JSON trường động
    public string? FlagDealer { get; set; } = "0";            // Mst_CustomerV20.cs:58
    public string? FlagSupplier { get; set; } = "0";          // Mst_CustomerV20.cs:59
    public string? FlagEndUser { get; set; } = "1";           // Mst_CustomerV20.cs:60
    public string? FlagShipper { get; set; } = "0";           // Mst_CustomerV20.cs:61
    public string? FlagBank { get; set; } = "0";              // Mst_CustomerV20.cs:62
    public string? FlagInsurrance { get; set; } = "0";        // Mst_CustomerV20.cs:63
    public string? CreateDTimeUTC { get; set; }               // Mst_CustomerV20.cs:64
    public string? CreateBy { get; set; }                     // Mst_CustomerV20.cs:65
    public string? LUDTimeUTC { get; set; }                   // Mst_CustomerV20.cs:66
    public string? LUBy { get; set; }                         // Mst_CustomerV20.cs:67
    public string FlagActive { get; set; } = "1";             // Mst_CustomerV20.cs:68
    public string? Remark { get; set; }                       // Mst_CustomerV20.cs:69
    public string? Coordinates { get; set; }                  // Mst_CustomerV20.cs:70
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerV20.cs:71
    public string? LogLUBy { get; set; }                      // Mst_CustomerV20.cs:72
    public string? Org_NNTFullName { get; set; }              // Mst_CustomerV20.cs:73
    public string? Network_NNTFullName { get; set; }          // Mst_CustomerV20.cs:74
    public string? mct_CustomerTypeName { get; set; }         // Mst_CustomerV20.cs:75
    public string? mcg_CustomerGrpName { get; set; }          // Mst_CustomerV20.cs:76
    public string? mcs_CustomerSourceName { get; set; }       // Mst_CustomerV20.cs:77
    public string? mp_ProvinceName { get; set; }              // Mst_CustomerV20.cs:79
    public string? md_DistrictName { get; set; }              // Mst_CustomerV20.cs:81
    public string? mw_WardName { get; set; }                  // Mst_CustomerV20.cs:82
    public string? ma_AreaName { get; set; }                  // Mst_CustomerV20.cs:83
    public string? mg_GovIDTypeName { get; set; }             // Mst_CustomerV20.cs:84
    public string? SolutionCode { get; set; }                 // Mst_CustomerV20.cs:85
    public string? FunctionActionType { get; set; }           // Mst_CustomerV20.cs:86
    public string? CodeGuid { get; set; }                     // Mst_CustomerV20.cs:88
    public string? GLN { get; set; }                          // Mst_CustomerV20.cs:90
    public string? CustomerSourceNameActual { get; set; }     // Mst_CustomerV20.cs:91
    public string? OrgIDCTMInvoice { get; set; }              // Mst_CustomerV20.cs:92
    public string? CTMCodeSysInvoice { get; set; }            // Mst_CustomerV20.cs:93

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>
/// Liên kết khách hàng cá nhân - khách hàng tổ chức V20. Port 1:1 <c>Customer_InCustomerV20.cs</c>.
/// </summary>
public class CustomerInCustomerV20 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Customer_InCustomerV20.cs:11 (OrgID -> SrcOrgID)
    public string CustomerCodeSysPerson { get; set; } = "";   // Customer_InCustomerV20.cs:12 — Mã KH cá nhân
    public string CustomerCodeSysOrg { get; set; } = "";      // Customer_InCustomerV20.cs:13 — Mã KH tổ chức
    public string? LogLUDTimeUTC { get; set; }                // Customer_InCustomerV20.cs:14
    public string? LogLUBy { get; set; }                      // Customer_InCustomerV20.cs:15
    public string? PersonName { get; set; } // Họ tên người liên hệ
    public string? OrgName { get; set; } // Tên doanh nghiệp chủ quản
    public string? RelationRole { get; set; } // Vai trò liên hệ
    public string? PhoneNo { get; set; } // SĐT liên hệ
    public string? Email { get; set; } // Email liên hệ
    public bool IsPrimaryContact { get; set; } = false; // Liên hệ chính
}
