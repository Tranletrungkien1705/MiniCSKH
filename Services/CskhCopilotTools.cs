using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using VinaCore.Core.Copilot;

namespace MiniCSKH.Services;

public static class CskhCopilotHelper
{
    public static CopilotActorContext ResolveActor(HttpContext http)
    {
        var orgId = http.RequestServices.GetService<ITenantContext>()?.OrgId;
        var tenantStr = orgId.HasValue && orgId.Value != Guid.Empty ? orgId.Value.ToString() : null;

        if (http.User.Identity?.IsAuthenticated == true)
        {
            var uid = http.User.FindFirstValue("sub")
                ?? http.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? http.User.FindFirstValue("email")
                ?? http.User.Identity.Name
                ?? "cskh-agent";

            var roles = http.User.FindAll(ClaimTypes.Role)
                .Concat(http.User.FindAll("role"))
                .Concat(http.User.FindAll("roles"))
                .SelectMany(c => c.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (roles.Count == 0)
                roles.Add("User"); // không tự gán vai nghiệp vụ

            return new CopilotActorContext(
                uid,
                http.User.FindFirstValue("email") ?? http.User.FindFirstValue(ClaimTypes.Email),
                http.User.FindFirstValue("name") ?? http.User.FindFirstValue(ClaimTypes.Name) ?? uid,
                roles,
                tenantStr,
                http.Connection.RemoteIpAddress?.ToString());
        }

        return new CopilotActorContext(
            UserId: "guest",
            Email: null,
            FullName: "Khách vãng lai",
            Roles: ["Guest"],
            TenantId: tenantStr,
            IpAddress: http.Connection.RemoteIpAddress?.ToString());
    }

    public static IServiceScope CreateTenantScope(IServiceScopeFactory scopeFactory, CopilotActorContext actor)
    {
        var scope = scopeFactory.CreateScope();
        if (!string.IsNullOrWhiteSpace(actor.TenantId) && Guid.TryParse(actor.TenantId, out var oid) && oid != Guid.Empty)
        {
            scope.ServiceProvider.GetRequiredService<ITenantContext>().OrgId = oid;
        }
        return scope;
    }
}

public sealed class ListSlaAtRiskTicketsTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "list_sla_at_risk_tickets";
    public string DisplayName => "Danh sách eTicket Rủi ro / Quá hạn SLA";
    public string Description => "Đọc các phiếu hỗ trợ eTicket đang mở có nguy cơ vi phạm SLA (WARN_75, ESCALATED_90, BREACH_100 hoặc quá hạn).";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Agent", "Supervisor", "CSKH_Lead", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("query", "string", "Từ khóa lọc ticket hoặc mức SLA", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "sla", "rui ro sla", "tre han", "qua han", "sap tre", "canh bao sla", "danh sach sla", "eticket tre han"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = CskhCopilotHelper.CreateTenantScope(scopeFactory, actor);
        var ticketSvc = scope.ServiceProvider.GetRequiredService<IEtTicketService>();

        var summary = await ticketSvc.SummaryAsync();
        var all = await ticketSvc.SearchAsync(new EtTicketSearchFilter());

