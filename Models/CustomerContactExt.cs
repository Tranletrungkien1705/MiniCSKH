using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 11 — Cụm 4: Mst_CustomerPhone / Email / GovID / GroupImages / NNT / Customer_DynamicField / Customer_Sales / MD_MetaColumn):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblMst_CustomerPhone/Email/GovID/GroupImages/NNT, TblCustomer_DynamicField/Sales, TblMD_MetaColumn)
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/RT_*.cs & RT_Mst_CustomerNNT.cs & RT_Customer_Sales.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.idN.TVAN.VN.Cloud.cs.</summary>
public static class CustomerContactExtErr
{
    public const string Cpn_Campaign_Import_InvalidCustomerPhoneNo1 = "ErridnSkyCS.Cpn_Campaign_Import_InvalidCustomerPhoneNo1";
    public const string Mst_CustomerNNT_Create_InvalidContactEmail = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidContactEmail";
    public const string Mst_CustomerGroup_CheckDB_CustomerGroupNotFound = "ErridnSkyCS.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound";
    public const string Mst_CustomerGroup_Create_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Create_InvalidInput";
    public const string Mst_CustomerNNT_CheckDB_CustomerNNTNotFound = "ErridnSkyCS.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound";
    public const string Mst_CustomerNNT_CheckDB_CustomerNNTExist = "ErridnSkyCS.Mst_CustomerNNT_CheckDB_CustomerNNTExist";
    public const string Mst_CustomerNNT_Create_InvalidCustomerNNTCode = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidCustomerNNTCode";
    public const string Mst_CustomerNNT_Create_InvalidCustomerNNTName = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidCustomerNNTName";
    public const string ET_MetaColumn_CheckDB_MetaColumnNotFound = "ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnNotFound";
    public const string ET_MetaColumn_CheckDB_MetaColumnExist = "ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnExist";
    public const string ET_MetaColumn_Create_InvalidInput = "ErridnSkyCS.ET_MetaColumn_Create_InvalidInput";
    public const string ET_MetaColumn_Update_InvalidColCaption = "ErridnSkyCS.ET_MetaColumn_Update_InvalidColCaption";
}

/// <summary>Số điện thoại liên hệ của khách hàng. Port 1:1 <c>TblMst_CustomerPhone</c> (Const.Main.cs:4365).</summary>
public class MstCustomerPhone : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4367 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Const.Main.cs:4368
    public string CtmPhoneNo { get; set; } = "";              // Const.Main.cs:4369
    public string? NetworkID { get; set; }                    // Const.Main.cs:4370
    public string FlagDefault { get; set; } = "0";            // Const.Main.cs:4371
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4372
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4373
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4374
}

/// <summary>Email liên hệ của khách hàng. Port 1:1 <c>TblMst_CustomerEmail</c> (Const.Main.cs:4352).</summary>
public class MstCustomerEmail : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4354 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Const.Main.cs:4355
    public string CtmEmail { get; set; } = "";                // Const.Main.cs:4356
    public string? NetworkID { get; set; }                    // Const.Main.cs:4357
    public string FlagDefault { get; set; } = "0";            // Const.Main.cs:4358
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4359
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4360
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4361
}

/// <summary>Giấy tờ tùy thân của khách hàng. Port 1:1 <c>TblMst_CustomerGovID</c> (Const.Main.cs:4384).</summary>
public class MstCustomerGovId : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4386 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Const.Main.cs:4387
    public string GovIDType { get; set; } = "";               // Const.Main.cs:4388
    public string? NetworkID { get; set; }                    // Const.Main.cs:4389
    public string GovID { get; set; } = "";                   // Const.Main.cs:4390
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4391
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4392
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4393
}

/// <summary>Hình ảnh nhóm khách hàng. Port 1:1 <c>TblMst_CustomerGroupImages</c> (Const.Main.cs:4196).</summary>
public class MstCustomerGroupImage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoID { get; set; }                          // Const.Main.cs:4198
    public int Idx { get; set; } = 1;                         // Const.Main.cs:4199
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4200 (OrgID -> SrcOrgID)
    public string CustomerGrpCode { get; set; } = "";         // Const.Main.cs:4201
    public string? NetworkID { get; set; }                    // Const.Main.cs:4202
    public string? ImagePath { get; set; }                    // Const.Main.cs:4203
    public string? ImageName { get; set; }                    // Const.Main.cs:4204
    public string? ImageDesc { get; set; }                    // Const.Main.cs:4205
    public string FlagPrimaryImage { get; set; } = "0";       // Const.Main.cs:4206
    public string? ImageSpec { get; set; }                    // Const.Main.cs:4207
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4208
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4209
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4210
}

