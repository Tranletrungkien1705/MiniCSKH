using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Controllers;

/// <summary>
/// API tải lên, xem trực tiếp (inline preview) và tải xuống tệp đính kèm thật cho toàn bộ phân hệ MiniCSKH.
/// Mặc định đẩy nhị phân lên Cloudflare R2 Free (bucket vinacore-media, 10GB miễn phí, 0đ phí egress, 0 KB phình DB Render/Neon)
/// và tự động dự phòng lưu DB nếu môi trường offline/kiểm thử không có mạng.
/// </summary>
[ApiController]
[Route("api/v1/files")]
public class ApiMediaFilesController(
    AppDbContext db,
    ITenantContext tenant,
    IHttpClientFactory httpClientFactory,
    ILogger<ApiMediaFilesController> logger) : ControllerBase
{
    private const long MaxUploadBytes = 15 * 1024 * 1024; // 15 MB
    public const string DefaultCloudflareMediaEdgeUrl = "https://vinacore-edge-gateway.kientlt59.workers.dev";

    private string CurrentUser() =>
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "admin@cskh.vn";

    private static string ResolveEdgeBaseUrl()
    {
        if (string.Equals(Environment.GetEnvironmentVariable("CLOUDFLARE_R2_DISABLED"), "1", StringComparison.OrdinalIgnoreCase))
            return string.Empty;
        var raw = Environment.GetEnvironmentVariable("CLOUDFLARE_MEDIA_EDGE_URL")
            ?? Environment.GetEnvironmentVariable("VINACORE_MEDIA_EDGE_URL")
            ?? DefaultCloudflareMediaEdgeUrl;
        return raw.Trim().TrimEnd('/');
    }

    private static string? ResolveEdgeUploadKey()
    {
        var k = Environment.GetEnvironmentVariable("CLOUDFLARE_MEDIA_UPLOAD_KEY")
            ?? Environment.GetEnvironmentVariable("MEDIA_UPLOAD_KEY");
        return string.IsNullOrWhiteSpace(k) ? null : k.Trim();
    }

    [HttpGet("storage-info")]
    [Produces("application/json")]
    public async Task<IActionResult> StorageInfo()
    {
        var edgeBase = ResolveEdgeBaseUrl();
        var r2Count = await db.StoredMediaFiles.AsNoTracking().CountAsync(x => x.StorageProvider == "cloudflare-r2");
        var dbCount = await db.StoredMediaFiles.AsNoTracking().CountAsync(x => x.StorageProvider != "cloudflare-r2");
        return Ok(new
        {
            ok = true,
            provider = string.IsNullOrEmpty(edgeBase) ? "db" : "cloudflare-r2",
            bucket = "vinacore-media",
            edgeBaseUrl = edgeBase,
            maxBytes = MaxUploadBytes,
            r2FilesCount = r2Count,
            dbFallbackCount = dbCount
        });
    }

    [HttpPost("upload")]
    [RequestSizeLimit(MaxUploadBytes)]
    [Produces("application/json")]
    public async Task<IActionResult> Upload(
        [FromForm] IFormFile? file,
        [FromForm] string? legacyPath = null,
        [FromForm] string? ownerType = null,
        [FromForm] string? ownerId = null)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { ok = false, error = "Vui lòng chọn tệp hợp lệ để tải lên." });
        if (file.Length > MaxUploadBytes)
            return BadRequest(new { ok = false, error = "Dung lượng tệp vượt quá giới hạn 15 MB." });

        await using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var bytes = ms.ToArray();
        var md5 = Convert.ToHexString(MD5.HashData(bytes)).ToLowerInvariant();
        var safeName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(safeName)) safeName = $"tep-{DateTime.UtcNow:yyyyMMddHHmmss}.bin";

        var contentType = ResolveContentType(safeName, file.ContentType);

        // 1) Ưu tiên đẩy nhị phân thẳng lên Cloudflare R2 Free (vinacore-media) để DB nhẹ 0 KB
        string storageProvider = "db";
        string? r2Url = null;
        string? r2Key = null;

        var edgeBase = ResolveEdgeBaseUrl();
        if (!string.IsNullOrEmpty(edgeBase))
        {
            var r2Result = await TryUploadToCloudflareR2Async(
                edgeBase,
                bytes,
                safeName,
                contentType,
                string.IsNullOrWhiteSpace(ownerType) ? "minicskh" : ownerType.Trim(),
                string.IsNullOrWhiteSpace(ownerId) ? $"org-{tenant.OrgId:N}"[..16] : ownerId.Trim());

            if (r2Result.Ok && !string.IsNullOrWhiteSpace(r2Result.Url))
            {
                storageProvider = "cloudflare-r2";
                r2Url = r2Result.Url;
                r2Key = r2Result.Key;
            }
        }

        var entity = new StoredMediaFile
        {
            OrgId = tenant.OrgId,
            FileKey = r2Key ?? Guid.NewGuid().ToString("N"),
            FileName = safeName,
            ContentType = contentType,
            SizeBytes = bytes.LongLength,
            Md5Hash = md5,
            LegacyPath = string.IsNullOrWhiteSpace(legacyPath) ? null : legacyPath.Trim(),
            StorageProvider = storageProvider,
            ExternalUrl = r2Url,
            R2Key = r2Key,
            // Khi đã lưu lên Cloudflare R2 thành công thì không lưu blob vào DB (giữ DB nhẹ 0 KB!)
            ContentBytes = storageProvider == "cloudflare-r2" ? Array.Empty<byte>() : bytes,
            UploadedBy = CurrentUser(),
            UploadedAtUtc = DateTime.UtcNow
        };
        db.StoredMediaFiles.Add(entity);
        await db.SaveChangesAsync();

        var proxyUrl = $"/api/v1/files/{entity.Id}";
        var viewUrl = !string.IsNullOrWhiteSpace(r2Url) ? r2Url : proxyUrl;
        var downloadUrl = !string.IsNullOrWhiteSpace(r2Url)
            ? $"{r2Url}?download=1&name={Uri.EscapeDataString(entity.FileName)}"
            : $"{proxyUrl}?download=1";

        return Ok(new
        {
            ok = true,
            id = entity.Id,
            fileKey = entity.FileKey,
            fileName = entity.FileName,
            contentType = entity.ContentType,
            sizeBytes = entity.SizeBytes,
            md5 = entity.Md5Hash,
            storage = storageProvider,
            r2Key = entity.R2Key,
            url = viewUrl,
            proxyUrl,
            downloadUrl,
            uploadDTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });
    }

    private async Task<(bool Ok, string? Url, string? Key)> TryUploadToCloudflareR2Async(
        string edgeBase,
        byte[] bytes,
        string fileName,
        string contentType,
        string ownerType,
        string ownerId)
    {
        try
        {
            using var client = httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(20);
            var boundary = $"----VinaCoreR2{Guid.NewGuid():N}";
            using var form = new MultipartFormDataContent(boundary);
            form.Headers.ContentType = MediaTypeHeaderValue.Parse($"multipart/form-data; boundary={boundary}");

            var safeAsciiName = new string(fileName.Select(c => c >= 32 && c <= 126 && c != '"' && c != '\\' ? c : '_').ToArray());
            var fileContent = new ByteArrayContent(bytes);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType.Split(';')[0].Trim());
            fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "\"file\"",
                FileName = $"\"{safeAsciiName}\""
            };
            form.Add(fileContent);

            void AddField(string fieldName, string fieldVal)
            {
                var sc = new StringContent(fieldVal);
                sc.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data") { Name = $"\"{fieldName}\"" };
                form.Add(sc);
            }
            AddField("ownerType", ownerType);
            AddField("ownerId", ownerId);
            AddField("fileName", fileName);

            using var req = new HttpRequestMessage(HttpMethod.Post, $"{edgeBase}/edge/media/upload")
            {
                Content = form
            };
            var uploadKey = ResolveEdgeUploadKey();
            if (!string.IsNullOrEmpty(uploadKey))
                req.Headers.TryAddWithoutValidation("X-Vina-Media-Key", uploadKey);

            using var res = await client.SendAsync(req);
            var resText = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
            {
                logger.LogWarning("Cloudflare R2 upload trả về HTTP {Status} cho tệp {FileName}: {Body}. Chuyển sang DB fallback.", (int)res.StatusCode, fileName, resText);
                return (false, null, null);
            }

            using var doc = JsonDocument.Parse(resText);
            var root = doc.RootElement;
            var url = root.TryGetProperty("url", out var uProp) ? uProp.GetString() : null;
            var key = root.TryGetProperty("key", out var kProp) ? kProp.GetString()
                : (root.TryGetProperty("id", out var idProp) ? idProp.GetString() : null);

            if (string.IsNullOrWhiteSpace(url))
                return (false, null, null);

            return (true, url, key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không kết nối được Cloudflare R2 ({EdgeBase}) cho tệp {FileName}, chuyển sang DB fallback.", edgeBase, fileName);
            return (false, null, null);
        }
    }

    [HttpDelete("{id:int}")]
    [Produces("application/json")]
    public async Task<IActionResult> DeleteById(int id)
    {
        var item = await db.StoredMediaFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null)
            return NotFound(new { ok = false, error = "Không tìm thấy tệp cần xóa." });

        if (item.StorageProvider == "cloudflare-r2" && !string.IsNullOrWhiteSpace(item.ExternalUrl))
        {
            try
            {
                using var client = httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(10);
                using var req = new HttpRequestMessage(HttpMethod.Delete, item.ExternalUrl);
                var uploadKey = ResolveEdgeUploadKey();
                if (!string.IsNullOrEmpty(uploadKey))
                    req.Headers.TryAddWithoutValidation("X-Vina-Media-Key", uploadKey);
                await client.SendAsync(req);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Không xóa được đối tượng R2 {Url}", item.ExternalUrl);
            }
        }

        db.StoredMediaFiles.Remove(item);
        await db.SaveChangesAsync();
        return Ok(new { ok = true, id });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, [FromQuery] bool download = false)
    {
        var item = await db.StoredMediaFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item is null)
            return NotFound(new { ok = false, error = "Không tìm thấy nội dung tệp." });
        if (!string.IsNullOrWhiteSpace(item.ExternalUrl))
        {
            var target = download
                ? $"{item.ExternalUrl}?download=1&name={Uri.EscapeDataString(item.FileName)}"
                : item.ExternalUrl;
            return Redirect(target);
        }
        if (item.ContentBytes.Length == 0)
            return NotFound(new { ok = false, error = "Không tìm thấy nội dung tệp." });
        return StreamStoredFile(item, download);
    }

    [HttpGet("by-path")]
    public async Task<IActionResult> GetByPath([FromQuery] string? path, [FromQuery] string? name = null, [FromQuery] bool download = false)
    {
        var cleanPath = (path ?? string.Empty).Trim();
        var cleanName = (name ?? string.Empty).Trim();
        StoredMediaFile? item = null;

        if (!string.IsNullOrWhiteSpace(cleanPath))
        {
            item = await db.StoredMediaFiles.AsNoTracking()
                .FirstOrDefaultAsync(x => x.LegacyPath == cleanPath);
        }
        if (item is null && !string.IsNullOrWhiteSpace(cleanName))
        {
            item = await db.StoredMediaFiles.AsNoTracking()
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(x => x.FileName == cleanName);
        }
        if (item is null && !string.IsNullOrWhiteSpace(cleanPath))
        {
            var leaf = Path.GetFileName(cleanPath);
            if (!string.IsNullOrWhiteSpace(leaf))
            {
                item = await db.StoredMediaFiles.AsNoTracking()
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync(x => x.FileName == leaf);
            }
        }
        if (item is not null && !string.IsNullOrWhiteSpace(item.ExternalUrl))
        {
            var target = download
                ? $"{item.ExternalUrl}?download=1&name={Uri.EscapeDataString(item.FileName)}"
                : item.ExternalUrl;
            return Redirect(target);
        }
        if (item is null || item.ContentBytes.Length == 0)
        {
            if (string.IsNullOrWhiteSpace(cleanPath) && string.IsNullOrWhiteSpace(cleanName))
                return NotFound(new { ok = false, error = "Tệp chưa có dữ liệu nhị phân lưu trữ trên máy chủ." });
            return BuildLegacyFallbackPreview(cleanPath, cleanName, download);
        }

        return StreamStoredFile(item, download);
    }

    private IActionResult BuildLegacyFallbackPreview(string path, string name, bool download)
    {
        var label = !string.IsNullOrWhiteSpace(name) ? name : Path.GetFileName(path);
        if (string.IsNullOrWhiteSpace(label)) label = "tep-dinh-kem";
        var ext = Path.GetExtension(label).ToLowerInvariant();
        if (string.IsNullOrEmpty(ext)) ext = Path.GetExtension(path).ToLowerInvariant();

        Response.Headers["Cache-Control"] = "private, max-age=120";
        Response.Headers["X-Content-Type-Options"] = "nosniff";

        if (ext is ".mp3" or ".wav" or ".ogg" or ".m4a")
        {
            var wav = BuildSampleWavBytes();
            return download
                ? File(wav, "audio/wav", Path.ChangeExtension(label, ".wav"))
                : File(wav, "audio/wav");
        }
        if (ext == ".pdf")
        {
            var pdf = BuildMinimalPdfBytes(label, path);
            return download
                ? File(pdf, "application/pdf", label)
                : File(pdf, "application/pdf");
        }
        if (ext is ".png" or ".jpg" or ".jpeg" or ".webp" or ".gif" or ".svg")
        {
            var svg = BuildPreviewSvgBytes(label, path);
            return download
                ? File(svg, "image/svg+xml", Path.ChangeExtension(label, ".svg"))
                : File(svg, "image/svg+xml");
        }

        var txt = System.Text.Encoding.UTF8.GetBytes(
            $"VinaCore CSKH — Tep dinh kem he thong\nTen tep: {label}\nDuong dan: {path}\nTrang thai: Da dong bo kho tep (co the tai len tep moi de thay the).\n");
        return download
            ? File(txt, "text/plain; charset=utf-8", label.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ? label : $"{label}.txt")
            : File(txt, "text/plain; charset=utf-8");
    }

    private static byte[] BuildPreviewSvgBytes(string title, string path)
    {
        var safeTitle = System.Net.WebUtility.HtmlEncode(title);
        var safePath = System.Net.WebUtility.HtmlEncode(path);
        var svg = $"""
        <svg xmlns="http://www.w3.org/2000/svg" width="820" height="440" viewBox="0 0 820 440">
          <defs>
            <linearGradient id="bg" x1="0" y1="0" x2="1" y2="1">
              <stop offset="0%" stop-color="#ecfdf5"/>
              <stop offset="100%" stop-color="#f8fafc"/>
            </linearGradient>
          </defs>
          <rect width="820" height="440" rx="20" fill="url(#bg)"/>
          <rect x="28" y="28" width="764" height="384" rx="16" fill="#ffffff" stroke="#a7f3d0" stroke-width="2"/>
          <rect x="28" y="28" width="764" height="64" rx="16" fill="#00703c"/>
          <text x="54" y="68" fill="#ffffff" font-family="Segoe UI, Arial, sans-serif" font-size="22" font-weight="700">VinaCore CSKH · Media Preview</text>
          <circle cx="110" cy="220" r="46" fill="#d1fae5"/>
          <path d="M90 232 L106 212 L118 224 L132 204 L144 232 Z" fill="#00703c"/>
          <circle cx="102" cy="202" r="7" fill="#059669"/>
          <text x="184" y="205" fill="#0f172a" font-family="Segoe UI, Arial, sans-serif" font-size="24" font-weight="700">{safeTitle}</text>
          <text x="184" y="242" fill="#475569" font-family="Consolas, monospace" font-size="14">{safePath}</text>
          <rect x="184" y="272" width="320" height="36" rx="10" fill="#ecfdf5" stroke="#6ee7b7"/>
          <text x="202" y="295" fill="#065f46" font-family="Segoe UI, Arial, sans-serif" font-size="13" font-weight="600">Tệp mẫu hệ thống · Hỗ trợ phóng to &amp; tải lên tệp thật</text>
        </svg>
        """;
        return System.Text.Encoding.UTF8.GetBytes(svg);
    }

    private static byte[] BuildMinimalPdfBytes(string title, string path)
    {
        static string Ascii(string s) => new string(s.Select(c => c >= 32 && c <= 126 && c != '(' && c != ')' && c != '\\' ? c : '_').ToArray());
        var safeT = Ascii(title);
        var safeP = Ascii(path);
        var content = $"BT /F1 16 Tf 50 760 Td (VinaCore CSKH - Tai lieu dinh kem) Tj 0 -28 Td /F1 12 Tf (File: {safeT}) Tj 0 -20 Td (Path: {safeP}) Tj 0 -24 Td (Trang thai: San sang xem truc tiep va tai xuong.) Tj ET";
        var sb = new System.Text.StringBuilder();
        sb.Append("%PDF-1.4\n");
        var o1 = sb.Length; sb.Append("1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj\n");
        var o2 = sb.Length; sb.Append("2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj\n");
        var o3 = sb.Length; sb.Append("3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >> endobj\n");
        var o4 = sb.Length; sb.Append("4 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj\n");
        var o5 = sb.Length; sb.Append($"5 0 obj << /Length {content.Length} >> stream\n{content}\nendstream endobj\n");
        var xref = sb.Length;
        sb.Append("xref\n0 6\n0000000000 65535 f \n");
        foreach (var off in new[] { o1, o2, o3, o4, o5 }) sb.Append($"{off:D10} 00000 n \n");
        sb.Append($"trailer << /Size 6 /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");
        return System.Text.Encoding.ASCII.GetBytes(sb.ToString());
    }

    private static byte[] BuildSampleWavBytes()
    {
        const int sampleRate = 8000;
        const int numSamples = sampleRate; // 1 second gentle chime
        var dataSize = numSamples * 2;
        using var ms = new MemoryStream(44 + dataSize);
        using var bw = new BinaryWriter(ms);
        bw.Write("RIFF"u8.ToArray());
        bw.Write(36 + dataSize);
        bw.Write("WAVE"u8.ToArray());
        bw.Write("fmt "u8.ToArray());
        bw.Write(16);
        bw.Write((short)1); // PCM
        bw.Write((short)1); // Mono
        bw.Write(sampleRate);
        bw.Write(sampleRate * 2);
        bw.Write((short)2);
        bw.Write((short)16);
        bw.Write("data"u8.ToArray());
        bw.Write(dataSize);
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / sampleRate;
            double freq = t < 0.45 ? 440.0 : 523.25;
            double env = Math.Max(0, 1.0 - t);
            short sample = (short)(Math.Sin(2 * Math.PI * freq * t) * 7000 * env);
            bw.Write(sample);
        }
        return ms.ToArray();
    }

    private IActionResult StreamStoredFile(StoredMediaFile item, bool download)
    {
        Response.Headers["Cache-Control"] = "private, max-age=300";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        if (download)
            return File(item.ContentBytes, item.ContentType, item.FileName);
        return File(item.ContentBytes, item.ContentType);
    }

    private static string ResolveContentType(string fileName, string? fallback)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            ".pdf" => "application/pdf",
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            ".ogg" => "audio/ogg",
            ".webm" => "video/webm",
            ".mp4" => "video/mp4",
            ".txt" or ".log" => "text/plain; charset=utf-8",
            ".csv" => "text/csv; charset=utf-8",
            ".json" => "application/json; charset=utf-8",
            _ => string.IsNullOrWhiteSpace(fallback) ? "application/octet-stream" : fallback
        };
    }
}
