using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MapUserNotifyBatchReq(
    string? UserCode = null,
    List<string>? SelectedNotifyTypes = null,
    List<string>? VisibleNotifyTypes = null,
    List<MapUserInNotifyType>? Lst_Map_UserInNotifyType = null);

public record MapBizColUpdateReq(
    string? ColCodeSys = null,
    string? mbt_BizTypeName = null,
    string? mbc_BizColName = null,
    string? mdmc_ColCaption = null,
    string? FlagActive = null);

public interface INotifyIntegrationMapService
{
    Task<List<MapUserInNotifyType>> ListUserNotifiesAsync(string? userCode = null, string? notifyType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MapUserInNotifyType> Items)> SaveUserNotifyBatchAsync(
        string userCode, IEnumerable<string>? selectedNotifyTypes, IEnumerable<string>? visibleNotifyTypes, string currentUser, bool scoped = false);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MapUserInNotifyType> Items)> UpdateUserNotifyPartialAsync(
        string userCode, MapUserNotifyBatchReq req, string currentUser);

    Task<List<MapBizColCustomerCol>> ListBizColMapsAsync(string? bizType = null, string? bizCol = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapBizColCustomerCol? Data)> CreateBizColMapAsync(MapBizColCustomerCol model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapBizColCustomerCol? Data)> UpdateBizColMapAsync(string bizType, string bizCol, MapBizColUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizColMapAsync(string bizType, string bizCol);

    Task<List<MapNetworkSysOutSide>> ListNetworkSysOutSidesAsync(string? networkId = null, string? sysOsCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapNetworkSysOutSide? Data)> CreateNetworkSysOutSideAsync(MapNetworkSysOutSide model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteNetworkSysOutSideAsync(int id);
}

public class NotifyIntegrationMapService(AppDbContext db) : INotifyIntegrationMapService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MapUserInNotifyType>> ListUserNotifiesAsync(string? userCode = null, string? notifyType = null)
    {
        var q = db.MapUserInNotifyTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        if (!string.IsNullOrWhiteSpace(notifyType)) { var n = notifyType.Trim(); q = q.Where(x => x.NotifyType == n); }
        return await q.OrderBy(x => x.UserCode).ThenBy(x => x.NotifyType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MapUserInNotifyType> Items)> SaveUserNotifyBatchAsync(
        string userCode, IEnumerable<string>? selectedNotifyTypes, IEnumerable<string>? visibleNotifyTypes, string currentUser, bool scoped = false)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return (false, 400, NotifyIntegrationMapErr.Sys_User_Create_InvalidInput, "UserCode không được trống.", []);

        var uc = userCode.Trim();
        var cleanSelected = (selectedNotifyTypes ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct()
            .ToHashSet();

        var scopeSet = visibleNotifyTypes?
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .ToHashSet();

        if (scoped && (scopeSet == null || scopeSet.Count == 0))
            return (false, 400, NotifyIntegrationMapErr.Sys_User_Update_InvalidInput, "Không có loại thông báo hiển thị trong phạm vi lọc — từ chối lưu để tránh xóa nhầm cấu hình.", []);

        var now = NowStr();
        if (scopeSet != null && scopeSet.Count > 0)
        {
            // Anti-wipe & uncheck-all theo phạm vi hiển thị: chỉ xóa/cập nhật các NotifyType đang hiển thị
            var existingInScope = await db.MapUserInNotifyTypes
                .Where(x => x.UserCode == uc && scopeSet.Contains(x.NotifyType))
                .ToListAsync();
            if (existingInScope.Count > 0) db.MapUserInNotifyTypes.RemoveRange(existingInScope);

            foreach (var nt in scopeSet)
            {
                var enabled = cleanSelected.Contains(nt);
                if (enabled)
                {
                    db.MapUserInNotifyTypes.Add(new MapUserInNotifyType
                    {
                        UserCode = uc,
                        NotifyType = nt,
                        FlagNotify = true,
                        LogLUDTimeUTC = now,
                        LogLUBy = currentUser
                    });
                }
            }
        }
        else
        {
            // Không có visible scope: chỉ cập nhật khi danh sách selected != null
            if (selectedNotifyTypes != null)
            {
                var existingAll = await db.MapUserInNotifyTypes.Where(x => x.UserCode == uc).ToListAsync();
                if (existingAll.Count > 0) db.MapUserInNotifyTypes.RemoveRange(existingAll);
                foreach (var nt in cleanSelected)
                {
                    db.MapUserInNotifyTypes.Add(new MapUserInNotifyType
                    {
                        UserCode = uc,
                        NotifyType = nt,
                        FlagNotify = true,
                        LogLUDTimeUTC = now,
                        LogLUBy = currentUser
                    });
                }
            }
        }

        await db.SaveChangesAsync();
        var total = await db.MapUserInNotifyTypes.Where(x => x.UserCode == uc).OrderBy(x => x.NotifyType).AsNoTracking().ToListAsync();
        return (true, 200, null, $"Đã cập nhật cấu hình thông báo cho '{uc}' (tổng {total.Count} mục bật).", total);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MapUserInNotifyType> Items)> UpdateUserNotifyPartialAsync(
        string userCode, MapUserNotifyBatchReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return (false, 400, NotifyIntegrationMapErr.Sys_User_Update_InvalidInput, "UserCode không được trống.", []);

        var uc = userCode.Trim();
        // Anti-wipe: nếu dùng partial payload Lst_Map_UserInNotifyType == null và SelectedNotifyTypes == null -> giữ nguyên
        if (req.Lst_Map_UserInNotifyType != null)
        {
            var now = NowStr();
            var scope = req.VisibleNotifyTypes?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToHashSet();
            if (scope != null && scope.Count > 0)
            {
                var old = await db.MapUserInNotifyTypes.Where(x => x.UserCode == uc && scope.Contains(x.NotifyType)).ToListAsync();
                if (old.Count > 0) db.MapUserInNotifyTypes.RemoveRange(old);
                foreach (var row in req.Lst_Map_UserInNotifyType.Where(x => !string.IsNullOrWhiteSpace(x.NotifyType) && scope.Contains(x.NotifyType.Trim()) && x.FlagNotify))
                {
                    db.MapUserInNotifyTypes.Add(new MapUserInNotifyType
                    {
                        UserCode = uc,
                        NotifyType = row.NotifyType.Trim(),
                        FlagNotify = true,
                        LogLUDTimeUTC = now,
                        LogLUBy = currentUser
                    });
                }
            }
            else
            {
                var old = await db.MapUserInNotifyTypes.Where(x => x.UserCode == uc).ToListAsync();
                if (old.Count > 0) db.MapUserInNotifyTypes.RemoveRange(old);
                foreach (var row in req.Lst_Map_UserInNotifyType.Where(x => !string.IsNullOrWhiteSpace(x.NotifyType) && x.FlagNotify))
                {
                    db.MapUserInNotifyTypes.Add(new MapUserInNotifyType
                    {
                        UserCode = uc,
                        NotifyType = row.NotifyType.Trim(),
                        FlagNotify = true,
                        LogLUDTimeUTC = now,
                        LogLUBy = currentUser
                    });
                }
            }
            await db.SaveChangesAsync();
            var list = await db.MapUserInNotifyTypes.AsNoTracking().Where(x => x.UserCode == uc).ToListAsync();
            return (true, 200, null, $"Đã cập nhật phân quyền thông báo cho '{uc}'.", list);
        }

        return await SaveUserNotifyBatchAsync(uc, req.SelectedNotifyTypes, req.VisibleNotifyTypes, currentUser);
    }

    public async Task<List<MapBizColCustomerCol>> ListBizColMapsAsync(string? bizType = null, string? bizCol = null, string? flagActive = null)
    {
        var q = db.MapBizColCustomerCols.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(bizType)) { var bt = bizType.Trim(); q = q.Where(x => x.BizType == bt); }
        if (!string.IsNullOrWhiteSpace(bizCol)) { var bc = bizCol.Trim(); q = q.Where(x => x.BizCol == bc); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.BizType).ThenBy(x => x.BizCol).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapBizColCustomerCol? Data)> CreateBizColMapAsync(MapBizColCustomerCol model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BizType) || string.IsNullOrWhiteSpace(model.BizCol) || string.IsNullOrWhiteSpace(model.ColCodeSys))
            return (false, 400, NotifyIntegrationMapErr.Map_BizCol_CustomerCol_Create_InvalidInput, "BizType, BizCol và ColCodeSys là bắt buộc.", null);
        var bt = model.BizType.Trim();
        var bc = model.BizCol.Trim();
        if (await db.MapBizColCustomerCols.AnyAsync(x => x.BizType == bt && x.BizCol == bc))
            return (false, 409, NotifyIntegrationMapErr.Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColExist, $"Ánh xạ '{bt}.{bc}' đã tồn tại.", null);

        var row = new MapBizColCustomerCol
        {
            BizType = bt,
            BizCol = bc,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ColCodeSys = model.ColCodeSys.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            mbt_BizType = model.mbt_BizType?.Trim() ?? bt,
            mbt_BizTypeName = model.mbt_BizTypeName?.Trim(),
            mbc_BizType = model.mbc_BizType?.Trim() ?? bt,
            mbc_BizCol = model.mbc_BizCol?.Trim() ?? bc,
            mbc_BizColType = model.mbc_BizColType?.Trim() ?? "TEXT",
            mbc_BizColName = model.mbc_BizColName?.Trim(),
            mdmc_OrgID = model.mdmc_OrgID?.Trim() ?? "ORG_DEFAULT",
            mdmc_ColCodeSys = model.mdmc_ColCodeSys?.Trim() ?? model.ColCodeSys.Trim(),
            mdmc_ColCaption = model.mdmc_ColCaption?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MapBizColCustomerCols.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ánh xạ '{bt}.{bc}' -> '{row.ColCodeSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapBizColCustomerCol? Data)> UpdateBizColMapAsync(string bizType, string bizCol, MapBizColUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(bizType) || string.IsNullOrWhiteSpace(bizCol))
            return (false, 400, NotifyIntegrationMapErr.Map_BizCol_CustomerCol_Update_InvalidInput, "Thiếu BizType hoặc BizCol.", null);
        var bt = bizType.Trim();
        var bc = bizCol.Trim();
        var item = await db.MapBizColCustomerCols.FirstOrDefaultAsync(x => x.BizType == bt && x.BizCol == bc);
        if (item == null)
            return (false, 404, NotifyIntegrationMapErr.Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColNotFound, $"Không tìm thấy '{bt}.{bc}'.", null);

        if (req.ColCodeSys != null && !string.IsNullOrWhiteSpace(req.ColCodeSys))
        {
            item.ColCodeSys = req.ColCodeSys.Trim();
            item.mdmc_ColCodeSys = item.ColCodeSys;
        }
        if (req.mbt_BizTypeName != null) item.mbt_BizTypeName = string.IsNullOrWhiteSpace(req.mbt_BizTypeName) ? null : req.mbt_BizTypeName.Trim();
        if (req.mbc_BizColName != null) item.mbc_BizColName = string.IsNullOrWhiteSpace(req.mbc_BizColName) ? null : req.mbc_BizColName.Trim();
        if (req.mdmc_ColCaption != null) item.mdmc_ColCaption = string.IsNullOrWhiteSpace(req.mdmc_ColCaption) ? null : req.mdmc_ColCaption.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ánh xạ '{bt}.{bc}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizColMapAsync(string bizType, string bizCol)
    {
        var bt = bizType?.Trim() ?? "";
        var bc = bizCol?.Trim() ?? "";
        var item = await db.MapBizColCustomerCols.FirstOrDefaultAsync(x => x.BizType == bt && x.BizCol == bc);
        if (item == null)
            return (false, 404, NotifyIntegrationMapErr.Map_BizCol_CustomerCol_CheckDB_BizCol_CustomerColNotFound, $"Không tìm thấy '{bt}.{bc}'.");
        db.MapBizColCustomerCols.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ánh xạ '{bt}.{bc}'.");
    }

    public async Task<List<MapNetworkSysOutSide>> ListNetworkSysOutSidesAsync(string? networkId = null, string? sysOsCode = null)
    {
        var q = db.MapNetworkSysOutSides.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(networkId)) { var n = networkId.Trim(); q = q.Where(x => x.NetworkID == n); }
        if (!string.IsNullOrWhiteSpace(sysOsCode)) { var s = sysOsCode.Trim(); q = q.Where(x => x.SysOSCode == s); }
        return await q.OrderBy(x => x.NetworkID).ThenBy(x => x.SysOSCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapNetworkSysOutSide? Data)> CreateNetworkSysOutSideAsync(MapNetworkSysOutSide model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NetworkID) || string.IsNullOrWhiteSpace(model.SysOSCode))
            return (false, 400, NotifyIntegrationMapErr.Map_Network_SysOutSide_GetBySysOS, "NetworkID và SysOSCode là bắt buộc.", null);
        var nid = model.NetworkID.Trim();
        var sys = model.SysOSCode.Trim();
        if (await db.MapNetworkSysOutSides.AnyAsync(x => x.NetworkID == nid && x.SysOSCode == sys))
            return (false, 409, NotifyIntegrationMapErr.Map_Network_SysOutSide_CheckDB_NetworkSysOutSideExist, $"Liên kết '{nid} <-> {sys}' đã tồn tại.", null);

        var row = new MapNetworkSysOutSide { NetworkID = nid, SysOSCode = sys, LogLUDTimeUTC = NowStr(), LogLUBy = user, SysOSName = model.SysOSName?.Trim(), IntegrationType = model.IntegrationType?.Trim(), BaseEndpointUrl = model.BaseEndpointUrl?.Trim(), SyncDirection = model.SyncDirection?.Trim(), RetryMaxCount = model.RetryMaxCount, FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim() };
        db.MapNetworkSysOutSides.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã liên kết Network '{nid}' với hệ thống '{sys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteNetworkSysOutSideAsync(int id)
    {
        var row = await db.MapNetworkSysOutSides.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, NotifyIntegrationMapErr.Map_Network_SysOutSide_CheckDB_NetworkSysOutSideNotFound, $"Không tìm thấy liên kết #{id}.");
        db.MapNetworkSysOutSides.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa liên kết #{id}.");
    }
}
