namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 7 — Cụm 4: Cpn_CampaignAgent / Cpn_CampaignCustomerCallHist):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_CampaignAgent.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Cpn_CampaignCustomerCallHist .cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (TblCpn_CampaignAgent, TblCpn_CampaignCustomerCallHist)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs (Cpn_CampaignAgent_Get, Cpn_CampaignCustomerCallHist_Get)
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs (Cpn_CampaignAgent_*, Cpn_CampaignCustomerCallHist_*).</summary>
public static class CpnCampaignCallErr
{
    public const string Cpn_CampaignAgent_Get = "ErridnSkyCS.Cpn_CampaignAgent_Get";
    public const string Cpn_CampaignCustomerCallHist_Get = "ErridnSkyCS.Cpn_CampaignCustomerCallHist_Get";
    public const string Cpn_Campaign_CheckDB_CampaignCodeNotFound = "ErridnSkyCS.Cpn_Campaign_CheckDB_CampaignCodeNotFound";
}

/// <summary>
/// Phân bổ Agent vào chiến dịch. Port 1:1 <c>Cpn_CampaignAgent.cs</c> &amp; <c>TblCpn_CampaignAgent</c> (Const.Main.cs:4613).
/// </summary>
public class CpnCampaignAgent : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";            // Cpn_CampaignAgent.cs:11
    public string? OrgID { get; set; }                        // Cpn_CampaignAgent.cs:12 -> SrcOrgID
    public string AgentCode { get; set; } = "";               // Cpn_CampaignAgent.cs:13
    public string? AgentName { get; set; }                    // Cpn_CampaignAgent.cs:17
    public string? LogLUDTimeUTC { get; set; }                // Cpn_CampaignAgent.cs:14
    public string? LogLUBy { get; set; }                      // Cpn_CampaignAgent.cs:15
    public string? ExtensionNo { get; set; } // Số máy nhánh VoIP
    public string? QueueCode { get; set; } // Hàng đợi tổng đài
    public string? DepartmentCode { get; set; } // Mã phòng ban
    public int AssignedQuota { get; set; } = 50; // Chỉ tiêu khách hàng
    public int CompletedCount { get; set; } = 0; // Số khách đã gọi xong
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
}

/// <summary>
/// Lịch sử cuộc gọi chiến dịch CSKH. Port 1:1 <c>Cpn_CampaignCustomerCallHist .cs</c> &amp; <c>TblCpn_CampaignCustomerCallHist</c> (Const.Main.cs:4640).
/// </summary>
public class CpnCampaignCustomerCallHist : IOrgOwned
{
    public int Id { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid OrgId { get; set; }

    public string CallOutDTimeUTC { get; set; } = "";         // Cpn_CampaignCustomerCallHist.cs:11
    public string? OrgID { get; set; }                        // Cpn_CampaignCustomerCallHist.cs:12 -> SrcOrgID
    public string AgentCode { get; set; } = "";               // Cpn_CampaignCustomerCallHist.cs:13
    public string CustomerPhoneNo { get; set; } = "";         // Cpn_CampaignCustomerCallHist.cs:14
    public string CampaignCode { get; set; } = "";            // Cpn_CampaignCustomerCallHist.cs:15
    public string? NetworkID { get; set; }                    // Cpn_CampaignCustomerCallHist.cs:16
    public string? RecordFileName { get; set; }               // Cpn_CampaignCustomerCallHist.cs:17
    public string? RecordFilePath { get; set; }               // Cpn_CampaignCustomerCallHist.cs:18
    public int CallTime { get; set; }                         // Cpn_CampaignCustomerCallHist.cs:19 (giây)
    public string CampaignCustomerCallStatus { get; set; } = "PENDING"; // Cpn_CampaignCustomerCallHist.cs:20
    public string? CustomerFeedBack { get; set; }             // Cpn_CampaignCustomerCallHist.cs:21
    public string? CustomerCallJsonInfo { get; set; }         // Cpn_CampaignCustomerCallHist.cs:22
    public string? Remark { get; set; }                       // Cpn_CampaignCustomerCallHist.cs:23
    public string? LogLUDTimeUTC { get; set; }                // Cpn_CampaignCustomerCallHist.cs:24
    public string? LogLUBy { get; set; }                      // Cpn_CampaignCustomerCallHist.cs:25
}
