using System.ComponentModel.DataAnnotations;
using MiniCSKH.Data;

namespace MiniCSKH.Models;

/// <summary>Kho lưu nhị phân tệp đính kèm thật trong DB (SQLite &amp; Neon PostgreSQL — bền vững qua restart Render).</summary>
public class StoredMediaFile
{
    public int Id { get; set; }
    public Guid OrgId { get; set; } = TenantContext.DefaultOrgId;

    [MaxLength(160)]
    public string FileKey { get; set; } = string.Empty;

    [MaxLength(260)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string ContentType { get; set; } = "application/octet-stream";

    public long SizeBytes { get; set; }

    [MaxLength(64)]
    public string Md5Hash { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? LegacyPath { get; set; }

    /// <summary>Nhà cung cấp lưu trữ: "cloudflare-r2" (mặc định — 0 KB DB) hoặc "db" (dự phòng offline).</summary>
    [MaxLength(32)]
    public string StorageProvider { get; set; } = "db";

    /// <summary>Đường dẫn CDN trực tiếp trên Cloudflare R2 (https://vinacore-edge-gateway.kientlt59.workers.dev/edge/media/...).</summary>
    [MaxLength(600)]
    public string? ExternalUrl { get; set; }

    /// <summary>Khóa đối tượng (object key) trong bucket R2 vinacore-media để xóa dọn rác khi cần.</summary>
    [MaxLength(260)]
    public string? R2Key { get; set; }

    public byte[] ContentBytes { get; set; } = Array.Empty<byte>();

    [MaxLength(120)]
    public string UploadedBy { get; set; } = "system";

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
}
