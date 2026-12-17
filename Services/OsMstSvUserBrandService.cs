using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record OsMstSvPrdCenterUserCreateReq(string UserCode, string UserName, string? UserPassword = null, string? UserPasswordNew = null, string? UserEmail = null, string? EffDTimeUTC = null, string? FlagActive = null);
public record OsMstSvPrdCenterUserUpdateReq(string? UserName = null, string? UserPassword = null, string? UserPasswordNew = null, string? UserEmail = null, string? EffDTimeUTC = null, string? FlagActive = null);

public record OsMstSvTvanUserCreateReq(string UserCode, string UserName, string? NetworkID = null, string? UserPassword = null, string? UserPasswordNew = null, string? UserEmail = null, string? EffDTimeUTC = null, string? FlagActive = null);
public record OsMstSvTvanUserUpdateReq(string? UserName = null, string? NetworkID = null, string? UserPassword = null, string? UserPasswordNew = null, string? UserEmail = null, string? EffDTimeUTC = null, string? FlagActive = null);

public record OsPrdCenterMstBrandUpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? BrandName = null, string? NetworkBrandCode = null, string? Remark = null, string? FlagActive = null);

public interface IOsMstSvUserBrandService
{
    Task<(List<OsMstSvPrdCenterUser> Items, int Total, int Page, int PageSize)> SearchPrdCenterUsersAsync(string? keyword = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvPrdCenterUser? Data)> CreatePrdCenterUserAsync(OsMstSvPrdCenterUserCreateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvPrdCenterUser? Data)> UpdatePrdCenterUserAsync(string userCode, OsMstSvPrdCenterUserUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePrdCenterUserAsync(string userCode);

    Task<List<OsMstSvTvanUser>> ListTvanUsersAsync(string? networkId = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvTvanUser? Data)> CreateTvanUserAsync(OsMstSvTvanUserCreateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvTvanUser? Data)> UpdateTvanUserAsync(string userCode, OsMstSvTvanUserUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTvanUserAsync(string userCode);

    Task<List<OsPrdCenterMstBrand>> ListBrandsAsync(string? brandCode = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsPrdCenterMstBrand? Data)> CreateBrandAsync(OsPrdCenterMstBrand model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsPrdCenterMstBrand? Data)> UpdateBrandAsync(string brandCode, OsPrdCenterMstBrandUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBrandAsync(string brandCode);
}

public class OsMstSvUserBrandService(AppDbContext db) : IOsMstSvUserBrandService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<(List<OsMstSvPrdCenterUser> Items, int Total, int Page, int PageSize)> SearchPrdCenterUsersAsync(string? keyword = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.OsMstSvPrdCenterUsers.AsNoTracking();
        if (flagActive is "0" or "1") q = q.Where(x => x.FlagActive == flagActive);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.UserCode, pat, "\\") || EF.Functions.Like(x.UserName, pat, "\\") || (x.UserEmail != null && EF.Functions.Like(x.UserEmail, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UserCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvPrdCenterUser? Data)> CreatePrdCenterUserAsync(OsMstSvPrdCenterUserCreateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.UserCode))
            return (false, 400, OsMstSvUserBrandErr.MstSv_Sys_User_Add_InvalidUserCode, "UserCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(req.UserName))
            return (false, 400, OsMstSvUserBrandErr.MstSv_Sys_User_Add_InvalidUserName, "UserName bắt buộc.", null);
        var code = req.UserCode.Trim();
        if (await db.OsMstSvPrdCenterUsers.AnyAsync(x => x.UserCode == code))
            return (false, 409, OsMstSvUserBrandErr.MstSv_Sys_User_CheckDB_UserExist, $"UserCode '{code}' đã tồn tại.", null);

        var now = NowStr();
        var row = new OsMstSvPrdCenterUser
        {
            UserCode = code,
            UserName = req.UserName.Trim(),
            UserPassword = req.UserPassword,
            UserPasswordNew = req.UserPasswordNew,
            UserEmail = req.UserEmail?.Trim(),
            CreateDTimeUTC = now,
            EffDTimeUTC = req.EffDTimeUTC?.Trim() ?? now,
            FlagActive = req.FlagActive is "0" or "1" ? req.FlagActive : "1",
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.OsMstSvPrdCenterUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo OS_MstSvPrdCenter_MstSv_Sys_User '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvPrdCenterUser? Data)> UpdatePrdCenterUserAsync(string userCode, OsMstSvPrdCenterUserUpdateReq req, string user)
    {
        var code = userCode?.Trim() ?? "";
        var item = await db.OsMstSvPrdCenterUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null)
            return (false, 404, OsMstSvUserBrandErr.MstSv_Sys_User_CheckDB_UserNotFound, $"Không tìm thấy UserCode '{code}'.", null);

        if (req.UserName != null) item.UserName = req.UserName.Trim();
        if (req.UserPassword != null) item.UserPassword = req.UserPassword;
        if (req.UserPasswordNew != null) item.UserPasswordNew = req.UserPasswordNew;
        if (req.UserEmail != null) item.UserEmail = req.UserEmail.Trim();
        if (req.EffDTimeUTC != null) item.EffDTimeUTC = req.EffDTimeUTC.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OS_MstSvPrdCenter_MstSv_Sys_User '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePrdCenterUserAsync(string userCode)
    {
        var code = userCode?.Trim() ?? "";
        var item = await db.OsMstSvPrdCenterUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null)
            return (false, 404, OsMstSvUserBrandErr.MstSv_Sys_User_CheckDB_UserNotFound, $"Không tìm thấy UserCode '{code}'.");
        db.OsMstSvPrdCenterUsers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OS_MstSvPrdCenter_MstSv_Sys_User '{code}'.");
    }

    public async Task<List<OsMstSvTvanUser>> ListTvanUsersAsync(string? networkId = null, string? keyword = null)
    {
        var q = db.OsMstSvTvanUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(networkId)) { var nw = networkId.Trim(); q = q.Where(x => x.NetworkID == nw); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.UserCode, pat, "\\") || EF.Functions.Like(x.UserName, pat, "\\"));
        }
        return await q.OrderBy(x => x.UserCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvTvanUser? Data)> CreateTvanUserAsync(OsMstSvTvanUserCreateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.UserCode))
            return (false, 400, OsMstSvUserBrandErr.MstSv_Sys_User_Add_InvalidUserCode, "UserCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(req.UserName))
            return (false, 400, OsMstSvUserBrandErr.MstSv_Sys_User_Add_InvalidUserName, "UserName bắt buộc.", null);
        var code = req.UserCode.Trim();
        if (await db.OsMstSvTvanUsers.AnyAsync(x => x.UserCode == code))
            return (false, 409, OsMstSvUserBrandErr.MstSv_Sys_User_CheckDB_UserExist, $"UserCode '{code}' đã tồn tại.", null);

        var now = NowStr();
        var row = new OsMstSvTvanUser
        {
            UserCode = code,
            UserName = req.UserName.Trim(),
            NetworkID = req.NetworkID?.Trim(),
            UserPassword = req.UserPassword,
            UserPasswordNew = req.UserPasswordNew,
            UserEmail = req.UserEmail?.Trim(),
            CreateDTimeUTC = now,
            EffDTimeUTC = req.EffDTimeUTC?.Trim() ?? now,
            FlagActive = req.FlagActive is "0" or "1" ? req.FlagActive : "1",
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.OsMstSvTvanUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo OS_MstSvTVAN_MstSv_Sys_User '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsMstSvTvanUser? Data)> UpdateTvanUserAsync(string userCode, OsMstSvTvanUserUpdateReq req, string user)
    {
        var code = userCode?.Trim() ?? "";
        var item = await db.OsMstSvTvanUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null)
            return (false, 404, OsMstSvUserBrandErr.MstSv_Sys_User_CheckDB_UserNotFound, $"Không tìm thấy UserCode '{code}'.", null);

        if (req.UserName != null) item.UserName = req.UserName.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.UserPassword != null) item.UserPassword = req.UserPassword;
        if (req.UserPasswordNew != null) item.UserPasswordNew = req.UserPasswordNew;
        if (req.UserEmail != null) item.UserEmail = req.UserEmail.Trim();
        if (req.EffDTimeUTC != null) item.EffDTimeUTC = req.EffDTimeUTC.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OS_MstSvTVAN_MstSv_Sys_User '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTvanUserAsync(string userCode)
    {
        var code = userCode?.Trim() ?? "";
        var item = await db.OsMstSvTvanUsers.FirstOrDefaultAsync(x => x.UserCode == code);
        if (item == null)
            return (false, 404, OsMstSvUserBrandErr.MstSv_Sys_User_CheckDB_UserNotFound, $"Không tìm thấy UserCode '{code}'.");
        db.OsMstSvTvanUsers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OS_MstSvTVAN_MstSv_Sys_User '{code}'.");
    }

    public async Task<List<OsPrdCenterMstBrand>> ListBrandsAsync(string? brandCode = null, string? keyword = null)
    {
        var q = db.OsPrdCenterMstBrands.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(brandCode)) { var b = brandCode.Trim(); q = q.Where(x => x.BrandCode == b); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.BrandCode, pat, "\\") || EF.Functions.Like(x.BrandName, pat, "\\"));
        }
        return await q.OrderBy(x => x.BrandCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsPrdCenterMstBrand? Data)> CreateBrandAsync(OsPrdCenterMstBrand model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BrandCode) || string.IsNullOrWhiteSpace(model.BrandName))
            return (false, 400, OsMstSvUserBrandErr.OS_PrdCenter_Mst_Brand_Create, "BrandCode và BrandName bắt buộc.", null);
        var code = model.BrandCode.Trim();
        if (await db.OsPrdCenterMstBrands.AnyAsync(x => x.BrandCode == code))
            return (false, 409, OsMstSvUserBrandErr.OS_PrdCenter_Mst_Brand_Create, $"BrandCode '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.BrandCode = code;
        model.BrandName = model.BrandName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.OsPrdCenterMstBrands.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo OS_PrdCenter_Mst_Brand '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsPrdCenterMstBrand? Data)> UpdateBrandAsync(string brandCode, OsPrdCenterMstBrandUpdateReq req, string user)
    {
        var code = brandCode?.Trim() ?? "";
        var item = await db.OsPrdCenterMstBrands.FirstOrDefaultAsync(x => x.BrandCode == code);
        if (item == null)
            return (false, 404, OsMstSvUserBrandErr.OS_PrdCenter_Mst_Brand_Get, $"Không tìm thấy BrandCode '{code}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.BrandName != null) item.BrandName = req.BrandName.Trim();
        if (req.NetworkBrandCode != null) item.NetworkBrandCode = req.NetworkBrandCode.Trim();
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OS_PrdCenter_Mst_Brand '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBrandAsync(string brandCode)
    {
        var code = brandCode?.Trim() ?? "";
        var item = await db.OsPrdCenterMstBrands.FirstOrDefaultAsync(x => x.BrandCode == code);
        if (item == null)
            return (false, 404, OsMstSvUserBrandErr.OS_PrdCenter_Mst_Brand_Delete, $"Không tìm thấy BrandCode '{code}'.");
        db.OsPrdCenterMstBrands.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OS_PrdCenter_Mst_Brand '{code}'.");
    }
}
