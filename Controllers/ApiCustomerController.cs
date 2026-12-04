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
        User?.Identity?.Name ?? User?.FindFirst("email")?.Value ?? User?.FindFirst("sub")?.Value ?? "agent@cskh.vn";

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

    [HttpGet("{customerCode}")]
    public async Task<IActionResult> GetByCode(string customerCode)
    {
        var item = await svc.GetByCodeAsync(customerCode);
        if (item == null)
            return NotFound(new { ok = false, errorCode = MstCustomerErr.Customer_NotFound, error = $"Không tìm thấy khách hàng '{customerCode}'." });
        return Ok(ToDto(item));
    }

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
                t.AgentCode, t.AgentName, t.CreateDTimeUTC, t.TicketDeadline
            }),
            tickets = view.Tickets.Select(t => new
            {
                t.Id, t.Code, t.Subject, status = t.Status.ToString(), priority = t.Priority.ToString(),
                category = t.Category?.Name, agent = t.AssignedAgent?.Name, t.CreatedAt
            }),
            calls = view.Calls.Select(c => new
            {
                c.Id, direction = c.Direction.ToString(), outcome = c.Outcome.ToString(),
                c.PhoneNumber, c.DurationSeconds, c.Note, c.StartedAt
            }),
            conversations = view.Conversations.Select(cv => new
            {
                cv.Id, cv.Title, cv.StatusId, cv.PriorityId, cv.ChannelId, cv.LastMessageSumary
            })
        });
    }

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

public class MstCustomerCreateDto
{
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int? Status { get; set; }
}
