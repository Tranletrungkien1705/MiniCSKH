using System.Text.RegularExpressions;
using VinaCore.Core.Security;

namespace MiniCSKH.Services;

/// <summary>
/// Chỉ quản trị viên được ghi vào nhóm đường quản lý tài khoản, vai, nhóm quyền, tổ chức và đặt lại mật khẩu của người khác.
/// Thêm API quản lý tài khoản mới thì thêm tên nhóm vào mẫu dưới đây.
/// </summary>
public static class AccountAdminGuard
{
    private static readonly Regex AdminOnly = new(
        @"^/api/v1/(sys-(users|groups|access|object-in-modules|user-cks|user-license|ability-view-call|solution)|rptsv-sys-(user|group|access|object)|mstsv-(sys-user|org-in-network)|os-(inos|tvan|prdcenter)-user(-license)?|os-inos-org(-solution)?|inos-(user|license|org-user|org-invite)|acc-inos-account)(/|$)|^/AccInosAccount/|^/api/orgs/register$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Đặt ngay sau bước nhận diện người dùng.</summary>
    public static IApplicationBuilder UseAccountAdminGuard(this IApplicationBuilder app) => app.Use(async (ctx, next) =>
    {
        var method = ctx.Request.Method;
        var write = !HttpMethods.IsGet(method) && !HttpMethods.IsHead(method) && !HttpMethods.IsOptions(method);
        if (write && ctx.User.Identity?.IsAuthenticated == true
            && AdminOnly.IsMatch((ctx.Request.Path.Value ?? "").TrimEnd('/'))
            && !VinaScreenRbacEndpoints.IsAdminPrincipal(ctx.User))
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            await ctx.Response.WriteAsJsonAsync(new { error = "Chỉ quản trị viên được quản lý tài khoản, vai, nhóm quyền và đặt lại mật khẩu của người khác." });
            return;
        }
        await next();
    });
}
