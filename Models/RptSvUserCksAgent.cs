using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 4: RptSv_Sys_User, RptSv_Sys_Access, Sys_UserCKS, Mst_Agent, Mst_CustomerNNTType):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblRptSv_Sys_User, TblRptSv_Sys_Access, TblSys_UserCKS, TblMst_Agent, TblMst_CustomerNNTType)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs & RegisterCenter/Error.idN.TVAN.VN.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs &amp; Error.idN.TVAN.VN.Cloud.cs.</summary>
public static class RptSvUserCksAgentErr
{
    public const string Sys_User_Create_InvalidInput = "ErridnSkyCS.Sys_User_Create_InvalidInput";
    public const string Sys_User_Update_InvalidInput = "ErridnSkyCS.Sys_User_Update_InvalidInput";
    public const string Sys_Access_Save_InvalidInput = "ErridnSkyCS.Sys_Access_Save_InvalidInput";

    public const string Mst_Agent_CheckDB_AgentNotFound = "ErridnSkyCS.Mst_Agent_CheckDB_AgentNotFound";
    public const string Mst_Agent_CheckDB_AgentExist = "ErridnSkyCS.Mst_Agent_CheckDB_AgentExist";
    public const string Mst_Agent_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_Agent_CheckDB_FlagActiveNotMatched";

    public const string Mst_CustomerNNT_Create_InvalidCustomerNNTType = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidCustomerNNTType";
    public const string Mst_CustomerNNT_Update_InvalidCustomerNNTType = "ErridnSkyCS.Mst_CustomerNNT_Update_InvalidCustomerNNTType";
}

/// <summary>Người dùng Report Server. Port 1:1 <c>TblRptSv_Sys_User</c>.</summary>
public class RptSvSysUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // TblRptSv_Sys_User.UserCode
    public string? NetworkID { get; set; }                    // TblRptSv_Sys_User.NetworkID
    public string? DLCode { get; set; }                       // TblRptSv_Sys_User.DLCode
    public string UserName { get; set; } = "";                // TblRptSv_Sys_User.UserName
    [JsonIgnore]
    public string? UserPassword { get; set; }                 // TblRptSv_Sys_User.UserPassword (ẩn JSON)
    [JsonIgnore]
    public string? UserPasswordNew { get; set; }              // TblRptSv_Sys_User.UserPasswordNew (ẩn JSON)
    public string? PhoneNo { get; set; }                      // TblRptSv_Sys_User.PhoneNo
    public string? UserID { get; set; }                       // TblRptSv_Sys_User.UserID
    public string FlagSysAdmin { get; set; } = "0";           // TblRptSv_Sys_User.FlagSysAdmin
    public string FlagActive { get; set; } = "1";             // TblRptSv_Sys_User.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblRptSv_Sys_User.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblRptSv_Sys_User.LogLUBy
}

/// <summary>Phân quyền Report Server. Port 1:1 <c>TblRptSv_Sys_Access</c>.</summary>
public class RptSvSysAccess : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string GroupCode { get; set; } = "";               // TblRptSv_Sys_Access.GroupCode
    public string ObjectCode { get; set; } = "";              // TblRptSv_Sys_Access.ObjectCode
    public string? GroupName { get; set; } // Tên nhóm quyền báo cáo
    public string? ObjectName { get; set; } // Tên báo cáo / Chức năng
    public bool CanView { get; set; } = true; // Quyền xem
    public bool CanExportExcel { get; set; } = true; // Quyền xuất Excel/PDF
    public string? DataScope { get; set; } // Phạm vi dữ liệu
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Chứng thư số (CKS) người dùng. Port 1:1 <c>TblSys_UserCKS</c>.</summary>
public class SysUserCks : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string UserCode { get; set; } = "";                // TblSys_UserCKS.UserCode
    public string CANumber { get; set; } = "";                // TblSys_UserCKS.CANumber — Số serial CKS
    public string? CAOrg { get; set; }                        // TblSys_UserCKS.CAOrg — Tổ chức cấp CKS
    public string? CAEffDTimeUTCStart { get; set; }           // TblSys_UserCKS.CAEffDTimeUTCStart
    public string? CAEffDTimeUTCEnd { get; set; }             // TblSys_UserCKS.CAEffDTimeUTCEnd
    public string FlagActive { get; set; } = "1";             // TblSys_UserCKS.FlagActive
}

/// <summary>Đại lý / Chi nhánh (Mst_Agent). Port 1:1 <c>TblMst_Agent</c>.</summary>
public class MstAgent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string AgentCode { get; set; } = "";               // TblMst_Agent.AgentCode
    public string? NetworkID { get; set; }                    // TblMst_Agent.NetworkID
    public string? ProvinceCode { get; set; }                 // TblMst_Agent.ProvinceCode
    public string? DistrictCode { get; set; }                 // TblMst_Agent.DistrictCode
    public string AgentName { get; set; } = "";               // TblMst_Agent.AgentName
    public string? AgentAddress { get; set; }                 // TblMst_Agent.AgentAddress
    public string FlagActive { get; set; } = "1";             // TblMst_Agent.FlagActive
}

/// <summary>Loại khách hàng NNT. Port 1:1 <c>TblMst_CustomerNNTType</c>.</summary>
public class MstCustomerNntType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CustomerNNTType { get; set; } = "";         // TblMst_CustomerNNTType.CustomerNNTType
    public string? NetworkID { get; set; }                    // TblMst_CustomerNNTType.NetworkID
    public string CustomerNNTTypeName { get; set; } = "";     // TblMst_CustomerNNTType.CustomerNNTTypeName
    public string? Remark { get; set; }                       // TblMst_CustomerNNTType.Remark
    public string FlagActive { get; set; } = "1";             // TblMst_CustomerNNTType.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_CustomerNNTType.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_CustomerNNTType.LogLUBy
    public string? TaxGroupCode { get; set; } // Nhóm đối tượng thuế
    public bool InvoiceRequired { get; set; } = true; // Bắt buộc xuất HĐĐT
    public int DefaultPaymentTermDays { get; set; } = 15; // Hạn thanh toán (ngày)
    public decimal CreditLimitVnd { get; set; } = 0; // Hạn mức công nợ (VNĐ)
}
