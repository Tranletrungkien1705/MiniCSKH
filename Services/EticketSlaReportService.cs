using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public interface IEticketSlaReportService
{
    Task<List<RptEtTicketSynthesis>> ListSynthesesAsync(string? periodLabel = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketSynthesis? Data)> CreateSynthesisAsync(RptEtTicketSynthesis model);

    Task<(List<RptEtTicketVolatility> Items, int Total, int Page, int PageSize)> SearchVolatilityAsync(string? ticketId = null, string? ticketStatus = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketVolatility? Data)> CreateVolatilityAsync(RptEtTicketVolatility model);

    Task<List<RptEtTicketProcessingOverdue>> ListProcessingOverduesAsync(string? ticketType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketProcessingOverdue? Data)> CreateProcessingOverdueAsync(RptEtTicketProcessingOverdue model);

    Task<List<RptEtTicketKpiAgent>> ListKpiAgentsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketKpiAgent? Data)> CreateKpiAgentAsync(RptEtTicketKpiAgent model);

    Task<List<RptEtTicketKpiSla>> ListKpiSlasAsync(string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketKpiSla? Data)> CreateKpiSlaAsync(RptEtTicketKpiSla model);

    Task<List<RptEtTicketSlaByOrg>> ListSlaByOrgsAsync(string? srcOrgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketSlaByOrg? Data)> CreateSlaByOrgAsync(RptEtTicketSlaByOrg model);

    Task<List<RptEtTicketCustomType>> ListCustomTypesAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketCustomType? Data)> CreateCustomTypeAsync(RptEtTicketCustomType model);

    Task<List<RptEtByTicketTypeHo>> ListByTypeHosAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtByTicketTypeHo? Data)> CreateByTypeHoAsync(RptEtByTicketTypeHo model);

    Task<List<RptTicketReceptionStatus>> ListReceptionStatusesAsync(string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptTicketReceptionStatus? Data)> CreateReceptionStatusAsync(RptTicketReceptionStatus model);

    Task<List<RptCriteriaEticketOrgNotRelateTk>> ListOrgNotRelatesAsync(string? periodType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaEticketOrgNotRelateTk? Data)> CreateOrgNotRelateAsync(RptCriteriaEticketOrgNotRelateTk model);

    Task<List<RptCriteriaEticketOrgViolated>> ListOrgViolatedsAsync(string? periodType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaEticketOrgViolated? Data)> CreateOrgViolatedAsync(RptCriteriaEticketOrgViolated model);

    Task<List<RptCriteriaCreditFundCall>> ListCreditFundCallsAsync(string? periodType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundCall? Data)> CreateCreditFundCallAsync(RptCriteriaCreditFundCall model);

    Task<List<RptCriteriaCreditFundEticket>> ListCreditFundEticketsAsync(string? periodType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundEticket? Data)> CreateCreditFundEticketAsync(RptCriteriaCreditFundEticket model);
}

