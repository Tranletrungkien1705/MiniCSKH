using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSvInosUserUpdateReq(
    string? MST = null,
    string? Name = null,
    string? Language = null,
    int? TimeZone = null,
    string? UUID = null,
    string? InosUserId = null,
    string? FlagEmailActivate = null,
    string? FlagAdmin = null,
    string? FlagEmailSend = null,
    string? FlagActive = null);

public record MstSvMstNetworkUpdateReq(
    string? NetworkName = null,
    string? GroupNetworkID = null,
    string? CoreAddr = null,
    string? PingAddr = null,
    string? XSysAddr = null,
    string? WSUrlAddr = null,
    string? DBUrlAddr = null,
    string? MST = null,
    string? OrgIDSln = null,
    string? FlagActive = null);

public record MstSvInosOrgUserUpdateReq(
    string? SrcOrgID = null,
    string? Name = null,
    string? Email = null,
    string? Status = null,
    string? Role = null,
    string? FlagActive = null);

public interface IInosMasterService
{
    Task<List<MstSvInosOrgInvite>> ListInvitesAsync(string? mst = null, string? email = null, bool? active = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgInvite? Data)> CreateInviteAsync(MstSvInosOrgInvite model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgInvite? Data)> ToggleInviteAsync(int id, bool active, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInviteAsync(int id);

    Task<List<MstSvInosOrgUser>> ListOrgUsersAsync(string? mst = null, string? userId = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgUser? Data)> CreateOrgUserAsync(MstSvInosOrgUser model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgUser? Data)> UpdateOrgUserAsync(int id, MstSvInosOrgUserUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgUserAsync(int id);

    Task<List<MstSvInosPackage>> ListPackagesAsync(string? mst = null, string? packageId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosPackage? Data)> CreatePackageAsync(MstSvInosPackage model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePackageAsync(int id);

    Task<List<MstSvInosUser>> ListUsersAsync(string? mst = null, string? email = null, string? flagActive = null);
    Task<MstSvInosUser?> GetUserByEmailAsync(string email);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosUser? Data)> CreateUserAsync(MstSvInosUser model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosUser? Data)> UpdateUserAsync(string email, MstSvInosUserUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserAsync(string email);

    Task<List<MstSvMstNetwork>> ListNetworksAsync(string? networkId = null, string? mst = null, string? flagActive = null);
    Task<MstSvMstNetwork?> GetNetworkAsync(string networkId);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstNetwork? Data)> CreateNetworkAsync(MstSvMstNetwork model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstNetwork? Data)> UpdateNetworkAsync(string networkId, MstSvMstNetworkUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteNetworkAsync(string networkId);
}

public class InosMasterService(AppDbContext db) : IInosMasterService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstSvInosOrgInvite>> ListInvitesAsync(string? mst = null, string? email = null, bool? active = null)
    {
        var q = db.MstSvInosOrgInvites.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        if (!string.IsNullOrWhiteSpace(email)) { var pat = MauLike(email); q = q.Where(x => EF.Functions.Like(x.Email, pat)); }
        if (active.HasValue) q = q.Where(x => x.Active == active.Value);
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgInvite? Data)> CreateInviteAsync(MstSvInosOrgInvite model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.MST) || string.IsNullOrWhiteSpace(model.Email))
            return (false, 400, InosMasterErr.MstSv_Inos_Org_Add_Input_MstSv_Inos_OrgInviteTblNotFound, "MST và Email mời không được trống.", null);
        var row = new MstSvInosOrgInvite
        {
            AutoId = model.AutoId > 0 ? model.AutoId : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            MST = model.MST.Trim(),
            UUID = string.IsNullOrWhiteSpace(model.UUID) ? Guid.NewGuid().ToString("N") : model.UUID.Trim(),
            UserId = model.UserId?.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            Email = model.Email.Trim(),
            OrgAdmin = model.OrgAdmin,
            Active = model.Active,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSvInosOrgInvites.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo lời mời '{row.Email}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgInvite? Data)> ToggleInviteAsync(int id, bool active, string user)
    {
        var item = await db.MstSvInosOrgInvites.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Inos_Org_CheckDB_OrgNotFound, $"Không tìm thấy lời mời #{id}.", null);
        item.Active = active;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật lời mời #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInviteAsync(int id)
    {
        var item = await db.MstSvInosOrgInvites.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Inos_Org_CheckDB_OrgNotFound, $"Không tìm thấy lời mời #{id}.");
        db.MstSvInosOrgInvites.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa lời mời #{id}.");
    }

    public async Task<List<MstSvInosOrgUser>> ListOrgUsersAsync(string? mst = null, string? userId = null, string? flagActive = null)
    {
        var q = db.MstSvInosOrgUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        if (!string.IsNullOrWhiteSpace(userId)) { var u = userId.Trim(); q = q.Where(x => x.UserId == u); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgUser? Data)> CreateOrgUserAsync(MstSvInosOrgUser model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.MST) || string.IsNullOrWhiteSpace(model.UserId) || string.IsNullOrWhiteSpace(model.Email))
            return (false, 400, InosMasterErr.MstSv_Inos_Org_Add_Input_MstSv_Inos_OrgUserTblNotFound, "MST, UserId và Email không được trống.", null);
        var m = model.MST.Trim();
        var uid = model.UserId.Trim();
        if (await db.MstSvInosOrgUsers.AnyAsync(x => x.MST == m && x.UserId == uid))
            return (false, 409, InosMasterErr.MstSv_Inos_Org_CheckDB_OrgExist, $"OrgUser '{uid}' đã thuộc MST '{m}'.", null);
        var row = new MstSvInosOrgUser
        {
            MST = m,
            UserId = uid,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            Name = model.Name?.Trim(),
            Email = model.Email.Trim(),
            Status = string.IsNullOrWhiteSpace(model.Status) ? "ACTIVE" : model.Status.Trim(),
            Role = string.IsNullOrWhiteSpace(model.Role) ? "MEMBER" : model.Role.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSvInosOrgUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm OrgUser '{uid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosOrgUser? Data)> UpdateOrgUserAsync(int id, MstSvInosOrgUserUpdateReq req, string user)
    {
        var item = await db.MstSvInosOrgUsers.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Inos_Org_CheckDB_OrgNotFound, $"Không tìm thấy OrgUser #{id}.", null);
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.Name != null) item.Name = req.Name.Trim();
        if (req.Email != null && !string.IsNullOrWhiteSpace(req.Email)) item.Email = req.Email.Trim();
        if (req.Status != null) item.Status = req.Status.Trim();
        if (req.Role != null) item.Role = req.Role.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật OrgUser #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgUserAsync(int id)
    {
        var item = await db.MstSvInosOrgUsers.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Inos_Org_CheckDB_OrgNotFound, $"Không tìm thấy OrgUser #{id}.");
        db.MstSvInosOrgUsers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OrgUser #{id}.");
    }

