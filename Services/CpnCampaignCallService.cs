using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CpnCallHistPage(List<CpnCampaignCustomerCallHist> Items, int Total, int Page, int PageSize);
public record CpnCallHistUpdateReq(int? CallTime = null, string? CampaignCustomerCallStatus = null, string? CustomerFeedBack = null, string? RecordFileName = null, string? RecordFilePath = null, string? Remark = null, string? CustomerCallJsonInfo = null);

public interface ICpnCampaignCallService
{
    Task<List<CpnCampaignAgent>> ListAgentsAsync(string? campaignCode = null, string? agentCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignAgent? Data)> AssignAgentAsync(string campaignCode, string agentCode, string? agentName, string user, string? orgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveAgentAsync(int id);

    Task<CpnCallHistPage> SearchCallHistAsync(string? campaignCode = null, string? agentCode = null, string? phone = null, string? status = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignCustomerCallHist? Data)> LogCallHistAsync(CpnCampaignCustomerCallHist model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignCustomerCallHist? Data)> UpdateCallHistAsync(int id, CpnCallHistUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCallHistAsync(int id);
}

public class CpnCampaignCallService(AppDbContext db) : ICpnCampaignCallService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<CpnCampaignAgent>> ListAgentsAsync(string? campaignCode = null, string? agentCode = null)
    {
        var q = db.CpnCampaignAgents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var cc = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == cc); }
        if (!string.IsNullOrWhiteSpace(agentCode)) { var ac = agentCode.Trim(); q = q.Where(x => x.AgentCode == ac); }
        return await q.OrderBy(x => x.CampaignCode).ThenBy(x => x.AgentCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignAgent? Data)> AssignAgentAsync(string campaignCode, string agentCode, string? agentName, string user, string? orgId = null)
    {
        if (string.IsNullOrWhiteSpace(campaignCode) || string.IsNullOrWhiteSpace(agentCode))
            return (false, 400, CpnCampaignCallErr.Cpn_CampaignAgent_Get, "CampaignCode và AgentCode không được trống.", null);
        var cc = campaignCode.Trim();
        var ac = agentCode.Trim();
        if (!await db.CpnCampaigns.AnyAsync(x => x.CampaignCode == cc))
            return (false, 404, CpnCampaignCallErr.Cpn_Campaign_CheckDB_CampaignCodeNotFound, $"Không tìm thấy chiến dịch '{cc}'.", null);

        var existing = await db.CpnCampaignAgents.FirstOrDefaultAsync(x => x.CampaignCode == cc && x.AgentCode == ac);
        if (existing != null) return (true, 200, null, $"Agent '{ac}' đã thuộc chiến dịch '{cc}'.", existing);

        var resolvedName = string.IsNullOrWhiteSpace(agentName)
            ? await db.SysUsers.Where(u => u.UserCode == ac).Select(u => u.UserName).FirstOrDefaultAsync()
            : agentName.Trim();

        var row = new CpnCampaignAgent
        {
            CampaignCode = cc,
            OrgID = string.IsNullOrWhiteSpace(orgId) ? "ORG_DEFAULT" : orgId.Trim(),
            AgentCode = ac,
            AgentName = resolvedName ?? ac,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.CpnCampaignAgents.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán agent '{ac}' vào '{cc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveAgentAsync(int id)
    {
        var row = await db.CpnCampaignAgents.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, CpnCampaignCallErr.Cpn_CampaignAgent_Get, $"Không tìm thấy phân công #{id}.");
        db.CpnCampaignAgents.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã gỡ agent khỏi chiến dịch.");
    }

    public async Task<CpnCallHistPage> SearchCallHistAsync(string? campaignCode = null, string? agentCode = null, string? phone = null, string? status = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.CpnCampaignCustomerCallHists.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(campaignCode)) { var cc = campaignCode.Trim(); q = q.Where(x => x.CampaignCode == cc); }
        if (!string.IsNullOrWhiteSpace(agentCode)) { var ac = agentCode.Trim(); q = q.Where(x => x.AgentCode == ac); }
        if (!string.IsNullOrWhiteSpace(phone)) { var pat = MauLike(phone); q = q.Where(x => EF.Functions.Like(x.CustomerPhoneNo, pat)); }
        if (!string.IsNullOrWhiteSpace(status)) { var st = status.Trim(); q = q.Where(x => x.CampaignCustomerCallStatus == st); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignCustomerCallHist? Data)> LogCallHistAsync(CpnCampaignCustomerCallHist model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CampaignCode) || string.IsNullOrWhiteSpace(model.AgentCode) || string.IsNullOrWhiteSpace(model.CustomerPhoneNo))
            return (false, 400, CpnCampaignCallErr.Cpn_CampaignCustomerCallHist_Get, "CampaignCode, AgentCode và CustomerPhoneNo là bắt buộc.", null);
        var cc = model.CampaignCode.Trim();
        if (!await db.CpnCampaigns.AnyAsync(x => x.CampaignCode == cc))
            return (false, 404, CpnCampaignCallErr.Cpn_Campaign_CheckDB_CampaignCodeNotFound, $"Không tìm thấy chiến dịch '{cc}'.", null);

