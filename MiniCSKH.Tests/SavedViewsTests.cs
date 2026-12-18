using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

public sealed class SavedViewsTests(SkillRoutingApiFixture fixture) : IClassFixture<SkillRoutingApiFixture>
{
    [Fact]
    public async Task SeederAndService_SeedCrmPresets_AndEvaluateRealMatches_Idempotently()
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });

        await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);
        var countAfterFirst = await db.UserSavedViews.CountAsync();
        await Seeder.SeedAsync(db, includeRichEnterpriseDemo: true);
        Assert.Equal(countAfterFirst, await db.UserSavedViews.CountAsync());

        ISavedViewFilterService svc = new SavedViewFilterService(db);

        var presets = await svc.GetPresetsAsync();
        Assert.Contains(presets, p => p.Name == "Ticket Quá hạn SLA" && p.ScreenKey == "etickets" && p.IsSystemPreset);
        Assert.Contains(presets, p => p.Name == "Khách VIP chưa phản hồi" && p.ScreenKey == "customers" && p.IsSystemPreset);
        Assert.Contains(presets, p => p.Name == "Phiếu chờ duyệt hôm nay" && p.ScreenKey == "etickets" && p.IsSystemPreset);

        var slaPreset = presets.First(p => p.Name == "Ticket Quá hạn SLA");
        Assert.True((slaPreset.MatchCount ?? 0) >= 1, "Ticket Quá hạn SLA phải khớp ít nhất 1 phiếu.");

        var vipPreset = presets.First(p => p.Name == "Khách VIP chưa phản hồi");
        Assert.True((vipPreset.MatchCount ?? 0) >= 1, "Khách VIP chưa phản hồi phải khớp ít nhất 1 khách hàng VIP.");

        var pendingTodayPreset = presets.First(p => p.Name == "Phiếu chờ duyệt hôm nay");
        Assert.True((pendingTodayPreset.MatchCount ?? 0) >= 1, "Phiếu chờ duyệt hôm nay phải khớp ít nhất 1 phiếu.");

        // Evaluate presets directly
        var slaEval = await svc.EvaluateViewAsync(slaPreset.ViewKey);
        Assert.NotNull(slaEval);
        Assert.True(slaEval!.Total >= 1);

        var vipEval = await svc.EvaluateViewAsync(vipPreset.ViewKey);
        Assert.NotNull(vipEval);
        Assert.True(vipEval!.Total >= 1);

        var pendingEval = await svc.EvaluateViewAsync(pendingTodayPreset.ViewKey);
        Assert.NotNull(pendingEval);
        Assert.True(pendingEval!.Total >= 1);

        // CRUD + Pin + Delete guard for system preset
        var created = await svc.CreateAsync("ha@cskh.vn", new SavedViewUpsertRequest(
            AppCode: "minicskh",
            ScreenKey: "etickets",
            Name: "Ticket Khẩn Phòng TECH",
            Description: "Lọc nhanh ticket khẩn kỹ thuật",
            FiltersJson: null,
            Filters: new SavedFilterPreset { TicketPriority = "URGENT", DepartmentCode = "TECH" },
            ColumnsJson: null,
            SortField: "Id",
            SortDirection: "desc",
            IsPinned: false));
        Assert.True(created.Ok);
        Assert.Equal(201, created.HttpStatus);
        Assert.NotNull(created.Data);

        var pinned = await svc.SetPinnedAsync("ha@cskh.vn", created.Data!.ViewKey, true, isAdmin: false);
        Assert.True(pinned.Ok);
        Assert.True(pinned.Data!.IsPinned);

        var delSystem = await svc.DeleteAsync("admin@cskh.vn", slaPreset.ViewKey, isAdmin: true);
        Assert.False(delSystem.Ok);
        Assert.Equal(400, delSystem.HttpStatus);

        var delCustom = await svc.DeleteAsync("ha@cskh.vn", created.Data.ViewKey, isAdmin: false);
        Assert.True(delCustom.Ok);
    }

    [Fact]
    public async Task ViewsEndpoints_AndPlatformSavedViews_CoexistWithoutRouteConflict()
    {
        using var http = await fixture.CreateAuthenticatedClientAsync();

        // 1. App-level CRM presets via /api/v1/views/presets & /api/v1/saved-views/presets
        var presetsResp = await http.GetAsync("/api/v1/views/presets");
        Assert.Equal(HttpStatusCode.OK, presetsResp.StatusCode);
        var presetsJson = await presetsResp.Content.ReadFromJsonAsync<JsonElement>();
        var presetNames = presetsJson.GetProperty("items").EnumerateArray()
            .Select(x => x.GetProperty("name").GetString())
            .ToList();
        Assert.Contains("Ticket Quá hạn SLA", presetNames);
        Assert.Contains("Khách VIP chưa phản hồi", presetNames);
        Assert.Contains("Phiếu chờ duyệt hôm nay", presetNames);

        var aliasResp = await http.GetAsync("/api/v1/saved-views/presets");
        Assert.Equal(HttpStatusCode.OK, aliasResp.StatusCode);
        var aliasJson = await aliasResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(aliasJson.GetProperty("items").GetArrayLength() >= 3);

        // 2. List & apply seeded preset on /api/v1/views
        var viewsResp = await http.GetFromJsonAsync<JsonElement>("/api/v1/views?appCode=minicskh&screenKey=etickets");
        var etItems = viewsResp.GetProperty("items").EnumerateArray().ToList();
        Assert.Contains(etItems, x => x.GetProperty("name").GetString() == "Ticket Quá hạn SLA");
        Assert.Contains(etItems, x => x.GetProperty("name").GetString() == "Phiếu chờ duyệt hôm nay");

        var applyResp = await http.PostAsJsonAsync("/api/v1/views/preset_et_sla_overdue/apply", new { });
        Assert.Equal(HttpStatusCode.OK, applyResp.StatusCode);
        var applyJson = await applyResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(applyJson.GetProperty("total").GetInt32() >= 1);

        var vipEvalResp = await http.PostAsJsonAsync("/api/v1/views/evaluate", new
        {
            screenKey = "customers",
            preset = new
            {
                status = "1",
                VipOnly = true,
                UnansweredOnly = true,
                CustomerGroupCode = "GRP_VIP"
            }
        });
        Assert.Equal(HttpStatusCode.OK, vipEvalResp.StatusCode);
        var vipEvalJson = await vipEvalResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(vipEvalJson.GetProperty("total").GetInt32() >= 1);

        // 3. Create, pin, update, delete custom view on /api/v1/views
        var createResp = await http.PostAsJsonAsync("/api/v1/views", new
        {
            appCode = "minicskh",
            screenKey = "customers",
            name = "Custom VIP Ha Noi",
            filtersJson = "{\"status\":\"1\",\"name\":\"Tân Tiến\"}",
            isPinned = false
        });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var viewId = created.GetProperty("id").GetString()!;

        var pinResp = await http.PatchAsJsonAsync($"/api/v1/views/{viewId}/pin", new { isPinned = true });
        Assert.Equal(HttpStatusCode.OK, pinResp.StatusCode);
        var pinnedJson = await pinResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(pinnedJson.GetProperty("isPinned").GetBoolean());

        var updResp = await http.PutAsJsonAsync($"/api/v1/views/{viewId}", new
        {
            appCode = "minicskh",
            screenKey = "customers",
            name = "Custom VIP Ha Noi Updated",
            filtersJson = "{\"status\":\"1\",\"email\":\".vn\"}",
            isPinned = true
        });
        Assert.Equal(HttpStatusCode.OK, updResp.StatusCode);

        var delResp = await http.DeleteAsync($"/api/v1/views/{viewId}");
        Assert.Equal(HttpStatusCode.OK, delResp.StatusCode);

        // 4. Platform /api/v1/saved-views still works without route ambiguity
        var platPost = await http.PostAsJsonAsync("/api/v1/saved-views", new
        {
            appCode = "minicskh",
            screenKey = "etickets",
            name = "Platform Route Check",
            filtersJson = "{\"TicketPriority\":\"HIGH\"}",
            isPinned = true
        });
        Assert.Equal(HttpStatusCode.Created, platPost.StatusCode);
        var platCreated = await platPost.Content.ReadFromJsonAsync<JsonElement>();
        var platId = platCreated.GetProperty("id").GetString()!;

        var platGet = await http.GetFromJsonAsync<JsonElement>("/api/v1/saved-views?appCode=minicskh&screenKey=etickets");
        Assert.Contains(platGet.GetProperty("items").EnumerateArray(), x => x.GetProperty("id").GetString() == platId);

        var platDel = await http.DeleteAsync($"/api/v1/saved-views/{platId}");
        Assert.Equal(HttpStatusCode.OK, platDel.StatusCode);
    }
}
