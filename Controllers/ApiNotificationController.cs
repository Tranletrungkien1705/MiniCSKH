using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON Há»‡ thá»‘ng ThĂ´ng bĂ¡o â€” port 1:1 <c>NotificationController.cs</c> â€” <c>Notification</c>.
/// </summary>
[ApiController]
[Route("api/v1/notifications")]
[Produces("application/json")]
public class ApiNotificationController(INotificationService svc) : ControllerBase
{
    private string CurrentUser() =>
        Request.Headers["X-User-Code"].FirstOrDefault()
        ?? User?.FindFirst("email")?.Value
        ?? User?.FindFirst("sub")?.Value
        ?? User?.Identity?.Name
        ?? "system";

    private bool IsAdminUser() =>
        User?.Identity?.IsAuthenticated == true &&
        (User.IsInRole("admin") || User.HasClaim(c => c.Type == "role" && c.Value == "admin"));

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? title,
        [FromQuery] bool? isRead,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? receiverCode,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var res = await svc.SearchAsync(title, isRead, fromDate, toDate, receiverCode, page, pageSize);
        return Ok(new
        {
            items = res.Items.Select(ToDto),
            res.Total,
            res.Page,
            res.PageSize,
            res.UnreadCount
        });
    }

    [HttpGet("feed")]
    public async Task<IActionResult> Feed([FromQuery] int pageSize = 15)
    {
        var res = await svc.SearchAsync(null, null, null, null, null, 1, Math.Clamp(pageSize, 1, 50));
        return Ok(new
        {
            items = res.Items.Select(n => new
            {
                id = n.NotifyID,
                title = n.Title,
                desc = n.Content,
                href = "#/etickets",
                isRead = n.IsRead,
                sendDate = n.SendDate
            }),
            res.Total,
            res.UnreadCount
        });
    }

    [HttpGet("{notifyId}")]
    public async Task<IActionResult> GetById(string notifyId)
    {
        var item = await svc.GetByNotifyIdAsync(notifyId);
        if (item == null)
            return NotFound(new { ok = false, errorCode = NotificationErr.Notification_NotFound, error = $"KhĂ´ng tĂ¬m tháº¥y thĂ´ng bĂ¡o '{notifyId}'." });
        return Ok(ToDto(item));
    }

    [HttpGet("{notifyId}/zalo-template")]
    public async Task<IActionResult> GetZaloTemplate(string notifyId)
    {
        var tpl = await svc.BuildZaloTemplateAsync(notifyId);
        if (tpl == null)
            return NotFound(new { ok = false, errorCode = NotificationErr.Notification_NotFound, error = $"KhĂ´ng tĂ¬m tháº¥y thĂ´ng bĂ¡o '{notifyId}'." });
        return Ok(tpl);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NotificationCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = NotificationErr.InvalidInput, error = "Body JSON rá»—ng." });

        var user = CurrentUser();
        var entity = new Notification
        {
            NotifyID = r.NotifyID ?? "",
            Title = r.Title ?? "",
            Content = r.Content ?? "",
            SendDate = r.SendDate ?? DateTime.Now,
            SenderCode = string.IsNullOrWhiteSpace(r.SenderCode) ? user : r.SenderCode!,
            ReceiverCode = r.ReceiverCode ?? NotificationConst.RECEIVER_ALL,
            IsRead = r.IsRead ?? false,
            Status = r.Status ?? NotificationConst.STATUS_SENT,
            NNTCode = r.NNTCode
        };

        var res = await svc.CreateAsync(entity, user);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPut("{notifyId}")]
    public async Task<IActionResult> Update(string notifyId, [FromBody] NotificationUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { ok = false, errorCode = NotificationErr.InvalidInput, error = "Body JSON rá»—ng." });

        var res = await svc.UpdateAsync(notifyId, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPatch("{notifyId}/read")]
    public async Task<IActionResult> MarkRead(string notifyId, [FromQuery] bool isRead = true)
    {
        var res = await svc.MarkAsReadAsync(notifyId, CurrentUser(), IsAdminUser(), isRead);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{notifyId}")]
    public async Task<IActionResult> Delete(string notifyId)
    {
        var res = await svc.DeleteAsync(notifyId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static object ToDto(Notification n) => new
    {
        n.Id,
        n.NotifyID,
        n.Title,
        n.Content,
        n.SendDate,
        n.SenderCode,
        n.ReceiverCode,
        n.IsRead,
        n.Status,
        statusText = n.StatusText,
        n.NNTCode
    };
}

public class NotificationCreateDto
{
    public string? NotifyID { get; set; }
    public string? Title { get; set; }
    public string? Content { get; set; }
    public DateTime? SendDate { get; set; }
    public string? SenderCode { get; set; }
    public string? ReceiverCode { get; set; }
    public bool? IsRead { get; set; }
    public int? Status { get; set; }
    public string? NNTCode { get; set; }
}
