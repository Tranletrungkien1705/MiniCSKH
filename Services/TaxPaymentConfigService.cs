using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstVatRateUpdateReq(
    string? NetworkID = null,
    decimal? VATRate = null,
    string? VATDesc = null,
    string? Remark = null,
    string? FlagActive = null);

public record MstPaymentTermUpdateReq(
    string? SrcOrgID = null,
    string? NetworkID = null,
    string? PaymentTermName = null,
    string? PTType = null,
    string? PTDesc = null,
    int? OwedDay = null,
    decimal? CreditLimit = null,
    decimal? DepositPercent = null,
    string? FlagActive = null,
    string? Remark = null);

public record InosMstBizFieldUpdateReq(
    string? NetworkID = null,
    string? BizFieldName = null,
    string? FlagActive = null, string? IndustryGroup = null, string? DefaultSlaTier = null, int? PriorityWeight = null, string? Description = null);

public record MstSysConfigUpdateReq(
    string? FlagCurrency = null,
    string? FlagSupportUPDiffer = null,
    string? FlagUPVAT = null,
    string? FlagColmnConfig = null,
    string? FlagOrderInvBalanceZero = null,
    string? FlagInventoryIntergration = null);

public interface ITaxPaymentConfigService
{
    Task<List<MstVatRate>> ListVatRatesAsync(string? vatRateCode = null, string? keyword = null, string? flagActive = null);
    Task<MstVatRate?> GetVatRateAsync(string vatRateCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstVatRate? Data)> CreateVatRateAsync(MstVatRate model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstVatRate? Data)> UpdateVatRateAsync(string vatRateCode, MstVatRateUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteVatRateAsync(string vatRateCode);

    Task<(List<MstPaymentTerm> Items, int Total, int Page, int PageSize)> SearchPaymentTermsAsync(string? paymentTermCode = null, string? keyword = null, string? ptType = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstPaymentTerm?> GetPaymentTermAsync(string paymentTermCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentTerm? Data)> CreatePaymentTermAsync(MstPaymentTerm model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentTerm? Data)> UpdatePaymentTermAsync(string paymentTermCode, MstPaymentTermUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePaymentTermAsync(string paymentTermCode);

    Task<List<InosMstBizField>> ListBizFieldsAsync(string? bizFieldCode = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosMstBizField? Data)> CreateBizFieldAsync(InosMstBizField model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosMstBizField? Data)> UpdateBizFieldAsync(string bizFieldCode, InosMstBizFieldUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizFieldAsync(string bizFieldCode);

    Task<List<MstSysConfig>> ListSysConfigsAsync(string? networkId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSysConfig? Data)> UpsertSysConfigAsync(MstSysConfig model, string user);
}

public class TaxPaymentConfigService(AppDbContext db) : ITaxPaymentConfigService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstVatRate>> ListVatRatesAsync(string? vatRateCode = null, string? keyword = null, string? flagActive = null)
    {
        var q = db.MstVatRates.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(vatRateCode)) { var c = vatRateCode.Trim(); q = q.Where(x => x.VATRateCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => EF.Functions.Like(x.VATRateCode, pat, "\\") || (x.VATDesc != null && EF.Functions.Like(x.VATDesc, pat, "\\"))); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return (await q.ToListAsync()).OrderBy(x => x.VATRate).ToList();
    }

    public Task<MstVatRate?> GetVatRateAsync(string vatRateCode)
    {
        if (string.IsNullOrWhiteSpace(vatRateCode)) return Task.FromResult<MstVatRate?>(null);
        var c = vatRateCode.Trim();
        return db.MstVatRates.FirstOrDefaultAsync(x => x.VATRateCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstVatRate? Data)> CreateVatRateAsync(MstVatRate model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.VATRateCode) || model.VATRate < 0)
            return (false, 400, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Create, "VATRateCode bắt buộc và VATRate >= 0.", null);
        var code = model.VATRateCode.Trim();
        if (await db.MstVatRates.AnyAsync(x => x.VATRateCode == code))
            return (false, 409, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Create, $"Mã thuế suất '{code}' đã tồn tại.", null);

        var row = new MstVatRate
        {
            VATRateCode = code,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            VATRate = model.VATRate,
            VATDesc = model.VATDesc?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstVatRates.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo thuế suất '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstVatRate? Data)> UpdateVatRateAsync(string vatRateCode, MstVatRateUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(vatRateCode))
            return (false, 400, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Update, "Thiếu VATRateCode.", null);
        var code = vatRateCode.Trim();
        var item = await db.MstVatRates.FirstOrDefaultAsync(x => x.VATRateCode == code);
        if (item == null)
            return (false, 404, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Get, $"Không tìm thấy thuế suất '{code}'.", null);

        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.VATRate.HasValue)
        {
            if (req.VATRate.Value < 0)
                return (false, 400, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Update, "VATRate không được âm.", null);
            item.VATRate = req.VATRate.Value;
        }
        if (req.VATDesc != null) item.VATDesc = req.VATDesc.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật thuế suất '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteVatRateAsync(string vatRateCode)
    {
        if (string.IsNullOrWhiteSpace(vatRateCode))
            return (false, 400, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Delete, "Thiếu VATRateCode.");
        var code = vatRateCode.Trim();
        var item = await db.MstVatRates.FirstOrDefaultAsync(x => x.VATRateCode == code);
        if (item == null)
            return (false, 404, TaxPaymentConfigErr.OS_PrdCenter_Mst_VATRate_Get, $"Không tìm thấy thuế suất '{code}'.");
        db.MstVatRates.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa thuế suất '{code}'.");
    }

    public async Task<(List<MstPaymentTerm> Items, int Total, int Page, int PageSize)> SearchPaymentTermsAsync(string? paymentTermCode = null, string? keyword = null, string? ptType = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstPaymentTerms.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paymentTermCode)) { var c = paymentTermCode.Trim(); q = q.Where(x => x.PaymentTermCode == c); }
        if (!string.IsNullOrWhiteSpace(ptType)) { var t = ptType.Trim(); q = q.Where(x => x.PTType == t); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => EF.Functions.Like(x.PaymentTermCode, pat, "\\") || EF.Functions.Like(x.PaymentTermName, pat, "\\")); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PaymentTermCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public Task<MstPaymentTerm?> GetPaymentTermAsync(string paymentTermCode)
    {
        if (string.IsNullOrWhiteSpace(paymentTermCode)) return Task.FromResult<MstPaymentTerm?>(null);
        var c = paymentTermCode.Trim();
        return db.MstPaymentTerms.FirstOrDefaultAsync(x => x.PaymentTermCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentTerm? Data)> CreatePaymentTermAsync(MstPaymentTerm model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PaymentTermCode))
            return (false, 400, TaxPaymentConfigErr.Mst_PaymentTerm_Save_InvalidPaymentTermCode, "PaymentTermCode không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.PaymentTermName))
            return (false, 400, TaxPaymentConfigErr.Mst_PaymentTerm_Save_InvalidPaymentTermName, "PaymentTermName không được trống.", null);

        var code = model.PaymentTermCode.Trim();
        if (await db.MstPaymentTerms.AnyAsync(x => x.PaymentTermCode == code))
            return (false, 409, TaxPaymentConfigErr.Mst_PaymentTerm_CheckDB_PaymentTermExist, $"Điều khoản thanh toán '{code}' đã tồn tại.", null);

        var row = new MstPaymentTerm
        {
            PaymentTermCode = code,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            PaymentTermName = model.PaymentTermName.Trim(),
            PTType = string.IsNullOrWhiteSpace(model.PTType) ? "CREDIT" : model.PTType.Trim(),
            PTDesc = model.PTDesc?.Trim(),
            OwedDay = Math.Max(0, model.OwedDay),
            CreditLimit = Math.Max(0, model.CreditLimit),
            DepositPercent = Math.Clamp(model.DepositPercent, 0m, 100m),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            Remark = model.Remark?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstPaymentTerms.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ĐK thanh toán '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentTerm? Data)> UpdatePaymentTermAsync(string paymentTermCode, MstPaymentTermUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(paymentTermCode))
            return (false, 400, TaxPaymentConfigErr.Mst_PaymentTerm_Update_InvalidInput, "Thiếu PaymentTermCode.", null);
        var code = paymentTermCode.Trim();
        var item = await db.MstPaymentTerms.FirstOrDefaultAsync(x => x.PaymentTermCode == code);
        if (item == null)
            return (false, 404, TaxPaymentConfigErr.Mst_PaymentTerm_CheckDB_PaymentTermNotFound, $"Không tìm thấy ĐK thanh toán '{code}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.PaymentTermName != null)
        {
            if (string.IsNullOrWhiteSpace(req.PaymentTermName))
                return (false, 400, TaxPaymentConfigErr.Mst_PaymentTerm_Save_InvalidPaymentTermName, "PaymentTermName không được rỗng.", null);
            item.PaymentTermName = req.PaymentTermName.Trim();
        }
        if (req.PTType != null) item.PTType = req.PTType.Trim();
        if (req.PTDesc != null) item.PTDesc = req.PTDesc.Trim();
        if (req.OwedDay.HasValue) item.OwedDay = Math.Max(0, req.OwedDay.Value);
        if (req.CreditLimit.HasValue) item.CreditLimit = Math.Max(0, req.CreditLimit.Value);
        if (req.DepositPercent.HasValue) item.DepositPercent = Math.Clamp(req.DepositPercent.Value, 0m, 100m);
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ĐK thanh toán '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePaymentTermAsync(string paymentTermCode)
    {
        if (string.IsNullOrWhiteSpace(paymentTermCode))
            return (false, 400, TaxPaymentConfigErr.Mst_PaymentTerm_Delete_InvalidInput, "Thiếu PaymentTermCode.");
        var code = paymentTermCode.Trim();
        var item = await db.MstPaymentTerms.FirstOrDefaultAsync(x => x.PaymentTermCode == code);
        if (item == null)
            return (false, 404, TaxPaymentConfigErr.Mst_PaymentTerm_CheckDB_PaymentTermNotFound, $"Không tìm thấy ĐK thanh toán '{code}'.");
        db.MstPaymentTerms.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ĐK thanh toán '{code}'.");
    }

    public async Task<List<InosMstBizField>> ListBizFieldsAsync(string? bizFieldCode = null, string? keyword = null)
    {
        var q = db.InosMstBizFields.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(bizFieldCode)) { var c = bizFieldCode.Trim(); q = q.Where(x => x.BizFieldCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => EF.Functions.Like(x.BizFieldCode, pat, "\\") || EF.Functions.Like(x.BizFieldName, pat, "\\")); }
        return await q.OrderBy(x => x.BizFieldCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosMstBizField? Data)> CreateBizFieldAsync(InosMstBizField model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.BizFieldCode) || string.IsNullOrWhiteSpace(model.BizFieldName))
            return (false, 400, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, "BizFieldCode và BizFieldName không được trống.", null);
        var code = model.BizFieldCode.Trim();
        if (await db.InosMstBizFields.AnyAsync(x => x.BizFieldCode == code))
            return (false, 409, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, $"Ngành nghề '{code}' đã tồn tại.", null);

        var row = new InosMstBizField
        {
            BizFieldCode = code,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            BizFieldName = model.BizFieldName.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            IndustryGroup = model.IndustryGroup?.Trim(),
            DefaultSlaTier = model.DefaultSlaTier?.Trim(),
            PriorityWeight = model.PriorityWeight,
            Description = model.Description?.Trim()
        };
        db.InosMstBizFields.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo ngành nghề '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosMstBizField? Data)> UpdateBizFieldAsync(string bizFieldCode, InosMstBizFieldUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(bizFieldCode))
            return (false, 400, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, "Thiếu BizFieldCode.", null);
        var code = bizFieldCode.Trim();
        var item = await db.InosMstBizFields.FirstOrDefaultAsync(x => x.BizFieldCode == code);
        if (item == null)
            return (false, 404, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, $"Không tìm thấy ngành nghề '{code}'.", null);

        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.BizFieldName != null)
        {
            if (string.IsNullOrWhiteSpace(req.BizFieldName))
                return (false, 400, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, "BizFieldName không được rỗng.", null);
            item.BizFieldName = req.BizFieldName.Trim();
        }
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.IndustryGroup != null) item.IndustryGroup = req.IndustryGroup.Trim();
        if (req.DefaultSlaTier != null) item.DefaultSlaTier = req.DefaultSlaTier.Trim();
        if (req.PriorityWeight.HasValue) item.PriorityWeight = req.PriorityWeight.Value;
        if (req.Description != null) item.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật ngành nghề '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizFieldAsync(string bizFieldCode)
    {
        if (string.IsNullOrWhiteSpace(bizFieldCode))
            return (false, 400, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, "Thiếu BizFieldCode.");
        var code = bizFieldCode.Trim();
        var item = await db.InosMstBizFields.FirstOrDefaultAsync(x => x.BizFieldCode == code);
        if (item == null)
            return (false, 404, TaxPaymentConfigErr.iNOS_Mst_BizField_Get, $"Không tìm thấy ngành nghề '{code}'.");
        db.InosMstBizFields.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ngành nghề '{code}'.");
    }

    public async Task<List<MstSysConfig>> ListSysConfigsAsync(string? networkId = null)
    {
        var q = db.MstSysConfigs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(networkId)) { var nw = networkId.Trim(); q = q.Where(x => x.NetworkID == nw); }
        return await q.OrderBy(x => x.NetworkID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSysConfig? Data)> UpsertSysConfigAsync(MstSysConfig model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NetworkID))
            return (false, 400, TaxPaymentConfigErr.Mst_Sys_Config_Save_InvalidInput, "NetworkID không được trống.", null);
        var nw = model.NetworkID.Trim();
        var item = await db.MstSysConfigs.FirstOrDefaultAsync(x => x.NetworkID == nw);
        if (item == null)
        {
            item = new MstSysConfig { NetworkID = nw, DefaultLanguage = model.DefaultLanguage?.Trim(), SlaTimeZone = model.SlaTimeZone?.Trim(), MaxAttachSizeMb = model.MaxAttachSizeMb, AutoCreateTicketFromCall = model.AutoCreateTicketFromCall, AutoSendCsatOnSolved = model.AutoSendCsatOnSolved };
            db.MstSysConfigs.Add(item);
        }
        item.FlagCurrency = model.FlagCurrency == "1" ? "1" : "0";
        item.FlagSupportUPDiffer = model.FlagSupportUPDiffer == "1" ? "1" : "0";
        item.FlagUPVAT = model.FlagUPVAT == "1" ? "1" : "0";
        item.FlagColmnConfig = model.FlagColmnConfig == "1" ? "1" : "0";
        item.FlagOrderInvBalanceZero = model.FlagOrderInvBalanceZero == "1" ? "1" : "0";
        item.FlagInventoryIntergration = model.FlagInventoryIntergration == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu cấu hình Mst_Sys_Config cho '{nw}'.", item);
    }
}
