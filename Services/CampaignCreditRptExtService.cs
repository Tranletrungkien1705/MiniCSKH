using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public interface ICampaignCreditRptExtService
{
    Task<List<RptCpnCampaignSummaryCampaignStatus>> ListCampaignSummaryStatusesAsync(string? campaignCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignSummaryCampaignStatus? Data)> CreateCampaignSummaryStatusAsync(RptCpnCampaignSummaryCampaignStatus model);

    Task<List<RptCriteriaCreditFundTicket>> ListCreditFundTicketsAsync(string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundTicket? Data)> CreateCreditFundTicketAsync(RptCriteriaCreditFundTicket model);

    Task<List<RptCriteriaCreditFundUser>> ListCreditFundUsersAsync(string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundUser? Data)> CreateCreditFundUserAsync(RptCriteriaCreditFundUser model);

    Task<(List<RptMissedCall> Items, int Total, int Page, int PageSize)> SearchMissedCallsAsync(string? agentCode = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptMissedCall? Data)> CreateMissedCallAsync(RptMissedCall model);

    Task<List<RptTicketTypeSynthesis>> ListTicketTypeSynthesesAsync(string? ticketType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptTicketTypeSynthesis? Data)> CreateTicketTypeSynthesisAsync(RptTicketTypeSynthesis model);
}

public class CampaignCreditRptExtService(AppDbContext db) : ICampaignCreditRptExtService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    public async Task<List<RptCpnCampaignSummaryCampaignStatus>> ListCampaignSummaryStatusesAsync(string? campaignCode = null)
    {
        var q = db.RptCpnCampaignSummaryCampaignStatuses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var c = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == c); }
        return await q.OrderBy(x => x.CampaignCode).ThenBy(x => x.CampaignCustomerStatus).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignSummaryCampaignStatus? Data)> CreateCampaignSummaryStatusAsync(RptCpnCampaignSummaryCampaignStatus model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode) || string.IsNullOrWhiteSpace(model.CampaignCustomerStatus))
            return (false, 400, CampaignCreditRptExtErr.Rpt_Cpn_SurveyTicketResult, "CampaignCode và CampaignCustomerStatus bắt buộc.", null);
        model.Id = 0;
        model.CampaignCode = model.CampaignCode.Trim();
        model.CampaignCustomerStatus = model.CampaignCustomerStatus.Trim();
        db.RptCpnCampaignSummaryCampaignStatuses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_Cpn_CampaignSummaryCampaignStatus '{model.CampaignCode}/{model.CampaignCustomerStatus}'.", model);
    }

    public async Task<List<RptCriteriaCreditFundTicket>> ListCreditFundTicketsAsync(string? keyword = null)
    {
        var q = db.RptCriteriaCreditFundTickets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.UserName, pat, "\\"));
        }
        return await q.OrderByDescending(x => x.Qty).ThenBy(x => x.UserName).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundTicket? Data)> CreateCreditFundTicketAsync(RptCriteriaCreditFundTicket model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserName))
            return (false, 400, CampaignCreditRptExtErr.Rpt_CriteriaCreditFund, "UserName bắt buộc.", null);
        model.Id = 0;
        model.UserName = model.UserName.Trim();
        db.RptCriteriaCreditFundTickets.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_CriteriaCreditFund_Ticket '{model.UserName}'.", model);
    }

    public async Task<List<RptCriteriaCreditFundUser>> ListCreditFundUsersAsync(string? keyword = null)
    {
        var q = db.RptCriteriaCreditFundUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.UserName, pat, "\\"));
        }
        return await q.OrderBy(x => x.UserName).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundUser? Data)> CreateCreditFundUserAsync(RptCriteriaCreditFundUser model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserName))
            return (false, 400, CampaignCreditRptExtErr.Rpt_CriteriaCreditFund, "UserName bắt buộc.", null);
        model.Id = 0;
        model.UserName = model.UserName.Trim();
        db.RptCriteriaCreditFundUsers.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_CriteriaCreditFund_User '{model.UserName}'.", model);
    }

    public async Task<(List<RptMissedCall> Items, int Total, int Page, int PageSize)> SearchMissedCallsAsync(string? agentCode = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.RptMissedCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(agentCode)) { var a = agentCode.Trim(); q = q.Where(x => x.AgentCode == a); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.CallId, pat, "\\") || EF.Functions.Like(x.RemoteNumber, pat, "\\") || (x.AgentName != null && EF.Functions.Like(x.AgentName, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptMissedCall? Data)> CreateMissedCallAsync(RptMissedCall model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId) || string.IsNullOrWhiteSpace(model.RemoteNumber))
            return (false, 400, CampaignCreditRptExtErr.Rpt_CriteriaCreditFund_InvalidCreateDateFrom, "CallId và RemoteNumber bắt buộc.", null);
        model.Id = 0;
        model.CallId = model.CallId.Trim();
        model.RemoteNumber = model.RemoteNumber.Trim();
        db.RptMissedCalls.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi nhận RptMissedCalls '{model.CallId}'.", model);
    }

    public async Task<List<RptTicketTypeSynthesis>> ListTicketTypeSynthesesAsync(string? ticketType = null)
    {
        var q = db.RptTicketTypeSyntheses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketType)) { var t = ticketType.Trim(); q = q.Where(x => x.TicketType == t); }
        return await q.OrderByDescending(x => x.QtyTotal).ThenBy(x => x.TicketType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptTicketTypeSynthesis? Data)> CreateTicketTypeSynthesisAsync(RptTicketTypeSynthesis model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketType) || string.IsNullOrWhiteSpace(model.TicketTypeName))
            return (false, 400, CampaignCreditRptExtErr.Rpt_TicketType_Synthesis_InvalidCreateDTimeFrom, "TicketType và TicketTypeName bắt buộc.", null);
        model.Id = 0;
        model.TicketType = model.TicketType.Trim();
        model.TicketTypeName = model.TicketTypeName.Trim();
        db.RptTicketTypeSyntheses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu RptTicketTypeSynthesis '{model.TicketType}'.", model);
    }
}
