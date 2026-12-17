using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using Xunit;

namespace MiniCSKH.Tests;

public sealed class SkillRoutingApiFixture : IAsyncLifetime
{
    private Process? _process;
    private string _dbPath = string.Empty;
    public Uri BaseAddress { get; private set; } = default!;

    public async Task InitializeAsync()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        _dbPath = Path.Combine(Path.GetTempPath(), $"minicskh_skillrouting_test_{Guid.NewGuid():N}.db");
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
        psi.Environment["CONNECTION_STRING"] = $"Data Source={_dbPath}";
        psi.Environment["MINICSKH_ADMIN_PASSWORD"] = "123456";
        psi.Environment["SSO_AUTHORITY"] = "https://minisso-pw2f.onrender.com";
        psi.Environment["REDIS_URL"] = "";

        _process = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start MiniCSKH API host");
        var stderrLines = new System.Collections.Concurrent.ConcurrentQueue<string>();
        _process.OutputDataReceived += (_, _) => { };
        _process.ErrorDataReceived += (_, e) => { if (e.Data is not null) stderrLines.Enqueue(e.Data); };
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
        BaseAddress = new Uri($"http://127.0.0.1:{port}");

        using var probe = new HttpClient { BaseAddress = BaseAddress, Timeout = TimeSpan.FromSeconds(2) };
        for (var i = 0; i < 60; i++)
        {
            if (_process.HasExited)
            {
                var err = string.Join(Environment.NewLine, stderrLines);
                throw new InvalidOperationException($"MiniCSKH exited ({_process.ExitCode}): {err}");
            }
            try
            {
                var r = await probe.GetAsync("/healthz");
                if (r.IsSuccessStatusCode) return;
            }
            catch (Exception)
            {
                // Host is still warming up; retry until deadline.
            }
            await Task.Delay(250);
        }

        await DisposeAsync();
        throw new TimeoutException("Timed out waiting for MiniCSKH /healthz");
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), UseCookies = true };
        var http = new HttpClient(handler) { BaseAddress = BaseAddress };
        var loginResp = await http.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "admin@cskh.vn",
            password = "123456"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
        return http;
    }

    public Task DisposeAsync()
    {
        if (_process is not null)
        {
            try
            {
                if (!_process.HasExited) _process.Kill(entireProcessTree: true);
            }
            catch (Exception)
            {
                // Process already exited during cleanup.
            }
            _process.Dispose();
        }
        foreach (var ext in new[] { "", "-shm", "-wal" })
        {
            try
            {
                var p = _dbPath + ext;
                if (File.Exists(p)) File.Delete(p);
            }
            catch (Exception)
            {
                // Ignore temp file lock during shutdown.
            }
        }
        return Task.CompletedTask;
    }
}

public sealed class SkillRoutingTests(SkillRoutingApiFixture fixture) : IClassFixture<SkillRoutingApiFixture>
{
    [Fact]
    public async Task SeedAndSummary_ReturnsTenAdvisorsSixQueues_AndEnforcesAuth()
    {
        using (var anon = new HttpClient { BaseAddress = fixture.BaseAddress })
        {
            var unauth = await anon.GetAsync("/api/v1/skill-routing/summary");
            Assert.Equal(HttpStatusCode.Unauthorized, unauth.StatusCode);
        }

        using var http = await fixture.CreateAuthenticatedClientAsync();

        var advResp = await http.GetAsync("/api/v1/skill-routing/advisors");
        Assert.Equal(HttpStatusCode.OK, advResp.StatusCode);
        var advJson = await advResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(10, advJson.GetProperty("items").GetArrayLength());

        var skills = advJson.GetProperty("skills").EnumerateArray().Select(x => x.GetString()).ToHashSet();
        Assert.Contains("Kỹ thuật bảo hành", skills);
        Assert.Contains("Khiếu nại VIP", skills);
        Assert.Contains("Tư vấn bán hàng", skills);
        Assert.Contains("Hóa đơn & Công nợ", skills);
        Assert.Contains("Triệu hồi OEM", skills);

        var qResp = await http.GetAsync("/api/v1/skill-routing/queues");
        Assert.Equal(HttpStatusCode.OK, qResp.StatusCode);
        var qJson = await qResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(6, qJson.GetProperty("items").GetArrayLength());

        var sumResp = await http.GetAsync("/api/v1/skill-routing/summary");
        Assert.Equal(HttpStatusCode.OK, sumResp.StatusCode);
        var sumJson = await sumResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(10, sumJson.GetProperty("totalAdvisors").GetInt32());
        Assert.Equal(6, sumJson.GetProperty("totalQueues").GetInt32());
        Assert.True(sumJson.GetProperty("onlineAdvisors").GetInt32() >= 6);
        Assert.True(sumJson.GetProperty("autoDispatchedToday").GetInt32() > 0);
    }

