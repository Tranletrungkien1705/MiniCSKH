using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 2: Mở rộng Khách hàng, Phụ trách, Chủ sở hữu & Ảnh/Zalo KH):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_CustomerDefaultTiket.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerUserManager.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/UserOwner_Customer.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrerV20/UserOwner_CustomerV20.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerZaloUserFollower.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerSourceImages.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/CustomerCentrer/Mst_CustomerTypeImages.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class CustomerExtErr
{
    public const string Mst_CustomerDefaultTiket_CheckDB_OrgIDNotFound = "ErridnSkyCS.Mst_CustomerDefaultTiket_CheckDB_OrgIDNotFound";
    public const string Mst_CustomerDefaultTiket_CheckDB_OrgIDExist = "ErridnSkyCS.Mst_CustomerDefaultTiket_CheckDB_OrgIDExist";
    public const string Mst_CustomerDefaultTiket_Get = "ErridnSkyCS.Mst_CustomerDefaultTiket_Get";
    public const string Mst_CustomerDefaultTiket_Update = "ErridnSkyCS.Mst_CustomerDefaultTiket_Update";
    public const string Mst_CustomerDefaultTiket_Update_InvalidInput = "ErridnSkyCS.Mst_CustomerDefaultTiket_Update_InvalidInput";
    public const string Mst_CustomerGroup_Create_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Create_InvalidInput";
    public const string Mst_CustomerGroup_Update_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Update_InvalidInput";
}

/// <summary>
/// Khách hàng mặc định khi tạo eTicket theo đơn vị. Port 1:1 <c>Mst_CustomerDefaultTiket.cs</c>.
/// </summary>
public class MstCustomerDefaultTiket : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string SrcOrgID { get; set; } = "";                // Mst_CustomerDefaultTiket.cs:11 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerDefaultTiket.cs:12 — Mã KH hệ thống mặc định
    public string? Remark { get; set; }                       // Mst_CustomerDefaultTiket.cs:13 — Ghi chú
    public string? CustomerName { get; set; } // Tên khách hàng mặc định
    public string? DefaultTicketType { get; set; } // Loại phiếu mặc định
    public string? DefaultPriority { get; set; } // Mức ưu tiên mặc định
    public string? DepartmentCode { get; set; } // Phòng ban tiếp nhận
    public string? AgentCode { get; set; } // Chuyên viên mặc định
    public string? ChannelCode { get; set; } // Kênh tiếp nhận
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>
/// Nhân viên quản lý/phụ trách khách hàng. Port 1:1 <c>Mst_CustomerUserManager.cs</c>.
/// </summary>
public class MstCustomerUserManager : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Mst_CustomerUserManager.cs:11 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerUserManager.cs:12 — Mã KH hệ thống
    public string UserCodeMng { get; set; } = "";             // Mst_CustomerUserManager.cs:13 — Mã user quản lý
    public string? NetworkID { get; set; }                    // Mst_CustomerUserManager.cs:14
    public string FlagActive { get; set; } = "1";             // Mst_CustomerUserManager.cs:15
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerUserManager.cs:16
    public string? LogLUBy { get; set; }                      // Mst_CustomerUserManager.cs:17
    public string? CustomerName { get; set; } // Tên khách hàng
    public string? UserNameMng { get; set; } // Tên chuyên viên phụ trách
    public string? DepartmentCode { get; set; } // Phòng ban
    public string? AssignmentRole { get; set; } // Vai trò chăm sóc
    public string? Remark { get; set; } // Ghi chú phân công
}

/// <summary>
/// Chủ sở hữu khách hàng V10. Port 1:1 <c>UserOwner_Customer.cs</c>.
/// </summary>
public class UserOwnerCustomer : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // UserOwner_Customer.cs:11 — Mã user sở hữu
    public string? SrcOrgID { get; set; }                     // UserOwner_Customer.cs:12 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // UserOwner_Customer.cs:13 — Mã KH hệ thống
    public string? NetworkID { get; set; }                    // UserOwner_Customer.cs:14
    public string FlagActive { get; set; } = "1";             // UserOwner_Customer.cs:15
    public string? LogLUDTimeUTC { get; set; }                // UserOwner_Customer.cs:16
    public string? LogLUBy { get; set; }                      // UserOwner_Customer.cs:17
    public string? UserName { get; set; } // Tên nhân viên sở hữu
    public string? CustomerName { get; set; } // Tên khách hàng
    public string? DepartmentCode { get; set; } // Phòng ban
    public string? OwnerRole { get; set; } // Vai trò sở hữu
    public string? ShareScope { get; set; } // Phạm vi chia sẻ
}