/// <summary>Khách hàng Người nộp thuế (NNT). Port 1:1 <c>TblMst_CustomerNNT</c> (Const.Main.cs:2199).</summary>
public class MstCustomerNnt : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerNNTCode { get; set; } = "";         // Const.Main.cs:2201
    public string? MST { get; set; }                          // Const.Main.cs:2202
    public string? NetworkID { get; set; }                    // Const.Main.cs:2204
    public string? AccCenterCode { get; set; }                // Const.Main.cs:2205
    public string CustomerNNTName { get; set; } = "";         // Const.Main.cs:2206
    public string? CustomerNNTType { get; set; }              // Const.Main.cs:2207
    public string? CustomerNNTAddress { get; set; }           // Const.Main.cs:2208
    public string? CustomerNNTEmail { get; set; }             // Const.Main.cs:2209
    public string? CustomerNNTPhone { get; set; }             // Const.Main.cs:2210
    public string? CustomerNNTFax { get; set; }               // Const.Main.cs:2211
    public string? ContactName { get; set; }                  // Const.Main.cs:2212
    public string? ContactPhone { get; set; }                 // Const.Main.cs:2213
    public string? ContactEmail { get; set; }                 // Const.Main.cs:2214
    public string? CustomerNNTDOB { get; set; }               // Const.Main.cs:2215
    public string? ProvinceCode { get; set; }                 // Const.Main.cs:2216
    public string? DistrictCode { get; set; }                 // Const.Main.cs:2217
    public string? AccNo { get; set; }                        // Const.Main.cs:2218
    public string? BankName { get; set; }                     // Const.Main.cs:2219
    public string? GovIDType { get; set; }                    // Const.Main.cs:2220
    public string? GovID { get; set; }                        // Const.Main.cs:2221
    public string? Remark { get; set; }                       // Const.Main.cs:2222
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:2223
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:2224
    public string? LogLUBy { get; set; }                      // Const.Main.cs:2225
    public string? mp_ProvinceName { get; set; }              // Const.Main.cs:2226
    public string? CustomerMST { get; set; }                  // Const.Main.cs:2227

    [NotMapped]
    public string ActiveText => FlagActive == "1" ? "Hoạt động" : "Ngưng hoạt động";
}

/// <summary>Trường động mở rộng của Khách hàng. Port 1:1 <c>TblCustomer_DynamicField</c> (Const.Main.cs:4147).</summary>
public class CustomerDynamicField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // Const.Main.cs:4149 (OrgID -> SrcOrgID)
    public string? NetworkID { get; set; }                    // Const.Main.cs:4150
    public string? Detail { get; set; }                       // Const.Main.cs:4151 (JSON cấu hình trường động)
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4152
    public string? LogLUDTimeUTC { get; set; }                // Const.Main.cs:4153
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4154
    public string? FieldCode { get; set; } // Mã trường động
    public string? FieldCaption { get; set; } // Tên hiển thị trường
    public string? FieldDataType { get; set; } // Kiểu dữ liệu
    public string? FieldGroup { get; set; } // Nhóm thông tin
    public bool IsRequired { get; set; } = false; // Bắt buộc nhập
    public int OrderIdx { get; set; } = 1; // Thứ tự sắp xếp
}

/// <summary>Doanh số &amp; thưởng theo tháng của Khách hàng. Port 1:1 <c>TblCustomer_Sales</c> (Const.Main.cs:4079).</summary>
public class CustomerSales : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string Month { get; set; } = "";                   // Const.Main.cs:4081 (YYYY-MM)
    public string CustomerCodeSys { get; set; } = "";         // Const.Main.cs:4082
    public string? SrcOrgID { get; set; }                     // Const.Main.cs:4083 (OrgID -> SrcOrgID)
    public decimal SalesLevel0 { get; set; }                  // Const.Main.cs:4084
    public decimal ValAwardLevel0 { get; set; }               // Const.Main.cs:4085
    public decimal SalesLevel1 { get; set; }                  // Const.Main.cs:4086
    public decimal ValAwardLevel1 { get; set; }               // Const.Main.cs:4087
    public decimal SalesLevel2 { get; set; }                  // Const.Main.cs:4088
    public decimal ValAwardLevel2 { get; set; }               // Const.Main.cs:4089
    public string? LUDTime { get; set; }                      // Const.Main.cs:4090
    public string? LUBy { get; set; }                         // Const.Main.cs:4091
    public string FlagActive { get; set; } = "1";             // Const.Main.cs:4092
    public string? LogLUDateTime { get; set; }                // Const.Main.cs:4093
    public string? LogLUBy { get; set; }                      // Const.Main.cs:4094
    public string? RewardTypes { get; set; }                  // Const.Main.cs:4095
}

/// <summary>Định nghĩa cột động MasterData (Customer Center). Port 1:1 <c>TblMD_MetaColumn</c> (Const.Main.cs:5550).</summary>
public class MdMetaColumn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Const.Main.cs:5552 (OrgID -> SrcOrgID)
    public string ColCodeSys { get; set; } = "";              // Const.Main.cs:5553
    public string ColCode { get; set; } = "";                 // Const.Main.cs:5554
    public string? NetworkID { get; set; }                    // Const.Main.cs:5555
    public string ColDataType { get; set; } = "TEXT";         // Const.Main.cs:5556
    public string ColCaption { get; set; } = "";              // Const.Main.cs:5557
}