    [Fact]
    public async Task WeightedRoundRobin_DistributesFairlyAcrossMatchedAdvisors_AndLogsAuditDiff()
    {
        using var http = await fixture.CreateAuthenticatedClientAsync();

        var assignedIds = new List<string>();
        for (var i = 1; i <= 4; i++)
        {
            var resp = await http.PostAsJsonAsync("/api/v1/skill-routing/queues/q-vip/simulate-dispatch", new
            {
                ticketCode = $"ET-VIP-RR-{i:00}",
                ticketTitle = $"Kiểm thử phân bổ trọng số VIP #{i}",
                customerName = $"Khách VIP {i}",
                priority = "URGENT",
                strictCapacity = false
            });
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(body.GetProperty("ok").GetBoolean());
            Assert.False(body.GetProperty("queuedForOverflow").GetBoolean());

            var chosen = body.GetProperty("chosenAdvisor");
            var chosenId = chosen.GetProperty("id").GetString()!;
            assignedIds.Add(chosenId);

            // Candidate scoring breakdown must include all matched advisors with exactly 1 winner
            var candidates = body.GetProperty("candidates").EnumerateArray().ToList();
            Assert.True(candidates.Count >= 3);
            Assert.Single(candidates, c => c.GetProperty("isWinner").GetBoolean());

            // Audit diff before/after must show activeLoad increased by exactly 1
            var audit = body.GetProperty("audit");
            var beforeLoad = audit.GetProperty("before").GetProperty("activeLoad").GetInt32();
            var afterLoad = audit.GetProperty("after").GetProperty("activeLoad").GetInt32();
            Assert.Equal(beforeLoad + 1, afterLoad);
        }

        // Across 4 dispatches into VIP queue (3 online advisors), load balancing must spread across >= 2 distinct advisors
        Assert.True(assignedIds.Distinct().Count() >= 2, $"Expected fair distribution across >= 2 advisors, got: {string.Join(", ", assignedIds)}");

        var asgResp = await http.GetAsync("/api/v1/skill-routing/assignments?queueId=q-vip&limit=10");
        Assert.Equal(HttpStatusCode.OK, asgResp.StatusCode);
        var asgJson = await asgResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(
            asgJson.GetProperty("items").EnumerateArray(),
            a => a.GetProperty("ticketCode").GetString() == "ET-VIP-RR-04");
    }

    [Fact]
    public async Task CapacityOverflow_Returns409WhenStrict_AndRoutesToOverflowSupervisorWhenStandard()
    {
        using var http = await fixture.CreateAuthenticatedClientAsync();

        // Find all advisors matching 'Hóa đơn & Công nợ'
        var matchedResp = await http.GetFromJsonAsync<JsonElement>("/api/v1/skill-routing/advisors?skill=" + Uri.EscapeDataString("Hóa đơn & Công nợ"));
        var matchedIds = matchedResp.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetString()!).ToList();
        Assert.NotEmpty(matchedIds);

