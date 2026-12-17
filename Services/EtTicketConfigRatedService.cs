using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record ConfigViewETColumnUpdateReq(
    string? SrcOrgID = null,
    string? NetworkID = null,
    string? ColCode = null,
    string? ColCaption = null,
    int? OrderIdx = null,
    bool? FlagIsShow = null);

public record ConfigEmailNotiCallNoRecordUpdateReq(
    string? NetworkID = null,
    string? EmailList = null,
    string? FlagActive = null,
    string? Remark = null, string? CcEmailList = null, int? ThresholdSeconds = null, int? AlertIntervalMinutes = null, string? QueueFilter = null, string? NotifyChannel = null);

public record EtTicketRatedUpdateReq(
    string? SrcOrgID = null,
    int? HstIdx = null,
    string? RatedJsonInfo = null,
    string? FrmSurveyCode = null,
    string? FlagRated = null);

public record EtTicketRemindWorkUpdateReq(
    string? SrcOrgID = null,
    string? AgentCode = null,
    string? RemindWork = null,
    string? RemindDTimeUTC = null,
    bool? FlagNotify = null);

public interface IEtTicketConfigRatedService
{
    Task<List<ConfigViewETColumn>> ListViewColumnsAsync(string? colCodeSys = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigViewETColumn? Data)> UpsertViewColumnAsync(ConfigViewETColumn model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigViewETColumn? Data)> UpdateViewColumnAsync(string colCodeSys, ConfigViewETColumnUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteViewColumnAsync(string colCodeSys);

    Task<List<ConfigEmailNotiCallNoRecord>> ListEmailNotiConfigsAsync(string? srcOrgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigEmailNotiCallNoRecord? Data)> UpsertEmailNotiConfigAsync(ConfigEmailNotiCallNoRecord model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigEmailNotiCallNoRecord? Data)> UpdateEmailNotiConfigAsync(string srcOrgId, ConfigEmailNotiCallNoRecordUpdateReq req, string user);

    Task<(List<EtTicketRated> Items, int Total, int Page, int PageSize)> SearchTicketRatedsAsync(string? ticketId = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRated? Data)> SaveTicketRatedAsync(EtTicketRated model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRated? Data)> UpdateTicketRatedAsync(int id, EtTicketRatedUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTicketRatedAsync(int id);

    Task<List<EtTicketRemindWork>> ListRemindWorksAsync(string? ticketId = null, string? agentCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRemindWork? Data)> AddRemindWorkAsync(EtTicketRemindWork model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRemindWork? Data)> UpdateRemindWorkAsync(int id, EtTicketRemindWorkUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRemindWorkAsync(int id);

    Task<List<CpnSurveyTicketGen>> ListSurveyTicketGensAsync(string? cpnSvTicketCode = null, string? ticketId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicketGen? Data)> CreateSurveyTicketGenAsync(CpnSurveyTicketGen model);
}

public class EtTicketConfigRatedService(AppDbContext db) : IEtTicketConfigRatedService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<ConfigViewETColumn>> ListViewColumnsAsync(string? colCodeSys = null, string? keyword = null)
    {
        var q = db.ConfigViewETColumns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colCodeSys)) { var c = colCodeSys.Trim(); q = q.Where(x => x.ColCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.ColCodeSys, pat, "\\") || EF.Functions.Like(x.ColCode, pat, "\\") || EF.Functions.Like(x.ColCaption, pat, "\\"));
        }
        return await q.OrderBy(x => x.OrderIdx).ThenBy(x => x.ColCodeSys).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigViewETColumn? Data)> UpsertViewColumnAsync(ConfigViewETColumn model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColCodeSys))
            return (false, 400, EtTicketConfigRatedErr.ConfigViewETColumnUpdate_InvalidInput, "ColCodeSys bắt buộc.", null);
        var code = model.ColCodeSys.Trim();
        var item = await db.ConfigViewETColumns.FirstOrDefaultAsync(x => x.ColCodeSys == code);
        var now = NowStr();
        if (item == null)
        {
            item = new ConfigViewETColumn
            {
                SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
                NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
                ColCodeSys = code,
                ColCode = string.IsNullOrWhiteSpace(model.ColCode) ? code : model.ColCode.Trim(),
                ColCaption = string.IsNullOrWhiteSpace(model.ColCaption) ? code : model.ColCaption.Trim(),
                OrderIdx = model.OrderIdx,
                FlagIsShow = model.FlagIsShow,
                LogLUDTimeUTC = now,
                LogLUBy = user
            };
            db.ConfigViewETColumns.Add(item);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(model.ColCode)) item.ColCode = model.ColCode.Trim();
            if (!string.IsNullOrWhiteSpace(model.ColCaption)) item.ColCaption = model.ColCaption.Trim();
            item.OrderIdx = model.OrderIdx;
            item.FlagIsShow = model.FlagIsShow;
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cấu hình cột '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigViewETColumn? Data)> UpdateViewColumnAsync(string colCodeSys, ConfigViewETColumnUpdateReq req, string user)
    {
        var code = colCodeSys?.Trim() ?? "";
        var item = await db.ConfigViewETColumns.FirstOrDefaultAsync(x => x.ColCodeSys == code);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.Config_ViewETColumn_Update_Input_MetaColumnTblNotFound, $"Không tìm thấy cột '{code}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ColCode != null) item.ColCode = req.ColCode.Trim();
        if (req.ColCaption != null) item.ColCaption = req.ColCaption.Trim();
        if (req.OrderIdx.HasValue) item.OrderIdx = req.OrderIdx.Value;
        if (req.FlagIsShow.HasValue) item.FlagIsShow = req.FlagIsShow.Value;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật cột '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteViewColumnAsync(string colCodeSys)
    {
        var code = colCodeSys?.Trim() ?? "";
        var item = await db.ConfigViewETColumns.FirstOrDefaultAsync(x => x.ColCodeSys == code);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.Config_ViewETColumn_Get, $"Không tìm thấy cột '{code}'.");
        db.ConfigViewETColumns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa cột '{code}'.");
    }

    public async Task<List<ConfigEmailNotiCallNoRecord>> ListEmailNotiConfigsAsync(string? srcOrgId = null)
    {
        var q = db.ConfigEmailNotiCallNoRecords.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var s = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == s); }
        return await q.OrderBy(x => x.SrcOrgID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigEmailNotiCallNoRecord? Data)> UpsertEmailNotiConfigAsync(ConfigEmailNotiCallNoRecord model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID) || string.IsNullOrWhiteSpace(model.EmailList))
            return (false, 400, EtTicketConfigRatedErr.ConfigEmailNotiCallNoRecordUpdate_InvalidInput, "SrcOrgID và EmailList bắt buộc.", null);
        var org = model.SrcOrgID.Trim();
        var item = await db.ConfigEmailNotiCallNoRecords.FirstOrDefaultAsync(x => x.SrcOrgID == org);
        var now = NowStr();
        if (item == null)
        {
            item = new ConfigEmailNotiCallNoRecord
            {
                SrcOrgID = org,
                NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
                EmailList = model.EmailList.Trim(),
                FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
                Remark = model.Remark?.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = user,
                CcEmailList = model.CcEmailList?.Trim(),
                ThresholdSeconds = model.ThresholdSeconds,
                AlertIntervalMinutes = model.AlertIntervalMinutes,
                QueueFilter = model.QueueFilter?.Trim(),
                NotifyChannel = model.NotifyChannel?.Trim()
            };
            db.ConfigEmailNotiCallNoRecords.Add(item);
        }
        else
        {
            item.EmailList = model.EmailList.Trim();
            if (!string.IsNullOrWhiteSpace(model.NetworkID)) item.NetworkID = model.NetworkID.Trim();
            if (model.FlagActive is "0" or "1") item.FlagActive = model.FlagActive;
            if (model.Remark != null) item.Remark = model.Remark.Trim();
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cấu hình cảnh báo Email cho '{org}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigEmailNotiCallNoRecord? Data)> UpdateEmailNotiConfigAsync(string srcOrgId, ConfigEmailNotiCallNoRecordUpdateReq req, string user)
    {
        var org = srcOrgId?.Trim() ?? "";
        var item = await db.ConfigEmailNotiCallNoRecords.FirstOrDefaultAsync(x => x.SrcOrgID == org);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.Config_EmailNotiCallNoRecord_Update_EmailNotiCallNoRecordTblNotFound, $"Không tìm thấy cấu hình Email '{org}'.", null);

        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.EmailList != null) item.EmailList = req.EmailList.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.CcEmailList != null) item.CcEmailList = req.CcEmailList.Trim();
        if (req.ThresholdSeconds.HasValue) item.ThresholdSeconds = req.ThresholdSeconds.Value;
        if (req.AlertIntervalMinutes.HasValue) item.AlertIntervalMinutes = req.AlertIntervalMinutes.Value;
        if (req.QueueFilter != null) item.QueueFilter = req.QueueFilter.Trim();
        if (req.NotifyChannel != null) item.NotifyChannel = req.NotifyChannel.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật cấu hình Email '{org}'.", item);
    }

    public async Task<(List<EtTicketRated> Items, int Total, int Page, int PageSize)> SearchTicketRatedsAsync(string? ticketId = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.EtTicketRateds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.TicketID, pat, "\\") || (x.RatedJsonInfo != null && EF.Functions.Like(x.RatedJsonInfo, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRated? Data)> SaveTicketRatedAsync(EtTicketRated model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EtTicketConfigRatedErr.ET_TicketRated_Save_InvalidTicketID, "TicketID bắt buộc.", null);
        var row = new EtTicketRated
        {
            TicketID = model.TicketID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            HstIdx = model.HstIdx > 0 ? model.HstIdx : 1,
            RatedJsonInfo = model.RatedJsonInfo,
            FrmSurveyCode = model.FrmSurveyCode?.Trim(),
            FlagRated = model.FlagRated == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.EtTicketRateds.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu đánh giá eTicket '{row.TicketID}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRated? Data)> UpdateTicketRatedAsync(int id, EtTicketRatedUpdateReq req, string user)
    {
        var item = await db.EtTicketRateds.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.ET_TicketRated_CheckDB_TicketRatedNotFound, $"Không tìm thấy đánh giá #{id}.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.HstIdx.HasValue) item.HstIdx = req.HstIdx.Value;
        if (req.RatedJsonInfo != null) item.RatedJsonInfo = req.RatedJsonInfo; // Anti-wipe
        if (req.FrmSurveyCode != null) item.FrmSurveyCode = req.FrmSurveyCode.Trim();
        if (req.FlagRated is "0" or "1") item.FlagRated = req.FlagRated;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đánh giá #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTicketRatedAsync(int id)
    {
        var item = await db.EtTicketRateds.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.ET_TicketRated_CheckDB_TicketRatedNotFound, $"Không tìm thấy đánh giá #{id}.");
        db.EtTicketRateds.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa đánh giá #{id}.");
    }

    public async Task<List<EtTicketRemindWork>> ListRemindWorksAsync(string? ticketId = null, string? agentCode = null)
    {
        var q = db.EtTicketRemindWorks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        if (!string.IsNullOrWhiteSpace(agentCode)) { var a = agentCode.Trim(); q = q.Where(x => x.AgentCode == a); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRemindWork? Data)> AddRemindWorkAsync(EtTicketRemindWork model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EtTicketConfigRatedErr.ET_TicketRemindWork_Add_InvalidTicketID, "TicketID bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.AgentCode))
            return (false, 400, EtTicketConfigRatedErr.ET_TicketRemindWork_Add_InvalidAgentCode, "AgentCode bắt buộc.", null);
        var row = new EtTicketRemindWork
        {
            TicketID = model.TicketID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            AgentCode = model.AgentCode.Trim(),
            RemindWork = model.RemindWork?.Trim(),
            RemindDTimeUTC = model.RemindDTimeUTC?.Trim() ?? NowStr(),
            FlagNotify = model.FlagNotify,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.EtTicketRemindWorks.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo nhắc việc cho '{row.TicketID}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketRemindWork? Data)> UpdateRemindWorkAsync(int id, EtTicketRemindWorkUpdateReq req, string user)
    {
        var item = await db.EtTicketRemindWorks.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.ET_TicketRemindWork_Notify_InvalidTicketID, $"Không tìm thấy nhắc việc #{id}.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.AgentCode != null) item.AgentCode = req.AgentCode.Trim();
        if (req.RemindWork != null) item.RemindWork = req.RemindWork.Trim();
        if (req.RemindDTimeUTC != null) item.RemindDTimeUTC = req.RemindDTimeUTC.Trim();
        if (req.FlagNotify.HasValue) item.FlagNotify = req.FlagNotify.Value;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật nhắc việc #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRemindWorkAsync(int id)
    {
        var item = await db.EtTicketRemindWorks.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, EtTicketConfigRatedErr.ET_TicketRemindWork_Notify_InvalidTicketID, $"Không tìm thấy nhắc việc #{id}.");
        db.EtTicketRemindWorks.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa nhắc việc #{id}.");
    }

    public async Task<List<CpnSurveyTicketGen>> ListSurveyTicketGensAsync(string? cpnSvTicketCode = null, string? ticketId = null)
    {
        var q = db.CpnSurveyTicketGens.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(cpnSvTicketCode)) { var c = cpnSvTicketCode.Trim(); q = q.Where(x => x.CpnSvTicketCode == c); }
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicketGen? Data)> CreateSurveyTicketGenAsync(CpnSurveyTicketGen model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CpnSvTicketCode) || string.IsNullOrWhiteSpace(model.TicketID))
            return (false, 400, EtTicketConfigRatedErr.Cpn_SurveyTicket_Save_Cpn_SurveyTicketGenTblNotFound, "CpnSvTicketCode và TicketID bắt buộc.", null);
        var row = new CpnSurveyTicketGen
        {
            CpnSvTicketCode = model.CpnSvTicketCode.Trim(),
            mn_NNTFullName = model.mn_NNTFullName?.Trim(),
            md_DepartmentName = model.md_DepartmentName?.Trim(),
            su_UserName = model.su_UserName?.Trim(),
            TicketID = model.TicketID.Trim(),
            RespondDTimeUTC = model.RespondDTimeUTC?.Trim() ?? NowStr()
        };
        db.CpnSurveyTicketGens.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi log sinh eTicket '{row.TicketID}'.", row);
    }
}
