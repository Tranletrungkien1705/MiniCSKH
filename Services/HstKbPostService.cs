using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record HstKbPostPage(List<HstKbPost> Items, int Total, int Page, int PageSize);
public record HstKbPostDetail(HstKbPost Post, List<HstKbPostCategory> Categories, List<HstKbPostTag> Tags);
public record HstKbPostUpdateReq(
    string? Title = null,
    string? Detail = null,
    string? DetailText = null,
    string? Synopsis = null,
    string? PostStatus = null,
    string? ShareType = null,
    bool? FlagEdit = null,
    bool? FlagShare = null,
    List<HstKbPostCategory>? Lst_Hst_KBPostCategory = null,
    List<HstKbPostTag>? Lst_Hst_KBPostTag = null);

public interface IHstKbPostService
{
    Task<HstKbPostPage> SearchHistoryAsync(string? hstPostNo = null, string? postCode = null, string? title = null, int page = 1, int pageSize = 20);
    Task<HstKbPostDetail?> GetDetailAsync(string hstPostNo);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, HstKbPost? Data)> CreateHistoryAsync(
        HstKbPost model, List<HstKbPostCategory>? categories, List<HstKbPostTag>? tags, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, HstKbPost? Data)> UpdateHistoryAsync(string hstPostNo, HstKbPostUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteHistoryAsync(string hstPostNo);
}

