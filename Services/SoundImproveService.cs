using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record SvImpSvImprvUpdateReq(
    string? SvImprvCode = null,
    string? SvImprvItType = null,
    string? SvImprvName = null,
    string? FlagActive = null,
    string? Remark = null,
    string? msiitp_SvImprvItTypeName = null);

public interface ISoundImproveService
{
    Task<List<OrgCallConfig>> ListOrgCallsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OrgCallConfig? Data)> CreateOrgCallAsync(OrgCallConfig model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgCallAsync(int id);

    Task<List<SvImpSvImprv>> ListSvImprvsAsync(string? svImprvCodeSys = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprv? Data)> CreateSvImprvAsync(SvImpSvImprv model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprv? Data)> UpdateSvImprvAsync(string svImprvCodeSys, SvImpSvImprvUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSvImprvAsync(string svImprvCodeSys);

    Task<List<SvImpSvImprvCallTalkTime>> ListTalkTimesAsync(string? svImprvCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprvCallTalkTime? Data)> CreateTalkTimeAsync(SvImpSvImprvCallTalkTime model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTalkTimeAsync(int id);

    Task<List<SvImpSvImprvHonorific>> ListHonorificsAsync(string? svImprvCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprvHonorific? Data)> CreateHonorificAsync(SvImpSvImprvHonorific model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteHonorificAsync(int id);

    Task<List<SvImpAudioAnalysisDtl>> ListAudioAnalysesAsync(string? audioAnalysisCodeSys = null, string? callId = null, string? statusDtl = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpAudioAnalysisDtl? Data)> CreateAudioAnalysisAsync(SvImpAudioAnalysisDtl model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAudioAnalysisAsync(int id);
}

public class SoundImproveService(AppDbContext db) : ISoundImproveService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<OrgCallConfig>> ListOrgCallsAsync() =>
        await db.OrgCallConfigs.OrderBy(x => x.Id).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OrgCallConfig? Data)> CreateOrgCallAsync(OrgCallConfig model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, SoundImproveErr.Sys_User_Update_InvalidInput, "Name không được trống.", null);
        var row = new OrgCallConfig
        {
            SrcOrgCallId = model.SrcOrgCallId > 0 ? model.SrcOrgCallId : DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            Name = model.Name.Trim(),
            IsNetwork = model.IsNetwork,
            SipServerHost = model.SipServerHost?.Trim(),
            HotlineOut = model.HotlineOut?.Trim(),
            AutoRecord = model.AutoRecord,
            AutoPopupTicket = model.AutoPopupTicket,
            MaxWaitSeconds = model.MaxWaitSeconds,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim()
        };
        db.OrgCallConfigs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo cấu hình tổng đài '{row.Name}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgCallAsync(int id)
    {
        var item = await db.OrgCallConfigs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SoundImproveErr.Sys_User_Update_InvalidInput, $"Không tìm thấy OrgCall #{id}.");
        db.OrgCallConfigs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OrgCall #{id}.");
    }

    public async Task<List<SvImpSvImprv>> ListSvImprvsAsync(string? svImprvCodeSys = null, string? keyword = null)
    {
        var q = db.SvImpSvImprvs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(svImprvCodeSys)) { var c = svImprvCodeSys.Trim(); q = q.Where(x => x.SvImprvCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => EF.Functions.Like(x.SvImprvCode, pat, "\\") || EF.Functions.Like(x.SvImprvName, pat, "\\")); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprv? Data)> CreateSvImprvAsync(SvImpSvImprv model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SvImprvCodeSys) || string.IsNullOrWhiteSpace(model.SvImprvName))
            return (false, 400, SoundImproveErr.Rpt_CallAnalysis_BySoundValue, "SvImprvCodeSys và SvImprvName bắt buộc.", null);
        var sys = model.SvImprvCodeSys.Trim();
        if (await db.SvImpSvImprvs.AnyAsync(x => x.SvImprvCodeSys == sys))
            return (false, 409, SoundImproveErr.Rpt_CallAnalysis_BySoundValue, $"Bộ tiêu chí '{sys}' đã tồn tại.", null);

        var now = NowStr();
        var row = new SvImpSvImprv
        {
            SvImprvCodeSys = sys,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            SvImprvCode = string.IsNullOrWhiteSpace(model.SvImprvCode) ? sys : model.SvImprvCode.Trim(),
            SvImprvItType = model.SvImprvItType?.Trim() ?? "HONORIFIC",
            SvImprvName = model.SvImprvName.Trim(),
            CreateDTimeUTC = now,
            CreateBy = user,
            LUDTimeUTC = now,
            LUBy = user,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user,
            msiitp_SvImprvItType = model.msiitp_SvImprvItType?.Trim(),
            msiitp_SvImprvItTypeName = model.msiitp_SvImprvItTypeName?.Trim()
        };
        db.SvImpSvImprvs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo bộ tiêu chí '{sys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprv? Data)> UpdateSvImprvAsync(string svImprvCodeSys, SvImpSvImprvUpdateReq req, string user)
    {
        var sys = svImprvCodeSys?.Trim() ?? "";
        var item = await db.SvImpSvImprvs.FirstOrDefaultAsync(x => x.SvImprvCodeSys == sys);
        if (item == null) return (false, 404, SoundImproveErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy '{sys}'.", null);

        if (req.SvImprvCode != null) item.SvImprvCode = req.SvImprvCode.Trim();
        if (req.SvImprvItType != null) item.SvImprvItType = req.SvImprvItType.Trim();
        if (req.SvImprvName != null) item.SvImprvName = req.SvImprvName.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.msiitp_SvImprvItTypeName != null) item.msiitp_SvImprvItTypeName = req.msiitp_SvImprvItTypeName.Trim();
        var now = NowStr();
        item.LUDTimeUTC = now;
        item.LUBy = user;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật bộ tiêu chí '{sys}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSvImprvAsync(string svImprvCodeSys)
    {
        var sys = svImprvCodeSys?.Trim() ?? "";
        var item = await db.SvImpSvImprvs.FirstOrDefaultAsync(x => x.SvImprvCodeSys == sys);
        if (item == null) return (false, 404, SoundImproveErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy '{sys}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var tt = await db.SvImpSvImprvCallTalkTimes.Where(x => x.SvImprvCodeSys == sys).ToListAsync();
            var hn = await db.SvImpSvImprvHonorifics.Where(x => x.SvImprvCodeSys == sys).ToListAsync();
            db.SvImpSvImprvCallTalkTimes.RemoveRange(tt);
            db.SvImpSvImprvHonorifics.RemoveRange(hn);
            db.SvImpSvImprvs.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa bộ tiêu chí '{sys}' và tiêu chí con.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, 500, SoundImproveErr.Rpt_CallAnalysis_BySoundValue, "Lỗi khi xóa bộ tiêu chí.");
        }
    }

    public async Task<List<SvImpSvImprvCallTalkTime>> ListTalkTimesAsync(string? svImprvCodeSys = null)
    {
        var q = db.SvImpSvImprvCallTalkTimes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(svImprvCodeSys)) { var s = svImprvCodeSys.Trim(); q = q.Where(x => x.SvImprvCodeSys == s); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprvCallTalkTime? Data)> CreateTalkTimeAsync(SvImpSvImprvCallTalkTime model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SvImprvCodeSys) || string.IsNullOrWhiteSpace(model.SvImprvItCode))
            return (false, 400, SoundImproveErr.Rpt_CallAnalysis_BySoundValue, "SvImprvCodeSys và SvImprvItCode bắt buộc.", null);
        var row = new SvImpSvImprvCallTalkTime
        {
            SvImprvCodeSys = model.SvImprvCodeSys.Trim(),
            SvImprvItCode = model.SvImprvItCode.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            TalkTimeMinValue = Math.Max(0, model.TalkTimeMinValue),
            TalkTimeMaxValue = Math.Max(model.TalkTimeMinValue, model.TalkTimeMaxValue),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            TalkTimeMinValueToTime = model.TalkTimeMinValueToTime?.Trim(),
            TalkTimeMaxValueToTime = model.TalkTimeMaxValueToTime?.Trim(),
            msii_SvImprvItCode = model.msii_SvImprvItCode?.Trim(),
            msii_SvImprvItName = model.msii_SvImprvItName?.Trim(),
            msii_SvImprvItDesc = model.msii_SvImprvItDesc?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.SvImpSvImprvCallTalkTimes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm tiêu chí thời lượng '{row.SvImprvItCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTalkTimeAsync(int id)
    {
        var item = await db.SvImpSvImprvCallTalkTimes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SoundImproveErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy #{id}.");
        db.SvImpSvImprvCallTalkTimes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa tiêu chí thời lượng #{id}.");
    }

    public async Task<List<SvImpSvImprvHonorific>> ListHonorificsAsync(string? svImprvCodeSys = null)
    {
        var q = db.SvImpSvImprvHonorifics.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(svImprvCodeSys)) { var s = svImprvCodeSys.Trim(); q = q.Where(x => x.SvImprvCodeSys == s); }
        return await q.OrderBy(x => x.Idx).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpSvImprvHonorific? Data)> CreateHonorificAsync(SvImpSvImprvHonorific model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SvImprvCodeSys) || string.IsNullOrWhiteSpace(model.WordDesc))
            return (false, 400, SoundImproveErr.Rpt_CallAnalysis_BySoundValue, "SvImprvCodeSys và WordDesc bắt buộc.", null);
        var row = new SvImpSvImprvHonorific
        {
            SvImprvCodeSys = model.SvImprvCodeSys.Trim(),
            Idx = model.Idx > 0 ? model.Idx : 1,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            WordDesc = model.WordDesc.Trim(),
            QtyStd = Math.Max(0, model.QtyStd),
            FlagIsRequire = model.FlagIsRequire == "0" ? "0" : "1",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.SvImpSvImprvHonorifics.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm từ xưng hô '{row.WordDesc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteHonorificAsync(int id)
    {
        var item = await db.SvImpSvImprvHonorifics.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SoundImproveErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy #{id}.");
        db.SvImpSvImprvHonorifics.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa từ xưng hô #{id}.");
    }

    public async Task<List<SvImpAudioAnalysisDtl>> ListAudioAnalysesAsync(string? audioAnalysisCodeSys = null, string? callId = null, string? statusDtl = null)
    {
        var q = db.SvImpAudioAnalysisDtls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(audioAnalysisCodeSys)) { var a = audioAnalysisCodeSys.Trim(); q = q.Where(x => x.AudioAnalysisCodeSys == a); }
        if (!string.IsNullOrWhiteSpace(callId)) { var c = callId.Trim(); q = q.Where(x => x.CallId == c); }
        if (!string.IsNullOrWhiteSpace(statusDtl)) { var s = statusDtl.Trim(); q = q.Where(x => x.AudioAnalysisStatusDtl == s); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvImpAudioAnalysisDtl? Data)> CreateAudioAnalysisAsync(SvImpAudioAnalysisDtl model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.AudioAnalysisCodeSys) || string.IsNullOrWhiteSpace(model.CallId))
            return (false, 400, SoundImproveErr.Call_Call_UpdateTag_InvalidCallID, "AudioAnalysisCodeSys và CallId bắt buộc.", null);
        var now = NowStr();
        var row = new SvImpAudioAnalysisDtl
        {
            AudioAnalysisCodeSys = model.AudioAnalysisCodeSys.Trim(),
            CallId = model.CallId.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys?.Trim(),
            CallType = model.CallType?.Trim() ?? "INBOUND",
            ExtId = model.ExtId?.Trim(),
            RemoteNumber = model.RemoteNumber?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            AudioId = model.AudioId?.Trim(),
            AudioName = model.AudioName?.Trim(),
            TalkTime = Math.Max(0, model.TalkTime),
            TalkTimeToMinutes = Math.Max(0, model.TalkTimeToMinutes),
            AudioAnalysisStatus = model.AudioAnalysisStatus?.Trim() ?? "DONE",
            ProcessDTimeUTC = now,
            ProcessBy = user,
            AnalysisDTimeUTC = now,
            AnalysisBy = user,
            AnalysisError = model.AnalysisError?.Trim(),
            AnalysisResult = model.AnalysisResult?.Trim(),
            AnalysisResultClient = model.AnalysisResultClient?.Trim(),
            AudioAnalysisStatusDtl = model.AudioAnalysisStatusDtl?.Trim() ?? "PASS",
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.SvImpAudioAnalysisDtls.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu phân tích âm thanh '{row.AudioAnalysisCodeSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAudioAnalysisAsync(int id)
    {
        var item = await db.SvImpAudioAnalysisDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SoundImproveErr.Rpt_CallAnalysis_BySoundValue_SvImp_SvImprvAudioNotFound, $"Không tìm thấy #{id}.");
        db.SvImpAudioAnalysisDtls.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa phân tích âm thanh #{id}.");
    }
}