/// <summary>
/// Chủ sở hữu khách hàng V20. Port 1:1 <c>UserOwner_CustomerV20.cs</c>.
/// </summary>
public class UserOwnerCustomerV20 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // UserOwner_CustomerV20.cs:11 — Mã user sở hữu
    public string? SrcOrgID { get; set; }                     // UserOwner_CustomerV20.cs:12 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // UserOwner_CustomerV20.cs:13 — Mã KH hệ thống
    public string? NetworkID { get; set; }                    // UserOwner_CustomerV20.cs:14
    public string FlagActive { get; set; } = "1";             // UserOwner_CustomerV20.cs:15
    public string? LogLUDTimeUTC { get; set; }                // UserOwner_CustomerV20.cs:16
    public string? LogLUBy { get; set; }                      // UserOwner_CustomerV20.cs:17
    public string? UserName { get; set; } // Tên chuyên viên V20
    public string? CustomerName { get; set; } // Tên khách hàng 360°
    public string? DepartmentCode { get; set; } // Phòng ban
    public string? OwnerRole { get; set; } // Vai trò phụ trách
    public string? EffectiveFromUTC { get; set; } // Hiệu lực từ ngày
}

/// <summary>
/// Liên kết Khách hàng ↔ Tài khoản Zalo Follower. Port 1:1 <c>Mst_CustomerZaloUserFollower.cs</c>.
/// </summary>
public class MstCustomerZaloUserFollower : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Mst_CustomerZaloUserFollower.cs:11 (OrgID -> SrcOrgID)
    public string CustomerCodeSys { get; set; } = "";         // Mst_CustomerZaloUserFollower.cs:12
    public string ZaloUserFollowerId { get; set; } = "";      // Mst_CustomerZaloUserFollower.cs:13
    public string? NetworkID { get; set; }                    // Mst_CustomerZaloUserFollower.cs:14
    public string? SolutionCode { get; set; }                 // Mst_CustomerZaloUserFollower.cs:15
    public string FlagDefault { get; set; } = "0";            // Mst_CustomerZaloUserFollower.cs:16
    public string FlagActive { get; set; } = "1";             // Mst_CustomerZaloUserFollower.cs:17
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerZaloUserFollower.cs:18
    public string? LogLUBy { get; set; }                      // Mst_CustomerZaloUserFollower.cs:19
    public string? Avatar { get; set; }                       // Mst_CustomerZaloUserFollower.cs:21
    public string? Display_Name { get; set; }                 // Mst_CustomerZaloUserFollower.cs:22
    public string? Birth_Date { get; set; }                   // Mst_CustomerZaloUserFollower.cs:23
    public string? User_Id_by_App { get; set; }               // Mst_CustomerZaloUserFollower.cs:24
    public string? User_Gender { get; set; }                  // Mst_CustomerZaloUserFollower.cs:25
    public string FlagIsFollow { get; set; } = "1";           // Mst_CustomerZaloUserFollower.cs:26
}

/// <summary>
/// Ảnh đại diện Nguồn khách hàng. Port 1:1 <c>Mst_CustomerSourceImages.cs</c>.
/// </summary>
public class MstCustomerSourceImage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoID { get; set; }                          // Mst_CustomerSourceImages.cs:11
    public int Idx { get; set; }                              // Mst_CustomerSourceImages.cs:12
    public string? SrcOrgID { get; set; }                     // Mst_CustomerSourceImages.cs:13 (OrgID -> SrcOrgID)
    public string CustomerSourceCode { get; set; } = "";      // Mst_CustomerSourceImages.cs:14
    public string? NetworkID { get; set; }                    // Mst_CustomerSourceImages.cs:15
    public string? ImagePath { get; set; }                    // Mst_CustomerSourceImages.cs:16
    public string? ImageName { get; set; }                    // Mst_CustomerSourceImages.cs:17
    public string? ImageDesc { get; set; }                    // Mst_CustomerSourceImages.cs:18
    public string FlagPrimaryImage { get; set; } = "0";       // Mst_CustomerSourceImages.cs:19
    public string FlagActive { get; set; } = "1";             // Mst_CustomerSourceImages.cs:20
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerSourceImages.cs:21
    public string? LogLUBy { get; set; }                      // Mst_CustomerSourceImages.cs:22
    public string? ImageSpec { get; set; }                    // Mst_CustomerSourceImages.cs:23
}

/// <summary>
/// Ảnh đại diện Loại khách hàng. Port 1:1 <c>Mst_CustomerTypeImages.cs</c>.
/// </summary>
public class MstCustomerTypeImage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long AutoID { get; set; }                          // Mst_CustomerTypeImages.cs:11
    public int Idx { get; set; }                              // Mst_CustomerTypeImages.cs:12
    public string CustomerType { get; set; } = "";            // Mst_CustomerTypeImages.cs:13
    public string? NetworkID { get; set; }                    // Mst_CustomerTypeImages.cs:14
    public string? ImageSpec { get; set; }                    // Mst_CustomerTypeImages.cs:15
    public string? ImagePath { get; set; }                    // Mst_CustomerTypeImages.cs:16
    public string? ImageName { get; set; }                    // Mst_CustomerTypeImages.cs:17
    public string? ImageDesc { get; set; }                    // Mst_CustomerTypeImages.cs:18
    public string FlagPrimaryImage { get; set; } = "0";       // Mst_CustomerTypeImages.cs:19
    public string FlagActive { get; set; } = "1";             // Mst_CustomerTypeImages.cs:20
    public string? LogLUDTimeUTC { get; set; }                // Mst_CustomerTypeImages.cs:21
    public string? LogLUBy { get; set; }                      // Mst_CustomerTypeImages.cs:22
}