        var atRisk = all
            .Where(t => !t.IsClosedOrCancelled &&
                        (t.FlagOutOfDate
                         || t.FlagNotRespondingSLA
                         || t.SlaWarningLevel is "WARN_75" or "ESCALATED_90" or "BREACH_100"
                         || string.Equals(t.TicketPriority, "URGENT", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(t.TicketPriority, "HIGH", StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (atRisk.Count == 0)
            atRisk = all.Where(t => !t.IsClosedOrCancelled).Take(8).ToList();
        else
            atRisk = atRisk.Take(8).ToList();

        var rows = atRisk.Select(t => (IReadOnlyList<string>)
        [
            t.TicketID,
            t.TicketName,
            t.CustomerName ?? "-",
            t.TicketPriority,
            t.FlagOutOfDate ? "QUÁ HẠN" : (t.SlaWarningLevel ?? "ĐÚNG HẠN"),
            t.TicketDeadline,
            t.AgentName ?? t.AgentCode
        ]).ToList();

        return new CopilotToolResult(
            Summary: $"Hệ thống có {summary.Total} eTicket ({summary.Open} mở, {summary.Processing} đang xử lý), {summary.Overdue} quá hạn, {summary.SlaBreached} vi phạm SLA. Hiển thị {rows.Count} phiếu cần ưu tiên.",
            Table: new CopilotTableData("eTicket Rủi ro & Quá hạn SLA", ["Mã Ticket", "Tiêu đề", "Khách hàng", "Ưu tiên", "Cảnh báo SLA", "Hạn SLA", "Phụ trách"], rows),
            ExportLinks:
            [
                new("Xuất Excel CSKH & SLA", "xlsx", "/api/v1/export/cskh.xlsx"),
                new("In / Tải PDF Báo cáo SLA", "pdf", "/api/v1/export/cskh.pdf")
            ]);
    }
}

public sealed class LookupCustomer360Tool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "lookup_customer_360";
    public string DisplayName => "Tra cứu Hồ sơ Khách hàng 360°";
    public string Description => "Tra cứu thông tin Khách hàng 360° kèm lịch sử eTicket, Ticket, cuộc gọi tổng đài và hội thoại.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Agent", "Supervisor", "CSKH_Lead", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("query", "string", "Mã khách hàng, SĐT hoặc tên khách hàng", false),
        new("customerCode", "string", "Mã CustomerCode chính xác", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "khach hang 360", "tra cuu khach hang", "ho so khach hang", "thong tin khach hang", "customer 360", "lich su khach hang"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = CskhCopilotHelper.CreateTenantScope(scopeFactory, actor);
        var custSvc = scope.ServiceProvider.GetRequiredService<IMstCustomerService>();

        var code = arguments.TryGetValue("customerCode", out var cv) ? cv?.ToString()?.Trim() : null;
        var rawQ = arguments.TryGetValue("query", out var qv) ? qv?.ToString() ?? "" : "";
        var searchTerm = !string.IsNullOrWhiteSpace(code) ? code : ExtractCustomerTerm(rawQ);

        var page = await custSvc.SearchAsync(q: string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm, page: 1, pageSize: 5);
        if (page.Items.Count == 0 && !string.IsNullOrWhiteSpace(searchTerm))
            page = await custSvc.SearchAsync(page: 1, pageSize: 5);

        if (page.Items.Count == 0)
        {
            return new CopilotToolResult(
                Summary: "Chưa tìm thấy hồ sơ khách hàng phù hợp trong danh mục Mst_Customer.");
        }

        var rows = new List<IReadOnlyList<string>>();
        MstCustomer360View? top360 = null;
        foreach (var cust in page.Items.Take(5))
        {
            var view = await custSvc.Get360Async(cust.CustomerCode);
            top360 ??= view;
            rows.Add([
                cust.CustomerCode,
                cust.CustomerName,
                cust.Phone ?? "-",
                cust.Email ?? "-",
                (view?.EtTickets.Count ?? 0).ToString("N0"),
                (view?.Calls.Count ?? 0).ToString("N0"),
                (view?.Conversations.Count ?? 0).ToString("N0")
            ]);
        }

        var lead = top360!.Customer;
        return new CopilotToolResult(
            Summary: $"Khách hàng 360° {lead.CustomerName} ({lead.CustomerCode}, SĐT: {lead.Phone ?? "-"}): có {top360.EtTickets.Count} eTicket, {top360.Tickets.Count} Ticket nhanh, {top360.Calls.Count} cuộc gọi, {top360.Conversations.Count} hội thoại.",
            Table: new CopilotTableData("Hồ sơ Khách hàng 360°", ["Mã KH", "Tên khách hàng", "SĐT", "Email", "eTicket", "Cuộc gọi", "Hội thoại"], rows),
            ExportLinks:
            [
                new("Xuất Excel CSKH", "xlsx", "/api/v1/export/cskh.xlsx"),
                new("In / Tải PDF CSKH", "pdf", "/api/v1/export/cskh.pdf")
            ],
            EntityCode: lead.CustomerCode);
    }

    private static string? ExtractCustomerTerm(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;
        var m = Regex.Match(query, @"\b(CUST[_A-Z0-9-]+|KH\d+|0\d{8,11})\b", RegexOptions.IgnoreCase);
        if (m.Success) return m.Value;
        var clean = Regex.Replace(query, @"(tra cứu|tìm|xem|hồ sơ|thông tin|khách hàng|360°|360|của|cho)", "", RegexOptions.IgnoreCase).Trim();
        return clean.Length >= 2 ? clean : null;
    }
}

public sealed class CreateEticketDraftTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "create_eticket_draft";
    public string DisplayName => "Tạo Phiếu Hỗ trợ eTicket Nháp";
    public string Description => "Khởi tạo phiếu hỗ trợ eTicket mới (yêu cầu xác nhận trên Thẻ Xác Nhận trước khi ghi DB).";
    public CopilotAccessMode AccessMode => CopilotAccessMode.Mutating;
    public IReadOnlyList<string> AllowedRoles => ["Agent", "Supervisor", "CSKH_Lead", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("customerName", "string", "Tên khách hàng gửi yêu cầu", false),
        new("ticketName", "string", "Tiêu đề vấn đề hỗ trợ", false),
        new("ticketType", "string", "Phân loại (SUPPORT, COMPLAINT, CONSULT, INCIDENT, BILLING, WARRANTY)", false),
        new("priority", "string", "Mức ưu tiên (LOW, NORMAL, HIGH, URGENT)", false),
        new("phone", "string", "Số điện thoại liên hệ", false),
        new("query", "string", "Mô tả yêu cầu tiếng Việt", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "tao eticket", "tao phieu ho tro", "lap phieu ho tro", "tao ticket", "lap eticket", "tao yeu cau", "create eticket", "phieu ho tro moi"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = CskhCopilotHelper.CreateTenantScope(scopeFactory, actor);
        var ticketSvc = scope.ServiceProvider.GetRequiredService<IEtTicketService>();

        var query = arguments.TryGetValue("query", out var qv) ? qv?.ToString() ?? "" : "";
        var customerName = arguments.TryGetValue("customerName", out var cn) && !string.IsNullOrWhiteSpace(cn?.ToString())
            ? cn.ToString()!.Trim()
            : ExtractCustomerName(query);

        var ticketType = arguments.TryGetValue("ticketType", out var tt) && !string.IsNullOrWhiteSpace(tt?.ToString())
            ? tt.ToString()!.Trim().ToUpperInvariant()
            : ResolveTicketType(query);

        var priority = arguments.TryGetValue("priority", out var pr) && !string.IsNullOrWhiteSpace(pr?.ToString())
            ? pr.ToString()!.Trim().ToUpperInvariant()
            : ResolvePriority(query);

        var ticketName = arguments.TryGetValue("ticketName", out var tn) && !string.IsNullOrWhiteSpace(tn?.ToString())
            ? tn.ToString()!.Trim()
            : (!string.IsNullOrWhiteSpace(query)
                ? (query.Length > 90 ? query[..90] : query)
                : $"Yêu cầu hỗ trợ cho {customerName}");

        var phone = arguments.TryGetValue("phone", out var ph) && !string.IsNullOrWhiteSpace(ph?.ToString())
            ? ph.ToString()!.Trim()
            : ExtractPhone(query);

        var res = await ticketSvc.CreateByEuAsync(new EtTicketCreateByEuReq(
            CustomerName: customerName,
            TicketType: ticketType,
            TicketName: ticketName,
            TicketDetail: string.IsNullOrWhiteSpace(query) ? $"Tạo qua CskhCopilot bởi {actor.FullName}" : query,
            CustomerPhoneNo: phone,
            CustomerEmail: null,
            MST: null,
            ReceptionChannel: "PORTAL",
            TicketPriority: priority));

        if (!res.Ok || res.Data is null)
        {
            return new CopilotToolResult($"Không thể tạo eTicket: {res.Message} ({res.ErrorCode ?? "ERR"}).");
        }

        var created = res.Data;
        return new CopilotToolResult(
            Summary: $"Đã tạo eTicket {created.TicketID} cho khách hàng {created.CustomerName} (Loại: {created.TicketType}, Ưu tiên: {created.TicketPriority}, Hạn SLA: {created.TicketDeadline}).",
            Table: new CopilotTableData(
                "Phiếu Hỗ trợ eTicket Vừa Tạo",
                ["Mã Ticket", "Tiêu đề", "Khách hàng", "Loại", "Ưu tiên", "Trạng thái", "Hạn SLA"],
                [[created.TicketID, created.TicketName, created.CustomerName ?? "-", created.TicketType, created.TicketPriority, created.TicketStatus, created.TicketDeadline]]),
            ExportLinks:
            [
                new("In Phiếu eTicket PDF", "pdf", $"/api/v1/export/tickets/{Uri.EscapeDataString(created.TicketID)}/slip.pdf"),
                new("Xuất Excel CSKH", "xlsx", "/api/v1/export/cskh.xlsx")
            ],
            EntityCode: created.TicketID);
    }

    private static string ExtractCustomerName(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return "Khách hàng CSKH";
        var m = Regex.Match(query, @"(?:khách hàng|cho)\s+([^,\.]{3,45})", RegexOptions.IgnoreCase);
        if (m.Success)
        {
            var val = Regex.Replace(m.Groups[1].Value, @"\s+(?:về|bị|lỗi|mức|ưu tiên|gấp|khẩn|sđt).*$", "", RegexOptions.IgnoreCase).Trim();
            if (val.Length >= 3) return val;
        }
        return "Khách hàng CSKH";
    }

    private static string? ExtractPhone(string query)
    {
        var m = Regex.Match(query, @"\b(0\d{8,11})\b");
        return m.Success ? m.Value : "0900112233";
    }

    private static string ResolveTicketType(string query)
    {
        if (Regex.IsMatch(query, @"khiếu nại|phàn nàn", RegexOptions.IgnoreCase)) return "COMPLAINT";
        if (Regex.IsMatch(query, @"hóa đơn|thanh toán|công nợ", RegexOptions.IgnoreCase)) return "BILLING";
        if (Regex.IsMatch(query, @"bảo hành|sửa chữa", RegexOptions.IgnoreCase)) return "WARRANTY";
        if (Regex.IsMatch(query, @"sự cố|không thể|mất kết nối|treo", RegexOptions.IgnoreCase)) return "INCIDENT";
        return "SUPPORT";
    }

    private static string ResolvePriority(string query)
    {
        if (Regex.IsMatch(query, @"khẩn|urgent|nghiêm trọng", RegexOptions.IgnoreCase)) return EtTicketConst.PRIORITY_URGENT;
        if (Regex.IsMatch(query, @"cao|gấp|high", RegexOptions.IgnoreCase)) return EtTicketConst.PRIORITY_HIGH;
        return EtTicketConst.PRIORITY_NORMAL;
    }
}

public sealed class LookupErrorCodeTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "lookup_error_code";
    public string DisplayName => "Tra cứu Danh mục 493+ Mã lỗi SkyCS";
    public string Description => "Tra cứu mã lỗi chuẩn ErridnSkyCS.*, mã HTTP status và hướng dẫn xử lý nghiệp vụ CSKH.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Agent", "Supervisor", "CSKH_Lead", "Manager", "Admin", "Operator"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("code", "string", "Mã lỗi hoặc từ khóa tìm kiếm", false),
        new("query", "string", "Mô tả lỗi cần tra cứu", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "ma loi", "error code", "erridnskycs", "tra ma loi", "kiem tra loi", "giai thich loi"
    ];

    public Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = scopeFactory.CreateScope();
        var registry = scope.ServiceProvider.GetRequiredService<ICskhErrorCodeRegistry>();

        var rawCode = arguments.TryGetValue("code", out var cv) ? cv?.ToString()?.Trim() : null;
        var rawQuery = arguments.TryGetValue("query", out var qv) ? qv?.ToString() ?? "" : "";
        var token = !string.IsNullOrWhiteSpace(rawCode) ? rawCode : ExtractCodeOrKeyword(rawQuery);

        var exact = !string.IsNullOrWhiteSpace(token) ? registry.FindByCode(token) : null;
        List<CskhErrorCodeEntry> matches;
        int totalMatched;
        if (exact is not null)
        {
            matches = [exact];
            totalMatched = 1;
        }
        else
        {
            var page = registry.Search(q: token, page: 1, pageSize: 8);
            if (page.Items.Count == 0 && !string.IsNullOrWhiteSpace(token))
                page = registry.Search(page: 1, pageSize: 8);
            matches = page.Items;
            totalMatched = page.Total;
        }

        var rows = matches.Select(e => (IReadOnlyList<string>)
        [
            e.Code,
            e.CanonicalCode,
            e.HttpStatus.ToString(),
            e.Category,
            e.TitleVi,
            e.GuidanceVi
        ]).ToList();

        return Task.FromResult(new CopilotToolResult(
            Summary: exact is not null
                ? $"Mã lỗi {exact.CanonicalCode} (HTTP {exact.HttpStatus} · {exact.Category}): {exact.TitleVi}. Hướng dẫn: {exact.GuidanceVi}"
                : $"Tìm thấy {totalMatched} mã lỗi trong danh mục {registry.GetAll().Count} mã lỗi chuẩn SkyCS (hiển thị {rows.Count} kết quả đầu).",
            Table: new CopilotTableData("Tra cứu Mã lỗi CSKH / SkyCS", ["Mã ngắn", "Mã chuẩn ErridnSkyCS", "HTTP", "Phân hệ", "Mô tả tiếng Việt", "Hướng dẫn xử lý"], rows),
            ExportLinks:
            [
                new("Xuất Excel CSKH", "xlsx", "/api/v1/export/cskh.xlsx")
            ],
            EntityCode: exact?.CanonicalCode));
    }

    private static string? ExtractCodeOrKeyword(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;
        var m = Regex.Match(query, @"(ErridnSkyCS\.[A-Za-z0-9_]+|[A-Za-z0-9]+_[A-Za-z0-9_]+)");
        if (m.Success) return m.Value;
        var clean = Regex.Replace(query, @"(tra cứu|tra|kiểm tra|giải thích|tìm|mã lỗi|error code|lỗi|của|là gì)", "", RegexOptions.IgnoreCase).Trim();
        return clean.Length >= 2 ? clean : null;
    }
}
