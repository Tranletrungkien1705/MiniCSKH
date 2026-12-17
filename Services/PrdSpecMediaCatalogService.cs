using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSpecType1UpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? SpecType1Name = null, string? Remark = null, string? FlagActive = null);
public record MstSpecType2UpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? SpecType2Name = null, string? Remark = null, string? FlagActive = null);
public record MstProductGroupUpdateReq(string? SrcOrgID = null, string? NetworkID = null, string? ProductGrpCodeParent = null, string? ProductGrpBUCode = null, string? ProductGrpBUPattern = null, string? ProductGrpName = null, int? ProductGrpLevel = null, string? FlagActive = null);
public record MstAttributeUpdateReq(string? NetworkID = null, string? AttributeName = null, string? FlagActive = null, string? DataType = null, string? UnitOfMeasure = null, bool? IsVariantAxis = null, bool? IsWarrantyRelevant = null, string? Description = null, string? LogLUDTimeUTC = null);

public interface IPrdSpecMediaCatalogService
{
    Task<List<MstSpecType1>> ListSpecType1sAsync(string? specType1 = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType1? Data)> CreateSpecType1Async(MstSpecType1 model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType1? Data)> UpdateSpecType1Async(string specType1, MstSpecType1UpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecType1Async(string specType1);

    Task<List<MstSpecType2>> ListSpecType2sAsync(string? specType2 = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType2? Data)> CreateSpecType2Async(MstSpecType2 model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType2? Data)> UpdateSpecType2Async(string specType2, MstSpecType2UpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecType2Async(string specType2);

    Task<List<MstSpecImage>> ListSpecImagesAsync(string? specCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecImage? Data)> CreateSpecImageAsync(MstSpecImage model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecImageAsync(int id);

    Task<List<MstSpecFile>> ListSpecFilesAsync(string? specCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecFile? Data)> CreateSpecFileAsync(MstSpecFile model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecFileAsync(int id);

    Task<(List<MstProductGroup> Items, int Total, int Page, int PageSize)> SearchProductGroupsAsync(string? keyword = null, string? parentCode = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductGroup? Data)> CreateProductGroupAsync(MstProductGroup model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductGroup? Data)> UpdateProductGroupAsync(string grpCode, MstProductGroupUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductGroupAsync(string grpCode);

    Task<List<MstAttribute>> ListAttributesAsync(string? attributeCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAttribute? Data)> CreateAttributeAsync(MstAttribute model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAttribute? Data)> UpdateAttributeAsync(string attributeCode, MstAttributeUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAttributeAsync(string attributeCode);

    Task<List<PrdAttribute>> ListPrdAttributesAsync(string? productCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdAttribute? Data)> SavePrdAttributeAsync(PrdAttribute model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePrdAttributeAsync(int id);
}

public class PrdSpecMediaCatalogService(AppDbContext db) : IPrdSpecMediaCatalogService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstSpecType1>> ListSpecType1sAsync(string? specType1 = null, string? keyword = null)
    {
        var q = db.MstSpecType1s.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specType1)) { var c = specType1.Trim(); q = q.Where(x => x.SpecType1 == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SpecType1, pat, "\\") || EF.Functions.Like(x.SpecType1Name, pat, "\\"));
        }
        return await q.OrderBy(x => x.SpecType1).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType1? Data)> CreateSpecType1Async(MstSpecType1 model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecType1) || string.IsNullOrWhiteSpace(model.SpecType1Name))
            return (false, 400, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType1_Create, "SpecType1 và SpecType1Name bắt buộc.", null);
        var code = model.SpecType1.Trim();
        if (await db.MstSpecType1s.AnyAsync(x => x.SpecType1 == code))
            return (false, 409, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType1_Create, $"SpecType1 '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.SpecType1 = code;
        model.SpecType1Name = model.SpecType1Name.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstSpecType1s.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_SpecType1 '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType1? Data)> UpdateSpecType1Async(string specType1, MstSpecType1UpdateReq req, string user)
    {
        var code = specType1?.Trim() ?? "";
        var item = await db.MstSpecType1s.FirstOrDefaultAsync(x => x.SpecType1 == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType1_Get, $"Không tìm thấy SpecType1 '{code}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SpecType1Name != null) item.SpecType1Name = req.SpecType1Name.Trim();
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_SpecType1 '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecType1Async(string specType1)
    {
        var code = specType1?.Trim() ?? "";
        var item = await db.MstSpecType1s.FirstOrDefaultAsync(x => x.SpecType1 == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType1_Delete, $"Không tìm thấy SpecType1 '{code}'.");
        db.MstSpecType1s.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_SpecType1 '{code}'.");
    }

    public async Task<List<MstSpecType2>> ListSpecType2sAsync(string? specType2 = null, string? keyword = null)
    {
        var q = db.MstSpecType2s.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specType2)) { var c = specType2.Trim(); q = q.Where(x => x.SpecType2 == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.SpecType2, pat, "\\") || EF.Functions.Like(x.SpecType2Name, pat, "\\"));
        }
        return await q.OrderBy(x => x.SpecType2).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType2? Data)> CreateSpecType2Async(MstSpecType2 model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecType2) || string.IsNullOrWhiteSpace(model.SpecType2Name))
            return (false, 400, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType2_Create, "SpecType2 và SpecType2Name bắt buộc.", null);
        var code = model.SpecType2.Trim();
        if (await db.MstSpecType2s.AnyAsync(x => x.SpecType2 == code))
            return (false, 409, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType2_Create, $"SpecType2 '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.SpecType2 = code;
        model.SpecType2Name = model.SpecType2Name.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstSpecType2s.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_SpecType2 '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecType2? Data)> UpdateSpecType2Async(string specType2, MstSpecType2UpdateReq req, string user)
    {
        var code = specType2?.Trim() ?? "";
        var item = await db.MstSpecType2s.FirstOrDefaultAsync(x => x.SpecType2 == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType2_Get, $"Không tìm thấy SpecType2 '{code}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SpecType2Name != null) item.SpecType2Name = req.SpecType2Name.Trim();
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_SpecType2 '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecType2Async(string specType2)
    {
        var code = specType2?.Trim() ?? "";
        var item = await db.MstSpecType2s.FirstOrDefaultAsync(x => x.SpecType2 == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_SpecType2_Delete, $"Không tìm thấy SpecType2 '{code}'.");
        db.MstSpecType2s.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_SpecType2 '{code}'.");
    }

    public async Task<List<MstSpecImage>> ListSpecImagesAsync(string? specCode = null)
    {
        var q = db.MstSpecImages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specCode)) { var s = specCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        return await q.OrderBy(x => x.SpecCode).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecImage? Data)> CreateSpecImageAsync(MstSpecImage model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecCode) || string.IsNullOrWhiteSpace(model.SpecImageName))
            return (false, 400, PrdSpecMediaCatalogErr.Mst_Spec_Add_Input_Mst_SpecImageTblNotFound, "SpecCode và SpecImageName bắt buộc.", null);
        model.Id = 0;
        model.SpecCode = model.SpecCode.Trim();
        model.SpecImageName = model.SpecImageName.Trim();
        model.FlagPrimaryImage = model.FlagPrimaryImage is "0" or "1" ? model.FlagPrimaryImage : "0";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstSpecImages.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm Mst_SpecImage '{model.SpecImageName}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecImageAsync(int id)
    {
        var item = await db.MstSpecImages.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.Mst_Spec_Add_Input_Mst_SpecImageTblNotFound, $"Không tìm thấy Mst_SpecImage #{id}.");
        db.MstSpecImages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_SpecImage #{id}.");
    }

    public async Task<List<MstSpecFile>> ListSpecFilesAsync(string? specCode = null)
    {
        var q = db.MstSpecFiles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specCode)) { var s = specCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        return await q.OrderBy(x => x.SpecCode).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecFile? Data)> CreateSpecFileAsync(MstSpecFile model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecCode) || string.IsNullOrWhiteSpace(model.SpecFileName))
            return (false, 400, PrdSpecMediaCatalogErr.Mst_Spec_Add_Input_Mst_SpecFilesTblNotFound, "SpecCode và SpecFileName bắt buộc.", null);
        model.Id = 0;
        model.SpecCode = model.SpecCode.Trim();
        model.SpecFileName = model.SpecFileName.Trim();
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstSpecFiles.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm Mst_SpecFiles '{model.SpecFileName}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecFileAsync(int id)
    {
        var item = await db.MstSpecFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.Mst_Spec_Add_Input_Mst_SpecFilesTblNotFound, $"Không tìm thấy Mst_SpecFiles #{id}.");
        db.MstSpecFiles.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_SpecFiles #{id}.");
    }

    public async Task<(List<MstProductGroup> Items, int Total, int Page, int PageSize)> SearchProductGroupsAsync(string? keyword = null, string? parentCode = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstProductGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(parentCode)) { var p = parentCode.Trim(); q = q.Where(x => x.ProductGrpCodeParent == p); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.ProductGrpCode, pat, "\\") || EF.Functions.Like(x.ProductGrpName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ProductGrpLevel).ThenBy(x => x.ProductGrpCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductGroup? Data)> CreateProductGroupAsync(MstProductGroup model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductGrpCode) || string.IsNullOrWhiteSpace(model.ProductGrpName))
            return (false, 400, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Add, "ProductGrpCode và ProductGrpName bắt buộc.", null);
        var code = model.ProductGrpCode.Trim();
        if (await db.MstProductGroups.AnyAsync(x => x.ProductGrpCode == code))
            return (false, 409, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Add, $"ProductGrpCode '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.ProductGrpCode = code;
        model.ProductGrpName = model.ProductGrpName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.MstProductGroups.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_ProductGroup '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstProductGroup? Data)> UpdateProductGroupAsync(string grpCode, MstProductGroupUpdateReq req)
    {
        var code = grpCode?.Trim() ?? "";
        var item = await db.MstProductGroups.FirstOrDefaultAsync(x => x.ProductGrpCode == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Get, $"Không tìm thấy ProductGrpCode '{code}'.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.ProductGrpCodeParent != null) item.ProductGrpCodeParent = req.ProductGrpCodeParent.Trim();
        if (req.ProductGrpBUCode != null) item.ProductGrpBUCode = req.ProductGrpBUCode.Trim();
        if (req.ProductGrpBUPattern != null) item.ProductGrpBUPattern = req.ProductGrpBUPattern.Trim();
        if (req.ProductGrpName != null) item.ProductGrpName = req.ProductGrpName.Trim();
        if (req.ProductGrpLevel.HasValue) item.ProductGrpLevel = req.ProductGrpLevel.Value;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_ProductGroup '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteProductGroupAsync(string grpCode)
    {
        var code = grpCode?.Trim() ?? "";
        var item = await db.MstProductGroups.FirstOrDefaultAsync(x => x.ProductGrpCode == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Del, $"Không tìm thấy ProductGrpCode '{code}'.");
        db.MstProductGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_ProductGroup '{code}'.");
    }

    public async Task<List<MstAttribute>> ListAttributesAsync(string? attributeCode = null)
    {
        var q = db.MstAttributes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(attributeCode)) { var c = attributeCode.Trim(); q = q.Where(x => x.AttributeCode == c); }
        return await q.OrderBy(x => x.AttributeCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAttribute? Data)> CreateAttributeAsync(MstAttribute model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.AttributeCode) || string.IsNullOrWhiteSpace(model.AttributeName))
            return (false, 400, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Add, "AttributeCode và AttributeName bắt buộc.", null);
        var code = model.AttributeCode.Trim();
        if (await db.MstAttributes.AnyAsync(x => x.AttributeCode == code))
            return (false, 409, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Add, $"AttributeCode '{code}' đã tồn tại.", null);

        model.Id = 0;
        model.AttributeCode = code;
        model.AttributeName = model.AttributeName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.MstAttributes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_Attribute '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstAttribute? Data)> UpdateAttributeAsync(string attributeCode, MstAttributeUpdateReq req)
    {
        var code = attributeCode?.Trim() ?? "";
        var item = await db.MstAttributes.FirstOrDefaultAsync(x => x.AttributeCode == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Get, $"Không tìm thấy AttributeCode '{code}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.AttributeName != null) item.AttributeName = req.AttributeName.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
                if (req.DataType != null) item.DataType = req.DataType.Trim();
        if (req.UnitOfMeasure != null) item.UnitOfMeasure = req.UnitOfMeasure.Trim();
        if (req.IsVariantAxis.HasValue) item.IsVariantAxis = req.IsVariantAxis.Value;
        if (req.IsWarrantyRelevant.HasValue) item.IsWarrantyRelevant = req.IsWarrantyRelevant.Value;
        if (req.Description != null) item.Description = req.Description.Trim();
        if (req.LogLUDTimeUTC != null) item.LogLUDTimeUTC = req.LogLUDTimeUTC.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_Attribute '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteAttributeAsync(string attributeCode)
    {
        var code = attributeCode?.Trim() ?? "";
        var item = await db.MstAttributes.FirstOrDefaultAsync(x => x.AttributeCode == code);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Del, $"Không tìm thấy AttributeCode '{code}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var prdAttrs = await db.PrdAttributes.Where(x => x.AttributeCode == code).ToListAsync();
            if (prdAttrs.Count > 0) db.PrdAttributes.RemoveRange(prdAttrs);
            db.MstAttributes.Remove(item);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã xóa Mst_Attribute '{code}' cùng {prdAttrs.Count} Prd_Attribute liên quan.");
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<List<PrdAttribute>> ListPrdAttributesAsync(string? productCode = null)
    {
        var q = db.PrdAttributes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(productCode)) { var p = productCode.Trim(); q = q.Where(x => x.ProductCode == p); }
        return await q.OrderBy(x => x.ProductCode).ThenBy(x => x.AttributeCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PrdAttribute? Data)> SavePrdAttributeAsync(PrdAttribute model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ProductCode) || string.IsNullOrWhiteSpace(model.AttributeCode))
            return (false, 400, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Add, "ProductCode và AttributeCode bắt buộc.", null);
        var p = model.ProductCode.Trim();
        var a = model.AttributeCode.Trim();
        var existing = await db.PrdAttributes.FirstOrDefaultAsync(x => x.ProductCode == p && x.AttributeCode == a);
        if (existing != null)
        {
            existing.AttributeValue = model.AttributeValue?.Trim() ?? "";
            await db.SaveChangesAsync();
            return (true, 200, null, $"Đã cập nhật Prd_Attribute '{p}/{a}'.", existing);
        }
        model.Id = 0;
        model.ProductCode = p;
        model.AttributeCode = a;
        model.AttributeValue = model.AttributeValue?.Trim() ?? "";
        db.PrdAttributes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm Prd_Attribute '{p}/{a}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePrdAttributeAsync(int id)
    {
        var item = await db.PrdAttributes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, PrdSpecMediaCatalogErr.OS_PrdCenter_Mst_Spec_Del, $"Không tìm thấy Prd_Attribute #{id}.");
        db.PrdAttributes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Prd_Attribute #{id}.");
    }
}