    public async Task<List<MstSvInosPackage>> ListPackagesAsync(string? mst = null, string? packageId = null)
    {
        var q = db.MstSvInosPackages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        if (!string.IsNullOrWhiteSpace(packageId)) { var p = packageId.Trim(); q = q.Where(x => x.PackageId == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosPackage? Data)> CreatePackageAsync(MstSvInosPackage model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.MST) || string.IsNullOrWhiteSpace(model.PackageId))
            return (false, 400, InosMasterErr.MstSv_Inos_User_Add_Input_MstSv_Inos_PackageTblNotFound, "MST và PackageId không được trống.", null);
        var m = model.MST.Trim();
        var pid = model.PackageId.Trim();
        if (await db.MstSvInosPackages.AnyAsync(x => x.MST == m && x.PackageId == pid))
            return (false, 409, InosMasterErr.OS_Inos_Package_Get, $"Gói '{pid}' đã gán cho MST '{m}'.", null);
        var row = new MstSvInosPackage
        {
            MST = m,
            PackageId = pid,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            PackageName = model.PackageName?.Trim(),
            MaxAgents = model.MaxAgents,
            MonthlyFeeVnd = model.MonthlyFeeVnd,
            EffectiveDate = model.EffectiveDate?.Trim(),
            ExpiredDate = model.ExpiredDate?.Trim()
        };
        db.MstSvInosPackages.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán gói '{pid}' cho MST '{m}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePackageAsync(int id)
    {
        var item = await db.MstSvInosPackages.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InosMasterErr.OS_Inos_Package_Get, $"Không tìm thấy gói #{id}.");
        db.MstSvInosPackages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa gói #{id}.");
    }

