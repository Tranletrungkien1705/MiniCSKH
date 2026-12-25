using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>Phiên cookie phải theo tài khoản trong cơ sở dữ liệu và chỉ thấy dữ liệu của tổ chức đã đăng nhập.</summary>
public class SessionCookieTests
{
    private const string Pass = "Phien@Test1";

    private static WebApplicationFactory<Program> App() => new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        b.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={Path.Combine(Path.GetTempPath(), $"minicskh_session_{Guid.NewGuid():N}.db")}"));

    private static async Task Db(WebApplicationFactory<Program> app, Func<AppDbContext, Task> work, Guid? orgId = null)
    {
        using var scope = app.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>().OrgId = orgId ?? TenantContext.DefaultOrgId;
        await work(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static async Task<HttpClient> LoginAsync(WebApplicationFactory<Program> app, Guid orgId, string email, string? orgKey = null)
    {
        await Db(app, async db =>
        {
            db.SysUsers.Add(new SysUser { OrgId = orgId, UserCode = email, UserName = "Phiên thử", EMail = email, FlagSysAdmin = "1", PasswordHash = PasswordHashHelper.Hash(Pass) });
            await db.SaveChangesAsync();
        }, orgId);
        var http = app.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await http.PostAsJsonAsync("/api/v1/auth/login", new { email, password = Pass, orgApiKey = orgKey })).StatusCode);
        return http;
    }

    [Fact]
    public async Task LockedOrDemotedAccount_LosesAccessImmediately()
    {
        using var app = App();
        using var http = await LoginAsync(app, TenantContext.DefaultOrgId, "phien@example.invalid");
        async Task Set(string active, string admin) => await Db(app, db => db.SysUsers.IgnoreQueryFilters().Where(u => u.UserCode == "phien@example.invalid")
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.FlagActive, active).SetProperty(u => u.FlagSysAdmin, admin)));
        async Task<JsonElement> Me() => await http.GetFromJsonAsync<JsonElement>("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/api/v1/etickets/summary")).StatusCode);
        Assert.Equal("Admin", (await Me()).GetProperty("role").GetString());

        await Set("1", "0");
        Assert.Equal("Agent", (await Me()).GetProperty("role").GetString());

        await Set("0", "1");
        Assert.False((await Me()).GetProperty("authenticated").GetBoolean());
        Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/v1/etickets/summary")).StatusCode);
    }

    [Fact]
    public async Task CookieUserOfAnotherOrg_DoesNotSeeDefaultOrgData()
    {
        using var app = App();
        var org = new Org { Name = "Tổ chức B", ApiKey = "csk_test_b" };
        await Db(app, async db => { db.Orgs.Add(org); await db.SaveChangesAsync(); });

        using var home = await LoginAsync(app, TenantContext.DefaultOrgId, "a@example.invalid");
        using var other = await LoginAsync(app, org.Id, "b@example.invalid", org.ApiKey);
        async Task<int> Total(HttpClient c) => (await c.GetFromJsonAsync<JsonElement>("/api/v1/etickets/summary")).GetProperty("total").GetInt32();

        Assert.True(await Total(home) > 0);
        Assert.Equal(0, await Total(other));

        // Tự đổi khóa tổ chức trong trình duyệt không mở được dữ liệu tổ chức mặc định.
        using var forged = new HttpRequestMessage(HttpMethod.Get, "/api/v1/etickets/summary");
        forged.Headers.Add("X-Api-Key", TenantContext.DefaultApiKey);
        Assert.Equal(0, (await (await other.SendAsync(forged)).Content.ReadFromJsonAsync<JsonElement>()).GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, (await other.PostAsJsonAsync("/api/v1/auth/switch-org", new { orgApiKey = TenantContext.DefaultApiKey })).StatusCode);
    }
}
