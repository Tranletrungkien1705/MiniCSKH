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
}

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
        var cars = roPlates.Count > 0
            ? await db.CarCars.AsNoTracking().Where(car => roPlates.Contains(car.PlateNoSys) || roPlates.Contains(car.PlateNo)).OrderByDescending(car => car.Id).Take(30).ToListAsync()
            : [];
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
}
