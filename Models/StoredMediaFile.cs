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

    public byte[] ContentBytes { get; set; } = Array.Empty<byte>();

    [MaxLength(120)]
    public string UploadedBy { get; set; } = "system";

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
}
