using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 8: OrgInNetwork, MstSv User, Seq_Common, RptSv Group/Object, Country, Order & InvoiceTemp):
//   - MstSv_OrgInNetwork.cs / MstSv_Sys_User.cs / Seq_Common.cs
//   - RptSv_Sys_Group.cs / RptSv_Sys_Object.cs
//   - Const.Main.cs (TblMst_Country) & RT_Mst_Country.cs
//   - OS_Inos_Order.cs / OS_Invoice_InvoiceTemp.cs
//   - Error.idN.TVANMasterServer.Cloud.cs / Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.TVANMasterServer.Cloud.cs / Error.idN.SkyCS.Master.cs.</summary>
public static class NetworkSeqRptAdminErr
{
    public const string MstSv_OrgInNetwork_Create_InvalidNetworkID = "ErridnSkyCS.MstSv_OrgInNetwork_Create_InvalidNetworkID";
    public const string MstSv_OrgInNetwork_Create_InvalidMST = "ErridnSkyCS.MstSv_OrgInNetwork_Create_InvalidMST";
    public const string MstSv_Sys_User_CheckDB_UserNotFound = "ErridnSkyCS.MstSv_Sys_User_CheckDB_UserNotFound";
    public const string MstSv_Sys_User_CheckDB_UserExist = "ErridnSkyCS.MstSv_Sys_User_CheckDB_UserExist";
    public const string MstSv_Sys_User_Add_InvalidUserCode = "ErridnSkyCS.MstSv_Sys_User_Add_InvalidUserCode";
    public const string MstSv_Sys_User_Add_InvalidUserName = "ErridnSkyCS.MstSv_Sys_User_Add_InvalidUserName";
    public const string Inos_OrderService_CreateOrder = "ErridnSkyCS.Inos_OrderService_CreateOrder";
    public const string Mst_Province_CheckDB_PaymentTermNotFound = "ErridnSkyCS.Mst_Province_CheckDB_PaymentTermNotFound";
    public const string Sys_Access_Save_InvalidInput = "ErridnSkyCS.Sys_Access_Save_InvalidInput";
}

/// <summary>Ánh xạ Đơn vị trong Network. Port 1:1 <c>MstSv_OrgInNetwork.cs</c>.</summary>
public class MstSvOrgInNetwork : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string NetworkID { get; set; } = "";               // MstSv_OrgInNetwork.cs:11
    public string SrcOrgID { get; set; } = "";                // MstSv_OrgInNetwork.cs:13 (OrgID -> SrcOrgID)
    public string MST { get; set; } = "";                     // MstSv_OrgInNetwork.cs:15
    public string? OrgIDSln { get; set; }                     // MstSv_OrgInNetwork.cs:17
    public string? OrgParent { get; set; }                    // MstSv_OrgInNetwork.cs:20
    public string? OrgName { get; set; } // Tên đơn vị thành viên
    public string? ProvinceCode { get; set; } // Mã Tỉnh/TP
    public string? PhoneNo { get; set; } // Hotline đơn vị
    public string? TierLevel { get; set; } // Cấp tổ chức
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Tài khoản Quản trị MasterServer. Port 1:1 <c>MstSv_Sys_User.cs</c>.</summary>
public class MstSvSysUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // MstSv_Sys_User.cs:11
    public string UserName { get; set; } = "";                // MstSv_Sys_User.cs:13
    [JsonIgnore]
    public string? UserPassword { get; set; }                 // MstSv_Sys_User.cs:15 — ẩn khỏi JSON GET
    [JsonIgnore]
    public string? UserPasswordNew { get; set; }              // MstSv_Sys_User.cs:17 — ẩn khỏi JSON GET
    public string? UserEmail { get; set; }                    // MstSv_Sys_User.cs:19
    public string? CreateDTimeUTC { get; set; }               // MstSv_Sys_User.cs:21
    public string? EffDTimeUTC { get; set; }                  // MstSv_Sys_User.cs:23
    public string FlagActive { get; set; } = "1";             // MstSv_Sys_User.cs:25
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Sys_User.cs:27
    public string? LogLUBy { get; set; }                      // MstSv_Sys_User.cs:29
}

