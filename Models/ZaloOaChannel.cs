using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 10 — Cụm 3: Zalo OA, NSGate, Mẫu Zalo ZNS & Cấu hình ảnh riêng):
//   - 12.Dev.Common/idn.SkyCS.Common/Models/NSGate/MstSv_Mst_OA.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/NSGate/Zalo_Account.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Zalo/ZaloOA.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Zalo/ZaloTemplateDtl.cs & ZaloTemplateSpec.cs
//   - 12.Dev.Common/idn.SkyCS.Common/Models/Mst_ImagePrivateConfig.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class ZaloOaChannelErr
{
    public const string MstSv_Mst_OA_GetByOAIDX = "ErridnSkyCS.MstSv_Mst_OA_GetByOAIDX";
    public const string Mst_ChannelZalo_CheckDB_OrgIDNotFound = "ErridnSkyCS.Mst_ChannelZalo_CheckDB_OrgIDNotFound";
    public const string Mst_ChannelZalo_CheckDB_OrgIDExist = "ErridnSkyCS.Mst_ChannelZalo_CheckDB_OrgIDExist";
    public const string Mst_ChannelZalo_CheckDB_FlagActiveNotMatched = "ErridnSkyCS.Mst_ChannelZalo_CheckDB_FlagActiveNotMatched";
    public const string Mst_ImagePrivateConfig_Get = "ErridnSkyCS.Mst_ImagePrivateConfig_Get";
    public const string Cpn_ZaloCampaign_Add_InvalidIDZNS = "ErridnSkyCS.Cpn_ZaloCampaign_AddForCpnWrtExpiry_InvalidIDZNS";
}

/// <summary>
/// Master OA trên NSGate. Port 1:1 <c>NSGate/MstSv_Mst_OA.cs</c>.
/// </summary>
public class MstSvMstOa : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string OAID { get; set; } = "";                    // MstSv_Mst_OA.cs:11 — Mã OA
    public string OAName { get; set; } = "";                  // MstSv_Mst_OA.cs:12 — Tên OA
    public string? NetworkID { get; set; }                    // MstSv_Mst_OA.cs:13
    public string? SrcOrgID { get; set; }                     // MstSv_Mst_OA.cs:14 (OrgID -> SrcOrgID)
    public string? CoreAddr { get; set; }                     // MstSv_Mst_OA.cs:15
    public string? PingAddr { get; set; }                     // MstSv_Mst_OA.cs:16
    public string? XSysAddr { get; set; }                     // MstSv_Mst_OA.cs:17
    public string? WSUrlAddr { get; set; }                    // MstSv_Mst_OA.cs:18
    public string? DBUrlAddr { get; set; }                    // MstSv_Mst_OA.cs:19
    public string FlagActive { get; set; } = "1";             // MstSv_Mst_OA.cs:20
    public string? LogLUDTimeUTC { get; set; }                // MstSv_Mst_OA.cs:21
    public string? LogLUBy { get; set; }                      // MstSv_Mst_OA.cs:22
}

/// <summary>
/// Tài khoản người dùng Zalo (NSGate). Port 1:1 <c>NSGate/Zalo_Account.cs</c>.
/// </summary>
public class ZaloAccount : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string User_id { get; set; } = "";                 // Zalo_Account.cs:11 — Zalo User ID
    public string? User_id_by_app { get; set; }               // Zalo_Account.cs:12 — ID theo App
    public string? Avatar { get; set; }                       // Zalo_Account.cs:13
    public string? User_gender { get; set; }                  // Zalo_Account.cs:14
    public string Display_name { get; set; } = "";            // Zalo_Account.cs:15 — Tên hiển thị
    public string? Birth_date { get; set; }                   // Zalo_Account.cs:16
    public string Isfollow { get; set; } = "1";               // Zalo_Account.cs:17 — Trạng thái quan tâm
    public string? LogLUDTimeUTC { get; set; }                // Zalo_Account.cs:18
    public string? LogLUBy { get; set; }                      // Zalo_Account.cs:19
}

/// <summary>
/// Kênh kết nối Zalo OA (Token &amp; trạng thái). Port 1:1 <c>Zalo/ZaloOA.cs</c>.
/// </summary>
public class ZaloOaConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public long SrcZaloOaId { get; set; }                     // ZaloOA.cs:11 (Id -> SrcZaloOaId)
    public long SrcOrgID { get; set; }                        // ZaloOA.cs:13 (OrgId -> SrcOrgID)
    public string ZaloId { get; set; } = "";                  // ZaloOA.cs:15 — Zalo OA ID
    [JsonIgnore]
    public string? AccessToken { get; set; }                  // ZaloOA.cs:17 — ẩn khỏi JSON GET
    public string Name { get; set; } = "";                    // ZaloOA.cs:19 — Tên OA
    public string? Image { get; set; }                        // ZaloOA.cs:21
    public string? Detail { get; set; }                       // ZaloOA.cs:23
    public bool IsActive { get; set; } = true;                // ZaloOA.cs:25
}

/// <summary>
/// Chi tiết Mẫu tin nhắn Zalo ZNS. Port 1:1 <c>Zalo/ZaloTemplateDtl.cs</c> &amp; <c>ZaloTemplateSpec.cs</c>.
/// </summary>
public class ZaloTemplateDtlRec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TemplateId { get; set; } = "";              // ZaloTemplateDtl.cs:11 (templateId)
    public string TemplateName { get; set; } = "";            // ZaloTemplateDtl.cs:12 (templateName)
    public string Status { get; set; } = "ENABLE";            // ZaloTemplateDtl.cs:13 (status)
    public string? ListParamsJson { get; set; }               // ZaloTemplateDtl.cs:14 (List<ZaloTemplateSpec> JSON)
    public int Timeout { get; set; }                          // ZaloTemplateDtl.cs:15 (timeout)
    public string? PreviewUrl { get; set; }                   // ZaloTemplateDtl.cs:16 (previewUrl)
    public string? TemplateQuality { get; set; }              // ZaloTemplateDtl.cs:17 (templateQuality)
    public string? TemplateTag { get; set; }                  // ZaloTemplateDtl.cs:18 (templateTag)
    public decimal Price { get; set; }                        // ZaloTemplateDtl.cs:19 (price)
    public string? ApplyTemplateQuota { get; set; }           // ZaloTemplateDtl.cs:20 (applyTemplateQuota)
}

/// <summary>
/// Cấu hình danh sách ảnh riêng theo Network. Port 1:1 <c>Mst_ImagePrivateConfig.cs</c>.
/// </summary>
public class MstImagePrivateConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string NetworkID { get; set; } = "";               // Mst_ImagePrivateConfig.cs:11
    public string? JsonListImage { get; set; }                // Mst_ImagePrivateConfig.cs:12 — JSON danh sách ảnh
    public string? StorageProvider { get; set; } // Nhà cung cấp lưu trữ
    public string? PrivateBucketName { get; set; } // Tên Bucket riêng tư
    public int MaxFileSizeMb { get; set; } = 10; // Dung lượng tối đa (MB)
    public string? AllowedExtensions { get; set; } // Định dạng cho phép
    public bool WatermarkEnabled { get; set; } = true; // Đóng dấu bản quyền
    public int RetentionDays { get; set; } = 365; // Thời hạn lưu trữ (ngày)
    public string FlagActive { get; set; } = "1"; // Trạng thái hoạt động
    public string? LogLUDTimeUTC { get; set; } // Ngày cập nhật
}
