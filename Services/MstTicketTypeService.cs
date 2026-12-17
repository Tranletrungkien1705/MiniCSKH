using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstTicketTypeResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketType? Data = null);
public record MstTicketTypePage(List<MstTicketType> Items, int Total, int Page, int PageSize);

public record MstTicketTypeUpdateReq(
    string? AgentTicketTypeName = null,
    string? CustomerTicketTypeName = null,
    string? FlagUseType = null,
    string? FlagActive = null,
    string? BusinessType = null,
    string? Remark = null);

public record MstTicketCustomTypeUpdateReq(
    string? AgentTicketCustomTypeName = null,
    string? CustomerTicketCustomTypeName = null,
    string? FlagUseType = null,
    string? FlagActive = null,
    string? Remark = null);

public interface IMstTicketTypeService
{
    Task<MstTicketTypePage> SearchTypesAsync(string? ticketType = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstTicketType?> GetTypeByCodeAsync(string ticketType);
    Task<MstTicketTypeResult> CreateTypeAsync(MstTicketType model, string currentUser);
    Task<MstTicketTypeResult> UpdateTypeAsync(string ticketType, MstTicketTypeUpdateReq req, string currentUser);
    Task<MstTicketTypeResult> DeleteTypeAsync(string ticketType);

    Task<List<MstTicketCustomType>> ListCustomTypesAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketCustomType? Data)> CreateCustomTypeAsync(MstTicketCustomType model, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketCustomType? Data)> UpdateCustomTypeAsync(string code, MstTicketCustomTypeUpdateReq req, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomTypeAsync(string code);

    Task<List<MstTicketTypeMapCustom>> ListMapCustomsAsync(string? ticketType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketTypeMapCustom? Data)> AddMapCustomAsync(string ticketType, string ticketCustomType);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveMapCustomAsync(int id);

    Task<List<MapTicketTypeDepartment>> ListMapDepartmentsAsync(string? ticketType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapTicketTypeDepartment? Data)> AddMapDepartmentAsync(string departmentCode, string ticketType, string? scrCreate, string? scrDetail, int idx, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveMapDepartmentAsync(int id);
}

/// <summary>Tầng nghiệp vụ Mst_TicketType / Mst_TicketCustomType / Map_TicketTypeDepartment.</summary>
public class MstTicketTypeService(AppDbContext db) : IMstTicketTypeService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<MstTicketTypePage> SearchTypesAsync(string? ticketType = null, string? name = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var q = db.MstTicketTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketType))
        {
            var code = ticketType.Trim();
            q = q.Where(x => x.TicketType == code);
        }
        if (!string.IsNullOrWhiteSpace(name))
        {
            var pat = MauLike(name);
            q = q.Where(x => EF.Functions.Like(x.AgentTicketTypeName, pat) || EF.Functions.Like(x.CustomerTicketTypeName, pat));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new MstTicketTypePage(items, total, page, pageSize);
    }

    public Task<MstTicketType?> GetTypeByCodeAsync(string ticketType)
    {
        if (string.IsNullOrWhiteSpace(ticketType)) return Task.FromResult<MstTicketType?>(null);
        var code = ticketType.Trim();
        return db.MstTicketTypes.FirstOrDefaultAsync(x => x.TicketType == code);
    }

