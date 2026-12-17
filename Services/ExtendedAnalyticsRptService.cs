using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public interface IExtendedAnalyticsRptService
{
    Task<(List<RptEtTicketDetail> Items, int Total, int Page, int PageSize)> SearchTicketDetailsAsync(string? ticketStatus = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketDetail? Data)> CreateTicketDetailAsync(RptEtTicketDetail model);

    Task<List<RptEtTicketSendOrg>> ListSendOrgsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketSendOrg? Data)> CreateSendOrgAsync(RptEtTicketSendOrg model);

    Task<List<RptEticketRiskCoordinateOrg>> ListRiskCoordinatesAsync(string? ticketStatus = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEticketRiskCoordinateOrg? Data)> CreateRiskCoordinateAsync(RptEticketRiskCoordinateOrg model);

    Task<List<RptCallWithoutRecordFile>> ListCallsWithoutRecordAsync(string? agentCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallWithoutRecordFile? Data)> AddCallWithoutRecordAsync(RptCallWithoutRecordFile model);

    Task<List<RptCpnCampaignResultCtmFeedback>> ListCampaignFeedbacksAsync(string? campaignCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignResultCtmFeedback? Data)> CreateCampaignFeedbackAsync(RptCpnCampaignResultCtmFeedback model);

    Task<List<RptCpnCampaignSummaryResult>> ListCampaignSummaryResultsAsync(string? campaignCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignSummaryResult? Data)> CreateCampaignSummaryResultAsync(RptCpnCampaignSummaryResult model);

    Task<List<RptCpnSurveyTicketResult>> ListSurveyTicketResultsAsync(string? cpnSvTicketCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnSurveyTicketResult? Data)> CreateSurveyTicketResultAsync(RptCpnSurveyTicketResult model);

    Task<List<RptCriteriaEticket>> ListCriteriaEticketsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaEticket? Data)> CreateCriteriaEticketAsync(RptCriteriaEticket model);
}

