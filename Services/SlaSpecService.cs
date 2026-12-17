using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSpecCustomFieldUpdateReq(string? SpecCustomFieldName = null, string? DBPhysicalType = null, string? Remark = null, string? FlagActive = null);
public record MstSpecUnitUpdateReq(
    string? StandardUnitCode = null,
    string? SpecUnitDesc = null,
    decimal? Qty = null,
    decimal? Length = null,
    decimal? Width = null,
    decimal? Height = null,
    decimal? Volume = null,
    decimal? Weight = null,
    string? Remark = null,
    string? FlagActive = null);

public interface ISlaSpecService
{
    Task<List<MstSlaCustomerGroupCn>> ListSlaCustomerGroupsAsync(string? slaid = null, string? customerGrpCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaCustomerGroupCn? Data)> AddSlaCustomerGroupAsync(MstSlaCustomerGroupCn model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSlaCustomerGroupAsync(int id);

    Task<List<MstSlaTicketCustomType>> ListSlaTicketCustomTypesAsync(string? slaid = null, string? ticketCustomType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaTicketCustomType? Data)> AddSlaTicketCustomTypeAsync(MstSlaTicketCustomType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSlaTicketCustomTypeAsync(int id);

    Task<List<MstSpecCustomField>> ListSpecCustomFieldsAsync(string? code = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecCustomField? Data)> CreateSpecCustomFieldAsync(MstSpecCustomField model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecCustomField? Data)> UpdateSpecCustomFieldAsync(string code, MstSpecCustomFieldUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecCustomFieldAsync(string code);

    Task<List<MstSpecUnit>> ListSpecUnitsAsync(string? specCode = null, string? unitCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecUnit? Data)> CreateSpecUnitAsync(MstSpecUnit model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecUnit? Data)> UpdateSpecUnitAsync(int id, MstSpecUnitUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecUnitAsync(int id);
}

public class SlaSpecService(AppDbContext db) : ISlaSpecService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstSlaCustomerGroupCn>> ListSlaCustomerGroupsAsync(string? slaid = null, string? customerGrpCode = null)
    {
        var q = db.MstSlaCustomerGroupCns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(slaid)) { var s = slaid.Trim(); q = q.Where(x => x.SLAID == s); }
        if (!string.IsNullOrWhiteSpace(customerGrpCode)) { var g = customerGrpCode.Trim(); q = q.Where(x => x.CustomerGrpCode == g); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaCustomerGroupCn? Data)> AddSlaCustomerGroupAsync(MstSlaCustomerGroupCn model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SLAID) || string.IsNullOrWhiteSpace(model.CustomerGrpCode))
            return (false, 400, SlaSpecErr.Mst_SLA_Save_InvalidSLAIDCode, "SLAID và CustomerGrpCode không được trống.", null);
        var s = model.SLAID.Trim();
        var g = model.CustomerGrpCode.Trim();
        if (await db.MstSlaCustomerGroupCns.AnyAsync(x => x.SLAID == s && x.CustomerGrpCode == g))
            return (false, 409, SlaSpecErr.Mst_SLA_Save_DataDetail_Duplicate, $"SLA '{s}' đã gán nhóm '{g}'.", null);
        var row = new MstSlaCustomerGroupCn
        {
            SLAID = s,
            CustomerGrpCode = g,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            CustomerGrpName = model.CustomerGrpName?.Trim(),
            SLALevel = model.SLALevel?.Trim(),
            FirstResponseMin = model.FirstResponseMin,
            ResolutionMin = model.ResolutionMin,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            Remark = model.Remark?.Trim()
        };
        db.MstSlaCustomerGroupCns.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán nhóm '{g}' cho SLA '{s}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSlaCustomerGroupAsync(int id)
    {
        var item = await db.MstSlaCustomerGroupCns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SlaSpecErr.Mst_SLA_Save_Input_Mst_SLACustomerGroupCNTblNotFound, $"Không tìm thấy bản ghi #{id}.");
        db.MstSlaCustomerGroupCns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bản ghi #{id}.");
    }

    public async Task<List<MstSlaTicketCustomType>> ListSlaTicketCustomTypesAsync(string? slaid = null, string? ticketCustomType = null)
    {
        var q = db.MstSlaTicketCustomTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(slaid)) { var s = slaid.Trim(); q = q.Where(x => x.SLAID == s); }
        if (!string.IsNullOrWhiteSpace(ticketCustomType)) { var t = ticketCustomType.Trim(); q = q.Where(x => x.TicketCustomType == t); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSlaTicketCustomType? Data)> AddSlaTicketCustomTypeAsync(MstSlaTicketCustomType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SLAID) || string.IsNullOrWhiteSpace(model.TicketCustomType))
            return (false, 400, SlaSpecErr.Mst_SLA_Save_InvalidSLAIDCode, "SLAID và TicketCustomType không được trống.", null);
        var s = model.SLAID.Trim();
        var t = model.TicketCustomType.Trim();
        if (await db.MstSlaTicketCustomTypes.AnyAsync(x => x.SLAID == s && x.TicketCustomType == t))
            return (false, 409, SlaSpecErr.Mst_SLA_Save_DataDetail_Duplicate, $"SLA '{s}' đã gán loại tùy biến '{t}'.", null);
        var row = new MstSlaTicketCustomType
        {
            SLAID = s,
            TicketCustomType = t,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            TicketCustomTypeName = model.TicketCustomTypeName?.Trim(),
            SLALevel = model.SLALevel?.Trim(),
            FirstResponseMin = model.FirstResponseMin,
            ResolutionMin = model.ResolutionMin,
            BusinessHourMode = model.BusinessHourMode?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim()
        };
        db.MstSlaTicketCustomTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán loại tùy biến '{t}' cho SLA '{s}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSlaTicketCustomTypeAsync(int id)
    {
        var item = await db.MstSlaTicketCustomTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SlaSpecErr.Mst_SLA_Save_Input_Mst_SLATicketCustomTypeTblNotFound, $"Không tìm thấy bản ghi #{id}.");
        db.MstSlaTicketCustomTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa bản ghi #{id}.");
    }

    public async Task<List<MstSpecCustomField>> ListSpecCustomFieldsAsync(string? code = null, string? flagActive = null)
    {
        var q = db.MstSpecCustomFields.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.SpecCustomFieldCode == c); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecCustomField? Data)> CreateSpecCustomFieldAsync(MstSpecCustomField model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecCustomFieldCode) || string.IsNullOrWhiteSpace(model.SpecCustomFieldName))
            return (false, 400, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Update, "SpecCustomFieldCode và SpecCustomFieldName không được trống.", null);
        var c = model.SpecCustomFieldCode.Trim();
        if (await db.MstSpecCustomFields.AnyAsync(x => x.SpecCustomFieldCode == c))
            return (false, 409, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Update, $"Trường đặc tính '{c}' đã tồn tại.", null);
        var row = new MstSpecCustomField
        {
            SpecCustomFieldCode = c,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            SpecCustomFieldName = model.SpecCustomFieldName.Trim(),
            DBPhysicalType = string.IsNullOrWhiteSpace(model.DBPhysicalType) ? "NVARCHAR" : model.DBPhysicalType.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSpecCustomFields.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo trường đặc tính '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecCustomField? Data)> UpdateSpecCustomFieldAsync(string code, MstSpecCustomFieldUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Update, "Thiếu SpecCustomFieldCode.", null);
        var c = code.Trim();
        var item = await db.MstSpecCustomFields.FirstOrDefaultAsync(x => x.SpecCustomFieldCode == c);
        if (item == null) return (false, 404, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Get, $"Không tìm thấy trường '{c}'.", null);
        if (req.SpecCustomFieldName != null)
        {
            if (string.IsNullOrWhiteSpace(req.SpecCustomFieldName))
                return (false, 400, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Update, "SpecCustomFieldName không được rỗng.", null);
            item.SpecCustomFieldName = req.SpecCustomFieldName.Trim();
        }
        if (req.DBPhysicalType != null) item.DBPhysicalType = req.DBPhysicalType.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật trường đặc tính '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecCustomFieldAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, 400, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Update, "Thiếu SpecCustomFieldCode.");
        var c = code.Trim();
        var item = await db.MstSpecCustomFields.FirstOrDefaultAsync(x => x.SpecCustomFieldCode == c);
        if (item == null) return (false, 404, SlaSpecErr.OS_PrdCenter_Mst_SpecCustomField_Get, $"Không tìm thấy trường '{c}'.");
        db.MstSpecCustomFields.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa trường đặc tính '{c}'.");
    }

    public async Task<List<MstSpecUnit>> ListSpecUnitsAsync(string? specCode = null, string? unitCode = null)
    {
        var q = db.MstSpecUnits.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(specCode)) { var s = specCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        if (!string.IsNullOrWhiteSpace(unitCode)) { var u = unitCode.Trim(); q = q.Where(x => x.UnitCode == u); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecUnit? Data)> CreateSpecUnitAsync(MstSpecUnit model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SpecCode) || string.IsNullOrWhiteSpace(model.UnitCode))
            return (false, 400, SlaSpecErr.OS_PrdCenter_Mst_SpecUnit_Create, "SpecCode và UnitCode không được trống.", null);
        var sc = model.SpecCode.Trim();
        var uc = model.UnitCode.Trim();
        if (await db.MstSpecUnits.AnyAsync(x => x.SpecCode == sc && x.UnitCode == uc))
            return (false, 409, SlaSpecErr.OS_PrdCenter_Mst_SpecUnit_Create, $"Đơn vị '{uc}' cho Spec '{sc}' đã tồn tại.", null);
        var row = new MstSpecUnit
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            SpecCode = sc,
            UnitCode = uc,
            NetworkID = model.NetworkID?.Trim(),
            StandardUnitCode = model.StandardUnitCode?.Trim(),
            SpecUnitDesc = model.SpecUnitDesc?.Trim(),
            Qty = model.Qty,
            Length = model.Length,
            Width = model.Width,
            Height = model.Height,
            Volume = model.Volume,
            Weight = model.Weight,
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstSpecUnits.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đơn vị quy đổi '{sc}/{uc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSpecUnit? Data)> UpdateSpecUnitAsync(int id, MstSpecUnitUpdateReq req, string user)
    {
        var item = await db.MstSpecUnits.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SlaSpecErr.OS_PrdCenter_Mst_SpecUnit_Get, $"Không tìm thấy đơn vị #{id}.", null);
        if (req.StandardUnitCode != null) item.StandardUnitCode = req.StandardUnitCode.Trim();
        if (req.SpecUnitDesc != null) item.SpecUnitDesc = req.SpecUnitDesc.Trim();
        if (req.Qty.HasValue) item.Qty = req.Qty.Value;
        if (req.Length.HasValue) item.Length = req.Length.Value;
        if (req.Width.HasValue) item.Width = req.Width.Value;
        if (req.Height.HasValue) item.Height = req.Height.Value;
        if (req.Volume.HasValue) item.Volume = req.Volume.Value;
        if (req.Weight.HasValue) item.Weight = req.Weight.Value;
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đơn vị #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSpecUnitAsync(int id)
    {
        var item = await db.MstSpecUnits.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, SlaSpecErr.OS_PrdCenter_Mst_SpecUnit_Delete, $"Không tìm thấy đơn vị #{id}.");
        db.MstSpecUnits.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa đơn vị #{id}.");
    }
}
