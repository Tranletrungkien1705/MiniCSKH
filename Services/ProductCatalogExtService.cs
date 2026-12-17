using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstModelUpdateReq(string? NetworkModelCode = null, string? NetworkID = null, string? ModelName = null, string? OrgModelCode = null, string? BrandCode = null, string? Remark = null, string? FlagActive = null, string? mb_BrandCode = null, string? mb_BrandName = null);
public record MstProductTypeUpdateReq(string? ProductTypeName = null, string? FlagActive = null, string? CategoryGroup = null, bool? TrackSerialNo = null, int? DefaultWarrantyMonths = null, decimal? DefaultVatRate = null, string? Description = null, string? LogLUDTimeUTC = null);
public record MstUnitUpdateReq(string? NetworkID = null, string? UnitName = null, string? Remark = null, string? FlagActive = null, string? UnitGroup = null, decimal? ConversionFactor = null, int? DecimalPlaces = null, bool? IsBaseUnit = null);

public record MstSpecUpdateReq(
    string? NetworkSpecCode = null,
    string? NetworkID = null,
    string? SpecName = null,
    string? SpecDesc = null,
    string? ModelCode = null,
    string? SpecType1 = null,
    string? SpecType2 = null,
    string? Color = null,
    string? FlagHasSerial = null,
    string? FlagHasLOT = null,
    string? DefaultUnitCode = null,
    string? StandardUnitCode = null,
    string? Remark = null,
    string? FlagActive = null,
    string? CustomField1 = null,
    string? CustomField2 = null,
    string? CustomField3 = null,
    string? CustomField4 = null,
    string? CustomField5 = null,
    string? CustomField6 = null,
    string? CustomField7 = null,
    string? CustomField8 = null,
    string? CustomField9 = null,
    string? CustomField10 = null);

public record MstSpecPriceUpdateReq(
    decimal? BuyPrice = null,
    decimal? SellPrice = null,
    string? CurrencyCode = null,
    decimal? DiscountVND = null,
    string? VATRateCode = null,
    string? EffectDTimeStart = null,
    string? EffectDTimeEnd = null,
    string? Remark = null,
    string? FlagActive = null);

public record PrdPrdIdCustomFieldUpdateReq(string? PrdCustomFieldName = null, string? DBPhysicalType = null, string? Remark = null, string? FlagActive = null);