        var row = new CpnCampaignCustomerCallHist
        {
            CallOutDTimeUTC = string.IsNullOrWhiteSpace(model.CallOutDTimeUTC) ? NowStr() : model.CallOutDTimeUTC.Trim(),
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            AgentCode = model.AgentCode.Trim(),
            CustomerPhoneNo = model.CustomerPhoneNo.Trim(),
            CampaignCode = cc,
            NetworkID = model.NetworkID?.Trim(),
            RecordFileName = model.RecordFileName?.Trim(),
            RecordFilePath = model.RecordFilePath?.Trim(),
            CallTime = Math.Max(0, model.CallTime),
            CampaignCustomerCallStatus = string.IsNullOrWhiteSpace(model.CampaignCustomerCallStatus) ? "DONE" : model.CampaignCustomerCallStatus.Trim(),
            CustomerFeedBack = model.CustomerFeedBack?.Trim(),
            CustomerCallJsonInfo = model.CustomerCallJsonInfo?.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.CpnCampaignCustomerCallHists.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã ghi nhận lịch sử cuộc gọi chiến dịch.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignCustomerCallHist? Data)> UpdateCallHistAsync(int id, CpnCallHistUpdateReq req, string user)
    {
        var item = await db.CpnCampaignCustomerCallHists.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CpnCampaignCallErr.Cpn_CampaignCustomerCallHist_Get, $"Không tìm thấy lịch sử #{id}.", null);
        if (req.CallTime.HasValue) item.CallTime = Math.Max(0, req.CallTime.Value);
        if (req.CampaignCustomerCallStatus != null) item.CampaignCustomerCallStatus = req.CampaignCustomerCallStatus.Trim();
        if (req.CustomerFeedBack != null) item.CustomerFeedBack = string.IsNullOrWhiteSpace(req.CustomerFeedBack) ? null : req.CustomerFeedBack.Trim();
        if (req.RecordFileName != null) item.RecordFileName = string.IsNullOrWhiteSpace(req.RecordFileName) ? null : req.RecordFileName.Trim();
        if (req.RecordFilePath != null) item.RecordFilePath = string.IsNullOrWhiteSpace(req.RecordFilePath) ? null : req.RecordFilePath.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        if (req.CustomerCallJsonInfo != null) item.CustomerCallJsonInfo = string.IsNullOrWhiteSpace(req.CustomerCallJsonInfo) ? null : req.CustomerCallJsonInfo.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật lịch sử #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCallHistAsync(int id)
    {
        var item = await db.CpnCampaignCustomerCallHists.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CpnCampaignCallErr.Cpn_CampaignCustomerCallHist_Get, $"Không tìm thấy lịch sử #{id}.");
        db.CpnCampaignCustomerCallHists.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa lịch sử #{id}.");
    }
}
