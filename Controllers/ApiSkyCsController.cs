using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON cho cum port 1:1 tu 2023.8A.SkyCS (SLA / Conversation / Work).
/// Nguon la ung dung MVC tra JsonView, moi hanh dong vua la trang vua la API — tach ra day
/// de trang .cshtml va SPA dung chung mot tang nghiep vu (Services/SkyCsService.cs).
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
public class ApiSkyCsController(ISkyCsService svc) : ControllerBase
{
    // ── SLA — nguon WorkSettingController.cs:556/577/602 ────────────────────────────
    [HttpGet("slas")]
    public async Task<IActionResult> Slas() => Ok((await svc.SlaListAsync()).Select(s => new
    {
        s.Id, s.Level, s.Description,
        firstResponseTime = s.FirstResponseTime, firstResponseTimeDesc = s.FirstResponseTimeDesc,
        everyResponseTime = s.EveryResponseTime, everyResponseTimeDesc = s.EveryResponseTimeDesc,
        resolutionTime = s.ResolutionTime, resolutionTimeDesc = s.ResolutionTimeDesc,
        s.BusinessHourId, s.ANDConditionDetails, s.ORConditionDetails,
        availableStatus = (int)s.AvailableStatus, s.IsActive
    }));

    [HttpGet("slas/{id:int}")]
    public async Task<IActionResult> Sla(int id)
    {
        var s = await svc.SlaGetAsync(id);
        return s == null ? NotFound(new { error = "Không tìm thấy SLA." }) : Ok(s);
    }

    [HttpPost("slas")]
    public async Task<IActionResult> SlaSave([FromBody] SlaReq r)
    {
        var m = new Sla
        {
            Id = r.Id, Level = r.Level ?? "", Description = r.Description ?? "",
            BusinessHourId = r.BusinessHourId, ANDConditionDetails = r.ANDConditionDetails,
            ORConditionDetails = r.ORConditionDetails, IsActive = r.IsActive,
            FirstResponseTimeDesc = r.FirstResponseTimeDesc ?? "00:00",
            EveryResponseTimeDesc = r.EveryResponseTimeDesc ?? "00:00",
            ResolutionTimeDesc = r.ResolutionTimeDesc ?? "00:00"
        };
        var (ok, msg, id) = await svc.SlaSaveAsync(m);
        return ok ? Ok(new { id, message = msg }) : BadRequest(new { error = msg });
    }

    // ── Hội thoại & Chat — port 1:1 ConversationController.cs + ChatController.cs ────
    [HttpGet("conversations")]
    public async Task<IActionResult> Conversations([FromQuery] int? statusId, [FromQuery] int? priorityId,
        [FromQuery] int? picId, [FromQuery] string? q, [FromQuery] int? channelId, [FromQuery] int? teamId, [FromQuery] string? tag)
        => Ok((await svc.ConvListAsync(statusId, priorityId, picId, q, channelId, teamId, tag)).Select(c => new
        {
            c.Id, c.Title, c.CustomerId, customerName = c.Customer?.Name ?? c.CustomerName, c.CustomerAvatar,
            c.LastMessageId, c.LastMessageSumary, c.UnreadCount,
            c.ChannelId, c.SourceId, c.TypeId, c.StatusId, c.PriorityId, c.ProductId, c.BizHourId,
            c.SLAId, c.Tags, tagList = c.TagList, c.Deadline, c.TeamId, team = c.Team?.Name,
            c.PicId, pic = c.Pic?.Name, c.WorkflowId, c.CreatorId,
            c.FirstResponseTime, c.MaxResponseTime, c.ResolveDTime, c.IsLastOfCustomer, c.IsSlaSatisfied
        }));

    [HttpGet("conversations/{id:int}")]
    public async Task<IActionResult> Conversation(int id)
    {
        var c = await svc.ConvDetailAsync(id);
        return c == null ? NotFound(new { error = "Không tìm thấy hội thoại." }) : Ok(c);
    }

    [HttpPost("conversations")]
    public async Task<IActionResult> ConvCreate([FromBody] ConvSaveReq r)
    {
        var m = MapConvNew(r);
        var (ok, msg, id) = await svc.ConvSaveAsync(m, r.CurrentUserId ?? 1);
        if (!ok) return BadRequest(new { error = msg });
        var saved = await svc.ConvDetailAsync(id);
        return Ok(new { id, message = msg, data = saved });
    }

