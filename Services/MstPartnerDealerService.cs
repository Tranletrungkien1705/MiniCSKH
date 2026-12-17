using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstDealerPage(List<MstDealer> Items, int Total, int Page, int PageSize);
public record MstPartnerTypeUpdateReq(string? PartnerTypeName = null, string? FlagActive = null, string? NetworkID = null, string? TierCode = null, string? SlaSupportPriority = null, decimal? CommissionRatePct = null, string? WarrantyScope = null, string? Description = null);
public record MstBrandUpdateReq(string? BrandName = null, string? NetworkBrandCode = null, string? Remark = null, string? FlagActive = null, string? NetworkID = null);
public record MstDealerUpdateReq(string? DLName = null, string? DLType = null, string? ProvinceCode = null, string? DLAddress = null, string? DLPresentBy = null, string? DLEmail = null, string? DLPhoneNo = null, string? Remark = null, string? FlagActive = null, string? DLCodeParent = null, string? NetworkID = null, string? DLBUCode = null, string? DLBUPattern = null, string? DLLevel = null, string? DLGovIDNumber = null, string? FlagRoot = null, string? InvCode = null, string? PMType = null);

public interface IMstPartnerDealerService
{
    Task<List<MstPartnerType>> SearchPartnerTypesAsync(string? code = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPartnerType? Data)> CreatePartnerTypeAsync(MstPartnerType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPartnerType? Data)> UpdatePartnerTypeAsync(string code, MstPartnerTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePartnerTypeAsync(string code);

    Task<List<MstBrand>> SearchBrandsAsync(string? code = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBrand? Data)> CreateBrandAsync(MstBrand model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBrand? Data)> UpdateBrandAsync(string code, MstBrandUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBrandAsync(string code);

    Task<MstDealerPage> SearchDealersAsync(string? dlCode = null, string? name = null, string? provinceCode = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstDealer?> GetDealerAsync(string dlCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDealer? Data)> CreateDealerAsync(MstDealer model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDealer? Data)> UpdateDealerAsync(string dlCode, MstDealerUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDealerAsync(string dlCode);
}

public class MstPartnerDealerService(AppDbContext db) : IMstPartnerDealerService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstPartnerType>> SearchPartnerTypesAsync(string? code = null, string? name = null)
    {
        var q = db.MstPartnerTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.PartnerType == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.PartnerTypeName, pat)); }
        return await q.OrderBy(x => x.PartnerType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPartnerType? Data)> CreatePartnerTypeAsync(MstPartnerType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PartnerType) || string.IsNullOrWhiteSpace(model.PartnerTypeName))
            return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Mã và tên loại đối tác không được trống.", null);
        var code = model.PartnerType.Trim();
        if (await db.MstPartnerTypes.AnyAsync(x => x.PartnerType == code))
            return (false, 409, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeExist, $"Loại đối tác '{code}' đã tồn tại.", null);

