using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

/// <summary>Bộ lọc tìm kiếm eTicket — port 1:1 ModelsUI/ET_TicketSearch.cs.</summary>
public class EtTicketSearchFilter
{
    public string? TicketID { get; set; }
    public string? TicketName { get; set; }
    public string? TicketStatus { get; set; }
    public string? TicketPriority { get; set; }
    public string? TicketType { get; set; }
    public string? TicketCustomType { get; set; }
    public string? TicketSource { get; set; }
    public string? DepartmentCode { get; set; }
    public string? AgentCode { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCIFCode { get; set; }
    public string? TicketPhoneNo { get; set; }
    public string? Follower { get; set; }
    public bool? FlagOutOfDate { get; set; }
    public bool? FlagNotRespondingSLA { get; set; }
    public string? CreateDTimeUTCFrom { get; set; }
    public string? CreateDTimeUTCTo { get; set; }
    public string? TicketDeadlineFrom { get; set; }
    public string? TicketDeadlineTo { get; set; }
    public string? Q { get; set; }
}

public record EtTicketResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicket? Data = null);

public record EtTicketCreateByEuReq(
    string CustomerName,
    string TicketType,
    string? TicketName,
    string? TicketDetail,
    string? CustomerPhoneNo,
    string? CustomerEmail,
    string? MST,
    string? ReceptionChannel,
    string? TicketPriority);

public record EtTicketUpdateReq(
    string? TicketName,
    string? TicketDetail,
    string? TicketStatus,
    string? TicketType,
    string? TicketCustomType,
    string? TicketPriority,
    string? TicketSource,
    string? ReceptionChannel,
    string? ContactChannel,
    string? DepartmentCode,
    string? DepartmentName,
    string? AgentCode,
    string? AgentName,
    int? SLAID,
    string? TicketDeadline,
    string? Tags,
    string? RemindWork,
    string? RemindDTimeUTC,
    string? TicketEvaluate,
    string? TicketJsonInfo,
    string? ProcessCode,
    string? ProcessType,
    int? QtyMissCall);

public record EtTicketCalcResult(
    bool Ok, int HttpStatus, string? ErrorCode, string Message,
    string? TicketID = null, int? SLAID = null, string? SLALevel = null,
    int FirstResTime = 0, int ProcessTime = 0, int ResolutionTime = 0,
    bool FlagOutOfDate = false, bool FlagNotRespondingSLA = false);

public record EtTicketSummary(
    int Total, int Open, int Processing, int Solved, int Closed,
    int Overdue, int SlaBreached,
    Dictionary<string, int> ByStatus,
    Dictionary<string, int> ByPriority,
    Dictionary<string, int> ByDepartment,
    Dictionary<string, int> ByAgent);