    [HttpPut("conversations/{id:int}")]
    public async Task<IActionResult> ConvUpdate(int id, [FromBody] ConvSaveReq r)
    {
        var existing = await svc.ConvGetAsync(id);
        if (existing == null) return NotFound(new { error = "Không tìm thấy hội thoại." });

        var m = new Conversation
        {
            Id = id,
            Title = r.Title ?? existing.Title,
            CustomerId = r.CustomerId ?? existing.CustomerId,
            ChannelId = r.ChannelId ?? existing.ChannelId,
            SourceId = r.SourceId ?? existing.SourceId,
            TypeId = r.TypeId ?? existing.TypeId,
            StatusId = r.StatusId ?? existing.StatusId,
            PriorityId = r.PriorityId ?? existing.PriorityId,
            ProductId = r.ProductId ?? existing.ProductId,
            BizHourId = r.BizHourId ?? existing.BizHourId,
            SLAId = r.SLAId ?? existing.SLAId,
            Tags = r.Tags ?? existing.Tags,
            Deadline = r.Deadline ?? existing.Deadline,
            TeamId = r.TeamId ?? existing.TeamId,
            PicId = r.PicId ?? existing.PicId,
            WorkflowId = r.WorkflowId ?? existing.WorkflowId,
            Customer = new CsCustomer
            {
                Id = r.CustomerId ?? existing.CustomerId,
                Code = r.CustomerCode ?? existing.Customer?.Code,
                Name = r.CustomerName ?? existing.Customer?.Name ?? existing.CustomerName ?? "",
                PhoneNo = r.CustomerPhone ?? existing.Customer?.PhoneNo,
                Email = r.CustomerEmail ?? existing.Customer?.Email,
                Address = r.CustomerAddress ?? existing.Customer?.Address,
                CompanyId = r.CompanyId ?? existing.Customer?.CompanyId ?? 0
            }
        };
        var (ok, msg, savedId) = await svc.ConvSaveAsync(m, r.CurrentUserId ?? 1);
        if (!ok) return msg.Contains("Không tìm thấy") ? NotFound(new { error = msg }) : BadRequest(new { error = msg });
        var saved = await svc.ConvDetailAsync(savedId);
        return Ok(new { id = savedId, message = msg, data = saved });
    }

    [HttpDelete("conversations/{id:int}")]
    public async Task<IActionResult> ConvDelete(int id)
    {
        var (ok, status, msg) = await svc.ConvDeleteAsync(id);
        return ok ? Ok(new { ok = true, message = msg }) : StatusCode(status, new { error = msg });
    }

    [HttpGet("conversations/{id:int}/messages")]
    public async Task<IActionResult> ConvMessages(int id)
    {
        var c = await svc.ConvDetailAsync(id);
        return c == null ? NotFound(new { error = "Không tìm thấy hội thoại." }) : Ok(c.Messages);
    }

    [HttpPost("conversations/{id:int}/messages")]
    public async Task<IActionResult> ConvAddMessage(int id, [FromBody] ConvMsgReq r)
    {
        var m = new ConvMessage
        {
            ChannelId = r.ChannelId, MessageType = r.MessageType ?? (r.IsInternal ? "NOTE" : "TEXT"),
            SenderType = r.SenderType ?? "AGENT", SenderId = r.SenderId, SenderName = r.SenderName ?? "",
            Body = r.Body ?? "", AttachmentUrl = r.AttachmentUrl, AttachmentName = r.AttachmentName,
            IsInternal = r.IsInternal, ExternalMsgId = r.ExternalMsgId
        };
        var (ok, status, msg, data) = await svc.ConvAddMessageAsync(id, m, r.CurrentUserId > 0 ? r.CurrentUserId : 1);
        return ok ? Ok(new { ok = true, message = msg, data }) : StatusCode(status, new { error = msg });
    }

    [HttpPost("conversations/{id:int}/messages/{messageId:int}/pin")]
    public async Task<IActionResult> ConvPinMessage(int id, int messageId)
    {
        var (ok, status, msg, isPinned) = await svc.ConvTogglePinMessageAsync(id, messageId);
        return ok ? Ok(new { ok = true, message = msg, isPinned }) : StatusCode(status, new { error = msg });
    }

    [HttpPost("conversations/{id:int}/read")]
    public async Task<IActionResult> ConvMarkRead(int id)
    {
        var (ok, status, msg) = await svc.ConvMarkReadAsync(id);
        return ok ? Ok(new { ok = true, message = msg }) : StatusCode(status, new { error = msg });
    }