        var row = new MstPartnerType
        {
            PartnerType = code,
            NetworkID = model.NetworkID?.Trim(),
            PartnerTypeName = model.PartnerTypeName.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            TierCode = model.TierCode?.Trim(),
            SlaSupportPriority = model.SlaSupportPriority?.Trim(),
            CommissionRatePct = model.CommissionRatePct,
            WarrantyScope = model.WarrantyScope?.Trim(),
            Description = model.Description?.Trim()
        };
        db.MstPartnerTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo loại đối tác '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPartnerType? Data)> UpdatePartnerTypeAsync(string code, MstPartnerTypeUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Thiếu PartnerType.", null);
        var c = code.Trim();
        var item = await db.MstPartnerTypes.FirstOrDefaultAsync(x => x.PartnerType == c);
        if (item == null) return (false, 404, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy loại đối tác '{c}'.", null);
        if (req.PartnerTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.PartnerTypeName))
                return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Tên loại đối tác không được rỗng.", null);
            item.PartnerTypeName = req.PartnerTypeName.Trim();
        }
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.TierCode != null) item.TierCode = req.TierCode.Trim();
        if (req.SlaSupportPriority != null) item.SlaSupportPriority = req.SlaSupportPriority.Trim();
        if (req.CommissionRatePct.HasValue) item.CommissionRatePct = req.CommissionRatePct.Value;
        if (req.WarrantyScope != null) item.WarrantyScope = req.WarrantyScope.Trim();
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật loại đối tác '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePartnerTypeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Thiếu PartnerType.");
        var c = code.Trim();
        var item = await db.MstPartnerTypes.FirstOrDefaultAsync(x => x.PartnerType == c);
        if (item == null) return (false, 404, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy '{c}'.");
        db.MstPartnerTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa loại đối tác '{c}'.");
    }

    public async Task<List<MstBrand>> SearchBrandsAsync(string? code = null, string? name = null)
    {
        var q = db.MstBrands.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.BrandCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.BrandName, pat)); }
        return await q.OrderBy(x => x.BrandCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBrand? Data)> CreateBrandAsync(MstBrand model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BrandCode) || string.IsNullOrWhiteSpace(model.BrandName))
            return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Mã và tên thương hiệu không được trống.", null);
        var code = model.BrandCode.Trim();
        if (await db.MstBrands.AnyAsync(x => x.BrandCode == code))
            return (false, 409, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeExist, $"Thương hiệu '{code}' đã tồn tại.", null);

        var row = new MstBrand
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            BrandCode = code,
            NetworkID = model.NetworkID?.Trim(),
            BrandName = model.BrandName.Trim(),
            NetworkBrandCode = model.NetworkBrandCode?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstBrands.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo thương hiệu '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstBrand? Data)> UpdateBrandAsync(string code, MstBrandUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Thiếu BrandCode.", null);
        var c = code.Trim();
        var item = await db.MstBrands.FirstOrDefaultAsync(x => x.BrandCode == c);
        if (item == null) return (false, 404, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy thương hiệu '{c}'.", null);
        if (req.BrandName != null)
        {
            if (string.IsNullOrWhiteSpace(req.BrandName))
                return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Tên thương hiệu không được rỗng.", null);
            item.BrandName = req.BrandName.Trim();
        }
        if (req.NetworkBrandCode != null) item.NetworkBrandCode = string.IsNullOrWhiteSpace(req.NetworkBrandCode) ? null : req.NetworkBrandCode.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật thương hiệu '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBrandAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Thiếu BrandCode.");
        var c = code.Trim();
        var item = await db.MstBrands.FirstOrDefaultAsync(x => x.BrandCode == c);
        if (item == null) return (false, 404, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy thương hiệu '{c}'.");
        db.MstBrands.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa thương hiệu '{c}'.");
    }

    public async Task<MstDealerPage> SearchDealersAsync(string? dlCode = null, string? name = null, string? provinceCode = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstDealers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(dlCode)) { var c = dlCode.Trim(); q = q.Where(x => x.DLCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.DLName, pat)); }
        if (!string.IsNullOrWhiteSpace(provinceCode)) { var p = provinceCode.Trim(); q = q.Where(x => x.ProvinceCode == p); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<MstDealer?> GetDealerAsync(string dlCode)
    {
        if (string.IsNullOrWhiteSpace(dlCode)) return Task.FromResult<MstDealer?>(null);
        var c = dlCode.Trim();
        return db.MstDealers.FirstOrDefaultAsync(x => x.DLCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDealer? Data)> CreateDealerAsync(MstDealer model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.DLCode) || string.IsNullOrWhiteSpace(model.DLName))
            return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Mã đại lý (DLCode) và tên đại lý (DLName) không được trống.", null);
        var code = model.DLCode.Trim();
        if (await db.MstDealers.AnyAsync(x => x.DLCode == code))
            return (false, 409, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeExist, $"Đại lý '{code}' đã tồn tại.", null);

        var row = new MstDealer
        {
            DLCode = code,
            DLCodeParent = model.DLCodeParent?.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            DLBUCode = model.DLBUCode?.Trim() ?? code,
            DLBUPattern = model.DLBUPattern?.Trim(),
            DLLevel = model.DLLevel?.Trim() ?? "1",
            ProvinceCode = model.ProvinceCode?.Trim(),
            DLName = model.DLName.Trim(),
            DLType = model.DLType?.Trim() ?? "DEALER",
            DLAddress = model.DLAddress?.Trim(),
            DLPresentBy = model.DLPresentBy?.Trim(),
            DLGovIDNumber = model.DLGovIDNumber?.Trim(),
            DLEmail = model.DLEmail?.Trim(),
            DLPhoneNo = model.DLPhoneNo?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            FlagRoot = model.FlagRoot?.Trim() ?? "0",
            InvCode = model.InvCode?.Trim(),
            PMType = model.PMType?.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstDealers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đại lý '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDealer? Data)> UpdateDealerAsync(string dlCode, MstDealerUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(dlCode)) return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Thiếu DLCode.", null);
        var c = dlCode.Trim();
        var item = await db.MstDealers.FirstOrDefaultAsync(x => x.DLCode == c);
        if (item == null) return (false, 404, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy đại lý '{c}'.", null);
        if (req.DLName != null)
        {
            if (string.IsNullOrWhiteSpace(req.DLName))
                return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Tên đại lý không được rỗng.", null);
            item.DLName = req.DLName.Trim();
        }
        if (req.DLCodeParent != null) item.DLCodeParent = string.IsNullOrWhiteSpace(req.DLCodeParent) ? null : req.DLCodeParent.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.DLBUCode != null) item.DLBUCode = string.IsNullOrWhiteSpace(req.DLBUCode) ? null : req.DLBUCode.Trim();
        if (req.DLBUPattern != null) item.DLBUPattern = string.IsNullOrWhiteSpace(req.DLBUPattern) ? null : req.DLBUPattern.Trim();
        if (req.DLLevel != null) item.DLLevel = string.IsNullOrWhiteSpace(req.DLLevel) ? null : req.DLLevel.Trim();
        if (req.DLType != null) item.DLType = string.IsNullOrWhiteSpace(req.DLType) ? null : req.DLType.Trim();
        if (req.ProvinceCode != null) item.ProvinceCode = string.IsNullOrWhiteSpace(req.ProvinceCode) ? null : req.ProvinceCode.Trim();
        if (req.DLAddress != null) item.DLAddress = string.IsNullOrWhiteSpace(req.DLAddress) ? null : req.DLAddress.Trim();
        if (req.DLPresentBy != null) item.DLPresentBy = string.IsNullOrWhiteSpace(req.DLPresentBy) ? null : req.DLPresentBy.Trim();
        if (req.DLGovIDNumber != null) item.DLGovIDNumber = string.IsNullOrWhiteSpace(req.DLGovIDNumber) ? null : req.DLGovIDNumber.Trim();
        if (req.DLEmail != null) item.DLEmail = string.IsNullOrWhiteSpace(req.DLEmail) ? null : req.DLEmail.Trim();
        if (req.DLPhoneNo != null) item.DLPhoneNo = string.IsNullOrWhiteSpace(req.DLPhoneNo) ? null : req.DLPhoneNo.Trim();
        if (req.FlagRoot != null) item.FlagRoot = string.IsNullOrWhiteSpace(req.FlagRoot) ? null : req.FlagRoot.Trim();
        if (req.InvCode != null) item.InvCode = string.IsNullOrWhiteSpace(req.InvCode) ? null : req.InvCode.Trim();
        if (req.PMType != null) item.PMType = string.IsNullOrWhiteSpace(req.PMType) ? null : req.PMType.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đại lý '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDealerAsync(string dlCode)
    {
        if (string.IsNullOrWhiteSpace(dlCode)) return (false, 400, MstPartnerDealerErr.Mst_PartnerType_Get, "Thiếu DLCode.");
        var c = dlCode.Trim();
        var item = await db.MstDealers.FirstOrDefaultAsync(x => x.DLCode == c);
        if (item == null) return (false, 404, MstPartnerDealerErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy đại lý '{c}'.");
        db.MstDealers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa đại lý '{c}'.");
    }
}
