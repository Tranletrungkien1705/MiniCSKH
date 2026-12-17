using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CpnCampaignResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaign? Data = null);
public record CpnCampaignCustomerResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignCustomer? Data = null);

public record CpnCampaignPage(List<CpnCampaign> Items, int Total, int Page, int PageSize);

public record CpnCampaignUpdateReq(
    string? CampaignName = null,
    string? CampaignType = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int? Status = null,
    string? Description = null);

public record CpnAssignCustomerReq(
    string CustomerCode = "",
    string? CustomerName = null,
    string? Phone = null,
    string? Email = null,
    string? AgentCode = null,
    int? CallStatus = null);

public record CpnSurveyReq(
    int? CallStatus = null,
    int? SurveyScore = null,
    string? SurveyComment = null);

public record CpnCampaignStats(
    string CampaignCode,
    int TotalAssigned,
    int PendingCount,
    int ContactedCount,
    int NoAnswerCount,
    int DeclinedCount,
    int SurveyedCount,
    double AvgScore);

public record CpnCampaignDetailView(
    CpnCampaign Campaign,
    List<CpnCampaignCustomer> Customers,
    CpnCampaignStats Stats);

public interface ICpnCampaignService
{
    Task<CpnCampaignPage> SearchAsync(string? campaignCode = null, string? campaignName = null, int? status = null, int page = 1, int pageSize = 20);
    Task<CpnCampaign?> GetByCodeAsync(string campaignCode);
    Task<CpnCampaignDetailView?> GetDetailAsync(string campaignCode);
    Task<CpnCampaignResult> CreateAsync(CpnCampaign model, string currentUser);
    Task<CpnCampaignResult> UpdateAsync(string campaignCode, CpnCampaignUpdateReq req, string currentUser);
    Task<CpnCampaignResult> DeleteAsync(string campaignCode);
    Task<CpnCampaignCustomerResult> AssignCustomerAsync(string campaignCode, CpnAssignCustomerReq req);
    Task<CpnCampaignCustomerResult> RecordSurveyAsync(string campaignCode, string customerCode, CpnSurveyReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignStats? Data)> GetStatsAsync(string campaignCode);
}

