using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record OsInvoiceTempDtlUpdateReq(string? NetworkID = null, string? SpecCode = null, string? SpecName = null, string? ProductID = null, string? ProductName = null, string? VATRateCode = null, decimal? VATRate = null, string? UnitCode = null, string? UnitName = null, decimal? UnitPrice = null, decimal? Qty = null, decimal? ValInvoice = null, decimal? ValTax = null, string? InventoryCode = null, decimal? DiscountRate = null, decimal? ValDiscount = null, string? InvoiceDtlStatus = null, string? Remark = null, string? InvoiceDCF1 = null, string? InvoiceDCF2 = null, string? InvoiceDCF3 = null, string? InvoiceDCF4 = null, string? InvoiceDCF5 = null);
public record InvoiceTempGroupUpdateReq(string? NetworkID = null, string? MST = null, string? VATType = null, string? InvoiceTGroupName = null, string? InvoiceTGroupBody = null, string? FilePathThumbnail = null, string? Spec_Prd_Type = null, string? FlagActive = null);
public record MstTemplateUpdateReq(string? NetworkID = null, string? SrcOrgID = null, string? CatTplType = null, string? TplCode = null, string? TplName = null, string? TplDesc = null, string? TplAvatar = null, string? FlagESign = null, string? FlagAttachFile = null, string? FlagSignFlowIdx = null, string? FlagActive = null);
public record MstPaymentMethodUpdateReq(string? NetworkID = null, string? PaymentMethodName = null, string? Remark = null, string? FlagActive = null, string? PmtMethodType = null, string? IntegrationGateway = null, decimal? FeePercent = null, int? SettlementDays = null, bool? SupportRefund = null);
public record PmtPaymentOrderUpdateReq(string? NetworkID = null, string? SrcOrgID = null, string? CustomerCodeSysUser = null, string? CustomerCodeUser = null, string? CustomerNameUser = null, string? PmtOrdType = null, string? PmtOrdNoPayGate = null, string? PmtPayGateOSCode = null, string? PmtMethodType = null, string? OrderNoSys = null, string? OrderSysType = null, string? UserCodeOwner = null, decimal? PmtVal = null, string? CurrencyCode = null, decimal? ExchangeRate = null, string? ProcessDTimeUTC = null, string? ProcessBy = null, string? ProcessByCustomerCodeSys = null, string? ProcessByCustomerCode = null, string? ProcessByCustomerName = null, string? ApprDTimeUTC = null, string? ApprBy = null, string? ApprByCustomerCodeSys = null, string? ApprByCustomerCode = null, string? ApprByCustomerName = null, string? CancelDTimeUTC = null, string? CancelBy = null, string? CancelByCustomerCodeSys = null, string? CancelByCustomerCode = null, string? CancelByCustomerName = null, string? PmtStatus = null, string? Remark = null, string? ct_CustomerCode = null, string? ct_CustomerName = null);

public interface IInvoiceTempPaymentExtService
{
    Task<List<OsInvoiceInvoiceTempDtl>> ListInvoiceTempDtlsAsync(string? invoiceCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTempDtl? Data)> CreateInvoiceTempDtlAsync(OsInvoiceInvoiceTempDtl model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTempDtl? Data)> UpdateInvoiceTempDtlAsync(int id, OsInvoiceTempDtlUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInvoiceTempDtlAsync(int id);

    Task<List<InvoiceTempGroup>> ListTempGroupsAsync(string? grpCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceTempGroup? Data)> CreateTempGroupAsync(InvoiceTempGroup model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceTempGroup? Data)> UpdateTempGroupAsync(string grpCode, InvoiceTempGroupUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTempGroupAsync(string grpCode);

    Task<List<InvoiceCustomField>> ListInvoiceCustomFieldsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceCustomField? Data)> CreateInvoiceCustomFieldAsync(InvoiceCustomField model);

    Task<List<InvoiceDtlCustomField>> ListInvoiceDtlCustomFieldsAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceDtlCustomField? Data)> CreateInvoiceDtlCustomFieldAsync(InvoiceDtlCustomField model);

