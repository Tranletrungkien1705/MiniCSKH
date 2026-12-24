using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MiniCSKH.Tests;

// Chạy đúng Program.cs của app. Tiêu đề X-Test-Role thay cho phiên đăng nhập thật.
public sealed class AccountAdminGuardTests : IDisposable
{
    private static readonly string[] AccountRoutes =
    [
        "POST /api/v1/sys-users",
        "PUT /api/v1/sys-users/x",
        "DELETE /api/v1/sys-users/x",
        "POST /api/v1/sys-groups",
        "PUT /api/v1/sys-groups/x/permissions",
        "POST /api/v1/sys-groups/x/members",
        "POST /api/v1/sys-access",
        "POST /api/v1/sys-access/batch",
        "POST /api/v1/sys-user-license",
        "POST /api/v1/sys-user-cks",
        "POST /api/v1/sys-object-in-modules",
        "POST /api/v1/sys-solution",
        "PUT /api/v1/sys-ability-view-call",
        "POST /api/v1/rptsv-sys-user",
        "POST /api/v1/rptsv-sys-group",
        "POST /api/v1/rptsv-sys-access",
        "POST /api/v1/rptsv-sys-object",
        "POST /api/v1/mstsv-sys-user",
        "POST /api/v1/mstsv-org-in-network",
        "POST /api/v1/os-inos-user",
        "POST /api/v1/os-inos-user-license",
        "POST /api/v1/os-prdcenter-user",
        "POST /api/v1/os-tvan-user",
        "POST /api/v1/os-inos-org",
        "POST /api/v1/os-inos-org-solution",
        "POST /api/v1/inos-user",
        "POST /api/v1/inos-license",
        "POST /api/v1/inos-org-user",
        "POST /api/v1/inos-org-invite",
        "PUT /api/v1/acc-inos-account/update",
        "POST /AccInosAccount/Update",
        "POST /api/orgs/register",
    ];