public class EticketSlaReportService(AppDbContext db) : IEticketSlaReportService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    public async Task<List<RptEtTicketSynthesis>> ListSynthesesAsync(string? periodLabel = null)
    {
        var q = db.RptEtTicketSyntheses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(periodLabel)) { var p = periodLabel.Trim(); q = q.Where(x => x.PeriodLabel == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketSynthesis? Data)> CreateSynthesisAsync(RptEtTicketSynthesis model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PeriodLabel))
            return (false, 400, EticketSlaReportErr.Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCFrom, "PeriodLabel bắt buộc.", null);
        model.PeriodLabel = model.PeriodLabel.Trim();
        db.RptEtTicketSyntheses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_ET_Ticket_Synthesis '{model.PeriodLabel}'.", model);
    }

    public async Task<(List<RptEtTicketVolatility> Items, int Total, int Page, int PageSize)> SearchVolatilityAsync(string? ticketId = null, string? ticketStatus = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.RptEtTicketVolatilities.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var id = ticketId.Trim(); q = q.Where(x => x.TicketID == id); }
        if (!string.IsNullOrWhiteSpace(ticketStatus)) { var st = ticketStatus.Trim(); q = q.Where(x => x.TicketStatus == st); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.TicketID, pat, "\\") || (x.TicketName != null && EF.Functions.Like(x.TicketName, pat, "\\")) || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketVolatility? Data)> CreateVolatilityAsync(RptEtTicketVolatility model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EticketSlaReportErr.Rpt_ET_Ticket_Volatility_InvalidCreateDTimeUTCFrom, "TicketID bắt buộc.", null);
        model.TicketID = model.TicketID.Trim();
        db.RptEtTicketVolatilities.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu biến động eTicket '{model.TicketID}'.", model);
    }

    public async Task<List<RptEtTicketProcessingOverdue>> ListProcessingOverduesAsync(string? ticketType = null)
    {
        var q = db.RptEtTicketProcessingOverdues.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketType)) { var t = ticketType.Trim(); q = q.Where(x => x.TicketType == t); }
        return await q.OrderByDescending(x => x.QtyTicket).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketProcessingOverdue? Data)> CreateProcessingOverdueAsync(RptEtTicketProcessingOverdue model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketType))
            return (false, 400, EticketSlaReportErr.Rpt_ETTicketKPI_SLA, "TicketType bắt buộc.", null);
        model.TicketType = model.TicketType.Trim();
        db.RptEtTicketProcessingOverdues.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_ET_Ticket_ProcessingOverdue '{model.TicketType}'.", model);
    }

    public async Task<List<RptEtTicketKpiAgent>> ListKpiAgentsAsync() =>
        await db.RptEtTicketKpiAgents.OrderBy(x => x.Idx).ThenBy(x => x.Id).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketKpiAgent? Data)> CreateKpiAgentAsync(RptEtTicketKpiAgent model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.AgentName))
            return (false, 400, EticketSlaReportErr.Rpt_ETTicketKPI_SLA, "AgentName bắt buộc.", null);
        model.AgentName = model.AgentName.Trim();
        db.RptEtTicketKpiAgents.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu KPI Agent '{model.AgentName}'.", model);
    }

    public async Task<List<RptEtTicketKpiSla>> ListKpiSlasAsync(string? ticketId = null)
    {
        var q = db.RptEtTicketKpiSlas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderBy(x => x.Idx).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketKpiSla? Data)> CreateKpiSlaAsync(RptEtTicketKpiSla model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EticketSlaReportErr.Rpt_ETTicketKPI_SLA, "TicketID bắt buộc.", null);
        model.TicketID = model.TicketID.Trim();
        db.RptEtTicketKpiSlas.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu vi phạm SLA '{model.TicketID}'.", model);
    }

    public async Task<List<RptEtTicketSlaByOrg>> ListSlaByOrgsAsync(string? srcOrgId = null)
    {
        var q = db.RptEtTicketSlaByOrgs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        return await q.OrderByDescending(x => x.QtyETReception).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketSlaByOrg? Data)> CreateSlaByOrgAsync(RptEtTicketSlaByOrg model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID) || string.IsNullOrWhiteSpace(model.OrgName))
            return (false, 400, EticketSlaReportErr.Rpt_ET_TicketSLA_ByOrg, "SrcOrgID và OrgName bắt buộc.", null);
        model.SrcOrgID = model.SrcOrgID.Trim();
        model.OrgName = model.OrgName.Trim();
        db.RptEtTicketSlaByOrgs.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu SLA đơn vị '{model.SrcOrgID}'.", model);
    }

    public async Task<List<RptEtTicketCustomType>> ListCustomTypesAsync() =>
        await db.RptEtTicketCustomTypes.OrderBy(x => x.Idx).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketCustomType? Data)> CreateCustomTypeAsync(RptEtTicketCustomType model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketCustomType))
            return (false, 400, EticketSlaReportErr.Rpt_ETTicketKPI_SLA, "TicketCustomType bắt buộc.", null);
        model.TicketCustomType = model.TicketCustomType.Trim();
        db.RptEtTicketCustomTypes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_ET_Ticket_CustomType '{model.TicketCustomType}'.", model);
    }

    public async Task<List<RptEtByTicketTypeHo>> ListByTypeHosAsync() =>
        await db.RptEtByTicketTypeHos.OrderByDescending(x => x.QtyTKTotal).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtByTicketTypeHo? Data)> CreateByTypeHoAsync(RptEtByTicketTypeHo model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketTypeHO))
            return (false, 400, EticketSlaReportErr.Rpt_ETTicketKPI_SLA, "TicketTypeHO bắt buộc.", null);
        model.TicketTypeHO = model.TicketTypeHO.Trim();
        db.RptEtByTicketTypeHos.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_ETByTicketTypeHO '{model.TicketTypeHO}'.", model);
    }

    public async Task<List<RptTicketReceptionStatus>> ListReceptionStatusesAsync(string? ticketId = null)
    {
        var q = db.RptTicketReceptionStatuses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptTicketReceptionStatus? Data)> CreateReceptionStatusAsync(RptTicketReceptionStatus model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EticketSlaReportErr.Rpt_TicketReceptionStatus, "TicketID bắt buộc.", null);
        model.TicketID = model.TicketID.Trim();
        db.RptTicketReceptionStatuses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu tình hình tiếp nhận '{model.TicketID}'.", model);
    }

    public async Task<List<RptCriteriaEticketOrgNotRelateTk>> ListOrgNotRelatesAsync(string? periodType = null)
    {
        var q = db.RptCriteriaEticketOrgNotRelateTks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(periodType)) { var p = periodType.Trim(); q = q.Where(x => x.PeriodType == p); }
        return await q.OrderBy(x => x.SrcOrgID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaEticketOrgNotRelateTk? Data)> CreateOrgNotRelateAsync(RptCriteriaEticketOrgNotRelateTk model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID))
            return (false, 400, EticketSlaReportErr.Rpt_CriteriaCreditFund, "SrcOrgID bắt buộc.", null);
        model.SrcOrgID = model.SrcOrgID.Trim();
        db.RptCriteriaEticketOrgNotRelateTks.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu '{model.SrcOrgID}'.", model);
    }

    public async Task<List<RptCriteriaEticketOrgViolated>> ListOrgViolatedsAsync(string? periodType = null)
    {
        var q = db.RptCriteriaEticketOrgViolateds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(periodType)) { var p = periodType.Trim(); q = q.Where(x => x.PeriodType == p); }
        return await q.OrderByDescending(x => x.QtyET).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaEticketOrgViolated? Data)> CreateOrgViolatedAsync(RptCriteriaEticketOrgViolated model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID))
            return (false, 400, EticketSlaReportErr.Rpt_CriteriaCreditFund, "SrcOrgID bắt buộc.", null);
        model.SrcOrgID = model.SrcOrgID.Trim();
        db.RptCriteriaEticketOrgViolateds.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu '{model.SrcOrgID}'.", model);
    }

    public async Task<List<RptCriteriaCreditFundCall>> ListCreditFundCallsAsync(string? periodType = null)
    {
        var q = db.RptCriteriaCreditFundCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(periodType)) { var p = periodType.Trim(); q = q.Where(x => x.PeriodType == p); }
        return await q.OrderByDescending(x => x.Qty).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundCall? Data)> CreateCreditFundCallAsync(RptCriteriaCreditFundCall model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserName))
            return (false, 400, EticketSlaReportErr.Rpt_CriteriaCreditFund, "UserName bắt buộc.", null);
        model.UserName = model.UserName.Trim();
        db.RptCriteriaCreditFundCalls.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu QTD Call '{model.UserName}'.", model);
    }

    public async Task<List<RptCriteriaCreditFundEticket>> ListCreditFundEticketsAsync(string? periodType = null)
    {
        var q = db.RptCriteriaCreditFundEtickets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(periodType)) { var p = periodType.Trim(); q = q.Where(x => x.PeriodType == p); }
        return await q.OrderByDescending(x => x.Qty).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaCreditFundEticket? Data)> CreateCreditFundEticketAsync(RptCriteriaCreditFundEticket model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserName))
            return (false, 400, EticketSlaReportErr.Rpt_CriteriaCreditFund, "UserName bắt buộc.", null);
        model.UserName = model.UserName.Trim();
        db.RptCriteriaCreditFundEtickets.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu QTD eTicket '{model.UserName}'.", model);
    }
}