    Task<List<MstTemplate>> ListTemplatesAsync(string? catTplType = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTemplate? Data)> CreateTemplateAsync(MstTemplate model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTemplate? Data)> UpdateTemplateAsync(string tplCodeSys, MstTemplateUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTemplateAsync(string tplCodeSys);

    Task<List<MstPaymentMethod>> ListPaymentMethodsAsync(string? code = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentMethod? Data)> CreatePaymentMethodAsync(MstPaymentMethod model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentMethod? Data)> UpdatePaymentMethodAsync(string code, MstPaymentMethodUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePaymentMethodAsync(string code);

    Task<List<MstPmtMethodType>> ListPmtMethodTypesAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPmtMethodType? Data)> CreatePmtMethodTypeAsync(MstPmtMethodType model);

    Task<(List<PmtPaymentOrder> Items, int Total, int Page, int PageSize)> SearchPaymentOrdersAsync(string? pmtStatus = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PmtPaymentOrder? Data)> CreatePaymentOrderAsync(PmtPaymentOrder model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PmtPaymentOrder? Data)> UpdatePaymentOrderAsync(string pmtOrdNoSys, PmtPaymentOrderUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePaymentOrderAsync(string pmtOrdNoSys);
}

public class InvoiceTempPaymentExtService(AppDbContext db) : IInvoiceTempPaymentExtService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<OsInvoiceInvoiceTempDtl>> ListInvoiceTempDtlsAsync(string? invoiceCode = null)
    {
        var q = db.OsInvoiceInvoiceTempDtls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(invoiceCode)) { var c = invoiceCode.Trim(); q = q.Where(x => x.InvoiceCode == c); }
        return await q.OrderBy(x => x.InvoiceCode).ThenBy(x => x.Idx).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTempDtl? Data)> CreateInvoiceTempDtlAsync(OsInvoiceInvoiceTempDtl model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.InvoiceCode) || string.IsNullOrWhiteSpace(model.SpecName))
            return (false, 400, InvoiceTempPaymentExtErr.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode, "InvoiceCode và SpecName bắt buộc.", null);
        model.Id = 0;
        model.InvoiceCode = model.InvoiceCode.Trim();
        model.SpecName = model.SpecName.Trim();
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.OsInvoiceInvoiceTempDtls.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo OS_Invoice_InvoiceTempDtl '{model.InvoiceCode}#{model.Idx}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTempDtl? Data)> UpdateInvoiceTempDtlAsync(int id, OsInvoiceTempDtlUpdateReq req, string user)
    {
        var item = await db.OsInvoiceInvoiceTempDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound, $"Không tìm thấy InvoiceTempDtl #{id}.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SpecCode != null) item.SpecCode = req.SpecCode.Trim();
        if (req.SpecName != null) item.SpecName = req.SpecName.Trim();
        if (req.ProductID != null) item.ProductID = req.ProductID.Trim();
        if (req.ProductName != null) item.ProductName = req.ProductName.Trim();
        if (req.VATRateCode != null) item.VATRateCode = req.VATRateCode.Trim();
        if (req.VATRate.HasValue) item.VATRate = req.VATRate.Value;
        if (req.UnitCode != null) item.UnitCode = req.UnitCode.Trim();
        if (req.UnitName != null) item.UnitName = req.UnitName.Trim();
        if (req.UnitPrice.HasValue) item.UnitPrice = req.UnitPrice.Value;
        if (req.Qty.HasValue) item.Qty = req.Qty.Value;
        if (req.ValInvoice.HasValue) item.ValInvoice = req.ValInvoice.Value;
        if (req.ValTax.HasValue) item.ValTax = req.ValTax.Value;
        if (req.InventoryCode != null) item.InventoryCode = req.InventoryCode.Trim();
        if (req.DiscountRate.HasValue) item.DiscountRate = req.DiscountRate.Value;
        if (req.ValDiscount.HasValue) item.ValDiscount = req.ValDiscount.Value;
        if (req.InvoiceDtlStatus != null) item.InvoiceDtlStatus = req.InvoiceDtlStatus.Trim();
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.InvoiceDCF1 != null) item.InvoiceDCF1 = req.InvoiceDCF1;
        if (req.InvoiceDCF2 != null) item.InvoiceDCF2 = req.InvoiceDCF2;
        if (req.InvoiceDCF3 != null) item.InvoiceDCF3 = req.InvoiceDCF3;
        if (req.InvoiceDCF4 != null) item.InvoiceDCF4 = req.InvoiceDCF4;
        if (req.InvoiceDCF5 != null) item.InvoiceDCF5 = req.InvoiceDCF5;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật InvoiceTempDtl #{id}.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteInvoiceTempDtlAsync(int id)
    {
        var item = await db.OsInvoiceInvoiceTempDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound, $"Không tìm thấy InvoiceTempDtl #{id}.");
        db.OsInvoiceInvoiceTempDtls.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa InvoiceTempDtl #{id}.");
    }

    public async Task<List<InvoiceTempGroup>> ListTempGroupsAsync(string? grpCode = null)
    {
        var q = db.InvoiceTempGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(grpCode)) { var c = grpCode.Trim(); q = q.Where(x => x.InvoiceTGroupCode == c); }
        return await q.OrderBy(x => x.InvoiceTGroupCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceTempGroup? Data)> CreateTempGroupAsync(InvoiceTempGroup model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.InvoiceTGroupCode))
            return (false, 400, InvoiceTempPaymentExtErr.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode, "InvoiceTGroupCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.InvoiceTGroupName))
            return (false, 400, InvoiceTempPaymentExtErr.Invoice_TempGroup_Create_InvalidInvoiceTGroupName, "InvoiceTGroupName bắt buộc.", null);
        var code = model.InvoiceTGroupCode.Trim();
        if (await db.InvoiceTempGroups.AnyAsync(x => x.InvoiceTGroupCode == code))
            return (false, 409, InvoiceTempPaymentExtErr.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeExist, $"InvoiceTGroupCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.InvoiceTGroupCode = code;
        model.InvoiceTGroupName = model.InvoiceTGroupName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.InvoiceTempGroups.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Invoice_TempGroup '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceTempGroup? Data)> UpdateTempGroupAsync(string grpCode, InvoiceTempGroupUpdateReq req)
    {
        var code = grpCode?.Trim() ?? "";
        var item = await db.InvoiceTempGroups.FirstOrDefaultAsync(x => x.InvoiceTGroupCode == code);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound, $"Không tìm thấy InvoiceTGroupCode '{code}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.MST != null) item.MST = req.MST.Trim();
        if (req.VATType != null) item.VATType = req.VATType.Trim();
        if (req.InvoiceTGroupName != null) item.InvoiceTGroupName = req.InvoiceTGroupName.Trim();
        if (req.InvoiceTGroupBody != null) item.InvoiceTGroupBody = req.InvoiceTGroupBody;
        if (req.FilePathThumbnail != null) item.FilePathThumbnail = req.FilePathThumbnail.Trim();
        if (req.Spec_Prd_Type != null) item.Spec_Prd_Type = req.Spec_Prd_Type.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Invoice_TempGroup '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTempGroupAsync(string grpCode)
    {
        var code = grpCode?.Trim() ?? "";
        var item = await db.InvoiceTempGroups.FirstOrDefaultAsync(x => x.InvoiceTGroupCode == code);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound, $"Không tìm thấy InvoiceTGroupCode '{code}'.");
        db.InvoiceTempGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Invoice_TempGroup '{code}'.");
    }

    public async Task<List<InvoiceCustomField>> ListInvoiceCustomFieldsAsync() =>
        await db.InvoiceCustomFields.OrderBy(x => x.InvoiceCustomFieldCode).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceCustomField? Data)> CreateInvoiceCustomFieldAsync(InvoiceCustomField model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.InvoiceCustomFieldCode) || string.IsNullOrWhiteSpace(model.InvoiceCustomFieldName))
            return (false, 400, InvoiceTempPaymentExtErr.WAS_Mst_Template_Create, "InvoiceCustomFieldCode và InvoiceCustomFieldName bắt buộc.", null);
        var code = model.InvoiceCustomFieldCode.Trim();
        if (await db.InvoiceCustomFields.AnyAsync(x => x.InvoiceCustomFieldCode == code))
            return (false, 409, InvoiceTempPaymentExtErr.WAS_Mst_Template_Create, $"InvoiceCustomFieldCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.InvoiceCustomFieldCode = code;
        model.InvoiceCustomFieldName = model.InvoiceCustomFieldName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.InvoiceCustomFields.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Invoice_CustomField '{code}'.", model);
    }

    public async Task<List<InvoiceDtlCustomField>> ListInvoiceDtlCustomFieldsAsync() =>
        await db.InvoiceDtlCustomFields.OrderBy(x => x.InvoiceDtlCustomFieldCode).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceDtlCustomField? Data)> CreateInvoiceDtlCustomFieldAsync(InvoiceDtlCustomField model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.InvoiceDtlCustomFieldCode) || string.IsNullOrWhiteSpace(model.InvoiceDtlCustomFieldName))
            return (false, 400, InvoiceTempPaymentExtErr.WAS_Mst_Template_Create, "InvoiceDtlCustomFieldCode và InvoiceDtlCustomFieldName bắt buộc.", null);
        var code = model.InvoiceDtlCustomFieldCode.Trim();
        if (await db.InvoiceDtlCustomFields.AnyAsync(x => x.InvoiceDtlCustomFieldCode == code))
            return (false, 409, InvoiceTempPaymentExtErr.WAS_Mst_Template_Create, $"InvoiceDtlCustomFieldCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.InvoiceDtlCustomFieldCode = code;
        model.InvoiceDtlCustomFieldName = model.InvoiceDtlCustomFieldName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.InvoiceDtlCustomFields.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Invoice_DtlCustomField '{code}'.", model);
    }

    public async Task<List<MstTemplate>> ListTemplatesAsync(string? catTplType = null, string? keyword = null)
    {
        var q = db.MstTemplates.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(catTplType)) { var t = catTplType.Trim(); q = q.Where(x => x.CatTplType == t); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.TplCodeSys, pat, "\\") || EF.Functions.Like(x.TplName, pat, "\\"));
        }
        return await q.OrderBy(x => x.TplCodeSys).AsNoTracking().ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTemplate? Data)> CreateTemplateAsync(MstTemplate model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.TplCodeSys) || string.IsNullOrWhiteSpace(model.TplName))
            return (false, 400, InvoiceTempPaymentExtErr.WAS_Mst_Template_Create, "TplCodeSys và TplName bắt buộc.", null);
        var code = model.TplCodeSys.Trim();
        if (await db.MstTemplates.AnyAsync(x => x.TplCodeSys == code))
            return (false, 409, InvoiceTempPaymentExtErr.WAS_Mst_Template_Create, $"TplCodeSys '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.TplCodeSys = code;
        model.TplCode = string.IsNullOrWhiteSpace(model.TplCode) ? code : model.TplCode.Trim();
        model.TplName = model.TplName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstTemplates.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_Template '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstTemplate? Data)> UpdateTemplateAsync(string tplCodeSys, MstTemplateUpdateReq req, string user)
    {
        var code = tplCodeSys?.Trim() ?? "";
        var item = await db.MstTemplates.FirstOrDefaultAsync(x => x.TplCodeSys == code);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.WAS_Mst_Template_Get, $"Không tìm thấy TplCodeSys '{code}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.CatTplType != null) item.CatTplType = req.CatTplType.Trim();
        if (req.TplCode != null) item.TplCode = req.TplCode.Trim();
        if (req.TplName != null) item.TplName = req.TplName.Trim();
        if (req.TplDesc != null) item.TplDesc = req.TplDesc;
        if (req.TplAvatar != null) item.TplAvatar = req.TplAvatar.Trim();
        if (req.FlagESign is "0" or "1") item.FlagESign = req.FlagESign;
        if (req.FlagAttachFile is "0" or "1") item.FlagAttachFile = req.FlagAttachFile;
        if (req.FlagSignFlowIdx is "0" or "1") item.FlagSignFlowIdx = req.FlagSignFlowIdx;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_Template '{code}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteTemplateAsync(string tplCodeSys)
    {
        var code = tplCodeSys?.Trim() ?? "";
        var item = await db.MstTemplates.FirstOrDefaultAsync(x => x.TplCodeSys == code);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.WAS_Mst_Template_Delete, $"Không tìm thấy TplCodeSys '{code}'.");
        db.MstTemplates.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_Template '{code}'.");
    }

    public async Task<List<MstPaymentMethod>> ListPaymentMethodsAsync(string? code = null)
    {
        var q = db.MstPaymentMethods.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.PaymentMethodCode == c); }
        return await q.OrderBy(x => x.PaymentMethodCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentMethod? Data)> CreatePaymentMethodAsync(MstPaymentMethod model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PaymentMethodCode) || string.IsNullOrWhiteSpace(model.PaymentMethodName))
            return (false, 400, InvoiceTempPaymentExtErr.Mst_PaymentMethods_Get, "PaymentMethodCode và PaymentMethodName bắt buộc.", null);
        var code = model.PaymentMethodCode.Trim();
        if (await db.MstPaymentMethods.AnyAsync(x => x.PaymentMethodCode == code))
            return (false, 409, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsExist, $"PaymentMethodCode '{code}' đã tồn tại.", null);
        model.Id = 0;
        model.PaymentMethodCode = code;
        model.PaymentMethodName = model.PaymentMethodName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        model.LogLUDTimeUTC = NowStr();
        model.LogLUBy = user;
        db.MstPaymentMethods.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_PaymentMethods '{code}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPaymentMethod? Data)> UpdatePaymentMethodAsync(string code, MstPaymentMethodUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstPaymentMethods.FirstOrDefaultAsync(x => x.PaymentMethodCode == c);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsNotFound, $"Không tìm thấy PaymentMethodCode '{c}'.", null);
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.PaymentMethodName != null) item.PaymentMethodName = req.PaymentMethodName.Trim();
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.PmtMethodType != null) item.PmtMethodType = req.PmtMethodType.Trim();
        if (req.IntegrationGateway != null) item.IntegrationGateway = req.IntegrationGateway.Trim();
        if (req.FeePercent.HasValue) item.FeePercent = req.FeePercent.Value;
        if (req.SettlementDays.HasValue) item.SettlementDays = req.SettlementDays.Value;
        if (req.SupportRefund.HasValue) item.SupportRefund = req.SupportRefund.Value;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Mst_PaymentMethods '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePaymentMethodAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstPaymentMethods.FirstOrDefaultAsync(x => x.PaymentMethodCode == c);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsNotFound, $"Không tìm thấy PaymentMethodCode '{c}'.");
        db.MstPaymentMethods.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Mst_PaymentMethods '{c}'.");
    }

    public async Task<List<MstPmtMethodType>> ListPmtMethodTypesAsync() =>
        await db.MstPmtMethodTypes.OrderBy(x => x.PmtMethodType).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstPmtMethodType? Data)> CreatePmtMethodTypeAsync(MstPmtMethodType model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PmtMethodType) || string.IsNullOrWhiteSpace(model.PmtMethodTypeName))
            return (false, 400, InvoiceTempPaymentExtErr.Mst_PaymentMethods_Get, "PmtMethodType và PmtMethodTypeName bắt buộc.", null);
        var t = model.PmtMethodType.Trim();
        if (await db.MstPmtMethodTypes.AnyAsync(x => x.PmtMethodType == t))
            return (false, 409, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsExist, $"PmtMethodType '{t}' đã tồn tại.", null);
        model.Id = 0;
        model.PmtMethodType = t;
        model.PmtMethodTypeName = model.PmtMethodTypeName.Trim();
        model.FlagActive = model.FlagActive is "0" or "1" ? model.FlagActive : "1";
        db.MstPmtMethodTypes.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Mst_PmtMethodType '{t}'.", model);
    }

    public async Task<(List<PmtPaymentOrder> Items, int Total, int Page, int PageSize)> SearchPaymentOrdersAsync(string? pmtStatus = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.PmtPaymentOrders.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(pmtStatus)) { var s = pmtStatus.Trim(); q = q.Where(x => x.PmtStatus == s); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.PmtOrdNoSys, pat, "\\") || (x.CustomerNameUser != null && EF.Functions.Like(x.CustomerNameUser, pat, "\\")) || (x.OrderNoSys != null && EF.Functions.Like(x.OrderNoSys, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PmtPaymentOrder? Data)> CreatePaymentOrderAsync(PmtPaymentOrder model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PmtOrdNoSys))
            return (false, 400, InvoiceTempPaymentExtErr.Mst_PaymentMethods_Get, "PmtOrdNoSys bắt buộc.", null);
        var no = model.PmtOrdNoSys.Trim();
        if (await db.PmtPaymentOrders.AnyAsync(x => x.PmtOrdNoSys == no))
            return (false, 409, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsExist, $"PmtOrdNoSys '{no}' đã tồn tại.", null);
        model.Id = 0;
        model.PmtOrdNoSys = no;
        if (!string.IsNullOrWhiteSpace(model.PmtStatus))
        {
            var st = model.PmtStatus.Trim().ToUpperInvariant();
            model.PmtStatus = st == "APPROVED" ? "APPROVE" : st;
        }
        if (model.PmtStatus is "APPROVE" or "PAID" && string.IsNullOrWhiteSpace(model.ApprBy))
        {
            model.ApprBy = user;
            model.ApprDTimeUTC ??= NowStr();
        }
        model.CreateDTimeUTC ??= NowStr();
        model.CreateBy ??= user;
        db.PmtPaymentOrders.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Pmt_PaymentOrder '{no}'.", model);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, PmtPaymentOrder? Data)> UpdatePaymentOrderAsync(string pmtOrdNoSys, PmtPaymentOrderUpdateReq req, string user)
    {
        var no = pmtOrdNoSys?.Trim() ?? "";
        var item = await db.PmtPaymentOrders.FirstOrDefaultAsync(x => x.PmtOrdNoSys == no);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsNotFound, $"Không tìm thấy PmtOrdNoSys '{no}'.", null);

        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.CustomerCodeSysUser != null) item.CustomerCodeSysUser = req.CustomerCodeSysUser.Trim();
        if (req.CustomerCodeUser != null) item.CustomerCodeUser = req.CustomerCodeUser.Trim();
        if (req.CustomerNameUser != null) item.CustomerNameUser = req.CustomerNameUser.Trim();
        if (req.PmtOrdType != null) item.PmtOrdType = req.PmtOrdType.Trim();
        if (req.PmtOrdNoPayGate != null) item.PmtOrdNoPayGate = req.PmtOrdNoPayGate.Trim();
        if (req.PmtPayGateOSCode != null) item.PmtPayGateOSCode = req.PmtPayGateOSCode.Trim();
        if (req.PmtMethodType != null) item.PmtMethodType = req.PmtMethodType.Trim();
        if (req.OrderNoSys != null) item.OrderNoSys = req.OrderNoSys.Trim();
        if (req.OrderSysType != null) item.OrderSysType = req.OrderSysType.Trim();
        if (req.UserCodeOwner != null) item.UserCodeOwner = req.UserCodeOwner.Trim();
        if (req.PmtVal.HasValue) item.PmtVal = req.PmtVal.Value;
        if (req.CurrencyCode != null) item.CurrencyCode = req.CurrencyCode.Trim();
        if (req.ExchangeRate.HasValue) item.ExchangeRate = req.ExchangeRate.Value;
        if (req.ProcessDTimeUTC != null) item.ProcessDTimeUTC = req.ProcessDTimeUTC;
        if (req.ProcessBy != null) item.ProcessBy = req.ProcessBy;
        if (req.ProcessByCustomerCodeSys != null) item.ProcessByCustomerCodeSys = req.ProcessByCustomerCodeSys;
        if (req.ProcessByCustomerCode != null) item.ProcessByCustomerCode = req.ProcessByCustomerCode;
        if (req.ProcessByCustomerName != null) item.ProcessByCustomerName = req.ProcessByCustomerName;
        if (req.ApprDTimeUTC != null) item.ApprDTimeUTC = req.ApprDTimeUTC;
        if (req.ApprBy != null) item.ApprBy = req.ApprBy;
        if (req.ApprByCustomerCodeSys != null) item.ApprByCustomerCodeSys = req.ApprByCustomerCodeSys;
        if (req.ApprByCustomerCode != null) item.ApprByCustomerCode = req.ApprByCustomerCode;
        if (req.ApprByCustomerName != null) item.ApprByCustomerName = req.ApprByCustomerName;
        if (req.CancelDTimeUTC != null) item.CancelDTimeUTC = req.CancelDTimeUTC;
        if (req.CancelBy != null) item.CancelBy = req.CancelBy;
        if (req.CancelByCustomerCodeSys != null) item.CancelByCustomerCodeSys = req.CancelByCustomerCodeSys;
        if (req.CancelByCustomerCode != null) item.CancelByCustomerCode = req.CancelByCustomerCode;
        if (req.CancelByCustomerName != null) item.CancelByCustomerName = req.CancelByCustomerName;
        if (req.PmtStatus != null)
        {
            var st = req.PmtStatus.Trim().ToUpperInvariant();
            item.PmtStatus = st == "APPROVED" ? "APPROVE" : st;
        }
        if (req.Remark != null) item.Remark = req.Remark;
        if (req.ct_CustomerCode != null) item.ct_CustomerCode = req.ct_CustomerCode;
        if (req.ct_CustomerName != null) item.ct_CustomerName = req.ct_CustomerName;
        if (item.PmtStatus is "APPROVE" or "PAID" && string.IsNullOrWhiteSpace(item.ApprBy))
        {
            item.ApprBy = user;
            item.ApprDTimeUTC ??= NowStr();
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Pmt_PaymentOrder '{no}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePaymentOrderAsync(string pmtOrdNoSys)
    {
        var no = pmtOrdNoSys?.Trim() ?? "";
        var item = await db.PmtPaymentOrders.FirstOrDefaultAsync(x => x.PmtOrdNoSys == no);
        if (item == null) return (false, 404, InvoiceTempPaymentExtErr.Mst_PaymentMethods_CheckDB_PaymentMethodsNotFound, $"Không tìm thấy PmtOrdNoSys '{no}'.");
        db.PmtPaymentOrders.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Pmt_PaymentOrder '{no}'.");
    }
}
