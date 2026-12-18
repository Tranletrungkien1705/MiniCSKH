using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record EtDynamicColBatchReq(string TicketID, List<EtDynamicColumn>? Lst_ET_DynamicColumns = null);
public record EtMetaDataTypeUpdateReq(string? ColDataTypeDesc = null, string? SqlDataType = null, string? FlagActive = null, string? NetworkID = null, string? DisplayFormat = null, int? MaxLength = null, bool? SupportsFilter = null, string? SampleValue = null);
public record EtMetaOperatorTypeUpdateReq(string? ColOperatorTypeDesc = null, string? SqlOperatorType = null, string? FlagActive = null, string? NetworkID = null, string? Symbol = null, string? AppliesToTypes = null, bool? RequiresSecondValue = null, string? ExampleExpr = null);

public interface IEtMetaColumnService
{
    Task<List<EtDynamicColumn>> ListDynamicColumnsAsync(string? ticketId = null, string? colCfgCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtDynamicColumn? Data)> UpsertDynamicColumnAsync(EtDynamicColumn model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<EtDynamicColumn> Items)> SaveDynamicColumnsBatchAsync(EtDynamicColBatchReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDynamicColumnAsync(int id);

    Task<List<EtMetaColumnDataType>> ListDataTypesAsync(string? colDataType = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnDataType? Data)> CreateDataTypeAsync(EtMetaColumnDataType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnDataType? Data)> UpdateDataTypeAsync(string colDataType, EtMetaDataTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDataTypeAsync(string colDataType);

    Task<List<EtMetaColumnOperatorType>> ListOperatorTypesAsync(string? colOperatorType = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnOperatorType? Data)> CreateOperatorTypeAsync(EtMetaColumnOperatorType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnOperatorType? Data)> UpdateOperatorTypeAsync(string colOperatorType, EtMetaOperatorTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOperatorTypeAsync(string colOperatorType);

    Task<List<EtOptionValue>> ListOptionValuesAsync(string? colCfgCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtOptionValue? Data)> CreateOptionValueAsync(EtOptionValue model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOptionValueAsync(int id);
}

public class EtMetaColumnService(AppDbContext db) : IEtMetaColumnService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<EtDynamicColumn>> ListDynamicColumnsAsync(string? ticketId = null, string? colCfgCode = null)
    {
        var q = db.EtDynamicColumns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(ticketId)) { var t = ticketId.Trim(); q = q.Where(x => x.TicketID == t); }
        if (!string.IsNullOrWhiteSpace(colCfgCode)) { var c = colCfgCode.Trim(); q = q.Where(x => x.TicketColCfgCodeSys == c); }
        return await q.OrderBy(x => x.TicketID).ThenBy(x => x.TicketColCfgCodeSys).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtDynamicColumn? Data)> UpsertDynamicColumnAsync(EtDynamicColumn model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketID) || string.IsNullOrWhiteSpace(model.TicketColCfgCodeSys))
            return (false, 400, EtMetaColumnErr.ET_MetaColumn_Save_Input_MetaColumnTblNotFound, "TicketID và TicketColCfgCodeSys là bắt buộc.", null);
        var tid = model.TicketID.Trim();
        var cid = model.TicketColCfgCodeSys.Trim();
        var now = NowStr();
        var item = await db.EtDynamicColumns.FirstOrDefaultAsync(x => x.TicketID == tid && x.TicketColCfgCodeSys == cid);
        if (item == null)
        {
            item = new EtDynamicColumn { TicketID = tid, TicketColCfgCodeSys = cid, ColValue = model.ColValue?.Trim(), LogLUDTimeUTC = now, LogLUBy = user, ColCode = model.ColCode?.Trim(), ColCaption = model.ColCaption?.Trim(), ColDataType = model.ColDataType?.Trim(), CustomerName = model.CustomerName?.Trim(), TicketStatus = model.TicketStatus?.Trim() };
            db.EtDynamicColumns.Add(item);
        }
        else
        {
            item.ColValue = model.ColValue?.Trim();
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cột động '{cid}' cho '{tid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<EtDynamicColumn> Items)> SaveDynamicColumnsBatchAsync(EtDynamicColBatchReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.TicketID))
            return (false, 400, EtMetaColumnErr.ET_MetaColumn_Save_Input_MetaColumnTblNotFound, "Thiếu TicketID.", []);
        var tid = req.TicketID.Trim();
        var now = NowStr();
        // Anti-wipe: chỉ thay thế khi caller gửi Lst_ET_DynamicColumns != null
        if (req.Lst_ET_DynamicColumns != null)
        {
            var old = await db.EtDynamicColumns.Where(x => x.TicketID == tid).ToListAsync();
            if (old.Count > 0) db.EtDynamicColumns.RemoveRange(old);
            foreach (var c in req.Lst_ET_DynamicColumns.Where(x => !string.IsNullOrWhiteSpace(x.TicketColCfgCodeSys)))
            {
                db.EtDynamicColumns.Add(new EtDynamicColumn
                {
                    TicketID = tid,
                    TicketColCfgCodeSys = c.TicketColCfgCodeSys.Trim(),
                    ColValue = c.ColValue?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
            await db.SaveChangesAsync();
        }
        var res = await db.EtDynamicColumns.AsNoTracking().Where(x => x.TicketID == tid).ToListAsync();
        return (true, 200, null, $"Đã lưu {res.Count} cột động cho '{tid}'.", res);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDynamicColumnAsync(int id)
    {
        var item = await db.EtDynamicColumns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, EtMetaColumnErr.ET_MetaColumn_CheckDB_MetaColumnNotFound, $"Không tìm thấy cột động #{id}.");
        db.EtDynamicColumns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa cột động #{id}.");
    }

    public async Task<List<EtMetaColumnDataType>> ListDataTypesAsync(string? colDataType = null, string? flagActive = null)
    {
        var q = db.EtMetaColumnDataTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colDataType)) { var c = colDataType.Trim(); q = q.Where(x => x.ColDataType == c); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.ColDataType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnDataType? Data)> CreateDataTypeAsync(EtMetaColumnDataType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColDataType))
            return (false, 400, EtMetaColumnErr.ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeCode, "ColDataType không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.ColDataTypeDesc))
            return (false, 400, EtMetaColumnErr.ET_MetaColumnDataType_Create_InvalidMetaColumnDataTypeName, "ColDataTypeDesc không được trống.", null);
        var code = model.ColDataType.Trim();
        if (await db.EtMetaColumnDataTypes.AnyAsync(x => x.ColDataType == code))
            return (false, 409, EtMetaColumnErr.ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeExist, $"Kiểu dữ liệu '{code}' đã tồn tại.", null);

        var row = new EtMetaColumnDataType
        {
            ColDataType = code,
            NetworkID = model.NetworkID?.Trim(),
            ColDataTypeDesc = model.ColDataTypeDesc.Trim(),
            SqlDataType = string.IsNullOrWhiteSpace(model.SqlDataType) ? "nvarchar(250)" : model.SqlDataType.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            DisplayFormat = model.DisplayFormat?.Trim(),
            MaxLength = model.MaxLength,
            SupportsFilter = model.SupportsFilter,
            SampleValue = model.SampleValue?.Trim()
        };
        db.EtMetaColumnDataTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo kiểu dữ liệu '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnDataType? Data)> UpdateDataTypeAsync(string colDataType, EtMetaDataTypeUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(colDataType))
            return (false, 400, EtMetaColumnErr.ET_MetaColumnDataType_Get, "Thiếu ColDataType.", null);
        var code = colDataType.Trim();
        var item = await db.EtMetaColumnDataTypes.FirstOrDefaultAsync(x => x.ColDataType == code);
        if (item == null)
            return (false, 404, EtMetaColumnErr.ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeNotFound, $"Không tìm thấy '{code}'.", null);
        if (req.ColDataTypeDesc != null)
        {
            if (string.IsNullOrWhiteSpace(req.ColDataTypeDesc))
                return (false, 400, EtMetaColumnErr.ET_MetaColumnDataType_Update_InvalidMetaColumnDataTypeName, "ColDataTypeDesc không được rỗng.", null);
            item.ColDataTypeDesc = req.ColDataTypeDesc.Trim();
        }
        if (req.SqlDataType != null) item.SqlDataType = string.IsNullOrWhiteSpace(req.SqlDataType) ? null : req.SqlDataType.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.DisplayFormat != null) item.DisplayFormat = req.DisplayFormat.Trim();
        if (req.MaxLength.HasValue) item.MaxLength = req.MaxLength.Value;
        if (req.SupportsFilter.HasValue) item.SupportsFilter = req.SupportsFilter.Value;
        if (req.SampleValue != null) item.SampleValue = req.SampleValue.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật kiểu dữ liệu '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteDataTypeAsync(string colDataType)
    {
        var code = colDataType?.Trim() ?? "";
        var item = await db.EtMetaColumnDataTypes.FirstOrDefaultAsync(x => x.ColDataType == code);
        if (item == null)
            return (false, 404, EtMetaColumnErr.ET_MetaColumnDataType_CheckDB_MetaColumnDataTypeNotFound, $"Không tìm thấy '{code}'.");
        db.EtMetaColumnDataTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa kiểu dữ liệu '{code}'.");
    }

    public async Task<List<EtMetaColumnOperatorType>> ListOperatorTypesAsync(string? colOperatorType = null, string? flagActive = null)
    {
        var q = db.EtMetaColumnOperatorTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colOperatorType)) { var c = colOperatorType.Trim(); q = q.Where(x => x.ColOperatorType == c); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.ColOperatorType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnOperatorType? Data)> CreateOperatorTypeAsync(EtMetaColumnOperatorType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColOperatorType))
            return (false, 400, EtMetaColumnErr.ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeCode, "ColOperatorType không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.ColOperatorTypeDesc))
            return (false, 400, EtMetaColumnErr.ET_MetaColumnOperatorType_Create_InvalidMetaColumnOperatorTypeName, "ColOperatorTypeDesc không được trống.", null);
        var code = model.ColOperatorType.Trim();
        if (await db.EtMetaColumnOperatorTypes.AnyAsync(x => x.ColOperatorType == code))
            return (false, 409, EtMetaColumnErr.ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeExist, $"Toán tử '{code}' đã tồn tại.", null);

        var row = new EtMetaColumnOperatorType
        {
            ColOperatorType = code,
            NetworkID = model.NetworkID?.Trim(),
            ColOperatorTypeDesc = model.ColOperatorTypeDesc.Trim(),
            SqlOperatorType = string.IsNullOrWhiteSpace(model.SqlOperatorType) ? "=" : model.SqlOperatorType.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            Symbol = model.Symbol?.Trim(),
            AppliesToTypes = model.AppliesToTypes?.Trim(),
            RequiresSecondValue = model.RequiresSecondValue,
            ExampleExpr = model.ExampleExpr?.Trim()
        };
        db.EtMetaColumnOperatorTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo toán tử '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtMetaColumnOperatorType? Data)> UpdateOperatorTypeAsync(string colOperatorType, EtMetaOperatorTypeUpdateReq req, string user)
    {
        var code = colOperatorType?.Trim() ?? "";
        var item = await db.EtMetaColumnOperatorTypes.FirstOrDefaultAsync(x => x.ColOperatorType == code);
        if (item == null)
            return (false, 404, EtMetaColumnErr.ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeNotFound, $"Không tìm thấy '{code}'.", null);
        if (req.ColOperatorTypeDesc != null)
        {
            if (string.IsNullOrWhiteSpace(req.ColOperatorTypeDesc))
                return (false, 400, EtMetaColumnErr.ET_MetaColumnOperatorType_Update_InvalidMetaColumnOperatorTypeName, "ColOperatorTypeDesc không được rỗng.", null);
            item.ColOperatorTypeDesc = req.ColOperatorTypeDesc.Trim();
        }
        if (req.SqlOperatorType != null) item.SqlOperatorType = string.IsNullOrWhiteSpace(req.SqlOperatorType) ? null : req.SqlOperatorType.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.Symbol != null) item.Symbol = req.Symbol.Trim();
        if (req.AppliesToTypes != null) item.AppliesToTypes = req.AppliesToTypes.Trim();
        if (req.RequiresSecondValue.HasValue) item.RequiresSecondValue = req.RequiresSecondValue.Value;
        if (req.ExampleExpr != null) item.ExampleExpr = req.ExampleExpr.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật toán tử '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOperatorTypeAsync(string colOperatorType)
    {
        var code = colOperatorType?.Trim() ?? "";
        var item = await db.EtMetaColumnOperatorTypes.FirstOrDefaultAsync(x => x.ColOperatorType == code);
        if (item == null)
            return (false, 404, EtMetaColumnErr.ET_MetaColumnOperatorType_CheckDB_MetaColumnOperatorTypeNotFound, $"Không tìm thấy '{code}'.");
        db.EtMetaColumnOperatorTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa toán tử '{code}'.");
    }

    public async Task<List<EtOptionValue>> ListOptionValuesAsync(string? colCfgCode = null)
    {
        var q = db.EtOptionValues.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colCfgCode)) { var c = colCfgCode.Trim(); q = q.Where(x => x.TicketColCfgCodeSys == c); }
        return await q.OrderBy(x => x.TicketColCfgCodeSys).ThenBy(x => x.OrderIdx).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, EtOptionValue? Data)> CreateOptionValueAsync(EtOptionValue model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TicketColCfgCodeSys) || string.IsNullOrWhiteSpace(model.Key) || string.IsNullOrWhiteSpace(model.Value))
            return (false, 400, EtMetaColumnErr.ET_MetaColumn_Save_Input_MetaColumnTblNotFound, "TicketColCfgCodeSys, Key và Value là bắt buộc.", null);
        var row = new EtOptionValue
        {
            TicketColCfgCodeSys = model.TicketColCfgCodeSys.Trim(),
            Key = model.Key.Trim(),
            Value = model.Value.Trim(),
            OrderIdx = model.OrderIdx,
            ColCode = model.ColCode?.Trim(),
            ColorHex = model.ColorHex?.Trim(),
            IsDefault = model.IsDefault,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = model.LogLUDTimeUTC?.Trim(),
            LogLUBy = model.LogLUBy?.Trim()
        };
        db.EtOptionValues.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm giá trị lựa chọn '{row.Key}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOptionValueAsync(int id)
    {
        var row = await db.EtOptionValues.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, EtMetaColumnErr.ET_MetaColumn_CheckDB_MetaColumnNotFound, $"Không tìm thấy OptionValue #{id}.");
        db.EtOptionValues.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OptionValue #{id}.");
    }
}
