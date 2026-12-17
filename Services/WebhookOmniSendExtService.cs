using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EltsKbPostIndexUpdateReq(string? NetworkID = null, string? SrcOrgID = null, string? Title = null, string? CategoryCode = null, string? TagList = null, string? FlagActive = null, string? SyncStatus = null);

public interface IWebhookOmniSendExtService
{
    Task<List<WhCallSupplierLog>> ListWhCallLogsAsync(string? supplierCode = null, string? callId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, WhCallSupplierLog? Data)> RecordWhCallAsync(WhCallSupplierLog model);

    Task<List<WhMailSupplierLog>> ListWhMailLogsAsync(string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, WhMailSupplierLog? Data)> RecordWhMailAsync(WhMailSupplierLog model);

    Task<(List<EltsKbPostIndex> Items, int Total, int Page, int PageSize)> SearchEltsKbPostsAsync(string? categoryCode = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EltsKbPostIndex? Data)> SyncEltsKbPostAsync(EltsKbPostIndex model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EltsKbPostIndex? Data)> UpdateEltsKbPostAsync(string postCode, EltsKbPostIndexUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteEltsKbPostAsync(string postCode);

    Task<List<OmniSendLog>> ListOmniSendLogsAsync(string? sendType = null, string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OmniSendLog? Data)> SendOmniAsync(OmniSendLog model);
}

public class WebhookOmniSendExtService(AppDbContext db) : IWebhookOmniSendExtService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<WhCallSupplierLog>> ListWhCallLogsAsync(string? supplierCode = null, string? callId = null)
    {
        var q = db.WhCallSupplierLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(supplierCode)) { var s = supplierCode.Trim(); q = q.Where(x => x.SupplierCode == s); }
        if (!string.IsNullOrWhiteSpace(callId)) { var c = callId.Trim(); q = q.Where(x => x.CallId == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, WhCallSupplierLog? Data)> RecordWhCallAsync(WhCallSupplierLog model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId))
            return (false, 400, WebhookOmniSendExtErr.CallCenterQueueUpdate_InvalidInput, "CallId bắt buộc.", null);
        model.Id = 0;
        model.CallId = model.CallId.Trim();
        model.SyncDTimeUTC ??= NowStr();
        db.WhCallSupplierLogs.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã đồng bộ WHCallSupplier '{model.CallId}'.", model);
    }

    public async Task<List<WhMailSupplierLog>> ListWhMailLogsAsync(string? ticketId = null)
    {
        var q = db.WhMailSupplierLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, WhMailSupplierLog? Data)> RecordWhMailAsync(WhMailSupplierLog model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.MessageId) || string.IsNullOrWhiteSpace(model.FromEmail))
            return (false, 400, WebhookOmniSendExtErr.Email_BatchSendEmail_Send, "MessageId và FromEmail bắt buộc.", null);
        model.Id = 0;
        model.MessageId = model.MessageId.Trim();
        model.FromEmail = model.FromEmail.Trim();
        model.SyncDTimeUTC ??= NowStr();
        db.WhMailSupplierLogs.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã đồng bộ WHMailSupplier '{model.MessageId}'.", model);
    }

    public async Task<(List<EltsKbPostIndex> Items, int Total, int Page, int PageSize)> SearchEltsKbPostsAsync(string? categoryCode = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.EltsKbPostIndices.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(categoryCode)) { var c = categoryCode.Trim(); q = q.Where(x => x.CategoryCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.PostCode, pat, "\\") || EF.Functions.Like(x.Title, pat, "\\") || (x.TagList != null && EF.Functions.Like(x.TagList, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EltsKbPostIndex? Data)> SyncEltsKbPostAsync(EltsKbPostIndex model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PostCode) || string.IsNullOrWhiteSpace(model.Title))
            return (false, 400, WebhookOmniSendExtErr.ELTS_KB_Post_Search, "PostCode và Title bắt buộc.", null);
        var code = model.PostCode.Trim();
        var existing = await db.EltsKbPostIndices.FirstOrDefaultAsync(x => x.PostCode == code);
        if (existing != null)
        {
            existing.Title = model.Title.Trim();
            if (model.CategoryCode != null) existing.CategoryCode = model.CategoryCode.Trim();
            if (model.TagList != null) existing.TagList = model.TagList;
            existing.SyncStatus = "INDEXED";
            existing.LastSyncDTimeUTC = NowStr();
            await db.SaveChangesAsync();
            return (true, 200, null, $"Đã đồng bộ lại ELTS KB_Post '{code}'.", existing);
        }
        model.Id = 0;
        model.PostCode = code;
        model.Title = model.Title.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.SyncStatus = "INDEXED";
        model.LastSyncDTimeUTC = NowStr();
        db.EltsKbPostIndices.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lập chỉ mục ELTS KB_Post '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EltsKbPostIndex? Data)> UpdateEltsKbPostAsync(string postCode, EltsKbPostIndexUpdateReq req)
    {
        var code = postCode?.Trim() ?? "";
        var item = await db.EltsKbPostIndices.FirstOrDefaultAsync(x => x.PostCode == code);
        if (item == null) return (false, 404, WebhookOmniSendExtErr.ELTS_KB_Post_Get, $"Không tìm thấy PostCode '{code}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.Title != null) item.Title = req.Title.Trim();
        if (req.CategoryCode != null) item.CategoryCode = req.CategoryCode.Trim();
        if (req.TagList != null) item.TagList = req.TagList;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.SyncStatus != null) item.SyncStatus = req.SyncStatus.Trim();
        item.LastSyncDTimeUTC = NowStr();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ELTS KB_Post '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteEltsKbPostAsync(string postCode)
    {
        var code = postCode?.Trim() ?? "";
        var item = await db.EltsKbPostIndices.FirstOrDefaultAsync(x => x.PostCode == code);
        if (item == null) return (false, 404, WebhookOmniSendExtErr.ELTS_KB_Post_Get, $"Không tìm thấy PostCode '{code}'.");
        db.EltsKbPostIndices.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ELTS KB_Post '{code}'.");
    }

    public async Task<List<OmniSendLog>> ListOmniSendLogsAsync(string? sendType = null, string? ticketId = null)
    {
        var q = db.OmniSendLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(sendType)) { var s = sendType.Trim(); q = q.Where(x => x.SendType == s); }
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OmniSendLog? Data)> SendOmniAsync(OmniSendLog model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID) || string.IsNullOrWhiteSpace(model.Recipient))
        {
            var err = model?.SendType == "EMAIL" ? WebhookOmniSendExtErr.Email_BatchSendEmail_Send : WebhookOmniSendExtErr.Cpn_ZaloCampaignDtl_SendZaloZNS;
            return (false, 400, err, "TicketID và Recipient bắt buộc.", null);
        }
        model.Id = 0;
        model.SendType = string.IsNullOrWhiteSpace(model.SendType) ? "EMAIL" : model.SendType.Trim().ToUpperInvariant();
        model.TicketID = model.TicketID.Trim();
        model.Recipient = model.Recipient.Trim();
        model.Status = string.IsNullOrWhiteSpace(model.Status) ? "SENT" : model.Status.Trim();
        model.SendDTimeUTC ??= NowStr();
        db.OmniSendLogs.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gửi {model.SendType} cho '{model.Recipient}' (Ticket {model.TicketID}).", model);
    }
}