    public async Task<List<MstSvInosUser>> ListUsersAsync(string? mst = null, string? email = null, string? flagActive = null)
    {
        var q = db.MstSvInosUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        if (!string.IsNullOrWhiteSpace(email)) { var e = email.Trim(); q = q.Where(x => x.Email == e); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public Task<MstSvInosUser?> GetUserByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return Task.FromResult<MstSvInosUser?>(null);
        var e = email.Trim();
        return db.MstSvInosUsers.FirstOrDefaultAsync(x => x.Email == e);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosUser? Data)> CreateUserAsync(MstSvInosUser model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Name))
            return (false, 400, InosMasterErr.MstSv_Inos_User_Create, "Email và Name không được trống.", null);
        var email = model.Email.Trim();
        if (await db.MstSvInosUsers.AnyAsync(x => x.Email == email))
            return (false, 409, InosMasterErr.MstSv_Inos_User_CheckDB_UserExist, $"Tài khoản Inos '{email}' đã tồn tại.", null);
        var row = new MstSvInosUser
        {
            MST = model.MST?.Trim(),
            Email = email,
            Name = model.Name.Trim(),
            Password = model.Password,
            Language = string.IsNullOrWhiteSpace(model.Language) ? "vi" : model.Language.Trim(),
            TimeZone = model.TimeZone == 0 ? 7 : model.TimeZone,
            UUID = string.IsNullOrWhiteSpace(model.UUID) ? Guid.NewGuid().ToString("N") : model.UUID.Trim(),
            InosUserId = string.IsNullOrWhiteSpace(model.InosUserId) ? $"INOS_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}" : model.InosUserId.Trim(),
            FlagEmailActivate = string.IsNullOrWhiteSpace(model.FlagEmailActivate) ? "1" : model.FlagEmailActivate.Trim(),
            FlagAdmin = string.IsNullOrWhiteSpace(model.FlagAdmin) ? "0" : model.FlagAdmin.Trim(),
            FlagEmailSend = string.IsNullOrWhiteSpace(model.FlagEmailSend) ? "0" : model.FlagEmailSend.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSvInosUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo tài khoản Inos '{email}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvInosUser? Data)> UpdateUserAsync(string email, MstSvInosUserUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, 400, InosMasterErr.MstSv_Inos_User_Update, "Thiếu Email.", null);
        var e = email.Trim();
        var item = await db.MstSvInosUsers.FirstOrDefaultAsync(x => x.Email == e);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Inos_User_CheckDB_UserNotFound, $"Không tìm thấy tài khoản Inos '{e}'.", null);
        if (req.Name != null)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                return (false, 400, InosMasterErr.MstSv_Inos_User_Update, "Name không được rỗng.", null);
            item.Name = req.Name.Trim();
        }
        if (req.MST != null) item.MST = req.MST.Trim();
        if (req.Language != null) item.Language = req.Language.Trim();
        if (req.TimeZone.HasValue) item.TimeZone = req.TimeZone.Value;
        if (req.UUID != null) item.UUID = req.UUID.Trim();
        if (req.InosUserId != null) item.InosUserId = req.InosUserId.Trim();
        if (req.FlagEmailActivate != null) item.FlagEmailActivate = req.FlagEmailActivate.Trim();
        if (req.FlagAdmin != null) item.FlagAdmin = req.FlagAdmin.Trim();
        if (req.FlagEmailSend != null) item.FlagEmailSend = req.FlagEmailSend.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật tài khoản Inos '{e}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteUserAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, 400, InosMasterErr.MstSv_Inos_User_Delete, "Thiếu Email.");
        var e = email.Trim();
        var item = await db.MstSvInosUsers.FirstOrDefaultAsync(x => x.Email == e);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Inos_User_CheckDB_UserNotFound, $"Không tìm thấy tài khoản Inos '{e}'.");
        db.MstSvInosUsers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa tài khoản Inos '{e}'.");
    }

    public async Task<List<MstSvMstNetwork>> ListNetworksAsync(string? networkId = null, string? mst = null, string? flagActive = null)
    {
        var q = db.MstSvMstNetworks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(networkId)) { var nid = networkId.Trim(); q = q.Where(x => x.NetworkID == nid); }
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public Task<MstSvMstNetwork?> GetNetworkAsync(string networkId)
    {
        if (string.IsNullOrWhiteSpace(networkId)) return Task.FromResult<MstSvMstNetwork?>(null);
        var nid = networkId.Trim();
        return db.MstSvMstNetworks.FirstOrDefaultAsync(x => x.NetworkID == nid);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstNetwork? Data)> CreateNetworkAsync(MstSvMstNetwork model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NetworkID))
            return (false, 400, InosMasterErr.MstSv_Mst_Network_Create_InvalidNetworkID, "NetworkID không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.NetworkName))
            return (false, 400, InosMasterErr.MstSv_Mst_Network_Create_InvalidNetworkName, "NetworkName không được trống.", null);
        var nid = model.NetworkID.Trim();
        if (await db.MstSvMstNetworks.AnyAsync(x => x.NetworkID == nid))
            return (false, 409, InosMasterErr.MstSv_Mst_Network_CheckDB_NetworkExist, $"Network '{nid}' đã tồn tại.", null);

        var row = new MstSvMstNetwork
        {
            NetworkID = nid,
            NetworkName = model.NetworkName.Trim(),
            GroupNetworkID = model.GroupNetworkID?.Trim(),
            CoreAddr = model.CoreAddr?.Trim(),
            PingAddr = model.PingAddr?.Trim(),
            XSysAddr = model.XSysAddr?.Trim(),
            WSUrlAddr = model.WSUrlAddr?.Trim(),
            DBUrlAddr = model.DBUrlAddr?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            MST = model.MST?.Trim(),
            OrgIDSln = model.OrgIDSln?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSvMstNetworks.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Network '{nid}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvMstNetwork? Data)> UpdateNetworkAsync(string networkId, MstSvMstNetworkUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(networkId))
            return (false, 400, InosMasterErr.MstSv_Mst_Network_Create_InvalidNetworkID, "Thiếu NetworkID.", null);
        var nid = networkId.Trim();
        var item = await db.MstSvMstNetworks.FirstOrDefaultAsync(x => x.NetworkID == nid);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Mst_Network_CheckDB_NetworkNotFound, $"Không tìm thấy Network '{nid}'.", null);

        if (req.NetworkName != null)
        {
            if (string.IsNullOrWhiteSpace(req.NetworkName))
                return (false, 400, InosMasterErr.MstSv_Mst_Network_Update_InvalidNetworkName, "NetworkName không được rỗng.", null);
            item.NetworkName = req.NetworkName.Trim();
        }
        if (req.GroupNetworkID != null) item.GroupNetworkID = req.GroupNetworkID.Trim();
        if (req.CoreAddr != null) item.CoreAddr = req.CoreAddr.Trim();
        if (req.PingAddr != null) item.PingAddr = req.PingAddr.Trim();
        if (req.XSysAddr != null) item.XSysAddr = req.XSysAddr.Trim();
        if (req.WSUrlAddr != null) item.WSUrlAddr = req.WSUrlAddr.Trim();
        if (req.DBUrlAddr != null) item.DBUrlAddr = req.DBUrlAddr.Trim();
        if (req.MST != null) item.MST = req.MST.Trim();
        if (req.OrgIDSln != null) item.OrgIDSln = req.OrgIDSln.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Network '{nid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteNetworkAsync(string networkId)
    {
        if (string.IsNullOrWhiteSpace(networkId))
            return (false, 400, InosMasterErr.MstSv_Mst_Network_Create_InvalidNetworkID, "Thiếu NetworkID.");
        var nid = networkId.Trim();
        var item = await db.MstSvMstNetworks.FirstOrDefaultAsync(x => x.NetworkID == nid);
        if (item == null) return (false, 404, InosMasterErr.MstSv_Mst_Network_CheckDB_NetworkNotFound, $"Không tìm thấy Network '{nid}'.");
        db.MstSvMstNetworks.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Network '{nid}'.");
    }
}
