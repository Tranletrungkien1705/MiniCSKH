using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstCurrencyExUpdateReq(
    string? CurrencyName = null,
    string? BaseCurrencyCode = null,
    decimal? BuyRate = null,
    decimal? SellRate = null,
    decimal? InterEx = null,
    string? UpdatedTime = null,
    string? Remark = null);

public record MstFundUpdateReq(string? OrganCode = null, string? FundName = null, string? FlagActive = null, string? OrganName = null, string? CurrencyCode = null, string? BankName = null, string? BankAccountNo = null, decimal? DailyQuotaVnd = null);
public record MstGovIdTypeUpdateReq(string? GovIDTypeName = null, string? Remark = null, string? FlagActive = null, string? CountryCode = null, int? MinLength = null, int? MaxLength = null, string? RegexPattern = null);

public interface IFinanceGovCatalogService
{
    Task<List<MstCurrencyEx>> ListCurrencyExesAsync(string? currencyCode = null, string? baseCurrencyCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCurrencyEx? Data)> CreateCurrencyExAsync(MstCurrencyEx model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCurrencyEx? Data)> UpdateCurrencyExAsync(string currencyCode, MstCurrencyExUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCurrencyExAsync(string currencyCode);

    Task<List<MstFund>> ListFundsAsync(string? fundCode = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstFund? Data)> CreateFundAsync(MstFund model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstFund? Data)> UpdateFundAsync(string fundCode, MstFundUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFundAsync(string fundCode);

    Task<List<MstGovIdType>> ListGovIdTypesAsync(string? govIdType = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstGovIdType? Data)> CreateGovIdTypeAsync(MstGovIdType model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstGovIdType? Data)> UpdateGovIdTypeAsync(string govIdType, MstGovIdTypeUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGovIdTypeAsync(string govIdType);
}

public class FinanceGovCatalogService(AppDbContext db) : IFinanceGovCatalogService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstCurrencyEx>> ListCurrencyExesAsync(string? currencyCode = null, string? baseCurrencyCode = null)
    {
        var q = db.MstCurrencyExes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(currencyCode)) { var c = currencyCode.Trim(); q = q.Where(x => x.CurrencyCode == c); }
        if (!string.IsNullOrWhiteSpace(baseCurrencyCode)) { var b = baseCurrencyCode.Trim(); q = q.Where(x => x.BaseCurrencyCode == b); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCurrencyEx? Data)> CreateCurrencyExAsync(MstCurrencyEx model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CurrencyCode) || string.IsNullOrWhiteSpace(model.CurrencyName))
            return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Create, "CurrencyCode và CurrencyName không được trống.", null);
        var c = model.CurrencyCode.Trim();
        if (await db.MstCurrencyExes.AnyAsync(x => x.CurrencyCode == c))
            return (false, 409, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Create, $"Tiền tệ '{c}' đã tồn tại.", null);
        var now = NowStr();
        var row = new MstCurrencyEx
        {
            CurrencyCode = c,
            NetworkID = model.NetworkID?.Trim(),
            CurrencyName = model.CurrencyName.Trim(),
            BaseCurrencyCode = string.IsNullOrWhiteSpace(model.BaseCurrencyCode) ? "VND" : model.BaseCurrencyCode.Trim(),
            BuyRate = model.BuyRate,
            SellRate = model.SellRate,
            InterEx = model.InterEx,
            UpdatedTime = string.IsNullOrWhiteSpace(model.UpdatedTime) ? now : model.UpdatedTime.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.MstCurrencyExes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm tỷ giá '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCurrencyEx? Data)> UpdateCurrencyExAsync(string currencyCode, MstCurrencyExUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Update, "Thiếu CurrencyCode.", null);
        var c = currencyCode.Trim();
        var item = await db.MstCurrencyExes.FirstOrDefaultAsync(x => x.CurrencyCode == c);
        if (item == null) return (false, 404, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Get, $"Không tìm thấy tiền tệ '{c}'.", null);
        if (req.CurrencyName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CurrencyName))
                return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Update, "CurrencyName không được rỗng.", null);
            item.CurrencyName = req.CurrencyName.Trim();
        }
        if (req.BaseCurrencyCode != null) item.BaseCurrencyCode = req.BaseCurrencyCode.Trim();
        if (req.BuyRate.HasValue) item.BuyRate = req.BuyRate.Value;
        if (req.SellRate.HasValue) item.SellRate = req.SellRate.Value;
        if (req.InterEx.HasValue) item.InterEx = req.InterEx.Value;
        if (req.UpdatedTime != null) item.UpdatedTime = req.UpdatedTime.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật tỷ giá '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCurrencyExAsync(string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Delete, "Thiếu CurrencyCode.");
        var c = currencyCode.Trim();
        var item = await db.MstCurrencyExes.FirstOrDefaultAsync(x => x.CurrencyCode == c);
        if (item == null) return (false, 404, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Get, $"Không tìm thấy tiền tệ '{c}'.");
        db.MstCurrencyExes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa tỷ giá '{c}'.");
    }

    public async Task<List<MstFund>> ListFundsAsync(string? fundCode = null, string? flagActive = null)
    {
        var q = db.MstFunds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(fundCode)) { var c = fundCode.Trim(); q = q.Where(x => x.FundCode == c); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstFund? Data)> CreateFundAsync(MstFund model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.FundCode) || string.IsNullOrWhiteSpace(model.FundName))
            return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Create, "FundCode và FundName không được trống.", null);
        var c = model.FundCode.Trim();
        if (await db.MstFunds.AnyAsync(x => x.FundCode == c))
            return (false, 409, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Create, $"Quỹ '{c}' đã tồn tại.", null);
        var row = new MstFund
        {
            FundCode = c,
            OrganCode = string.IsNullOrWhiteSpace(model.OrganCode) ? "ORG_DEFAULT" : model.OrganCode.Trim(),
            FundName = model.FundName.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            OrganName = model.OrganName?.Trim(),
            CurrencyCode = model.CurrencyCode?.Trim(),
            BankName = model.BankName?.Trim(),
            BankAccountNo = model.BankAccountNo?.Trim(),
            DailyQuotaVnd = model.DailyQuotaVnd
        };
        db.MstFunds.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm quỹ '{c}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstFund? Data)> UpdateFundAsync(string fundCode, MstFundUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(fundCode))
            return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Update, "Thiếu FundCode.", null);
        var c = fundCode.Trim();
        var item = await db.MstFunds.FirstOrDefaultAsync(x => x.FundCode == c);
        if (item == null) return (false, 404, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Get, $"Không tìm thấy quỹ '{c}'.", null);
        if (req.FundName != null)
        {
            if (string.IsNullOrWhiteSpace(req.FundName))
                return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Update, "FundName không được rỗng.", null);
            item.FundName = req.FundName.Trim();
        }
        if (req.OrganCode != null) item.OrganCode = req.OrganCode.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.OrganName != null) item.OrganName = req.OrganName.Trim();
        if (req.CurrencyCode != null) item.CurrencyCode = req.CurrencyCode.Trim();
        if (req.BankName != null) item.BankName = req.BankName.Trim();
        if (req.BankAccountNo != null) item.BankAccountNo = req.BankAccountNo.Trim();
        if (req.DailyQuotaVnd.HasValue) item.DailyQuotaVnd = req.DailyQuotaVnd.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật quỹ '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFundAsync(string fundCode)
    {
        if (string.IsNullOrWhiteSpace(fundCode))
            return (false, 400, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Delete, "Thiếu FundCode.");
        var c = fundCode.Trim();
        var item = await db.MstFunds.FirstOrDefaultAsync(x => x.FundCode == c);
        if (item == null) return (false, 404, FinanceGovCatalogErr.OS_PrdCenter_Mst_CurrencyEx_Get, $"Không tìm thấy quỹ '{c}'.");
        db.MstFunds.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa quỹ '{c}'.");
    }

    public async Task<List<MstGovIdType>> ListGovIdTypesAsync(string? govIdType = null, string? flagActive = null)
    {
        var q = db.MstGovIdTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(govIdType)) { var g = govIdType.Trim(); q = q.Where(x => x.GovIDType == g); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstGovIdType? Data)> CreateGovIdTypeAsync(MstGovIdType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.GovIDType) || string.IsNullOrWhiteSpace(model.GovIDTypeName))
            return (false, 400, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeNotFound, "GovIDType và GovIDTypeName không được trống.", null);
        var g = model.GovIDType.Trim();
        if (await db.MstGovIdTypes.AnyAsync(x => x.GovIDType == g))
            return (false, 409, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeExist, $"Loại giấy tờ '{g}' đã tồn tại.", null);
        var row = new MstGovIdType
        {
            GovIDType = g,
            NetworkID = model.NetworkID?.Trim(),
            GovIDTypeName = model.GovIDTypeName.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            CountryCode = model.CountryCode?.Trim(),
            MinLength = model.MinLength,
            MaxLength = model.MaxLength,
            RegexPattern = model.RegexPattern?.Trim()
        };
        db.MstGovIdTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm loại giấy tờ '{g}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstGovIdType? Data)> UpdateGovIdTypeAsync(string govIdType, MstGovIdTypeUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(govIdType))
            return (false, 400, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeNotFound, "Thiếu GovIDType.", null);
        var g = govIdType.Trim();
        var item = await db.MstGovIdTypes.FirstOrDefaultAsync(x => x.GovIDType == g);
        if (item == null) return (false, 404, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeNotFound, $"Không tìm thấy loại giấy tờ '{g}'.", null);
        if (req.GovIDTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(req.GovIDTypeName))
                return (false, 400, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeNotFound, "GovIDTypeName không được rỗng.", null);
            item.GovIDTypeName = req.GovIDTypeName.Trim();
        }
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.CountryCode != null) item.CountryCode = req.CountryCode.Trim();
        if (req.MinLength.HasValue) item.MinLength = req.MinLength.Value;
        if (req.MaxLength.HasValue) item.MaxLength = req.MaxLength.Value;
        if (req.RegexPattern != null) item.RegexPattern = req.RegexPattern.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật loại giấy tờ '{g}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGovIdTypeAsync(string govIdType)
    {
        if (string.IsNullOrWhiteSpace(govIdType))
            return (false, 400, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeNotFound, "Thiếu GovIDType.");
        var g = govIdType.Trim();
        var item = await db.MstGovIdTypes.FirstOrDefaultAsync(x => x.GovIDType == g);
        if (item == null) return (false, 404, FinanceGovCatalogErr.Mst_GovIDType_CheckDB_GovIDTypeNotFound, $"Không tìm thấy loại giấy tờ '{g}'.");
        db.MstGovIdTypes.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa loại giấy tờ '{g}'.");
    }
}
