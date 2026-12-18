using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record SavedViewOpResult(
    bool Ok,
    int HttpStatus,
    string? ErrorCode,
    string Message,
    SavedViewDto? Data = null);

/// <summary>
/// Dịch vụ quản lý Bộ lọc đã lưu (UserSavedView) và đánh giá Preset lọc CRM (SavedFilterPreset).
/// </summary>
public interface ISavedViewFilterService
{
    Task<List<SavedViewDto>> ListViewsAsync(
        string ownerKey,
        string? appCode,
        string? screenKey,
        bool includePresets = true,
        bool pinnedOnly = false,
        bool includeCounts = true,
        CancellationToken ct = default);

    Task<List<SavedViewDto>> GetPresetsAsync(
        string? screenKey = null,
        bool includeCounts = true,
        CancellationToken ct = default);

    Task<SavedViewDto?> GetByIdOrKeyAsync(
        string idOrKey,
        bool includeCount = true,
        CancellationToken ct = default);

    Task<SavedViewOpResult> CreateAsync(
        string ownerKey,
        SavedViewUpsertRequest request,
        CancellationToken ct = default);

    Task<SavedViewOpResult> UpdateAsync(
        string ownerKey,
        string idOrKey,
        bool isAdmin,
        SavedViewUpsertRequest request,
        CancellationToken ct = default);

    Task<SavedViewOpResult> SetPinnedAsync(
        string ownerKey,
        string idOrKey,
        bool isPinned,
        bool isAdmin,
        CancellationToken ct = default);

    Task<SavedViewOpResult> DeleteAsync(
        string ownerKey,
        string idOrKey,
        bool isAdmin,
        CancellationToken ct = default);

    Task<SavedViewEvaluateResult?> EvaluateViewAsync(
        string idOrKey,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default);

    Task<SavedViewEvaluateResult> EvaluatePresetAsync(
        string screenKey,
        SavedFilterPreset preset,
        string? viewId = null,
        string? viewName = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default);
}

public class SavedViewFilterService(AppDbContext db) : ISavedViewFilterService
{
    public const int MaxFiltersJsonLength = 16_384;
    public const int MaxNameLength = 120;