    [HttpPatch("conversations/{id:int}/quick")]
    public async Task<IActionResult> ConvQuickUpdate(int id, [FromBody] ConvQuickReq r)
    {
        var (ok, status, msg) = await svc.ConvQuickUpdateAsync(id, r.StatusId, r.PriorityId, r.TeamId, r.PicId, r.SLAId, r.Tags, r.CurrentUserId > 0 ? r.CurrentUserId : 1);
        return ok ? Ok(new { ok = true, message = msg }) : StatusCode(status, new { error = msg });
    }

    [HttpPost("conversations/{id:int}/followers")]
    public async Task<IActionResult> ConvAddFollower(int id, [FromBody] ConvFollowReq r)
    {
        var (ok, status, msg) = await svc.ConvAddFollowerAsync(id, r.UserId);
        return ok ? Ok(new { ok = true, message = msg }) : StatusCode(status, new { error = msg });
    }

    [HttpDelete("conversations/{id:int}/followers/{userId:int}")]
    public async Task<IActionResult> ConvRemoveFollower(int id, int userId)
    {
        var (ok, status, msg) = await svc.ConvRemoveFollowerAsync(id, userId);
        return ok ? Ok(new { ok = true, message = msg }) : StatusCode(status, new { error = msg });
    }

    [HttpPost("conversations/{id:int}/merge")]
    public async Task<IActionResult> ConvMerge(int id, [FromBody] ConvMergeReq r)
    {
        var (ok, status, msg) = await svc.ConvMergeAsync(id, r.SourceConvId, r.CurrentUserId > 0 ? r.CurrentUserId : 1);
        return ok ? Ok(new { ok = true, message = msg }) : StatusCode(status, new { error = msg });
    }

    private static Conversation MapConvNew(ConvSaveReq r) => new()
    {
        Id = 0, Title = r.Title, CustomerId = r.CustomerId ?? 0,
        ChannelId = r.ChannelId ?? ConvConst.CHANNEL_NONE,
        SourceId = r.SourceId ?? ConvConst.SOURCE_OTHER,
        TypeId = r.TypeId ?? 0,
        StatusId = r.StatusId is > 0 ? r.StatusId.Value : ConvConst.STATUS_NEW,
        PriorityId = r.PriorityId ?? ConvConst.PRIORITY_NORMAL,
        ProductId = r.ProductId ?? 0,
        BizHourId = r.BizHourId ?? 0,
        SLAId = r.SLAId ?? 0,
        Tags = r.Tags,
        Deadline = string.IsNullOrWhiteSpace(r.Deadline) ? DateTime.Now.AddHours(24).ToString("yyyy-MM-dd HH:mm") : r.Deadline,
        TeamId = r.TeamId ?? 0,
        PicId = r.PicId is > 0 ? r.PicId.Value : (r.CurrentUserId is > 0 ? r.CurrentUserId.Value : 1),
        WorkflowId = r.WorkflowId ?? 0,
        Customer = new CsCustomer
        {
            Id = r.CustomerId ?? 0, Code = r.CustomerCode, Name = r.CustomerName ?? "",
            PhoneNo = r.CustomerPhone, Email = r.CustomerEmail, Address = r.CustomerAddress,
            CompanyId = r.CompanyId ?? 0
        }
    };

    // ── Cong viec — nguon WorkController.cs:359/410 ─────────────────────────────────
    [HttpGet("works")]
    public async Task<IActionResult> Works([FromQuery] WorkStatuses? status, [FromQuery] int? userId, [FromQuery] string? q)
        => Ok((await svc.WorkListAsync(status, userId, q)).Select(w => new
        {
            w.Id, w.ConvId, w.ParentId, w.RootId, w.Name, w.Description, w.TypeId, workType = w.WorkType?.Name,
            w.WUId, w.TeamId, w.UserId, w.StdTime, w.ActualTime, w.Duration,
            w.Start, w.End, w.StartActual, w.EndActual, w.Deadline,
            status = (int)w.Status, w.StatusDesc, priority = (int)w.Priority,
            w.Price, w.Remark, w.WorkPlace, w.ProductId, w.IsGroup,
            followers = w.Followers.Select(f => new { f.UserId, role = (int)f.Role })
        }));

