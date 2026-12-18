using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record StSurveyFormPage(List<StSurveyForm> Items, int Total, int Page, int PageSize);
public record StSurveyFormUpdateReq(string? FrmSurveyName = null, string? FrmSurveyDesc = null, string? Remark = null, string? FlagActive = null);
public record SvCallSurveyUpdateReq(
    string? SurveyStatus = null,
    string? JsonSurveyInfo = null,
    string? SurveyBy = null,
    string? SurveyName = null,
    string? CallId = null,
    string? OrgIDCreate = null,
    string? AgentCodeCreate = null,
    string? ETScrTplCodeSys = null,
    string? OrgIDSurvey = null,
    string? AgentCodeSurvey = null,
    string? AgentNameSurvey = null,
    string? SurveyDate = null,
    string? cc_StartDTime = null,
    string? cc_RecFilePath = null);

public interface IStSurveyFormService
{
    Task<StSurveyFormPage> SearchFormsAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<StSurveyForm?> GetFormAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, StSurveyForm? Data)> CreateFormAsync(StSurveyForm model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, StSurveyForm? Data)> UpdateFormAsync(string code, StSurveyFormUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFormAsync(string code);

    Task<List<ConfigSurveyFormET>> ListConfigsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigSurveyFormET? Data)> SetConfigEtAsync(string frmSurveyCode, string user);

    Task<List<SvCallSurvey>> SearchCallSurveysAsync(string? status = null, string? agentCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvCallSurvey? Data)> CreateCallSurveyAsync(SvCallSurvey model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvCallSurvey? Data)> UpdateCallSurveyAsync(string surveyCode, SvCallSurveyUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvCallSurvey? Data)> RespondCallSurveyAsync(string surveyCode, SvCallSurveyUpdateReq req, string user);
}

