using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record PrdProductIdUpdateReq(
    string? SrcOrgID = null,
    string? SpecCode = null,
    string? PrdCustomFieldCode = null,
    string? ProductionDate = null,
    string? LOTNo = null,
    string? BuyDate = null,
    string? SecretNo = null,
    string? WarrantyStartDate = null,
    string? WarrantyExpiredDate = null,
    int? WarrantyDuration = null,
    string? RefNo1 = null,
    string? RefBiz1 = null,
    string? RefNo2 = null,
    string? RefBiz2 = null,
    string? RefNo3 = null,
    string? RefBiz3 = null,
    string? Buyer = null,
    string? NetworkProductIDCode = null,
    string? ProductIDStatus = null,
    string? CustomField1 = null,
    string? CustomField2 = null,
    string? CustomField3 = null,
    string? CustomField4 = null,
    string? CustomField5 = null,
    string? FlagExist = null,
    string? ms_SpecCode = null,
    string? ms_SpecName = null,
    string? ms_SpecDesc = null,
    string? ppidc_PrdCustomFieldCode = null,
    string? ppidc_PrdCustomFieldName = null,
    string? mm_ModelCode = null,
    string? mb_BrandCode = null,
    string? mb_BrandName = null,
    string? msp_UnitCode = null,
    string? msp_UnitName = null,
    string? ms_CustomField1 = null);

public record PrdBomUpdateReq(
    decimal? Qty = null,
    string? FlagActive = null,
    string? mp_ProductName = null,
    decimal? mp_UPBuy = null,
    decimal? mp_UPSell = null);

public record ProductCustomFieldUpdateReq(
    string? ProductCustomFieldName = null,
    string? DBPhysicalType = null,
    string? FlagActive = null);

