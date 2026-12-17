using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public interface ICustomerRelationService
{
    Task<List<MstCustomerContact>> ListContactsAsync(string? customerCodeSys = null, string? contactName = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerContact? Data)> AddContactAsync(MstCustomerContact model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteContactAsync(int id);

    Task<List<MstCustomerHist>> ListHistsAsync(string? customerCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerHist? Data)> AddHistAsync(MstCustomerHist model, string user);

    Task<List<MstCustomerInArea>> ListInAreasAsync(string? customerCodeSys = null, string? areaCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerInArea? Data)> AddInAreaAsync(MstCustomerInArea model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInAreaAsync(int id);

    Task<List<MstCustomerInCustomerGroup>> ListInGroupsAsync(string? customerCodeSys = null, string? customerGrpCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerInCustomerGroup? Data)> AddInGroupAsync(MstCustomerInCustomerGroup model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInGroupAsync(int id);

    Task<List<MstCustomerInPartnerType>> ListInPartnerTypesAsync(string? customerCodeSys = null, string? partnerType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerInPartnerType? Data)> AddInPartnerTypeAsync(MstCustomerInPartnerType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInPartnerTypeAsync(int id);
}

public class CustomerRelationService(AppDbContext db) : ICustomerRelationService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstCustomerContact>> ListContactsAsync(string? customerCodeSys = null, string? contactName = null)
    {
        var q = db.MstCustomerContacts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(contactName))
        {
            var pat = MauLike(contactName);
            q = q.Where(x => x.mcc_CustomerName != null && EF.Functions.Like(x.mcc_CustomerName, pat));
        }
        return await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerContact? Data)> AddContactAsync(MstCustomerContact model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.CustomerCodeSysContact))
            return (false, 400, CustomerRelationErr.Mst_CustomerDefaultTiket_Update_InvalidInput, "CustomerCodeSys và CustomerCodeSysContact không được trống.", null);
        var c1 = model.CustomerCodeSys.Trim();
        var c2 = model.CustomerCodeSysContact.Trim();
        if (await db.MstCustomerContacts.AnyAsync(x => x.CustomerCodeSys == c1 && x.CustomerCodeSysContact == c2))
            return (false, 409, CustomerRelationErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Người liên hệ '{c2}' đã gắn với '{c1}'.", null);

        var row = new MstCustomerContact
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = c1,
            CustomerCodeSysContact = c2,
            NetworkID = model.NetworkID?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            mcc_CustomerCodeSys = model.mcc_CustomerCodeSys?.Trim() ?? c2,
            mcc_CustomerCode = model.mcc_CustomerCode?.Trim(),
            mcc_CustomerName = model.mcc_CustomerName?.Trim(),
            mcc_CustomerNameEN = model.mcc_CustomerNameEN?.Trim(),
            mcc_CustomerAvatarName = model.mcc_CustomerAvatarName?.Trim(),
            mcc_CustomerAvatarPath = model.mcc_CustomerAvatarPath?.Trim(),
            mcc_JsonCustomerInfo = model.mcc_JsonCustomerInfo,
            mcc_CustomerPhoneJson = model.mcc_CustomerPhoneJson,
            mcc_CustomerEmailJson = model.mcc_CustomerEmailJson,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerContacts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gắn người liên hệ '{c2}' cho '{c1}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteContactAsync(int id)
    {
        var item = await db.MstCustomerContacts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerRelationErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy liên hệ #{id}.");
        db.MstCustomerContacts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa liên hệ #{id}.");
    }

    public async Task<List<MstCustomerHist>> ListHistsAsync(string? customerCodeSys = null)
    {
        var q = db.MstCustomerHists.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerHist? Data)> AddHistAsync(MstCustomerHist model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys))
            return (false, 400, CustomerRelationErr.Mst_CustomerDefaultTiket_Update_InvalidInput, "CustomerCodeSys không được trống.", null);
        var now = NowStr();
        var row = new MstCustomerHist
        {
            AutoId = model.AutoId > 0 ? model.AutoId : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            JsonCustomerInfoHist = model.JsonCustomerInfoHist ?? "{}",
            LUDTimeUTC = now,
            LUBy = user,
            LUByName = model.LUByName?.Trim() ?? user,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.MstCustomerHists.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã ghi lịch sử khách hàng.", row);
    }

    public async Task<List<MstCustomerInArea>> ListInAreasAsync(string? customerCodeSys = null, string? areaCode = null)
    {
        var q = db.MstCustomerInAreas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(areaCode)) { var a = areaCode.Trim(); q = q.Where(x => x.AreaCode == a); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerInArea? Data)> AddInAreaAsync(MstCustomerInArea model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.AreaCode))
            return (false, 400, CustomerRelationErr.Mst_Area_Save_InvalidAreaCode, "CustomerCodeSys và AreaCode không được trống.", null);
        var c = model.CustomerCodeSys.Trim();
        var a = model.AreaCode.Trim();
        if (await db.MstCustomerInAreas.AnyAsync(x => x.CustomerCodeSys == c && x.AreaCode == a))
            return (false, 409, CustomerRelationErr.Mst_Area_Save_InvalidAreaCode, $"Khách hàng '{c}' đã thuộc khu vực '{a}'.", null);
        var row = new MstCustomerInArea
        {
            CustomerCodeSys = c,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            AreaCode = a,
            NetworkID = model.NetworkID?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            CustomerName = model.CustomerName?.Trim(),
            AreaName = model.AreaName?.Trim(),
            ProvinceCode = model.ProvinceCode?.Trim(),
            AssignedBranchCode = model.AssignedBranchCode?.Trim(),
            ServiceTier = model.ServiceTier?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim()
        };
        db.MstCustomerInAreas.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán khu vực '{a}' cho '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInAreaAsync(int id)
    {
        var item = await db.MstCustomerInAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerRelationErr.Mst_Area_Save_InvalidAreaCode, $"Không tìm thấy bản ghi #{id}.");
        db.MstCustomerInAreas.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bản ghi #{id}.");
    }

    public async Task<List<MstCustomerInCustomerGroup>> ListInGroupsAsync(string? customerCodeSys = null, string? customerGrpCode = null)
    {
        var q = db.MstCustomerInCustomerGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(customerGrpCode)) { var g = customerGrpCode.Trim(); q = q.Where(x => x.CustomerGrpCode == g); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerInCustomerGroup? Data)> AddInGroupAsync(MstCustomerInCustomerGroup model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.CustomerGrpCode))
            return (false, 400, CustomerRelationErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerCodeSys và CustomerGrpCode không được trống.", null);
        var c = model.CustomerCodeSys.Trim();
        var g = model.CustomerGrpCode.Trim();
        if (await db.MstCustomerInCustomerGroups.AnyAsync(x => x.CustomerCodeSys == c && x.CustomerGrpCode == g))
            return (false, 409, CustomerRelationErr.Mst_CustomerGroup_Create_InvalidInput, $"Khách hàng '{c}' đã thuộc nhóm '{g}'.", null);
        var row = new MstCustomerInCustomerGroup
        {
            CustomerGrpCode = g,
            CustomerCodeSys = c,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            mc_CustomerCodeSys = model.mc_CustomerCodeSys?.Trim() ?? c,
            mc_CustomerCode = model.mc_CustomerCode?.Trim(),
            mc_CustomerName = model.mc_CustomerName?.Trim(),
            mcg_CustomerGrpCode = model.mcg_CustomerGrpCode?.Trim() ?? g,
            mcg_CustomerGrpName = model.mcg_CustomerGrpName?.Trim(),
            mcg_FlagActive = model.mcg_FlagActive?.Trim() ?? "1",
            SolutionCode = model.SolutionCode?.Trim(),
            FunctionActionType = model.FunctionActionType?.Trim(),
            CodeGuid = model.CodeGuid?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerInCustomerGroups.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán nhóm '{g}' cho '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInGroupAsync(int id)
    {
        var item = await db.MstCustomerInCustomerGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerRelationErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy bản ghi #{id}.");
        db.MstCustomerInCustomerGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bản ghi #{id}.");
    }

    public async Task<List<MstCustomerInPartnerType>> ListInPartnerTypesAsync(string? customerCodeSys = null, string? partnerType = null)
    {
        var q = db.MstCustomerInPartnerTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(partnerType)) { var p = partnerType.Trim(); q = q.Where(x => x.PartnerType == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerInPartnerType? Data)> AddInPartnerTypeAsync(MstCustomerInPartnerType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.PartnerType))
            return (false, 400, CustomerRelationErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, "CustomerCodeSys và PartnerType không được trống.", null);
        var c = model.CustomerCodeSys.Trim();
        var p = model.PartnerType.Trim();
        if (await db.MstCustomerInPartnerTypes.AnyAsync(x => x.CustomerCodeSys == c && x.PartnerType == p))
            return (false, 409, CustomerRelationErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Khách hàng '{c}' đã gắn loại đối tác '{p}'.", null);
        var row = new MstCustomerInPartnerType
        {
            CustomerCodeSys = c,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            PartnerType = p,
            NetworkID = model.NetworkID?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            mc_CustomerCodeSys = model.mc_CustomerCodeSys?.Trim() ?? c,
            mc_CustomerCode = model.mc_CustomerCode?.Trim(),
            mc_CustomerName = model.mc_CustomerName?.Trim(),
            mpt_PartnerType = model.mpt_PartnerType?.Trim() ?? p,
            mpt_PartnerTypeName = model.mpt_PartnerTypeName?.Trim(),
            mpt_FlagActive = model.mpt_FlagActive?.Trim() ?? "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerInPartnerTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán loại đối tác '{p}' cho '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInPartnerTypeAsync(int id)
    {
        var item = await db.MstCustomerInPartnerTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerRelationErr.Mst_PartnerType_CheckDB_PartnerTypeNotFound, $"Không tìm thấy bản ghi #{id}.");
        db.MstCustomerInPartnerTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bản ghi #{id}.");
    }
}
