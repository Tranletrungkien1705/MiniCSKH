using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Controllers;
using MiniCSKH.Data;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

public class GapClosureP1P3Tests
{
    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MiniCSKH.csproj")))
            dir = dir.Parent;
        return dir?.FullName ?? Directory.GetCurrentDirectory();
    }

    private static async Task<(AppDbContext db, SqliteConnection conn)> NewRichSeededDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);
        return (db, conn);
    }

    private static JsonElement ParseJsArrayExport(string path)
    {
        var raw = File.ReadAllText(path, Encoding.UTF8);
        var start = raw.IndexOf('[');
        var end = raw.LastIndexOf(']');
        Assert.True(start >= 0 && end > start, $"File {path} must contain a JSON array.");
        using var doc = JsonDocument.Parse(raw[start..(end + 1)]);
        return doc.RootElement.Clone();
    }

    [Fact]
    public void CatalogRegistry_HasZeroThinScreens_And_RichDomainFields()
    {
        var root = FindRepoRoot();
        var path = Path.Combine(root, "clientapp", "src", "data", "catalogRegistry.js");
        var arr = ParseJsArrayExport(path);
        Assert.Equal(210, arr.GetArrayLength());

        var thinIds = new List<string>();
        var fieldCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in arr.EnumerateArray())
        {
            var id = item.GetProperty("id").GetString() ?? "";
            var fields = item.GetProperty("fields");
            var count = fields.GetArrayLength();
            fieldCounts[id] = count;
            if (count <= 4)
                thinIds.Add($"{id}({count})");
        }

        Assert.Empty(thinIds);

        var mustBeRich = new[]
        {
            "sys-access", "sys-groups", "et-ticket-org", "customer-dynamic-field",
            "image-private-config", "mst-sys-config", "notify-integration-map-user-notify",
            "seq-common", "seq-msg-id", "sys-ability-view-call", "cpn-campaign-agent", "customer-in-group"
        };
        foreach (var key in mustBeRich)
        {
            Assert.True(fieldCounts.TryGetValue(key, out var cnt), $"Missing catalog entry {key}");
            Assert.True(cnt >= 8, $"Catalog '{key}' should have >= 8 fields after enrichment, found {cnt}.");
        }
    }

    [Fact]
    public async Task ReportsCatalog_Has34EnrichedEntries_NoJsonColumns_And_ExportsAllToValidXlsxAndPdf()
    {
        var root = FindRepoRoot();
        var path = Path.Combine(root, "clientapp", "src", "data", "reportsCatalog.js");
        var arr = ParseJsArrayExport(path);
        Assert.Equal(34, arr.GetArrayLength());

        var reportIds = new List<string>();
        foreach (var r in arr.EnumerateArray())
        {
            var id = r.GetProperty("id").GetString() ?? "";
            reportIds.Add(id);
            Assert.False(string.IsNullOrWhiteSpace(r.GetProperty("category").GetString()), $"{id} missing category");
            Assert.False(string.IsNullOrWhiteSpace(r.GetProperty("description").GetString()), $"{id} missing description");

            var cols = r.GetProperty("columns");
            Assert.True(cols.GetArrayLength() >= 5, $"{id} must have >= 5 structured columns.");
            foreach (var col in cols.EnumerateArray())
            {
                var key = col.GetProperty("key").GetString() ?? "";
                Assert.DoesNotContain("json", key, StringComparison.OrdinalIgnoreCase);
            }

            var chart = r.GetProperty("chart");
            Assert.False(string.IsNullOrWhiteSpace(chart.GetProperty("labelKey").GetString()), $"{id} chart.labelKey");
            Assert.False(string.IsNullOrWhiteSpace(chart.GetProperty("barTitle").GetString()), $"{id} chart.barTitle");
            Assert.False(string.IsNullOrWhiteSpace(chart.GetProperty("donutGroupKey").GetString()), $"{id} chart.donutGroupKey");
            Assert.False(string.IsNullOrWhiteSpace(chart.GetProperty("donutTitle").GetString()), $"{id} chart.donutTitle");
        }

        var (db, conn) = await NewRichSeededDbAsync();
        using (conn)
        {
            var exportSvc = new CskhExportService(db);

            Assert.True(await db.RptCpnSurveyTicketResults.CountAsync() >= 3);
            Assert.True(await db.RptCriteriaCreditFundCalls.CountAsync() >= 3);
            Assert.True(await db.RptCriteriaEticketOrgViolateds.CountAsync() >= 3);
            Assert.True(await db.RptEtTicketDetails.CountAsync() >= 3);

            foreach (var id in reportIds)
            {
                var xlsx = await exportSvc.ExportCatalogReportXlsxAsync(id);
                Assert.NotNull(xlsx);
                Assert.True(xlsx!.Length > 500 && xlsx[0] == (byte)'P' && xlsx[1] == (byte)'K',
                    $"Report {id} .xlsx must be valid ZIP/OOXML magic bytes PK.");

                var pdf = await exportSvc.ExportCatalogReportPdfAsync(id);
                Assert.NotNull(pdf);
                Assert.True(pdf!.Length > 500 && Encoding.ASCII.GetString(pdf, 0, 5) == "%PDF-",
                    $"Report {id} .pdf must start with %PDF-.");
            }
        }
    }

    [Fact]
    public void ErrorCodeRegistry_Maps493AuditCodes_PlusNativeSkyCs_And_ApiFiltersWork()
    {
        var registry = new CskhErrorCodeRegistry();
        Assert.Equal(493, registry.AuditMappedCount);
        Assert.True(registry.NativeSkyCsCount >= 10, $"Expected >= 10 native *Err codes, got {registry.NativeSkyCsCount}");
        Assert.True(registry.GetAll().Count >= 503);

        var bltConflict = registry.FindByCode("Blt_BulletinNo_Exist");
        Assert.NotNull(bltConflict);
        Assert.Equal(409, bltConflict!.HttpStatus);

        var canonicalMatch = registry.FindByCode("ErridnSkyCS.Blt_BulletinNo_Exist");
        Assert.NotNull(canonicalMatch);

        var root = FindRepoRoot();
        var tsvPath = Path.Combine(root, "..", "_audit", "ERRCODE_KHONG_DAUVET.tsv");
        if (File.Exists(tsvPath))
        {
            var tsvCodes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var line in File.ReadLines(tsvPath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("ma_loi", StringComparison.OrdinalIgnoreCase))
                    continue;
                var cols = line.Split('\t');
                if (cols.Length >= 1 && !string.IsNullOrWhiteSpace(cols[0]))
                    tsvCodes.Add(cols[0].Trim());
            }
            Assert.Equal(493, tsvCodes.Count);
            foreach (var code in tsvCodes)
                Assert.NotNull(registry.FindByCode(code));
        }

        var ctrl = new ApiErrorCodeController(registry);
        var listRes = Assert.IsType<OkObjectResult>(ctrl.List(q: null, category: null, origin: "ERRCODE_KHONG_DAUVET", httpStatus: null, page: 1, pageSize: 25));
        Assert.NotNull(listRes.Value);

        Assert.IsType<OkObjectResult>(ctrl.GetByCode("Blt_BulletinNo_Exist"));
        Assert.IsType<NotFoundObjectResult>(ctrl.GetByCode("ErrNonExistent_99999"));
        Assert.IsType<BadRequestObjectResult>(ctrl.Resolve(new ErrorCodeResolveReq("")));
        Assert.IsType<OkObjectResult>(ctrl.Resolve(new ErrorCodeResolveReq("Blt_BulletinNo_Exist")));
    }

    [Fact]
    public void Seeder_PostgresMigrations_UseAdoNetDbCommand_NeverExecuteSqlRawAsync()
    {
        var root = FindRepoRoot();
        var seederFiles = new[]
        {
            Path.Combine(root, "Data", "Seeder.cs"),
            Path.Combine(root, "Data", "Seeder.Enrichment.cs")
        };

        var totalText = new StringBuilder();
        foreach (var file in seederFiles)
        {
            Assert.True(File.Exists(file), $"Missing {file}");
            foreach (var rawLine in File.ReadLines(file, Encoding.UTF8))
            {
                var trimmed = rawLine.TrimStart();
                if (trimmed.StartsWith("//", StringComparison.Ordinal)) continue;
                Assert.DoesNotContain("ExecuteSqlRaw", rawLine, StringComparison.OrdinalIgnoreCase);
                totalText.AppendLine(rawLine);
            }
        }

        var combined = totalText.ToString();
        Assert.Contains("CreateCommand()", combined, StringComparison.Ordinal);
        Assert.Contains("ExecuteNonQueryAsync", combined, StringComparison.Ordinal);
    }
}