    /// <summary>
    /// Kiem tra TRUNG GIO ma khong ghi gi — tach rieng phan guard cua WorkManager.cs:237
    /// de goi truoc khi tao (nguon lam viec nay ben trong POST AddWork, tra ve NeedConfirm).
    /// </summary>
    [HttpPost("works/check-overlap")]
    public async Task<IActionResult> CheckOverlap([FromBody] WorkReq r)
    {
        var m = new Work { Id = r.Id, Start = r.Start, End = r.End, UserId = r.UserId };
        if (r.InchargeId is > 0) m.Followers.Add(new WorkFollow { UserId = r.InchargeId.Value, Role = WorkUserRoles.Incharge });
        var ds = await svc.WorkOverlappedAsync(m);
        return Ok(new { overlapped = ds.Count, items = ds.Select(w => new { w.Id, w.Name, w.Start, w.End, w.UserId }) });
    }

    [HttpPost("works")]
    public async Task<IActionResult> WorkAdd([FromBody] WorkReq r)
    {
        var m = new Work
        {
            Name = r.Name ?? "", Description = r.Description, Start = r.Start, End = r.End, Deadline = r.Deadline,
            TypeId = r.TypeId, ProductId = r.ProductId, WUId = r.WUId, TeamId = r.TeamId, ConvId = r.ConvId,
            ParentId = r.ParentId, StdTime = r.StdTime, Duration = r.Duration, Remark = r.Remark,
            WorkPlace = r.WorkPlace, Priority = r.Priority ?? WorkPriorites.Normal
        };
        var followers = new List<WorkFollow>();
        if (r.InchargeId is > 0) followers.Add(new WorkFollow { UserId = r.InchargeId.Value, Role = WorkUserRoles.Incharge });
        foreach (var uid in (r.MemberIds ?? []).Distinct().Where(u => u > 0 && u != r.InchargeId))
            followers.Add(new WorkFollow { UserId = uid, Role = WorkUserRoles.Normal });

        var (ok, msg, id, overlapped) = await svc.WorkAddAsync(m, followers, r.CurrentUserId, r.Confirm);
        if (ok) return Ok(new { id, message = msg });
        // nguon tra { Success=true, NeedConfirm=true, Html } khi trung gio (WorkController.cs:430-434)
        return overlapped.Count > 0
            ? Conflict(new { needConfirm = true, error = msg, items = overlapped.Select(w => new { w.Id, w.Name, w.Start, w.End }) })
            : BadRequest(new { error = msg });
    }
}

/// <summary>Thân yêu cầu lưu SLA — ba trường *Desc nhận dạng "HH:mm" đúng như EditSLA.cshtml post lên.</summary>
public record SlaReq(int Id, string? Level, string? Description, int BusinessHourId,
    string? FirstResponseTimeDesc, string? EveryResponseTimeDesc, string? ResolutionTimeDesc,
    string? ANDConditionDetails, string? ORConditionDetails, bool IsActive);

/// <summary>Thân yêu cầu tạo công việc — Start/End/Deadline là CHUỖI "yyyy-MM-dd HH:mm" (nguồn Work.cs:104-113).</summary>
public record WorkReq(int Id, string? Name, string? Description, string? Start, string? End, string? Deadline,
    int TypeId, int ProductId, int WUId, int TeamId, int ConvId, int ParentId, int StdTime, int Duration,
    string? Remark, string? WorkPlace, WorkPriorites? Priority, int UserId, int? InchargeId, int[]? MemberIds,
    int CurrentUserId, bool Confirm);

public record ConvSaveReq(
    string? Title = null, int? CustomerId = null, string? CustomerCode = null, string? CustomerName = null,
    string? CustomerPhone = null, string? CustomerEmail = null, string? CustomerAddress = null, int? CompanyId = null,
    int? ChannelId = null, int? SourceId = null, int? TypeId = null, int? StatusId = null, int? PriorityId = null, int? ProductId = null,
    int? BizHourId = null, int? SLAId = null, string? Tags = null, string? Deadline = null, int? TeamId = null, int? PicId = null, int? WorkflowId = null,
    int? CurrentUserId = 1);

public record ConvMsgReq(string? Body, string? SenderType, int SenderId, string? SenderName,
    int ChannelId, string? MessageType, string? AttachmentUrl, string? AttachmentName,
    bool IsInternal = false, string? ExternalMsgId = null, int CurrentUserId = 1);

public record ConvQuickReq(int? StatusId, int? PriorityId, int? TeamId, int? PicId, int? SLAId, string? Tags, int CurrentUserId = 1);
public record ConvFollowReq(int UserId);
public record ConvMergeReq(int SourceConvId, int CurrentUserId = 1);
