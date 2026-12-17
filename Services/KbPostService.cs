using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record KbPostResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, KbPost? Data = null);

public record KbPostPage(List<KbPost> Items, int Total, int Page, int PageSize);

public record KbPostUpdateReq(
    string? Title = null,
    string? Summary = null,
    string? Content = null,
    string? CategoryCode = null,
    bool? IsPublished = null);

public interface IKbPostService
{
    Task<KbPostPage> SearchAsync(string? title = null, string? categoryCode = null, bool? isPublished = null, string? q = null, int page = 1, int pageSize = 20);
    Task<KbPost?> GetByPostIdAsync(string postId, bool countView = false);
    Task<KbPost?> GetByIdAsync(int id, bool countView = false);
    Task<List<string>> GetCategoryCodesAsync();
    Task<KbPostResult> CreateAsync(KbPost model, string currentUser);
    Task<KbPostResult> UpdateAsync(string postId, KbPostUpdateReq req, string currentUser);
    Task<KbPostResult> TogglePublishAsync(string postId, string currentUser);
    Task<KbPostResult> DeleteAsync(string postId);
}

/// <summary>
/// Tầng nghiệp vụ Knowledge Base — port 1:1 <c>KbController.cs</c> (<c>KB_Post</c>).
/// </summary>
public class KbPostService(AppDbContext db) : IKbPostService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    public async Task<KbPostPage> SearchAsync(
        string? title = null, string? categoryCode = null, bool? isPublished = null, string? q = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.KbPosts.AsQueryable();
        if (!string.IsNullOrWhiteSpace(title))
        {
            var m = MauLike(title);
            query = query.Where(x => EF.Functions.Like(x.Title, m));
        }
        if (!string.IsNullOrWhiteSpace(categoryCode))
        {
            var cat = categoryCode.Trim().ToUpperInvariant();
            query = query.Where(x => x.CategoryCode == cat);
        }
        if (isPublished.HasValue)
            query = query.Where(x => x.IsPublished == isPublished.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var m = MauLike(q);
            query = query.Where(x =>
                EF.Functions.Like(x.PostId, m) ||
                EF.Functions.Like(x.Title, m) ||
                EF.Functions.Like(x.Summary ?? "", m) ||
                EF.Functions.Like(x.Content, m));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new KbPostPage(items, total, page, pageSize);
    }

    public async Task<KbPost?> GetByPostIdAsync(string postId, bool countView = false)
    {
        if (string.IsNullOrWhiteSpace(postId)) return null;
        var key = postId.Trim();
        var post = await db.KbPosts.FirstOrDefaultAsync(x => x.PostId == key);
        if (post != null && countView)
        {
            post.ViewCount++;
            await db.SaveChangesAsync();
        }
        return post;
    }

    public async Task<KbPost?> GetByIdAsync(int id, bool countView = false)
    {
        var post = await db.KbPosts.FirstOrDefaultAsync(x => x.Id == id);
        if (post != null && countView)
        {
            post.ViewCount++;
            await db.SaveChangesAsync();
        }
        return post;
    }

    public async Task<List<string>> GetCategoryCodesAsync()
    {
        var dbCats = await db.KbPosts.Select(x => x.CategoryCode).Distinct().ToListAsync();
        var all = KbPostConst.DefaultCategories.Select(c => c.Code).Concat(dbCats)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c)
            .ToList();
        return all;
    }

    public async Task<KbPostResult> CreateAsync(KbPost model, string currentUser)
    {
        if (model == null)
            return new(false, 400, KbPostErr.InvalidInput, "Dữ liệu bài viết không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.Title))
            return new(false, 400, KbPostErr.Kb_EmptyTitle, "Tiêu đề bài viết (Title) không được để trống.");

        var title = model.Title.Trim();
        if (title.Length > 250)
            return new(false, 400, KbPostErr.Kb_TitleTooLong, "Tiêu đề bài viết tối đa 250 ký tự.");

        string postId;
        if (string.IsNullOrWhiteSpace(model.PostId))
        {
            var seq = await db.KbPosts.CountAsync() + 1;
            postId = $"KB{DateTime.Now:yyMMdd}{seq:D4}";
            while (await db.KbPosts.AnyAsync(x => x.PostId == postId))
            {
                seq++;
                postId = $"KB{DateTime.Now:yyMMdd}{seq:D4}";
            }
        }
        else
        {
            postId = model.PostId.Trim();
            if (postId.Length > 50)
                return new(false, 400, KbPostErr.InvalidInput, "PostId tối đa 50 ký tự.");
            if (await db.KbPosts.AnyAsync(x => x.PostId == postId))
                return new(false, 409, KbPostErr.Kb_DuplicatePostId, $"Mã bài viết '{postId}' đã tồn tại.");
        }

        model.PostId = postId;
        model.Title = title;
        model.Summary = string.IsNullOrWhiteSpace(model.Summary) ? null : model.Summary.Trim();
        model.Content = model.Content?.Trim() ?? "";
        model.CategoryCode = string.IsNullOrWhiteSpace(model.CategoryCode) ? "CHUNG" : model.CategoryCode.Trim().ToUpperInvariant();
        model.CreatedBy = currentUser;
        model.CreatedDate = DateTime.Now;
        model.ModifiedBy = null;
        model.ModifiedDate = null;

        db.KbPosts.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo bài viết '{model.PostId}'.", model);
    }

    public async Task<KbPostResult> UpdateAsync(string postId, KbPostUpdateReq req, string currentUser)
    {
        var existing = await GetByPostIdAsync(postId);
        if (existing == null)
            return new(false, 404, KbPostErr.Kb_PostNotFound, $"Không tìm thấy bài viết '{postId}'.");

        if (req.Title != null)
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                return new(false, 400, KbPostErr.Kb_EmptyTitle, "Tiêu đề bài viết không được để trống.");
            if (req.Title.Trim().Length > 250)
                return new(false, 400, KbPostErr.Kb_TitleTooLong, "Tiêu đề bài viết tối đa 250 ký tự.");
            existing.Title = req.Title.Trim();
        }
        if (req.Summary != null) existing.Summary = string.IsNullOrWhiteSpace(req.Summary) ? null : req.Summary.Trim();
        if (req.Content != null) existing.Content = req.Content.Trim();
        if (req.CategoryCode != null && !string.IsNullOrWhiteSpace(req.CategoryCode))
            existing.CategoryCode = req.CategoryCode.Trim().ToUpperInvariant();
        if (req.IsPublished.HasValue) existing.IsPublished = req.IsPublished.Value;

        existing.ModifiedBy = currentUser;
        existing.ModifiedDate = DateTime.Now;

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật bài viết '{existing.PostId}'.", existing);
    }

    public async Task<KbPostResult> TogglePublishAsync(string postId, string currentUser)
    {
        var existing = await GetByPostIdAsync(postId);
        if (existing == null)
            return new(false, 404, KbPostErr.Kb_PostNotFound, $"Không tìm thấy bài viết '{postId}'.");
        existing.IsPublished = !existing.IsPublished;
        existing.ModifiedBy = currentUser;
        existing.ModifiedDate = DateTime.Now;
        await db.SaveChangesAsync();
        return new(true, 200, null, existing.IsPublished ? "Đã xuất bản bài viết." : "Đã chuyển về bản nháp.", existing);
    }

    public async Task<KbPostResult> DeleteAsync(string postId)
    {
        var existing = await GetByPostIdAsync(postId);
        if (existing == null)
            return new(false, 404, KbPostErr.Kb_PostNotFound, $"Không tìm thấy bài viết '{postId}'.");
        db.KbPosts.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa bài viết '{existing.PostId}'.");
    }
}