    private static readonly HashSet<string> ClosedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        EtTicketConst.STATUS_SOLVED,
        EtTicketConst.STATUS_CLOSED,
        EtTicketConst.STATUS_CANCEL,
        EtTicketConst.STATUS_CANCELLED
    };

    private static readonly HashSet<string> PendingApprovalStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        EtTicketConst.STATUS_PENDING,
        EtTicketConst.STATUS_ONHOLD,
        EtTicketConst.STATUS_ONHOLD_CUSTOMER,
        EtTicketConst.STATUS_ONHOLD_3RD,
        EtTicketConst.STATUS_NEW,
        EtTicketConst.STATUS_OPEN
    };

    private static readonly HashSet<string> UnansweredTicketStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        EtTicketConst.STATUS_NEW,
        EtTicketConst.STATUS_OPEN,
        EtTicketConst.STATUS_ASSIGNED,
        EtTicketConst.STATUS_ONHOLD,
        EtTicketConst.STATUS_ONHOLD_CUSTOMER,
        EtTicketConst.STATUS_PENDING,
        EtTicketConst.STATUS_ESCALATED
    };

    public async Task<List<SavedViewDto>> ListViewsAsync(
        string ownerKey,
        string? appCode,
        string? screenKey,
        bool includePresets = true,
        bool pinnedOnly = false,
        bool includeCounts = true,
        CancellationToken ct = default)
    {
        var normOwner = NormalizeKey(ownerKey, "anonymous");
        var normApp = NormalizeKey(appCode, "minicskh").ToLowerInvariant();

        var query = db.UserSavedViews.AsNoTracking()
            .Where(v => v.AppCode.ToLower() == normApp);

        if (!string.IsNullOrWhiteSpace(screenKey))
        {
            var normScreen = NormalizeKey(screenKey, "etickets").ToLowerInvariant();
            query = query.Where(v => v.ScreenKey.ToLower() == normScreen);
        }

        if (includePresets)
        {
            query = query.Where(v => v.OwnerKey == normOwner || v.IsSystemPreset || v.OwnerKey == "system");
        }
        else
        {
            query = query.Where(v => v.OwnerKey == normOwner && !v.IsSystemPreset);
        }

        if (pinnedOnly)
        {
            query = query.Where(v => v.IsPinned);
        }

        var rows = await query
            .OrderByDescending(v => v.IsPinned)
            .ThenByDescending(v => v.IsSystemPreset)
            .ThenBy(v => v.DisplayOrder)
            .ThenByDescending(v => v.UpdatedAtUtc)
            .ToListAsync(ct);

        EvalContext? ctx = includeCounts && rows.Count > 0
            ? await LoadEvalContextAsync(rows.Select(r => r.ScreenKey).Distinct(StringComparer.OrdinalIgnoreCase), ct)
            : null;

        return rows.Select(r => ToDto(r, ctx)).ToList();
    }

    public async Task<List<SavedViewDto>> GetPresetsAsync(
        string? screenKey = null,
        bool includeCounts = true,
        CancellationToken ct = default)
    {
        var query = db.UserSavedViews.AsNoTracking()
            .Where(v => v.IsSystemPreset || v.OwnerKey == "system");

        if (!string.IsNullOrWhiteSpace(screenKey))
        {
            var normScreen = NormalizeKey(screenKey, "etickets").ToLowerInvariant();
            query = query.Where(v => v.ScreenKey.ToLower() == normScreen);
        }

        var rows = await query
            .OrderByDescending(v => v.IsPinned)
            .ThenBy(v => v.DisplayOrder)
            .ThenBy(v => v.Id)
            .ToListAsync(ct);

        EvalContext? ctx = includeCounts && rows.Count > 0
            ? await LoadEvalContextAsync(rows.Select(r => r.ScreenKey).Distinct(StringComparer.OrdinalIgnoreCase), ct)
            : null;

        return rows.Select(r => ToDto(r, ctx)).ToList();
    }

    public async Task<SavedViewDto?> GetByIdOrKeyAsync(
        string idOrKey,
        bool includeCount = true,
        CancellationToken ct = default)
    {
        var entity = await FindNoTrackingAsync(idOrKey, ct);
        if (entity is null) return null;

        EvalContext? ctx = includeCount
            ? await LoadEvalContextAsync([entity.ScreenKey], ct)
            : null;

        return ToDto(entity, ctx);
    }

    public async Task<SavedViewOpResult> CreateAsync(
        string ownerKey,
        SavedViewUpsertRequest request,
        CancellationToken ct = default)
    {
        var cleanName = (request.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            return new SavedViewOpResult(false, 400, "INVALID_SAVED_VIEW", "Tên bộ lọc không được để trống.");
        }
        if (cleanName.Length > MaxNameLength)
        {
            cleanName = cleanName[..MaxNameLength];
        }

        var filtersJson = ResolveFiltersJson(request.FiltersJson, request.Filters, out var jsonError);
        if (jsonError is not null)
        {
            return new SavedViewOpResult(false, 400, "INVALID_FILTERS_JSON", jsonError);
        }

        var normOwner = NormalizeKey(ownerKey, "anonymous");
        var normApp = NormalizeKey(request.AppCode, "minicskh").ToLowerInvariant();
        var normScreen = NormalizeKey(request.ScreenKey, "etickets").ToLowerInvariant();
        var now = DateTime.UtcNow;

        var existing = await db.UserSavedViews.FirstOrDefaultAsync(
            v => v.OwnerKey == normOwner
                 && v.AppCode.ToLower() == normApp
                 && v.ScreenKey.ToLower() == normScreen
                 && v.Name.ToLower() == cleanName.ToLower()
                 && !v.IsSystemPreset,
            ct);

        if (existing is not null)
        {
            existing.Description = request.Description?.Trim();
            existing.FiltersJson = filtersJson;
            existing.ColumnsJson = request.ColumnsJson;
            existing.SortField = request.SortField?.Trim();
            existing.SortDirection = NormalizeSortDirection(request.SortDirection);
            existing.IsPinned = request.IsPinned;
            existing.UpdatedAtUtc = now;
            await db.SaveChangesAsync(ct);

            var ctxUpd = await LoadEvalContextAsync([existing.ScreenKey], ct);
            return new SavedViewOpResult(true, 200, null, "Đã cập nhật bộ lọc đã lưu.", ToDto(existing, ctxUpd));
        }

        var entity = new UserSavedView
        {
            ViewKey = $"sv_{Guid.NewGuid():N}",
            OwnerKey = normOwner,
            AppCode = normApp,
            ScreenKey = normScreen,
            Name = cleanName,
            Description = request.Description?.Trim(),
            PresetCode = SavedFilterPreset.Parse(filtersJson).PresetCode,
            FiltersJson = filtersJson,
            ColumnsJson = request.ColumnsJson,
            SortField = request.SortField?.Trim(),
            SortDirection = NormalizeSortDirection(request.SortDirection),
            IsPinned = request.IsPinned,
            IsSystemPreset = false,
            DisplayOrder = 100,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.UserSavedViews.Add(entity);
        await db.SaveChangesAsync(ct);

        var ctx = await LoadEvalContextAsync([entity.ScreenKey], ct);
        return new SavedViewOpResult(true, 201, null, "Đã lưu bộ lọc mới.", ToDto(entity, ctx));
    }

    public async Task<SavedViewOpResult> UpdateAsync(
        string ownerKey,
        string idOrKey,
        bool isAdmin,
        SavedViewUpsertRequest request,
        CancellationToken ct = default)
    {
        var entity = await FindTrackedAsync(idOrKey, ct);
        if (entity is null)
        {
            return new SavedViewOpResult(false, 404, "NOT_FOUND", "Không tìm thấy bộ lọc đã lưu.");
        }

        var normOwner = NormalizeKey(ownerKey, "anonymous");
        if (!CanModify(entity, normOwner, isAdmin))
        {
            return new SavedViewOpResult(false, 403, "FORBIDDEN", "Bạn không có quyền chỉnh sửa bộ lọc này.");
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var clean = request.Name.Trim();
            entity.Name = clean.Length > MaxNameLength ? clean[..MaxNameLength] : clean;
        }

        if (request.Description is not null)
        {
            entity.Description = request.Description.Trim();
        }

        if (!string.IsNullOrWhiteSpace(request.FiltersJson) || request.Filters is not null)
        {
            var filtersJson = ResolveFiltersJson(request.FiltersJson, request.Filters, out var jsonError);
            if (jsonError is not null)
            {
                return new SavedViewOpResult(false, 400, "INVALID_FILTERS_JSON", jsonError);
            }
            entity.FiltersJson = filtersJson;
        }

        if (request.ColumnsJson is not null) entity.ColumnsJson = request.ColumnsJson;
        if (request.SortField is not null) entity.SortField = request.SortField.Trim();
        if (request.SortDirection is not null) entity.SortDirection = NormalizeSortDirection(request.SortDirection);
        entity.IsPinned = request.IsPinned;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        var ctx = await LoadEvalContextAsync([entity.ScreenKey], ct);
        return new SavedViewOpResult(true, 200, null, "Đã cập nhật bộ lọc.", ToDto(entity, ctx));
    }

    public async Task<SavedViewOpResult> SetPinnedAsync(
        string ownerKey,
        string idOrKey,
        bool isPinned,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var entity = await FindTrackedAsync(idOrKey, ct);
        if (entity is null)
        {
            return new SavedViewOpResult(false, 404, "NOT_FOUND", "Không tìm thấy bộ lọc đã lưu.");
        }

        var normOwner = NormalizeKey(ownerKey, "anonymous");
        if (!entity.IsSystemPreset && !CanModify(entity, normOwner, isAdmin))
        {
            return new SavedViewOpResult(false, 403, "FORBIDDEN", "Bạn không có quyền ghim bộ lọc của người dùng khác.");
        }

        entity.IsPinned = isPinned;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        var ctx = await LoadEvalContextAsync([entity.ScreenKey], ct);
        return new SavedViewOpResult(
            true,
            200,
            null,
            isPinned ? "Đã ghim bộ lọc lên đầu." : "Đã bỏ ghim bộ lọc.",
            ToDto(entity, ctx));
    }

    public async Task<SavedViewOpResult> DeleteAsync(
        string ownerKey,
        string idOrKey,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var entity = await FindTrackedAsync(idOrKey, ct);
        if (entity is null)
        {
            return new SavedViewOpResult(false, 404, "NOT_FOUND", "Không tìm thấy bộ lọc đã lưu để xóa.");
        }

        if (entity.IsSystemPreset)
        {
            return new SavedViewOpResult(false, 400, "SYSTEM_PRESET_LOCKED", "Không thể xóa bộ lọc mặc định hệ thống.");
        }

        var normOwner = NormalizeKey(ownerKey, "anonymous");
        if (!CanModify(entity, normOwner, isAdmin))
        {
            return new SavedViewOpResult(false, 403, "FORBIDDEN", "Bạn không có quyền xóa bộ lọc này.");
        }

        db.UserSavedViews.Remove(entity);
        await db.SaveChangesAsync(ct);
        return new SavedViewOpResult(true, 200, null, "Đã xóa bộ lọc.");
    }

    public async Task<SavedViewEvaluateResult?> EvaluateViewAsync(
        string idOrKey,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default)
    {
        var entity = await FindNoTrackingAsync(idOrKey, ct);
        if (entity is null) return null;

        var preset = SavedFilterPreset.Parse(entity.FiltersJson);
        return await EvaluatePresetAsync(entity.ScreenKey, preset, entity.ViewKey, entity.Name, page, pageSize, ct);
    }

    public async Task<SavedViewEvaluateResult> EvaluatePresetAsync(
        string screenKey,
        SavedFilterPreset preset,
        string? viewId = null,
        string? viewName = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default)
    {
        var normScreen = NormalizeKey(screenKey, "etickets").ToLowerInvariant();
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 200);

        var ctx = await LoadEvalContextAsync([normScreen], ct);

        if (normScreen.StartsWith("customer", StringComparison.OrdinalIgnoreCase))
        {
            var matched = ctx.Customers
                .Where(c => MatchesCustomerPreset(c, preset, ctx))
                .ToList();

            var total = matched.Count;
            var paged = matched
                .Skip((safePage - 1) * safeSize)
                .Take(safeSize)
                .Select(c => (object)new
                {
                    c.Id,
                    c.CustomerCode,
                    c.CustomerName,
                    c.Phone,
                    c.Email,
                    c.Address,
                    c.Status,
                    c.StatusText,
                    c.CreatedDate,
                    isVip = ctx.VipCustomerCodes.Contains(c.CustomerCode) || ctx.VipCustomerSysCodes.Contains($"CUS_SYS_{c.CustomerCode}"),
                    hasUnanswered = ctx.UnansweredCustomerCodes.Contains(c.CustomerCode) || ctx.UnansweredCustomerSysCodes.Contains($"CUS_SYS_{c.CustomerCode}")
                })
                .ToList();

            return new SavedViewEvaluateResult(normScreen, viewId, viewName, preset, total, safePage, safeSize, paged);
        }

        var tickets = ctx.Tickets
            .Where(t => MatchesTicketPreset(t, preset, ctx))
            .ToList();

        var totalTickets = tickets.Count;
        var pagedTickets = tickets
            .Skip((safePage - 1) * safeSize)
            .Take(safeSize)
            .Select(t => (object)new
            {
                t.Id,
                t.TicketID,
                t.TicketName,
                t.TicketStatus,
                t.TicketPriority,
                t.TicketType,
                t.DepartmentCode,
                t.DepartmentName,
                t.AgentCode,
                t.AgentName,
                t.CustomerCodeSys,
                t.CustomerCode,
                t.CustomerName,
                t.CustomerPhoneNo,
                t.CustomerEmail,
                t.TicketDeadline,
                t.CreateDTimeUTC,
                t.Tags,
                t.FlagOutOfDate,
                t.FlagNotRespondingSLA,
                t.SlaWarningLevel,
                isOverdue = IsTicketSlaOverdue(t)
            })
            .ToList();

        return new SavedViewEvaluateResult(normScreen, viewId, viewName, preset, totalTickets, safePage, safeSize, pagedTickets);
    }

    private async Task<UserSavedView?> FindNoTrackingAsync(string idOrKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idOrKey)) return null;
        var key = idOrKey.Trim();
        if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numId))
        {
            return await db.UserSavedViews.AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == numId || v.ViewKey == key, ct);
        }
        return await db.UserSavedViews.AsNoTracking()
            .FirstOrDefaultAsync(v => v.ViewKey == key, ct);
    }

    private async Task<UserSavedView?> FindTrackedAsync(string idOrKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idOrKey)) return null;
        var key = idOrKey.Trim();
        if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numId))
        {
            return await db.UserSavedViews
                .FirstOrDefaultAsync(v => v.Id == numId || v.ViewKey == key, ct);
        }
        return await db.UserSavedViews
            .FirstOrDefaultAsync(v => v.ViewKey == key, ct);
    }

    private sealed class EvalContext
    {
        public List<EtTicket> Tickets { get; init; } = [];
        public List<MstCustomer> Customers { get; init; } = [];
        public HashSet<string> VipCustomerCodes { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> VipCustomerSysCodes { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> UnansweredCustomerCodes { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> UnansweredCustomerSysCodes { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private async Task<EvalContext> LoadEvalContextAsync(IEnumerable<string> screenKeys, CancellationToken ct)
    {
        var keys = screenKeys.Select(k => k.ToLowerInvariant()).ToList();
        var needTickets = keys.Any(k => !k.StartsWith("customer", StringComparison.Ordinal));
        var needCustomers = keys.Any(k => k.StartsWith("customer", StringComparison.Ordinal));

        var tickets = (needTickets || needCustomers)
            ? await db.EtTickets.AsNoTracking().OrderByDescending(t => t.Id).ToListAsync(ct)
            : [];

        var customers = needCustomers
            ? await db.MstCustomers.AsNoTracking().OrderByDescending(c => c.Id).ToListAsync(ct)
            : [];

        var vipCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var vipSysCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unansweredCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unansweredSysCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (needTickets || needCustomers)
        {
            var vipGroupLinks = await db.MstCustomerInCustomerGroups.AsNoTracking()
                .Where(g => g.CustomerGrpCode == "GRP_VIP" || (g.mcg_CustomerGrpName != null && g.mcg_CustomerGrpName.Contains("VIP")))
                .ToListAsync(ct);

            foreach (var g in vipGroupLinks)
            {
                if (!string.IsNullOrWhiteSpace(g.CustomerCodeSys)) vipSysCodes.Add(g.CustomerCodeSys);
                if (!string.IsNullOrWhiteSpace(g.mc_CustomerCode)) vipCodes.Add(g.mc_CustomerCode);
            }

            var vipV20s = await db.MstCustomerV20s.AsNoTracking()
                .Where(v => v.CustomerGrpCode == "GRP_VIP")
                .Select(v => new { v.CustomerCode, v.CustomerCodeSys })
                .ToListAsync(ct);
            foreach (var v in vipV20s)
            {
                if (!string.IsNullOrWhiteSpace(v.CustomerCode)) vipCodes.Add(v.CustomerCode);
                if (!string.IsNullOrWhiteSpace(v.CustomerCodeSys)) vipSysCodes.Add(v.CustomerCodeSys);
            }

            foreach (var t in tickets)
            {
                var isTicketVip =
                    (!string.IsNullOrWhiteSpace(t.Tags) && t.Tags.Contains("vip", StringComparison.OrdinalIgnoreCase)) ||
                    string.Equals(t.DepartmentCode, "VIP", StringComparison.OrdinalIgnoreCase);

                if (isTicketVip)
                {
                    if (!string.IsNullOrWhiteSpace(t.CustomerCode)) vipCodes.Add(t.CustomerCode);
                    if (!string.IsNullOrWhiteSpace(t.CustomerCodeSys)) vipSysCodes.Add(t.CustomerCodeSys);
                }

                var isUnanswered = UnansweredTicketStatuses.Contains(t.TicketStatus ?? string.Empty)
                    || t.FlagNotRespondingSLA;
                if (isUnanswered)
                {
                    if (!string.IsNullOrWhiteSpace(t.CustomerCode)) unansweredCodes.Add(t.CustomerCode);
                    if (!string.IsNullOrWhiteSpace(t.CustomerCodeSys)) unansweredSysCodes.Add(t.CustomerCodeSys);
                }
            }

            if (needCustomers)
            {
                var missedCalls = await db.Calls.AsNoTracking()
                    .Where(c => c.Outcome == CallOutcome.Missed && c.CustomerName != null)
                    .Select(c => c.CustomerName!)
                    .ToListAsync(ct);
                var unreadConvs = await db.Conversations.AsNoTracking()
                    .Where(cv => cv.UnreadCount > 0)
                    .Select(cv => cv.CustomerId)
                    .ToListAsync(ct);

                if (missedCalls.Count > 0 || unreadConvs.Count > 0)
                {
                    var csMap = unreadConvs.Count > 0
                        ? await db.CsCustomers.AsNoTracking()
                            .Where(cs => unreadConvs.Contains(cs.Id) && cs.Code != null)
                            .Select(cs => cs.Code!)
                            .ToListAsync(ct)
                        : [];

                    foreach (var code in csMap) unansweredCodes.Add(code);
                    foreach (var cust in customers)
                    {
                        if (missedCalls.Any(m => string.Equals(m, cust.CustomerName, StringComparison.OrdinalIgnoreCase)))
                        {
                            unansweredCodes.Add(cust.CustomerCode);
                        }
                    }
                }
            }
        }

        return new EvalContext
        {
            Tickets = tickets,
            Customers = customers,
            VipCustomerCodes = vipCodes,
            VipCustomerSysCodes = vipSysCodes,
            UnansweredCustomerCodes = unansweredCodes,
            UnansweredCustomerSysCodes = unansweredSysCodes
        };
    }

    private static SavedViewDto ToDto(UserSavedView v, EvalContext? ctx)
    {
        var preset = SavedFilterPreset.Parse(v.FiltersJson);
        int? matchCount = null;
        if (ctx is not null)
        {
            matchCount = v.ScreenKey.StartsWith("customer", StringComparison.OrdinalIgnoreCase)
                ? ctx.Customers.Count(c => MatchesCustomerPreset(c, preset, ctx))
                : ctx.Tickets.Count(t => MatchesTicketPreset(t, preset, ctx));
        }

        return new SavedViewDto(
            Id: v.ViewKey,
            NumericId: v.Id,
            ViewKey: v.ViewKey,
            OwnerKey: v.OwnerKey,
            AppCode: v.AppCode,
            ScreenKey: v.ScreenKey,
            Name: v.Name,
            Description: v.Description,
            PresetCode: v.PresetCode ?? preset.PresetCode,
            FiltersJson: v.FiltersJson,
            Filters: preset,
            ColumnsJson: v.ColumnsJson,
            SortField: v.SortField,
            SortDirection: v.SortDirection,
            IsPinned: v.IsPinned,
            IsSystemPreset: v.IsSystemPreset,
            DisplayOrder: v.DisplayOrder,
            MatchCount: matchCount,
            CreatedAtUtc: v.CreatedAtUtc,
            UpdatedAtUtc: v.UpdatedAtUtc);
    }

    private static bool MatchesTicketPreset(EtTicket t, SavedFilterPreset p, EvalContext ctx)
    {
        if (p.SlaOverdueOnly == true || string.Equals(p.StatusTab, "SLA", StringComparison.OrdinalIgnoreCase))
        {
            if (!IsTicketSlaOverdue(t)) return false;
        }
        else if (string.Equals(p.StatusTab, "UNPROCESSED", StringComparison.OrdinalIgnoreCase))
        {
            var st = (t.TicketStatus ?? string.Empty).ToUpperInvariant();
            if (st is not ("NEW" or "OPEN" or "ASSIGNED")) return false;
        }
        else if (string.Equals(p.StatusTab, "PROCESSING", StringComparison.OrdinalIgnoreCase))
        {
            var st = (t.TicketStatus ?? string.Empty).ToUpperInvariant();
            if (st is not ("PROCESSING" or "ESCALATED" or "REOPENED") && !st.StartsWith("ONHOLD", StringComparison.Ordinal))
                return false;
        }
        else if (string.Equals(p.StatusTab, "SOLVED", StringComparison.OrdinalIgnoreCase))
        {
            if (!string.Equals(t.TicketStatus, EtTicketConst.STATUS_SOLVED, StringComparison.OrdinalIgnoreCase))
                return false;
        }
        else if (string.Equals(p.StatusTab, "CLOSED", StringComparison.OrdinalIgnoreCase))
        {
            var st = (t.TicketStatus ?? string.Empty).ToUpperInvariant();
            if (st != EtTicketConst.STATUS_CLOSED && !st.StartsWith("CANCEL", StringComparison.Ordinal))
                return false;
        }

        if (p.PendingApprovalToday == true)
        {
            var st = (t.TicketStatus ?? string.Empty).ToUpperInvariant();
            if (!PendingApprovalStatuses.Contains(st)) return false;
            if (!IsCreatedToday(t)) return false;
        }
        else
        {
            if (p.CreatedTodayOnly == true && !IsCreatedToday(t)) return false;
            if (!string.IsNullOrWhiteSpace(p.TicketStatus) &&
                !string.Equals(t.TicketStatus, p.TicketStatus.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        if (p.VipOnly == true)
        {
            var isVip =
                (!string.IsNullOrWhiteSpace(t.Tags) && t.Tags.Contains("vip", StringComparison.OrdinalIgnoreCase)) ||
                string.Equals(t.DepartmentCode, "VIP", StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(t.CustomerCode) && ctx.VipCustomerCodes.Contains(t.CustomerCode)) ||
                (!string.IsNullOrWhiteSpace(t.CustomerCodeSys) && ctx.VipCustomerSysCodes.Contains(t.CustomerCodeSys));
            if (!isVip) return false;
        }

        if (p.UnansweredOnly == true)
        {
            if (!UnansweredTicketStatuses.Contains(t.TicketStatus ?? string.Empty) && !t.FlagNotRespondingSLA)
                return false;
        }

        if (!string.IsNullOrWhiteSpace(p.TicketPriority) &&
            !string.Equals(t.TicketPriority, p.TicketPriority.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.DepartmentCode) &&
            !string.Equals(t.DepartmentCode, p.DepartmentCode.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.AgentCode) &&
            !string.Equals(t.AgentCode, p.AgentCode.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.TicketID) &&
            !t.TicketID.Contains(p.TicketID.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.TicketName) &&
            !t.TicketName.Contains(p.TicketName.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.Q))
        {
            var q = p.Q.Trim();
            var hit = t.TicketID.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                      t.TicketName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                      (t.CustomerName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                      (t.Tags?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false);
            if (!hit) return false;
        }

        return true;
    }

    private static bool MatchesCustomerPreset(MstCustomer c, SavedFilterPreset p, EvalContext ctx)
    {
        if (!string.IsNullOrWhiteSpace(p.Status) &&
            int.TryParse(p.Status.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var st) &&
            c.Status != st)
        {
            return false;
        }

        if (p.VipOnly == true || string.Equals(p.CustomerGroupCode, "GRP_VIP", StringComparison.OrdinalIgnoreCase))
        {
            var isVip = ctx.VipCustomerCodes.Contains(c.CustomerCode) ||
                        ctx.VipCustomerSysCodes.Contains($"CUS_SYS_{c.CustomerCode}");
            if (!isVip) return false;
        }

        if (p.UnansweredOnly == true)
        {
            var hasUnanswered = ctx.UnansweredCustomerCodes.Contains(c.CustomerCode) ||
                                ctx.UnansweredCustomerSysCodes.Contains($"CUS_SYS_{c.CustomerCode}");
            if (!hasUnanswered) return false;
        }

        if (!string.IsNullOrWhiteSpace(p.Code) &&
            !c.CustomerCode.Contains(p.Code.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.Name) &&
            !c.CustomerName.Contains(p.Name.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.Email) &&
            !(c.Email?.Contains(p.Email.Trim(), StringComparison.OrdinalIgnoreCase) ?? false))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.Phone) &&
            !(c.Phone?.Contains(p.Phone.Trim(), StringComparison.OrdinalIgnoreCase) ?? false))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.Q))
        {
            var q = p.Q.Trim();
            var hit = c.CustomerCode.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                      c.CustomerName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                      (c.Phone?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                      (c.Email?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false);
            if (!hit) return false;
        }

        return true;
    }

    private static bool IsTicketSlaOverdue(EtTicket t)
    {
        if (t.FlagOutOfDate || string.Equals(t.SlaWarningLevel, "BREACH_100", StringComparison.OrdinalIgnoreCase))
            return true;

        var st = (t.TicketStatus ?? string.Empty).ToUpperInvariant();
        if (ClosedStatuses.Contains(st)) return false;

        if (!string.IsNullOrWhiteSpace(t.TicketDeadline) && TryParseTimestamp(t.TicketDeadline, out var deadline))
        {
            return deadline < DateTime.Now;
        }
        return false;
    }

    private static bool IsCreatedToday(EtTicket t)
    {
        var raw = !string.IsNullOrWhiteSpace(t.CreateDTimeUTC) ? t.CreateDTimeUTC : t.ReceptionDTimeUTC;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        if (!TryParseTimestamp(raw, out var dt)) return false;
        var todayLocal = DateTime.Today;
        var todayUtc = DateTime.UtcNow.Date;
        return dt.Date == todayLocal || dt.Date == todayUtc;
    }

    private static bool TryParseTimestamp(string raw, out DateTime parsed)
    {
        var formats = new[]
        {
            SkyCsService.DangThoiGian,
            "yyyy-MM-dd HH:mm",
            "yyyy-MM-dd",
            "O"
        };
        if (DateTime.TryParseExact(raw.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out parsed))
            return true;
        return DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out parsed);
    }

    private static string ResolveFiltersJson(string? rawJson, SavedFilterPreset? presetObj, out string? error)
    {
        error = null;
        var json = !string.IsNullOrWhiteSpace(rawJson)
            ? rawJson.Trim()
            : presetObj is not null
                ? presetObj.ToJson()
                : "{}";

        if (json.Length > MaxFiltersJsonLength)
        {
            error = "Dữ liệu bộ lọc vượt quá giới hạn 16KB.";
            return "{}";
        }

        try
        {
            using var _ = JsonDocument.Parse(json);
            return json;
        }
        catch (JsonException)
        {
            error = "FiltersJson không phải chuỗi JSON hợp lệ.";
            return "{}";
        }
    }

    private static bool CanModify(UserSavedView entity, string normOwner, bool isAdmin)
        => isAdmin || string.Equals(entity.OwnerKey, normOwner, StringComparison.OrdinalIgnoreCase);

    private static string? NormalizeSortDirection(string? dir)
    {
        if (string.IsNullOrWhiteSpace(dir)) return null;
        return dir.Trim().Equals("asc", StringComparison.OrdinalIgnoreCase) ? "asc" : "desc";
    }

    private static string NormalizeKey(string? value, string fallback)
    {
        var raw = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        return raw.Length > 120 ? raw[..120] : raw;
    }
}