public interface IEtTicketService
{
    Task<List<EtTicket>> SearchAsync(EtTicketSearchFilter filter);
    Task<EtTicket?> GetByTicketIdAsync(string ticketId);
    Task<EtTicket?> GetByIdAsync(int id);
    Task<EtTicketResult> CreateAsync(EtTicket model, List<EtTicketFollower>? followers, List<EtTicketAttachFile>? files, EtTicketCustomer? customer, string currentUser);
    Task<EtTicketResult> CreateByEuAsync(EtTicketCreateByEuReq req);
    Task<EtTicketResult> UpdateAsync(string ticketId, EtTicketUpdateReq req, string currentUser);
    Task<EtTicketResult> ChangeStatusAsync(string ticketId, string newStatus, string? evaluate, string currentUser);
    Task<EtTicketCalcResult> CalcProcessTimeAsync(string ticketId, int? overrideSlaId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketMessage? Data)> AddMessageAsync(string ticketId, EtTicketMessage msg, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, bool IsPin)> TogglePinMessageAsync(string ticketId, int messageId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> AddFollowerAsync(string ticketId, string agentCode, string? agentName, string followType, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveFollowerAsync(string ticketId, int followerId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketAttachFile? Data)> AddAttachFileAsync(string ticketId, EtTicketAttachFile file, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveAttachFileAsync(string ticketId, int fileId);
    Task<EtTicketResult> UpdateCustomerAsync(string ticketId, EtTicketCustomer cust, string currentUser);
    Task<EtTicketResult> MergeAsync(string targetTicketId, List<string> sourceTicketIds, string currentUser);
    Task<EtTicketResult> SplitAsync(string rootTicketId, List<int> messageIds, string? newTicketName, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAsync(string ticketId, bool force = false);
    Task<EtTicketSummary> SummaryAsync();
}

/// <summary>
/// Tầng nghiệp vụ eTicket V20 — port 1:1 ETTicketController.cs + Error.idN.SkyCS.ETicket.cs + Const.Main.cs.
/// </summary>
public class EtTicketService(AppDbContext db) : IEtTicketService
{
    private const string Fmt = SkyCsService.DangThoiGian;

    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(Fmt);

    public async Task<List<EtTicket>> SearchAsync(EtTicketSearchFilter f)
    {
        var query = db.EtTickets.AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.TicketID))
        {
            var m = MauLike(f.TicketID);
            query = query.Where(x => EF.Functions.Like(x.TicketID, m));
        }
        if (!string.IsNullOrWhiteSpace(f.TicketName))
        {
            var m = MauLike(f.TicketName);
            query = query.Where(x => EF.Functions.Like(x.TicketName, m));
        }
        if (!string.IsNullOrWhiteSpace(f.TicketStatus))
        {
            var st = f.TicketStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.TicketStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.TicketPriority))
        {
            var pr = f.TicketPriority.Trim().ToUpperInvariant();
            query = query.Where(x => x.TicketPriority == pr);
        }
        if (!string.IsNullOrWhiteSpace(f.TicketType))
        {
            var tt = f.TicketType.Trim().ToUpperInvariant();
            query = query.Where(x => x.TicketType == tt);
        }
        if (!string.IsNullOrWhiteSpace(f.TicketCustomType))
        {
            var tct = f.TicketCustomType.Trim();
            query = query.Where(x => x.TicketCustomType == tct);
        }
        if (!string.IsNullOrWhiteSpace(f.TicketSource))
        {
            var ts = f.TicketSource.Trim();
            query = query.Where(x => x.TicketSource == ts);
        }
        if (!string.IsNullOrWhiteSpace(f.DepartmentCode))
        {
            var dep = f.DepartmentCode.Trim();
            query = query.Where(x => x.DepartmentCode == dep);
        }
        if (!string.IsNullOrWhiteSpace(f.AgentCode))
        {
            var ag = f.AgentCode.Trim();
            query = query.Where(x => x.AgentCode == ag);
        }
        if (!string.IsNullOrWhiteSpace(f.CustomerCodeSys))
        {
            var m = MauLike(f.CustomerCodeSys);
            query = query.Where(x => EF.Functions.Like(x.CustomerCodeSys, m) || EF.Functions.Like(x.CustomerCode ?? "", m));
        }
        if (!string.IsNullOrWhiteSpace(f.CustomerCIFCode))
        {
            var m = MauLike(f.CustomerCIFCode);
            query = query.Where(x => EF.Functions.Like(x.CustomerCIFCode ?? "", m));
        }
        if (!string.IsNullOrWhiteSpace(f.TicketPhoneNo))
        {
            var m = MauLike(f.TicketPhoneNo);
            query = query.Where(x => EF.Functions.Like(x.TicketPhoneNo ?? "", m) || EF.Functions.Like(x.CustomerPhoneNo ?? "", m));
        }
        if (!string.IsNullOrWhiteSpace(f.Follower))
        {
            var m = MauLike(f.Follower);
            query = query.Where(x => EF.Functions.Like(x.ListFollowerAgentCode ?? "", m) || EF.Functions.Like(x.ListFollowerAgentName ?? "", m));
        }
        if (!string.IsNullOrWhiteSpace(f.Q))
        {
            var m = MauLike(f.Q);
            query = query.Where(x =>
                EF.Functions.Like(x.TicketID, m) ||
                EF.Functions.Like(x.TicketName, m) ||
                EF.Functions.Like(x.TicketDetail ?? "", m) ||
                EF.Functions.Like(x.CustomerName ?? "", m) ||
                EF.Functions.Like(x.CustomerPhoneNo ?? "", m) ||
                EF.Functions.Like(x.Tags ?? "", m));
        }

        var list = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();

        // Lọc khoảng thời gian & cờ tính toán trong bộ nhớ để tránh lệch collation SQLite
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeUTCFrom))
            list = list.Where(x => string.Compare(x.CreateDTimeUTC, f.CreateDTimeUTCFrom, StringComparison.Ordinal) >= 0).ToList();
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeUTCTo))
            list = list.Where(x => string.Compare(x.CreateDTimeUTC, f.CreateDTimeUTCTo, StringComparison.Ordinal) <= 0).ToList();
        if (!string.IsNullOrWhiteSpace(f.TicketDeadlineFrom))
            list = list.Where(x => string.Compare(x.TicketDeadline, f.TicketDeadlineFrom, StringComparison.Ordinal) >= 0).ToList();
        if (!string.IsNullOrWhiteSpace(f.TicketDeadlineTo))
            list = list.Where(x => string.Compare(x.TicketDeadline, f.TicketDeadlineTo, StringComparison.Ordinal) <= 0).ToList();
        if (f.FlagOutOfDate == true)
            list = list.Where(x => x.FlagOutOfDate).ToList();
        if (f.FlagNotRespondingSLA == true)
            list = list.Where(x => x.FlagNotRespondingSLA).ToList();

        return list;
    }

    public async Task<EtTicket?> GetByTicketIdAsync(string ticketId)
    {
        if (string.IsNullOrWhiteSpace(ticketId)) return null;
        var key = ticketId.Trim();
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == key);
        if (t == null) return null;
        await HydrateChildrenAsync(t);
        return t;
    }

    public async Task<EtTicket?> GetByIdAsync(int id)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.Id == id);
        if (t == null) return null;
        await HydrateChildrenAsync(t);
        return t;
    }

    private async Task HydrateChildrenAsync(EtTicket t)
    {
        t.Messages = await db.EtTicketMessages
            .Where(m => m.TicketID == t.TicketID)
            .OrderByDescending(m => m.IsPin).ThenBy(m => m.Id)
            .AsNoTracking().ToListAsync();
        t.Followers = await db.EtTicketFollowers
            .Where(f => f.TicketID == t.TicketID)
            .OrderBy(f => f.Id)
            .AsNoTracking().ToListAsync();
        t.AttachFiles = await db.EtTicketAttachFiles
            .Where(a => a.TicketID == t.TicketID)
            .OrderBy(a => a.Idx).ThenBy(a => a.Id)
            .AsNoTracking().ToListAsync();
        t.Customers = await db.EtTicketCustomers
            .Where(c => c.TicketID == t.TicketID)
            .OrderBy(c => c.Id)
            .AsNoTracking().ToListAsync();
    }

    /// <summary>Port 1:1 ETTicketController.cs:42-298 (Create) với đủ 7 chốt kiểm dữ liệu đầu vào.</summary>
    public async Task<EtTicketResult> CreateAsync(
        EtTicket model,
        List<EtTicketFollower>? followers,
        List<EtTicketAttachFile>? files,
        EtTicketCustomer? customer,
        string currentUser)
    {
        if (model == null)
            return new(false, 400, EtTicketErr.InvalidInput, "Dữ liệu tạo eTicket không hợp lệ.");

        // 7 chốt bắt buộc bám ETTicketController.cs:166-231
        if (string.IsNullOrWhiteSpace(model.TicketType))
            return new(false, 400, EtTicketErr.InvalidTicketType, "Thiếu phân loại Ticket (TicketType).");
        if (string.IsNullOrWhiteSpace(model.CustomerCodeSys))
            return new(false, 400, EtTicketErr.InvalidCustomerCodeSys, "Thiếu mã khách hàng hệ thống (CustomerCodeSys).");
        if (string.IsNullOrWhiteSpace(model.TicketName))
            return new(false, 400, EtTicketErr.InvalidTicketName, "Thiếu tiêu đề Ticket (TicketName).");
        if (string.IsNullOrWhiteSpace(model.DepartmentCode))
            return new(false, 400, EtTicketErr.InvalidDepartmentCode, "Thiếu mã phòng ban xử lý (DepartmentCode).");
        if (string.IsNullOrWhiteSpace(model.AgentCode))
            return new(false, 400, EtTicketErr.InvalidAgentCode, "Thiếu mã Agent phụ trách (AgentCode).");
        if (string.IsNullOrWhiteSpace(model.TicketPriority))
            return new(false, 400, EtTicketErr.InvalidTicketPriority, "Thiếu mức ưu tiên (TicketPriority).");
        if (string.IsNullOrWhiteSpace(model.TicketDeadline))
            return new(false, 400, EtTicketErr.InvalidTicketDeadline, "Thiếu hạn xử lý (TicketDeadline).");

        var pr = model.TicketPriority.Trim().ToUpperInvariant();
        if (!EtTicketConst.ValidPriorities.Contains(pr))
            return new(false, 400, EtTicketErr.InvalidTicketPriority, $"Mức ưu tiên '{model.TicketPriority}' không hợp lệ (LOW/NORMAL/HIGH/URGENT).");

        var st = string.IsNullOrWhiteSpace(model.TicketStatus)
            ? EtTicketConst.STATUS_OPEN
            : model.TicketStatus.Trim().ToUpperInvariant();
        if (!EtTicketConst.ValidStatuses.Contains(st))
            return new(false, 400, EtTicketErr.ET_Ticket_Save_InvalidTicketStatus, $"Trạng thái '{model.TicketStatus}' không hợp lệ.");

        var now = DateTime.Now;
        var nowStr = now.ToString(Fmt);
        var count = await db.EtTickets.CountAsync() + 1;
        var ticketId = string.IsNullOrWhiteSpace(model.TicketID)
            ? $"ET{now:yyMMdd}{count:D4}"
            : model.TicketID.Trim();
        while (await db.EtTickets.AnyAsync(x => x.TicketID == ticketId))
        {
            count++;
            ticketId = $"ET{now:yyMMdd}{count:D4}";
        }

        // Gắn SLA nếu có SLAID
        if (model.SLAID is > 0)
        {
            var sla = await db.Slas.FirstOrDefaultAsync(s => s.Id == model.SLAID.Value);
            if (sla == null)
                return new(false, 400, EtTicketErr.CalcProcessTime_InvalidSLAID, $"Không tìm thấy SLA #{model.SLAID.Value}.");
            model.SLALevel = sla.Level;
            model.ResolutionTime = sla.ResolutionTime;
            if (model.TicketDeadline.Equals("AUTO", StringComparison.OrdinalIgnoreCase))
                model.TicketDeadline = now.AddMinutes(sla.ResolutionTime > 0 ? sla.ResolutionTime : 240).ToString(Fmt);
        }

        // Nạp AgentName nếu chưa truyền
        if (string.IsNullOrWhiteSpace(model.AgentName))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Email == model.AgentCode || a.Name == model.AgentCode);
            if (ag != null) model.AgentName = ag.Name;
        }

        model.TicketID = ticketId;
        model.TicketStatus = st;
        model.TicketPriority = pr;
        model.TicketName = model.TicketName.Trim();
        model.TicketType = model.TicketType.Trim().ToUpperInvariant();
        model.CustomerCodeSys = model.CustomerCodeSys.Trim();
        model.DepartmentCode = model.DepartmentCode.Trim();
        model.AgentCode = model.AgentCode.Trim();
        model.TicketDeadline = model.TicketDeadline.Trim();
        model.CreateDTimeUTC = nowStr;
        model.CreateBy = string.IsNullOrWhiteSpace(model.CreateBy) ? currentUser : model.CreateBy;
        model.ReceptionDTimeUTC ??= nowStr;
        model.LUDTimeUTC = nowStr;
        model.LUBy = currentUser;
        model.LogLUDTimeUTC = nowStr;
        model.LogLUBy = currentUser;
        model.OrgIDCreate ??= "ORG_DEFAULT";
        model.DepartmentCodeCreate ??= model.DepartmentCode;
        model.ChannelId ??= model.ReceptionChannel ?? "PORTAL";
        model.MsgDTime = nowStr;
        model.Description = $"Khởi tạo phiếu eTicket ({model.TicketType})";
        model.FistTicketMessage = model.TicketDetail ?? model.TicketName;

        db.EtTickets.Add(model);

        // Tin nhắn hệ thống khởi tạo
        db.EtTicketMessages.Add(new EtTicketMessage
        {
            TicketID = ticketId,
            ConvMessageType = EtTicketConst.MSG_SYSTEM,
            ChannelId = model.ChannelId,
            ObjectSenderId = currentUser,
            AgentName = model.AgentName ?? currentUser,
            Description = "Khởi tạo phiếu eTicket",
            Detail = string.IsNullOrWhiteSpace(model.TicketDetail) ? $"Tạo phiếu '{model.TicketName}'." : model.TicketDetail,
            IsIncoming = false,
            Status = "SENT",
            MsgDTime = nowStr,
            CreateDTimeUTC = nowStr,
            CreateBy = currentUser,
            LogLUDTimeUTC = nowStr,
            LogLUBy = currentUser
        });

        // Khách hàng liên kết
        var cus = customer ?? new EtTicketCustomer
        {
            CustomerCodeSys = model.CustomerCodeSys,
            CustomerCode = model.CustomerCode ?? model.CustomerCodeSys,
            CustomerName = model.CustomerName ?? model.CustomerCodeSys,
            CustomerPhoneNo = model.CustomerPhoneNo ?? model.TicketPhoneNo,
            CustomerEmail = model.CustomerEmail,
            CustomerCIFCode = model.CustomerCIFCode,
            ZaloUserFollowerId = model.ZaloUserFollowerId,
            PhoneNoUseService = model.PhoneNoUseService,
            CustomerDateOfBirth = model.CustomerDateOfBirth,
            IdentityPaper = model.IdentityPaper,
            IdentityPaperDate = model.IdentityPaperDate,
            AccountNumber = model.AccountNumber
        };
        cus.TicketID = ticketId;
        if (string.IsNullOrWhiteSpace(cus.CustomerCodeSys)) cus.CustomerCodeSys = model.CustomerCodeSys;
        if (string.IsNullOrWhiteSpace(cus.CustomerName)) cus.CustomerName = model.CustomerName ?? model.CustomerCodeSys;
        cus.CreateDTimeUTC = nowStr;
        cus.CreateBy = currentUser;
        cus.LogLUDTimeUTC = nowStr;
        cus.LogLUBy = currentUser;
        db.EtTicketCustomers.Add(cus);

        // Followers
        if (followers is { Count: > 0 })
        {
            var valid = followers.Where(f => !string.IsNullOrWhiteSpace(f.AgentCode))
                .Select(f => new EtTicketFollower
                {
                    TicketID = ticketId,
                    AgentCode = f.AgentCode.Trim(),
                    AgentName = string.IsNullOrWhiteSpace(f.AgentName) ? f.AgentCode.Trim() : f.AgentName.Trim(),
                    FollowType = string.IsNullOrWhiteSpace(f.FollowType) ? EtTicketConst.FOLLOW_AGENT : f.FollowType.Trim().ToUpperInvariant(),
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = currentUser
                }).ToList();
            if (valid.Count > 0)
            {
                db.EtTicketFollowers.AddRange(valid);
                ApplyFollowerSummary(model, valid);
            }
        }

        // AttachFiles
        if (files is { Count: > 0 })
        {
            int idx = 1;
            foreach (var fl in files.Where(x => !string.IsNullOrWhiteSpace(x.FileName)))
            {
                db.EtTicketAttachFiles.Add(new EtTicketAttachFile
                {
                    TicketID = ticketId,
                    Idx = fl.Idx > 0 ? fl.Idx : idx++,
                    FileName = fl.FileName.Trim(),
                    FilePath = string.IsNullOrWhiteSpace(fl.FilePath) ? $"/uploads/eticket/{fl.FileName.Trim()}" : fl.FilePath.Trim(),
                    FileType = fl.FileType,
                    FileSize = fl.FileSize,
                    UploadDTimeUTC = nowStr,
                    UploadBy = currentUser,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = currentUser
                });
            }
        }

        await db.SaveChangesAsync();
        await HydrateChildrenAsync(model);
        return new(true, 200, null, $"Đã tạo phiếu eTicket {ticketId}.", model);
    }

    /// <summary>Port 1:1 ET_Ticket_CreateByEU — Error.idN.SkyCS.ETicket.cs:30-33.</summary>
    public async Task<EtTicketResult> CreateByEuAsync(EtTicketCreateByEuReq req)
    {
        if (string.IsNullOrWhiteSpace(req.CustomerName))
            return new(false, 400, EtTicketErr.CreateByEU_CustomerNameInvalid, "Thiếu tên khách hàng (CustomerName).");
        if (string.IsNullOrWhiteSpace(req.TicketType))
            return new(false, 400, EtTicketErr.CreateByEU_TicketTypeInvalid, "Thiếu phân loại yêu cầu (TicketType).");
        if (!string.IsNullOrWhiteSpace(req.MST) && req.MST.Trim().Length < 10)
            return new(false, 400, EtTicketErr.CreateByEU_MSTInvalid, "Mã số thuế (MST) tối thiểu 10 ký tự.");

        var firstAgent = await db.Agents.Where(a => a.IsActive).OrderBy(a => a.Id).FirstOrDefaultAsync();
        var defaultSla = await db.Slas.Where(s => s.AvailableStatus == AvailableStatuses.Active).OrderBy(s => s.Id).FirstOrDefaultAsync();
        var dlMinutes = defaultSla?.ResolutionTime > 0 ? defaultSla.ResolutionTime : 480;

        var ticket = new EtTicket
        {
            TicketName = string.IsNullOrWhiteSpace(req.TicketName) ? $"Yêu cầu {req.TicketType} từ {req.CustomerName.Trim()}" : req.TicketName.Trim(),
            TicketDetail = req.TicketDetail,
            TicketType = req.TicketType.Trim().ToUpperInvariant(),
            TicketPriority = string.IsNullOrWhiteSpace(req.TicketPriority) ? EtTicketConst.PRIORITY_NORMAL : req.TicketPriority.Trim().ToUpperInvariant(),
            TicketSource = "WEB_PORTAL",
            ReceptionChannel = string.IsNullOrWhiteSpace(req.ReceptionChannel) ? "PORTAL" : req.ReceptionChannel.Trim().ToUpperInvariant(),
            ContactChannel = "EMAIL",
            CustomerCodeSys = "EU_" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            CustomerName = req.CustomerName.Trim(),
            CustomerPhoneNo = req.CustomerPhoneNo,
            CustomerEmail = req.CustomerEmail,
            TicketPhoneNo = req.CustomerPhoneNo,
            DepartmentCode = "CSKH",
            DepartmentName = "Tổng đài",
            AgentCode = firstAgent?.Email ?? "ha@cskh.vn",
            AgentName = firstAgent?.Name ?? "Agent",
            SLAID = defaultSla?.Id,
            TicketDeadline = DateTime.Now.AddMinutes(dlMinutes).ToString(Fmt)
        };
        var cust = new EtTicketCustomer
        {
            CustomerCodeSys = ticket.CustomerCodeSys,
            CustomerName = ticket.CustomerName!,
            CustomerPhoneNo = req.CustomerPhoneNo,
            CustomerEmail = req.CustomerEmail,
            MST = req.MST?.Trim()
        };
        return await CreateAsync(ticket, null, null, cust, $"EU:{req.CustomerName.Trim()}");
    }

    /// <summary>Cập nhật eTicket + lưu dấu vết chuyển phòng ban/agent (*Previous) + tính ProcessTime khi đóng.</summary>
    public async Task<EtTicketResult> UpdateAsync(string ticketId, EtTicketUpdateReq req, string currentUser)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return new(false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");

        var newStatus = string.IsNullOrWhiteSpace(req.TicketStatus)
            ? t.TicketStatus
            : req.TicketStatus.Trim().ToUpperInvariant();
        if (!EtTicketConst.ValidStatuses.Contains(newStatus))
            return new(false, 400, EtTicketErr.ET_Ticket_UpdateStatus_CheckValidStatus_InvalidTicketStatus, $"Trạng thái '{req.TicketStatus}' không hợp lệ.");

        // Guard: phiếu đã CLOSED hoặc CANCEL không cho sửa trừ khi mở lại (reopen)
        if ((t.TicketStatus is EtTicketConst.STATUS_CLOSED or EtTicketConst.STATUS_CANCEL)
            && newStatus == t.TicketStatus)
        {
            return new(false, 400, EtTicketErr.ET_Ticket_CheckDB_TicketStatusNotMatched,
                $"Phiếu '{ticketId}' đã ở trạng thái {t.TicketStatus}, cần mở lại (OPEN/PROCESSING) trước khi chỉnh sửa.");
        }

        if (!string.IsNullOrWhiteSpace(req.TicketPriority))
        {
            var pr = req.TicketPriority.Trim().ToUpperInvariant();
            if (!EtTicketConst.ValidPriorities.Contains(pr))
                return new(false, 400, EtTicketErr.InvalidTicketPriority, $"Mức ưu tiên '{req.TicketPriority}' không hợp lệ.");
            t.TicketPriority = pr;
        }

        var now = DateTime.Now;
        var nowStr = now.ToString(Fmt);
        var auditNotes = new List<string>();

        if (!string.IsNullOrWhiteSpace(req.TicketName) && req.TicketName.Trim() != t.TicketName)
            t.TicketName = req.TicketName.Trim();
        if (req.TicketDetail != null) t.TicketDetail = req.TicketDetail;
        if (!string.IsNullOrWhiteSpace(req.TicketType)) t.TicketType = req.TicketType.Trim().ToUpperInvariant();
        if (req.TicketCustomType != null) t.TicketCustomType = req.TicketCustomType;
        if (req.TicketSource != null) t.TicketSource = req.TicketSource;
        if (req.ReceptionChannel != null) t.ReceptionChannel = req.ReceptionChannel;
        if (req.ContactChannel != null) t.ContactChannel = req.ContactChannel;
        if (req.Tags != null) t.Tags = req.Tags;
        if (req.RemindWork != null) t.RemindWork = req.RemindWork;
        if (req.RemindDTimeUTC != null) t.RemindDTimeUTC = req.RemindDTimeUTC;
        if (req.TicketEvaluate != null) t.TicketEvaluate = req.TicketEvaluate;
        if (req.TicketJsonInfo != null) t.TicketJsonInfo = req.TicketJsonInfo;
        if (req.ProcessCode != null) t.ProcessCode = req.ProcessCode;
        if (req.ProcessType != null) t.ProcessType = req.ProcessType;
        if (req.QtyMissCall.HasValue) t.QtyMissCall = Math.Max(0, req.QtyMissCall.Value);
        if (!string.IsNullOrWhiteSpace(req.TicketDeadline)) t.TicketDeadline = req.TicketDeadline.Trim();

        // Chuyển phòng ban / chuyển Agent → ghi lại *Previous đúng SkyCS ET_Ticket.cs:90-98
        if (!string.IsNullOrWhiteSpace(req.DepartmentCode) && !req.DepartmentCode.Equals(t.DepartmentCode, StringComparison.OrdinalIgnoreCase))
        {
            t.DepartmentCodePrevious = t.DepartmentCode;
            t.OrgIDPrevious = t.OrgIDCreate;
            t.DepartmentCode = req.DepartmentCode.Trim();
            t.DepartmentName = req.DepartmentName ?? t.DepartmentCode;
            auditNotes.Add($"Chuyển phòng ban: {t.DepartmentCodePrevious} → {t.DepartmentCode}");
        }
        else if (!string.IsNullOrWhiteSpace(req.DepartmentName))
        {
            t.DepartmentName = req.DepartmentName.Trim();
        }

        if (!string.IsNullOrWhiteSpace(req.AgentCode) && !req.AgentCode.Equals(t.AgentCode, StringComparison.OrdinalIgnoreCase))
        {
            t.AgentCodePrevious = t.AgentCode;
            t.AgentCode = req.AgentCode.Trim();
            if (!string.IsNullOrWhiteSpace(req.AgentName)) t.AgentName = req.AgentName.Trim();
            else
            {
                var ag = await db.Agents.FirstOrDefaultAsync(a => a.Email == t.AgentCode || a.Name == t.AgentCode);
                t.AgentName = ag?.Name ?? t.AgentCode;
            }
            auditNotes.Add($"Chuyển Agent: {t.AgentCodePrevious} → {t.AgentCode}");
        }
        else if (!string.IsNullOrWhiteSpace(req.AgentName))
        {
            t.AgentName = req.AgentName.Trim();
        }

        // Cập nhật SLA nếu truyền
        if (req.SLAID.HasValue && req.SLAID.Value > 0 && req.SLAID != t.SLAID)
        {
            var sla = await db.Slas.FirstOrDefaultAsync(s => s.Id == req.SLAID.Value);
            if (sla == null)
                return new(false, 400, EtTicketErr.CalcProcessTime_InvalidSLAID, $"Không tìm thấy SLA #{req.SLAID.Value}.");
            t.SLAID = sla.Id;
            t.SLALevel = sla.Level;
            t.ResolutionTime = sla.ResolutionTime;
            auditNotes.Add($"Đổi SLA → Hạng {sla.Level}");
        }

        // Chuyển trạng thái & tính mốc thời gian xử lý
        if (newStatus != t.TicketStatus)
        {
            auditNotes.Add($"Đổi trạng thái: {t.TicketStatus} → {newStatus}");
            t.TicketStatus = newStatus;
            ApplyStatusTimestamps(t, newStatus, now, nowStr, currentUser);
        }

        t.LUDTimeUTC = nowStr;
        t.LUBy = currentUser;
        t.LogLUDTimeUTC = nowStr;
        t.LogLUBy = currentUser;

        if (auditNotes.Count > 0)
        {
            var noteText = string.Join("; ", auditNotes);
            t.Description = noteText;
            t.MsgDTime = nowStr;
            db.EtTicketMessages.Add(new EtTicketMessage
            {
                TicketID = t.TicketID,
                ConvMessageType = EtTicketConst.MSG_SYSTEM,
                ChannelId = t.ChannelId ?? "SYSTEM",
                ObjectSenderId = currentUser,
                AgentName = currentUser,
                Description = "Cập nhật phiếu",
                Detail = noteText,
                IsIncoming = false,
                Status = "SENT",
                MsgDTime = nowStr,
                CreateDTimeUTC = nowStr,
                CreateBy = currentUser,
                LogLUDTimeUTC = nowStr,
                LogLUBy = currentUser
            });
        }

        await db.SaveChangesAsync();
        await HydrateChildrenAsync(t);
        return new(true, 200, null, $"Đã cập nhật eTicket {t.TicketID}.", t);
    }

    public async Task<EtTicketResult> ChangeStatusAsync(string ticketId, string newStatus, string? evaluate, string currentUser)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return new(false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");

        var st = (newStatus ?? "").Trim().ToUpperInvariant();
        if (!EtTicketConst.ValidStatuses.Contains(st))
            return new(false, 400, EtTicketErr.ET_Ticket_UpdateStatus_CheckValidStatus_InvalidTicketStatus, $"Trạng thái '{newStatus}' không hợp lệ.");

        var now = DateTime.Now;
        var nowStr = now.ToString(Fmt);
        var prev = t.TicketStatus;
        if (prev == st) // bấm lại không được dời giờ đóng và thời gian xử lý đã chốt
        {
            await HydrateChildrenAsync(t);
            return new(true, 200, null, $"{t.TicketID} đang ở trạng thái {st}.", t);
        }
        t.TicketStatus = st;
        if (!string.IsNullOrWhiteSpace(evaluate)) t.TicketEvaluate = evaluate.Trim();
        ApplyStatusTimestamps(t, st, now, nowStr, currentUser);
        t.LUDTimeUTC = nowStr;
        t.LUBy = currentUser;
        t.LogLUDTimeUTC = nowStr;
        t.LogLUBy = currentUser;
        t.Description = $"Đổi trạng thái {prev} → {st}";
        t.MsgDTime = nowStr;

        db.EtTicketMessages.Add(new EtTicketMessage
        {
            TicketID = t.TicketID,
            ConvMessageType = EtTicketConst.MSG_SYSTEM,
            ChannelId = "SYSTEM",
            ObjectSenderId = currentUser,
            AgentName = currentUser,
            Description = "Chuyển trạng thái",
            Detail = $"Chuyển trạng thái từ {prev} sang {st}" + (string.IsNullOrWhiteSpace(evaluate) ? "" : $" (Đánh giá: {evaluate.Trim()})"),
            IsIncoming = false,
            Status = "SENT",
            MsgDTime = nowStr,
            CreateDTimeUTC = nowStr,
            CreateBy = currentUser,
            LogLUDTimeUTC = nowStr,
            LogLUBy = currentUser
        });

        await db.SaveChangesAsync();
        await HydrateChildrenAsync(t);
        return new(true, 200, null, $"Đã chuyển {t.TicketID} sang {st}.", t);
    }

    private static void ApplyStatusTimestamps(EtTicket t, string newStatus, DateTime now, string nowStr, string currentUser)
    {
        if (newStatus == EtTicketConst.STATUS_PROCESSING && string.IsNullOrWhiteSpace(t.ProcessDTimeUTC))
        {
            t.ProcessDTimeUTC = nowStr;
            t.ProcessBy = currentUser;
        }
        if (newStatus is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED)
        {
            t.CloseDTimeUTC = nowStr;
            t.CloseBy = currentUser;
            if (DateTime.TryParse(t.CreateDTimeUTC, out var created))
                t.ProcessTime = Math.Max(0, (int)Math.Round((now - created).TotalMinutes));
        }
        if (newStatus is EtTicketConst.STATUS_OPEN or EtTicketConst.STATUS_PROCESSING)
        {
            t.CloseDTimeUTC = null;
            t.CloseBy = null;
        }
    }

    /// <summary>Port 1:1 ET_Ticket_CalcProcessTime — Error.idN.SkyCS.ETicket.cs:39-40.</summary>
    public async Task<EtTicketCalcResult> CalcProcessTimeAsync(string ticketId, int? overrideSlaId)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return new(false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");

        var targetSlaId = overrideSlaId ?? t.SLAID;
        Sla? sla = null;
        if (targetSlaId.HasValue && targetSlaId.Value > 0)
        {
            sla = await db.Slas.FirstOrDefaultAsync(s => s.Id == targetSlaId.Value);
            if (sla == null)
                return new(false, 400, EtTicketErr.CalcProcessTime_InvalidSLAID, $"SLAID={targetSlaId.Value} không tồn tại.");
        }
        else if (overrideSlaId.HasValue && overrideSlaId.Value <= 0)
        {
            return new(false, 400, EtTicketErr.CalcProcessTime_InvalidSLAID, "SLAID phải > 0.");
        }

        var endTime = DateTime.TryParse(t.CloseDTimeUTC, out var closedAt) ? closedAt : DateTime.Now;
        int procMins = DateTime.TryParse(t.CreateDTimeUTC, out var createdAt)
            ? Math.Max(0, (int)Math.Round((endTime - createdAt).TotalMinutes))
            : t.ProcessTime;

        t.ProcessTime = procMins;
        if (sla != null)
        {
            t.SLAID = sla.Id;
            t.SLALevel = sla.Level;
            t.ResolutionTime = sla.ResolutionTime;
        }
        t.TicketWarning = t.FlagOutOfDate
            ? "QUÁ HẠN XỬ LÝ"
            : (t.FlagNotRespondingSLA ? "VI PHẠM SLA" : "BÌNH THƯỜNG");
        await db.SaveChangesAsync();

        return new(true, 200, null, "Đã tính lại thời gian xử lý & SLA.",
            t.TicketID, t.SLAID, t.SLALevel, t.FirstResTime, t.ProcessTime, t.ResolutionTime,
            t.FlagOutOfDate, t.FlagNotRespondingSLA);
    }

    /// <summary>Port 1:1 ET_TicketMessage_Add — Error.idN.SkyCS.ETicket.cs:21-22.</summary>
    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketMessage? Data)> AddMessageAsync(
        string ticketId, EtTicketMessage msg, string currentUser)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return (false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.", null);

        if (string.IsNullOrWhiteSpace(msg.Detail) && string.IsNullOrWhiteSpace(msg.Description))
            return (false, 400, EtTicketErr.MessageAddInvalid, "Nội dung trao đổi (Detail) không được để trống.", null);

        var now = DateTime.Now;
        var nowStr = now.ToString(Fmt);
        msg.TicketID = t.TicketID;
        msg.ConvMessageType = string.IsNullOrWhiteSpace(msg.ConvMessageType) ? EtTicketConst.MSG_NOTE : msg.ConvMessageType.Trim().ToUpperInvariant();
        msg.ChannelId = string.IsNullOrWhiteSpace(msg.ChannelId) ? (t.ChannelId ?? "PORTAL") : msg.ChannelId.Trim().ToUpperInvariant();
        msg.Detail = (msg.Detail ?? msg.Description ?? "").Trim();
        msg.Description = string.IsNullOrWhiteSpace(msg.Description)
            ? (msg.Detail.Length > 120 ? msg.Detail[..120] + "…" : msg.Detail)
            : msg.Description.Trim();
        msg.Status = string.IsNullOrWhiteSpace(msg.Status) ? (msg.IsIncoming ? "RECEIVED" : "SENT") : msg.Status.Trim().ToUpperInvariant();
        msg.MsgDTime = nowStr;
        msg.CreateDTimeUTC = nowStr;
        msg.CreateBy = string.IsNullOrWhiteSpace(msg.CreateBy) ? currentUser : msg.CreateBy;
        msg.LogLUDTimeUTC = nowStr;
        msg.LogLUBy = currentUser;
        if (string.IsNullOrWhiteSpace(msg.ObjectSenderId)) msg.ObjectSenderId = currentUser;
        if (string.IsNullOrWhiteSpace(msg.AgentName) && !msg.IsIncoming) msg.AgentName = currentUser;

        db.EtTicketMessages.Add(msg);

        // Cập nhật tóm tắt mới nhất & FirstResTime trên ET_Ticket
        t.ChannelId = msg.ChannelId;
        t.MsgDTime = nowStr;
        t.Description = msg.Description;
        if (string.IsNullOrWhiteSpace(t.FistTicketMessage)) t.FistTicketMessage = msg.Detail;
        if (!msg.IsIncoming && msg.ConvMessageType != EtTicketConst.MSG_SYSTEM && t.FirstResTime == 0
            && DateTime.TryParse(t.CreateDTimeUTC, out var createdAt))
        {
            t.FirstResTime = Math.Max(1, (int)Math.Round((now - createdAt).TotalMinutes));
        }
        t.LUDTimeUTC = nowStr;
        t.LUBy = currentUser;

        await db.SaveChangesAsync();
        return (true, 200, null, "Đã thêm tin nhắn trao đổi.", msg);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, bool IsPin)> TogglePinMessageAsync(string ticketId, int messageId)
    {
        var m = await db.EtTicketMessages.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim() && x.Id == messageId);
        if (m == null)
            return (false, 404, EtTicketErr.MessageNotFound, "Không tìm thấy tin nhắn.", false);
        m.IsPin = !m.IsPin;
        m.LogLUDTimeUTC = NowStr();
        await db.SaveChangesAsync();
        return (true, 200, null, m.IsPin ? "Đã ghim tin nhắn." : "Đã bỏ ghim tin nhắn.", m.IsPin);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> AddFollowerAsync(
        string ticketId, string agentCode, string? agentName, string followType, string currentUser)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return (false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");
        if (string.IsNullOrWhiteSpace(agentCode))
            return (false, 400, EtTicketErr.InvalidAgentCode, "Cần chọn mã người theo dõi (AgentCode).");

        var code = agentCode.Trim();
        var exists = await db.EtTicketFollowers.AnyAsync(f => f.TicketID == t.TicketID && f.AgentCode == code);
        if (exists) return (true, 200, null, $"'{code}' đã theo dõi phiếu này.");

        var name = agentName?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            var ag = await db.Agents.FirstOrDefaultAsync(a => a.Email == code || a.Name == code);
            name = ag?.Name ?? code;
        }

        db.EtTicketFollowers.Add(new EtTicketFollower
        {
            TicketID = t.TicketID,
            AgentCode = code,
            AgentName = name,
            FollowType = string.IsNullOrWhiteSpace(followType) ? EtTicketConst.FOLLOW_AGENT : followType.Trim().ToUpperInvariant(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        });
        await db.SaveChangesAsync();
        await SyncFollowerSummaryAsync(t);
        return (true, 200, null, $"Đã thêm người theo dõi '{name}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveFollowerAsync(string ticketId, int followerId)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return (false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");
        var f = await db.EtTicketFollowers.FirstOrDefaultAsync(x => x.TicketID == t.TicketID && x.Id == followerId);
        if (f == null)
            return (false, 404, EtTicketErr.InvalidAgentCode, "Không tìm thấy người theo dõi.");
        db.EtTicketFollowers.Remove(f);
        await db.SaveChangesAsync();
        await SyncFollowerSummaryAsync(t);
        return (true, 200, null, "Đã gỡ người theo dõi.");
    }

    private static void ApplyFollowerSummary(EtTicket t, IEnumerable<EtTicketFollower> followers)
    {
        var all = followers.ToList();
        t.ListFollowerAgentCode = string.Join(",", all.Select(x => x.AgentCode).Distinct());
        t.ListFollowerAgentName = string.Join(", ", all.Select(x => string.IsNullOrWhiteSpace(x.AgentName) ? x.AgentCode : x.AgentName).Distinct());
        var orgs = all.Where(x => x.FollowType == EtTicketConst.FOLLOW_ORG).Select(x => x.AgentCode).Distinct().ToList();
        var depts = all.Where(x => x.FollowType == EtTicketConst.FOLLOW_DEPT).Select(x => x.AgentCode).Distinct().ToList();
        t.ListOrgFollow = orgs.Count > 0 ? string.Join(",", orgs) : null;
        t.QtyOrgFollow = orgs.Count;
        t.ListDepartmentFollow = depts.Count > 0 ? string.Join(",", depts) : null;
        t.QtyDepartmentFollow = depts.Count;
    }

    private async Task SyncFollowerSummaryAsync(EtTicket t)
    {
        var all = await db.EtTicketFollowers.AsNoTracking().Where(f => f.TicketID == t.TicketID).ToListAsync();
        ApplyFollowerSummary(t, all);
        await db.SaveChangesAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketAttachFile? Data)> AddAttachFileAsync(
        string ticketId, EtTicketAttachFile file, string currentUser)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return (false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.", null);
        if (string.IsNullOrWhiteSpace(file.FileName))
            return (false, 400, EtTicketErr.InvalidInput, "Cần tên tệp đính kèm (FileName).", null);

        var maxIdx = await db.EtTicketAttachFiles.Where(a => a.TicketID == t.TicketID).Select(a => (int?)a.Idx).MaxAsync() ?? 0;
        var nowStr = NowStr();
        file.TicketID = t.TicketID;
        file.Idx = maxIdx + 1;
        file.FileName = file.FileName.Trim();
        file.FilePath = string.IsNullOrWhiteSpace(file.FilePath) ? $"/uploads/eticket/{file.FileName}" : file.FilePath.Trim();
        file.UploadDTimeUTC = nowStr;
        file.UploadBy = currentUser;
        file.LogLUDTimeUTC = nowStr;
        file.LogLUBy = currentUser;

        db.EtTicketAttachFiles.Add(file);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã đính kèm tệp '{file.FileName}'.", file);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveAttachFileAsync(string ticketId, int fileId)
    {
        var fl = await db.EtTicketAttachFiles.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim() && x.Id == fileId);
        if (fl == null) return (false, 404, EtTicketErr.InvalidInput, "Không tìm thấy tệp đính kèm.");
        db.EtTicketAttachFiles.Remove(fl);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã xóa tệp đính kèm.");
    }

    /// <summary>Port 1:1 RQ_ET_Ticket_UpdateCustomer (RQ_ET_Ticket.cs:35-40 + Error.idN.SkyCS.Master.cs:948).</summary>
    public async Task<EtTicketResult> UpdateCustomerAsync(string ticketId, EtTicketCustomer cust, string currentUser)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return new(false, 404, EtTicketErr.ET_Ticket_CheckDB_TicketIDNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");

        if (t.TicketStatus is EtTicketConst.STATUS_CLOSED or EtTicketConst.STATUS_CANCEL)
            return new(false, 400, EtTicketErr.ET_Ticket_UpdateCustomer_InvalidTicketStatus,
                $"Phiếu '{ticketId}' đã ở trạng thái {t.TicketStatus}, không được cập nhật thông tin khách hàng.");

        var nowStr = NowStr();
        var existing = await db.EtTicketCustomers.FirstOrDefaultAsync(c => c.TicketID == t.TicketID);
        if (existing == null)
        {
            if (string.IsNullOrWhiteSpace(cust.CustomerName))
                return new(false, 400, EtTicketErr.CreateByEU_CustomerNameInvalid, "Tên khách hàng không được rỗng.");

            cust.TicketID = t.TicketID;
            if (string.IsNullOrWhiteSpace(cust.CustomerCodeSys)) cust.CustomerCodeSys = t.CustomerCodeSys;
            cust.CustomerName = cust.CustomerName.Trim();
            cust.CreateDTimeUTC = nowStr;
            cust.CreateBy = currentUser;
            cust.LogLUDTimeUTC = nowStr;
            cust.LogLUBy = currentUser;
            db.EtTicketCustomers.Add(cust);
            existing = cust;
        }
        else
        {
            if (cust.CustomerName != null && string.IsNullOrWhiteSpace(cust.CustomerName))
                return new(false, 400, EtTicketErr.CreateByEU_CustomerNameInvalid, "Tên khách hàng không được rỗng.");

            if (!string.IsNullOrWhiteSpace(cust.CustomerCodeSys)) existing.CustomerCodeSys = cust.CustomerCodeSys.Trim();
            if (cust.CustomerCode != null) existing.CustomerCode = cust.CustomerCode;
            if (!string.IsNullOrWhiteSpace(cust.CustomerName)) existing.CustomerName = cust.CustomerName.Trim();
            if (cust.CustomerPhoneNo != null) existing.CustomerPhoneNo = cust.CustomerPhoneNo;
            if (cust.CustomerEmail != null) existing.CustomerEmail = cust.CustomerEmail;
            if (cust.ZaloUserFollowerId != null) existing.ZaloUserFollowerId = cust.ZaloUserFollowerId;
            if (cust.ZaloUserID != null) existing.ZaloUserID = cust.ZaloUserID;
            if (cust.CustomerAvatarPath != null) existing.CustomerAvatarPath = cust.CustomerAvatarPath;
            if (cust.PartnerType != null) existing.PartnerType = cust.PartnerType;
            if (cust.CustomerType != null) existing.CustomerType = cust.CustomerType;
            if (cust.CustomerGender != null) existing.CustomerGender = cust.CustomerGender;
            if (cust.CustomerDateOfBirth != null) existing.CustomerDateOfBirth = cust.CustomerDateOfBirth;
            if (cust.CustomerPosition != null) existing.CustomerPosition = cust.CustomerPosition;
            if (cust.CustomerCompany != null) existing.CustomerCompany = cust.CustomerCompany;
            if (cust.CustomerGrpCode != null) existing.CustomerGrpCode = cust.CustomerGrpCode;
            if (cust.CustomerSourceCode != null) existing.CustomerSourceCode = cust.CustomerSourceCode;
            if (cust.NationCode != null) existing.NationCode = cust.NationCode;
            if (cust.ProvinceCode != null) existing.ProvinceCode = cust.ProvinceCode;
            if (cust.DistrictCode != null) existing.DistrictCode = cust.DistrictCode;
            if (cust.WardCode != null) existing.WardCode = cust.WardCode;
            if (cust.AreaCode != null) existing.AreaCode = cust.AreaCode;
            if (cust.CustomerAddress != null) existing.CustomerAddress = cust.CustomerAddress;
            if (cust.PostalCode != null) existing.PostalCode = cust.PostalCode;
            if (cust.CustomerCIFCode != null) existing.CustomerCIFCode = cust.CustomerCIFCode;
            if (cust.PhoneNoUseService != null) existing.PhoneNoUseService = cust.PhoneNoUseService;
            if (cust.IdentityPaper != null) existing.IdentityPaper = cust.IdentityPaper;
            if (cust.IdentityPaperDate != null) existing.IdentityPaperDate = cust.IdentityPaperDate;
            if (cust.AccountNumber != null) existing.AccountNumber = cust.AccountNumber;
            if (cust.MST != null) existing.MST = cust.MST;
            if (cust.Remark != null) existing.Remark = cust.Remark;
            existing.LogLUDTimeUTC = nowStr;
            existing.LogLUBy = currentUser;
        }

        // Đồng bộ snapshot trên ET_Ticket
        t.CustomerCodeSys = existing.CustomerCodeSys;
        t.CustomerCode = existing.CustomerCode;
        t.CustomerName = existing.CustomerName;
        t.CustomerPhoneNo = existing.CustomerPhoneNo;
        t.CustomerEmail = existing.CustomerEmail;
        t.CustomerCIFCode = existing.CustomerCIFCode;
        t.ZaloUserFollowerId = existing.ZaloUserFollowerId;
        t.PhoneNoUseService = existing.PhoneNoUseService;
        t.CustomerDateOfBirth = existing.CustomerDateOfBirth;
        t.IdentityPaper = existing.IdentityPaper;
        t.IdentityPaperDate = existing.IdentityPaperDate;
        t.AccountNumber = existing.AccountNumber;
        t.LUDTimeUTC = nowStr;
        t.LUBy = currentUser;
        t.LogLUDTimeUTC = nowStr;
        t.LogLUBy = currentUser;

        await db.SaveChangesAsync();
        await HydrateChildrenAsync(t);
        return new(true, 200, null, "Đã cập nhật thông tin khách hàng trên eTicket.", t);
    }

    /// <summary>Port 1:1 RQ_ET_Ticket_Merge (RQ_ET_Ticket.cs:22-26) — gộp nhiều eTicket về 1 phiếu đích.</summary>
    public async Task<EtTicketResult> MergeAsync(string targetTicketId, List<string> sourceTicketIds, string currentUser)
    {
        var target = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == targetTicketId.Trim());
        if (target == null)
            return new(false, 404, EtTicketErr.ET_Ticket_Merge_InvalidTicketID, $"Không tìm thấy phiếu đích '{targetTicketId}'.");

        if (target.TicketStatus is EtTicketConst.STATUS_CLOSED or EtTicketConst.STATUS_CANCEL)
            return new(false, 400, EtTicketErr.ET_Ticket_Merge_InvalidTicketStatus, $"Phiếu đích '{target.TicketID}' đang ở trạng thái {target.TicketStatus}, không thể gộp.");

        var srcs = (sourceTicketIds ?? []).Select(s => s.Trim()).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
        if (srcs.Count == 0 || srcs.Contains(target.TicketID, StringComparer.OrdinalIgnoreCase))
            return new(false, 400, EtTicketErr.ET_Ticket_Merge_InvalidTicketID, "Danh sách phiếu cần gộp không hợp lệ (trống hoặc trùng phiếu đích).");

        var srcTickets = await db.EtTickets.Where(x => srcs.Contains(x.TicketID)).ToListAsync();
        if (srcTickets.Count != srcs.Count)
            return new(false, 400, EtTicketErr.ET_Ticket_Merge_InvalidTicketID, "Có phiếu nguồn không tồn tại trong hệ thống.");

        if (srcTickets.Any(s => s.TicketStatus is EtTicketConst.STATUS_CLOSED or EtTicketConst.STATUS_CANCEL))
            return new(false, 400, EtTicketErr.ET_Ticket_Merge_InvalidTicketStatus, "Không thể gộp phiếu nguồn đã CLOSED hoặc CANCEL.");

        if (srcTickets.Any(s => !string.Equals(s.CustomerCodeSys, target.CustomerCodeSys, StringComparison.OrdinalIgnoreCase)))
            return new(false, 400, EtTicketErr.ET_Ticket_Merge_InvalidCustomerCodeSysMerge, "Chỉ được phép gộp các phiếu cùng khách hàng (CustomerCodeSys).");

        var nowStr = NowStr();
        int movedMsgs = 0, movedFiles = 0;
        var existingFollowers = (await db.EtTicketFollowers.Where(f => f.TicketID == target.TicketID).Select(f => f.AgentCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var src in srcTickets)
        {
            var msgs = await db.EtTicketMessages.Where(m => m.TicketID == src.TicketID).ToListAsync();
            foreach (var m in msgs) { m.TicketID = target.TicketID; movedMsgs++; }

            var files = await db.EtTicketAttachFiles.Where(a => a.TicketID == src.TicketID).OrderBy(a => a.Idx).ThenBy(a => a.Id).ToListAsync();
            foreach (var fl in files) { fl.TicketID = target.TicketID; fl.LogLUDTimeUTC = nowStr; fl.LogLUBy = currentUser; movedFiles++; }

            var flws = await db.EtTicketFollowers.Where(f => f.TicketID == src.TicketID).ToListAsync();
            foreach (var flw in flws)
            {
                if (existingFollowers.Add(flw.AgentCode)) flw.TicketID = target.TicketID;
                else db.EtTicketFollowers.Remove(flw);
            }

            src.TicketStatus = EtTicketConst.STATUS_CLOSED;
            src.CloseDTimeUTC = nowStr;
            src.CloseBy = currentUser;
            src.Description = $"Đã gộp vào phiếu {target.TicketID}";
            src.MsgDTime = nowStr;
            src.LUDTimeUTC = nowStr;
            src.LUBy = currentUser;
            src.LogLUDTimeUTC = nowStr;
            src.LogLUBy = currentUser;
        }

        // Đánh lại Idx cho toàn bộ tệp đính kèm trên phiếu đích
        await db.SaveChangesAsync();
        var allTargetFiles = await db.EtTicketAttachFiles.Where(a => a.TicketID == target.TicketID).OrderBy(a => a.Id).ToListAsync();
        for (int i = 0; i < allTargetFiles.Count; i++)
            allTargetFiles[i].Idx = i + 1;

        var mergeDesc = $"Đã gộp {srcTickets.Count} phiếu ({string.Join(", ", srcs)}): chuyển {movedMsgs} tin nhắn, {movedFiles} tệp đính kèm.";
        db.EtTicketMessages.Add(new EtTicketMessage
        {
            TicketID = target.TicketID,
            ConvMessageType = EtTicketConst.MSG_SYSTEM,
            ChannelId = "SYSTEM",
            ObjectSenderId = currentUser,
            AgentName = currentUser,
            Description = $"Gộp từ {string.Join(", ", srcs)}",
            Detail = mergeDesc,
            IsIncoming = false,
            Status = "SENT",
            MsgDTime = nowStr,
            CreateDTimeUTC = nowStr,
            CreateBy = currentUser,
            LogLUDTimeUTC = nowStr,
            LogLUBy = currentUser
        });
        target.Description = mergeDesc;
        target.MsgDTime = nowStr;
        target.LUDTimeUTC = nowStr;
        target.LUBy = currentUser;
        target.LogLUDTimeUTC = nowStr;
        target.LogLUBy = currentUser;

        await db.SaveChangesAsync();
        await SyncFollowerSummaryAsync(target);
        await HydrateChildrenAsync(target);
        return new(true, 200, null, $"Đã gộp {srcTickets.Count} phiếu vào {target.TicketID}.", target);
    }

    /// <summary>Port 1:1 RQ_ET_Ticket_Split (RQ_ET_Ticket.cs:28-33) — tách tin nhắn thành eTicket mới.</summary>
    public async Task<EtTicketResult> SplitAsync(string rootTicketId, List<int> messageIds, string? newTicketName, string currentUser)
    {
        var root = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == rootTicketId.Trim());
        if (root == null)
            return new(false, 404, EtTicketErr.ET_Ticket_Split_InvalidTicketIDRoot, $"Không tìm thấy phiếu gốc '{rootTicketId}'.");

        if (root.TicketStatus is EtTicketConst.STATUS_CLOSED or EtTicketConst.STATUS_CANCEL)
            return new(false, 400, EtTicketErr.ET_Ticket_Split_InvalidTicketStatus, $"Phiếu gốc '{root.TicketID}' đang ở trạng thái {root.TicketStatus}, không thể tách.");

        var ids = (messageIds ?? []).Distinct().ToList();
        if (ids.Count == 0)
            return new(false, 400, EtTicketErr.ET_Ticket_Split_Input_ET_TicketMessageTblNotFound, "Cần chọn ít nhất 1 tin nhắn để tách phiếu.");

        var msgs = await db.EtTicketMessages.Where(m => m.TicketID == root.TicketID && ids.Contains(m.Id)).ToListAsync();
        if (msgs.Count == 0)
            return new(false, 400, EtTicketErr.ET_Ticket_Split_Input_ET_TicketMessageTblNotFound, "Không tìm thấy tin nhắn hợp lệ thuộc phiếu gốc.");

        var splitTitle = string.IsNullOrWhiteSpace(newTicketName) ? $"[Tách từ {root.TicketID}] {root.TicketName}" : newTicketName.Trim();
        var child = new EtTicket
        {
            ETScrTplCodeSys = root.ETScrTplCodeSys,
            ScrTplCreateCodeSys = root.ScrTplCreateCodeSys,
            ScrTplDetailCodeSys = root.ScrTplDetailCodeSys,
            ProcessCode = root.ProcessCode,
            ProcessType = root.ProcessType,
            TicketName = splitTitle,
            TicketDetail = msgs[0].Detail,
            TicketType = root.TicketType,
            TicketCustomType = root.TicketCustomType,
            TicketPriority = root.TicketPriority,
            TicketSource = root.TicketSource,
            ReceptionChannel = root.ReceptionChannel,
            ContactChannel = root.ContactChannel,
            TicketJsonInfo = root.TicketJsonInfo,
            RemindWork = root.RemindWork,
            RemindDTimeUTC = root.RemindDTimeUTC,
            CustomerCodeSys = root.CustomerCodeSys,
            CustomerCode = root.CustomerCode,
            CustomerName = root.CustomerName,
            CustomerPhoneNo = root.CustomerPhoneNo,
            CustomerEmail = root.CustomerEmail,
            CustomerCIFCode = root.CustomerCIFCode,
            ZaloUserFollowerId = root.ZaloUserFollowerId,
            TicketPhoneNo = root.TicketPhoneNo,
            PhoneNoUseService = root.PhoneNoUseService,
            CustomerDateOfBirth = root.CustomerDateOfBirth,
            IdentityPaper = root.IdentityPaper,
            IdentityPaperDate = root.IdentityPaperDate,
            AccountNumber = root.AccountNumber,
            DepartmentCode = root.DepartmentCode,
            DepartmentName = root.DepartmentName,
            AgentCode = root.AgentCode,
            AgentName = root.AgentName,
            SLAID = root.SLAID,
            TicketDeadline = root.TicketDeadline,
            Tags = root.Tags
        };

        var rootCust = await db.EtTicketCustomers.FirstOrDefaultAsync(c => c.TicketID == root.TicketID);
        EtTicketCustomer? childCust = rootCust == null ? null : new EtTicketCustomer
        {
            CustomerCodeSys = rootCust.CustomerCodeSys,
            CustomerCode = rootCust.CustomerCode,
            CustomerName = rootCust.CustomerName,
            CustomerPhoneNo = rootCust.CustomerPhoneNo,
            CustomerEmail = rootCust.CustomerEmail,
            ZaloUserFollowerId = rootCust.ZaloUserFollowerId,
            ZaloUserID = rootCust.ZaloUserID,
            CustomerAvatarPath = rootCust.CustomerAvatarPath,
            PartnerType = rootCust.PartnerType,
            CustomerType = rootCust.CustomerType,
            CustomerGender = rootCust.CustomerGender,
            CustomerDateOfBirth = rootCust.CustomerDateOfBirth,
            CustomerPosition = rootCust.CustomerPosition,
            CustomerCompany = rootCust.CustomerCompany,
            CustomerGrpCode = rootCust.CustomerGrpCode,
            CustomerSourceCode = rootCust.CustomerSourceCode,
            NationCode = rootCust.NationCode,
            ProvinceCode = rootCust.ProvinceCode,
            DistrictCode = rootCust.DistrictCode,
            WardCode = rootCust.WardCode,
            AreaCode = rootCust.AreaCode,
            CustomerAddress = rootCust.CustomerAddress,
            PostalCode = rootCust.PostalCode,
            CustomerCIFCode = rootCust.CustomerCIFCode,
            PhoneNoUseService = rootCust.PhoneNoUseService,
            IdentityPaper = rootCust.IdentityPaper,
            IdentityPaperDate = rootCust.IdentityPaperDate,
            AccountNumber = rootCust.AccountNumber,
            MST = rootCust.MST,
            FlagActive = rootCust.FlagActive,
            Remark = rootCust.Remark
        };

        var rootFollowers = await db.EtTicketFollowers.Where(f => f.TicketID == root.TicketID)
            .Select(f => new EtTicketFollower { AgentCode = f.AgentCode, AgentName = f.AgentName, FollowType = f.FollowType })
            .ToListAsync();
        var created = await CreateAsync(child, rootFollowers, null, childCust, currentUser);
        if (!created.Ok || created.Data == null) return created;

        var newId = created.Data.TicketID;
        var nowStr = NowStr();
        var msgIdSet = msgs.Select(m => m.Id).ToHashSet();
        foreach (var m in msgs)
        {
            m.TicketID = newId;
            m.LogLUDTimeUTC = nowStr;
            m.LogLUBy = currentUser;
        }

        // Chuyển các tệp đính kèm gắn với MessageAutoId của các tin nhắn được tách
        var linkedFiles = await db.EtTicketAttachFiles
            .Where(a => a.TicketID == root.TicketID && a.MessageAutoId.HasValue && msgIdSet.Contains(a.MessageAutoId.Value))
            .OrderBy(a => a.Idx).ThenBy(a => a.Id)
            .ToListAsync();
        int newFileIdx = 1;
        foreach (var fl in linkedFiles)
        {
            fl.TicketID = newId;
            fl.Idx = newFileIdx++;
            fl.LogLUDTimeUTC = nowStr;
            fl.LogLUBy = currentUser;
        }

        var splitDesc = $"Đã tách {msgs.Count} tin nhắn sang phiếu mới {newId}.";
        db.EtTicketMessages.Add(new EtTicketMessage
        {
            TicketID = root.TicketID,
            ConvMessageType = EtTicketConst.MSG_SYSTEM,
            ChannelId = "SYSTEM",
            ObjectSenderId = currentUser,
            AgentName = currentUser,
            Description = $"Đã tách sang {newId}",
            Detail = splitDesc,
            IsIncoming = false,
            Status = "SENT",
            MsgDTime = nowStr,
            CreateDTimeUTC = nowStr,
            CreateBy = currentUser,
            LogLUDTimeUTC = nowStr,
            LogLUBy = currentUser
        });
        root.Description = splitDesc;
        root.MsgDTime = nowStr;
        root.LUDTimeUTC = nowStr;
        root.LUBy = currentUser;
        root.LogLUDTimeUTC = nowStr;
        root.LogLUBy = currentUser;

        await db.SaveChangesAsync();

        // Đánh lại Idx cho tệp còn lại trên phiếu gốc
        var remainRootFiles = await db.EtTicketAttachFiles.Where(a => a.TicketID == root.TicketID).OrderBy(a => a.Idx).ThenBy(a => a.Id).ToListAsync();
        for (int i = 0; i < remainRootFiles.Count; i++)
            remainRootFiles[i].Idx = i + 1;
        await db.SaveChangesAsync();

        await HydrateChildrenAsync(created.Data);
        return new(true, 200, null, splitDesc, created.Data);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAsync(string ticketId, bool force = false)
    {
        var t = await db.EtTickets.FirstOrDefaultAsync(x => x.TicketID == ticketId.Trim());
        if (t == null)
            return (false, 404, EtTicketErr.TicketNotFound, $"Không tìm thấy phiếu eTicket '{ticketId}'.");

        if (t.TicketStatus == EtTicketConst.STATUS_CLOSED && !force)
            return (false, 400, EtTicketErr.DeleteClosedBlocked, $"Phiếu '{t.TicketID}' đã CLOSED, không cho xóa (trừ khi force=true).");

        var msgs = await db.EtTicketMessages.Where(x => x.TicketID == t.TicketID).ToListAsync();
        var flws = await db.EtTicketFollowers.Where(x => x.TicketID == t.TicketID).ToListAsync();
        var files = await db.EtTicketAttachFiles.Where(x => x.TicketID == t.TicketID).ToListAsync();
        var custs = await db.EtTicketCustomers.Where(x => x.TicketID == t.TicketID).ToListAsync();

        db.EtTicketMessages.RemoveRange(msgs);
        db.EtTicketFollowers.RemoveRange(flws);
        db.EtTicketAttachFiles.RemoveRange(files);
        db.EtTicketCustomers.RemoveRange(custs);
        db.EtTickets.Remove(t);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa phiếu eTicket {t.TicketID}.");
    }

    public async Task<EtTicketSummary> SummaryAsync()
    {
        var all = await db.EtTickets.AsNoTracking().ToListAsync();
        return new EtTicketSummary(
            all.Count,
            all.Count(x => x.TicketStatus is EtTicketConst.STATUS_OPEN or EtTicketConst.STATUS_NEW),
            all.Count(x => x.TicketStatus == EtTicketConst.STATUS_PROCESSING),
            all.Count(x => x.TicketStatus == EtTicketConst.STATUS_SOLVED),
            all.Count(x => x.TicketStatus == EtTicketConst.STATUS_CLOSED),
            all.Count(x => x.FlagOutOfDate),
            all.Count(x => x.FlagNotRespondingSLA),
            all.GroupBy(x => x.TicketStatus).ToDictionary(g => g.Key, g => g.Count()),
            all.GroupBy(x => x.TicketPriority).ToDictionary(g => g.Key, g => g.Count()),
            all.GroupBy(x => string.IsNullOrWhiteSpace(x.DepartmentCode) ? "(trống)" : x.DepartmentCode).ToDictionary(g => g.Key, g => g.Count()),
            all.GroupBy(x => string.IsNullOrWhiteSpace(x.AgentName) ? x.AgentCode : x.AgentName!).ToDictionary(g => g.Key, g => g.Count())
        );
    }
}
