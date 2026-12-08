using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// API JSON eTicket V20 — port 1:1 ETTicketController.cs — ET_Ticket / ET_TicketMessage / ET_TicketFollower / ET_TicketAttachFile / ET_TicketCustomer.
/// Đủ cả POST/PUT lưu đủ cột lẫn GET projection trả đủ cột (chống lỗi câm §12).
/// </summary>
[ApiController]
[Route("api/v1/etickets")]
[Produces("application/json")]
public class ApiEtTicketController(IEtTicketService svc, IEtTicketStateMachine stateMachine) : ControllerBase
{
    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    // ── Search (ET_TicketSearch) ────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] EtTicketSearchFilter filter)
    {
        var list = await svc.SearchAsync(filter);
        return Ok(list.Select(ToSummaryDto));
    }

    // ── KPI Summary ─────────────────────────────────────────────────────────────────
    [HttpGet("summary")]
    public async Task<IActionResult> Summary() => Ok(await svc.SummaryAsync());

    // ── GetByTicketID ───────────────────────────────────────────────────────────────
    [HttpGet("{ticketId}")]
    public async Task<IActionResult> GetByTicketId(string ticketId)
    {
        var t = await svc.GetByTicketIdAsync(ticketId);
        if (t == null)
            return NotFound(new { errorCode = EtTicketErr.TicketNotFound, error = $"Không tìm thấy phiếu eTicket '{ticketId}'." });
        return Ok(ToDetailDto(t));
    }

