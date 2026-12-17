using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstCampaignTypeResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCampaignType? Data = null);
public record MstCampaignTypePage(List<MstCampaignType> Items, int Total, int Page, int PageSize);

public record MstCampaignTypeUpdateReq(
    string? CampaignTypeName = null,
    string? CampaignTypeDesc = null,
    string? Remark = null,
    string? FlagActive = null);

public interface IMstCampaignTypeService
{
    Task<MstCampaignTypePage> SearchAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstCampaignType?> GetByCodeAsync(string code);
    Task<MstCampaignTypeResult> CreateAsync(MstCampaignType model, string currentUser);
    Task<MstCampaignTypeResult> UpdateAsync(string code, MstCampaignTypeUpdateReq req, string currentUser);
    Task<MstCampaignTypeResult> DeleteAsync(string code);
}

/// <summary>Tầng nghiệp vụ Mst_CampaignType — port 1:1 TblMst_CampaignType.</summary>
public class MstCampaignTypeService(AppDbContext db) : IMstCampaignTypeService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<MstCampaignTypePage> SearchAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstCampaignTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CampaignTypeCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var p = MauLike(name); q = q.Where(x => EF.Functions.Like(x.CampaignTypeName, p) || EF.Functions.Like(x.CampaignTypeDesc ?? "", p)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new MstCampaignTypePage(items, total, page, pageSize);
    }

    public Task<MstCampaignType?> GetByCodeAsync(string code) =>
        string.IsNullOrWhiteSpace(code)
            ? Task.FromResult<MstCampaignType?>(null)
            : db.MstCampaignTypes.FirstOrDefaultAsync(x => x.CampaignTypeCode == code.Trim());

    public async Task<MstCampaignTypeResult> CreateAsync(MstCampaignType model, string currentUser)
    {
        if (model == null)
            return new(false, 400, MstCampaignTypeErr.Mst_CampaignType_Create_InvalidInput, "Dữ liệu loại chiến dịch không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.CampaignTypeCode))
            return new(false, 400, MstCampaignTypeErr.Mst_CampaignType_Save_InvalidCampaignTypeCode, "CampaignTypeCode không được trống.");
        if (string.IsNullOrWhiteSpace(model.CampaignTypeName))
            return new(false, 400, MstCampaignTypeErr.Mst_CampaignType_Save_InvalidCampaignTypeName, "CampaignTypeName không được trống.");

        var code = model.CampaignTypeCode.Trim();
        if (await db.MstCampaignTypes.AnyAsync(x => x.CampaignTypeCode == code))
            return new(false, 409, MstCampaignTypeErr.Mst_CampaignType_CheckDB_CampaignTypeCodeExist, $"Loại chiến dịch '{code}' đã tồn tại.");

        var entity = new MstCampaignType
        {
            CampaignTypeCode = code,
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            CampaignTypeName = model.CampaignTypeName.Trim(),
            CampaignTypeDesc = model.CampaignTypeDesc?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstCampaignTypes.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo loại chiến dịch '{code}'.", entity);
    }

    public async Task<MstCampaignTypeResult> UpdateAsync(string code, MstCampaignTypeUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, MstCampaignTypeErr.Mst_CampaignType_Update_InvalidInput, "Thiếu CampaignTypeCode.");
        var c = code.Trim();
        var item = await db.MstCampaignTypes.FirstOrDefaultAsync(x => x.CampaignTypeCode == c);
        if (item == null)
            return new(false, 404, MstCampaignTypeErr.Mst_CampaignType_CheckDB_CampaignTypeCodeNotFound, $"Không tìm thấy loại chiến dịch '{c}'.");

        if (req.CampaignTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CampaignTypeName))
                return new(false, 400, MstCampaignTypeErr.Mst_CampaignType_Save_InvalidCampaignTypeName, "CampaignTypeName không được rỗng.");
            item.CampaignTypeName = req.CampaignTypeName.Trim();
        }
        if (req.CampaignTypeDesc != null) item.CampaignTypeDesc = string.IsNullOrWhiteSpace(req.CampaignTypeDesc) ? null : req.CampaignTypeDesc.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật loại chiến dịch '{c}'.", item);
    }

    public async Task<MstCampaignTypeResult> DeleteAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, MstCampaignTypeErr.Mst_CampaignType_Delete_InvalidInput, "Thiếu CampaignTypeCode.");
        var c = code.Trim();
        var item = await db.MstCampaignTypes.FirstOrDefaultAsync(x => x.CampaignTypeCode == c);
        if (item == null)
            return new(false, 404, MstCampaignTypeErr.Mst_CampaignType_CheckDB_CampaignTypeCodeNotFound, $"Không tìm thấy loại chiến dịch '{c}'.");

        if (await db.CpnCampaigns.AnyAsync(x => x.CampaignType == c) || await db.CpnZaloCampaigns.AnyAsync(x => x.CampaignTypeCode == c))
            return new(false, 409, MstCampaignTypeErr.Mst_CampaignType_Save_Input_CampaignTypeCodeUsedInCampaign, $"Loại chiến dịch '{c}' đang được sử dụng trong chiến dịch, không thể xóa.");

        db.MstCampaignTypes.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa loại chiến dịch '{c}'.");
    }
}
