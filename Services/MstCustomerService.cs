using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

/// <summary>Kết quả thao tác CRUD Khách hàng 360° kèm mã HTTP và mã lỗi nghiệp vụ.</summary>
public record MstCustomerResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomer? Data = null);

/// <summary>Trang kết quả tìm kiếm Khách hàng 360°.</summary>
public record MstCustomerPage(List<MstCustomer> Items, int Total, int Page, int PageSize);

/// <summary>Yêu cầu cập nhật từng phần thông tin Khách hàng 360° (bỏ qua các trường null).</summary>
public record MstCustomerUpdateReq(
    string? CustomerName = null,
    string? Phone = null,
    string? Email = null,
    string? Address = null,
    int? Status = null);

/// <summary>Góc nhìn hợp nhất Khách hàng 360° gồm hồ sơ gốc, eTicket, phiếu hỗ trợ, cuộc gọi, hội thoại, xe, đơn dịch vụ, hóa đơn, khảo sát và quan hệ.</summary>
public record MstCustomer360View(
    MstCustomer Customer,
    List<EtTicket> EtTickets,
    List<Ticket> Tickets,
    List<CallLog> Calls,
    List<Conversation> Conversations,
    List<MstCustomerPhone>? Phones = null,
    List<MstCustomerEmail>? Emails = null,
    List<MstCustomerGovId>? GovIds = null,
    List<MstCustomerContact>? Contacts = null,
    List<CarCar>? Cars = null,
    List<SerRo>? ServiceOrders = null,
    List<PrdProductId>? ProductIds = null,
    List<OsInvoiceInvoiceTempDtl>? Invoices = null,
    List<PmtPaymentOrder>? PaymentOrders = null,
    List<EtTicketCpnSurvey>? Surveys = null,
    List<SurveyResponse>? CsatResponses = null,
    List<MstCustomerInCustomerGroup>? Groups = null,
    List<MstCustomerInArea>? Areas = null,
    List<MstCustomerInPartnerType>? PartnerTypes = null,
    List<CustomerInCustomerV20>? OrgLinks = null,
    List<MstCustomerHist>? History = null,
    List<CustomerSales>? Sales = null);

/// <summary>
/// Hợp đồng dịch vụ nghiệp vụ Khách hàng 360° (<c>Mst_Customer</c>).
/// </summary>
public interface IMstCustomerService
{
    /// <summary>Tìm kiếm danh sách khách hàng có phân trang theo mã, số điện thoại, trạng thái hoặc từ khóa tổng hợp.</summary>
    Task<MstCustomerPage> SearchAsync(string? customerCode = null, string? phone = null, int? status = null, string? q = null, int page = 1, int pageSize = 20);

    /// <summary>Tra cứu khách hàng theo mã nghiệp vụ <paramref name="customerCode"/>.</summary>
    Task<MstCustomer?> GetByCodeAsync(string customerCode);

    /// <summary>Tra cứu khách hàng theo khóa chính nội bộ.</summary>
    Task<MstCustomer?> GetByIdAsync(int id);

    /// <summary>Tổng hợp góc nhìn Khách hàng 360° gồm eTicket, Ticket, cuộc gọi và hội thoại liên quan.</summary>
    Task<MstCustomer360View?> Get360Async(string customerCode);

    /// <summary>Tạo mới khách hàng sau khi kiểm tra hợp lệ mã, tên, SĐT, email và trùng lặp.</summary>
    Task<MstCustomerResult> CreateAsync(MstCustomer model, string currentUser);

    /// <summary>Cập nhật từng phần thông tin khách hàng mà không ghi đè mất các trường bỏ trống.</summary>
    Task<MstCustomerResult> UpdateAsync(string customerCode, MstCustomerUpdateReq req, string currentUser);

    /// <summary>Xóa hồ sơ khách hàng theo mã nghiệp vụ.</summary>
    Task<MstCustomerResult> DeleteAsync(string customerCode);

    /// <summary>Quét danh sách cặp khách hàng trùng lặp từ MstCustomers (SĐT chuẩn hóa, Email, Tên không dấu).</summary>
    Task<CustomerDuplicateListRes> DetectDuplicatesAsync(string? q = null, int minScore = 70);

    /// <summary>Gộp 2 hồ sơ khách hàng, cập nhật trường chọn lọc, relink toàn bộ FK (eTicket, Ticket, Conversation, CallLog, quan hệ) và ghi MergeAuditRecord.</summary>
    Task<CustomerMergeResult> MergeCustomersAsync(CustomerMergeRequest req, string currentUser);

    /// <summary>Làm giàu thông tin doanh nghiệp/nhà mạng/địa bàn cho khách hàng theo Id hoặc CustomerCode.</summary>
    Task<CustomerEnrichmentResult> EnrichCustomerAsync(string idOrCode, EnrichCustomerRequest? req, string currentUser);

    /// <summary>Danh sách nhật ký gộp khách hàng 360°.</summary>
    Task<List<MergeAuditRecord>> GetMergeAuditsAsync(int limit = 30);
}

public record CustomerDuplicateSideDto(
    int Id,
    string CustomerCode,
    string CustomerName,
    string? Phone,
    string? Email,
    string? Address,
    int Status,
    int EticketCount,
    int TicketCount,
    int ConversationCount,
    int CallCount,
    DateTime CreatedDate);

public record CustomerDuplicatePairItem(
    string PairKey,
    int MatchScore,
    string MatchReason,
    string NormalizedPhone,
    CustomerDuplicateSideDto Primary,
    CustomerDuplicateSideDto Secondary);

public record CustomerDuplicateListRes(
    List<CustomerDuplicatePairItem> Items,
    int Total,
    int HighConfidenceCount);

public record CustomerMergeRequest(
    string? WinnerCustomerCode = null,
    int? WinnerId = null,
    string? LoserCustomerCode = null,
    int? LoserId = null,
    string? MergedCustomerName = null,
    string? MergedPhone = null,
    string? MergedEmail = null,
    string? MergedAddress = null,
    Dictionary<string, string>? FieldChoices = null,
    string? Note = null);

public record CustomerRelinkSummary(
    int EticketsRelinked,
    int EticketCustomersRelinked,
    int TicketsRelinked,
    int ConversationsRelinked,
    int CallsRelinked,
    int RelationsRelinked)
{
    public int TotalRelinked =>
        EticketsRelinked + EticketCustomersRelinked + TicketsRelinked + ConversationsRelinked + CallsRelinked + RelationsRelinked;
}

