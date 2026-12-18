using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CpnSurveyTicketResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicket? Data = null);
public record CpnSurveyTicketPage(List<CpnSurveyTicket> Items, int Total, int Page, int PageSize);
public record CpnSurveyTicketDetailView(CpnSurveyTicket Campaign, List<EtTicketCpnSurvey> Responses);

public record CpnSurveyTicketUpdateReq(
    string? CpnSvTicketName = null,
    string? SurveyScope = null,
    string? CompleteDate = null,
    string? TicketType = null,
    string? OrgIDCreate = null,
    string? OrgNameCreate = null,
    string? CpnSvTKStatus = null,
    string? AgentTicketTypeName = null,
    string? CustomerTicketTypeName = null);

public record EtTicketSurveyReq(
    string TicketID,
    string ColCode = "CSAT_SCORE",
    string? ColValue = null,
    string? ColCaption = null,
    string? RespondBy = null);

public record CpnZaloCampaignResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnZaloCampaign? Data = null);
public record CpnZaloCampaignPage(List<CpnZaloCampaign> Items, int Total, int Page, int PageSize);
public record CpnZaloCampaignDetailView(CpnZaloCampaign Campaign, List<CpnZaloCampaignDtl> Details);

public record CpnZaloCampaignUpdateReq(
    string? ZaloCpnName = null,
    string? CampaignTypeCode = null,
    string? ZaloSendType = null,
    string? SubFormCode = null,
    string? SubFormName = null,
    string? IDZNS = null,
    string? ZaloCpnStatus = null);

public record ZaloRecipientReq(
    string? CustomerCode,
    string? CustomerName,
    string CustomerPhone,
    string? ZaloUserID = null,
    string? SendJson = null);

public interface ICpnSurveyZaloService
{
    // Cpn_SurveyTicket
    Task<CpnSurveyTicketPage> SearchSurveyTicketsAsync(string? cpnSvTicketCode = null, string? cpnSvTicketName = null, string? status = null, string? ticketType = null, int page = 1, int pageSize = 20);
    Task<CpnSurveyTicketDetailView?> GetSurveyTicketDetailAsync(string code);
    Task<CpnSurveyTicketResult> CreateSurveyTicketAsync(CpnSurveyTicket model, string currentUser);
    Task<CpnSurveyTicketResult> UpdateSurveyTicketAsync(string code, CpnSurveyTicketUpdateReq req, string currentUser);
    Task<CpnSurveyTicketResult> ApproveSurveyTicketAsync(string code, string currentUser);
    Task<CpnSurveyTicketResult> DeleteSurveyTicketAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketCpnSurvey? Data)> RecordTicketSurveyAsync(string code, EtTicketSurveyReq req, string currentUser);

    // Cpn_ZaloCampaign
    Task<CpnZaloCampaignPage> SearchZaloCampaignsAsync(string? zaloCpnCode = null, string? zaloCpnName = null, string? status = null, string? zaloSendType = null, int page = 1, int pageSize = 20);
    Task<CpnZaloCampaignDetailView?> GetZaloCampaignDetailAsync(string code);
    Task<CpnZaloCampaignResult> CreateZaloCampaignAsync(CpnZaloCampaign model, string currentUser);
    Task<CpnZaloCampaignResult> UpdateZaloCampaignAsync(string code, CpnZaloCampaignUpdateReq req, string currentUser);
    Task<CpnZaloCampaignResult> ApproveAndSendZaloCampaignAsync(string code, string currentUser);
    Task<CpnZaloCampaignResult> DeleteZaloCampaignAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnZaloCampaignDtl? Data)> AddZaloRecipientAsync(string code, ZaloRecipientReq req, string currentUser);
}

