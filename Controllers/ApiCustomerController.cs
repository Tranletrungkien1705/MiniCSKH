using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Khách hàng 360° — port 1:1 <c>CustomerController.cs</c> — <c>Mst_Customer</c>.
/// </summary>
[ApiController]
[Route("api/v1/customers")]
[Produces("application/json")]
public class ApiCustomerController(IMstCustomerService svc) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    /// <summary>Tìm kiếm danh sách khách hàng có phân trang.</summary>
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? customerCode,
        [FromQuery] string? phone,
        [FromQuery] int? status,
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(customerCode, phone, status, q, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize
        });
    }

    /// <summary>Lấy chi tiết khách hàng theo mã nghiệp vụ.</summary>
    [HttpGet("{customerCode}")]
    public async Task<IActionResult> GetByCode(string customerCode)
    {
        var item = await svc.GetByCodeAsync(customerCode);
        if (item == null)
            return NotFound(new { ok = false, errorCode = MstCustomerErr.Customer_NotFound, error = $"Không tìm thấy khách hàng '{customerCode}'." });
        return Ok(ToDto(item));
    }

    /// <summary>Lấy hồ sơ Khách hàng 360° gồm lịch sử eTicket, phiếu hỗ trợ, cuộc gọi và hội thoại.</summary>
    [HttpGet("{customerCode}/360")]
    public async Task<IActionResult> Get360(string customerCode)
    {
        var view = await svc.Get360Async(customerCode);
        if (view == null)
            return NotFound(new { ok = false, errorCode = MstCustomerErr.Customer_NotFound, error = $"Không tìm thấy khách hàng '{customerCode}'." });

        return Ok(new
        {
            customer = ToDto(view.Customer),
            etTickets = view.EtTickets.Select(t => new
            {
                t.TicketID, t.TicketName, t.TicketStatus, t.TicketPriority, t.TicketType,
                t.AgentCode, t.AgentName, t.DepartmentCode, t.ReceptionChannel,
                t.CreateDTimeUTC, t.TicketDeadline, t.TicketEvaluate, t.FlagOutOfDate
            }),
            tickets = view.Tickets.Select(t => new
            {
                t.Id, t.Code, t.Subject, status = t.Status.ToString(), priority = t.Priority.ToString(),
                category = t.Category?.Name, agent = t.AssignedAgent?.Name, t.CreatedAt
            }),
            calls = view.Calls.Select(c => new
            {
                c.Id, direction = c.Direction.ToString(), outcome = c.Outcome.ToString(),
                c.PhoneNumber, c.DurationSeconds, c.Note, c.StartedAt,
                agent = c.Agent?.Name
            }),
            conversations = view.Conversations.Select(cv => new
            {
                cv.Id, cv.Title, cv.StatusId, cv.PriorityId, cv.ChannelId, cv.LastMessageSumary,
                cv.Deadline, cv.ResolveDTime, cv.UnreadCount, cv.Tags
            }),
            phones = view.Phones ?? [],
            emails = view.Emails ?? [],
            govIds = view.GovIds ?? [],
            contacts = view.Contacts ?? [],
            cars = view.Cars ?? [],
            orders = view.ServiceOrders ?? [],
            productIds = view.ProductIds ?? [],
            invoices = view.Invoices ?? [],
            paymentOrders = view.PaymentOrders ?? [],
            surveys = view.Surveys ?? [],
            csatResponses = view.CsatResponses ?? [],
            relations = new
            {
                groups = view.Groups ?? [],
                areas = view.Areas ?? [],
                partnerTypes = view.PartnerTypes ?? [],
                orgLinks = view.OrgLinks ?? [],
                history = view.History ?? []
            },
            sales = view.Sales ?? []
        });
    }

    /// <summary>Tạo mới hồ sơ khách hàng.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MstCustomerCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstCustomerErr.InvalidInput, error = "Body JSON rỗng." });

        var entity = new MstCustomer
        {
            CustomerCode = r.CustomerCode ?? "",
            CustomerName = r.CustomerName ?? "",
            Phone = r.Phone,
            Email = r.Email,
            Address = r.Address,
            Status = r.Status ?? MstCustomerConst.STATUS_ACTIVE
        };

        var res = await svc.CreateAsync(entity, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    /// <summary>Cập nhật từng phần thông tin khách hàng theo mã.</summary>
    [HttpPut("{customerCode}")]
    public async Task<IActionResult> Update(string customerCode, [FromBody] MstCustomerUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = MstCustomerErr.InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.UpdateAsync(customerCode, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    /// <summary>Quét cặp khách hàng trùng lặp theo SĐT chuẩn hóa, Email và tên không dấu.</summary>
    [HttpGet("duplicates")]
    public async Task<IActionResult> Duplicates([FromQuery] string? q, [FromQuery] int minScore = 70)
    {
        var res = await svc.DetectDuplicatesAsync(q, minScore);
        return Ok(new
        {
            items = res.Items,
            total = res.Total,
            highConfidenceCount = res.HighConfidenceCount
        });
    }

    /// <summary>Danh sách nhật ký gộp hồ sơ khách hàng 360°.</summary>
    [HttpGet("merge-audits")]
    public async Task<IActionResult> MergeAudits([FromQuery] int limit = 30)
    {
        var items = await svc.GetMergeAuditsAsync(limit);
        return Ok(new { items, total = items.Count });
    }

    /// <summary>Gộp 2 hồ sơ khách hàng trùng lặp, chọn trường giữ lại và relink toàn bộ FK.</summary>
    [HttpPost("merge")]
    public async Task<IActionResult> Merge([FromBody] CustomerMergeRequest? req)
    {
        if (req == null)
            return BadRequest(new { ok = false, errorCode = MstCustomerErr.InvalidInput, error = "Body JSON rỗng." });

        var res = await svc.MergeCustomersAsync(req, CurrentUser());
        return res.Ok
            ? Ok(new
            {
                ok = true,
                message = res.Message,
                winner = res.Winner != null ? ToDto(res.Winner) : null,
                loser = res.Loser != null ? ToDto(res.Loser) : null,
                relinkSummary = res.RelinkSummary,
                audit = res.Audit
            })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    /// <summary>Làm giàu thông tin doanh nghiệp/nhà mạng/địa bàn cho khách hàng theo Id hoặc CustomerCode.</summary>
    [HttpPost("{id}/enrich")]
    public async Task<IActionResult> Enrich(string id, [FromBody] EnrichCustomerRequest? req = null)
    {
        var res = await svc.EnrichCustomerAsync(id, req, CurrentUser());
        return res.Ok
            ? Ok(new
            {
                ok = true,
                message = res.Message,
                customer = res.Customer != null ? ToDto(res.Customer) : null,
                enrichment = res.Enrichment
            })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    /// <summary>Xóa hồ sơ khách hàng theo mã.</summary>
    [HttpDelete("{customerCode}")]
    public async Task<IActionResult> Delete(string customerCode)
    {
        var res = await svc.DeleteAsync(customerCode);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(MstCustomer c) => new
    {
        c.Id,
        c.CustomerCode,
        c.CustomerName,
        c.Phone,
        c.Email,
        c.Address,
        c.Status,
        statusText = c.StatusText,
        c.CreatedBy,
        c.CreatedDate,
        c.ModifiedBy,
        c.ModifiedDate
    };
}

/// <summary>Dữ liệu đầu vào khi tạo mới hồ sơ khách hàng.</summary>
public class MstCustomerCreateDto
{
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int? Status { get; set; }
}