    // ── Create (ETTicketController.cs:42) ───────────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EtTicketCreateDto? r)
    {
        if (r == null)
            return BadRequest(new { errorCode = EtTicketErr.InvalidInput, error = "Body JSON rỗng." });

        var entity = new EtTicket
        {
            TicketID = r.TicketID ?? "",
            ETScrTplCodeSys = r.ETScrTplCodeSys,
            ScrTplCreateCodeSys = r.ScrTplCreateCodeSys,
            ScrTplDetailCodeSys = r.ScrTplDetailCodeSys,
            ProcessCode = r.ProcessCode,
            ProcessType = r.ProcessType,
            TicketStatus = r.TicketStatus ?? EtTicketConst.STATUS_OPEN,
            TicketName = r.TicketName ?? "",
            TicketDetail = r.TicketDetail,
            TicketType = r.TicketType ?? "",
            TicketCustomType = r.TicketCustomType,
            TicketPriority = r.TicketPriority ?? "",
            TicketSource = r.TicketSource,
            ReceptionChannel = r.ReceptionChannel,
            ContactChannel = r.ContactChannel,
            Tags = r.Tags,
            TicketJsonInfo = r.TicketJsonInfo,
            RemindWork = r.RemindWork,
            RemindDTimeUTC = r.RemindDTimeUTC,
            TicketEvaluate = r.TicketEvaluate,
            CustomerCodeSys = r.CustomerCodeSys ?? "",
            CustomerCode = r.CustomerCode,
            CustomerName = r.CustomerName,
            CustomerPhoneNo = r.CustomerPhoneNo,
            CustomerEmail = r.CustomerEmail,
            CustomerCIFCode = r.CustomerCIFCode,
            ZaloUserFollowerId = r.ZaloUserFollowerId,
            TicketPhoneNo = r.TicketPhoneNo,
            PhoneNoUseService = r.PhoneNoUseService,
            CustomerDateOfBirth = r.CustomerDateOfBirth,
            IdentityPaper = r.IdentityPaper,
            IdentityPaperDate = r.IdentityPaperDate,
            AccountNumber = r.AccountNumber,
            DepartmentCode = r.DepartmentCode ?? "",
            DepartmentName = r.DepartmentName,
            AgentCode = r.AgentCode ?? "",
            AgentName = r.AgentName,
            SLAID = r.SLAID,
            TicketDeadline = r.TicketDeadline ?? "",
            OrgIDCreate = r.OrgIDCreate,
            DepartmentCodeCreate = r.DepartmentCodeCreate,
            QtyMissCall = r.QtyMissCall
        };

        var flws = r.Followers?.Select(f => new EtTicketFollower
        {
            AgentCode = f.AgentCode ?? "",
            AgentName = f.AgentName,
            FollowType = f.FollowType ?? EtTicketConst.FOLLOW_AGENT
        }).ToList();

        var files = r.AttachFiles?.Select(f => new EtTicketAttachFile
        {
            Idx = f.Idx,
            FileName = f.FileName ?? "",
            FilePath = f.FilePath ?? "",
            FileType = f.FileType,
            FileSize = f.FileSize
        }).ToList();

        EtTicketCustomer? cust = r.Customer == null ? null : MapCustomer(r.Customer);

        var res = await svc.CreateAsync(entity, flws, files, cust, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── CreateByEU (ET_Ticket_CreateByEU) ───────────────────────────────────────────
    [HttpPost("create-by-eu")]
    public async Task<IActionResult> CreateByEu([FromBody] EtTicketCreateByEuReq? r)
    {
        if (r == null)
            return BadRequest(new { errorCode = EtTicketErr.InvalidInput, error = "Body JSON rỗng." });
        var res = await svc.CreateByEuAsync(r);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── Update (ET_Ticket_Update) ───────────────────────────────────────────────────
    [HttpPut("{ticketId}")]
    public async Task<IActionResult> Update(string ticketId, [FromBody] EtTicketUpdateReq? r)
    {
        if (r == null)
            return BadRequest(new { errorCode = EtTicketErr.InvalidInput, error = "Body JSON rỗng." });
        var res = await svc.UpdateAsync(ticketId, r, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── ChangeStatus (legacy/direct) ────────────────────────────────────────────────
    [HttpPatch("{ticketId}/status")]
    public async Task<IActionResult> ChangeStatus(string ticketId, [FromBody] EtTicketStatusDto r)
    {
        var res = await svc.ChangeStatusAsync(ticketId, r.TicketStatus ?? "", r.TicketEvaluate, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── State Machine Transition & Workflow ─────────────────────────────────────────
    [HttpGet("{ticketId}/workflow")]
    public async Task<IActionResult> Workflow(string ticketId, CancellationToken ct)
    {
        var wf = await stateMachine.GetWorkflowInfoAsync(ticketId, ct);
        return wf == null
            ? NotFound(new { errorCode = EtTicketErr.TicketNotFound, error = $"Không tìm thấy phiếu eTicket '{ticketId}'." })
            : Ok(wf);
    }

    [HttpPost("{ticketId}/transition")]
    [HttpPatch("{ticketId}/transition")]
    public async Task<IActionResult> Transition(string ticketId, [FromBody] EtTicketTransitionReq? r, CancellationToken ct)
    {
        if (r == null)
            return BadRequest(new { errorCode = EtTicketErr.InvalidInput, error = "Body JSON rỗng." });
        var res = await stateMachine.TransitionAsync(ticketId, r, CurrentUser(), ct);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── CalcProcessTime (ET_Ticket_CalcProcessTime) ─────────────────────────────────
    [HttpPost("{ticketId}/calc-process-time")]
    public async Task<IActionResult> CalcProcessTime(string ticketId, [FromBody] EtTicketCalcDto? r)
    {
        var res = await svc.CalcProcessTimeAsync(ticketId, r?.SLAID);
        return res.Ok
            ? Ok(res)
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── Messages (ET_TicketMessage_Add / Pin) ───────────────────────────────────────
    [HttpPost("{ticketId}/messages")]
    public async Task<IActionResult> AddMessage(string ticketId, [FromBody] EtTicketMessageDto r)
    {
        var msg = new EtTicketMessage
        {
            ConvMessageType = r.ConvMessageType ?? EtTicketConst.MSG_NOTE,
            ChannelId = r.ChannelId,
            ObjectId = r.ObjectId,
            ObjectParentId = r.ObjectParentId,
            PageId = r.PageId,
            ObjectSenderId = r.ObjectSenderId,
            ObjectReceiveId = r.ObjectReceiveId,
            UserId = r.UserId,
            Description = r.Description,
            Detail = r.Detail ?? "",
            IsIncoming = r.IsIncoming,
            Status = r.Status ?? (r.IsIncoming ? "RECEIVED" : "SENT"),
            AttachmentDetails = r.AttachmentDetails,
            IsPin = r.IsPin,
            AgentName = r.AgentName
        };
        var res = await svc.AddMessageAsync(ticketId, msg, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpPost("{ticketId}/messages/{messageId:int}/pin")]
    public async Task<IActionResult> TogglePin(string ticketId, int messageId)
    {
        var res = await svc.TogglePinMessageAsync(ticketId, messageId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, isPin = res.IsPin })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── Followers (ET_TicketFollower) ───────────────────────────────────────────────
    [HttpPost("{ticketId}/followers")]
    public async Task<IActionResult> AddFollower(string ticketId, [FromBody] EtTicketFollowerDto r)
    {
        var res = await svc.AddFollowerAsync(ticketId, r.AgentCode ?? "", r.AgentName, r.FollowType ?? EtTicketConst.FOLLOW_AGENT, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{ticketId}/followers/{followerId:int}")]
    public async Task<IActionResult> RemoveFollower(string ticketId, int followerId)
    {
        var res = await svc.RemoveFollowerAsync(ticketId, followerId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── AttachFiles (ET_TicketAttachFile) ───────────────────────────────────────────
    [HttpPost("{ticketId}/attachments")]
    public async Task<IActionResult> AddAttachment(string ticketId, [FromBody] EtTicketAttachFileDto r)
    {
        var fl = new EtTicketAttachFile
        {
            FileName = r.FileName ?? "",
            FilePath = r.FilePath ?? "",
            FileType = r.FileType,
            FileSize = r.FileSize,
            MessageAutoId = r.MessageAutoId
        };
        var res = await svc.AddAttachFileAsync(ticketId, fl, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpDelete("{ticketId}/attachments/{fileId:int}")]
    public async Task<IActionResult> RemoveAttachment(string ticketId, int fileId)
    {
        var res = await svc.RemoveAttachFileAsync(ticketId, fileId);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── UpdateCustomer (RQ_ET_Ticket_UpdateCustomer) ────────────────────────────────
    [HttpPut("{ticketId}/customer")]
    public async Task<IActionResult> UpdateCustomer(string ticketId, [FromBody] EtTicketCustomerDto r)
    {
        var res = await svc.UpdateCustomerAsync(ticketId, MapCustomer(r), CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── Merge (RQ_ET_Ticket_Merge) ──────────────────────────────────────────────────
    [HttpPost("{ticketId}/merge")]
    public async Task<IActionResult> Merge(string ticketId, [FromBody] EtTicketMergeDto r)
    {
        var res = await svc.MergeAsync(ticketId, r.SourceTicketIDs ?? [], CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── Split (RQ_ET_Ticket_Split) ──────────────────────────────────────────────────
    [HttpPost("{ticketId}/split")]
    public async Task<IActionResult> Split(string ticketId, [FromBody] EtTicketSplitDto r)
    {
        var res = await svc.SplitAsync(ticketId, r.MessageIds ?? [], r.NewTicketName, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = ToDetailDto(res.Data!) })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // ── Delete ──────────────────────────────────────────────────────────────────────
    [HttpDelete("{ticketId}")]
    public async Task<IActionResult> Delete(string ticketId, [FromQuery] bool force = false)
    {
        var res = await svc.DeleteAsync(ticketId, force);
        return res.Ok
            ? Ok(new { ok = true, message = res.Message })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    private static EtTicketCustomer MapCustomer(EtTicketCustomerDto c) => new()
    {
        CustomerCodeSys = c.CustomerCodeSys ?? "",
        CustomerCode = c.CustomerCode,
        CustomerName = c.CustomerName ?? "",
        CustomerPhoneNo = c.CustomerPhoneNo,
        CustomerEmail = c.CustomerEmail,
        ZaloUserFollowerId = c.ZaloUserFollowerId,
        ZaloUserID = c.ZaloUserID,
        CustomerAvatarPath = c.CustomerAvatarPath,
        PartnerType = c.PartnerType,
        CustomerType = c.CustomerType,
        CustomerGender = c.CustomerGender,
        CustomerDateOfBirth = c.CustomerDateOfBirth,
        CustomerPosition = c.CustomerPosition,
        CustomerCompany = c.CustomerCompany,
        CustomerGrpCode = c.CustomerGrpCode,
        CustomerSourceCode = c.CustomerSourceCode,
        NationCode = c.NationCode,
        ProvinceCode = c.ProvinceCode,
        DistrictCode = c.DistrictCode,
        WardCode = c.WardCode,
        AreaCode = c.AreaCode,
        CustomerAddress = c.CustomerAddress,
        PostalCode = c.PostalCode,
        CustomerCIFCode = c.CustomerCIFCode,
        PhoneNoUseService = c.PhoneNoUseService,
        IdentityPaper = c.IdentityPaper,
        IdentityPaperDate = c.IdentityPaperDate,
        AccountNumber = c.AccountNumber,
        MST = c.MST,
        Remark = c.Remark
    };

    private static object ToSummaryDto(EtTicket t) => new
    {
        t.Id, t.TicketID, t.ETScrTplCodeSys, t.ProcessCode, t.ProcessType,
        t.TicketStatus, t.TicketName, t.TicketDetail, t.TicketType, t.TicketCustomType,
        t.TicketPriority, t.TicketSource, t.ReceptionChannel, t.ContactChannel,
        t.Tags, tagList = t.TagList, t.RemindWork, t.RemindDTimeUTC, t.TicketEvaluate, t.TicketWarning,
        t.CustomerCodeSys, t.CustomerCode, t.CustomerName, t.CustomerPhoneNo, t.CustomerEmail,
        t.CustomerCIFCode, t.TicketPhoneNo, t.ZaloUserFollowerId,
        t.DepartmentCode, t.DepartmentName, t.AgentCode, t.AgentName,
        t.SLAID, t.SLALevel, t.TicketDeadline, t.ReceptionDTimeUTC,
        t.FirstResTime, t.ResolutionTime, t.ProcessTime, t.QtyMissCall,
        t.OrgIDCreate, t.DepartmentCodeCreate, t.OrgIDPrevious, t.DepartmentCodePrevious, t.AgentCodePrevious,
        t.ChannelId, t.MsgDTime, t.Description, t.FistTicketMessage,
        t.ListFollowerAgentCode, t.ListFollowerAgentName, t.QtyOrgFollow, t.QtyDepartmentFollow,
        t.CreateDTimeUTC, t.CreateBy, t.LUDTimeUTC, t.LUBy, t.ProcessDTimeUTC, t.ProcessBy,
        t.CloseDTimeUTC, t.CloseBy,
        t.ResolutionCode, t.RootCauseCode, t.SlaPausedMinutes, t.SlaPauseStartedUtc,
        t.EscalationLevel, t.ReopenCount, t.TransferCount, t.FirstContactResolved,
        t.SlaWarningLevel, t.SurveyToken,
        t.FlagOutOfDate, t.FlagNotRespondingSLA
    };

    private static object ToDetailDto(EtTicket t) => new
    {
        t.Id, t.TicketID, t.ETScrTplCodeSys, t.ScrTplCreateCodeSys, t.ScrTplDetailCodeSys,
        t.ProcessCode, t.ProcessType, t.TicketStatus, t.TicketName, t.TicketDetail,
        t.TicketType, t.TicketCustomType, t.TicketPriority, t.TicketSource,
        t.ReceptionChannel, t.ContactChannel, t.Tags, tagList = t.TagList,
        t.TicketJsonInfo, t.RemindWork, t.RemindDTimeUTC, t.TicketEvaluate, t.TicketWarning,
        t.CustomerCodeSys, t.CustomerCode, t.CustomerName, t.CustomerPhoneNo, t.CustomerEmail,
        t.CustomerCIFCode, t.ZaloUserFollowerId, t.TicketPhoneNo, t.PhoneNoUseService,
        t.CustomerDateOfBirth, t.IdentityPaper, t.IdentityPaperDate, t.AccountNumber,
        t.DepartmentCode, t.DepartmentName, t.AgentCode, t.AgentName,
        t.SLAID, t.SLALevel, t.TicketDeadline, t.ReceptionDTimeUTC,
        t.FirstResTime, t.ResolutionTime, t.ProcessTime, t.QtyMissCall,
        t.OrgIDCreate, t.DepartmentCodeCreate, t.OrgIDPrevious, t.DepartmentCodePrevious, t.AgentCodePrevious,
        t.ChannelId, t.MsgDTime, t.Description, t.FistTicketMessage,
        t.ListFollowerAgentCode, t.ListFollowerAgentName, t.ListOrgFollow, t.QtyOrgFollow,
        t.ListDepartmentFollow, t.QtyDepartmentFollow,
        t.CreateDTimeUTC, t.CreateBy, t.LUDTimeUTC, t.LUBy,
        t.ProcessDTimeUTC, t.ProcessBy, t.CloseDTimeUTC, t.CloseBy,
        t.LogLUDTimeUTC, t.LogLUBy,
        t.ResolutionCode, t.RootCauseCode, t.SlaPausedMinutes, t.SlaPauseStartedUtc,
        t.FirstResponseDueUtc, t.ResolutionDueUtc,
        t.EscalationLevel, t.ReopenCount, t.TransferCount, t.FirstContactResolved,
        t.SlaWarningLevel, t.SurveyToken,
        t.FlagOutOfDate, t.FlagNotRespondingSLA,
        messages = t.Messages,
        followers = t.Followers,
        attachFiles = t.AttachFiles,
        customers = t.Customers
    };
}

public class EtTicketCreateDto
{
    public string? TicketID { get; set; }
    public string? ETScrTplCodeSys { get; set; }
    public string? ScrTplCreateCodeSys { get; set; }
    public string? ScrTplDetailCodeSys { get; set; }
    public string? ProcessCode { get; set; }
    public string? ProcessType { get; set; }
    public string? TicketStatus { get; set; }
    public string? TicketName { get; set; }
    public string? TicketDetail { get; set; }
    public string? TicketType { get; set; }
    public string? TicketCustomType { get; set; }
    public string? TicketPriority { get; set; }
    public string? TicketSource { get; set; }
    public string? ReceptionChannel { get; set; }
    public string? ContactChannel { get; set; }
    public string? Tags { get; set; }
    public string? TicketJsonInfo { get; set; }
    public string? RemindWork { get; set; }
    public string? RemindDTimeUTC { get; set; }
    public string? TicketEvaluate { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerCIFCode { get; set; }
    public string? ZaloUserFollowerId { get; set; }
    public string? TicketPhoneNo { get; set; }
    public string? PhoneNoUseService { get; set; }
    public string? CustomerDateOfBirth { get; set; }
    public string? IdentityPaper { get; set; }
    public string? IdentityPaperDate { get; set; }
    public string? AccountNumber { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public string? AgentCode { get; set; }
    public string? AgentName { get; set; }
    public int? SLAID { get; set; }
    public string? TicketDeadline { get; set; }
    public string? OrgIDCreate { get; set; }
    public string? DepartmentCodeCreate { get; set; }
    public int QtyMissCall { get; set; }
    public List<EtTicketFollowerDto>? Followers { get; set; }
    public List<EtTicketAttachFileDto>? AttachFiles { get; set; }
    public EtTicketCustomerDto? Customer { get; set; }
}

public class EtTicketStatusDto { public string? TicketStatus { get; set; } public string? TicketEvaluate { get; set; } }
public class EtTicketCalcDto { public int? SLAID { get; set; } }
public class EtTicketMessageDto
{
    public string? ConvMessageType { get; set; }
    public string? ChannelId { get; set; }
    public string? ObjectId { get; set; }
    public string? ObjectParentId { get; set; }
    public string? PageId { get; set; }
    public string? ObjectSenderId { get; set; }
    public string? ObjectReceiveId { get; set; }
    public string? UserId { get; set; }
    public string? Description { get; set; }
    public string? Detail { get; set; }
    public bool IsIncoming { get; set; }
    public string? Status { get; set; }
    public string? AttachmentDetails { get; set; }
    public bool IsPin { get; set; }
    public string? AgentName { get; set; }
}
public class EtTicketFollowerDto { public string? AgentCode { get; set; } public string? AgentName { get; set; } public string? FollowType { get; set; } }
public class EtTicketAttachFileDto { public int Idx { get; set; } public string? FileName { get; set; } public string? FilePath { get; set; } public string? FileType { get; set; } public long FileSize { get; set; } public int? MessageAutoId { get; set; } }
public class EtTicketCustomerDto
{
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerEmail { get; set; }
    public string? ZaloUserFollowerId { get; set; }
    public string? ZaloUserID { get; set; }
    public string? CustomerAvatarPath { get; set; }
    public string? PartnerType { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerGender { get; set; }
    public string? CustomerDateOfBirth { get; set; }
    public string? CustomerPosition { get; set; }
    public string? CustomerCompany { get; set; }
    public string? CustomerGrpCode { get; set; }
    public string? CustomerSourceCode { get; set; }
    public string? NationCode { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardCode { get; set; }
    public string? AreaCode { get; set; }
    public string? CustomerAddress { get; set; }
    public string? PostalCode { get; set; }
    public string? CustomerCIFCode { get; set; }
    public string? PhoneNoUseService { get; set; }
    public string? IdentityPaper { get; set; }
    public string? IdentityPaperDate { get; set; }
    public string? AccountNumber { get; set; }
    public string? MST { get; set; }
    public string? Remark { get; set; }
}
public class EtTicketMergeDto { public List<string>? SourceTicketIDs { get; set; } }
public class EtTicketSplitDto { public List<int>? MessageIds { get; set; } public string? NewTicketName { get; set; } }
