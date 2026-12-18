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

    [Fact]
    public async Task AssignmentPolicies_AndRoundRobinNextWithNoShow_WorksEndToEnd()
    {
        using var http = await fixture.CreateAuthenticatedClientAsync();

        var polResp = await http.GetAsync("/api/v1/assignment-policies");
        Assert.Equal(HttpStatusCode.OK, polResp.StatusCode);
        var polJson = await polResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(polJson.GetProperty("items").GetArrayLength() >= 4);
        Assert.True(polJson.GetProperty("fairness").GetArrayLength() >= 10);

        var firstPol = polJson.GetProperty("items")[0];
        var polId = firstPol.GetProperty("id").GetString()!;

        var updResp = await http.PutAsJsonAsync($"/api/v1/assignment-policies/{polId}", new
        {
            policyCode = firstPol.GetProperty("policyCode").GetString(),
            name = firstPol.GetProperty("name").GetString(),
            queueId = firstPol.GetProperty("queueId").GetString(),
            requiredSkill = firstPol.GetProperty("requiredSkill").GetString(),
            algorithm = "WEIGHTED_ROUND_ROBIN",
            noShowTimeoutMinutes = 7,
            autoReassignOnNoShow = true,
            maxLoadPerAdvisor = 12,
            overflowSupervisor = firstPol.GetProperty("overflowSupervisor").GetString(),
            isActive = true
        });
        Assert.Equal(HttpStatusCode.OK, updResp.StatusCode);
        var updJson = await updResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(7, updJson.GetProperty("policy").GetProperty("noShowTimeoutMinutes").GetInt32());

        // Standard Round-Robin Next
        var nextResp = await http.PostAsJsonAsync("/api/v1/assignments/round-robin/next", new
        {
            queueId = "q-vip",
            ticketCode = "ET-RR-NEXT-01",
            ticketTitle = "Kiểm thử Round-Robin Next",
            customerName = "Khách VIP RR",
            simulateNoShow = false
        });
        Assert.Equal(HttpStatusCode.OK, nextResp.StatusCode);
        var nextJson = await nextResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(nextJson.GetProperty("ok").GetBoolean());
        Assert.False(nextJson.GetProperty("noShowFallback").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(nextJson.GetProperty("chosenAdvisor").GetProperty("advisorCode").GetString()));

        // No-Show Fallback -> skips top candidate & assigns to next eligible advisor
        var nsResp = await http.PostAsJsonAsync("/api/v1/assignments/round-robin/next", new
        {
            queueId = "q-vip",
            ticketCode = "ET-RR-NOSHOW-02",
            ticketTitle = "Kiểm thử No-Show Auto-Reassign",
            customerName = "Khách VIP No-Show",
            simulateNoShow = true
        });
        Assert.Equal(HttpStatusCode.OK, nsResp.StatusCode);
        var nsJson = await nsResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(nsJson.GetProperty("ok").GetBoolean());
        Assert.True(nsJson.GetProperty("noShowFallback").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(nsJson.GetProperty("skippedNoShowAdvisorName").GetString()));
    }

    [Fact]
    public async Task AutomationRulesRoute_AndDryRun_AndSavedViews_AndCustomerMergeEnrich_WorkEndToEnd()
    {
        using var http = await fixture.CreateAuthenticatedClientAsync();

        // 1. /api/v1/automation-rules GET + POST + dry-run
        var rulesGet = await http.GetAsync("/api/v1/automation-rules");
        Assert.Equal(HttpStatusCode.OK, rulesGet.StatusCode);
        var rulesJson = await rulesGet.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(rulesJson.GetProperty("items").GetArrayLength() >= 6);

        var createRuleResp = await http.PostAsJsonAsync("/api/v1/automation-rules", new
        {
            ruleCode = "AUTO-E2E-01",
            name = "Luật E2E Automation",
            ticketPriority = "HIGH",
            ticketType = "ALL",
            thresholdMinutes = 15,
            escalationLevel = "L2",
            targetRole = "Trưởng phòng CSKH",
            actionChannel = "ZALO_OA",
            conditions = new[] { new { field = "ElapsedMinutes", @operator = "gte", value = "15" } },
            actions = new[] { new { actionType = "ESCALATE", target = "L2 → Trưởng phòng CSKH", description = "Test" } }
        });
        Assert.Equal(HttpStatusCode.Created, createRuleResp.StatusCode);
        var createdRule = await createRuleResp.Content.ReadFromJsonAsync<JsonElement>();
        var ruleId = createdRule.GetProperty("id").GetString()!;

        var dryRunResp = await http.PostAsJsonAsync($"/api/v1/automation-rules/{ruleId}/dry-run", new { });
        Assert.Equal(HttpStatusCode.OK, dryRunResp.StatusCode);
        var dryRunJson = await dryRunResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(dryRunJson.GetProperty("ok").GetBoolean());
        Assert.True(dryRunJson.GetProperty("evaluatedTicketsCount").GetInt32() >= 1);

        // 2. /api/v1/saved-views CRUD
        var svPost = await http.PostAsJsonAsync("/api/v1/saved-views", new
        {
            appCode = "minicskh",
            screenKey = "etickets",
            name = "E2E View Khẩn cấp",
            filtersJson = "{\"TicketPriority\":\"URGENT\"}",
            isPinned = true
        });
        Assert.Equal(HttpStatusCode.Created, svPost.StatusCode);
        var svCreated = await svPost.Content.ReadFromJsonAsync<JsonElement>();
        var svId = svCreated.GetProperty("id").GetString()!;

        var svGet = await http.GetFromJsonAsync<JsonElement>("/api/v1/saved-views?appCode=minicskh&screenKey=etickets");
        Assert.Contains(svGet.GetProperty("items").EnumerateArray(), x => x.GetProperty("id").GetString() == svId);

        var svDel = await http.DeleteAsync($"/api/v1/saved-views/{svId}");
        Assert.Equal(HttpStatusCode.OK, svDel.StatusCode);

        // 3. /api/v1/customers/duplicates + merge + enrich
        var c1 = await http.PostAsJsonAsync("/api/v1/customers", new
        {
            customerCode = "KH_E2E_DUP1",
            customerName = "Công ty Công nghệ Sao Việt",
            phone = "0909888777",
            email = "contact@saoviettech.vn",
            address = "100 Láng Hạ, Hà Nội"
        });
        Assert.Equal(HttpStatusCode.OK, c1.StatusCode);

        var c2 = await http.PostAsJsonAsync("/api/v1/customers", new
        {
            customerCode = "KH_E2E_DUP2",
            customerName = "Cty CN Sao Viet",
            phone = "+84 909 888 777",
            email = "",
            address = "Hà Nội"
        });
        Assert.Equal(HttpStatusCode.OK, c2.StatusCode);

        var dupsResp = await http.GetFromJsonAsync<JsonElement>("/api/v1/customers/duplicates?minScore=80");
        Assert.Contains(
            dupsResp.GetProperty("items").EnumerateArray(),
            p => p.GetProperty("primary").GetProperty("customerCode").GetString() == "KH_E2E_DUP1"
              && p.GetProperty("secondary").GetProperty("customerCode").GetString() == "KH_E2E_DUP2");

        var enrichResp = await http.PostAsJsonAsync("/api/v1/customers/KH_E2E_DUP1/enrich", new { });
        Assert.Equal(HttpStatusCode.OK, enrichResp.StatusCode);
        var enrichJson = await enrichResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(enrichJson.GetProperty("ok").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(enrichJson.GetProperty("enrichment").GetProperty("taxCode").GetString()));

        var mergeResp = await http.PostAsJsonAsync("/api/v1/customers/merge", new
        {
            winnerCustomerCode = "KH_E2E_DUP1",
            loserCustomerCode = "KH_E2E_DUP2",
            note = "Gộp E2E test"
        });
        Assert.Equal(HttpStatusCode.OK, mergeResp.StatusCode);
        var mergeJson = await mergeResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(mergeJson.GetProperty("ok").GetBoolean());
        Assert.Equal(0, mergeJson.GetProperty("loser").GetProperty("status").GetInt32());
        Assert.Equal("KH_E2E_DUP1", mergeJson.GetProperty("audit").GetProperty("winnerCode").GetString());
    }
}
