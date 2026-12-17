using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstCustomerGroupPage(List<MstCustomerGroup> Items, int Total, int Page, int PageSize);
public record MstCustomerGroupUpdateReq(string? CustomerGrpName = null, string? CustomerGrpCodeParent = null, string? CustomerGrpBUCode = null, string? CustomerGrpBUPattern = null, string? CustomerGrpLevel = null, string? CustomerGrpDesc = null, string? FlagActive = null, string? NetworkID = null);
public record MstCustomerSourceUpdateReq(string? CustomerSourceName = null, string? CustomerSourceCodeParent = null, string? CustomerSourceBUCode = null, string? CustomerSourceDesc = null, string? FlagActive = null, string? CustomerSourceBUPattern = null, string? CustomerSourceLevel = null, string? SolutionCode = null, string? FunctionActionType = null, string? NetworkID = null);
public record MstCustomerTypeUpdateReq(string? CustomerTypeName = null, string? CustomerTypeDesc = null, string? FlagActive = null, string? SolutionCode = null, string? FunctionActionType = null, string? NetworkID = null);

public interface IMstCustomerCatalogService
{
    Task<MstCustomerGroupPage> SearchGroupsAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstCustomerGroup?> GetGroupAsync(string code);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGroup? Data)> CreateGroupAsync(MstCustomerGroup model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGroup? Data)> UpdateGroupAsync(string code, MstCustomerGroupUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupAsync(string code);

    Task<List<MstCustomerSource>> SearchSourcesAsync(string? code = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerSource? Data)> CreateSourceAsync(MstCustomerSource model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerSource? Data)> UpdateSourceAsync(string code, MstCustomerSourceUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceAsync(string code);

    Task<List<MstCustomerType>> SearchTypesAsync(string? code = null, string? name = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerType? Data)> CreateTypeAsync(MstCustomerType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerType? Data)> UpdateTypeAsync(string code, MstCustomerTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTypeAsync(string code);
}

public class MstCustomerCatalogService(AppDbContext db) : IMstCustomerCatalogService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<MstCustomerGroupPage> SearchGroupsAsync(string? code = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstCustomerGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CustomerGrpCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.CustomerGrpName, pat)); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<MstCustomerGroup?> GetGroupAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Task.FromResult<MstCustomerGroup?>(null);
        var c = code.Trim();
        return db.MstCustomerGroups.FirstOrDefaultAsync(x => x.CustomerGrpCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGroup? Data)> CreateGroupAsync(MstCustomerGroup model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerGrpCode) || string.IsNullOrWhiteSpace(model.CustomerGrpName))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Create_InvalidInput, "Mã nhóm và tên nhóm khách hàng không được để trống.", null);
        var code = model.CustomerGrpCode.Trim();
        if (await db.MstCustomerGroups.AnyAsync(x => x.CustomerGrpCode == code))
            return (false, 409, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupExist, $"Nhóm khách hàng '{code}' đã tồn tại.", null);

        var row = new MstCustomerGroup
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            CustomerGrpCode = code,
            NetworkID = model.NetworkID?.Trim(),
            CustomerGrpCodeParent = model.CustomerGrpCodeParent?.Trim(),
            CustomerGrpBUCode = model.CustomerGrpBUCode?.Trim() ?? code,
            CustomerGrpBUPattern = model.CustomerGrpBUPattern?.Trim(),
            CustomerGrpLevel = model.CustomerGrpLevel?.Trim() ?? "1",
            CustomerGrpName = model.CustomerGrpName.Trim(),
            CustomerGrpDesc = model.CustomerGrpDesc?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerGroups.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo nhóm khách hàng '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGroup? Data)> UpdateGroupAsync(string code, MstCustomerGroupUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Update_InvalidInput, "Thiếu CustomerGrpCode.", null);
        var c = code.Trim();
        var item = await db.MstCustomerGroups.FirstOrDefaultAsync(x => x.CustomerGrpCode == c);
        if (item == null)
            return (false, 404, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy nhóm '{c}'.", null);

        if (req.CustomerGrpName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerGrpName))
                return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Update_InvalidInput, "Tên nhóm không được rỗng.", null);
            item.CustomerGrpName = req.CustomerGrpName.Trim();
        }
        if (req.CustomerGrpCodeParent != null) item.CustomerGrpCodeParent = string.IsNullOrWhiteSpace(req.CustomerGrpCodeParent) ? null : req.CustomerGrpCodeParent.Trim();
        if (req.CustomerGrpBUCode != null) item.CustomerGrpBUCode = string.IsNullOrWhiteSpace(req.CustomerGrpBUCode) ? null : req.CustomerGrpBUCode.Trim();
        if (req.CustomerGrpBUPattern != null) item.CustomerGrpBUPattern = string.IsNullOrWhiteSpace(req.CustomerGrpBUPattern) ? null : req.CustomerGrpBUPattern.Trim();
        if (req.CustomerGrpLevel != null) item.CustomerGrpLevel = string.IsNullOrWhiteSpace(req.CustomerGrpLevel) ? null : req.CustomerGrpLevel.Trim();
        if (req.CustomerGrpDesc != null) item.CustomerGrpDesc = string.IsNullOrWhiteSpace(req.CustomerGrpDesc) ? null : req.CustomerGrpDesc.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật nhóm '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Delete_InvalidInput, "Thiếu CustomerGrpCode.");
        var c = code.Trim();
        var item = await db.MstCustomerGroups.FirstOrDefaultAsync(x => x.CustomerGrpCode == c);
        if (item == null)
            return (false, 404, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy nhóm '{c}'.");
        db.MstCustomerGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa nhóm '{c}'.");
    }

    public async Task<List<MstCustomerSource>> SearchSourcesAsync(string? code = null, string? name = null)
    {
        var q = db.MstCustomerSources.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CustomerSourceCode == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.CustomerSourceName, pat)); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerSource? Data)> CreateSourceAsync(MstCustomerSource model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerSourceCode) || string.IsNullOrWhiteSpace(model.CustomerSourceName))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Save_InvalidInput, "Mã nguồn và tên nguồn khách hàng không được trống.", null);
        var code = model.CustomerSourceCode.Trim();
        if (await db.MstCustomerSources.AnyAsync(x => x.CustomerSourceCode == code))
            return (false, 409, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupExist, $"Nguồn '{code}' đã tồn tại.", null);

        var row = new MstCustomerSource
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            CustomerSourceCode = code,
            NetworkID = model.NetworkID?.Trim(),
            CustomerSourceCodeParent = model.CustomerSourceCodeParent?.Trim(),
            CustomerSourceBUCode = model.CustomerSourceBUCode?.Trim() ?? code,
            CustomerSourceBUPattern = model.CustomerSourceBUPattern?.Trim(),
            CustomerSourceLevel = model.CustomerSourceLevel?.Trim() ?? "1",
            CustomerSourceName = model.CustomerSourceName.Trim(),
            CustomerSourceDesc = model.CustomerSourceDesc?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            SolutionCode = model.SolutionCode?.Trim(),
            FunctionActionType = model.FunctionActionType?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerSources.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo nguồn '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerSource? Data)> UpdateSourceAsync(string code, MstCustomerSourceUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Save_InvalidInput, "Thiếu CustomerSourceCode.", null);
        var c = code.Trim();
        var item = await db.MstCustomerSources.FirstOrDefaultAsync(x => x.CustomerSourceCode == c);
        if (item == null)
            return (false, 404, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy nguồn '{c}'.", null);
        if (req.CustomerSourceName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerSourceName))
                return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Save_InvalidInput, "Tên nguồn không được rỗng.", null);
            item.CustomerSourceName = req.CustomerSourceName.Trim();
        }
        if (req.CustomerSourceCodeParent != null) item.CustomerSourceCodeParent = string.IsNullOrWhiteSpace(req.CustomerSourceCodeParent) ? null : req.CustomerSourceCodeParent.Trim();
        if (req.CustomerSourceBUCode != null) item.CustomerSourceBUCode = string.IsNullOrWhiteSpace(req.CustomerSourceBUCode) ? null : req.CustomerSourceBUCode.Trim();
        if (req.CustomerSourceBUPattern != null) item.CustomerSourceBUPattern = string.IsNullOrWhiteSpace(req.CustomerSourceBUPattern) ? null : req.CustomerSourceBUPattern.Trim();
        if (req.CustomerSourceLevel != null) item.CustomerSourceLevel = string.IsNullOrWhiteSpace(req.CustomerSourceLevel) ? null : req.CustomerSourceLevel.Trim();
        if (req.CustomerSourceDesc != null) item.CustomerSourceDesc = string.IsNullOrWhiteSpace(req.CustomerSourceDesc) ? null : req.CustomerSourceDesc.Trim();
        if (req.SolutionCode != null) item.SolutionCode = string.IsNullOrWhiteSpace(req.SolutionCode) ? null : req.SolutionCode.Trim();
        if (req.FunctionActionType != null) item.FunctionActionType = string.IsNullOrWhiteSpace(req.FunctionActionType) ? null : req.FunctionActionType.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật nguồn '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Delete_InvalidInput, "Thiếu CustomerSourceCode.");
        var c = code.Trim();
        var item = await db.MstCustomerSources.FirstOrDefaultAsync(x => x.CustomerSourceCode == c);
        if (item == null)
            return (false, 404, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy nguồn '{c}'.");
        db.MstCustomerSources.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa nguồn '{c}'.");
    }

    public async Task<List<MstCustomerType>> SearchTypesAsync(string? code = null, string? name = null)
    {
        var q = db.MstCustomerTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CustomerType == c); }
        if (!string.IsNullOrWhiteSpace(name)) { var pat = MauLike(name); q = q.Where(x => EF.Functions.Like(x.CustomerTypeName, pat)); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerType? Data)> CreateTypeAsync(MstCustomerType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerType) || string.IsNullOrWhiteSpace(model.CustomerTypeName))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Save_InvalidInput, "Mã loại và tên loại khách hàng không được trống.", null);
        var code = model.CustomerType.Trim();
        if (await db.MstCustomerTypes.AnyAsync(x => x.CustomerType == code))
            return (false, 409, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupExist, $"Loại khách hàng '{code}' đã tồn tại.", null);

        var row = new MstCustomerType
        {
            CustomerType = code,
            NetworkID = model.NetworkID?.Trim(),
            CustomerTypeName = model.CustomerTypeName.Trim(),
            CustomerTypeDesc = model.CustomerTypeDesc?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            SolutionCode = model.SolutionCode?.Trim(),
            FunctionActionType = model.FunctionActionType?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo loại khách hàng '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerType? Data)> UpdateTypeAsync(string code, MstCustomerTypeUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Save_InvalidInput, "Thiếu CustomerType.", null);
        var c = code.Trim();
        var item = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.CustomerType == c);
        if (item == null)
            return (false, 404, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy loại '{c}'.", null);
        if (req.CustomerTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerTypeName))
                return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Save_InvalidInput, "Tên loại khách hàng không được rỗng.", null);
            item.CustomerTypeName = req.CustomerTypeName.Trim();
        }
        if (req.CustomerTypeDesc != null) item.CustomerTypeDesc = string.IsNullOrWhiteSpace(req.CustomerTypeDesc) ? null : req.CustomerTypeDesc.Trim();
        if (req.SolutionCode != null) item.SolutionCode = string.IsNullOrWhiteSpace(req.SolutionCode) ? null : req.SolutionCode.Trim();
        if (req.FunctionActionType != null) item.FunctionActionType = string.IsNullOrWhiteSpace(req.FunctionActionType) ? null : req.FunctionActionType.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật loại '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTypeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstCustomerCatalogErr.Mst_CustomerGroup_Delete_InvalidInput, "Thiếu CustomerType.");
        var c = code.Trim();
        var item = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.CustomerType == c);
        if (item == null)
            return (false, 404, MstCustomerCatalogErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy loại '{c}'.");
        db.MstCustomerTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa loại '{c}'.");
    }
}
