using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public interface ICallCampaignReportService
{
    Task<(List<RptCallHistory> Items, int Total, int Page, int PageSize)> SearchCallHistoryAsync(string? callType = null, string? status = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallHistory? Data)> CreateCallHistoryAsync(RptCallHistory model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCallHistoryAsync(int id);

    Task<List<RptCallHistoryAgentDtl>> ListCallHistoryAgentDtlsAsync(string? callId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallHistoryAgentDtl? Data)> CreateCallHistoryAgentDtlAsync(RptCallHistoryAgentDtl model);

    Task<List<RptCallSummary>> ListCallSummariesAsync(string? periodLabel = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallSummary? Data)> CreateCallSummaryAsync(RptCallSummary model);

    Task<List<RptCallAnalysisByContentHonorific>> ListAnalysisHonorificsAsync(string? callId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallAnalysisByContentHonorific? Data)> CreateAnalysisHonorificAsync(RptCallAnalysisByContentHonorific model, string user);

    Task<List<RptCallAnalysisByTime>> ListAnalysisTimesAsync(string? userCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallAnalysisByTime? Data)> CreateAnalysisTimeAsync(RptCallAnalysisByTime model, string user);

    Task<List<RptCampaignAgent>> ListCampaignAgentsAsync(string? campaignCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCampaignAgent? Data)> CreateCampaignAgentAsync(RptCampaignAgent model);

    Task<List<RptCpnCampaignResultCall>> ListCampaignResultCallsAsync(string? campaignCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignResultCall? Data)> CreateCampaignResultCallAsync(RptCpnCampaignResultCall model);

    Task<List<RptCpnCampaignStatisticCall>> ListCampaignStatisticCallsAsync(string? campaignCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignStatisticCall? Data)> CreateCampaignStatisticCallAsync(RptCpnCampaignStatisticCall model);
}

public class CallCampaignReportService(AppDbContext db) : ICallCampaignReportService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<(List<RptCallHistory> Items, int Total, int Page, int PageSize)> SearchCallHistoryAsync(string? callType = null, string? status = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.RptCallHistories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(callType)) { var ct = callType.Trim(); q = q.Where(x => x.CallType == ct); }
        if (!string.IsNullOrWhiteSpace(status)) { var st = status.Trim(); q = q.Where(x => x.Status == st); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SrcId, pat, "\\") || (x.RemoteNumber != null && EF.Functions.Like(x.RemoteNumber, pat, "\\")) || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallHistory? Data)> CreateCallHistoryAsync(RptCallHistory model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcId))
            return (false, 400, CallCampaignReportErr.Rpt_CallHistory, "SrcId (mã cuộc gọi) không được trống.", null);
        var row = new RptCallHistory
        {
            SrcId = model.SrcId.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CallTypeCode = model.CallTypeCode?.Trim(),
            CallType = model.CallType?.Trim() ?? "INBOUND",
            AgentUserId = model.AgentUserId?.Trim(),
            RemoteNumber = model.RemoteNumber?.Trim(),
            CCNumber = model.CCNumber?.Trim(),
            Tag = model.Tag?.Trim(),
            Status = model.Status?.Trim() ?? "COMPLETE",
            StartDTime = model.StartDTime?.Trim() ?? NowStr(),
            EndDTime = model.EndDTime?.Trim() ?? NowStr(),
            WaitTime = Math.Max(0, model.WaitTime),
            TalkTime = Math.Max(0, model.TalkTime),
            HoldTime = Math.Max(0, model.HoldTime),
            TotalTime = Math.Max(0, model.TotalTime),
            FirstAgent = model.FirstAgent?.Trim(),
            LastAgent = model.LastAgent?.Trim(),
            RecFilePath = model.RecFilePath?.Trim(),
            TicketID = model.TicketID?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            FromAgentId = model.FromAgentId?.Trim(),
            ToAgentId = model.ToAgentId?.Trim(),
            acf_OrgID = model.acf_OrgID?.Trim(),
            acf_Alias = model.acf_Alias?.Trim(),
            acf_Name = model.acf_Name?.Trim(),
            act_OrgId = model.act_OrgId?.Trim(),
            act_Alias = model.act_Alias?.Trim(),
            act_Name = model.act_Name?.Trim()
        };
        db.RptCallHistories.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi lịch sử cuộc gọi '{row.SrcId}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCallHistoryAsync(int id)
    {
        var item = await db.RptCallHistories.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CallCampaignReportErr.Rpt_CallHistory, $"Không tìm thấy Rpt_CallHistory #{id}.");
        db.RptCallHistories.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Rpt_CallHistory #{id}.");
    }

    public async Task<List<RptCallHistoryAgentDtl>> ListCallHistoryAgentDtlsAsync(string? callId = null)
    {
        var q = db.RptCallHistoryAgentDtls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(callId)) { var c = callId.Trim(); q = q.Where(x => x.CallId == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallHistoryAgentDtl? Data)> CreateCallHistoryAgentDtlAsync(RptCallHistoryAgentDtl model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId))
            return (false, 400, CallCampaignReportErr.Rpt_CallHistoryAgent, "CallId không được trống.", null);
        var row = new RptCallHistoryAgentDtl
        {
            CallId = model.CallId.Trim(),
            ExtId = model.ExtId?.Trim(),
            AgentId = model.AgentId?.Trim(),
            Number = model.Number?.Trim(),
            Name = model.Name?.Trim(),
            RingDTime = model.RingDTime?.Trim(),
            EndDTime = model.EndDTime?.Trim(),
            TalkDTime = model.TalkDTime?.Trim(),
            RingTime = Math.Max(0, model.RingTime),
            TalkTime = Math.Max(0, model.TalkTime),
            HoldTime = Math.Max(0, model.HoldTime)
        };
        db.RptCallHistoryAgentDtls.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu chi tiết Agent '{row.CallId}'.", row);
    }

    public async Task<List<RptCallSummary>> ListCallSummariesAsync(string? periodLabel = null)
    {
        var q = db.RptCallSummaries.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(periodLabel)) { var p = periodLabel.Trim(); q = q.Where(x => x.PeriodLabel == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallSummary? Data)> CreateCallSummaryAsync(RptCallSummary model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PeriodLabel))
            return (false, 400, CallCampaignReportErr.Rpt_CallSummary, "PeriodLabel không được trống.", null);
        model.Id = 0;
        model.PeriodLabel = model.PeriodLabel.Trim();
        db.RptCallSummaries.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu tổng hợp cuộc gọi '{model.PeriodLabel}'.", model);
    }

    public async Task<List<RptCallAnalysisByContentHonorific>> ListAnalysisHonorificsAsync(string? callId = null)
    {
        var q = db.RptCallAnalysisByContentHonorifics.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(callId)) { var c = callId.Trim(); q = q.Where(x => x.CallId == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallAnalysisByContentHonorific? Data)> CreateAnalysisHonorificAsync(RptCallAnalysisByContentHonorific model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CallId))
            return (false, 400, CallCampaignReportErr.Rpt_CallHistory, "CallId không được trống.", null);
        model.Id = 0;
        model.CallId = model.CallId.Trim();
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.RptCallAnalysisByContentHonorifics.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu phân tích xưng hô '{model.CallId}'.", model);
    }

    public async Task<List<RptCallAnalysisByTime>> ListAnalysisTimesAsync(string? userCode = null)
    {
        var q = db.RptCallAnalysisByTimes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCallAnalysisByTime? Data)> CreateAnalysisTimeAsync(RptCallAnalysisByTime model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.RptCallAnalysisCodeSys))
            return (false, 400, CallCampaignReportErr.Rpt_CallHistory, "RptCallAnalysisCodeSys không được trống.", null);
        model.Id = 0;
        model.RptCallAnalysisCodeSys = model.RptCallAnalysisCodeSys.Trim();
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.RptCallAnalysisByTimes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu phân tích thời gian '{model.RptCallAnalysisCodeSys}'.", model);
    }

    public async Task<List<RptCampaignAgent>> ListCampaignAgentsAsync(string? campaignCode = null)
    {
        var q = db.RptCampaignAgents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var c = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCampaignAgent? Data)> CreateCampaignAgentAsync(RptCampaignAgent model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode))
            return (false, 400, CallCampaignReportErr.Cpn_Campaign_CheckDB_CampaignCodeNotFound, "CampaignCode không được trống.", null);
        model.Id = 0;
        model.CampaignCode = model.CampaignCode.Trim();
        db.RptCampaignAgents.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_CampaignAgent '{model.CampaignCode}'.", model);
    }

    public async Task<List<RptCpnCampaignResultCall>> ListCampaignResultCallsAsync(string? campaignCode = null)
    {
        var q = db.RptCpnCampaignResultCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var c = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignResultCall? Data)> CreateCampaignResultCallAsync(RptCpnCampaignResultCall model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode))
            return (false, 400, CallCampaignReportErr.Cpn_Campaign_CheckDB_CampaignCodeNotFound, "CampaignCode không được trống.", null);
        model.Id = 0;
        model.CampaignCode = model.CampaignCode.Trim();
        db.RptCpnCampaignResultCalls.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_Cpn_CampaignResultCall '{model.CampaignCode}'.", model);
    }

    public async Task<List<RptCpnCampaignStatisticCall>> ListCampaignStatisticCallsAsync(string? campaignCode = null)
    {
        var q = db.RptCpnCampaignStatisticCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var c = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptCpnCampaignStatisticCall? Data)> CreateCampaignStatisticCallAsync(RptCpnCampaignStatisticCall model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode))
            return (false, 400, CallCampaignReportErr.Cpn_Campaign_CheckDB_CampaignCodeNotFound, "CampaignCode không được trống.", null);
        model.Id = 0;
        model.CampaignCode = model.CampaignCode.Trim();
        db.RptCpnCampaignStatisticCalls.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu Rpt_Cpn_CampaignStatisticCall '{model.CampaignCode}'.", model);
    }
}