/// <summary>
/// Tầng nghiệp vụ Chiến dịch khảo sát eTicket &amp; Chiến dịch Zalo OA/ZNS — port 1:1
/// <c>Cpn_SurveyTicket</c>, <c>ET_TicketCpnSurvey</c>, <c>Cpn_ZaloCampaign</c>, <c>Cpn_ZaloCampaignDtl</c>.
/// </summary>
public partial class CpnSurveyZaloService(AppDbContext db) : ICpnSurveyZaloService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    [GeneratedRegex(@"^(0|\+?84)\d{8,10}$")]
    private static partial Regex VnPhoneRegex();

    private static bool IsValidDate(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return true;
        return DateTime.TryParse(s.Trim(), out _);
    }

    // ════════════════════════════════════ Cpn_SurveyTicket ════════════════════════════════════

    public async Task<CpnSurveyTicketPage> SearchSurveyTicketsAsync(
        string? cpnSvTicketCode = null, string? cpnSvTicketName = null,
        string? status = null, string? ticketType = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.CpnSurveyTickets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(cpnSvTicketCode))
        {
            var code = cpnSvTicketCode.Trim();
            query = query.Where(x => x.CpnSvTicketCode == code);
        }
        if (!string.IsNullOrWhiteSpace(cpnSvTicketName))
        {
            var m = MauLike(cpnSvTicketName);
            query = query.Where(x => EF.Functions.Like(x.CpnSvTicketName, m));
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.CpnSvTKStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(ticketType))
        {
            var tt = ticketType.Trim();
            query = query.Where(x => x.TicketType == tt);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new CpnSurveyTicketPage(items, total, page, pageSize);
    }

    public async Task<CpnSurveyTicketDetailView?> GetSurveyTicketDetailAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var c = code.Trim();
        var item = await db.CpnSurveyTickets.FirstOrDefaultAsync(x => x.CpnSvTicketCode == c);
        if (item == null) return null;
        var rows = await db.EtTicketCpnSurveys
            .Where(x => x.CpnSvTicketCode == c)
            .OrderByDescending(x => x.Id)
            .AsNoTracking().ToListAsync();
        return new CpnSurveyTicketDetailView(item, rows);
    }

    public async Task<CpnSurveyTicketResult> CreateSurveyTicketAsync(CpnSurveyTicket model, string currentUser)
    {
        if (model == null)
            return new(false, 400, CpnSurveyZaloErr.CpnSurveyTicketCreate_InvalidInput, "Dữ liệu chiến dịch khảo sát không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.CpnSvTicketCode))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "Mã chiến dịch khảo sát (CpnSvTicketCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.CpnSvTicketName))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketName, "Tên chiến dịch khảo sát (CpnSvTicketName) không được để trống.");

        var code = model.CpnSvTicketCode.Trim();
        var name = model.CpnSvTicketName.Trim();
        if (code.Length > 50)
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "CpnSvTicketCode tối đa 50 ký tự.");
        if (name.Length > 250)
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketName, "CpnSvTicketName tối đa 250 ký tự.");

        var scope = string.IsNullOrWhiteSpace(model.SurveyScope) ? CpnSurveyZaloConst.SCOPE_ALL : model.SurveyScope.Trim();
        if (!CpnSurveyZaloConst.SurveyScopes.Any(s => s.Code == scope))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidSurveyScope, $"Phạm vi khảo sát '{scope}' không hợp lệ.");

        var status = string.IsNullOrWhiteSpace(model.CpnSvTKStatus) ? CpnSurveyZaloConst.STATUS_PENDING : model.CpnSvTKStatus.Trim().ToUpperInvariant();
        if (!CpnSurveyZaloConst.ValidStatuses.Contains(status))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTKStatus, $"Trạng thái '{status}' không hợp lệ.");

        if (!IsValidDate(model.CompleteDate))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCompleteDate, "CompleteDate phải là ngày hợp lệ (yyyy-MM-dd).");

        if (await db.CpnSurveyTickets.AnyAsync(x => x.CpnSvTicketCode == code))
            return new(false, 409, CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyExist, $"Mã chiến dịch khảo sát '{code}' đã tồn tại.");

        var now = NowStr();
        var entity = new CpnSurveyTicket
        {
            CpnSvTicketCode = code,
            NetworkID = model.NetworkID?.Trim(),
            CpnSvTicketName = name,
            SurveyScope = scope,
            CompleteDate = string.IsNullOrWhiteSpace(model.CompleteDate) ? null : model.CompleteDate.Trim(),
            QtyTicket = Math.Max(0, model.QtyTicket),
            QtySent = Math.Max(0, model.QtySent),
            QtyRespond = Math.Max(0, model.QtyRespond),
            DeploySuccessRate = model.DeploySuccessRate,
            SatisfactionRate = model.SatisfactionRate,
            TicketType = string.IsNullOrWhiteSpace(model.TicketType) ? null : model.TicketType.Trim(),
            OrgIDCreate = string.IsNullOrWhiteSpace(model.OrgIDCreate) ? "ORG_DEFAULT" : model.OrgIDCreate.Trim(),
            OrgNameCreate = string.IsNullOrWhiteSpace(model.OrgNameCreate) ? "Trung tâm CSKH" : model.OrgNameCreate.Trim(),
            AgentTicketTypeName = model.AgentTicketTypeName?.Trim(),
            CustomerTicketTypeName = model.CustomerTicketTypeName?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = currentUser,
            CreateByName = model.CreateByName?.Trim() ?? currentUser,
            CpnSvTKStatus = status,
            ApproveDTimeUTC = status == CpnSurveyZaloConst.STATUS_APPROVE ? now : null,
            ApproveBy = status == CpnSurveyZaloConst.STATUS_APPROVE ? currentUser : null,
            ApproveByName = status == CpnSurveyZaloConst.STATUS_APPROVE ? currentUser : null,
            LogLUDTimeUTC = now,
            LogLUBy = currentUser
        };

        db.CpnSurveyTickets.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo chiến dịch khảo sát '{code}'.", entity);
    }

    public async Task<CpnSurveyTicketResult> UpdateSurveyTicketAsync(string code, CpnSurveyTicketUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "Thiếu mã chiến dịch.");

        var c = code.Trim();
        var item = await db.CpnSurveyTickets.FirstOrDefaultAsync(x => x.CpnSvTicketCode == c);
        if (item == null)
            return new(false, 404, CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound, $"Không tìm thấy chiến dịch khảo sát '{c}'.");

        if (req.CpnSvTicketName != null)
        {
            var n = req.CpnSvTicketName.Trim();
            if (string.IsNullOrEmpty(n) || n.Length > 250)
                return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketName, "CpnSvTicketName không hợp lệ.");
            item.CpnSvTicketName = n;
        }
        if (req.SurveyScope != null)
        {
            var sc = req.SurveyScope.Trim();
            if (!CpnSurveyZaloConst.SurveyScopes.Any(s => s.Code == sc))
                return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidSurveyScope, $"Phạm vi '{sc}' không hợp lệ.");
            item.SurveyScope = sc;
        }
        if (req.CompleteDate != null)
        {
            if (!IsValidDate(req.CompleteDate))
                return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCompleteDate, "CompleteDate không hợp lệ.");
            item.CompleteDate = string.IsNullOrWhiteSpace(req.CompleteDate) ? null : req.CompleteDate.Trim();
        }
        if (req.CpnSvTKStatus != null)
        {
            var st = req.CpnSvTKStatus.Trim().ToUpperInvariant();
            if (!CpnSurveyZaloConst.ValidStatuses.Contains(st))
                return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTKStatus, $"Trạng thái '{st}' không hợp lệ.");
            item.CpnSvTKStatus = st;
        }
        if (req.TicketType != null) item.TicketType = string.IsNullOrWhiteSpace(req.TicketType) ? null : req.TicketType.Trim();
        if (req.OrgIDCreate != null) item.OrgIDCreate = string.IsNullOrWhiteSpace(req.OrgIDCreate) ? item.OrgIDCreate : req.OrgIDCreate.Trim();
        if (req.OrgNameCreate != null) item.OrgNameCreate = string.IsNullOrWhiteSpace(req.OrgNameCreate) ? null : req.OrgNameCreate.Trim();
        if (req.AgentTicketTypeName != null) item.AgentTicketTypeName = string.IsNullOrWhiteSpace(req.AgentTicketTypeName) ? null : req.AgentTicketTypeName.Trim();
        if (req.CustomerTicketTypeName != null) item.CustomerTicketTypeName = string.IsNullOrWhiteSpace(req.CustomerTicketTypeName) ? null : req.CustomerTicketTypeName.Trim();

        var now = NowStr();
        item.LUDTimeUTC = now;
        item.LUBy = currentUser;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật chiến dịch khảo sát '{c}'.", item);
    }

    public async Task<CpnSurveyTicketResult> ApproveSurveyTicketAsync(string code, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "Thiếu mã chiến dịch.");

        var c = code.Trim();
        var item = await db.CpnSurveyTickets.FirstOrDefaultAsync(x => x.CpnSvTicketCode == c);
        if (item == null)
            return new(false, 404, CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound, $"Không tìm thấy chiến dịch khảo sát '{c}'.");

        if (item.CpnSvTKStatus != CpnSurveyZaloConst.STATUS_PENDING)
            return new(false, 409, CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_CpnSvTKStatusNotMatched,
                $"Chỉ chiến dịch ở trạng thái PENDING mới được duyệt (hiện tại: {item.CpnSvTKStatus}).");

        var now = NowStr();
        item.CpnSvTKStatus = CpnSurveyZaloConst.STATUS_APPROVE;
        item.ApproveDTimeUTC = now;
        item.ApproveBy = currentUser;
        item.ApproveByName = currentUser;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã duyệt chiến dịch khảo sát '{c}'.", item);
    }

    public async Task<CpnSurveyTicketResult> DeleteSurveyTicketAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "Thiếu mã chiến dịch.");

        var c = code.Trim();
        var item = await db.CpnSurveyTickets.FirstOrDefaultAsync(x => x.CpnSvTicketCode == c);
        if (item == null)
            return new(false, 404, CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound, $"Không tìm thấy chiến dịch khảo sát '{c}'.");

        var children = await db.EtTicketCpnSurveys.Where(x => x.CpnSvTicketCode == c).ToListAsync();
        if (children.Count > 0) db.EtTicketCpnSurveys.RemoveRange(children);
        db.CpnSurveyTickets.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa chiến dịch khảo sát '{c}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtTicketCpnSurvey? Data)> RecordTicketSurveyAsync(
        string code, EtTicketSurveyReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "Thiếu mã chiến dịch.", null);
        if (req == null || string.IsNullOrWhiteSpace(req.TicketID))
            return (false, 400, CpnSurveyZaloErr.ET_TicketCpnSurvey_Add_InvalidTicketID, "TicketID không được để trống.", null);
        if (string.IsNullOrWhiteSpace(req.ColCode))
            return (false, 400, CpnSurveyZaloErr.ET_TicketCpnSurvey_Add_ColCodeInvalid, "ColCode không được để trống.", null);

        var c = code.Trim();
        var cpn = await db.CpnSurveyTickets.FirstOrDefaultAsync(x => x.CpnSvTicketCode == c);
        if (cpn == null)
            return (false, 404, CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyNotFound, $"Không tìm thấy chiến dịch khảo sát '{c}'.", null);

        var tid = req.TicketID.Trim();
        var col = req.ColCode.Trim();
        var now = NowStr();

        var existing = await db.EtTicketCpnSurveys.FirstOrDefaultAsync(x =>
            x.CpnSvTicketCode == c && x.TicketID == tid && x.ColCode == col);

        if (existing == null)
        {
            existing = new EtTicketCpnSurvey
            {
                CpnSvTicketCode = c,
                TicketID = tid,
                ColCode = col,
                ColValue = req.ColValue?.Trim(),
                ColCaption = string.IsNullOrWhiteSpace(req.ColCaption) ? "Mức độ hài lòng (1-5)" : req.ColCaption.Trim(),
                ColDataType = "NUMBER",
                OrderIdx = 1,
                CreateDTimeUTC = now,
                CreateBy = currentUser,
                RespondDTimeUTC = string.IsNullOrWhiteSpace(req.ColValue) ? null : now,
                RespondBy = string.IsNullOrWhiteSpace(req.ColValue) ? null : (req.RespondBy ?? currentUser),
                LogLUDTimeUTC = now,
                LogLUBy = currentUser
            };
            db.EtTicketCpnSurveys.Add(existing);
        }
        else
        {
            existing.ColValue = req.ColValue?.Trim();
            if (!string.IsNullOrWhiteSpace(req.ColCaption)) existing.ColCaption = req.ColCaption.Trim();
            if (!string.IsNullOrWhiteSpace(req.ColValue))
            {
                existing.RespondDTimeUTC = now;
                existing.RespondBy = req.RespondBy ?? currentUser;
            }
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = currentUser;
        }

        await db.SaveChangesAsync();

        var allRows = await db.EtTicketCpnSurveys.AsNoTracking().Where(x => x.CpnSvTicketCode == c).ToListAsync();
        cpn.QtyTicket = allRows.Select(x => x.TicketID).Distinct().Count();
        cpn.QtySent = allRows.Count;
        var responded = allRows.Where(x => !string.IsNullOrWhiteSpace(x.ColValue)).ToList();
        cpn.QtyRespond = responded.Count;
        cpn.DeploySuccessRate = cpn.QtySent > 0 ? Math.Round((decimal)cpn.QtySent * 100m / Math.Max(1, cpn.QtyTicket), 2) : 0m;
        var numericScores = responded
            .Select(x => decimal.TryParse(x.ColValue, out var v) ? (decimal?)v : null)
            .Where(v => v.HasValue)
            .Select(v => v!.Value)
            .ToList();
        cpn.SatisfactionRate = numericScores.Count > 0
            ? Math.Round(numericScores.Average() * 20m, 2) // 5 điểm = 100%
            : 0m;
        cpn.LogLUDTimeUTC = now;
        cpn.LogLUBy = currentUser;
        await db.SaveChangesAsync();

        return (true, 200, null, $"Đã ghi nhận khảo sát cho phiếu '{tid}'.", existing);
    }

    // ════════════════════════════════════ Cpn_ZaloCampaign ════════════════════════════════════

    public async Task<CpnZaloCampaignPage> SearchZaloCampaignsAsync(
        string? zaloCpnCode = null, string? zaloCpnName = null,
        string? status = null, string? zaloSendType = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.CpnZaloCampaigns.AsQueryable();
        if (!string.IsNullOrWhiteSpace(zaloCpnCode))
        {
            var code = zaloCpnCode.Trim();
            query = query.Where(x => x.ZaloCpnCode == code);
        }
        if (!string.IsNullOrWhiteSpace(zaloCpnName))
        {
            var m = MauLike(zaloCpnName);
            query = query.Where(x => EF.Functions.Like(x.ZaloCpnName, m));
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.ZaloCpnStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(zaloSendType))
        {
            var t = zaloSendType.Trim();
            query = query.Where(x => x.ZaloSendType == t);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new CpnZaloCampaignPage(items, total, page, pageSize);
    }

    public async Task<CpnZaloCampaignDetailView?> GetZaloCampaignDetailAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var c = code.Trim();
        var item = await db.CpnZaloCampaigns.FirstOrDefaultAsync(x => x.ZaloCpnCode == c);
        if (item == null) return null;
        var details = await db.CpnZaloCampaignDtls
            .Where(x => x.ZaloCpnCode == c)
            .OrderBy(x => x.Idx)
            .ThenBy(x => x.Id)
            .AsNoTracking().ToListAsync();
        return new CpnZaloCampaignDetailView(item, details);
    }

    public async Task<CpnZaloCampaignResult> CreateZaloCampaignAsync(CpnZaloCampaign model, string currentUser)
    {
        if (model == null)
            return new(false, 400, CpnSurveyZaloErr.CpnZaloCampaignAdd_InvalidInput, "Dữ liệu chiến dịch Zalo không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.ZaloCpnCode))
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Add_InvalidZaloCpnCode, "Mã chiến dịch Zalo (ZaloCpnCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.ZaloCpnName))
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Add_InvalidZaloCpnName, "Tên chiến dịch Zalo (ZaloCpnName) không được để trống.");

        var code = model.ZaloCpnCode.Trim();
        var name = model.ZaloCpnName.Trim();
        if (code.Length > 50)
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Add_InvalidZaloCpnCode, "ZaloCpnCode tối đa 50 ký tự.");
        if (name.Length > 250)
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Add_InvalidZaloCpnName, "ZaloCpnName tối đa 250 ký tự.");

        var sendType = string.IsNullOrWhiteSpace(model.ZaloSendType) ? CpnSurveyZaloConst.ZALO_SEND_ZNS : model.ZaloSendType.Trim();
        if (!CpnSurveyZaloConst.ZaloSendTypes.Any(s => s.Code == sendType))
            return new(false, 400, CpnSurveyZaloErr.CpnZaloCampaignAdd_InvalidInput, $"Loại gửi Zalo '{sendType}' không hợp lệ.");

        var status = string.IsNullOrWhiteSpace(model.ZaloCpnStatus) ? CpnSurveyZaloConst.STATUS_PENDING : model.ZaloCpnStatus.Trim().ToUpperInvariant();
        if (!CpnSurveyZaloConst.ValidStatuses.Contains(status))
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnStatusNotMatched, $"Trạng thái '{status}' không hợp lệ.");

        if (await db.CpnZaloCampaigns.AnyAsync(x => x.ZaloCpnCode == code))
            return new(false, 409, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeExist, $"Mã chiến dịch Zalo '{code}' đã tồn tại.");

        var now = NowStr();
        var entity = new CpnZaloCampaign
        {
            ZaloCpnCode = code,
            ZaloCpnName = name,
            CampaignTypeCode = string.IsNullOrWhiteSpace(model.CampaignTypeCode) ? "ZALO" : model.CampaignTypeCode.Trim(),
            ZaloSendType = sendType,
            SubFormCode = string.IsNullOrWhiteSpace(model.SubFormCode) ? null : model.SubFormCode.Trim(),
            SubFormName = string.IsNullOrWhiteSpace(model.SubFormName) ? null : model.SubFormName.Trim(),
            IDZNS = string.IsNullOrWhiteSpace(model.IDZNS) ? null : model.IDZNS.Trim(),
            ZaloCpnStatus = status,
            CreateDTimeUTC = now,
            CreateBy = currentUser,
            ApproveDTimeUTC = status == CpnSurveyZaloConst.STATUS_APPROVE ? now : null,
            AprroveBy = status == CpnSurveyZaloConst.STATUS_APPROVE ? currentUser : null,
            LogLUDTimeUTC = now,
            LogLUBy = currentUser
        };

        db.CpnZaloCampaigns.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo chiến dịch Zalo '{code}'.", entity);
    }

    public async Task<CpnZaloCampaignResult> UpdateZaloCampaignAsync(string code, CpnZaloCampaignUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Update_InvalidZaloCpnCode, "Thiếu mã chiến dịch Zalo.");

        var c = code.Trim();
        var item = await db.CpnZaloCampaigns.FirstOrDefaultAsync(x => x.ZaloCpnCode == c);
        if (item == null)
            return new(false, 404, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound, $"Không tìm thấy chiến dịch Zalo '{c}'.");

        if (req.ZaloCpnName != null)
        {
            var n = req.ZaloCpnName.Trim();
            if (string.IsNullOrEmpty(n) || n.Length > 250)
                return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Update_InvalidZaloCpnName, "ZaloCpnName không hợp lệ.");
            item.ZaloCpnName = n;
        }
        if (req.ZaloSendType != null)
        {
            var st = req.ZaloSendType.Trim();
            if (!CpnSurveyZaloConst.ZaloSendTypes.Any(s => s.Code == st))
                return new(false, 400, CpnSurveyZaloErr.CpnZaloCampaignAdd_InvalidInput, $"Loại gửi '{st}' không hợp lệ.");
            item.ZaloSendType = st;
        }
        if (req.ZaloCpnStatus != null)
        {
            var status = req.ZaloCpnStatus.Trim().ToUpperInvariant();
            if (!CpnSurveyZaloConst.ValidStatuses.Contains(status))
                return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnStatusNotMatched, $"Trạng thái '{status}' không hợp lệ.");
            item.ZaloCpnStatus = status;
        }
        if (req.CampaignTypeCode != null) item.CampaignTypeCode = string.IsNullOrWhiteSpace(req.CampaignTypeCode) ? null : req.CampaignTypeCode.Trim();
        if (req.SubFormCode != null) item.SubFormCode = string.IsNullOrWhiteSpace(req.SubFormCode) ? null : req.SubFormCode.Trim();
        if (req.SubFormName != null) item.SubFormName = string.IsNullOrWhiteSpace(req.SubFormName) ? null : req.SubFormName.Trim();
        if (req.IDZNS != null) item.IDZNS = string.IsNullOrWhiteSpace(req.IDZNS) ? null : req.IDZNS.Trim();

        var now = NowStr();
        item.LUDTimeUTC = now;
        item.LUBy = currentUser;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật chiến dịch Zalo '{c}'.", item);
    }

    public async Task<CpnZaloCampaignResult> ApproveAndSendZaloCampaignAsync(string code, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Update_InvalidZaloCpnCode, "Thiếu mã chiến dịch Zalo.");

        var c = code.Trim();
        var item = await db.CpnZaloCampaigns.FirstOrDefaultAsync(x => x.ZaloCpnCode == c);
        if (item == null)
            return new(false, 404, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound, $"Không tìm thấy chiến dịch Zalo '{c}'.");

        if (item.ZaloCpnStatus is CpnSurveyZaloConst.STATUS_CANCEL or CpnSurveyZaloConst.STATUS_FINISH)
            return new(false, 409, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnStatusNotMatched,
                $"Chiến dịch ở trạng thái '{item.ZaloCpnStatus}' không thể gửi thêm.");

        var now = NowStr();
        if (item.ZaloCpnStatus == CpnSurveyZaloConst.STATUS_PENDING)
        {
            item.ApproveDTimeUTC = now;
            item.AprroveBy = currentUser;
        }

        var dtls = await db.CpnZaloCampaignDtls.Where(x => x.ZaloCpnCode == c).ToListAsync();
        foreach (var d in dtls.Where(x => !x.FlagSentZalo))
        {
            d.FlagSentZalo = true;
            d.SentDTimeUTC = now;
            d.SentBy = currentUser;
            d.FlagSentSuccess = VnPhoneRegex().IsMatch(d.CustomerPhone);
            d.ZaloCpnDtlStatus = d.FlagSentSuccess ? "SENT_OK" : "SENT_FAIL";
            d.SendError = d.FlagSentSuccess ? null : "SĐT không hợp lệ";
            d.TrackingId ??= $"TRK_{c}_{d.Idx}";
            d.LogLUDTimeUTC = now;
            d.LogLUBy = currentUser;
        }

        RecalcZaloStats(item, dtls);
        item.ZaloCpnStatus = dtls.Count > 0 && item.QtyNotSent == 0 ? CpnSurveyZaloConst.STATUS_FINISH : CpnSurveyZaloConst.STATUS_APPROVE;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã duyệt và gửi chiến dịch Zalo '{c}' ({item.QtySent}/{item.QtyMsg} tin).", item);
    }

    public async Task<CpnZaloCampaignResult> DeleteZaloCampaignAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Delete_InvalidZaloCpnCode, "Thiếu mã chiến dịch Zalo.");

        var c = code.Trim();
        var item = await db.CpnZaloCampaigns.FirstOrDefaultAsync(x => x.ZaloCpnCode == c);
        if (item == null)
            return new(false, 404, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound, $"Không tìm thấy chiến dịch Zalo '{c}'.");

        var dtls = await db.CpnZaloCampaignDtls.Where(x => x.ZaloCpnCode == c).ToListAsync();
        if (dtls.Count > 0) db.CpnZaloCampaignDtls.RemoveRange(dtls);
        db.CpnZaloCampaigns.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa chiến dịch Zalo '{c}'.");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnZaloCampaignDtl? Data)> AddZaloRecipientAsync(
        string code, ZaloRecipientReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, CpnSurveyZaloErr.Cpn_ZaloCampaign_Update_InvalidZaloCpnCode, "Thiếu mã chiến dịch Zalo.", null);
        if (req == null || string.IsNullOrWhiteSpace(req.CustomerPhone) || !VnPhoneRegex().IsMatch(req.CustomerPhone.Trim()))
            return (false, 400, CpnSurveyZaloErr.CpnZaloCampaignDtlImport_InvalidCustomerPhone, "Số điện thoại khách hàng không hợp lệ.", null);

        var c = code.Trim();
        var cpn = await db.CpnZaloCampaigns.FirstOrDefaultAsync(x => x.ZaloCpnCode == c);
        if (cpn == null)
            return (false, 404, CpnSurveyZaloErr.Cpn_ZaloCampaign_CheckDB_ZaloCpnCodeNotFound, $"Không tìm thấy chiến dịch Zalo '{c}'.", null);

        var phone = req.CustomerPhone.Trim();
        if (await db.CpnZaloCampaignDtls.AnyAsync(x => x.ZaloCpnCode == c && x.CustomerPhone == phone))
            return (false, 409, CpnSurveyZaloErr.CpnZaloCampaignDtlImport_CustomerPhoneDuplicate, $"Số điện thoại '{phone}' đã tồn tại trong chiến dịch '{c}'.", null);

        var dtls = await db.CpnZaloCampaignDtls.AsNoTracking().Where(x => x.ZaloCpnCode == c).ToListAsync();
        var nextIdx = dtls.Count == 0 ? 1 : dtls.Max(x => x.Idx) + 1;
        var now = NowStr();

        var dtl = new CpnZaloCampaignDtl
        {
            ZaloCpnCode = c,
            Idx = nextIdx,
            CustomerCode = string.IsNullOrWhiteSpace(req.CustomerCode) ? null : req.CustomerCode.Trim(),
            CustomerCodeSys = string.IsNullOrWhiteSpace(req.CustomerCode) ? null : $"CUS_SYS_{req.CustomerCode.Trim()}",
            CustomerName = string.IsNullOrWhiteSpace(req.CustomerName) ? phone : req.CustomerName.Trim(),
            CustomerPhone = phone,
            ZaloUserID = string.IsNullOrWhiteSpace(req.ZaloUserID) ? null : req.ZaloUserID.Trim(),
            SendJson = req.SendJson,
            FlagSentZalo = false,
            FlagSentSuccess = false,
            ZaloCpnDtlStatus = "PENDING",
            LogLUDTimeUTC = now,
            LogLUBy = currentUser
        };

        db.CpnZaloCampaignDtls.Add(dtl);
        dtls.Add(dtl);
        RecalcZaloStats(cpn, dtls);
        cpn.LogLUDTimeUTC = now;
        cpn.LogLUBy = currentUser;
        await db.SaveChangesAsync();

        return (true, 200, null, $"Đã thêm khách hàng '{phone}' vào chiến dịch '{c}'.", dtl);
    }

    private static void RecalcZaloStats(CpnZaloCampaign cpn, List<CpnZaloCampaignDtl> dtls)
    {
        cpn.QtyMsg = dtls.Count;
        cpn.QtySent = dtls.Count(x => x.FlagSentZalo);
        cpn.QtyNotSent = dtls.Count(x => !x.FlagSentZalo);
        cpn.QtySuccess = dtls.Count(x => x.FlagSentSuccess);
        cpn.QtyNotSuccess = dtls.Count(x => x.FlagSentZalo && !x.FlagSentSuccess);
    }
}