        try
        {
            // Temporarily set all matched advisors to Busy so q-invoice has 0 available capacity
            var busyResp = await http.PostAsJsonAsync("/api/v1/skill-routing/advisors/batch-status", new
            {
                ids = matchedIds,
                onlineStatus = "Busy",
                note = "Giả lập tràn tải hàng đợi Hóa đơn & Thuế"
            });
            Assert.Equal(HttpStatusCode.OK, busyResp.StatusCode);

            // 1) strictCapacity=true -> HTTP 409 Conflict
            var strictResp = await http.PostAsJsonAsync("/api/v1/skill-routing/queues/q-invoice/simulate-dispatch", new
            {
                ticketCode = "ET-OVF-STRICT-01",
                ticketTitle = "Kiểm tra tràn tải nghiêm ngặt 409",
                strictCapacity = true
            });
            Assert.Equal(HttpStatusCode.Conflict, strictResp.StatusCode);
            var strictJson = await strictResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(strictJson.GetProperty("ok").GetBoolean());
            Assert.True(strictJson.GetProperty("queuedForOverflow").GetBoolean());

            // 2) strictCapacity=false -> HTTP 200 OK with queuedForOverflow=true & overflowSupervisor
            var softResp = await http.PostAsJsonAsync("/api/v1/skill-routing/queues/q-invoice/simulate-dispatch", new
            {
                ticketCode = "ET-OVF-SOFT-02",
                ticketTitle = "Chuyển tuyến tràn tải giám sát công nợ",
                strictCapacity = false
            });
            Assert.Equal(HttpStatusCode.OK, softResp.StatusCode);
            var softJson = await softResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(softJson.GetProperty("ok").GetBoolean());
            Assert.True(softJson.GetProperty("queuedForOverflow").GetBoolean());
            Assert.False(string.IsNullOrWhiteSpace(softJson.GetProperty("overflowSupervisor").GetString()));
            Assert.True(softJson.GetProperty("assignment").GetProperty("queuedForOverflow").GetBoolean());

            var ovfList = await http.GetFromJsonAsync<JsonElement>("/api/v1/skill-routing/assignments?overflowOnly=true");
            Assert.Contains(
                ovfList.GetProperty("items").EnumerateArray(),
                a => a.GetProperty("ticketCode").GetString() == "ET-OVF-SOFT-02");
        }
        finally
        {
            await http.PostAsJsonAsync("/api/v1/skill-routing/advisors/batch-status", new
            {
                ids = matchedIds,
                onlineStatus = "Online",
                note = "Khôi phục trạng thái Online sau kiểm thử tràn tải"
            });
        }
    }

    [Fact]
    public async Task SingleAndBulkStatusUpdate_PersistsChanges_AndProducesBeforeAfterAuditDiff()
    {
        using var http = await fixture.CreateAuthenticatedClientAsync();

        var singleResp = await http.PostAsJsonAsync("/api/v1/skill-routing/advisors/adv-04/status", new
        {
            onlineStatus = "Away",
            weight = 5,
            maxCapacity = 12,
            note = "Tăng trọng số & công suất cho chuyên gia kỹ thuật"
        });
        Assert.Equal(HttpStatusCode.OK, singleResp.StatusCode);
        var singleJson = await singleResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Away", singleJson.GetProperty("advisor").GetProperty("onlineStatus").GetString());
        Assert.Equal(5, singleJson.GetProperty("advisor").GetProperty("weight").GetInt32());
        Assert.Equal(12, singleJson.GetProperty("advisor").GetProperty("maxCapacity").GetInt32());
        Assert.Equal("Away", singleJson.GetProperty("audit").GetProperty("after").GetProperty("onlineStatus").GetString());

        var bulkResp = await http.PostAsJsonAsync("/api/v1/skill-routing/advisors/batch-status", new
        {
            ids = new[] { "adv-04", "adv-08" },
            onlineStatus = "Online",
            note = "Bật Online hàng loạt cho ca chiều"
        });
        Assert.Equal(HttpStatusCode.OK, bulkResp.StatusCode);
        var bulkJson = await bulkResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, bulkJson.GetProperty("updatedCount").GetInt32());
        Assert.Equal(2, bulkJson.GetProperty("audits").GetArrayLength());

        var filtered = await http.GetFromJsonAsync<JsonElement>("/api/v1/skill-routing/advisors?status=Online&q=TVV-004");
        Assert.Equal(1, filtered.GetProperty("total").GetInt32());
        Assert.Equal("Online", filtered.GetProperty("items")[0].GetProperty("onlineStatus").GetString());
    }
}
