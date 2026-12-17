using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstProvincePage(List<MstProvince> Items, int Total, int Page, int PageSize);
public record MstProvinceUpdateReq(string? ProvinceName = null, string? PostCode = null, string? CountryCode = null, string? FlagActive = null);
public record MstDistrictUpdateReq(string? DistrictName = null, string? ProvinceCode = null, string? FlagActive = null, string? ProvinceName = null, string? PostalCode = null, string? RegionCode = null, string? SlaZoneTier = null, string? ServiceHubCode = null);
public record MstWardUpdateReq(string? WardName = null, string? ProvinceCode = null, string? DistrictCode = null, string? FlagActive = null, string? NetworkID = null);
public record MstAreaUpdateReq(string? AreaName = null, string? AreaCodeParent = null, string? AreaBUCode = null, string? AreaDesc = null, string? FlagActive = null, string? AreaBUPattern = null, string? AreaLevel = null, string? NetworkID = null);

public interface IMstLocationService
{
    Task<MstProvincePage> SearchProvincesAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstProvince?> GetProvinceAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProvince? Data)> CreateProvinceAsync(MstProvince model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProvince? Data)> UpdateProvinceAsync(string code, MstProvinceUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProvinceAsync(string code);

    Task<List<MstDistrict>> SearchDistrictsAsync(string? provinceCode = null, string? districtCode = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDistrict? Data)> CreateDistrictAsync(MstDistrict model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDistrict? Data)> UpdateDistrictAsync(string code, MstDistrictUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDistrictAsync(string code);

    Task<List<MstWard>> SearchWardsAsync(string? provinceCode = null, string? districtCode = null, string? wardCode = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstWard? Data)> CreateWardAsync(MstWard model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstWard? Data)> UpdateWardAsync(string code, MstWardUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteWardAsync(string code);

    Task<List<MstArea>> SearchAreasAsync(string? areaCode = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstArea? Data)> CreateAreaAsync(MstArea model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstArea? Data)> UpdateAreaAsync(string code, MstAreaUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAreaAsync(string code);
}

public class MstLocationService(AppDbContext db) : IMstLocationService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<MstProvincePage> SearchProvincesAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstProvinces.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.ProvinceCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.ProvinceName, pat)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ProvinceCode).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<MstProvince?> GetProvinceAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Task.FromResult<MstProvince?>(null);
        var c = code.Trim();
        return db.MstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProvince? Data)> CreateProvinceAsync(MstProvince model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProvinceCode) || string.IsNullOrWhiteSpace(model.ProvinceName))
            return (false, 400, MstLocationErr.Mst_Area_Save_InvalidInput, "Mã và tên Tỉnh/TP không được trống.", null);
        var code = model.ProvinceCode.Trim();
        if (await db.MstProvinces.AnyAsync(x => x.ProvinceCode == code))
            return (false, 409, MstLocationErr.Mst_Province_CheckDB_PaymentTermExist, $"Tỉnh/TP '{code}' đã tồn tại.", null);

        var row = new MstProvince
        {
            ProvinceCode = code,
            ProvinceName = model.ProvinceName.Trim(),
            PostCode = model.PostCode?.Trim(),
            CountryCode = string.IsNullOrWhiteSpace(model.CountryCode) ? "VN" : model.CountryCode.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstProvinces.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Tỉnh/TP '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProvince? Data)> UpdateProvinceAsync(string code, MstProvinceUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Save_InvalidInput, "Thiếu ProvinceCode.", null);
        var c = code.Trim();
        var item = await db.MstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == c);
        if (item == null)
            return (false, 404, MstLocationErr.Mst_Province_CheckDB_PaymentTermNotFound, $"Không tìm thấy Tỉnh/TP '{c}'.", null);
        if (req.ProvinceName != null && !string.IsNullOrWhiteSpace(req.ProvinceName)) item.ProvinceName = req.ProvinceName.Trim();
        if (req.PostCode != null) item.PostCode = string.IsNullOrWhiteSpace(req.PostCode) ? null : req.PostCode.Trim();
        if (req.CountryCode != null) item.CountryCode = string.IsNullOrWhiteSpace(req.CountryCode) ? null : req.CountryCode.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Tỉnh/TP '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProvinceAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Delete_InvalidInput, "Thiếu ProvinceCode.");
        var c = code.Trim();
        var item = await db.MstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == c);
        if (item == null)
            return (false, 404, MstLocationErr.Mst_Province_CheckDB_PaymentTermNotFound, $"Không tìm thấy Tỉnh/TP '{c}'.");
        if (await db.MstDistricts.AnyAsync(x => x.ProvinceCode == c))
            return (false, 409, MstLocationErr.Mst_Area_Save_AreaCode_DtimeUsedExist, $"Tỉnh/TP '{c}' đang có Quận/Huyện trực thuộc.");
        db.MstProvinces.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Tỉnh/TP '{c}'.");
    }

    public async Task<List<MstDistrict>> SearchDistrictsAsync(string? provinceCode = null, string? districtCode = null, string? name = null)
    {
        var q = db.MstDistricts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(provinceCode)) { var p = provinceCode.Trim(); q = q.Where(x => x.ProvinceCode == p); }
        if (!string.IsNullOrWhiteSpace(districtCode)) { var d = districtCode.Trim(); q = q.Where(x => x.DistrictCode == d); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.DistrictName, pat)); }
        return await q.OrderBy(x => x.DistrictCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDistrict? Data)> CreateDistrictAsync(MstDistrict model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.DistrictCode) || string.IsNullOrWhiteSpace(model.ProvinceCode) || string.IsNullOrWhiteSpace(model.DistrictName))
            return (false, 400, MstLocationErr.Mst_Area_Create_InvalidInput, "DistrictCode, ProvinceCode và DistrictName là bắt buộc.", null);
        var pCode = model.ProvinceCode.Trim();
        if (!await db.MstProvinces.AnyAsync(x => x.ProvinceCode == pCode))
            return (false, 404, MstLocationErr.Mst_Province_CheckDB_PaymentTermNotFound, $"Tỉnh/TP '{pCode}' không tồn tại.", null);
        var dCode = model.DistrictCode.Trim();
        if (await db.MstDistricts.AnyAsync(x => x.DistrictCode == dCode))
            return (false, 409, MstLocationErr.Mst_Province_CheckDB_PaymentTermExist, $"Quận/Huyện '{dCode}' đã tồn tại.", null);

        var row = new MstDistrict
        {
            DistrictCode = dCode,
            ProvinceCode = pCode,
            DistrictName = model.DistrictName.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            ProvinceName = model.ProvinceName?.Trim(),
            PostalCode = model.PostalCode?.Trim(),
            RegionCode = model.RegionCode?.Trim(),
            SlaZoneTier = model.SlaZoneTier?.Trim(),
            ServiceHubCode = model.ServiceHubCode?.Trim()
        };
        db.MstDistricts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Quận/Huyện '{dCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDistrict? Data)> UpdateDistrictAsync(string code, MstDistrictUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Update_InvalidInput, "Thiếu DistrictCode.", null);
        var c = code.Trim();
        var item = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == c);
        if (item == null) return (false, 404, MstLocationErr.Mst_Area_Update_InvalidInput, $"Không tìm thấy Quận/Huyện '{c}'.", null);
        if (req.DistrictName != null && !string.IsNullOrWhiteSpace(req.DistrictName)) item.DistrictName = req.DistrictName.Trim();
        if (req.ProvinceCode != null && !string.IsNullOrWhiteSpace(req.ProvinceCode)) item.ProvinceCode = req.ProvinceCode.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.ProvinceName != null) item.ProvinceName = req.ProvinceName.Trim();
        if (req.PostalCode != null) item.PostalCode = req.PostalCode.Trim();
        if (req.RegionCode != null) item.RegionCode = req.RegionCode.Trim();
        if (req.SlaZoneTier != null) item.SlaZoneTier = req.SlaZoneTier.Trim();
        if (req.ServiceHubCode != null) item.ServiceHubCode = req.ServiceHubCode.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Quận/Huyện '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDistrictAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Delete_InvalidInput, "Thiếu DistrictCode.");
        var c = code.Trim();
        var item = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == c);
        if (item == null) return (false, 404, MstLocationErr.Mst_Area_Delete_InvalidInput, $"Không tìm thấy Quận/Huyện '{c}'.");
        if (await db.MstWards.AnyAsync(x => x.DistrictCode == c))
            return (false, 409, MstLocationErr.Mst_Area_Save_AreaCode_DtimeUsedExist, $"Quận/Huyện '{c}' đang có Phường/Xã.");
        db.MstDistricts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Quận/Huyện '{c}'.");
    }

    public async Task<List<MstWard>> SearchWardsAsync(string? provinceCode = null, string? districtCode = null, string? wardCode = null, string? name = null)
    {
        var q = db.MstWards.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(provinceCode)) { var p = provinceCode.Trim(); q = q.Where(x => x.ProvinceCode == p); }
        if (!string.IsNullOrWhiteSpace(districtCode)) { var d = districtCode.Trim(); q = q.Where(x => x.DistrictCode == d); }
        if (!string.IsNullOrWhiteSpace(wardCode)) { var w = wardCode.Trim(); q = q.Where(x => x.WardCode == w); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.WardName, pat)); }
        return await q.OrderBy(x => x.WardCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstWard? Data)> CreateWardAsync(MstWard model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.WardCode) || string.IsNullOrWhiteSpace(model.DistrictCode) || string.IsNullOrWhiteSpace(model.WardName))
            return (false, 400, MstLocationErr.Mst_Area_Create_InvalidInput, "WardCode, DistrictCode và WardName là bắt buộc.", null);
        var dCode = model.DistrictCode.Trim();
        var dist = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == dCode);
        if (dist == null) return (false, 404, MstLocationErr.Mst_Area_Save_InvalidInput, $"Quận/Huyện '{dCode}' không tồn tại.", null);
        var wCode = model.WardCode.Trim();
        if (await db.MstWards.AnyAsync(x => x.WardCode == wCode))
            return (false, 409, MstLocationErr.Mst_Province_CheckDB_PaymentTermExist, $"Phường/Xã '{wCode}' đã tồn tại.", null);

        var row = new MstWard
        {
            WardCode = wCode,
            NetworkID = model.NetworkID?.Trim(),
            ProvinceCode = string.IsNullOrWhiteSpace(model.ProvinceCode) ? dist.ProvinceCode : model.ProvinceCode.Trim(),
            DistrictCode = dCode,
            WardName = model.WardName.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstWards.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Phường/Xã '{wCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstWard? Data)> UpdateWardAsync(string code, MstWardUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Update_InvalidInput, "Thiếu WardCode.", null);
        var c = code.Trim();
        var item = await db.MstWards.FirstOrDefaultAsync(x => x.WardCode == c);
        if (item == null) return (false, 404, MstLocationErr.Mst_Area_Update_InvalidInput, $"Không tìm thấy Phường/Xã '{c}'.", null);
        if (req.WardName != null && !string.IsNullOrWhiteSpace(req.WardName)) item.WardName = req.WardName.Trim();
        if (req.ProvinceCode != null && !string.IsNullOrWhiteSpace(req.ProvinceCode)) item.ProvinceCode = req.ProvinceCode.Trim();
        if (req.DistrictCode != null && !string.IsNullOrWhiteSpace(req.DistrictCode)) item.DistrictCode = req.DistrictCode.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Phường/Xã '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteWardAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Delete_InvalidInput, "Thiếu WardCode.");
        var c = code.Trim();
        var item = await db.MstWards.FirstOrDefaultAsync(x => x.WardCode == c);
        if (item == null) return (false, 404, MstLocationErr.Mst_Area_Delete_InvalidInput, $"Không tìm thấy Phường/Xã '{c}'.");
        db.MstWards.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Phường/Xã '{c}'.");
    }

    public async Task<List<MstArea>> SearchAreasAsync(string? areaCode = null, string? name = null)
    {
        var q = db.MstAreas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(areaCode)) { var c = areaCode.Trim(); q = q.Where(x => x.AreaCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.AreaName, pat)); }
        return await q.OrderBy(x => x.AreaCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstArea? Data)> CreateAreaAsync(MstArea model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.AreaCode))
            return (false, 400, MstLocationErr.Mst_Area_Save_InvalidAreaCode, "AreaCode không được để trống.", null);
        if (string.IsNullOrWhiteSpace(model.AreaName))
            return (false, 400, MstLocationErr.Mst_Area_Save_InvalidInput, "AreaName không được để trống.", null);
        var code = model.AreaCode.Trim();
        if (await db.MstAreas.AnyAsync(x => x.AreaCode == code))
            return (false, 409, MstLocationErr.Mst_Area_Save_AreaCode_DtimeUsedExist, $"Khu vực '{code}' đã tồn tại.", null);

        var row = new MstArea
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            AreaCode = code,
            NetworkID = model.NetworkID?.Trim(),
            AreaCodeParent = model.AreaCodeParent?.Trim(),
            AreaBUCode = model.AreaBUCode?.Trim() ?? code,
            AreaBUPattern = model.AreaBUPattern?.Trim(),
            AreaLevel = model.AreaLevel?.Trim() ?? "1",
            AreaName = model.AreaName.Trim(),
            AreaDesc = model.AreaDesc?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstAreas.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo khu vực '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstArea? Data)> UpdateAreaAsync(string code, MstAreaUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Update_InvalidInput, "Thiếu AreaCode.", null);
        var c = code.Trim();
        var item = await db.MstAreas.FirstOrDefaultAsync(x => x.AreaCode == c);
        if (item == null) return (false, 404, MstLocationErr.Mst_Area_Update_InvalidInput, $"Không tìm thấy khu vực '{c}'.", null);
        if (req.AreaName != null && !string.IsNullOrWhiteSpace(req.AreaName)) item.AreaName = req.AreaName.Trim();
        if (req.AreaCodeParent != null) item.AreaCodeParent = string.IsNullOrWhiteSpace(req.AreaCodeParent) ? null : req.AreaCodeParent.Trim();
        if (req.AreaBUCode != null) item.AreaBUCode = string.IsNullOrWhiteSpace(req.AreaBUCode) ? null : req.AreaBUCode.Trim();
        if (req.AreaBUPattern != null) item.AreaBUPattern = string.IsNullOrWhiteSpace(req.AreaBUPattern) ? null : req.AreaBUPattern.Trim();
        if (req.AreaLevel != null) item.AreaLevel = string.IsNullOrWhiteSpace(req.AreaLevel) ? null : req.AreaLevel.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.AreaDesc != null) item.AreaDesc = string.IsNullOrWhiteSpace(req.AreaDesc) ? null : req.AreaDesc.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật khu vực '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAreaAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 400, MstLocationErr.Mst_Area_Delete_InvalidInput, "Thiếu AreaCode.");
        var c = code.Trim();
        var item = await db.MstAreas.FirstOrDefaultAsync(x => x.AreaCode == c);
        if (item == null) return (false, 404, MstLocationErr.Mst_Area_Delete_InvalidInput, $"Không tìm thấy khu vực '{c}'.");
        db.MstAreas.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa khu vực '{c}'.");
    }
}