    private readonly string _db = Path.Combine(Path.GetTempPath(), $"minicskh_guard_{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> _app;

    public AccountAdminGuardTests() => _app = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
    {
        b.UseEnvironment("Development");
        b.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_db}");
        b.ConfigureServices(s => s.AddTransient<IStartupFilter, TestUser>());
    });

    private sealed class TestUser : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((ctx, go) =>
            {
                var role = ctx.Request.Headers["X-Test-Role"].ToString();
                if (role != "") ctx.User = new ClaimsPrincipal(new ClaimsIdentity([new("sub", "u1"), new("name", "u1"), new("email", "u1@thu.vn"), new("role", role)], "Test", "name", "role"));
                return go();
            });
            next(app);
        };
    }

    private HttpClient Client(string role)
    {
        var client = _app.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", role);
        return client;
    }

    // Mọi dòng của các bảng tài khoản, nhóm, quyền, tổ chức.
    private List<string> Rows()
    {
        using var conn = new SqliteConnection($"Data Source={_db}");
        conn.Open();
        List<string> Read(string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var r = cmd.ExecuteReader();
            var rows = new List<string>();
            while (r.Read()) rows.Add(string.Join('|', Enumerable.Range(0, r.FieldCount).Select(i => r.IsDBNull(i) ? "" : r.GetValue(i).ToString())));
            return rows;
        }
        return Read("SELECT name FROM sqlite_master WHERE type = 'table' ORDER BY name")
            .Where(t => Regex.IsMatch(t, "Sys|User|Group|Org|Inos|Agent|Account"))
            .SelectMany(t => Read($"SELECT * FROM \"{t}\"").Select(row => $"{t}|{row}")).ToList();
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string route)
    {
        var parts = route.Split(' ');
        return await client.SendAsync(new HttpRequestMessage(new HttpMethod(parts[0]), parts[1]) { Content = JsonContent.Create(new { }) });
    }

    [Fact]
    public async Task VaiThuong_BiChanMoiNhomDuongTaiKhoan_CoSoDuLieuKhongDoi_QuanTriVanLamDuoc()
    {
        using var admin = Client("Admin");
        await admin.GetAsync("/healthz");
        var before = Rows();
        Assert.NotEmpty(before);
        foreach (var role in new[] { "Sales", "Dealer", "Agent" })
        {
            using var low = Client(role);
            foreach (var route in AccountRoutes)
            {
                var res = await SendAsync(low, route);
                Assert.True(res.StatusCode == HttpStatusCode.Forbidden && (await res.Content.ReadAsStringAsync()).Contains("error"), $"{role} {route}: {res.StatusCode}");
            }
            Assert.NotEqual(HttpStatusCode.Forbidden, (await SendAsync(low, "POST /api/v1/auth/logout")).StatusCode);
        }
        Assert.Equal(before, Rows());

        var created = await admin.PostAsJsonAsync("/api/v1/sys-users", new { userCode = "moi@thu.vn", userName = "Người Mới", eMail = "moi@thu.vn" });
        Assert.True(created.StatusCode == HttpStatusCode.OK, await created.Content.ReadAsStringAsync());
        Assert.NotEqual(before, Rows());
        foreach (var route in AccountRoutes)
            Assert.NotEqual(HttpStatusCode.Forbidden, (await SendAsync(admin, route)).StatusCode);
    }

    [Fact]
    public async Task PhienDangNhapCuaChuyenVien_KhongTaoDuocTaiKhoan_NguoiTuDangKyChuaVaoDuoc()
    {
        using var agent = _app.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await agent.PostAsJsonAsync("/api/v1/auth/login", new { email = "lan@cskh.vn", password = MiniCSKH.Data.Seeder.DemoPassword() })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await agent.PostAsJsonAsync("/api/v1/sys-users", new { userCode = "tu.nang@thu.vn", flagSysAdmin = "1" })).StatusCode);

        using var guest = _app.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await guest.PostAsJsonAsync("/api/v1/auth/register",
            new { fullName = "Khách Thử", email = "khach@thu.vn", password = "Mk-khach-1", consentProfileAndLogin = true })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PostAsJsonAsync("/api/v1/auth/login", new { email = "khach@thu.vn", password = "Mk-khach-1" })).StatusCode);
        foreach (var path in new[] { "/api/v1/tags", "/api/v1/customers", "/api/v1/etickets", "/api/v1/sys-users" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PostAsJsonAsync(path, new { })).StatusCode);
    }

    [Fact]
    public async Task CongKhach_KhongTraPhieuTenSoDienThoaiCuaNguoiKhac_ChanDoSo()
    {
        using var guest = _app.CreateClient();
        var made = await guest.PostAsJsonAsync("/api/v1/portal/tickets", new { customerName = "Khách Riêng Tư", subject = "Việc riêng", customerPhone = "0911222333", customerEmail = "rieng.tu@thu.vn" });
        Assert.Equal(HttpStatusCode.OK, made.StatusCode);
        var id = (await made.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("ticketID").GetString();

        using (var scope = _app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MiniCSKH.Data.AppDbContext>();
            db.KbPosts.Add(new() { PostId = "KB_NOI_BO", Title = "Bài nội bộ", Content = "x", CreatedBy = "nhanvien@thu.vn" });
            db.KbPostShareTypes.Add(new() { PostCode = "KB_NOI_BO", CateShareType = "INTERNAL" });
            await db.SaveChangesAsync();
        }
        var kb = await guest.GetStringAsync("/api/v1/portal/kb");
        Assert.Contains("postId", kb);
        Assert.DoesNotContain("createdBy", kb);
        Assert.DoesNotContain("KB_NOI_BO", kb);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync("/api/v1/portal/kb/KB_NOI_BO")).StatusCode);

        Task<HttpResponseMessage> Track(string verify) => guest.PostAsJsonAsync("/api/v1/portal/tickets/track", new { ticketID = id, verifyPhoneOrEmail = verify });
        Assert.Contains("Việc riêng", await (await Track("2333")).Content.ReadAsStringAsync());
        for (var i = 0; i < 10; i++)
        {
            var wrong = await Track($"000{i}");
            var body = await wrong.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.Forbidden, wrong.StatusCode);
            Assert.DoesNotContain("0911222333", body);
            Assert.DoesNotContain("customerName", body);
        }
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Track("2333")).StatusCode);

        foreach (var path in new[] { "/api/v1/etickets", "/api/v1/customers", "/api/v1/sys-users" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync(path)).StatusCode);
    }

    public void Dispose()
    {
        _app.Dispose();
        SqliteConnection.ClearAllPools();
        try { File.Delete(_db); }
        catch (IOException ex) { Console.Error.WriteLine($"Chưa xóa được DB thử: {ex.Message}"); }
    }
}