public class HstKbPostService(AppDbContext db) : IHstKbPostService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<HstKbPostPage> SearchHistoryAsync(string? hstPostNo = null, string? postCode = null, string? title = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.HstKbPosts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(hstPostNo)) { var h = hstPostNo.Trim(); q = q.Where(x => x.HstPostNo == h); }
        if (!string.IsNullOrWhiteSpace(postCode)) { var p = postCode.Trim(); q = q.Where(x => x.PostCode == p); }
        if (!string.IsNullOrWhiteSpace(title))
        {
            var pat = MauLike(title);
            q = q.Where(x => EF.Functions.Like(x.Title, pat));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public async Task<HstKbPostDetail?> GetDetailAsync(string hstPostNo)
    {
        if (string.IsNullOrWhiteSpace(hstPostNo)) return null;
        var h = hstPostNo.Trim();
        var post = await db.HstKbPosts.FirstOrDefaultAsync(x => x.HstPostNo == h);
        if (post == null) return null;
        var cats = await db.HstKbPostCategories.Where(x => x.HstPostNo == h).OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        var tags = await db.HstKbPostTags.Where(x => x.HstPostNo == h).OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        return new(post, cats, tags);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, HstKbPost? Data)> CreateHistoryAsync(
        HstKbPost model, List<HstKbPostCategory>? categories, List<HstKbPostTag>? tags, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.HstPostNo) || string.IsNullOrWhiteSpace(model.PostCode))
            return (false, 400, HstKbPostErr.KB_Post_Save_InvalidPostCode, "HstPostNo và PostCode không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.Title))
            return (false, 400, HstKbPostErr.KB_Post_Save_InvalidPostName, "Title không được trống.", null);

        var hNo = model.HstPostNo.Trim();
        if (await db.HstKbPosts.AnyAsync(x => x.HstPostNo == hNo))
            return (false, 409, HstKbPostErr.KB_Post_Create_InvalidInput, $"Bản lịch sử '{hNo}' đã tồn tại.", null);

        var now = NowStr();
        var srcOrg = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim();
        var row = new HstKbPost
        {
            HstPostNo = hNo,
            PostCode = model.PostCode.Trim(),
            SrcOrgID = srcOrg,
            NetworkID = model.NetworkID?.Trim(),
            Title = model.Title.Trim(),
            Detail = model.Detail?.Trim(),
            DetailText = model.DetailText?.Trim(),
            Synopsis = model.Synopsis?.Trim(),
            PostStatus = string.IsNullOrWhiteSpace(model.PostStatus) ? "PUBLISHED" : model.PostStatus.Trim(),
            ShareType = string.IsNullOrWhiteSpace(model.ShareType) ? "PUBLIC" : model.ShareType.Trim(),
            FlagEdit = model.FlagEdit,
            FlagShare = model.FlagShare,
            TotalView = Math.Max(0, model.TotalView),
            LastViewDTimeUTC = model.LastViewDTimeUTC,
            CreateDTimeUTC = model.CreateDTimeUTC ?? now,
            CreateBy = model.CreateBy ?? user,
            su_UserName = model.su_UserName ?? user,
            LogLUDTimeUTC = now,
            LogLUBy = user,
            kbc_CategoryCode = model.kbc_CategoryCode?.Trim(),
            kbc_CategoryName = model.kbc_CategoryName?.Trim(),
            EffectiveDateFrom = model.EffectiveDateFrom?.Trim(),
            EffectiveDateTo = model.EffectiveDateTo?.Trim(),
            PublishDTime = model.PublishDTime?.Trim() ?? now,
            HstActionType = string.IsNullOrWhiteSpace(model.HstActionType) ? "CREATE" : model.HstActionType.Trim(),
            HstDTimeUTC = now,
            HstBy = user
        };
        db.HstKbPosts.Add(row);

        if (categories != null)
        {
            foreach (var c in categories.Where(x => !string.IsNullOrWhiteSpace(x.CategoryCode)))
            {
                db.HstKbPostCategories.Add(new HstKbPostCategory
                {
                    HstPostNo = hNo,
                    CategoryCode = c.CategoryCode.Trim(),
                    PostCode = row.PostCode,
                    SrcOrgID = srcOrg,
                    NetworkID = row.NetworkID,
                    kbc_CategoryName = c.kbc_CategoryName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }
        if (tags != null)
        {
            foreach (var t in tags.Where(x => !string.IsNullOrWhiteSpace(x.TagID)))
            {
                db.HstKbPostTags.Add(new HstKbPostTag
                {
                    HstPostNo = hNo,
                    TagID = t.TagID.Trim(),
                    PostCode = row.PostCode,
                    SrcOrgID = srcOrg,
                    NetworkID = row.NetworkID,
                    mt_TagName = t.mt_TagName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu lịch sử bài viết '{hNo}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, HstKbPost? Data)> UpdateHistoryAsync(string hstPostNo, HstKbPostUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(hstPostNo))
            return (false, 400, HstKbPostErr.KB_Post_Update_InvalidInput, "Thiếu HstPostNo.", null);
        var hNo = hstPostNo.Trim();
        var item = await db.HstKbPosts.FirstOrDefaultAsync(x => x.HstPostNo == hNo);
        if (item == null)
            return (false, 404, HstKbPostErr.Hst_KBPost_Get, $"Không tìm thấy lịch sử '{hNo}'.", null);

        var now = NowStr();
        if (req.Title != null && !string.IsNullOrWhiteSpace(req.Title)) item.Title = req.Title.Trim();
        if (req.Detail != null) item.Detail = string.IsNullOrWhiteSpace(req.Detail) ? null : req.Detail.Trim();
        if (req.DetailText != null) item.DetailText = string.IsNullOrWhiteSpace(req.DetailText) ? null : req.DetailText.Trim();
        if (req.Synopsis != null) item.Synopsis = string.IsNullOrWhiteSpace(req.Synopsis) ? null : req.Synopsis.Trim();
        if (req.PostStatus != null && !string.IsNullOrWhiteSpace(req.PostStatus)) item.PostStatus = req.PostStatus.Trim();
        if (req.ShareType != null && !string.IsNullOrWhiteSpace(req.ShareType)) item.ShareType = req.ShareType.Trim();
        if (req.FlagEdit.HasValue) item.FlagEdit = req.FlagEdit.Value;
        if (req.FlagShare.HasValue) item.FlagShare = req.FlagShare.Value;

        if (req.Lst_Hst_KBPostCategory != null)
        {
            var oldCats = await db.HstKbPostCategories.Where(x => x.HstPostNo == hNo).ToListAsync();
            if (oldCats.Count > 0) db.HstKbPostCategories.RemoveRange(oldCats);
            foreach (var c in req.Lst_Hst_KBPostCategory.Where(x => !string.IsNullOrWhiteSpace(x.CategoryCode)))
            {
                db.HstKbPostCategories.Add(new HstKbPostCategory
                {
                    HstPostNo = hNo,
                    CategoryCode = c.CategoryCode.Trim(),
                    PostCode = item.PostCode,
                    SrcOrgID = item.SrcOrgID,
                    NetworkID = item.NetworkID,
                    kbc_CategoryName = c.kbc_CategoryName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }
        if (req.Lst_Hst_KBPostTag != null)
        {
            var oldTags = await db.HstKbPostTags.Where(x => x.HstPostNo == hNo).ToListAsync();
            if (oldTags.Count > 0) db.HstKbPostTags.RemoveRange(oldTags);
            foreach (var t in req.Lst_Hst_KBPostTag.Where(x => !string.IsNullOrWhiteSpace(x.TagID)))
            {
                db.HstKbPostTags.Add(new HstKbPostTag
                {
                    HstPostNo = hNo,
                    TagID = t.TagID.Trim(),
                    PostCode = item.PostCode,
                    SrcOrgID = item.SrcOrgID,
                    NetworkID = item.NetworkID,
                    mt_TagName = t.mt_TagName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật lịch sử '{hNo}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteHistoryAsync(string hstPostNo)
    {
        if (string.IsNullOrWhiteSpace(hstPostNo))
            return (false, 400, HstKbPostErr.KB_Post_Delete_InvalidInput, "Thiếu HstPostNo.");
        var hNo = hstPostNo.Trim();
        var item = await db.HstKbPosts.FirstOrDefaultAsync(x => x.HstPostNo == hNo);
        if (item == null)
            return (false, 404, HstKbPostErr.Hst_KBPost_Get, $"Không tìm thấy lịch sử '{hNo}'.");

        var cats = await db.HstKbPostCategories.Where(x => x.HstPostNo == hNo).ToListAsync();
        var tags = await db.HstKbPostTags.Where(x => x.HstPostNo == hNo).ToListAsync();
        if (cats.Count > 0) db.HstKbPostCategories.RemoveRange(cats);
        if (tags.Count > 0) db.HstKbPostTags.RemoveRange(tags);
        db.HstKbPosts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa lịch sử '{hNo}'.");
    }
}