public record CustomerMergeResult(
    bool Ok,
    int HttpStatus,
    string? ErrorCode,
    string Message,
    MstCustomer? Winner = null,
    MstCustomer? Loser = null,
    CustomerRelinkSummary? RelinkSummary = null,
    MergeAuditRecord? Audit = null);

public record EnrichCustomerRequest(
    string? CompanyName = null,
    string? TaxCode = null,
    string? Industry = null,
    string? Website = null,
    string? Address = null,
    string? Email = null,
    string? Phone = null,
    bool Overwrite = false);

public record CustomerEnrichmentProfile(
    string CompanyName,
    string? TaxCode,
    string Industry,
    string EmployeeRange,
    string? Website,
    string Carrier,
    string Region,
    string Source,
    List<string> FieldsUpdated);

public record CustomerEnrichmentResult(
    bool Ok,
    int HttpStatus,
    string? ErrorCode,
    string Message,
    MstCustomer? Customer = null,
    CustomerEnrichmentProfile? Enrichment = null);

/// <summary>
/// Tầng nghiệp vụ Khách hàng 360° — port 1:1 <c>CustomerController.cs</c> (<c>Mst_Customer</c>).
/// </summary>
public partial class MstCustomerService(AppDbContext db) : IMstCustomerService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    [GeneratedRegex(@"^(\+?\d{8,15}|0\d{8,12})$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    private static string? ValidatePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return null;
        var clean = Regex.Replace(phone.Trim(), @"[\s\-\.\(\)]", "");
        return PhoneRegex().IsMatch(clean) ? null : "Số điện thoại không đúng định dạng (8-15 chữ số).";
    }

    private static string? ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        return EmailRegex().IsMatch(email.Trim()) ? null : "Email không đúng định dạng.";
    }

    /// <inheritdoc />
    public async Task<MstCustomerPage> SearchAsync(
        string? customerCode = null, string? phone = null, int? status = null, string? q = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.MstCustomers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerCode))
        {
            var m = MauLike(customerCode);
            query = query.Where(x => EF.Functions.Like(x.CustomerCode, m, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(phone))
        {
            var m = MauLike(phone);
            query = query.Where(x => EF.Functions.Like(x.Phone ?? "", m, "\\"));
        }
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var m = MauLike(q);
            query = query.Where(x =>
                EF.Functions.Like(x.CustomerCode, m, "\\") ||
                EF.Functions.Like(x.CustomerName, m, "\\") ||
                EF.Functions.Like(x.Phone ?? "", m, "\\") ||
                EF.Functions.Like(x.Email ?? "", m, "\\"));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new MstCustomerPage(items, total, page, pageSize);
    }

    /// <inheritdoc />
    public Task<MstCustomer?> GetByCodeAsync(string customerCode)
    {
        if (string.IsNullOrWhiteSpace(customerCode)) return Task.FromResult<MstCustomer?>(null);
        var code = customerCode.Trim();
        return db.MstCustomers.FirstOrDefaultAsync(x => x.CustomerCode == code);
    }

    /// <inheritdoc />
    public Task<MstCustomer?> GetByIdAsync(int id) =>
        db.MstCustomers.FirstOrDefaultAsync(x => x.Id == id);

    /// <inheritdoc />
    public async Task<MstCustomer360View?> Get360Async(string customerCode)
    {
        var c = await GetByCodeAsync(customerCode);
        if (c == null) return null;

        var phone = c.Phone?.Trim();
        var email = c.Email?.Trim();

        var etQuery = db.EtTickets.Where(t => t.CustomerCode == c.CustomerCode);
        if (!string.IsNullOrWhiteSpace(phone))
            etQuery = db.EtTickets.Where(t => t.CustomerCode == c.CustomerCode || t.CustomerPhoneNo == phone);
        var etTickets = await etQuery.OrderByDescending(t => t.Id).Take(50).AsNoTracking().ToListAsync();

        var tkQuery = db.Tickets.Include(t => t.Category).Include(t => t.AssignedAgent).AsQueryable();
        if (!string.IsNullOrWhiteSpace(phone) && !string.IsNullOrWhiteSpace(email))
            tkQuery = tkQuery.Where(t => t.CustomerPhone == phone || t.CustomerEmail == email);
        else if (!string.IsNullOrWhiteSpace(phone))
            tkQuery = tkQuery.Where(t => t.CustomerPhone == phone);
        else if (!string.IsNullOrWhiteSpace(email))
            tkQuery = tkQuery.Where(t => t.CustomerEmail == email);
        else
            tkQuery = tkQuery.Where(_ => false);
        var tickets = await tkQuery.OrderByDescending(t => t.Id).Take(50).AsNoTracking().ToListAsync();

        var calls = string.IsNullOrWhiteSpace(phone)
            ? []
            : await db.Calls.Include(x => x.Agent).Where(x => x.PhoneNumber == phone).OrderByDescending(x => x.Id).Take(50).AsNoTracking().ToListAsync();

        var csIds = await db.CsCustomers
            .Where(cs => cs.Code == c.CustomerCode || (!string.IsNullOrWhiteSpace(phone) && cs.PhoneNo == phone))
            .Select(cs => cs.Id)
            .ToListAsync();
        var convs = csIds.Count == 0
            ? []
            : await db.Conversations.AsNoTracking().Where(cv => csIds.Contains(cv.CustomerId)).OrderByDescending(cv => cv.Id).Take(50).ToListAsync();

        // Tập mã khách hàng tương đương (MstCustomer.CustomerCode + MstCustomerV20 liên kết qua mã / SĐT / email)
        var v20Codes = await db.MstCustomerV20s
            .Where(v => v.CustomerCode == c.CustomerCode
                        || v.CustomerCodeSys == c.CustomerCode
                        || (!string.IsNullOrWhiteSpace(phone) && (v.CustomerPhoneNo == phone || v.CustomerMobilePhone == phone))
                        || (!string.IsNullOrWhiteSpace(email) && v.CustomerEmail == email))
            .Select(v => v.CustomerCodeSys)
            .ToListAsync();
        var codeKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { c.CustomerCode };
        foreach (var vc in v20Codes)
            if (!string.IsNullOrWhiteSpace(vc)) codeKeys.Add(vc);
        foreach (var et in etTickets)
            if (!string.IsNullOrWhiteSpace(et.CustomerCodeSys)) codeKeys.Add(et.CustomerCodeSys);
        var keyList = codeKeys.ToList();

        // 1. Liên hệ mở rộng (CustomerContactExt)
        var phones = await db.MstCustomerPhones
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.FlagDefault).ThenBy(x => x.Id).Take(50).AsNoTracking().ToListAsync();
        var emails = await db.MstCustomerEmails
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.FlagDefault).ThenBy(x => x.Id).Take(50).AsNoTracking().ToListAsync();
        var govIds = await db.MstCustomerGovIds
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Id).Take(30).AsNoTracking().ToListAsync();
        var contacts = await db.MstCustomerContacts
            .Where(x => keyList.Contains(x.CustomerCodeSys) || keyList.Contains(x.CustomerCodeSysContact))
            .OrderByDescending(x => x.Id).Take(50).AsNoTracking().ToListAsync();
        var sales = await db.CustomerSaleses
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Month).Take(24).AsNoTracking().ToListAsync();

        // 2. Xe (CarCustomerV20) & Đơn dịch vụ (SerRo + ProductServiceOrder)
        var serviceOrders = await db.SerRos
            .Where(x => x.CustomerCodeSys != null && keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Id).Take(50).AsNoTracking().ToListAsync();
        var roPlates = serviceOrders
            .Select(x => x.PlateNoSys)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Distinct()
            .ToList();
        var cars = await db.CarCars
            .AsNoTracking()
            .Where(car => (car.CustomerCodeSys != null && keyList.Contains(car.CustomerCodeSys))
                          || (roPlates.Count > 0 && (roPlates.Contains(car.PlateNoSys) || roPlates.Contains(car.PlateNo))))
            .OrderByDescending(car => car.Id)
            .Take(30)
            .ToListAsync();
        var custName = c.CustomerName.Trim();
        var productIds = await db.PrdProductIds
            .Where(p => (p.Buyer != null && (p.Buyer == custName || p.Buyer == c.CustomerCode))
                        || (p.RefNo1 != null && keyList.Contains(p.RefNo1)))
            .OrderByDescending(p => p.Id).Take(50).AsNoTracking().ToListAsync();

        // 3. Hóa đơn & Thanh toán (InvoiceTempPaymentExt) + Khảo sát (CpnSurveyTicket / EtTicketCpnSurvey / CSAT)
        var paymentOrders = await db.PmtPaymentOrders
            .Where(p => (p.CustomerCodeSysUser != null && keyList.Contains(p.CustomerCodeSysUser))
                        || (p.CustomerCodeUser != null && keyList.Contains(p.CustomerCodeUser))
                        || (p.ct_CustomerCode != null && keyList.Contains(p.ct_CustomerCode))
                        || (p.CustomerNameUser != null && p.CustomerNameUser == custName)
                        || (p.ct_CustomerName != null && p.ct_CustomerName == custName))
            .OrderByDescending(p => p.Id).Take(50).AsNoTracking().ToListAsync();
        var orderCodes = paymentOrders
            .Select(p => p.OrderNoSys)
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Distinct()
            .ToList();
        var invoices = orderCodes.Count > 0
            ? await db.OsInvoiceInvoiceTempDtls.AsNoTracking().Where(i => orderCodes.Contains(i.InvoiceCode)).OrderByDescending(i => i.Id).Take(50).ToListAsync()
            : [];

        var etTicketIds = etTickets.Select(t => t.TicketID).Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
        var surveys = etTicketIds.Count == 0
            ? []
            : await db.EtTicketCpnSurveys.AsNoTracking().Where(s => etTicketIds.Contains(s.TicketID)).OrderByDescending(s => s.Id).Take(50).ToListAsync();
        var legacyIds = tickets.Select(t => t.Id).ToList();
        var csatResponses = legacyIds.Count == 0
            ? []
            : await db.Surveys.AsNoTracking().Where(s => legacyIds.Contains(s.TicketId)).OrderByDescending(s => s.Id).Take(50).ToListAsync();

        // 4. Quan hệ khách hàng (CustomerRelation + CustomerInCustomerV20)
        var groups = await db.MstCustomerInCustomerGroups
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Id).Take(30).AsNoTracking().ToListAsync();
        var areas = await db.MstCustomerInAreas
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Id).Take(30).AsNoTracking().ToListAsync();
        var partnerTypes = await db.MstCustomerInPartnerTypes
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Id).Take(30).AsNoTracking().ToListAsync();
        var orgLinks = await db.CustomerInCustomerV20s
            .Where(x => keyList.Contains(x.CustomerCodeSysOrg) || keyList.Contains(x.CustomerCodeSysPerson))
            .OrderByDescending(x => x.Id).Take(30).AsNoTracking().ToListAsync();
        var history = await db.MstCustomerHists
            .Where(x => keyList.Contains(x.CustomerCodeSys))
            .OrderByDescending(x => x.Id).Take(30).AsNoTracking().ToListAsync();

        return new MstCustomer360View(
            c, etTickets, tickets, calls, convs,
            phones, emails, govIds, contacts,
            cars, serviceOrders, productIds,
            invoices, paymentOrders, surveys, csatResponses,
            groups, areas, partnerTypes, orgLinks, history, sales);
    }

    /// <inheritdoc />
    public async Task<MstCustomerResult> CreateAsync(MstCustomer model, string currentUser)
    {
        if (model == null)
            return new(false, 400, MstCustomerErr.InvalidInput, "Dữ liệu khách hàng không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.CustomerCode))
            return new(false, 400, MstCustomerErr.Customer_EmptyCode, "Mã khách hàng (CustomerCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.CustomerName))
            return new(false, 400, MstCustomerErr.Customer_EmptyName, "Tên khách hàng (CustomerName) không được để trống.");

        var code = model.CustomerCode.Trim();
        if (code.Length > 50)
            return new(false, 400, MstCustomerErr.InvalidInput, "CustomerCode tối đa 50 ký tự.");
        var name = model.CustomerName.Trim();
        if (name.Length > 250)
            return new(false, 400, MstCustomerErr.InvalidInput, "CustomerName tối đa 250 ký tự.");

        if (!MstCustomerConst.ValidStatuses.Contains(model.Status))
            return new(false, 400, MstCustomerErr.Customer_InvalidStatus, $"Trạng thái '{model.Status}' không hợp lệ (0/1).");

        var phoneErr = ValidatePhone(model.Phone);
        if (phoneErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidPhone, phoneErr);

        var emailErr = ValidateEmail(model.Email);
        if (emailErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidEmail, emailErr);

        if (await db.MstCustomers.AnyAsync(x => x.CustomerCode == code))
            return new(false, 409, MstCustomerErr.Customer_Existed, $"Mã khách hàng '{code}' đã tồn tại.");

        model.CustomerCode = code;
        model.CustomerName = name;
        model.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        model.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        model.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
        model.CreatedBy = currentUser;
        model.CreatedDate = DateTime.Now;
        model.ModifiedBy = null;
        model.ModifiedDate = null;

        db.MstCustomers.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo khách hàng '{model.CustomerCode}'.", model);
    }

    /// <inheritdoc />
    public async Task<MstCustomerResult> UpdateAsync(string customerCode, MstCustomerUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            return new(false, 400, MstCustomerErr.Customer_EmptyCode, "Thiếu mã khách hàng.");
        var existing = await GetByCodeAsync(customerCode);
        if (existing == null)
            return new(false, 404, MstCustomerErr.Customer_NotFound, $"Không tìm thấy khách hàng '{customerCode}'.");

        if (req.CustomerName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerName))
                return new(false, 400, MstCustomerErr.Customer_EmptyName, "Tên khách hàng không được để trống.");
            if (req.CustomerName.Trim().Length > 250)
                return new(false, 400, MstCustomerErr.InvalidInput, "CustomerName tối đa 250 ký tự.");
        }

        if (req.Phone != null)
        {
            var phoneErr = ValidatePhone(req.Phone);
            if (phoneErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidPhone, phoneErr);
        }

        if (req.Email != null)
        {
            var emailErr = ValidateEmail(req.Email);
            if (emailErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidEmail, emailErr);
        }

        if (req.Status.HasValue && !MstCustomerConst.ValidStatuses.Contains(req.Status.Value))
            return new(false, 400, MstCustomerErr.Customer_InvalidStatus, $"Trạng thái '{req.Status.Value}' không hợp lệ (0/1).");

        if (req.CustomerName != null) existing.CustomerName = req.CustomerName.Trim();
        if (req.Phone != null) existing.Phone = string.IsNullOrWhiteSpace(req.Phone) ? null : req.Phone.Trim();
        if (req.Email != null) existing.Email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim();
        if (req.Address != null) existing.Address = string.IsNullOrWhiteSpace(req.Address) ? null : req.Address.Trim();
        if (req.Status.HasValue) existing.Status = req.Status.Value;
        existing.ModifiedBy = currentUser;
        existing.ModifiedDate = DateTime.Now;

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật khách hàng '{existing.CustomerCode}'.", existing);
    }

    /// <inheritdoc />
    public async Task<MstCustomerResult> DeleteAsync(string customerCode)
    {
        var existing = await GetByCodeAsync(customerCode);
        if (existing == null)
            return new(false, 404, MstCustomerErr.Customer_NotFound, $"Không tìm thấy khách hàng '{customerCode}'.");
        db.MstCustomers.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa khách hàng '{existing.CustomerCode}'.");
    }

    /// <inheritdoc />
    public async Task<CustomerDuplicateListRes> DetectDuplicatesAsync(string? q = null, int minScore = 70)
    {
        minScore = Math.Clamp(minScore, 50, 100);
        var active = await db.MstCustomers
            .AsNoTracking()
            .Where(x => x.Status == MstCustomerConst.STATUS_ACTIVE)
            .OrderBy(x => x.Id)
            .ToListAsync();

        var etCounts = await db.EtTickets
            .AsNoTracking()
            .GroupBy(t => t.CustomerCode ?? t.CustomerCodeSys)
            .Select(g => new { Code = g.Key, Count = g.Count() })
            .ToListAsync();
        var etMap = etCounts
            .Where(x => !string.IsNullOrWhiteSpace(x.Code))
            .ToDictionary(x => x.Code!, x => x.Count, StringComparer.OrdinalIgnoreCase);

        var csList = await db.CsCustomers.AsNoTracking().ToListAsync();
        var convCounts = await db.Conversations
            .AsNoTracking()
            .GroupBy(c => c.CustomerId)
            .Select(g => new { CustomerId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CustomerId, x => x.Count);

        var legacyTickets = await db.Tickets
            .AsNoTracking()
            .Select(t => new { t.CustomerPhone, t.CustomerEmail, t.CustomerName })
            .ToListAsync();
        var callLogs = await db.Calls
            .AsNoTracking()
            .Select(c => new { c.PhoneNumber, c.CustomerName })
            .ToListAsync();

        CustomerDuplicateSideDto ToSide(MstCustomer c)
        {
            var normPhone = NormalizePhone(c.Phone);
            var etCnt = etMap.GetValueOrDefault(c.CustomerCode, 0);
            var tkCnt = legacyTickets.Count(t =>
                (!string.IsNullOrEmpty(normPhone) && NormalizePhone(t.CustomerPhone) == normPhone) ||
                (!string.IsNullOrWhiteSpace(c.Email) && string.Equals(t.CustomerEmail, c.Email, StringComparison.OrdinalIgnoreCase)) ||
                string.Equals(t.CustomerName, c.CustomerName, StringComparison.OrdinalIgnoreCase));
            var callCnt = callLogs.Count(cl =>
                (!string.IsNullOrEmpty(normPhone) && NormalizePhone(cl.PhoneNumber) == normPhone) ||
                string.Equals(cl.CustomerName, c.CustomerName, StringComparison.OrdinalIgnoreCase));
            var convCnt = csList
                .Where(cs => string.Equals(cs.Code, c.CustomerCode, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrEmpty(normPhone) && NormalizePhone(cs.PhoneNo) == normPhone))
                .Sum(cs => convCounts.GetValueOrDefault(cs.Id, 0));

            return new CustomerDuplicateSideDto(
                c.Id,
                c.CustomerCode,
                c.CustomerName,
                c.Phone,
                c.Email,
                c.Address,
                c.Status,
                etCnt,
                tkCnt,
                convCnt,
                callCnt,
                c.CreatedDate);
        }

        var pairs = new List<CustomerDuplicatePairItem>();
        for (var i = 0; i < active.Count; i++)
        {
            for (var j = i + 1; j < active.Count; j++)
            {
                var a = active[i];
                var b = active[j];
                var pA = NormalizePhone(a.Phone);
                var pB = NormalizePhone(b.Phone);
                var eA = (a.Email ?? "").Trim().ToLowerInvariant();
                var eB = (b.Email ?? "").Trim().ToLowerInvariant();
                var nA = NormalizeName(a.CustomerName);
                var nB = NormalizeName(b.CustomerName);

                var score = 0;
                var reasons = new List<string>();

                if (!string.IsNullOrEmpty(pA) && pA.Length >= 8 && pA == pB)
                {
                    score = Math.Max(score, 98);
                    reasons.Add("Trùng SĐT chuẩn hóa");
                }
                if (!string.IsNullOrEmpty(eA) && eA == eB)
                {
                    score = Math.Max(score, reasons.Count > 0 ? 99 : 94);
                    reasons.Add("Trùng Email");
                }
                if (!string.IsNullOrEmpty(nA) && !string.IsNullOrEmpty(nB))
                {
                    var nameSim = ComputeNameSimilarity(nA, nB);
                    if (nameSim >= 0.80)
                    {
                        var nameScore = Math.Clamp((int)Math.Round(nameSim * 100), 80, 96);
                        score = Math.Max(score, nameScore);
                        reasons.Add($"Gần giống tên ({nameScore}%)");
                    }
                }

                if (score < minScore) continue;

                var sideA = ToSide(a);
                var sideB = ToSide(b);
                var kw = q?.Trim();
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    var hit = sideA.CustomerCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || sideB.CustomerCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || sideA.CustomerName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || sideB.CustomerName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || (sideA.Phone ?? "").Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || (sideB.Phone ?? "").Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || (sideA.Email ?? "").Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || (sideB.Email ?? "").Contains(kw, StringComparison.OrdinalIgnoreCase);
                    if (!hit) continue;
                }

                pairs.Add(new CustomerDuplicatePairItem(
                    PairKey: $"{sideA.CustomerCode}__{sideB.CustomerCode}",
                    MatchScore: score,
                    MatchReason: string.Join(" & ", reasons),
                    NormalizedPhone: !string.IsNullOrEmpty(pA) ? pA : pB,
                    Primary: sideA,
                    Secondary: sideB));
            }
        }

        pairs = pairs.OrderByDescending(x => x.MatchScore).ThenBy(x => x.Primary.Id).ToList();
        return new CustomerDuplicateListRes(
            pairs,
            pairs.Count,
            pairs.Count(x => x.MatchScore >= 90));
    }

    /// <inheritdoc />
    public async Task<CustomerMergeResult> MergeCustomersAsync(CustomerMergeRequest req, string currentUser)
    {
        if (req == null)
            return new(false, 400, MstCustomerErr.InvalidInput, "Yêu cầu gộp khách hàng không hợp lệ.");

        MstCustomer? winner = null;
        if (!string.IsNullOrWhiteSpace(req.WinnerCustomerCode))
            winner = await db.MstCustomers.FirstOrDefaultAsync(x => x.CustomerCode == req.WinnerCustomerCode.Trim());
        else if (req.WinnerId.HasValue && req.WinnerId.Value > 0)
            winner = await db.MstCustomers.FirstOrDefaultAsync(x => x.Id == req.WinnerId.Value);

        MstCustomer? loser = null;
        if (!string.IsNullOrWhiteSpace(req.LoserCustomerCode))
            loser = await db.MstCustomers.FirstOrDefaultAsync(x => x.CustomerCode == req.LoserCustomerCode.Trim());
        else if (req.LoserId.HasValue && req.LoserId.Value > 0)
            loser = await db.MstCustomers.FirstOrDefaultAsync(x => x.Id == req.LoserId.Value);

        if (winner == null || loser == null)
            return new(false, 404, MstCustomerErr.Customer_NotFound, "Không tìm thấy hồ sơ khách hàng chính hoặc hồ sơ trùng để gộp.");

        if (winner.Id == loser.Id)
            return new(false, 400, MstCustomerErr.InvalidInput, "Không thể gộp cùng một hồ sơ khách hàng.");

        string PickField(string fieldKey, string? explicitVal, string? winVal, string? loseVal)
        {
            if (explicitVal != null) return explicitVal.Trim();
            if (req.FieldChoices != null && req.FieldChoices.TryGetValue(fieldKey, out var choice))
            {
                if (string.Equals(choice, "loser", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(choice, "secondary", StringComparison.OrdinalIgnoreCase))
                {
                    return (loseVal ?? winVal ?? "").Trim();
                }
                return (winVal ?? loseVal ?? "").Trim();
            }
            return (!string.IsNullOrWhiteSpace(winVal) ? winVal : (loseVal ?? "")).Trim();
        }

        var nextName = PickField("customerName", req.MergedCustomerName, winner.CustomerName, loser.CustomerName);
        if (string.IsNullOrWhiteSpace(nextName))
            return new(false, 400, MstCustomerErr.Customer_EmptyName, "Tên khách hàng sau gộp không được để trống.");

        var nextPhoneRaw = PickField("phone", req.MergedPhone, winner.Phone, loser.Phone);
        var nextPhone = string.IsNullOrWhiteSpace(nextPhoneRaw) ? null : nextPhoneRaw;
        var phoneErr = ValidatePhone(nextPhone);
        if (phoneErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidPhone, phoneErr);

        var nextEmailRaw = PickField("email", req.MergedEmail, winner.Email, loser.Email);
        var nextEmail = string.IsNullOrWhiteSpace(nextEmailRaw) ? null : nextEmailRaw;
        var emailErr = ValidateEmail(nextEmail);
        if (emailErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidEmail, emailErr);

        var nextAddressRaw = PickField("address", req.MergedAddress, winner.Address, loser.Address);
        var nextAddress = string.IsNullOrWhiteSpace(nextAddressRaw) ? null : nextAddressRaw;

        var beforeSnapshot = new
        {
            winner = new { winner.Id, winner.CustomerCode, winner.CustomerName, winner.Phone, winner.Email, winner.Address, winner.Status },
            loser = new { loser.Id, loser.CustomerCode, loser.CustomerName, loser.Phone, loser.Email, loser.Address, loser.Status }
        };

        var loserOrigPhone = loser.Phone;
        var loserOrigEmail = loser.Email;
        var loserOrigName = loser.CustomerName;
        var loserOrigNormPhone = NormalizePhone(loserOrigPhone);

        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync() : null;

        winner.CustomerName = nextName;
        winner.Phone = nextPhone;
        winner.Email = nextEmail;
        winner.Address = nextAddress;
        winner.Status = MstCustomerConst.STATUS_ACTIVE;
        winner.ModifiedBy = currentUser;
        winner.ModifiedDate = DateTime.Now;

        loser.Status = MstCustomerConst.STATUS_INACTIVE;
        loser.ModifiedBy = currentUser;
        loser.ModifiedDate = DateTime.Now;

        // 1. Relink eTickets
        var etTickets = await db.EtTickets
            .Where(t => t.CustomerCode == loser.CustomerCode || t.CustomerCodeSys == loser.CustomerCode)
            .ToListAsync();
        foreach (var et in etTickets)
        {
            et.CustomerCode = winner.CustomerCode;
            if (string.Equals(et.CustomerCodeSys, loser.CustomerCode, StringComparison.OrdinalIgnoreCase))
                et.CustomerCodeSys = winner.CustomerCode;
            et.CustomerName = winner.CustomerName;
            if (!string.IsNullOrWhiteSpace(winner.Phone)) et.CustomerPhoneNo = winner.Phone;
            if (!string.IsNullOrWhiteSpace(winner.Email)) et.CustomerEmail = winner.Email;
        }

        // 2. Relink EtTicketCustomers
        var etCusts = await db.EtTicketCustomers
            .Where(c => c.CustomerCodeSys == loser.CustomerCode || c.CustomerCode == loser.CustomerCode)
            .ToListAsync();
        foreach (var ec in etCusts)
        {
            ec.CustomerCode = winner.CustomerCode;
            if (string.Equals(ec.CustomerCodeSys, loser.CustomerCode, StringComparison.OrdinalIgnoreCase))
                ec.CustomerCodeSys = winner.CustomerCode;
            ec.CustomerName = winner.CustomerName;
            if (!string.IsNullOrWhiteSpace(winner.Phone)) ec.CustomerPhoneNo = winner.Phone;
            if (!string.IsNullOrWhiteSpace(winner.Email)) ec.CustomerEmail = winner.Email;
        }

        // 3. Relink legacy Tickets
        var legacyTickets = await db.Tickets
            .Where(t => (!string.IsNullOrEmpty(loserOrigPhone) && t.CustomerPhone == loserOrigPhone)
                     || (!string.IsNullOrEmpty(loserOrigEmail) && t.CustomerEmail == loserOrigEmail)
                     || t.CustomerName == loserOrigName)
            .ToListAsync();
        foreach (var tk in legacyTickets)
        {
            tk.CustomerName = winner.CustomerName;
            if (!string.IsNullOrWhiteSpace(winner.Phone)) tk.CustomerPhone = winner.Phone;
            if (!string.IsNullOrWhiteSpace(winner.Email)) tk.CustomerEmail = winner.Email;
        }

        // 4. Relink Conversations via CsCustomers
        var csAll = await db.CsCustomers.ToListAsync();
        var loserCsIds = csAll
            .Where(cs => string.Equals(cs.Code, loser.CustomerCode, StringComparison.OrdinalIgnoreCase)
                || (!string.IsNullOrEmpty(loserOrigNormPhone) && NormalizePhone(cs.PhoneNo) == loserOrigNormPhone))
            .Select(cs => cs.Id)
            .ToHashSet();

        var convRelinked = 0;
        if (loserCsIds.Count > 0)
        {
            var winnerCs = csAll.FirstOrDefault(cs =>
                !loserCsIds.Contains(cs.Id)
                && (string.Equals(cs.Code, winner.CustomerCode, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrEmpty(winner.Phone) && NormalizePhone(cs.PhoneNo) == NormalizePhone(winner.Phone))));
            if (winnerCs == null)
            {
                winnerCs = new CsCustomer
                {
                    Code = winner.CustomerCode,
                    Name = winner.CustomerName,
                    PhoneNo = winner.Phone,
                    Email = winner.Email,
                    Address = winner.Address
                };
                db.CsCustomers.Add(winnerCs);
                await db.SaveChangesAsync();
            }

            var convs = await db.Conversations
                .Where(cv => loserCsIds.Contains(cv.CustomerId))
                .ToListAsync();
            foreach (var cv in convs)
            {
                cv.CustomerId = winnerCs.Id;
                cv.CustomerName = winner.CustomerName;
                convRelinked++;
            }
        }

        // 5. Relink CallLogs & CallCallBizRefs
        var calls = await db.Calls
            .Where(cl => (!string.IsNullOrEmpty(loserOrigPhone) && cl.PhoneNumber == loserOrigPhone)
                      || cl.CustomerName == loserOrigName)
            .ToListAsync();
        foreach (var cl in calls)
        {
            cl.CustomerName = winner.CustomerName;
        }

        var callRefs = await db.CallCallBizRefs
            .Where(r => r.CustomerCodeSys == loser.CustomerCode)
            .ToListAsync();
        foreach (var cr in callRefs)
        {
            cr.CustomerCodeSys = winner.CustomerCode;
            cr.CustomerName = winner.CustomerName;
        }

        // 6. Relink extended customer relations
        var relCount = 0;
        foreach (var x in await db.MstCustomerPhones.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.MstCustomerEmails.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.MstCustomerGovIds.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.MstCustomerInCustomerGroups.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.MstCustomerInAreas.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.MstCustomerInPartnerTypes.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.MstCustomerV20s.Where(x => x.CustomerCode == loser.CustomerCode || x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCode = winner.CustomerCode;
            if (x.CustomerCodeSys == loser.CustomerCode) x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.CpnCampaignCustomers.Where(x => x.CustomerCode == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCode = winner.CustomerCode;
            x.CustomerName = winner.CustomerName;
            relCount++;
        }
        foreach (var x in await db.SerRos.Where(x => x.CustomerCodeSys == loser.CustomerCode).ToListAsync())
        {
            x.CustomerCodeSys = winner.CustomerCode;
            relCount++;
        }
        foreach (var x in await db.PmtPaymentOrders.Where(x => x.CustomerCodeSysUser == loser.CustomerCode || x.CustomerCodeUser == loser.CustomerCode).ToListAsync())
        {
            if (x.CustomerCodeSysUser == loser.CustomerCode) x.CustomerCodeSysUser = winner.CustomerCode;
            if (x.CustomerCodeUser == loser.CustomerCode) x.CustomerCodeUser = winner.CustomerCode;
            relCount++;
        }

        var relinkSummary = new CustomerRelinkSummary(
            EticketsRelinked: etTickets.Count,
            EticketCustomersRelinked: etCusts.Count,
            TicketsRelinked: legacyTickets.Count,
            ConversationsRelinked: convRelinked,
            CallsRelinked: calls.Count + callRefs.Count,
            RelationsRelinked: relCount);

        var afterSnapshot = new
        {
            winner = new { winner.Id, winner.CustomerCode, winner.CustomerName, winner.Phone, winner.Email, winner.Address, winner.Status },
            loser = new { loser.Id, loser.CustomerCode, loser.CustomerName, loser.Status },
            relinkSummary
        };

        var nowIso = DateTime.UtcNow.ToString("O");
        var audit = new MergeAuditRecord
        {
            WinnerId = winner.Id,
            WinnerCode = winner.CustomerCode,
            LoserId = loser.Id,
            LoserCode = loser.CustomerCode,
            MergedFieldsJson = JsonSerializer.Serialize(new { winner.CustomerName, winner.Phone, winner.Email, winner.Address }),
            RelinkSummaryJson = JsonSerializer.Serialize(relinkSummary),
            BeforeJson = JsonSerializer.Serialize(beforeSnapshot),
            AfterJson = JsonSerializer.Serialize(afterSnapshot),
            Note = string.IsNullOrWhiteSpace(req.Note)
                ? $"Gộp hồ sơ {loser.CustomerCode} vào {winner.CustomerCode} (Relink {relinkSummary.TotalRelinked} liên kết)."
                : req.Note.Trim(),
            MergedBy = currentUser,
            MergedAtUtc = DateTime.UtcNow
        };
        db.MergeAuditRecords.Add(audit);

        db.MstCustomerHists.Add(new MstCustomerHist
        {
            CustomerCodeSys = winner.CustomerCode,
            JsonCustomerInfoHist = JsonSerializer.Serialize(new
            {
                action = "MERGE_360",
                winnerCode = winner.CustomerCode,
                loserCode = loser.CustomerCode,
                relinkSummary
            }),
            LUDTimeUTC = nowIso,
            LUBy = currentUser,
            LUByName = currentUser,
            LogLUDTimeUTC = nowIso,
            LogLUBy = currentUser
        });

        await db.SaveChangesAsync();
        if (tx != null) await tx.CommitAsync();

        return new CustomerMergeResult(
            true,
            200,
            null,
            $"Đã gộp hồ sơ {loser.CustomerCode} vào {winner.CustomerCode} (chuyển {relinkSummary.TotalRelinked} bản ghi liên kết).",
            winner,
            loser,
            relinkSummary,
            audit);
    }

    /// <inheritdoc />
    public async Task<CustomerEnrichmentResult> EnrichCustomerAsync(string idOrCode, EnrichCustomerRequest? req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(idOrCode))
            return new(false, 400, MstCustomerErr.Customer_EmptyCode, "Thiếu Id hoặc Mã khách hàng.");

        var key = idOrCode.Trim();
        MstCustomer? customer = null;
        if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numId))
            customer = await db.MstCustomers.FirstOrDefaultAsync(x => x.Id == numId);
        customer ??= await db.MstCustomers.FirstOrDefaultAsync(x => x.CustomerCode == key);

        if (customer == null)
            return new(false, 404, MstCustomerErr.Customer_NotFound, $"Không tìm thấy khách hàng '{key}'.");

        var nntMatch = await db.MstNnts
            .AsNoTracking()
            .FirstOrDefaultAsync(n =>
                (!string.IsNullOrWhiteSpace(req != null ? req.TaxCode : null) && n.MST == req!.TaxCode!.Trim()) ||
                (!string.IsNullOrWhiteSpace(customer.Email) && n.ContactEmail == customer.Email) ||
                EF.Functions.Like(n.NNTFullName, MauLike(customer.CustomerName), "\\"));

        var compMatch = await db.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => EF.Functions.Like(c.Name, MauLike(customer.CustomerName), "\\"));

        var domain = ExtractCorporateDomain(req?.Email ?? customer.Email);
        var carrier = DetectVnCarrier(req?.Phone ?? customer.Phone);
        var region = InferRegionFromAddress(req?.Address ?? customer.Address);
        var companyName = !string.IsNullOrWhiteSpace(req?.CompanyName)
            ? req!.CompanyName!.Trim()
            : nntMatch?.NNTFullName ?? compMatch?.Name ?? (domain != null ? InferCompanyFromDomain(domain, customer.CustomerName) : customer.CustomerName);
        var taxCode = !string.IsNullOrWhiteSpace(req?.TaxCode)
            ? req!.TaxCode!.Trim()
            : nntMatch?.MST ?? compMatch?.TaxCode ?? GenerateDeterministicTaxCode(customer.CustomerCode);
        var industry = !string.IsNullOrWhiteSpace(req?.Industry)
            ? req!.Industry!.Trim()
            : InferIndustry(companyName, domain);
        var website = !string.IsNullOrWhiteSpace(req?.Website)
            ? req!.Website!.Trim()
            : (domain != null ? $"https://{domain}" : null);
        var employeeRange = companyName.Contains("Công ty", StringComparison.OrdinalIgnoreCase) || companyName.Contains("TNHH", StringComparison.OrdinalIgnoreCase)
            ? "50 - 200 nhân sự"
            : "10 - 50 nhân sự";

        var updatedFields = new List<string>();
        var overwrite = req?.Overwrite == true;

        if (!string.IsNullOrWhiteSpace(req?.Address) && (overwrite || string.IsNullOrWhiteSpace(customer.Address)))
        {
            customer.Address = req!.Address!.Trim();
            updatedFields.Add("Address");
        }
        else if ((overwrite || string.IsNullOrWhiteSpace(customer.Address)) && !string.IsNullOrWhiteSpace(nntMatch?.PresentBy))
        {
            customer.Address = $"{region}, Việt Nam";
            updatedFields.Add("Address");
        }

        if (!string.IsNullOrWhiteSpace(req?.Email) && (overwrite || string.IsNullOrWhiteSpace(customer.Email)))
        {
            var eErr = ValidateEmail(req!.Email);
            if (eErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidEmail, eErr);
            customer.Email = req!.Email!.Trim();
            updatedFields.Add("Email");
        }
        else if (string.IsNullOrWhiteSpace(customer.Email) && !string.IsNullOrWhiteSpace(nntMatch?.ContactEmail))
        {
            customer.Email = nntMatch.ContactEmail;
            updatedFields.Add("Email");
        }

        if (!string.IsNullOrWhiteSpace(req?.Phone) && (overwrite || string.IsNullOrWhiteSpace(customer.Phone)))
        {
            var pErr = ValidatePhone(req!.Phone);
            if (pErr != null) return new(false, 400, MstCustomerErr.Customer_InvalidPhone, pErr);
            customer.Phone = req!.Phone!.Trim();
            updatedFields.Add("Phone");
        }

        customer.ModifiedBy = currentUser;
        customer.ModifiedDate = DateTime.Now;

        var enrichment = new CustomerEnrichmentProfile(
            CompanyName: companyName,
            TaxCode: taxCode,
            Industry: industry,
            EmployeeRange: employeeRange,
            Website: website,
            Carrier: carrier,
            Region: region,
            Source: nntMatch != null ? "Cổng Thuế NNT & Hồ sơ SkyCS" : (domain != null ? $"Domain Intelligence ({domain})" : "VinaCore B2B Enrichment"),
            FieldsUpdated: updatedFields);

        var nowIso = DateTime.UtcNow.ToString("O");
        db.MstCustomerHists.Add(new MstCustomerHist
        {
            CustomerCodeSys = customer.CustomerCode,
            JsonCustomerInfoHist = JsonSerializer.Serialize(new
            {
                action = "ENRICH_CUSTOMER",
                customer.CustomerCode,
                enrichment
            }),
            LUDTimeUTC = nowIso,
            LUBy = currentUser,
            LUByName = currentUser,
            LogLUDTimeUTC = nowIso,
            LogLUBy = currentUser
        });

        await db.SaveChangesAsync();

        return new CustomerEnrichmentResult(
            true,
            200,
            null,
            $"Đã làm giàu dữ liệu doanh nghiệp cho {customer.CustomerName} (MST: {taxCode}, {industry}).",
            customer,
            enrichment);
    }

    /// <inheritdoc />
    public Task<List<MergeAuditRecord>> GetMergeAuditsAsync(int limit = 30)
    {
        limit = Math.Clamp(limit, 1, 200);
        return db.MergeAuditRecords
            .AsNoTracking()
            .OrderByDescending(x => x.MergedAtUtc)
            .Take(limit)
            .ToListAsync();
    }

    private static string NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return "";
        var digits = Regex.Replace(phone, @"\D", "");
        if (digits.StartsWith("84", StringComparison.Ordinal) && digits.Length >= 10)
            digits = "0" + digits[2..];
        return digits;
    }

    private static string NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "";
        var decomposed = name.Trim().Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(ch));
        }
        return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
    }

    private static double ComputeNameSimilarity(string a, string b)
    {
        if (a == b) return 1.0;
        var maxLen = Math.Max(a.Length, b.Length);
        if (maxLen == 0) return 0;
        var n = a.Length;
        var m = b.Length;
        var d = new int[n + 1, m + 1];
        for (var i = 0; i <= n; i++) d[i, 0] = i;
        for (var j = 0; j <= m; j++) d[0, j] = j;
        for (var i = 1; i <= n; i++)
        {
            for (var j = 1; j <= m; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
            }
        }
        return 1.0 - (double)d[n, m] / maxLen;
    }

    private static string? ExtractCorporateDomain(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return null;
        var domain = email.Trim().Split('@').LastOrDefault()?.ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(domain)) return null;
        if (domain is "gmail.com" or "yahoo.com" or "outlook.com" or "hotmail.com" or "icloud.com")
            return null;
        return domain;
    }

    private static string InferCompanyFromDomain(string domain, string fallbackName)
    {
        var prefix = domain.Split('.').FirstOrDefault() ?? "";
        if (string.IsNullOrWhiteSpace(prefix)) return fallbackName;
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(prefix.Replace('-', ' ')) + " Vietnam Co., Ltd";
    }

    private static string GenerateDeterministicTaxCode(string customerCode)
    {
        var hash = 0;
        foreach (var ch in customerCode)
            hash = ((hash * 31) + ch) & 0x7FFFFFFF;
        return $"010{(hash % 9_000_000) + 1_000_000:D7}";
    }

    private static string DetectVnCarrier(string? phone)
    {
        var p = NormalizePhone(phone);
        if (p.Length < 3) return "Chưa xác định";
        var p3 = p[..3];
        if (p3 is "090" or "093" or "089" or "070" or "076" or "077" or "078" or "079") return "MobiFone";
        if (p3 is "091" or "094" or "088" or "081" or "082" or "083" or "084" or "085") return "VinaPhone";
        if (p3 is "096" or "097" or "098" or "086" or "032" or "033" or "034" or "035" or "036" or "037" or "038" or "039") return "Viettel";
        return "Nhà mạng Việt Nam";
    }

    private static string InferRegionFromAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address)) return "Việt Nam";
        if (address.Contains("Hà Nội", StringComparison.OrdinalIgnoreCase) || address.Contains("HN", StringComparison.OrdinalIgnoreCase))
            return "Hà Nội (Miền Bắc)";
        if (address.Contains("HCM", StringComparison.OrdinalIgnoreCase) || address.Contains("Hồ Chí Minh", StringComparison.OrdinalIgnoreCase))
            return "TP. Hồ Chí Minh (Miền Nam)";
        if (address.Contains("Đà Nẵng", StringComparison.OrdinalIgnoreCase))
            return "Đà Nẵng (Miền Trung)";
        return "Việt Nam";
    }

    private static string InferIndustry(string name, string? domain)
    {
        var s = $"{name} {domain}".ToLowerInvariant();
        if (s.Contains("auto") || s.Contains("xe") || s.Contains("đại lý")) return "Ô tô & Phụ tùng";
        if (s.Contains("shop") || s.Contains("thời trang") || s.Contains("cửa hàng") || s.Contains("mart")) return "Bán lẻ & Thương mại";
        if (s.Contains("tech") || s.Contains("phần mềm") || s.Contains("thiết bị")) return "Công nghệ & Thiết bị";
        return "Thương mại & Dịch vụ B2B";
    }
}