public interface IProductCatalogExtService
{
    Task<List<MstModel>> ListModelsAsync(string? modelCode = null, string? brandCode = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstModel? Data)> CreateModelAsync(MstModel model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstModel? Data)> UpdateModelAsync(string modelCode, MstModelUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteModelAsync(string modelCode);

    Task<List<MstProductType>> ListProductTypesAsync(string? productType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductType? Data)> CreateProductTypeAsync(MstProductType model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductType? Data)> UpdateProductTypeAsync(string productType, MstProductTypeUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductTypeAsync(string productType);

    Task<List<MstUnit>> ListUnitsAsync(string? unitCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstUnit? Data)> CreateUnitAsync(MstUnit model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstUnit? Data)> UpdateUnitAsync(string unitCode, MstUnitUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUnitAsync(string unitCode);

    Task<(List<MstSpec> Items, int Total, int Page, int PageSize)> SearchSpecsAsync(string? specCode = null, string? modelCode = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpec? Data)> CreateSpecAsync(MstSpec model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpec? Data)> UpdateSpecAsync(string specCode, MstSpecUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecAsync(string specCode);

    Task<List<MstSpecPrice>> ListSpecPricesAsync(string? specCode = null, string? unitCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecPrice? Data)> CreateSpecPriceAsync(MstSpecPrice model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecPrice? Data)> UpdateSpecPriceAsync(int id, MstSpecPriceUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecPriceAsync(int id);

    Task<List<PrdPrdIdCustomField>> ListPrdIdCustomFieldsAsync(string? code = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdPrdIdCustomField? Data)> CreatePrdIdCustomFieldAsync(PrdPrdIdCustomField model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdPrdIdCustomField? Data)> UpdatePrdIdCustomFieldAsync(string code, PrdPrdIdCustomFieldUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePrdIdCustomFieldAsync(string code);
}

public class ProductCatalogExtService(AppDbContext db) : IProductCatalogExtService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstModel>> ListModelsAsync(string? modelCode = null, string? brandCode = null, string? keyword = null)
    {
        var q = db.MstModels.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(modelCode)) { var m = modelCode.Trim(); q = q.Where(x => x.ModelCode == m); }
        if (!string.IsNullOrWhiteSpace(brandCode)) { var b = brandCode.Trim(); q = q.Where(x => x.BrandCode == b); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || EF.Functions.Like(x.ModelName, pat, "\\"));
        }
        return await q.OrderBy(x => x.ModelCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstModel? Data)> CreateModelAsync(MstModel model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ModelCode) || string.IsNullOrWhiteSpace(model.ModelName))
            return (false, 400, ProductCatalogExtErr.OS_PrdCenter_Mst_Model_Create, "ModelCode và ModelName bắt buộc.", null);
        var code = model.ModelCode.Trim();
        if (await db.MstModels.AnyAsync(x => x.ModelCode == code))
            return (false, 409, ProductCatalogExtErr.OS_PrdCenter_Mst_Model_Create, $"Model '{code}' đã tồn tại.", null);

        var row = new MstModel
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ModelCode = code,
            NetworkModelCode = model.NetworkModelCode?.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ModelName = model.ModelName.Trim(),
            OrgModelCode = model.OrgModelCode?.Trim() ?? code,
            BrandCode = model.BrandCode?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            mb_BrandCode = model.mb_BrandCode?.Trim() ?? model.BrandCode?.Trim(),
            mb_BrandName = model.mb_BrandName?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstModels.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Model '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstModel? Data)> UpdateModelAsync(string modelCode, MstModelUpdateReq req, string user)
    {
        var c = modelCode?.Trim() ?? "";
        var item = await db.MstModels.FirstOrDefaultAsync(x => x.ModelCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_Model_Get, $"Không tìm thấy Model '{c}'.", null);
        if (req.NetworkModelCode != null) item.NetworkModelCode = req.NetworkModelCode.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ModelName != null) item.ModelName = req.ModelName.Trim();
        if (req.OrgModelCode != null) item.OrgModelCode = req.OrgModelCode.Trim();
        if (req.BrandCode != null) item.BrandCode = req.BrandCode.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.mb_BrandCode != null) item.mb_BrandCode = req.mb_BrandCode.Trim();
        if (req.mb_BrandName != null) item.mb_BrandName = req.mb_BrandName.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Model '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteModelAsync(string modelCode)
    {
        var c = modelCode?.Trim() ?? "";
        var item = await db.MstModels.FirstOrDefaultAsync(x => x.ModelCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_Model_Get, $"Không tìm thấy Model '{c}'.");
        db.MstModels.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Model '{c}'.");
    }

    public async Task<List<MstProductType>> ListProductTypesAsync(string? productType = null)
    {
        var q = db.MstProductTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(productType)) { var p = productType.Trim(); q = q.Where(x => x.ProductType == p); }
        return await q.OrderBy(x => x.ProductType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductType? Data)> CreateProductTypeAsync(MstProductType model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductType) || string.IsNullOrWhiteSpace(model.ProductTypeName))
            return (false, 400, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecType1_Create, "ProductType và ProductTypeName bắt buộc.", null);
        var pt = model.ProductType.Trim();
        if (await db.MstProductTypes.AnyAsync(x => x.ProductType == pt))
            return (false, 409, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecType1_Create, $"Loại SP '{pt}' đã tồn tại.", null);
        var row = new MstProductType { ProductType = pt, ProductTypeName = model.ProductTypeName.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), CategoryGroup = model.CategoryGroup?.Trim(), TrackSerialNo = model.TrackSerialNo, DefaultWarrantyMonths = model.DefaultWarrantyMonths, DefaultVatRate = model.DefaultVatRate, Description = model.Description?.Trim(), LogLUDTimeUTC = model.LogLUDTimeUTC?.Trim() };
        db.MstProductTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Loại SP '{pt}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductType? Data)> UpdateProductTypeAsync(string productType, MstProductTypeUpdateReq req)
    {
        var pt = productType?.Trim() ?? "";
        var item = await db.MstProductTypes.FirstOrDefaultAsync(x => x.ProductType == pt);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecType1_Get, $"Không tìm thấy Loại SP '{pt}'.", null);
        if (req.ProductTypeName != null) item.ProductTypeName = req.ProductTypeName.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
                if (req.CategoryGroup != null) item.CategoryGroup = req.CategoryGroup.Trim();
        if (req.TrackSerialNo.HasValue) item.TrackSerialNo = req.TrackSerialNo.Value;
        if (req.DefaultWarrantyMonths.HasValue) item.DefaultWarrantyMonths = req.DefaultWarrantyMonths.Value;
        if (req.DefaultVatRate.HasValue) item.DefaultVatRate = req.DefaultVatRate.Value;
        if (req.Description != null) item.Description = req.Description.Trim();
        if (req.LogLUDTimeUTC != null) item.LogLUDTimeUTC = req.LogLUDTimeUTC.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Loại SP '{pt}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductTypeAsync(string productType)
    {
        var pt = productType?.Trim() ?? "";
        var item = await db.MstProductTypes.FirstOrDefaultAsync(x => x.ProductType == pt);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecType1_Get, $"Không tìm thấy Loại SP '{pt}'.");
        db.MstProductTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Loại SP '{pt}'.");
    }

    public async Task<List<MstUnit>> ListUnitsAsync(string? unitCode = null)
    {
        var q = db.MstUnits.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(unitCode)) { var u = unitCode.Trim(); q = q.Where(x => x.UnitCode == u); }
        return await q.OrderBy(x => x.UnitCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstUnit? Data)> CreateUnitAsync(MstUnit model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UnitCode) || string.IsNullOrWhiteSpace(model.UnitName))
            return (false, 400, ProductCatalogExtErr.OS_PrdCenter_Mst_Unit_Create, "UnitCode và UnitName bắt buộc.", null);
        var code = model.UnitCode.Trim();
        if (await db.MstUnits.AnyAsync(x => x.UnitCode == code))
            return (false, 409, ProductCatalogExtErr.OS_PrdCenter_Mst_Unit_Create, $"Đơn vị tính '{code}' đã tồn tại.", null);
        var row = new MstUnit { UnitCode = code, NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(), UnitName = model.UnitName.Trim(), Remark = model.Remark?.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = NowStr(), LogLUBy = user, UnitGroup = model.UnitGroup?.Trim(), ConversionFactor = model.ConversionFactor, DecimalPlaces = model.DecimalPlaces, IsBaseUnit = model.IsBaseUnit };
        db.MstUnits.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ĐVT '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstUnit? Data)> UpdateUnitAsync(string unitCode, MstUnitUpdateReq req, string user)
    {
        var c = unitCode?.Trim() ?? "";
        var item = await db.MstUnits.FirstOrDefaultAsync(x => x.UnitCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_Unit_Get, $"Không tìm thấy ĐVT '{c}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.UnitName != null) item.UnitName = req.UnitName.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.UnitGroup != null) item.UnitGroup = req.UnitGroup.Trim();
        if (req.ConversionFactor.HasValue) item.ConversionFactor = req.ConversionFactor.Value;
        if (req.DecimalPlaces.HasValue) item.DecimalPlaces = req.DecimalPlaces.Value;
        if (req.IsBaseUnit.HasValue) item.IsBaseUnit = req.IsBaseUnit.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ĐVT '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUnitAsync(string unitCode)
    {
        var c = unitCode?.Trim() ?? "";
        var item = await db.MstUnits.FirstOrDefaultAsync(x => x.UnitCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_Unit_Get, $"Không tìm thấy ĐVT '{c}'.");
        db.MstUnits.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ĐVT '{c}'.");
    }

    public async Task<(List<MstSpec> Items, int Total, int Page, int PageSize)> SearchSpecsAsync(string? specCode = null, string? modelCode = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstSpecs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specCode)) { var s = specCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        if (!string.IsNullOrWhiteSpace(modelCode)) { var m = modelCode.Trim(); q = q.Where(x => x.ModelCode == m); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\") || EF.Functions.Like(x.SpecName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpec? Data)> CreateSpecAsync(MstSpec model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecCode) || string.IsNullOrWhiteSpace(model.SpecName))
            return (false, 400, ProductCatalogExtErr.OS_PrdCenter_Mst_Spec_Add, "SpecCode và SpecName bắt buộc.", null);
        var code = model.SpecCode.Trim();
        if (await db.MstSpecs.AnyAsync(x => x.SpecCode == code))
            return (false, 409, ProductCatalogExtErr.OS_PrdCenter_Mst_Spec_Add, $"Spec '{code}' đã tồn tại.", null);

        var row = new MstSpec
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            SpecCode = code,
            NetworkSpecCode = model.NetworkSpecCode?.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SpecName = model.SpecName.Trim(),
            SpecDesc = model.SpecDesc?.Trim(),
            ModelCode = model.ModelCode?.Trim(),
            SpecType1 = model.SpecType1?.Trim(),
            SpecType2 = model.SpecType2?.Trim(),
            Color = model.Color?.Trim(),
            FlagHasSerial = model.FlagHasSerial == "1" ? "1" : "0",
            FlagHasLOT = model.FlagHasLOT == "1" ? "1" : "0",
            DefaultUnitCode = model.DefaultUnitCode?.Trim(),
            StandardUnitCode = model.StandardUnitCode?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            CustomField1 = model.CustomField1?.Trim(),
            CustomField2 = model.CustomField2?.Trim(),
            CustomField3 = model.CustomField3?.Trim(),
            CustomField4 = model.CustomField4?.Trim(),
            CustomField5 = model.CustomField5?.Trim(),
            CustomField6 = model.CustomField6?.Trim(),
            CustomField7 = model.CustomField7?.Trim(),
            CustomField8 = model.CustomField8?.Trim(),
            CustomField9 = model.CustomField9?.Trim(),
            CustomField10 = model.CustomField10?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSpecs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Spec '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpec? Data)> UpdateSpecAsync(string specCode, MstSpecUpdateReq req, string user)
    {
        var c = specCode?.Trim() ?? "";
        var item = await db.MstSpecs.FirstOrDefaultAsync(x => x.SpecCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_Spec_Get, $"Không tìm thấy Spec '{c}'.", null);

        if (req.NetworkSpecCode != null) item.NetworkSpecCode = req.NetworkSpecCode.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SpecName != null) item.SpecName = req.SpecName.Trim();
        if (req.SpecDesc != null) item.SpecDesc = req.SpecDesc.Trim();
        if (req.ModelCode != null) item.ModelCode = req.ModelCode.Trim();
        if (req.SpecType1 != null) item.SpecType1 = req.SpecType1.Trim();
        if (req.SpecType2 != null) item.SpecType2 = req.SpecType2.Trim();
        if (req.Color != null) item.Color = req.Color.Trim();
        if (req.FlagHasSerial is "0" or "1") item.FlagHasSerial = req.FlagHasSerial;
        if (req.FlagHasLOT is "0" or "1") item.FlagHasLOT = req.FlagHasLOT;
        if (req.DefaultUnitCode != null) item.DefaultUnitCode = req.DefaultUnitCode.Trim();
        if (req.StandardUnitCode != null) item.StandardUnitCode = req.StandardUnitCode.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.CustomField1 != null) item.CustomField1 = req.CustomField1.Trim();
        if (req.CustomField2 != null) item.CustomField2 = req.CustomField2.Trim();
        if (req.CustomField3 != null) item.CustomField3 = req.CustomField3.Trim();
        if (req.CustomField4 != null) item.CustomField4 = req.CustomField4.Trim();
        if (req.CustomField5 != null) item.CustomField5 = req.CustomField5.Trim();
        if (req.CustomField6 != null) item.CustomField6 = req.CustomField6.Trim();
        if (req.CustomField7 != null) item.CustomField7 = req.CustomField7.Trim();
        if (req.CustomField8 != null) item.CustomField8 = req.CustomField8.Trim();
        if (req.CustomField9 != null) item.CustomField9 = req.CustomField9.Trim();
        if (req.CustomField10 != null) item.CustomField10 = req.CustomField10.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Spec '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecAsync(string specCode)
    {
        var c = specCode?.Trim() ?? "";
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var item = await db.MstSpecs.FirstOrDefaultAsync(x => x.SpecCode == c);
            if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_Spec_Get, $"Không tìm thấy Spec '{c}'.");
            var prices = await db.MstSpecPrices.Where(x => x.SpecCode == c).ToListAsync();
            db.MstSpecPrices.RemoveRange(prices);
            db.MstSpecs.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa Spec '{c}' và {prices.Count} bảng giá.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, 500, ProductCatalogExtErr.OS_PrdCenter_Mst_Spec_Del, "Lỗi khi xóa Spec.");
        }
    }

    public async Task<List<MstSpecPrice>> ListSpecPricesAsync(string? specCode = null, string? unitCode = null)
    {
        var q = db.MstSpecPrices.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specCode)) { var s = specCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        if (!string.IsNullOrWhiteSpace(unitCode)) { var u = unitCode.Trim(); q = q.Where(x => x.UnitCode == u); }
        return await q.OrderBy(x => x.SpecCode).ThenBy(x => x.UnitCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecPrice? Data)> CreateSpecPriceAsync(MstSpecPrice model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecCode) || string.IsNullOrWhiteSpace(model.UnitCode) || model.BuyPrice < 0 || model.SellPrice < 0)
            return (false, 400, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecPrice_Create, "SpecCode, UnitCode bắt buộc và giá không âm.", null);
        var sc = model.SpecCode.Trim();
        var uc = model.UnitCode.Trim();
        if (await db.MstSpecPrices.AnyAsync(x => x.SpecCode == sc && x.UnitCode == uc))
            return (false, 409, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecPrice_Create, $"Bảng giá '{sc}/{uc}' đã tồn tại.", null);

        var row = new MstSpecPrice
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            SpecCode = sc,
            UnitCode = uc,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            BuyPrice = model.BuyPrice,
            SellPrice = model.SellPrice,
            CurrencyCode = string.IsNullOrWhiteSpace(model.CurrencyCode) ? "VND" : model.CurrencyCode.Trim(),
            DiscountVND = Math.Max(0, model.DiscountVND),
            VATRateCode = model.VATRateCode?.Trim(),
            EffectDTimeStart = model.EffectDTimeStart?.Trim(),
            EffectDTimeEnd = model.EffectDTimeEnd?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSpecPrices.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo bảng giá '{sc}/{uc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecPrice? Data)> UpdateSpecPriceAsync(int id, MstSpecPriceUpdateReq req, string user)
    {
        var item = await db.MstSpecPrices.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecPrice_Get, $"Không tìm thấy bảng giá #{id}.", null);
        if (req.BuyPrice.HasValue && req.BuyPrice.Value >= 0) item.BuyPrice = req.BuyPrice.Value;
        if (req.SellPrice.HasValue && req.SellPrice.Value >= 0) item.SellPrice = req.SellPrice.Value;
        if (req.CurrencyCode != null) item.CurrencyCode = req.CurrencyCode.Trim();
        if (req.DiscountVND.HasValue) item.DiscountVND = Math.Max(0, req.DiscountVND.Value);
        if (req.VATRateCode != null) item.VATRateCode = req.VATRateCode.Trim();
        if (req.EffectDTimeStart != null) item.EffectDTimeStart = req.EffectDTimeStart.Trim();
        if (req.EffectDTimeEnd != null) item.EffectDTimeEnd = req.EffectDTimeEnd.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật bảng giá #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecPriceAsync(int id)
    {
        var item = await db.MstSpecPrices.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Mst_SpecPrice_Get, $"Không tìm thấy bảng giá #{id}.");
        db.MstSpecPrices.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bảng giá #{id}.");
    }

    public async Task<List<PrdPrdIdCustomField>> ListPrdIdCustomFieldsAsync(string? code = null)
    {
        var q = db.PrdPrdIdCustomFields.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.PrdCustomFieldCode == c); }
        return await q.OrderBy(x => x.PrdCustomFieldCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdPrdIdCustomField? Data)> CreatePrdIdCustomFieldAsync(PrdPrdIdCustomField model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PrdCustomFieldCode) || string.IsNullOrWhiteSpace(model.PrdCustomFieldName))
            return (false, 400, ProductCatalogExtErr.OS_PrdCenter_Prd_PrdIDCustomField_Create, "PrdCustomFieldCode và Name bắt buộc.", null);
        var code = model.PrdCustomFieldCode.Trim();
        if (await db.PrdPrdIdCustomFields.AnyAsync(x => x.PrdCustomFieldCode == code))
            return (false, 409, ProductCatalogExtErr.OS_PrdCenter_Prd_PrdIDCustomField_Create, $"Trường '{code}' đã tồn tại.", null);
        var row = new PrdPrdIdCustomField
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            PrdCustomFieldCode = code,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            PrdCustomFieldName = model.PrdCustomFieldName.Trim(),
            DBPhysicalType = string.IsNullOrWhiteSpace(model.DBPhysicalType) ? "nvarchar" : model.DBPhysicalType.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.PrdPrdIdCustomFields.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo trường Serial '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdPrdIdCustomField? Data)> UpdatePrdIdCustomFieldAsync(string code, PrdPrdIdCustomFieldUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.PrdPrdIdCustomFields.FirstOrDefaultAsync(x => x.PrdCustomFieldCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Prd_PrdIDCustomField_Create, $"Không tìm thấy trường '{c}'.", null);
        if (req.PrdCustomFieldName != null) item.PrdCustomFieldName = req.PrdCustomFieldName.Trim();
        if (req.DBPhysicalType != null) item.DBPhysicalType = req.DBPhysicalType.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật trường Serial '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePrdIdCustomFieldAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.PrdPrdIdCustomFields.FirstOrDefaultAsync(x => x.PrdCustomFieldCode == c);
        if (item == null) return (false, 404, ProductCatalogExtErr.OS_PrdCenter_Prd_PrdIDCustomField_Create, $"Không tìm thấy trường '{c}'.");
        db.PrdPrdIdCustomFields.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa trường Serial '{c}'.");
    }
}
