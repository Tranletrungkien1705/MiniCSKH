using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using Xunit;

namespace MiniCSKH.Tests;

public sealed class CopilotAndConsentTests
{
    [Fact]
    public async Task ConsentAndRegisterEndpoints_EnforceTier1Validation_AndPersistToDatabase()
    {
        await using var host = await CskhApiHost.StartAsync();
        using var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), UseCookies = true };
        using var http = new HttpClient(handler) { BaseAddress = host.BaseAddress };

        var policyResp = await http.GetAsync("/api/v1/consent/policy");
        Assert.Equal(HttpStatusCode.OK, policyResp.StatusCode);
        var policy = await policyResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("2026.1", policy.GetProperty("policyVersion").GetString());

        // /api/v1/consent/accept -> 400 when Tier 1 false
        var badConsentResp = await http.PostAsJsonAsync("/api/v1/consent/accept", new
        {
            userId = "u-cskh-1",
            email = "chuyenvien1@cskh.vn",
            fullName = "Lê Thị Lan",
            role = "Agent",
            systemCode = "MiniCSKH",
            consentProfileAndLogin = false,
            consentPreferencesAndAiHistory = true,
            policyVersion = "2026.1"
        });
        Assert.Equal(HttpStatusCode.BadRequest, badConsentResp.StatusCode);

        // /api/v1/auth/register -> 400 when Tier 1 false
        var badRegResp = await http.PostAsJsonAsync("/api/v1/auth/register", new
        {
            fullName = "Chuyên viên Mới",
            email = "newagent@cskh.vn",
            password = "secret123",
            phone = "0905556667",
            consentProfileAndLogin = false,
            consentPreferencesAndAiHistory = true
        });
        Assert.Equal(HttpStatusCode.BadRequest, badRegResp.StatusCode);

        // /api/v1/auth/register -> 200 when Tier 1 true, sets cookie + records consent
        var okRegResp = await http.PostAsJsonAsync("/api/v1/auth/register", new
        {
            fullName = "Chuyên viên Mới",
            email = "newagent@cskh.vn",
            password = "secret123",
            phone = "0905556667",
            consentProfileAndLogin = true,
            consentPreferencesAndAiHistory = true,
            policyVersion = "2026.1"
        });
        Assert.Equal(HttpStatusCode.OK, okRegResp.StatusCode);

        // Chưa đăng nhập thì không đọc được hồ sơ đồng thuận của ai, kể cả email vừa đăng ký; bản ghi vẫn phải nằm trong DB
        Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/v1/consent/me?userId=newagent@cskh.vn")).StatusCode);
        await using (var conn = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={host.DbPath};Pooling=False"))
        {
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM \"VinaCoreUserConsents\" WHERE \"Email\" = 'newagent@cskh.vn' AND \"ConsentProfileAndLogin\" = 1";
            Assert.Equal(1L, await cmd.ExecuteScalarAsync());
        }

        // Tự đăng ký chưa được xem dữ liệu khách hàng cho tới khi quản trị viên kích hoạt
        Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/v1/customers")).StatusCode);
        Assert.False((await http.PostAsJsonAsync("/api/v1/auth/login", new { email = "newagent@cskh.vn", password = "secret123" })).IsSuccessStatusCode);
    }

    [Fact]
    public async Task PublicPortal_RequiresOwnerPhone_ToReplyOrConfirm()
    {
        await using var host = await CskhApiHost.StartAsync();
        using var http = new HttpClient { BaseAddress = host.BaseAddress };
        var made = await (await http.PostAsJsonAsync("/api/v1/portal/tickets", new { customerName = "Khách Thử", subject = "Hỏi đơn hàng", customerPhone = "0911000222" })).Content.ReadFromJsonAsync<JsonElement>();
        var url = $"/api/v1/portal/tickets/{made.GetProperty("ticketID").GetString()}";
        Assert.Equal(HttpStatusCode.Forbidden, (await http.PostAsJsonAsync($"{url}/reply", new { message = "giả mạo" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await http.PostAsJsonAsync($"{url}/reply", new { message = "giả mạo", verifyPhoneOrEmail = "0999999999" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await http.PostAsJsonAsync($"{url}/confirm-closed", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await http.PostAsJsonAsync($"{url}/reply", new { message = "Tôi cần thêm thông tin", verifyPhoneOrEmail = "0911000222" })).StatusCode);
    }

    [Fact]
    public async Task CskhCopilot_EnforcesRbac_AndExecutesRealDbToolsWithConfirmCard()
    {
        await using var host = await CskhApiHost.StartAsync();

        // 1. Unauthenticated caller -> Guest -> 401 Unauthorized (blockedByRbac=true)
        using (var anonHttp = new HttpClient { BaseAddress = host.BaseAddress })
        {
            var unauthResp = await anonHttp.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Danh sách eTicket rủi ro SLA sắp trễ hạn"
            });
            Assert.Equal(HttpStatusCode.Unauthorized, unauthResp.StatusCode);
            var unauthJson = await unauthResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(unauthJson.GetProperty("blockedByRbac").GetBoolean());
        }

        // 2. Authenticate as admin@cskh.vn -> sets HttpOnly cookie cskh_user
        using var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), UseCookies = true };
        using var http = new HttpClient(handler) { BaseAddress = host.BaseAddress };
        var loginResp = await http.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "admin@cskh.vn",
            password = "123456"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);

        var metaResp = await http.GetAsync("/api/v1/copilot/meta");
        Assert.Equal(HttpStatusCode.OK, metaResp.StatusCode);
        var meta = await metaResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("CskhCopilot", meta.GetProperty("persona").GetProperty("botName").GetString());
        Assert.True(meta.GetProperty("allowedTools").GetArrayLength() >= 4);

        // Read 1: list_sla_at_risk_tickets
        var slaResp = await http.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Danh sách eTicket rủi ro SLA sắp trễ hạn" });
        Assert.Equal(HttpStatusCode.OK, slaResp.StatusCode);
        var slaJson = await slaResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("list_sla_at_risk_tickets", slaJson.GetProperty("toolExecuted").GetString());

        // Read 2: lookup_customer_360
        var custResp = await http.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Tra cứu hồ sơ khách hàng 360" });
        Assert.Equal(HttpStatusCode.OK, custResp.StatusCode);
        var custJson = await custResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("lookup_customer_360", custJson.GetProperty("toolExecuted").GetString());

        // Read 3: lookup_error_code
        var errResp = await http.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Tra mã lỗi ErridnSkyCS.ET_Ticket_CheckDB_TicketStatusNotMatched" });
        Assert.Equal(HttpStatusCode.OK, errResp.StatusCode);
        var errJson = await errResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("lookup_error_code", errJson.GetProperty("toolExecuted").GetString());
        Assert.Contains("TicketStatusNotMatched", errJson.GetProperty("reply").GetString());

        // Count tickets before mutation proposal
        var beforeSummary = await http.GetFromJsonAsync<JsonElement>("/api/v1/etickets/summary");
        var totalBefore = beforeSummary.GetProperty("total").GetInt32();

        // Mutation: create_eticket_draft -> MUST pause for Confirm Card
        var draftResp = await http.PostAsJsonAsync("/api/v1/copilot/chat", new
        {
            message = "Tạo eTicket cho khách hàng Minh Anh về lỗi đăng nhập mức cao"
        });
        Assert.Equal(HttpStatusCode.OK, draftResp.StatusCode);
        var draftJson = await draftResp.Content.ReadFromJsonAsync<JsonElement>();
        var pendingAction = draftJson.GetProperty("pendingAction");
        Assert.Equal("create_eticket_draft", pendingAction.GetProperty("toolName").GetString());
        Assert.Equal("Pending", pendingAction.GetProperty("status").GetString());
        var actionId = pendingAction.GetProperty("actionId").GetString()!;

        var midSummary = await http.GetFromJsonAsync<JsonElement>("/api/v1/etickets/summary");
        Assert.Equal(totalBefore, midSummary.GetProperty("total").GetInt32());

        var confirmResp = await http.PostAsync($"/api/v1/copilot/confirm/{actionId}", null);
        Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
        var confirmJson = await confirmResp.Content.ReadFromJsonAsync<JsonElement>();
        var ticketCode = confirmJson.GetProperty("entityCode").GetString();
        Assert.False(string.IsNullOrWhiteSpace(ticketCode));

        var afterSummary = await http.GetFromJsonAsync<JsonElement>("/api/v1/etickets/summary");
        Assert.Equal(totalBefore + 1, afterSummary.GetProperty("total").GetInt32());
    }

    private sealed class CskhApiHost : IAsyncDisposable
    {
        private readonly Process _process;
        private readonly string _dbPath;
        public Uri BaseAddress { get; }
        public string DbPath => _dbPath;

        private CskhApiHost(Process process, string dbPath, Uri baseAddress)
        {
            _process = process;
            _dbPath = dbPath;
            BaseAddress = baseAddress;
        }

        public static async Task<CskhApiHost> StartAsync()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();

            var dbPath = Path.Combine(Path.GetTempPath(), $"minicskh_copilot_test_{Guid.NewGuid():N}.db");
            var apiDll = typeof(MiniCSKH.Data.AppDbContext).Assembly.Location;
            var apiDir = Path.GetDirectoryName(apiDll)!;

            var psi = new ProcessStartInfo("dotnet", $"\"{apiDll}\"")
            {
                WorkingDirectory = apiDir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            psi.Environment["PORT"] = port.ToString();
            psi.Environment["CONNECTION_STRING"] = $"Data Source={dbPath}";
            psi.Environment["MINICSKH_ADMIN_PASSWORD"] = "123456";
            psi.Environment["SSO_AUTHORITY"] = "https://minisso-pw2f.onrender.com";
            psi.Environment["REDIS_URL"] = "";

            var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start MiniCSKH API host");
            var baseUri = new Uri($"http://127.0.0.1:{port}");
            var host = new CskhApiHost(proc, dbPath, baseUri);

            using var probe = new HttpClient { BaseAddress = baseUri, Timeout = TimeSpan.FromSeconds(2) };
            for (var i = 0; i < 60; i++)
            {
                if (proc.HasExited)
                {
                    var err = await proc.StandardError.ReadToEndAsync();
                    throw new InvalidOperationException($"MiniCSKH exited ({proc.ExitCode}): {err}");
                }
                try
                {
                    var r = await probe.GetAsync("/healthz");
                    if (r.IsSuccessStatusCode) return host;
                }
                catch { }
                await Task.Delay(250);
            }

            await host.DisposeAsync();
            throw new TimeoutException("Timed out waiting for MiniCSKH /healthz");
        }

        public async ValueTask DisposeAsync()
        {
            try { if (!_process.HasExited) _process.Kill(entireProcessTree: true); } catch { }
            _process.Dispose();
            foreach (var ext in new[] { "", "-shm", "-wal" })
            {
                try { File.Delete(_dbPath + ext); } catch { }
            }
        }
    }
}