    public async Task<MstTicketTypeResult> CreateTypeAsync(MstTicketType model, string currentUser)
    {
        if (model == null)
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Update_InvalidInput, "Dữ liệu loại ticket không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.TicketType))
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidTicketType, "Mã loại ticket (TicketType) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.AgentTicketTypeName))
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidAgentTicketSourceName, "Tên hiển thị Agent không được để trống.");
        if (string.IsNullOrWhiteSpace(model.CustomerTicketTypeName))
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidCustomerTicketSourceName, "Tên hiển thị Khách hàng không được để trống.");

        var useType = string.IsNullOrWhiteSpace(model.FlagUseType) ? MstTicketConst.USE_TYPE1 : model.FlagUseType.Trim();
        if (!MstTicketConst.ValidUseTypes.Contains(useType))
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidFlagUseType, "FlagUseType phải là TYPE1, TYPE2 hoặc TYPE3.");

        var code = model.TicketType.Trim();
        if (await db.MstTicketTypes.AnyAsync(x => x.TicketType == code))
            return new(false, 409, MstTicketTypeErr.Mst_TicketType_CheckDB_TicketTypeExist, $"Loại ticket '{code}' đã tồn tại.");

        var flagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0");
        var entity = new MstTicketType
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            TicketType = code,
            NetworkID = model.NetworkID?.Trim(),
            AgentTicketTypeName = model.AgentTicketTypeName.Trim(),
            CustomerTicketTypeName = model.CustomerTicketTypeName.Trim(),
            FlagUseType = useType,
            FlagActive = flagActive,
            BusinessType = model.BusinessType?.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };

        db.MstTicketTypes.Add(entity);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo loại ticket '{code}'.", entity);
    }

    public async Task<MstTicketTypeResult> UpdateTypeAsync(string ticketType, MstTicketTypeUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(ticketType))
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidTicketType, "Thiếu TicketType.");
        var code = ticketType.Trim();
        var item = await db.MstTicketTypes.FirstOrDefaultAsync(x => x.TicketType == code);
        if (item == null)
            return new(false, 404, MstTicketTypeErr.Mst_TicketType_CheckDB_TicketTypeNotFound, $"Không tìm thấy loại ticket '{code}'.");

        if (req.AgentTicketTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AgentTicketTypeName))
                return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidAgentTicketSourceName, "AgentTicketTypeName không được rỗng.");
            item.AgentTicketTypeName = req.AgentTicketTypeName.Trim();
        }
        if (req.CustomerTicketTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerTicketTypeName))
                return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidCustomerTicketSourceName, "CustomerTicketTypeName không được rỗng.");
            item.CustomerTicketTypeName = req.CustomerTicketTypeName.Trim();
        }
        if (req.FlagUseType != null)
        {
            var ut = req.FlagUseType.Trim();
            if (!MstTicketConst.ValidUseTypes.Contains(ut))
                return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.");
            item.FlagUseType = ut;
        }
        if (req.FlagActive != null)
            item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.BusinessType != null) item.BusinessType = string.IsNullOrWhiteSpace(req.BusinessType) ? null : req.BusinessType.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật loại ticket '{code}'.", item);
    }

    public async Task<MstTicketTypeResult> DeleteTypeAsync(string ticketType)
    {
        if (string.IsNullOrWhiteSpace(ticketType))
            return new(false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidTicketType, "Thiếu TicketType.");
        var code = ticketType.Trim();
        var item = await db.MstTicketTypes.FirstOrDefaultAsync(x => x.TicketType == code);
        if (item == null)
            return new(false, 404, MstTicketTypeErr.Mst_TicketType_CheckDB_TicketTypeNotFound, $"Không tìm thấy loại ticket '{code}'.");

        var maps = await db.MstTicketTypeMapCustoms.Where(x => x.TicketType == code).ToListAsync();
        var depts = await db.MapTicketTypeDepartments.Where(x => x.TicketType == code).ToListAsync();
        if (maps.Count > 0) db.MstTicketTypeMapCustoms.RemoveRange(maps);
        if (depts.Count > 0) db.MapTicketTypeDepartments.RemoveRange(depts);
        db.MstTicketTypes.Remove(item);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa loại ticket '{code}'.");
    }

    public Task<List<MstTicketCustomType>> ListCustomTypesAsync() =>
        db.MstTicketCustomTypes.OrderBy(x => x.TicketCustomType).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketCustomType? Data)> CreateCustomTypeAsync(MstTicketCustomType model, string currentUser)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketCustomType))
            return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidTicketCustomType, "Thiếu TicketCustomType.", null);
        if (string.IsNullOrWhiteSpace(model.AgentTicketCustomTypeName))
            return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidAgentTicketCustomTypeName, "Thiếu tên AgentTicketCustomTypeName.", null);
        if (string.IsNullOrWhiteSpace(model.CustomerTicketCustomTypeName))
            return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidCustomerTicketCustomTypeName, "Thiếu tên CustomerTicketCustomTypeName.", null);

        var code = model.TicketCustomType.Trim();
        if (await db.MstTicketCustomTypes.AnyAsync(x => x.TicketCustomType == code))
            return (false, 409, MstTicketTypeErr.Mst_TicketCustomType_CheckDB_TicketCustomTypeExist, $"Phân loại tùy biến '{code}' đã tồn tại.", null);

        var useType = string.IsNullOrWhiteSpace(model.FlagUseType) ? MstTicketConst.USE_TYPE1 : model.FlagUseType.Trim();
        if (!MstTicketConst.ValidUseTypes.Contains(useType))
            return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);

        var entity = new MstTicketCustomType
        {
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            TicketCustomType = code,
            NetworkID = model.NetworkID?.Trim(),
            AgentTicketCustomTypeName = model.AgentTicketCustomTypeName.Trim(),
            CustomerTicketCustomTypeName = model.CustomerTicketCustomTypeName.Trim(),
            FlagUseType = useType,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? MstTicketConst.FLAG_ACTIVE : (model.FlagActive == "1" ? "1" : "0"),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MstTicketCustomTypes.Add(entity);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo phân loại tùy biến '{code}'.", entity);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketCustomType? Data)> UpdateCustomTypeAsync(string code, MstTicketCustomTypeUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidTicketCustomType, "Thiếu TicketCustomType.", null);
        var c = code.Trim();
        var item = await db.MstTicketCustomTypes.FirstOrDefaultAsync(x => x.TicketCustomType == c);
        if (item == null)
            return (false, 404, MstTicketTypeErr.Mst_TicketCustomType_CheckDB_TicketCustomTypeNotFound, $"Không tìm thấy '{c}'.", null);

        if (req.AgentTicketCustomTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AgentTicketCustomTypeName))
                return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidAgentTicketCustomTypeName, "AgentTicketCustomTypeName không được rỗng.", null);
            item.AgentTicketCustomTypeName = req.AgentTicketCustomTypeName.Trim();
        }
        if (req.CustomerTicketCustomTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerTicketCustomTypeName))
                return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidCustomerTicketCustomTypeName, "CustomerTicketCustomTypeName không được rỗng.", null);
            item.CustomerTicketCustomTypeName = req.CustomerTicketCustomTypeName.Trim();
        }
        if (req.FlagUseType != null)
        {
            var ut = req.FlagUseType.Trim();
            if (!MstTicketConst.ValidUseTypes.Contains(ut))
                return (false, 400, MstTicketTypeErr.Mst_TicketCustomType_Save_InvalidFlagUseType, "FlagUseType không hợp lệ.", null);
            item.FlagUseType = ut;
        }
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomTypeAsync(string code)
    {
        var c = code.Trim();
        var item = await db.MstTicketCustomTypes.FirstOrDefaultAsync(x => x.TicketCustomType == c);
        if (item == null)
            return (false, 404, MstTicketTypeErr.Mst_TicketCustomType_CheckDB_TicketCustomTypeNotFound, $"Không tìm thấy '{c}'.");
        db.MstTicketCustomTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa phân loại tùy biến '{c}'.");
    }

    public async Task<List<MstTicketTypeMapCustom>> ListMapCustomsAsync(string? ticketType = null)
    {
        var q = db.MstTicketTypeMapCustoms.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketType))
        {
            var tt = ticketType.Trim();
            q = q.Where(x => x.TicketType == tt);
        }
        return await q.OrderBy(x => x.TicketType).ThenBy(x => x.TicketCustomType).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTicketTypeMapCustom? Data)> AddMapCustomAsync(string ticketType, string ticketCustomType)
    {
        if (string.IsNullOrWhiteSpace(ticketType))
            return (false, 400, MstTicketTypeErr.Mst_TicketType_Save_InvalidTicketType, "Thiếu TicketType.", null);
        if (string.IsNullOrWhiteSpace(ticketCustomType))
            return (false, 400, MstTicketTypeErr.Mst_TicketType_SaveMulti_TicketCustomTypeInvalid, "Thiếu TicketCustomType.", null);

        var tt = ticketType.Trim();
        var ct = ticketCustomType.Trim();
        if (!await db.MstTicketTypes.AnyAsync(x => x.TicketType == tt))
            return (false, 404, MstTicketTypeErr.Mst_TicketType_CheckDB_TicketTypeNotFound, $"Loại ticket '{tt}' không tồn tại.", null);
        var custom = await db.MstTicketCustomTypes.FirstOrDefaultAsync(x => x.TicketCustomType == ct);
        if (custom == null)
            return (false, 400, MstTicketTypeErr.Mst_TicketType_SaveMulti_TicketCustomTypeInvalid, $"Phân loại tùy biến '{ct}' không tồn tại.", null);

        var existing = await db.MstTicketTypeMapCustoms.FirstOrDefaultAsync(x => x.TicketType == tt && x.TicketCustomType == ct);
        if (existing != null)
            return (true, 200, null, $"Đã ánh xạ '{tt}' ↔ '{ct}'.", existing);

        var row = new MstTicketTypeMapCustom
        {
            OrgID = "ORG_DEFAULT",
            TicketType = tt,
            TicketCustomType = ct,
            AgentTicketCustomTypeName = custom.AgentTicketCustomTypeName,
            CustomerTicketCustomTypeName = custom.CustomerTicketCustomTypeName
        };
        db.MstTicketTypeMapCustoms.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ánh xạ '{tt}' ↔ '{ct}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveMapCustomAsync(int id)
    {
        var row = await db.MstTicketTypeMapCustoms.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return (false, 404, MstTicketTypeErr.Mst_TicketType_SaveMulti_TicketCustomTypeInvalid, $"Không tìm thấy ánh xạ #{id}.");
        db.MstTicketTypeMapCustoms.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã gỡ ánh xạ TicketType ↔ TicketCustomType.");
    }

    public async Task<List<MapTicketTypeDepartment>> ListMapDepartmentsAsync(string? ticketType = null)
    {
        var q = db.MapTicketTypeDepartments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketType))
        {
            var tt = ticketType.Trim();
            q = q.Where(x => x.TicketType == tt);
        }
        return await q.OrderBy(x => x.Idx).ThenBy(x => x.DepartmentCode).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MapTicketTypeDepartment? Data)> AddMapDepartmentAsync(
        string departmentCode, string ticketType, string? scrCreate, string? scrDetail, int idx, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(departmentCode) || string.IsNullOrWhiteSpace(ticketType))
            return (false, 400, MstTicketTypeErr.Mst_TicketType_Update_InvalidInput, "Thiếu DepartmentCode hoặc TicketType.", null);

        var dc = departmentCode.Trim();
        var tt = ticketType.Trim();
        var dept = await db.MstDepartments.FirstOrDefaultAsync(x => x.DepartmentCode == dc);
        if (dept == null)
            return (false, 400, MstTicketTypeErr.Mst_TicketType_Update_InvalidInput, $"Phòng ban '{dc}' không tồn tại.", null);
        var typeObj = await db.MstTicketTypes.FirstOrDefaultAsync(x => x.TicketType == tt);
        if (typeObj == null)
            return (false, 404, MstTicketTypeErr.Mst_TicketType_CheckDB_TicketTypeNotFound, $"Loại ticket '{tt}' không tồn tại.", null);

        var existing = await db.MapTicketTypeDepartments.FirstOrDefaultAsync(x => x.DepartmentCode == dc && x.TicketType == tt);
        if (existing != null)
            return (true, 200, null, $"Đã ánh xạ '{dc}' ↔ '{tt}'.", existing);

        var row = new MapTicketTypeDepartment
        {
            OrgID = "ORG_DEFAULT",
            DepartmentCode = dc,
            DepartmentName = dept.DepartmentName,
            TicketType = tt,
            AgentTicketTypeName = typeObj.AgentTicketTypeName,
            CustomerTicketTypeName = typeObj.CustomerTicketTypeName,
            ScrTplCreateCodeSys = string.IsNullOrWhiteSpace(scrCreate) ? null : scrCreate.Trim(),
            ScrTplDetailCodeSys = string.IsNullOrWhiteSpace(scrDetail) ? null : scrDetail.Trim(),
            Idx = idx,
            FlagActive = MstTicketConst.FLAG_ACTIVE,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = currentUser
        };
        db.MapTicketTypeDepartments.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ánh xạ phòng ban '{dc}' xử lý loại '{tt}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> RemoveMapDepartmentAsync(int id)
    {
        var row = await db.MapTicketTypeDepartments.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return (false, 404, MstTicketTypeErr.Mst_TicketType_Update_InvalidInput, $"Không tìm thấy bản ghi #{id}.");
        db.MapTicketTypeDepartments.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã gỡ ánh xạ Phòng ban ↔ Loại eTicket.");
    }
}
