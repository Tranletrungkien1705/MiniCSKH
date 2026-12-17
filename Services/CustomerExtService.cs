using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstCustomerDefaultTiketUpdateReq(string? CustomerCodeSys = null, string? Remark = null, string? CustomerName = null, string? DefaultTicketType = null, string? DefaultPriority = null, string? DepartmentCode = null, string? AgentCode = null, string? ChannelCode = null, string? FlagActive = null, string? LogLUDTimeUTC = null);

public interface ICustomerExtService
{
    Task<List<MstCustomerDefaultTiket>> ListDefaultTiketsAsync(string? srcOrgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerDefaultTiket? Data)> UpsertDefaultTiketAsync(MstCustomerDefaultTiket model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerDefaultTiket? Data)> UpdateDefaultTiketAsync(string srcOrgId, MstCustomerDefaultTiketUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDefaultTiketAsync(string srcOrgId);

    Task<List<MstCustomerUserManager>> ListUserManagersAsync(string? customerCodeSys = null, string? userCodeMng = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerUserManager? Data)> AddUserManagerAsync(MstCustomerUserManager model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserManagerAsync(int id);

    Task<List<UserOwnerCustomer>> ListOwnersV10Async(string? customerCodeSys = null, string? userCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, UserOwnerCustomer? Data)> AddOwnerV10Async(UserOwnerCustomer model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOwnerV10Async(int id);

    Task<List<UserOwnerCustomerV20>> ListOwnersV20Async(string? customerCodeSys = null, string? userCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, UserOwnerCustomerV20? Data)> AddOwnerV20Async(UserOwnerCustomerV20 model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOwnerV20Async(int id);

    Task<List<MstCustomerZaloUserFollower>> ListZaloFollowersAsync(string? customerCodeSys = null, string? followerId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerZaloUserFollower? Data)> AddZaloFollowerAsync(MstCustomerZaloUserFollower model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteZaloFollowerAsync(int id);

    Task<List<MstCustomerSourceImage>> ListSourceImagesAsync(string? customerSourceCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerSourceImage? Data)> AddSourceImageAsync(MstCustomerSourceImage model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceImageAsync(int id);

    Task<List<MstCustomerTypeImage>> ListTypeImagesAsync(string? customerType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerTypeImage? Data)> AddTypeImageAsync(MstCustomerTypeImage model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTypeImageAsync(int id);
}

public class CustomerExtService(AppDbContext db) : ICustomerExtService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstCustomerDefaultTiket>> ListDefaultTiketsAsync(string? srcOrgId = null)
    {
        var q = db.MstCustomerDefaultTikets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        return await q.OrderBy(x => x.SrcOrgID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerDefaultTiket? Data)> UpsertDefaultTiketAsync(MstCustomerDefaultTiket model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID) || string.IsNullOrWhiteSpace(model.CustomerCodeSys))
            return (false, 400, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, "SrcOrgID và CustomerCodeSys bắt buộc.", null);
        var orgId = model.SrcOrgID.Trim();
        var item = await db.MstCustomerDefaultTikets.FirstOrDefaultAsync(x => x.SrcOrgID == orgId);
        if (item == null)
        {
            item = new MstCustomerDefaultTiket { SrcOrgID = orgId, CustomerCodeSys = model.CustomerCodeSys.Trim(), Remark = model.Remark?.Trim(), CustomerName = model.CustomerName?.Trim(), DefaultTicketType = model.DefaultTicketType?.Trim(), DefaultPriority = model.DefaultPriority?.Trim(), DepartmentCode = model.DepartmentCode?.Trim(), AgentCode = model.AgentCode?.Trim(), ChannelCode = model.ChannelCode?.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = model.LogLUDTimeUTC?.Trim() };
            db.MstCustomerDefaultTikets.Add(item);
        }
        else
        {
            item.CustomerCodeSys = model.CustomerCodeSys.Trim();
            if (model.Remark != null) item.Remark = model.Remark.Trim();
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cấu hình KH mặc định '{orgId}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerDefaultTiket? Data)> UpdateDefaultTiketAsync(string srcOrgId, MstCustomerDefaultTiketUpdateReq req)
    {
        if (string.IsNullOrWhiteSpace(srcOrgId))
            return (false, 400, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, "Thiếu SrcOrgID.", null);
        var orgId = srcOrgId.Trim();
        var item = await db.MstCustomerDefaultTikets.FirstOrDefaultAsync(x => x.SrcOrgID == orgId);
        if (item == null)
            return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_CheckDB_OrgIDNotFound, $"Không tìm thấy cấu hình mặc định '{orgId}'.", null);

        if (req.CustomerCodeSys != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerCodeSys))
                return (false, 400, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, "CustomerCodeSys không được rỗng.", null);
            item.CustomerCodeSys = req.CustomerCodeSys.Trim();
        }
        if (req.Remark != null) item.Remark = req.Remark.Trim();
                if (req.CustomerName != null) item.CustomerName = req.CustomerName.Trim();
        if (req.DefaultTicketType != null) item.DefaultTicketType = req.DefaultTicketType.Trim();
        if (req.DefaultPriority != null) item.DefaultPriority = req.DefaultPriority.Trim();
        if (req.DepartmentCode != null) item.DepartmentCode = req.DepartmentCode.Trim();
        if (req.AgentCode != null) item.AgentCode = req.AgentCode.Trim();
        if (req.ChannelCode != null) item.ChannelCode = req.ChannelCode.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim();
        if (req.LogLUDTimeUTC != null) item.LogLUDTimeUTC = req.LogLUDTimeUTC.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật KH mặc định '{orgId}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDefaultTiketAsync(string srcOrgId)
    {
        if (string.IsNullOrWhiteSpace(srcOrgId))
            return (false, 400, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, "Thiếu SrcOrgID.");
        var orgId = srcOrgId.Trim();
        var item = await db.MstCustomerDefaultTikets.FirstOrDefaultAsync(x => x.SrcOrgID == orgId);
        if (item == null)
            return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_CheckDB_OrgIDNotFound, $"Không tìm thấy cấu hình mặc định '{orgId}'.");
        db.MstCustomerDefaultTikets.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa KH mặc định '{orgId}'.");
    }

    public async Task<List<MstCustomerUserManager>> ListUserManagersAsync(string? customerCodeSys = null, string? userCodeMng = null)
    {
        var q = db.MstCustomerUserManagers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(userCodeMng)) { var u = userCodeMng.Trim(); q = q.Where(x => x.UserCodeMng == u); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerUserManager? Data)> AddUserManagerAsync(MstCustomerUserManager model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.UserCodeMng))
            return (false, 400, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerCodeSys và UserCodeMng bắt buộc.", null);
        var c = model.CustomerCodeSys.Trim();
        var u = model.UserCodeMng.Trim();
        if (await db.MstCustomerUserManagers.AnyAsync(x => x.CustomerCodeSys == c && x.UserCodeMng == u))
            return (false, 409, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, $"User '{u}' đã quản lý KH '{c}'.", null);

        var row = new MstCustomerUserManager
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = c,
            UserCodeMng = u,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            CustomerName = model.CustomerName?.Trim(),
            UserNameMng = model.UserNameMng?.Trim(),
            DepartmentCode = model.DepartmentCode?.Trim(),
            AssignmentRole = model.AssignmentRole?.Trim(),
            Remark = model.Remark?.Trim()
        };
        db.MstCustomerUserManagers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán '{u}' quản lý KH '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserManagerAsync(int id)
    {
        var item = await db.MstCustomerUserManagers.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy bản ghi #{id}.");
        db.MstCustomerUserManagers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa quản lý #{id}.");
    }

    public async Task<List<UserOwnerCustomer>> ListOwnersV10Async(string? customerCodeSys = null, string? userCode = null)
    {
        var q = db.UserOwnerCustomers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, UserOwnerCustomer? Data)> AddOwnerV10Async(UserOwnerCustomer model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserCode) || string.IsNullOrWhiteSpace(model.CustomerCodeSys))
            return (false, 400, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, "UserCode và CustomerCodeSys bắt buộc.", null);
        var u = model.UserCode.Trim();
        var c = model.CustomerCodeSys.Trim();
        if (await db.UserOwnerCustomers.AnyAsync(x => x.UserCode == u && x.CustomerCodeSys == c))
            return (false, 409, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, $"'{u}' đã sở hữu KH V10 '{c}'.", null);

        var row = new UserOwnerCustomer
        {
            UserCode = u,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = c,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            UserName = model.UserName?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            DepartmentCode = model.DepartmentCode?.Trim(),
            OwnerRole = model.OwnerRole?.Trim(),
            ShareScope = model.ShareScope?.Trim()
        };
        db.UserOwnerCustomers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán sở hữu V10 '{u}' → '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOwnerV10Async(int id)
    {
        var item = await db.UserOwnerCustomers.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy bản ghi #{id}.");
        db.UserOwnerCustomers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa sở hữu V10 #{id}.");
    }

    public async Task<List<UserOwnerCustomerV20>> ListOwnersV20Async(string? customerCodeSys = null, string? userCode = null)
    {
        var q = db.UserOwnerCustomerV20s.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, UserOwnerCustomerV20? Data)> AddOwnerV20Async(UserOwnerCustomerV20 model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserCode) || string.IsNullOrWhiteSpace(model.CustomerCodeSys))
            return (false, 400, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, "UserCode và CustomerCodeSys bắt buộc.", null);
        var u = model.UserCode.Trim();
        var c = model.CustomerCodeSys.Trim();
        if (await db.UserOwnerCustomerV20s.AnyAsync(x => x.UserCode == u && x.CustomerCodeSys == c))
            return (false, 409, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, $"'{u}' đã sở hữu KH V20 '{c}'.", null);

        var row = new UserOwnerCustomerV20
        {
            UserCode = u,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = c,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            UserName = model.UserName?.Trim(),
            CustomerName = model.CustomerName?.Trim(),
            DepartmentCode = model.DepartmentCode?.Trim(),
            OwnerRole = model.OwnerRole?.Trim(),
            EffectiveFromUTC = model.EffectiveFromUTC?.Trim()
        };
        db.UserOwnerCustomerV20s.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán sở hữu V20 '{u}' → '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOwnerV20Async(int id)
    {
        var item = await db.UserOwnerCustomerV20s.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy bản ghi #{id}.");
        db.UserOwnerCustomerV20s.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa sở hữu V20 #{id}.");
    }

    public async Task<List<MstCustomerZaloUserFollower>> ListZaloFollowersAsync(string? customerCodeSys = null, string? followerId = null)
    {
        var q = db.MstCustomerZaloUserFollowers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        if (!string.IsNullOrWhiteSpace(followerId)) { var f = followerId.Trim(); q = q.Where(x => x.ZaloUserFollowerId == f); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerZaloUserFollower? Data)> AddZaloFollowerAsync(MstCustomerZaloUserFollower model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.ZaloUserFollowerId))
            return (false, 400, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerCodeSys và ZaloUserFollowerId bắt buộc.", null);
        var c = model.CustomerCodeSys.Trim();
        var f = model.ZaloUserFollowerId.Trim();
        if (await db.MstCustomerZaloUserFollowers.AnyAsync(x => x.CustomerCodeSys == c && x.ZaloUserFollowerId == f))
            return (false, 409, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, $"Zalo Follower '{f}' đã liên kết KH '{c}'.", null);

        var row = new MstCustomerZaloUserFollower
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = c,
            ZaloUserFollowerId = f,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            SolutionCode = model.SolutionCode?.Trim() ?? "SKYCS",
            FlagDefault = model.FlagDefault == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            Avatar = model.Avatar?.Trim(),
            Display_Name = model.Display_Name?.Trim(),
            Birth_Date = model.Birth_Date?.Trim(),
            User_Id_by_App = model.User_Id_by_App?.Trim(),
            User_Gender = model.User_Gender?.Trim(),
            FlagIsFollow = string.IsNullOrWhiteSpace(model.FlagIsFollow) ? "1" : model.FlagIsFollow.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerZaloUserFollowers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã liên kết Zalo Follower '{f}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteZaloFollowerAsync(int id)
    {
        var item = await db.MstCustomerZaloUserFollowers.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy bản ghi #{id}.");
        db.MstCustomerZaloUserFollowers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa liên kết Zalo #{id}.");
    }

    public async Task<List<MstCustomerSourceImage>> ListSourceImagesAsync(string? customerSourceCode = null)
    {
        var q = db.MstCustomerSourceImages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerSourceCode)) { var s = customerSourceCode.Trim(); q = q.Where(x => x.CustomerSourceCode == s); }
        return await q.OrderBy(x => x.Idx).ThenByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerSourceImage? Data)> AddSourceImageAsync(MstCustomerSourceImage model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerSourceCode))
            return (false, 400, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerSourceCode bắt buộc.", null);
        var row = new MstCustomerSourceImage
        {
            AutoID = model.AutoID > 0 ? model.AutoID : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Idx = model.Idx,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerSourceCode = model.CustomerSourceCode.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ImagePath = model.ImagePath?.Trim(),
            ImageName = model.ImageName?.Trim(),
            ImageDesc = model.ImageDesc?.Trim(),
            FlagPrimaryImage = model.FlagPrimaryImage == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            ImageSpec = model.ImageSpec?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerSourceImages.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm ảnh nguồn KH '{row.CustomerSourceCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSourceImageAsync(int id)
    {
        var item = await db.MstCustomerSourceImages.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy ảnh nguồn #{id}.");
        db.MstCustomerSourceImages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ảnh nguồn #{id}.");
    }

    public async Task<List<MstCustomerTypeImage>> ListTypeImagesAsync(string? customerType = null)
    {
        var q = db.MstCustomerTypeImages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerType)) { var t = customerType.Trim(); q = q.Where(x => x.CustomerType == t); }
        return await q.OrderBy(x => x.Idx).ThenByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerTypeImage? Data)> AddTypeImageAsync(MstCustomerTypeImage model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerType))
            return (false, 400, CustomerExtErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerType bắt buộc.", null);
        var row = new MstCustomerTypeImage
        {
            AutoID = model.AutoID > 0 ? model.AutoID : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Idx = model.Idx,
            CustomerType = model.CustomerType.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ImageSpec = model.ImageSpec?.Trim(),
            ImagePath = model.ImagePath?.Trim(),
            ImageName = model.ImageName?.Trim(),
            ImageDesc = model.ImageDesc?.Trim(),
            FlagPrimaryImage = model.FlagPrimaryImage == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerTypeImages.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm ảnh loại KH '{row.CustomerType}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTypeImageAsync(int id)
    {
        var item = await db.MstCustomerTypeImages.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerExtErr.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy ảnh loại #{id}.");
        db.MstCustomerTypeImages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ảnh loại #{id}.");
    }
}
