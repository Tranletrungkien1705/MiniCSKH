using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstTagResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTag? Data = null);

public record MstTagPage(List<MstTag> Items, int Total, int Page, int PageSize);

public record MstTagUpdateReq(
    string? TagName = null,
    string? TagType = null,
    string? Color = null,
    string? Desc = null,
    int? Status = null,
    string? NNTCode = null);

public interface IMstTagService
{
    Task<MstTagPage> SearchAsync(string? tagCode = null, string? tagName = null, string? tagType = null, int? status = null, int page = 1, int pageSize = 20);
    Task<MstTag?> GetByCodeAsync(string tagCode);
    Task<MstTagResult> CreateAsync(MstTag model, string currentUser);
    Task<MstTagResult> UpdateAsync(string tagCode, MstTagUpdateReq req, string currentUser);
    Task<MstTagResult> DeleteAsync(string tagCode);
}

/// <summary>
/// Tầng nghiệp vụ Quản lý Nhãn/Tag — port 1:1 <c>Mst_TagController.cs</c> (<c>Mst_Tag</c>).
/// </summary>
public partial class MstTagService(AppDbContext db) : IMstTagService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    [GeneratedRegex(@"^#([0-9A-Fa-f]{3}|[0-9A-Fa-f]{6}|[0-9A-Fa-f]{8})$")]
    private static partial Regex HexColorRegex();

    private static string? ValidateColor(string? color)
    {
        if (string.IsNullOrWhiteSpace(color)) return null;
        var c = color.Trim();
        if (c.Length > 50) return "Mã màu tối đa 50 ký tự.";
        return HexColorRegex().IsMatch(c) ? null : "Màu sắc phải ở định dạng mã hex hợp lệ (VD: #6d28d9).";
    }

    public async Task<MstTagPage> SearchAsync(
        string? tagCode = null, string? tagName = null, string? tagType = null, int? status = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.MstTags.AsQueryable();
        if (!string.IsNullOrWhiteSpace(tagCode))
        {
            var code = tagCode.Trim();
            query = query.Where(x => x.TagCode == code);
        }
        if (!string.IsNullOrWhiteSpace(tagName))
        {
            var m = MauLike(tagName);
            query = query.Where(x => EF.Functions.Like(x.TagName, m));
        }
        if (!string.IsNullOrWhiteSpace(tagType))
        {
            var t = tagType.Trim();
            query = query.Where(x => x.TagType == t);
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

        return new MstTagPage(items, total, page, pageSize);
    }

    public Task<MstTag?> GetByCodeAsync(string tagCode)
    {
        if (string.IsNullOrWhiteSpace(tagCode)) return Task.FromResult<MstTag?>(null);
        var code = tagCode.Trim();
        return db.MstTags.FirstOrDefaultAsync(x => x.TagCode == code);
    }

    public async Task<MstTagResult> CreateAsync(MstTag model, string currentUser)
    {
        if (model == null)
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, "Dữ liệu nhãn không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.TagCode))
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagID, "Mã nhãn (TagCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.TagName))
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagName, "Tên nhãn (TagName) không được để trống.");

        var code = model.TagCode.Trim();
        if (code.Length > 50)
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagID, "TagCode tối đa 50 ký tự.");
        var name = model.TagName.Trim();
        if (name.Length > 250)
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagName, "TagName tối đa 250 ký tự.");

        if (!MstTagConst.ValidStatuses.Contains(model.Status))
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, $"Trạng thái '{model.Status}' không hợp lệ (0/1).");

        var colorErr = ValidateColor(model.Color);
        if (colorErr != null)
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, colorErr);

        if (model.Desc != null && model.Desc.Trim().Length > 500)
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, "Mô tả tối đa 500 ký tự.");

        if (await db.MstTags.AnyAsync(x => x.TagCode == code))
            return new(false, 409, MstTagErr.Mst_Tag_CheckDB_TagIDExist, $"Mã nhãn '{code}' đã tồn tại.");

        model.TagCode = code;
        model.TagName = name;
        model.TagType = string.IsNullOrWhiteSpace(model.TagType) ? "GENERAL" : model.TagType.Trim();
        model.Color = string.IsNullOrWhiteSpace(model.Color) ? "#6d28d9" : model.Color.Trim();
        model.Desc = string.IsNullOrWhiteSpace(model.Desc) ? null : model.Desc.Trim();
        model.NNTCode = string.IsNullOrWhiteSpace(model.NNTCode) ? null : model.NNTCode.Trim();
        model.CreatedBy = currentUser;
        model.CreatedDate = DateTime.Now;
        model.ModifiedBy = null;
        model.ModifiedDate = null;

        db.MstTags.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo nhãn '{model.TagCode}'.", model);
    }

    public async Task<MstTagResult> UpdateAsync(string tagCode, MstTagUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(tagCode))
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagID, "Thiếu mã nhãn.");

        var existing = await GetByCodeAsync(tagCode);
        if (existing == null)
            return new(false, 404, MstTagErr.Mst_Tag_CheckDB_TagIDNotFound, $"Không tìm thấy nhãn '{tagCode}'.");

        if (req.TagName != null)
        {
            if (string.IsNullOrWhiteSpace(req.TagName))
                return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagName, "Tên nhãn không được để trống.");
            if (req.TagName.Trim().Length > 250)
                return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagName, "TagName tối đa 250 ký tự.");
        }

        if (req.Color != null)
        {
            var colorErr = ValidateColor(req.Color);
            if (colorErr != null)
                return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, colorErr);
        }

        if (req.Desc != null && req.Desc.Trim().Length > 500)
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, "Mô tả tối đa 500 ký tự.");

        if (req.Status.HasValue && !MstTagConst.ValidStatuses.Contains(req.Status.Value))
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidInput, $"Trạng thái '{req.Status.Value}' không hợp lệ (0/1).");

        if (req.TagName != null) existing.TagName = req.TagName.Trim();
        if (req.TagType != null) existing.TagType = string.IsNullOrWhiteSpace(req.TagType) ? "GENERAL" : req.TagType.Trim();
        if (req.Color != null) existing.Color = string.IsNullOrWhiteSpace(req.Color) ? "#6d28d9" : req.Color.Trim();
        if (req.Desc != null) existing.Desc = string.IsNullOrWhiteSpace(req.Desc) ? null : req.Desc.Trim();
        if (req.Status.HasValue) existing.Status = req.Status.Value;
        if (req.NNTCode != null) existing.NNTCode = string.IsNullOrWhiteSpace(req.NNTCode) ? null : req.NNTCode.Trim();
        existing.ModifiedBy = currentUser;
        existing.ModifiedDate = DateTime.Now;

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật nhãn '{existing.TagCode}'.", existing);
    }

    public async Task<MstTagResult> DeleteAsync(string tagCode)
    {
        if (string.IsNullOrWhiteSpace(tagCode))
            return new(false, 400, MstTagErr.Mst_Tag_Create_InvalidTagID, "Thiếu mã nhãn.");

        var existing = await GetByCodeAsync(tagCode);
        if (existing == null)
            return new(false, 404, MstTagErr.Mst_Tag_CheckDB_TagIDNotFound, $"Không tìm thấy nhãn '{tagCode}'.");

        db.MstTags.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa nhãn '{existing.TagCode}'.");
    }
}