public class StSurveyFormService(AppDbContext db) : IStSurveyFormService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<StSurveyFormPage> SearchFormsAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.StSurveyForms.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.FrmSurveyCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.FrmSurveyName, pat)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<StSurveyForm?> GetFormAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Task.FromResult<StSurveyForm?>(null);
        var c = code.Trim();
        return db.StSurveyForms.FirstOrDefaultAsync(x => x.FrmSurveyCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, StSurveyForm? Data)> CreateFormAsync(StSurveyForm model, string user)
    {
        if (model == null)
            return (false, 400, StSurveyFormErr.StSurveyFormCreate_InvalidInput, "Dữ liệu không hợp lệ.", null);
        if (string.IsNullOrWhiteSpace(model.FrmSurveyCode))
            return (false, 400, StSurveyFormErr.St_SurveyForm_Save_InvalidFrmSurveyCode, "Mã mẫu khảo sát (FrmSurveyCode) không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.FrmSurveyName))
            return (false, 400, StSurveyFormErr.St_SurveyForm_Save_InvalidFrmSurveyName, "Tên mẫu khảo sát (FrmSurveyName) không được trống.", null);

        var code = model.FrmSurveyCode.Trim();
        if (await db.StSurveyForms.AnyAsync(x => x.FrmSurveyCode == code))
            return (false, 409, StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyExist, $"Mẫu khảo sát '{code}' đã tồn tại.", null);

        var now = NowStr();
        var row = new StSurveyForm
        {
            FrmSurveyCode = code,
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            FrmSurveyName = model.FrmSurveyName.Trim(),
            FrmSurveyDesc = model.FrmSurveyDesc?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            CreateDTimeUTC = now,
            CreateBy = user,
            LUDTimeUTC = now,
            LUBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.StSurveyForms.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo mẫu khảo sát '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, StSurveyForm? Data)> UpdateFormAsync(string code, StSurveyFormUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, StSurveyFormErr.StSurveyFormUpdate_InvalidInput, "Thiếu FrmSurveyCode.", null);
        var c = code.Trim();
        var item = await db.StSurveyForms.FirstOrDefaultAsync(x => x.FrmSurveyCode == c);
        if (item == null) return (false, 404, StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyNotFound, $"Không tìm thấy mẫu '{c}'.", null);
        if (req.FrmSurveyName != null)
        {
            if (string.IsNullOrWhiteSpace(req.FrmSurveyName))
                return (false, 400, StSurveyFormErr.St_SurveyForm_Save_InvalidFrmSurveyName, "Tên mẫu không được rỗng.", null);
            item.FrmSurveyName = req.FrmSurveyName.Trim();
        }
        if (req.FrmSurveyDesc != null) item.FrmSurveyDesc = string.IsNullOrWhiteSpace(req.FrmSurveyDesc) ? null : req.FrmSurveyDesc.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        var now = NowStr();
        item.LUDTimeUTC = now;
        item.LUBy = user;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật mẫu '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFormAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, StSurveyFormErr.St_SurveyForm_Save_InvalidFrmSurveyCode, "Thiếu FrmSurveyCode.");
        var c = code.Trim();
        var item = await db.StSurveyForms.FirstOrDefaultAsync(x => x.FrmSurveyCode == c);
        if (item == null) return (false, 404, StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyNotFound, $"Không tìm thấy mẫu '{c}'.");
        if (!string.IsNullOrWhiteSpace(item.DTimeUsed))
            return (false, 409, StSurveyFormErr.St_SurveyForm_Save_FrmSurveyCodeUsed, $"Mẫu khảo sát '{c}' đã phát sinh dữ liệu sử dụng.");
        db.StSurveyForms.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa mẫu khảo sát '{c}'.");
    }

    public Task<List<ConfigSurveyFormET>> ListConfigsAsync() => db.ConfigSurveyFormEts.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ConfigSurveyFormET? Data)> SetConfigEtAsync(string frmSurveyCode, string user)
    {
        if (string.IsNullOrWhiteSpace(frmSurveyCode))
            return (false, 400, StSurveyFormErr.St_SurveyForm_Save_InvalidFrmSurveyCode, "Thiếu FrmSurveyCode.", null);
        var c = frmSurveyCode.Trim();
        var form = await db.StSurveyForms.FirstOrDefaultAsync(x => x.FrmSurveyCode == c);
        if (form == null)
            return (false, 404, StSurveyFormErr.St_SurveyForm_Save_FrmSurveyCodeNotFound, $"Không tìm thấy mẫu '{c}'.", null);

        var existing = await db.ConfigSurveyFormEts.FirstOrDefaultAsync(x => x.FrmSurveyCode == c);
        if (existing != null)
        {
            existing.FrmSurveyName = form.FrmSurveyName;
            existing.LogLUDTimeUTC = NowStr();
            existing.LogLUBy = user;
            await db.SaveChangesAsync();
            return (true, 200, null, $"Đã cập nhật cấu hình khảo sát eTicket '{c}'.", existing);
        }

        var row = new ConfigSurveyFormET
        {
            OrgID = string.IsNullOrWhiteSpace(form.OrgID) ? "ORG_DEFAULT" : form.OrgID.Trim(),
            FrmSurveyCode = c,
            NetworkID = form.NetworkID,
            FrmSurveyName = form.FrmSurveyName,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.ConfigSurveyFormEts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gắn mẫu khảo sát '{c}' cho eTicket.", row);
    }

    public async Task<List<SvCallSurvey>> SearchCallSurveysAsync(string? status = null, string? agentCode = null)
    {
        var q = db.SvCallSurveys.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status)) { var st = status.Trim(); q = q.Where(x => x.SurveyStatus == st); }
        if (!string.IsNullOrWhiteSpace(agentCode)) { var ac = agentCode.Trim(); q = q.Where(x => x.AgentCodeSurvey == ac); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvCallSurvey? Data)> CreateCallSurveyAsync(SvCallSurvey model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SurveyCode) || string.IsNullOrWhiteSpace(model.SurveyName))
            return (false, 400, StSurveyFormErr.StSurveyFormCreate_InvalidInput, "SurveyCode và SurveyName là bắt buộc.", null);
        var code = model.SurveyCode.Trim();
        if (await db.SvCallSurveys.AnyAsync(x => x.SurveyCode == code))
            return (false, 409, StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyExist, $"Khảo sát cuộc gọi '{code}' đã tồn tại.", null);

        var now = NowStr();
        var row = new SvCallSurvey
        {
            SurveyCode = code,
            SurveyName = model.SurveyName.Trim(),
            CallId = model.CallId?.Trim(),
            OrgIDCreate = model.OrgIDCreate?.Trim() ?? "ORG_DEFAULT",
            AgentCodeCreate = model.AgentCodeCreate?.Trim() ?? user,
            ETScrTplCodeSys = model.ETScrTplCodeSys?.Trim(),
            OrgIDSurvey = model.OrgIDSurvey?.Trim() ?? "ORG_DEFAULT",
            AgentCodeSurvey = model.AgentCodeSurvey?.Trim() ?? user,
            AgentNameSurvey = model.AgentNameSurvey?.Trim(),
            SurveyDate = string.IsNullOrWhiteSpace(model.SurveyDate) ? DateTime.Today.ToString("yyyy-MM-dd") : model.SurveyDate.Trim(),
            JsonSurveyInfo = model.JsonSurveyInfo?.Trim(),
            SurveyStatus = string.IsNullOrWhiteSpace(model.SurveyStatus) ? "PENDING" : model.SurveyStatus.Trim(),
            cc_StartDTime = model.cc_StartDTime?.Trim(),
            cc_RecFilePath = model.cc_RecFilePath?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.SvCallSurveys.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo khảo sát cuộc gọi '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvCallSurvey? Data)> UpdateCallSurveyAsync(string surveyCode, SvCallSurveyUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(surveyCode)) return (false, 400, StSurveyFormErr.StSurveyFormUpdate_InvalidInput, "Thiếu SurveyCode.", null);
        var c = surveyCode.Trim();
        var item = await db.SvCallSurveys.FirstOrDefaultAsync(x => x.SurveyCode == c);
        if (item == null) return (false, 404, StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyNotFound, $"Không tìm thấy khảo sát '{c}'.", null);

        if (req.SurveyName != null)
        {
            if (string.IsNullOrWhiteSpace(req.SurveyName))
                return (false, 400, StSurveyFormErr.StSurveyFormUpdate_InvalidInput, "SurveyName không được rỗng.", null);
            item.SurveyName = req.SurveyName.Trim();
        }
        if (req.CallId != null) item.CallId = string.IsNullOrWhiteSpace(req.CallId) ? null : req.CallId.Trim();
        if (req.OrgIDCreate != null) item.OrgIDCreate = string.IsNullOrWhiteSpace(req.OrgIDCreate) ? null : req.OrgIDCreate.Trim();
        if (req.AgentCodeCreate != null) item.AgentCodeCreate = string.IsNullOrWhiteSpace(req.AgentCodeCreate) ? null : req.AgentCodeCreate.Trim();
        if (req.ETScrTplCodeSys != null) item.ETScrTplCodeSys = string.IsNullOrWhiteSpace(req.ETScrTplCodeSys) ? null : req.ETScrTplCodeSys.Trim();
        if (req.OrgIDSurvey != null) item.OrgIDSurvey = string.IsNullOrWhiteSpace(req.OrgIDSurvey) ? null : req.OrgIDSurvey.Trim();
        if (req.AgentCodeSurvey != null) item.AgentCodeSurvey = req.AgentCodeSurvey.Trim();
        if (req.AgentNameSurvey != null) item.AgentNameSurvey = string.IsNullOrWhiteSpace(req.AgentNameSurvey) ? null : req.AgentNameSurvey.Trim();
        if (req.SurveyDate != null) item.SurveyDate = string.IsNullOrWhiteSpace(req.SurveyDate) ? null : req.SurveyDate.Trim();
        if (req.JsonSurveyInfo != null) item.JsonSurveyInfo = string.IsNullOrWhiteSpace(req.JsonSurveyInfo) ? null : req.JsonSurveyInfo.Trim();
        if (req.SurveyStatus != null && !string.IsNullOrWhiteSpace(req.SurveyStatus)) item.SurveyStatus = req.SurveyStatus.Trim();
        if (req.SurveyBy != null) item.SurveyBy = string.IsNullOrWhiteSpace(req.SurveyBy) ? null : req.SurveyBy.Trim();
        if (req.cc_StartDTime != null) item.cc_StartDTime = string.IsNullOrWhiteSpace(req.cc_StartDTime) ? null : req.cc_StartDTime.Trim();
        if (req.cc_RecFilePath != null) item.cc_RecFilePath = string.IsNullOrWhiteSpace(req.cc_RecFilePath) ? null : req.cc_RecFilePath.Trim();

        var now = NowStr();
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật khảo sát cuộc gọi '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SvCallSurvey? Data)> RespondCallSurveyAsync(string surveyCode, SvCallSurveyUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(surveyCode)) return (false, 400, StSurveyFormErr.StSurveyFormUpdate_InvalidInput, "Thiếu SurveyCode.", null);
        var c = surveyCode.Trim();
        var item = await db.SvCallSurveys.FirstOrDefaultAsync(x => x.SurveyCode == c);
        if (item == null) return (false, 404, StSurveyFormErr.St_SurveyForm_CheckDB_FrmSurveyNotFound, $"Không tìm thấy khảo sát '{c}'.", null);
        if (req.SurveyStatus != null) item.SurveyStatus = req.SurveyStatus.Trim();
        else item.SurveyStatus = "SURVEYED";
        if (req.JsonSurveyInfo != null) item.JsonSurveyInfo = req.JsonSurveyInfo.Trim();
        var now = NowStr();
        item.SurveyDTimeUTC = now;
        item.SurveyBy = string.IsNullOrWhiteSpace(req.SurveyBy) ? user : req.SurveyBy.Trim();
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi nhận phản hồi khảo sát '{c}'.", item);
    }
}