public interface IProductServiceOrderService
{
    Task<(List<PrdProductId> Items, int Total, int Page, int PageSize)> SearchProductIdsAsync(string? productId = null, string? specCode = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<PrdProductId?> GetProductIdAsync(string productId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdProductId? Data)> CreateProductIdAsync(PrdProductId model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdProductId? Data)> UpdateProductIdAsync(string productId, PrdProductIdUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductIdAsync(string productId);

    Task<List<PrdBom>> ListBomsAsync(string? productCodeParent = null, string? productCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdBom? Data)> CreateBomAsync(PrdBom model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdBom? Data)> UpdateBomAsync(int id, PrdBomUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBomAsync(int id);

    Task<List<ProductCustomField>> ListCustomFieldsAsync(string? code = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ProductCustomField? Data)> CreateCustomFieldAsync(ProductCustomField model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ProductCustomField? Data)> UpdateCustomFieldAsync(string code, ProductCustomFieldUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomFieldAsync(string code);

    Task<List<MstProductImage>> ListProductImagesAsync(string? productCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductImage? Data)> AddProductImageAsync(MstProductImage model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductImageAsync(int id);

    Task<List<SerRoProductPart>> ListRoPartsAsync(string? roNoSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRoProductPart? Data)> AddRoPartAsync(SerRoProductPart model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRoPartAsync(int id);

    Task<List<SerRoProductService>> ListRoServicesAsync(string? roNoSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRoProductService? Data)> AddRoServiceAsync(SerRoProductService model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRoServiceAsync(int id);
}

public class ProductServiceOrderService(AppDbContext db) : IProductServiceOrderService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<(List<PrdProductId> Items, int Total, int Page, int PageSize)> SearchProductIdsAsync(string? productId = null, string? specCode = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.PrdProductIds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(productId)) { var id = productId.Trim(); q = q.Where(x => x.ProductID == id); }
        if (!string.IsNullOrWhiteSpace(specCode)) { var sc = specCode.Trim(); q = q.Where(x => x.SpecCode == sc); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.ProductID, pat, "\\") || (x.Buyer != null && EF.Functions.Like(x.Buyer, pat, "\\")) || (x.LOTNo != null && EF.Functions.Like(x.LOTNo, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public Task<PrdProductId?> GetProductIdAsync(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId)) return Task.FromResult<PrdProductId?>(null);
        var id = productId.Trim();
        return db.PrdProductIds.FirstOrDefaultAsync(x => x.ProductID == id);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdProductId? Data)> CreateProductIdAsync(PrdProductId model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductID) || string.IsNullOrWhiteSpace(model.SpecCode))
            return (false, 400, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Create, "ProductID và SpecCode bắt buộc.", null);
        var id = model.ProductID.Trim();
        if (await db.PrdProductIds.AnyAsync(x => x.ProductID == id))
            return (false, 409, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Create, $"ProductID '{id}' đã tồn tại.", null);

        var row = new PrdProductId
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ProductID = id,
            SpecCode = model.SpecCode.Trim(),
            PrdCustomFieldCode = model.PrdCustomFieldCode?.Trim(),
            ProductionDate = model.ProductionDate?.Trim(),
            LOTNo = model.LOTNo?.Trim(),
            BuyDate = model.BuyDate?.Trim(),
            SecretNo = model.SecretNo?.Trim(),
            WarrantyStartDate = model.WarrantyStartDate?.Trim(),
            WarrantyExpiredDate = model.WarrantyExpiredDate?.Trim(),
            WarrantyDuration = Math.Max(0, model.WarrantyDuration),
            RefNo1 = model.RefNo1?.Trim(),
            RefBiz1 = model.RefBiz1?.Trim(),
            RefNo2 = model.RefNo2?.Trim(),
            RefBiz2 = model.RefBiz2?.Trim(),
            RefNo3 = model.RefNo3?.Trim(),
            RefBiz3 = model.RefBiz3?.Trim(),
            Buyer = model.Buyer?.Trim(),
            NetworkProductIDCode = model.NetworkProductIDCode?.Trim(),
            ProductIDStatus = string.IsNullOrWhiteSpace(model.ProductIDStatus) ? "ACTIVE" : model.ProductIDStatus.Trim(),
            CustomField1 = model.CustomField1?.Trim(),
            CustomField2 = model.CustomField2?.Trim(),
            CustomField3 = model.CustomField3?.Trim(),
            CustomField4 = model.CustomField4?.Trim(),
            CustomField5 = model.CustomField5?.Trim(),
            FlagExist = model.FlagExist?.Trim(),
            ms_SpecCode = model.ms_SpecCode?.Trim(),
            ms_SpecName = model.ms_SpecName?.Trim(),
            ms_SpecDesc = model.ms_SpecDesc?.Trim(),
            ppidc_PrdCustomFieldCode = model.ppidc_PrdCustomFieldCode?.Trim(),
            ppidc_PrdCustomFieldName = model.ppidc_PrdCustomFieldName?.Trim(),
            mm_ModelCode = model.mm_ModelCode?.Trim(),
            mb_BrandCode = model.mb_BrandCode?.Trim(),
            mb_BrandName = model.mb_BrandName?.Trim(),
            msp_UnitCode = model.msp_UnitCode?.Trim(),
            msp_UnitName = model.msp_UnitName?.Trim(),
            ms_CustomField1 = model.ms_CustomField1?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.PrdProductIds.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ProductID '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdProductId? Data)> UpdateProductIdAsync(string productId, PrdProductIdUpdateReq req, string user)
    {
        var id = productId?.Trim() ?? "";
        var item = await db.PrdProductIds.FirstOrDefaultAsync(x => x.ProductID == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Get, $"Không tìm thấy ProductID '{id}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.SpecCode != null) item.SpecCode = req.SpecCode.Trim();
        if (req.PrdCustomFieldCode != null) item.PrdCustomFieldCode = req.PrdCustomFieldCode.Trim();
        if (req.ProductionDate != null) item.ProductionDate = req.ProductionDate.Trim();
        if (req.LOTNo != null) item.LOTNo = req.LOTNo.Trim();
        if (req.BuyDate != null) item.BuyDate = req.BuyDate.Trim();
        if (req.SecretNo != null) item.SecretNo = req.SecretNo.Trim();
        if (req.WarrantyStartDate != null) item.WarrantyStartDate = req.WarrantyStartDate.Trim();
        if (req.WarrantyExpiredDate != null) item.WarrantyExpiredDate = req.WarrantyExpiredDate.Trim();
        if (req.WarrantyDuration.HasValue) item.WarrantyDuration = Math.Max(0, req.WarrantyDuration.Value);
        if (req.RefNo1 != null) item.RefNo1 = req.RefNo1.Trim();
        if (req.RefBiz1 != null) item.RefBiz1 = req.RefBiz1.Trim();
        if (req.RefNo2 != null) item.RefNo2 = req.RefNo2.Trim();
        if (req.RefBiz2 != null) item.RefBiz2 = req.RefBiz2.Trim();
        if (req.RefNo3 != null) item.RefNo3 = req.RefNo3.Trim();
        if (req.RefBiz3 != null) item.RefBiz3 = req.RefBiz3.Trim();
        if (req.Buyer != null) item.Buyer = req.Buyer.Trim();
        if (req.NetworkProductIDCode != null) item.NetworkProductIDCode = req.NetworkProductIDCode.Trim();
        if (req.ProductIDStatus != null) item.ProductIDStatus = req.ProductIDStatus.Trim();
        if (req.CustomField1 != null) item.CustomField1 = req.CustomField1.Trim();
        if (req.CustomField2 != null) item.CustomField2 = req.CustomField2.Trim();
        if (req.CustomField3 != null) item.CustomField3 = req.CustomField3.Trim();
        if (req.CustomField4 != null) item.CustomField4 = req.CustomField4.Trim();
        if (req.CustomField5 != null) item.CustomField5 = req.CustomField5.Trim();
        if (req.FlagExist != null) item.FlagExist = req.FlagExist.Trim();
        if (req.ms_SpecCode != null) item.ms_SpecCode = req.ms_SpecCode.Trim();
        if (req.ms_SpecName != null) item.ms_SpecName = req.ms_SpecName.Trim();
        if (req.ms_SpecDesc != null) item.ms_SpecDesc = req.ms_SpecDesc.Trim();
        if (req.ppidc_PrdCustomFieldCode != null) item.ppidc_PrdCustomFieldCode = req.ppidc_PrdCustomFieldCode.Trim();
        if (req.ppidc_PrdCustomFieldName != null) item.ppidc_PrdCustomFieldName = req.ppidc_PrdCustomFieldName.Trim();
        if (req.mm_ModelCode != null) item.mm_ModelCode = req.mm_ModelCode.Trim();
        if (req.mb_BrandCode != null) item.mb_BrandCode = req.mb_BrandCode.Trim();
        if (req.mb_BrandName != null) item.mb_BrandName = req.mb_BrandName.Trim();
        if (req.msp_UnitCode != null) item.msp_UnitCode = req.msp_UnitCode.Trim();
        if (req.msp_UnitName != null) item.msp_UnitName = req.msp_UnitName.Trim();
        if (req.ms_CustomField1 != null) item.ms_CustomField1 = req.ms_CustomField1.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ProductID '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductIdAsync(string productId)
    {
        var id = productId?.Trim() ?? "";
        var item = await db.PrdProductIds.FirstOrDefaultAsync(x => x.ProductID == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Get, $"Không tìm thấy ProductID '{id}'.");
        db.PrdProductIds.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ProductID '{id}'.");
    }

    public async Task<List<PrdBom>> ListBomsAsync(string? productCodeParent = null, string? productCode = null)
    {
        var q = db.PrdBoms.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(productCodeParent)) { var p = productCodeParent.Trim(); q = q.Where(x => x.ProductCodeParent == p); }
        if (!string.IsNullOrWhiteSpace(productCode)) { var c = productCode.Trim(); q = q.Where(x => x.ProductCode == c); }
        return await q.OrderBy(x => x.ProductCodeParent).ThenBy(x => x.ProductCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdBom? Data)> CreateBomAsync(PrdBom model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductCode) || string.IsNullOrWhiteSpace(model.ProductCodeParent))
            return (false, 400, ProductServiceOrderErr.ET_MetaColGroupSpec_Create_Input_Prd_BOMTblNotFound, "ProductCode và ProductCodeParent bắt buộc.", null);
        var p = model.ProductCodeParent.Trim();
        var c = model.ProductCode.Trim();
        if (await db.PrdBoms.AnyAsync(x => x.ProductCodeParent == p && x.ProductCode == c))
            return (false, 409, ProductServiceOrderErr.ET_MetaColGroupSpec_Create_Input_Prd_BOMTblNotFound, $"BOM '{p} → {c}' đã tồn tại.", null);

        var row = new PrdBom
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ProductCode = c,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            OrgIDParent = model.OrgIDParent?.Trim() ?? "ORG_DEFAULT",
            ProductCodeParent = p,
            Qty = model.Qty > 0 ? model.Qty : 1m,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            mp_ProductCode = model.mp_ProductCode?.Trim() ?? c,
            mp_ProductName = model.mp_ProductName?.Trim(),
            mp_UPBuy = Math.Max(0, model.mp_UPBuy),
            mp_UPSell = Math.Max(0, model.mp_UPSell),
            mp_ProductCodeUser = model.mp_ProductCodeUser?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.PrdBoms.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo định mức BOM '{p} → {c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdBom? Data)> UpdateBomAsync(int id, PrdBomUpdateReq req, string user)
    {
        var item = await db.PrdBoms.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.ET_MetaColGroupSpec_Create_Input_Prd_BOMTblNotFound, $"Không tìm thấy BOM #{id}.", null);

        if (req.Qty.HasValue && req.Qty.Value > 0) item.Qty = req.Qty.Value;
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.mp_ProductName != null) item.mp_ProductName = req.mp_ProductName.Trim();
        if (req.mp_UPBuy.HasValue) item.mp_UPBuy = Math.Max(0, req.mp_UPBuy.Value);
        if (req.mp_UPSell.HasValue) item.mp_UPSell = Math.Max(0, req.mp_UPSell.Value);
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật BOM #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBomAsync(int id)
    {
        var item = await db.PrdBoms.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.ET_MetaColGroupSpec_Create_Input_Prd_BOMTblNotFound, $"Không tìm thấy BOM #{id}.");
        db.PrdBoms.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa BOM #{id}.");
    }

    public async Task<List<ProductCustomField>> ListCustomFieldsAsync(string? code = null)
    {
        var q = db.ProductCustomFields.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.ProductCustomFieldCode == c); }
        return await q.OrderBy(x => x.ProductCustomFieldCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ProductCustomField? Data)> CreateCustomFieldAsync(ProductCustomField model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductCustomFieldCode) || string.IsNullOrWhiteSpace(model.ProductCustomFieldName))
            return (false, 400, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Create, "ProductCustomFieldCode và Name bắt buộc.", null);
        var code = model.ProductCustomFieldCode.Trim();
        if (await db.ProductCustomFields.AnyAsync(x => x.ProductCustomFieldCode == code))
            return (false, 409, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Create, $"Trường '{code}' đã tồn tại.", null);

        var row = new ProductCustomField
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ProductCustomFieldCode = code,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ProductCustomFieldName = model.ProductCustomFieldName.Trim(),
            DBPhysicalType = string.IsNullOrWhiteSpace(model.DBPhysicalType) ? "nvarchar" : model.DBPhysicalType.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.ProductCustomFields.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo trường SP '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, ProductCustomField? Data)> UpdateCustomFieldAsync(string code, ProductCustomFieldUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.ProductCustomFields.FirstOrDefaultAsync(x => x.ProductCustomFieldCode == c);
        if (item == null) return (false, 404, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Get, $"Không tìm thấy trường '{c}'.", null);

        if (req.ProductCustomFieldName != null) item.ProductCustomFieldName = req.ProductCustomFieldName.Trim();
        if (req.DBPhysicalType != null) item.DBPhysicalType = req.DBPhysicalType.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật trường SP '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomFieldAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.ProductCustomFields.FirstOrDefaultAsync(x => x.ProductCustomFieldCode == c);
        if (item == null) return (false, 404, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Get, $"Không tìm thấy trường '{c}'.");
        db.ProductCustomFields.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa trường SP '{c}'.");
    }

    public async Task<List<MstProductImage>> ListProductImagesAsync(string? productCode = null)
    {
        var q = db.MstProductImages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(productCode)) { var c = productCode.Trim(); q = q.Where(x => x.ProductCode == c); }
        return await q.OrderBy(x => x.Idx).ThenByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductImage? Data)> AddProductImageAsync(MstProductImage model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductCode))
            return (false, 400, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Create, "ProductCode bắt buộc.", null);
        var row = new MstProductImage
        {
            AutoID = model.AutoID > 0 ? model.AutoID : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Idx = model.Idx,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ProductCode = model.ProductCode.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ProductImagePath = model.ProductImagePath?.Trim(),
            ProductImageSpec = model.ProductImageSpec?.Trim(),
            FlagIsImagePath = model.FlagIsImagePath == "0" ? "0" : "1",
            ProductImageName = model.ProductImageName?.Trim(),
            ProductImageDesc = model.ProductImageDesc?.Trim(),
            FlagPrimaryImage = model.FlagPrimaryImage == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstProductImages.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm ảnh SP '{row.ProductCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductImageAsync(int id)
    {
        var item = await db.MstProductImages.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.OS_PrdCenter_Prd_ProductID_Get, $"Không tìm thấy ảnh SP #{id}.");
        db.MstProductImages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ảnh SP #{id}.");
    }

    public async Task<List<SerRoProductPart>> ListRoPartsAsync(string? roNoSys = null)
    {
        var q = db.SerRoProductParts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(roNoSys)) { var r = roNoSys.Trim(); q = q.Where(x => x.RONoSys == r); }
        return await q.OrderBy(x => x.RONoSys).ThenBy(x => x.IdxPrdPart).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRoProductPart? Data)> AddRoPartAsync(SerRoProductPart model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.RONoSys) || string.IsNullOrWhiteSpace(model.ProductCodePart))
            return (false, 400, ProductServiceOrderErr.MstCustomerV20GetROByID_RONoSysInvalid, "RONoSys và ProductCodePart bắt buộc.", null);
        var row = new SerRoProductPart
        {
            RONoSys = model.RONoSys.Trim(),
            IdxPrdPart = model.IdxPrdPart > 0 ? model.IdxPrdPart : 1,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ProductCodePart = model.ProductCodePart.Trim(),
            ProductCodeUserPart = model.ProductCodeUserPart?.Trim() ?? model.ProductCodePart.Trim(),
            ProductNamePart = string.IsNullOrWhiteSpace(model.ProductNamePart) ? model.ProductCodePart.Trim() : model.ProductNamePart.Trim(),
            UnitCode = model.UnitCode?.Trim() ?? "CAI",
            RepairType = model.RepairType?.Trim(),
            ObjectType = model.ObjectType?.Trim() ?? "KHACHHANG",
            Qty = model.Qty > 0 ? model.Qty : 1m,
            Remark = model.Remark?.Trim(),
            motp_ObjectTypeName = model.motp_ObjectTypeName?.Trim(),
            sro_RONo = model.sro_RONo?.Trim(),
            GroupRepairType = model.GroupRepairType?.Trim(),
            GroupRepairTypeName = model.GroupRepairTypeName?.Trim(),
            mu_UnitName = model.mu_UnitName?.Trim()
        };
        db.SerRoProductParts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm phụ tùng RO '{row.RONoSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRoPartAsync(int id)
    {
        var item = await db.SerRoProductParts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.MstCustomerV20GetROByID_RONoSysInvalid, $"Không tìm thấy phụ tùng #{id}.");
        db.SerRoProductParts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa phụ tùng #{id}.");
    }

    public async Task<List<SerRoProductService>> ListRoServicesAsync(string? roNoSys = null)
    {
        var q = db.SerRoProductServices.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(roNoSys)) { var r = roNoSys.Trim(); q = q.Where(x => x.RONoSys == r); }
        return await q.OrderBy(x => x.RONoSys).ThenBy(x => x.IdxPrdService).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, SerRoProductService? Data)> AddRoServiceAsync(SerRoProductService model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.RONoSys) || string.IsNullOrWhiteSpace(model.ProductCodeService))
            return (false, 400, ProductServiceOrderErr.MstCustomerV20GetROByID_RONoSysInvalid, "RONoSys và ProductCodeService bắt buộc.", null);
        var row = new SerRoProductService
        {
            RONoSys = model.RONoSys.Trim(),
            IdxPrdService = model.IdxPrdService > 0 ? model.IdxPrdService : 1,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ProductCodeService = model.ProductCodeService.Trim(),
            ProductCodeUserService = model.ProductCodeUserService?.Trim() ?? model.ProductCodeService.Trim(),
            ProductNameService = string.IsNullOrWhiteSpace(model.ProductNameService) ? model.ProductCodeService.Trim() : model.ProductNameService.Trim(),
            UnitCode = model.UnitCode?.Trim() ?? "GIO",
            RepairType = model.RepairType?.Trim(),
            ObjectType = model.ObjectType?.Trim() ?? "KHACHHANG",
            Qty = model.Qty > 0 ? model.Qty : 1m,
            Remark = model.Remark?.Trim(),
            motp_ObjectTypeName = model.motp_ObjectTypeName?.Trim(),
            sropst_GroupRepairType = model.sropst_GroupRepairType?.Trim(),
            GroupRepairType = model.GroupRepairType?.Trim(),
            GroupRepairTypeName = model.GroupRepairTypeName?.Trim()
        };
        db.SerRoProductServices.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm công việc RO '{row.RONoSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRoServiceAsync(int id)
    {
        var item = await db.SerRoProductServices.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, ProductServiceOrderErr.MstCustomerV20GetROByID_RONoSysInvalid, $"Không tìm thấy công việc #{id}.");
        db.SerRoProductServices.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa công việc #{id}.");
    }
}