/// <summary>
/// Tầng nghiệp vụ Chiến dịch CSKH — port 1:1 <c>CpnCampaignController.cs</c>,
/// <c>CpnCampaignCustomerController.cs</c>, <c>CpnSurveyTicketController.cs</c>.
/// </summary>
public class CpnCampaignService(AppDbContext db) : ICpnCampaignService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    public async Task<CpnCampaignPage> SearchAsync(
        string? campaignCode = null, string? campaignName = null, int? status = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.CpnCampaigns.AsQueryable();
        if (!string.IsNullOrWhiteSpace(campaignCode))
        {
            var m = MauLike(campaignCode);
            query = query.Where(x => EF.Functions.Like(x.CampaignCode, m));
        }
        if (!string.IsNullOrWhiteSpace(campaignName))
        {
            var m = MauLike(campaignName);
            query = query.Where(x => EF.Functions.Like(x.CampaignName, m));
        }
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new CpnCampaignPage(items, total, page, pageSize);
    }

    public Task<CpnCampaign?> GetByCodeAsync(string campaignCode)
    {
        if (string.IsNullOrWhiteSpace(campaignCode)) return Task.FromResult<CpnCampaign?>(null);
        var code = campaignCode.Trim();
        return db.CpnCampaigns.FirstOrDefaultAsync(x => x.CampaignCode == code);
    }

    public async Task<CpnCampaignDetailView?> GetDetailAsync(string campaignCode)
    {
        var c = await GetByCodeAsync(campaignCode);
        if (c == null) return null;
        var customers = await db.CpnCampaignCustomers
            .Where(x => x.CampaignCode == c.CampaignCode)
            .OrderByDescending(x => x.AssignedDate)
            .ThenByDescending(x => x.Id)
            .AsNoTracking().ToListAsync();
        var stats = BuildStats(c.CampaignCode, customers);
        return new CpnCampaignDetailView(c, customers, stats);
    }

    private static CpnCampaignStats BuildStats(string campaignCode, List<CpnCampaignCustomer> rows)
    {
        var scored = rows.Where(x => x.SurveyScore.HasValue).ToList();
        return new CpnCampaignStats(
            campaignCode,
            rows.Count,
            rows.Count(x => x.CallStatus == CpnCampaignConst.CALL_PENDING),
            rows.Count(x => x.CallStatus == CpnCampaignConst.CALL_CONTACTED),
            rows.Count(x => x.CallStatus == CpnCampaignConst.CALL_NO_ANSWER),
            rows.Count(x => x.CallStatus == CpnCampaignConst.CALL_DECLINED),
            scored.Count,
            scored.Count > 0 ? Math.Round(scored.Average(x => x.SurveyScore!.Value), 2) : 0);
    }

    public async Task<CpnCampaignResult> CreateAsync(CpnCampaign model, string currentUser)
    {
        if (model == null)
            return new(false, 400, CpnCampaignErr.InvalidInput, "Dữ liệu chiến dịch không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.CampaignCode))
            return new(false, 400, CpnCampaignErr.Campaign_EmptyCode, "Mã chiến dịch (CampaignCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.CampaignName))
            return new(false, 400, CpnCampaignErr.Campaign_EmptyName, "Tên chiến dịch (CampaignName) không được để trống.");

        var code = model.CampaignCode.Trim();
        if (code.Length > 50)
            return new(false, 400, CpnCampaignErr.InvalidInput, "CampaignCode tối đa 50 ký tự.");
        var name = model.CampaignName.Trim();
        if (name.Length > 250)
            return new(false, 400, CpnCampaignErr.InvalidInput, "CampaignName tối đa 250 ký tự.");

        if (model.StartDate > model.EndDate)
            return new(false, 400, CpnCampaignErr.Campaign_InvalidDate, "Ngày bắt đầu (StartDate) phải nhỏ hơn hoặc bằng ngày kết thúc (EndDate).");

        if (!CpnCampaignConst.ValidStatuses.Contains(model.Status))
            return new(false, 400, CpnCampaignErr.Campaign_InvalidStatus, $"Trạng thái '{model.Status}' không hợp lệ (0..4).");

        if (await db.CpnCampaigns.AnyAsync(x => x.CampaignCode == code))
            return new(false, 409, CpnCampaignErr.Campaign_Existed, $"Mã chiến dịch '{code}' đã tồn tại.");

        model.CampaignCode = code;
        model.CampaignName = name;
        model.CampaignType = string.IsNullOrWhiteSpace(model.CampaignType) ? "CALL" : model.CampaignType.Trim().ToUpperInvariant();
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        model.CreatedBy = currentUser;
        model.CreatedDate = DateTime.Now;
        model.ModifiedBy = null;
        model.ModifiedDate = null;

        db.CpnCampaigns.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo chiến dịch '{model.CampaignCode}'.", model);
    }

    public async Task<CpnCampaignResult> UpdateAsync(string campaignCode, CpnCampaignUpdateReq req, string currentUser)
    {
        var existing = await GetByCodeAsync(campaignCode);
        if (existing == null)
            return new(false, 404, CpnCampaignErr.Campaign_NotFound, $"Không tìm thấy chiến dịch '{campaignCode}'.");

        if (req.CampaignName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CampaignName))
                return new(false, 400, CpnCampaignErr.Campaign_EmptyName, "Tên chiến dịch không được để trống.");
            if (req.CampaignName.Trim().Length > 250)
                return new(false, 400, CpnCampaignErr.InvalidInput, "CampaignName tối đa 250 ký tự.");
        }

        var nextStart = req.StartDate ?? existing.StartDate;
        var nextEnd = req.EndDate ?? existing.EndDate;
        if (nextStart > nextEnd)
            return new(false, 400, CpnCampaignErr.Campaign_InvalidDate, "Ngày bắt đầu (StartDate) phải nhỏ hơn hoặc bằng ngày kết thúc (EndDate).");

        if (req.Status.HasValue && !CpnCampaignConst.ValidStatuses.Contains(req.Status.Value))
            return new(false, 400, CpnCampaignErr.Campaign_InvalidStatus, $"Trạng thái '{req.Status.Value}' không hợp lệ (0..4).");

        if (req.CampaignName != null) existing.CampaignName = req.CampaignName.Trim();
        if (req.CampaignType != null && !string.IsNullOrWhiteSpace(req.CampaignType))
            existing.CampaignType = req.CampaignType.Trim().ToUpperInvariant();
        existing.StartDate = nextStart;
        existing.EndDate = nextEnd;
        if (req.Status.HasValue) existing.Status = req.Status.Value;
        if (req.Description != null) existing.Description = string.IsNullOrWhiteSpace(req.Description) ? null : req.Description.Trim();
        existing.ModifiedBy = currentUser;
        existing.ModifiedDate = DateTime.Now;

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật chiến dịch '{existing.CampaignCode}'.", existing);
    }

    public async Task<CpnCampaignResult> DeleteAsync(string campaignCode)
    {
        var existing = await GetByCodeAsync(campaignCode);
        if (existing == null)
            return new(false, 404, CpnCampaignErr.Campaign_NotFound, $"Không tìm thấy chiến dịch '{campaignCode}'.");

        var targets = await db.CpnCampaignCustomers.Where(x => x.CampaignCode == existing.CampaignCode).ToListAsync();
        if (targets.Count > 0) db.CpnCampaignCustomers.RemoveRange(targets);
        db.CpnCampaigns.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa chiến dịch '{existing.CampaignCode}'.");
    }

    public async Task<CpnCampaignCustomerResult> AssignCustomerAsync(string campaignCode, CpnAssignCustomerReq req)
    {
        var c = await GetByCodeAsync(campaignCode);
        if (c == null)
            return new(false, 404, CpnCampaignErr.Campaign_NotFound, $"Không tìm thấy chiến dịch '{campaignCode}'.");

        if (string.IsNullOrWhiteSpace(req.CustomerCode))
            return new(false, 400, MstCustomerErr.Customer_EmptyCode, "Thiếu mã khách hàng (CustomerCode).");

        var custCode = req.CustomerCode.Trim();
        var mstCust = await db.MstCustomers.FirstOrDefaultAsync(x => x.CustomerCode == custCode);
        var custName = !string.IsNullOrWhiteSpace(req.CustomerName) ? req.CustomerName.Trim() : mstCust?.CustomerName;
        if (string.IsNullOrWhiteSpace(custName))
            return new(false, 404, MstCustomerErr.Customer_NotFound, $"Không tìm thấy khách hàng '{custCode}'.");

        string? agentCode = null;
        string? agentName = null;
        if (!string.IsNullOrWhiteSpace(req.AgentCode))
        {
            var ac = req.AgentCode.Trim();
            var agent = await db.Agents.FirstOrDefaultAsync(a => a.Email == ac || a.Name == ac);
            if (agent == null)
                return new(false, 400, CpnCampaignErr.Campaign_InvalidAgent, $"Agent '{ac}' không tồn tại.");
            agentCode = agent.Email;
            agentName = agent.Name;
        }

        var callStatus = req.CallStatus ?? CpnCampaignConst.CALL_PENDING;
        if (!CpnCampaignConst.ValidCallStatuses.Contains(callStatus))
            return new(false, 400, CpnCampaignErr.InvalidInput, $"Trạng thái liên hệ '{callStatus}' không hợp lệ (0..3).");

        var existing = await db.CpnCampaignCustomers
            .FirstOrDefaultAsync(x => x.CampaignCode == c.CampaignCode && x.CustomerCode == custCode);

        if (existing != null)
        {
            existing.CustomerName = custName;
            if (req.Phone != null) existing.Phone = req.Phone.Trim();
            if (req.Email != null) existing.Email = req.Email.Trim();
            if (agentCode != null) { existing.AgentCode = agentCode; existing.AgentName = agentName; }
            if (req.CallStatus.HasValue) existing.CallStatus = callStatus;
            await db.SaveChangesAsync();
            return new(true, 200, null, $"Đã cập nhật phân bổ '{custCode}' trong chiến dịch '{c.CampaignCode}'.", existing);
        }

        var row = new CpnCampaignCustomer
        {
            CampaignCode = c.CampaignCode,
            CustomerCode = custCode,
            CustomerName = custName,
            Phone = string.IsNullOrWhiteSpace(req.Phone) ? mstCust?.Phone : req.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(req.Email) ? mstCust?.Email : req.Email.Trim(),
            AgentCode = agentCode,
            AgentName = agentName,
            CallStatus = callStatus,
            AssignedDate = DateTime.Now
        };
        db.CpnCampaignCustomers.Add(row);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã phân bổ '{custCode}' vào chiến dịch '{c.CampaignCode}'.", row);
    }

    public async Task<CpnCampaignCustomerResult> RecordSurveyAsync(string campaignCode, string customerCode, CpnSurveyReq req)
    {
        var c = await GetByCodeAsync(campaignCode);
        if (c == null)
            return new(false, 404, CpnCampaignErr.Campaign_NotFound, $"Không tìm thấy chiến dịch '{campaignCode}'.");

        var custCode = (customerCode ?? "").Trim();
        var row = await db.CpnCampaignCustomers
            .FirstOrDefaultAsync(x => x.CampaignCode == c.CampaignCode && x.CustomerCode == custCode);
        if (row == null)
            return new(false, 404, CpnCampaignErr.Campaign_CustomerNotFound, $"Khách hàng '{custCode}' chưa được phân bổ vào chiến dịch '{c.CampaignCode}'.");

        if (req.CallStatus.HasValue && !CpnCampaignConst.ValidCallStatuses.Contains(req.CallStatus.Value))
            return new(false, 400, CpnCampaignErr.InvalidInput, $"Trạng thái liên hệ '{req.CallStatus.Value}' không hợp lệ (0..3).");

        if (req.SurveyScore.HasValue && (req.SurveyScore.Value < 1 || req.SurveyScore.Value > 5))
            return new(false, 400, CpnCampaignErr.Campaign_InvalidSurveyScore, "Điểm khảo sát (SurveyScore) phải từ 1 đến 5.");

        if (req.CallStatus.HasValue) row.CallStatus = req.CallStatus.Value;
        if (req.SurveyScore.HasValue)
        {
            row.SurveyScore = req.SurveyScore.Value;
            row.CallStatus = CpnCampaignConst.CALL_CONTACTED;
            row.SurveyedDate = DateTime.Now;
        }
        if (req.SurveyComment != null) row.SurveyComment = string.IsNullOrWhiteSpace(req.SurveyComment) ? null : req.SurveyComment.Trim();

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã ghi nhận kết quả cho '{custCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnCampaignStats? Data)> GetStatsAsync(string campaignCode)
    {
        var c = await GetByCodeAsync(campaignCode);
        if (c == null)
            return (false, 404, CpnCampaignErr.Campaign_NotFound, $"Không tìm thấy chiến dịch '{campaignCode}'.", null);

        var rows = await db.CpnCampaignCustomers.Where(x => x.CampaignCode == c.CampaignCode).AsNoTracking().ToListAsync();
        return (true, 200, null, "OK", BuildStats(c.CampaignCode, rows));
    }
}