public class ExtendedAnalyticsRptService(AppDbContext db) : IExtendedAnalyticsRptService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<(List<RptEtTicketDetail> Items, int Total, int Page, int PageSize)> SearchTicketDetailsAsync(string? ticketStatus = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.RptEtTicketDetails.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketStatus)) { var s = ticketStatus.Trim(); q = q.Where(x => x.TicketStatus == s); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.TicketID, pat, "\\") || EF.Functions.Like(x.TicketName, pat, "\\") || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketDetail? Data)> CreateTicketDetailAsync(RptEtTicketDetail model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID) || string.IsNullOrWhiteSpace(model.TicketName))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_ETTicketByOrg_InvalidInput, "TicketID và TicketName bắt buộc.", null);
        model.Id = 0;
        model.TicketID = model.TicketID.Trim();
        model.TicketName = model.TicketName.Trim();
        db.RptEtTicketDetails.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_ET_Ticket_Detail '{model.TicketID}'.", model);
    }

    public async Task<List<RptEtTicketSendOrg>> ListSendOrgsAsync() =>
        await db.RptEtTicketSendOrgs.OrderBy(x => x.Idx).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEtTicketSendOrg? Data)> CreateSendOrgAsync(RptEtTicketSendOrg model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NNTFullName))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_ETTicketByOrg_InvalidInput, "NNTFullName bắt buộc.", null);
        model.Id = 0;
        model.NNTFullName = model.NNTFullName.Trim();
        db.RptEtTicketSendOrgs.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_ET_Ticket_SendOrg '{model.NNTFullName}'.", model);
    }

    public async Task<List<RptEticketRiskCoordinateOrg>> ListRiskCoordinatesAsync(string? ticketStatus = null)
    {
        var q = db.RptEticketRiskCoordinateOrgs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketStatus)) { var s = ticketStatus.Trim(); q = q.Where(x => x.TicketStatus == s); }
        return await q.OrderByDescending(x => x.QtyCycle).ThenByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptEticketRiskCoordinateOrg? Data)> CreateRiskCoordinateAsync(RptEticketRiskCoordinateOrg model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID) || string.IsNullOrWhiteSpace(model.TicketName))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_eTicketRiskCoordinateOrg, "TicketID và TicketName bắt buộc.", null);
        model.Id = 0;
        model.TicketID = model.TicketID.Trim();
        model.TicketName = model.TicketName.Trim();
        db.RptEticketRiskCoordinateOrgs.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu rủi ro phối hợp '{model.TicketID}'.", model);
    }

    public async Task<List<RptCallWithoutRecordFile>> ListCallsWithoutRecordAsync(string? agentCode = null)
    {
        var q = db.RptCallWithoutRecordFiles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(agentCode)) { var a = agentCode.Trim(); q = q.Where(x => x.AgentCode == a); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallWithoutRecordFile? Data)> AddCallWithoutRecordAsync(RptCallWithoutRecordFile model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_CallWithoutRecordFile_Add, "CallId bắt buộc.", null);
        model.Id = 0;
        model.CallId = model.CallId.Trim();
        model.SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim();
        model.LogLUDTimeUTC = NowStr();
        db.RptCallWithoutRecordFiles.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi log cuộc gọi thiếu ghi âm '{model.CallId}'.", model);
    }

    public async Task<List<RptCpnCampaignResultCtmFeedback>> ListCampaignFeedbacksAsync(string? campaignCode = null)
    {
        var q = db.RptCpnCampaignResultCtmFeedbacks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var c = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignResultCtmFeedback? Data)> CreateCampaignFeedbackAsync(RptCpnCampaignResultCtmFeedback model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_ETTicketByOrg_InvalidInput, "CampaignCode bắt buộc.", null);
        model.Id = 0;
        model.CampaignCode = model.CampaignCode.Trim();
        db.RptCpnCampaignResultCtmFeedbacks.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu phản hồi chiến dịch '{model.CampaignCode}'.", model);
    }

    public async Task<List<RptCpnCampaignSummaryResult>> ListCampaignSummaryResultsAsync(string? campaignCode = null)
    {
        var q = db.RptCpnCampaignSummaryResults.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var c = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignSummaryResult? Data)> CreateCampaignSummaryResultAsync(RptCpnCampaignSummaryResult model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode) || string.IsNullOrWhiteSpace(model.CusFBCode))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_ETTicketByOrg_InvalidInput, "CampaignCode và CusFBCode bắt buộc.", null);
        model.Id = 0;
        model.CampaignCode = model.CampaignCode.Trim();
        model.CusFBCode = model.CusFBCode.Trim();
        db.RptCpnCampaignSummaryResults.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu tổng hợp phản hồi '{model.CampaignCode}'.", model);
    }

    public async Task<List<RptCpnSurveyTicketResult>> ListSurveyTicketResultsAsync(string? cpnSvTicketCode = null)
    {
        var q = db.RptCpnSurveyTicketResults.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(cpnSvTicketCode)) { var c = cpnSvTicketCode.Trim(); q = q.Where(x => x.CpnSvTicketCode == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnSurveyTicketResult? Data)> CreateSurveyTicketResultAsync(RptCpnSurveyTicketResult model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CpnSvTicketCode) || string.IsNullOrWhiteSpace(model.AgentCode))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_ET_TicketRated, "CpnSvTicketCode và AgentCode bắt buộc.", null);
        model.Id = 0;
        model.CpnSvTicketCode = model.CpnSvTicketCode.Trim();
        model.AgentCode = model.AgentCode.Trim();
        db.RptCpnSurveyTicketResults.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu kết quả khảo sát '{model.CpnSvTicketCode}'.", model);
    }

    public async Task<List<RptCriteriaEticket>> ListCriteriaEticketsAsync() =>
        await db.RptCriteriaEtickets.OrderBy(x => x.Idx).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCriteriaEticket? Data)> CreateCriteriaEticketAsync(RptCriteriaEticket model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CriteriaName))
            return (false, 400, ExtendedAnalyticsRptErr.Rpt_ETTicketByOrg_InvalidInput, "CriteriaName bắt buộc.", null);
        model.Id = 0;
        model.CriteriaName = model.CriteriaName.Trim();
        db.RptCriteriaEtickets.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu tiêu chí '{model.CriteriaName}'.", model);
    }
}
