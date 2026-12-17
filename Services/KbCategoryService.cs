using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record KbCategoryPage(List<KbCategory> Items, int Total, int Page, int PageSize);
public record KbCategoryUpdateReq(string? CategoryName = null, string? CategoryParentCode = null, string? CategoryDesc = null, string? Slug = null, string? CateShareType = null, string? FlagActive = null);

public interface IKbCategoryService
{
    Task<KbCategoryPage> SearchCategoriesAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<KbCategory?> GetCategoryAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbCategory? Data)> CreateCategoryAsync(KbCategory model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbCategory? Data)> UpdateCategoryAsync(string code, KbCategoryUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCategoryAsync(string code);

    Task<List<KbPostCategory>> ListPostCategoriesAsync(string? postCode = null, string? categoryCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbPostCategory? Data)> AddPostCategoryAsync(string postCode, string categoryCode, string user, string? orgId = null, string? networkId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemovePostCategoryAsync(int id);

    Task<List<KbPostShareType>> ListPostShareTypesAsync(string? postCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbPostShareType? Data)> SetPostShareTypeAsync(string postCode, string cateShareType, string? remark, string user, string? orgId = null, string? networkId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemovePostShareTypeAsync(int id);
}

public class KbCategoryService(AppDbContext db) : IKbCategoryService
{
    private static readonly string[] ValidShareTypes = ["PUBLIC", "INTERNAL", "PARTNER"];
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<KbCategoryPage> SearchCategoriesAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.KbCategories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CategoryCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.CategoryName, pat)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CategoryCode).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<KbCategory?> GetCategoryAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Task.FromResult<KbCategory?>(null);
        var c = code.Trim();
        return db.KbCategories.FirstOrDefaultAsync(x => x.CategoryCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbCategory? Data)> CreateCategoryAsync(KbCategory model, string user)
    {
        if (model == null)
            return (false, 400, KbCategoryErr.KB_Category_Create_InvalidInput, "Dữ liệu danh mục không hợp lệ.", null);
        if (string.IsNullOrWhiteSpace(model.CategoryCode))
            return (false, 400, KbCategoryErr.KB_Category_Create_InvalidCategoryCode, "Mã danh mục (CategoryCode) không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.CategoryName))
            return (false, 400, KbCategoryErr.KB_Category_Create_InvalidCategoryName, "Tên danh mục (CategoryName) không được trống.", null);

        var code = model.CategoryCode.Trim();
        if (await db.KbCategories.AnyAsync(x => x.CategoryCode == code))
            return (false, 409, KbCategoryErr.KB_Category_CheckDB_CategoryCodeExist, $"Danh mục '{code}' đã tồn tại.", null);

        var share = string.IsNullOrWhiteSpace(model.CateShareType) ? "PUBLIC" : model.CateShareType.Trim().ToUpperInvariant();
        if (!ValidShareTypes.Contains(share))
            return (false, 400, KbCategoryErr.KB_Category_Save_CateShareTypeInvalid, "CateShareType phải là PUBLIC, INTERNAL hoặc PARTNER.", null);

        var now = NowStr();
        var row = new KbCategory
        {
            CategoryCode = code,
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            CategoryParentCode = model.CategoryParentCode?.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            CategoryName = model.CategoryName.Trim(),
            CategoryDesc = model.CategoryDesc?.Trim(),
            Slug = string.IsNullOrWhiteSpace(model.Slug) ? code.ToLowerInvariant() : model.Slug.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            CateShareType = share,
            CreateDTimeUTC = now,
            CreateBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.KbCategories.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo danh mục '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbCategory? Data)> UpdateCategoryAsync(string code, KbCategoryUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, KbCategoryErr.KB_Category_Update_InvalidInput, "Thiếu CategoryCode.", null);
        var c = code.Trim();
        var item = await db.KbCategories.FirstOrDefaultAsync(x => x.CategoryCode == c);
        if (item == null) return (false, 404, KbCategoryErr.KB_Category_CheckDB_CategoryCodeNotFound, $"Không tìm thấy danh mục '{c}'.", null);
        if (req.CategoryName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CategoryName))
                return (false, 400, KbCategoryErr.KB_Category_Update_InvalidCategoryName, "CategoryName không được rỗng.", null);
            item.CategoryName = req.CategoryName.Trim();
        }
        if (req.CategoryParentCode != null)
        {
            var p = req.CategoryParentCode.Trim();
            if (p == c) return (false, 400, KbCategoryErr.KB_Category_Update_InvalidCategoryParentCode, "Danh mục cha không được trùng chính nó.", null);
            item.CategoryParentCode = string.IsNullOrWhiteSpace(p) ? null : p;
        }
        if (req.CategoryDesc != null) item.CategoryDesc = string.IsNullOrWhiteSpace(req.CategoryDesc) ? null : req.CategoryDesc.Trim();
        if (req.Slug != null) item.Slug = string.IsNullOrWhiteSpace(req.Slug) ? null : req.Slug.Trim();
        if (req.CateShareType != null)
        {
            var s = req.CateShareType.Trim().ToUpperInvariant();
            if (!ValidShareTypes.Contains(s))
                return (false, 400, KbCategoryErr.KB_Category_Save_CateShareTypeInvalid, "CateShareType không hợp lệ.", null);
            item.CateShareType = s;
        }
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật danh mục '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCategoryAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, KbCategoryErr.KB_Category_Delete_InvalidInput, "Thiếu CategoryCode.");
        var c = code.Trim();
        var item = await db.KbCategories.FirstOrDefaultAsync(x => x.CategoryCode == c);
        if (item == null) return (false, 404, KbCategoryErr.KB_Category_CheckDB_CategoryCodeNotFound, $"Không tìm thấy danh mục '{c}'.");
        var maps = await db.KbPostCategories.Where(x => x.CategoryCode == c).ToListAsync();
        if (maps.Count > 0) db.KbPostCategories.RemoveRange(maps);
        db.KbCategories.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa danh mục '{c}'.");
    }

    public async Task<List<KbPostCategory>> ListPostCategoriesAsync(string? postCode = null, string? categoryCode = null)
    {
        var q = db.KbPostCategories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(postCode)) { var pc = postCode.Trim(); q = q.Where(x => x.PostCode == pc); }
        if (!string.IsNullOrWhiteSpace(categoryCode)) { var cc = categoryCode.Trim(); q = q.Where(x => x.CategoryCode == cc); }
        return await q.OrderBy(x => x.PostCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbPostCategory? Data)> AddPostCategoryAsync(string postCode, string categoryCode, string user, string? orgId = null, string? networkId = null)
    {
        if (string.IsNullOrWhiteSpace(postCode) || string.IsNullOrWhiteSpace(categoryCode))
            return (false, 400, KbCategoryErr.KB_Post_Save_Input_KB_PostCategoryTblNotFound, "PostCode và CategoryCode là bắt buộc.", null);
        var pc = postCode.Trim();
        var cc = categoryCode.Trim();
        var cat = await db.KbCategories.FirstOrDefaultAsync(x => x.CategoryCode == cc);
        if (cat == null) return (false, 404, KbCategoryErr.KB_Category_CheckDB_CategoryCodeNotFound, $"Danh mục '{cc}' không tồn tại.", null);

        var existing = await db.KbPostCategories.FirstOrDefaultAsync(x => x.PostCode == pc && x.CategoryCode == cc);
        if (existing != null) return (true, 200, null, $"Bài viết '{pc}' đã gắn danh mục '{cc}'.", existing);

        var row = new KbPostCategory
        {
            PostCode = pc,
            OrgID = string.IsNullOrWhiteSpace(orgId) ? "ORG_DEFAULT" : orgId.Trim(),
            CategoryCode = cc,
            NetworkID = string.IsNullOrWhiteSpace(networkId) ? cat.NetworkID : networkId.Trim(),
            kbc_CategoryName = cat.CategoryName,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.KbPostCategories.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gắn bài viết '{pc}' vào danh mục '{cc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemovePostCategoryAsync(int id)
    {
        var item = await db.KbPostCategories.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, KbCategoryErr.KB_Post_Save_Input_KB_PostCategoryTblNotFound, $"Không tìm thấy ánh xạ #{id}.");
        db.KbPostCategories.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã gỡ ánh xạ bài viết - danh mục.");
    }

    public async Task<List<KbPostShareType>> ListPostShareTypesAsync(string? postCode = null)
    {
        var q = db.KbPostShareTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(postCode)) { var pc = postCode.Trim(); q = q.Where(x => x.PostCode == pc); }
        return await q.OrderBy(x => x.PostCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbPostShareType? Data)> SetPostShareTypeAsync(string postCode, string cateShareType, string? remark, string user, string? orgId = null, string? networkId = null)
    {
        if (string.IsNullOrWhiteSpace(postCode) || string.IsNullOrWhiteSpace(cateShareType))
            return (false, 400, KbCategoryErr.KB_Post_Save_Input_KB_PostShareTypeTblInvalid, "PostCode và CateShareType là bắt buộc.", null);
        var share = cateShareType.Trim().ToUpperInvariant();
        if (!ValidShareTypes.Contains(share))
            return (false, 400, KbCategoryErr.KB_Post_Save_Input_KB_PostShareTypeTblInvalid, "CateShareType phải là PUBLIC, INTERNAL hoặc PARTNER.", null);
        var pc = postCode.Trim();
        var existing = await db.KbPostShareTypes.FirstOrDefaultAsync(x => x.PostCode == pc && x.CateShareType == share);
        if (existing != null)
        {
            existing.Remark = remark?.Trim() ?? existing.Remark;
            if (!string.IsNullOrWhiteSpace(orgId)) existing.OrgID = orgId.Trim();
            if (!string.IsNullOrWhiteSpace(networkId)) existing.NetworkID = networkId.Trim();
            existing.LogLUDTimeUTC = NowStr();
            existing.LogLUBy = user;
            await db.SaveChangesAsync();
            return (true, 200, null, $"Đã cập nhật chia sẻ '{pc}' → '{share}'.", existing);
        }

        var row = new KbPostShareType
        {
            PostCode = pc,
            OrgID = string.IsNullOrWhiteSpace(orgId) ? "ORG_DEFAULT" : orgId.Trim(),
            CateShareType = share,
            NetworkID = string.IsNullOrWhiteSpace(networkId) ? null : networkId.Trim(),
            Remark = remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.KbPostShareTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm chia sẻ '{pc}' → '{share}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemovePostShareTypeAsync(int id)
    {
        var item = await db.KbPostShareTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, KbCategoryErr.KB_Post_Save_Input_KB_PostShareTypeTblInvalid, $"Không tìm thấy chia sẻ #{id}.");
        db.KbPostShareTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã gỡ cấu hình chia sẻ.");
    }
}