/// <summary>Bộ đếm sinh mã tự động (Sequence). Port 1:1 <c>Seq_Common.cs</c>.</summary>
public class SeqCommon : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SequenceType { get; set; } = "";            // Seq_Common.cs:11 — Loại sequence (ETICKET/CUSTOMER...)
    public string? Param_Prefix { get; set; }                 // Seq_Common.cs:13 — Tiền tố
    public string? Param_Postfix { get; set; }                // Seq_Common.cs:15 — Hậu tố
    public long SequenceAmount { get; set; }                  // Seq_Common.cs:16 — Giá trị hiện tại
    public string? SequenceName { get; set; } // Tên bộ sinh mã
    public string? ResetPeriod { get; set; } // Chu kỳ reset bộ đếm
    public int PaddingLength { get; set; } = 6; // Độ dài đệm số
    public string? LastGeneratedCode { get; set; } // Mã cấp gần nhất
    public string? ModuleScope { get; set; } // Phân hệ sử dụng
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>Nhóm quyền trên Report Server. Port 1:1 <c>RptSv_Sys_Group.cs</c>.</summary>
public class RptSvSysGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";               // RptSv_Sys_Group.cs:11
    public string GroupName { get; set; } = "";               // RptSv_Sys_Group.cs:12
    public string FlagActive { get; set; } = "1";             // RptSv_Sys_Group.cs:13
    public string? LogLUDTimeUTC { get; set; }                // RptSv_Sys_Group.cs:14
    public string? LogLUBy { get; set; }                      // RptSv_Sys_Group.cs:15
    public string? GroupDesc { get; set; } // Mô tả nhóm báo cáo
    public int MemberCount { get; set; } = 1; // Số thành viên
    public int ReportCount { get; set; } = 10; // Số báo cáo được cấp
    public string? DataScope { get; set; } // Phạm vi dữ liệu
}

/// <summary>Đối tượng chức năng trên Report Server. Port 1:1 <c>RptSv_Sys_Object.cs</c>.</summary>
public class RptSvSysObject : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ObjectCode { get; set; } = "";              // RptSv_Sys_Object.cs:11
    public string? NetworkID { get; set; }                    // RptSv_Sys_Object.cs:12
    public string ObjectName { get; set; } = "";              // RptSv_Sys_Object.cs:13
    public string? ServiceCode { get; set; }                  // RptSv_Sys_Object.cs:14
    public string ObjectType { get; set; } = "MENU";          // RptSv_Sys_Object.cs:15
    public string FlagExecModal { get; set; } = "0";          // RptSv_Sys_Object.cs:16
    public string FlagActive { get; set; } = "1";             // RptSv_Sys_Object.cs:17
    public string? LogLUDTimeUTC { get; set; }                // RptSv_Sys_Object.cs:18
    public string? LogLUBy { get; set; }                      // RptSv_Sys_Object.cs:19
}

/// <summary>Danh mục Quốc gia. Port 1:1 <c>Const.Main.cs (TblMst_Country)</c> &amp; <c>RT_Mst_Country.cs</c>.</summary>
public class MstCountry : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CountryCode { get; set; } = "";             // Const.Main.cs:915
    public string CountryName { get; set; } = "";             // Const.Main.cs:916
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:917
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? IsoAlpha3 { get; set; } // Mã ISO Alpha-3
    public string? DialCode { get; set; } // Mã vùng điện thoại
    public string? CurrencyCode { get; set; } // Mã tiền tệ
    public string? TimeZoneOffset { get; set; } // Múi giờ mặc định
    public string? LanguageCode { get; set; } // Ngôn ngữ chính

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngừng";
}

/// <summary>Đơn hàng gói dịch vụ Inos. Port 1:1 <c>OS_Inos_Order.cs</c>.</summary>
public class OsInosOrder : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long SrcOrderId { get; set; }                      // OS_Inos_Order.cs:11 (Id -> SrcOrderId)
    public string? SrcOrgID { get; set; }                     // OS_Inos_Order.cs:12 (OrgId -> SrcOrgID)
    public string? DiscountCode { get; set; }                 // OS_Inos_Order.cs:13
    public decimal TotalCost { get; set; }                    // OS_Inos_Order.cs:14
    public string? PaymentCode { get; set; }                  // OS_Inos_Order.cs:15
    public string? PaymentStatusDesc { get; set; }            // OS_Inos_Order.cs:16
    public int Status { get; set; } = 10;                     // OS_Inos_Order.cs:17 (Inos_LicOrderStatuses)
    public string? CreateDTime { get; set; }                  // OS_Inos_Order.cs:18
    public string? ApproveDTime { get; set; }                 // OS_Inos_Order.cs:19
    public string? CreateUserId { get; set; }                 // OS_Inos_Order.cs:20
    public string? Remark { get; set; }                       // OS_Inos_Order.cs:21
    public string? DetailListJson { get; set; }               // OS_Inos_Order.cs:22 (DetailList JSON)
}

/// <summary>Hóa đơn điện tử liên thông (InvoiceTemp). Port 1:1 <c>OS_Invoice_InvoiceTemp.cs</c> (93/93 cột).</summary>
public class OsInvoiceInvoiceTemp : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string InvoiceCode { get; set; } = "";             // OS_Invoice_InvoiceTemp.cs:11
    public string? MST { get; set; }                          // OS_Invoice_InvoiceTemp.cs:12
    public string? NetworkID { get; set; }                    // OS_Invoice_InvoiceTemp.cs:13
    public string? RefNo { get; set; }                        // OS_Invoice_InvoiceTemp.cs:14
    public string? FormNo { get; set; }                       // OS_Invoice_InvoiceTemp.cs:15
    public string? Sign { get; set; }                         // OS_Invoice_InvoiceTemp.cs:16
    public string? SourceInvoiceCode { get; set; }            // OS_Invoice_InvoiceTemp.cs:17
    public string? InvoiceAdjType { get; set; }               // OS_Invoice_InvoiceTemp.cs:18
    public string? PaymentMethodCode { get; set; }            // OS_Invoice_InvoiceTemp.cs:19
    public string? InvoiceType2 { get; set; }                 // OS_Invoice_InvoiceTemp.cs:20
    public string? InvoiceDateUTC { get; set; }               // OS_Invoice_InvoiceTemp.cs:21
    public string? CustomerNNTCode { get; set; }              // OS_Invoice_InvoiceTemp.cs:22
    public string? CustomerNNTName { get; set; }              // OS_Invoice_InvoiceTemp.cs:23
    public string? CustomerNNTAddress { get; set; }           // OS_Invoice_InvoiceTemp.cs:24
    public string? CustomerNNTPhone { get; set; }             // OS_Invoice_InvoiceTemp.cs:25
    public string? CustomerNNTBankName { get; set; }          // OS_Invoice_InvoiceTemp.cs:26
    public string? CustomerNNTEmail { get; set; }             // OS_Invoice_InvoiceTemp.cs:27
    public string? CustomerNNTAccNo { get; set; }             // OS_Invoice_InvoiceTemp.cs:28
    public string? CustomerNNTBuyerName { get; set; }         // OS_Invoice_InvoiceTemp.cs:29
    public string? CustomerMST { get; set; }                  // OS_Invoice_InvoiceTemp.cs:30
    public string? TInvoiceCode { get; set; }                 // OS_Invoice_InvoiceTemp.cs:31
    public string? InvoiceNo { get; set; }                    // OS_Invoice_InvoiceTemp.cs:32
    public string? EmailSend { get; set; }                    // OS_Invoice_InvoiceTemp.cs:33
    public string? InvoiceFileSpec { get; set; }              // OS_Invoice_InvoiceTemp.cs:34
    public string? InvoiceFilePath { get; set; }              // OS_Invoice_InvoiceTemp.cs:35
    public string? InvoicePDFFilePath { get; set; }           // OS_Invoice_InvoiceTemp.cs:36
    public decimal TotalValInvoice { get; set; }              // OS_Invoice_InvoiceTemp.cs:37
    public decimal TotalValVAT { get; set; }                  // OS_Invoice_InvoiceTemp.cs:38
    public decimal TotalValPmt { get; set; }                  // OS_Invoice_InvoiceTemp.cs:39
    public string? CreateDTimeUTC { get; set; }               // OS_Invoice_InvoiceTemp.cs:40
    public string? CreateBy { get; set; }                     // OS_Invoice_InvoiceTemp.cs:41
    public string? InvoiceNoDTimeUTC { get; set; }            // OS_Invoice_InvoiceTemp.cs:42
    public string? InvoiceNoBy { get; set; }                  // OS_Invoice_InvoiceTemp.cs:43
    public string? SignDTimeUTC { get; set; }                 // OS_Invoice_InvoiceTemp.cs:44
    public string? SignBy { get; set; }                       // OS_Invoice_InvoiceTemp.cs:45
    public string? ApprDTimeUTC { get; set; }                 // OS_Invoice_InvoiceTemp.cs:46
    public string? ApprBy { get; set; }                       // OS_Invoice_InvoiceTemp.cs:47
    public string? CancelDTimeUTC { get; set; }               // OS_Invoice_InvoiceTemp.cs:48
    public string? CancelBy { get; set; }                     // OS_Invoice_InvoiceTemp.cs:49
    public string? SendEmailDTimeUTC { get; set; }            // OS_Invoice_InvoiceTemp.cs:50
    public string? SendEmailBy { get; set; }                  // OS_Invoice_InvoiceTemp.cs:51
    public string? IssuedDTimeUTC { get; set; }               // OS_Invoice_InvoiceTemp.cs:52
    public string? IssuedBy { get; set; }                     // OS_Invoice_InvoiceTemp.cs:53
    public string? AttachedDelFilePath { get; set; }          // OS_Invoice_InvoiceTemp.cs:54
    public string? DeleteReason { get; set; }                 // OS_Invoice_InvoiceTemp.cs:55
    public string? DeleteDTimeUTC { get; set; }               // OS_Invoice_InvoiceTemp.cs:56
    public string? DeleteBy { get; set; }                     // OS_Invoice_InvoiceTemp.cs:57
    public string? ChangeDTimeUTC { get; set; }               // OS_Invoice_InvoiceTemp.cs:58
    public string? ChangeBy { get; set; }                     // OS_Invoice_InvoiceTemp.cs:59
    public string? InvoiceVerifyCQTCode { get; set; }         // OS_Invoice_InvoiceTemp.cs:60
    public string? CurrencyCode { get; set; }                 // OS_Invoice_InvoiceTemp.cs:61
    public decimal CurrencyRate { get; set; } = 1m;           // OS_Invoice_InvoiceTemp.cs:62
    public decimal ValGoodsNotTaxable { get; set; }           // OS_Invoice_InvoiceTemp.cs:63
    public decimal ValGoodsNotChargeTax { get; set; }         // OS_Invoice_InvoiceTemp.cs:64
    public decimal ValGoodsVAT5 { get; set; }                 // OS_Invoice_InvoiceTemp.cs:65
    public decimal ValVAT5 { get; set; }                      // OS_Invoice_InvoiceTemp.cs:66
    public decimal ValGoodsVAT10 { get; set; }                // OS_Invoice_InvoiceTemp.cs:67
    public decimal ValVAT10 { get; set; }                     // OS_Invoice_InvoiceTemp.cs:68
    public string? NNTFullName { get; set; }                  // OS_Invoice_InvoiceTemp.cs:69
    public string? NNTFullAdress { get; set; }                // OS_Invoice_InvoiceTemp.cs:70
    public string? NNTPhone { get; set; }                     // OS_Invoice_InvoiceTemp.cs:71
    public string? NNTFax { get; set; }                       // OS_Invoice_InvoiceTemp.cs:72
    public string? NNTEmail { get; set; }                     // OS_Invoice_InvoiceTemp.cs:73
    public string? NNTWebsite { get; set; }                   // OS_Invoice_InvoiceTemp.cs:74
    public string? NNTAccNo { get; set; }                     // OS_Invoice_InvoiceTemp.cs:75
    public string? NNTBankName { get; set; }                  // OS_Invoice_InvoiceTemp.cs:76
    public string? LUDTimeUTC { get; set; }                   // OS_Invoice_InvoiceTemp.cs:77
    public string? LUBy { get; set; }                         // OS_Invoice_InvoiceTemp.cs:78
    public string? Remark { get; set; }                       // OS_Invoice_InvoiceTemp.cs:79
    public string? InvoiceCF1 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:80
    public string? InvoiceCF2 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:81
    public string? InvoiceCF3 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:82
    public string? InvoiceCF4 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:83
    public string? InvoiceCF5 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:84
    public string? InvoiceCF6 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:85
    public string? InvoiceCF7 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:86
    public string? InvoiceCF8 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:87
    public string? InvoiceCF9 { get; set; }                   // OS_Invoice_InvoiceTemp.cs:88
    public string? InvoiceCF10 { get; set; }                  // OS_Invoice_InvoiceTemp.cs:89
    public string InvoiceStatus { get; set; } = "PENDING";    // OS_Invoice_InvoiceTemp.cs:90
    public string? FlagChange { get; set; }                   // OS_Invoice_InvoiceTemp.cs:91
    public string? FlagPushOutSite { get; set; }              // OS_Invoice_InvoiceTemp.cs:92
    public string? FlagDeleteOutSite { get; set; }            // OS_Invoice_InvoiceTemp.cs:93
    public string? LogLUDTimeUTC { get; set; }                // OS_Invoice_InvoiceTemp.cs:94
    public string? LogLUBy { get; set; }                      // OS_Invoice_InvoiceTemp.cs:95
    public string? OS_DMS_RefNo { get; set; }                 // OS_Invoice_InvoiceTemp.cs:96
    public string? OS_DMS_RefID { get; set; }                 // OS_Invoice_InvoiceTemp.cs:97
    public string? SignStatus { get; set; }                   // OS_Invoice_InvoiceTemp.cs:98
    public string? mpm_PaymentMethodCode { get; set; }        // OS_Invoice_InvoiceTemp.cs:101
    public string? mpm_PaymentMethodName { get; set; }        // OS_Invoice_InvoiceTemp.cs:102
    public string? NNTContactName { get; set; }               // OS_Invoice_InvoiceTemp.cs:104
    public string? NNTProvinceCode { get; set; }              // OS_Invoice_InvoiceTemp.cs:105
    public string? NNTProvinceName { get; set; }              // OS_Invoice_InvoiceTemp.cs:106
}
