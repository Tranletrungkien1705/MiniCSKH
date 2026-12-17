using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstSvSysUserUpdateReq(
    string? UserName = null,
    string? UserEmail = null,
    string? EffDTimeUTC = null,
    string? FlagActive = null);

public record MstCountryUpdateReq(
    string? CountryName = null,
    string? FlagActive = null, string? IsoAlpha3 = null, string? DialCode = null, string? CurrencyCode = null, string? TimeZoneOffset = null, string? LanguageCode = null);

public record OsInosOrderUpdateReq(
    string? DiscountCode = null,
    decimal? TotalCost = null,
    string? PaymentCode = null,
    string? PaymentStatusDesc = null,
    int? Status = null,
    string? ApproveDTime = null,
    string? Remark = null,
    string? DetailListJson = null);

public record OsInvoiceTempUpdateReq(
    string? MST = null,
    string? NetworkID = null,
    string? RefNo = null,
    string? FormNo = null,
    string? Sign = null,
    string? SourceInvoiceCode = null,
    string? InvoiceAdjType = null,
    string? PaymentMethodCode = null,
    string? InvoiceType2 = null,
    string? InvoiceDateUTC = null,
    string? CustomerNNTCode = null,
    string? CustomerNNTName = null,
    string? CustomerNNTAddress = null,
    string? CustomerNNTPhone = null,
    string? CustomerNNTBankName = null,
    string? CustomerNNTEmail = null,
    string? CustomerNNTAccNo = null,
    string? CustomerNNTBuyerName = null,
    string? CustomerMST = null,
    string? TInvoiceCode = null,
    string? InvoiceNo = null,
    string? EmailSend = null,
    string? InvoiceFileSpec = null,
    string? InvoiceFilePath = null,
    string? InvoicePDFFilePath = null,
    decimal? TotalValInvoice = null,
    decimal? TotalValVAT = null,
    decimal? TotalValPmt = null,
    string? InvoiceNoDTimeUTC = null,
    string? InvoiceNoBy = null,
    string? SignDTimeUTC = null,
    string? SignBy = null,
    string? ApprDTimeUTC = null,
    string? ApprBy = null,
    string? CancelDTimeUTC = null,
    string? CancelBy = null,
    string? SendEmailDTimeUTC = null,
    string? SendEmailBy = null,
    string? IssuedDTimeUTC = null,
    string? IssuedBy = null,
    string? AttachedDelFilePath = null,
    string? DeleteReason = null,
    string? DeleteDTimeUTC = null,
    string? DeleteBy = null,
    string? ChangeDTimeUTC = null,
    string? ChangeBy = null,
    string? InvoiceVerifyCQTCode = null,
    string? CurrencyCode = null,
    decimal? CurrencyRate = null,
    decimal? ValGoodsNotTaxable = null,
    decimal? ValGoodsNotChargeTax = null,
    decimal? ValGoodsVAT5 = null,
    decimal? ValVAT5 = null,
    decimal? ValGoodsVAT10 = null,
    decimal? ValVAT10 = null,
    string? NNTFullName = null,
    string? NNTFullAdress = null,
    string? NNTPhone = null,
    string? NNTFax = null,
    string? NNTEmail = null,
    string? NNTWebsite = null,
    string? NNTAccNo = null,
    string? NNTBankName = null,
    string? Remark = null,
    string? InvoiceCF1 = null,
    string? InvoiceCF2 = null,
    string? InvoiceCF3 = null,
    string? InvoiceCF4 = null,
    string? InvoiceCF5 = null,
    string? InvoiceCF6 = null,
    string? InvoiceCF7 = null,
    string? InvoiceCF8 = null,
    string? InvoiceCF9 = null,
    string? InvoiceCF10 = null,
    string? InvoiceStatus = null,
    string? FlagChange = null,
    string? FlagPushOutSite = null,
    string? FlagDeleteOutSite = null,
    string? OS_DMS_RefNo = null,
    string? OS_DMS_RefID = null,
    string? SignStatus = null,
    string? mpm_PaymentMethodCode = null,
    string? mpm_PaymentMethodName = null,
    string? NNTContactName = null,
    string? NNTProvinceCode = null,
    string? NNTProvinceName = null);

public interface INetworkSeqRptAdminService
{
    Task<List<MstSvOrgInNetwork>> ListOrgInNetworksAsync(string? networkId = null, string? mst = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvOrgInNetwork? Data)> CreateOrgInNetworkAsync(MstSvOrgInNetwork model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgInNetworkAsync(int id);

    Task<List<MstSvSysUser>> ListMstSvUsersAsync(string? userCode = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvSysUser? Data)> CreateMstSvUserAsync(MstSvSysUser model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvSysUser? Data)> UpdateMstSvUserAsync(string userCode, MstSvSysUserUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMstSvUserAsync(string userCode);

    Task<List<SeqCommon>> ListSeqCommonsAsync(string? sequenceType = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, string? NextCode, SeqCommon? Data)> NextSequenceAsync(string sequenceType, string? prefix = null, string? postfix = null);

    Task<List<RptSvSysGroup>> ListRptGroupsAsync(string? groupCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysGroup? Data)> CreateRptGroupAsync(RptSvSysGroup model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptGroupAsync(string groupCode);

    Task<List<RptSvSysObject>> ListRptObjectsAsync(string? objectCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysObject? Data)> CreateRptObjectAsync(RptSvSysObject model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptObjectAsync(string objectCode);

    Task<List<MstCountry>> ListCountriesAsync(string? countryCode = null, string? keyword = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCountry? Data)> CreateCountryAsync(MstCountry model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCountry? Data)> UpdateCountryAsync(string countryCode, MstCountryUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCountryAsync(string countryCode);

    Task<List<OsInosOrder>> ListInosOrdersAsync(string? paymentCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrder? Data)> CreateInosOrderAsync(OsInosOrder model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrder? Data)> UpdateInosOrderAsync(int id, OsInosOrderUpdateReq req);

    Task<List<OsInvoiceInvoiceTemp>> ListInvoiceTempsAsync(string? invoiceCode = null, string? invoiceStatus = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTemp? Data)> CreateInvoiceTempAsync(OsInvoiceInvoiceTemp model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTemp? Data)> UpdateInvoiceTempAsync(string invoiceCode, OsInvoiceTempUpdateReq req, string user);
}

public class NetworkSeqRptAdminService(AppDbContext db) : INetworkSeqRptAdminService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstSvOrgInNetwork>> ListOrgInNetworksAsync(string? networkId = null, string? mst = null)
    {
        var q = db.MstSvOrgInNetworks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(networkId)) { var nw = networkId.Trim(); q = q.Where(x => x.NetworkID == nw); }
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        return await q.OrderBy(x => x.NetworkID).ThenBy(x => x.SrcOrgID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvOrgInNetwork? Data)> CreateOrgInNetworkAsync(MstSvOrgInNetwork model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NetworkID))
            return (false, 400, NetworkSeqRptAdminErr.MstSv_OrgInNetwork_Create_InvalidNetworkID, "NetworkID bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.MST))
            return (false, 400, NetworkSeqRptAdminErr.MstSv_OrgInNetwork_Create_InvalidMST, "MST bắt buộc.", null);
        var nw = model.NetworkID.Trim();
        var org = string.IsNullOrWhiteSpace(model.SrcOrgID) ? model.MST.Trim() : model.SrcOrgID.Trim();
        if (await db.MstSvOrgInNetworks.AnyAsync(x => x.NetworkID == nw && x.SrcOrgID == org))
            return (false, 409, NetworkSeqRptAdminErr.MstSv_OrgInNetwork_Create_InvalidNetworkID, $"Org '{org}' đã thuộc Network '{nw}'.", null);

        var row = new MstSvOrgInNetwork
        {
            NetworkID = nw,
            SrcOrgID = org,
            MST = model.MST.Trim(),
            OrgIDSln = model.OrgIDSln?.Trim() ?? "SKYCS",
            OrgParent = model.OrgParent?.Trim(),
            OrgName = model.OrgName?.Trim(),
            ProvinceCode = model.ProvinceCode?.Trim(),
            PhoneNo = model.PhoneNo?.Trim(),
            TierLevel = model.TierLevel?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = model.LogLUDTimeUTC?.Trim()
        };
        db.MstSvOrgInNetworks.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gán '{org}' vào Network '{nw}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgInNetworkAsync(int id)
    {
        var item = await db.MstSvOrgInNetworks.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.MstSv_OrgInNetwork_Create_InvalidNetworkID, $"Không tìm thấy bản ghi #{id}.");
        db.MstSvOrgInNetworks.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa OrgInNetwork #{id}.");
    }

    public async Task<List<MstSvSysUser>> ListMstSvUsersAsync(string? userCode = null, string? flagActive = null)
    {
        var q = db.MstSvSysUsers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userCode)) { var u = userCode.Trim(); q = q.Where(x => x.UserCode == u); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.UserCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvSysUser? Data)> CreateMstSvUserAsync(MstSvSysUser model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.UserCode))
            return (false, 400, NetworkSeqRptAdminErr.MstSv_Sys_User_Add_InvalidUserCode, "UserCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.UserName))
            return (false, 400, NetworkSeqRptAdminErr.MstSv_Sys_User_Add_InvalidUserName, "UserName bắt buộc.", null);
        var uc = model.UserCode.Trim();
        if (await db.MstSvSysUsers.AnyAsync(x => x.UserCode == uc))
            return (false, 409, NetworkSeqRptAdminErr.MstSv_Sys_User_CheckDB_UserExist, $"MstSv User '{uc}' đã tồn tại.", null);

        var now = NowStr();
        var row = new MstSvSysUser
        {
            UserCode = uc,
            UserName = model.UserName.Trim(),
            UserPassword = model.UserPassword,
            UserEmail = model.UserEmail?.Trim() ?? uc,
            CreateDTimeUTC = now,
            EffDTimeUTC = model.EffDTimeUTC?.Trim() ?? now,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.MstSvSysUsers.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo MstSv User '{uc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstSvSysUser? Data)> UpdateMstSvUserAsync(string userCode, MstSvSysUserUpdateReq req, string user)
    {
        var uc = userCode?.Trim() ?? "";
        var item = await db.MstSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.MstSv_Sys_User_CheckDB_UserNotFound, $"Không tìm thấy MstSv User '{uc}'.", null);

        if (req.UserName != null) item.UserName = req.UserName.Trim();
        if (req.UserEmail != null) item.UserEmail = req.UserEmail.Trim();
        if (req.EffDTimeUTC != null) item.EffDTimeUTC = req.EffDTimeUTC.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật MstSv User '{uc}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMstSvUserAsync(string userCode)
    {
        var uc = userCode?.Trim() ?? "";
        var item = await db.MstSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.MstSv_Sys_User_CheckDB_UserNotFound, $"Không tìm thấy MstSv User '{uc}'.");
        db.MstSvSysUsers.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa MstSv User '{uc}'.");
    }

    public async Task<List<SeqCommon>> ListSeqCommonsAsync(string? sequenceType = null)
    {
        var q = db.SeqCommons.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(sequenceType)) { var t = sequenceType.Trim(); q = q.Where(x => x.SequenceType == t); }
        return await q.OrderBy(x => x.SequenceType).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, string? NextCode, SeqCommon? Data)> NextSequenceAsync(string sequenceType, string? prefix = null, string? postfix = null)
    {
        if (string.IsNullOrWhiteSpace(sequenceType))
            return (false, 400, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, "SequenceType không được trống.", null, null);
        var st = sequenceType.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var seq = await db.SeqCommons.FirstOrDefaultAsync(x => x.SequenceType == st);
            if (seq == null)
            {
                seq = new SeqCommon { SequenceType = st, Param_Prefix = prefix?.Trim() ?? st + "-", Param_Postfix = postfix?.Trim() ?? "", SequenceAmount = 1 };
                db.SeqCommons.Add(seq);
            }
            else
            {
                if (prefix != null) seq.Param_Prefix = prefix.Trim();
                if (postfix != null) seq.Param_Postfix = postfix.Trim();
                seq.SequenceAmount += 1;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            var nextCode = $"{seq.Param_Prefix}{seq.SequenceAmount:D6}{seq.Param_Postfix}";
            return (true, 200, null, $"Sinh mã '{nextCode}'.", nextCode, seq);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, 500, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, "Lỗi sinh mã Sequence.", null, null);
        }
    }

    public async Task<List<RptSvSysGroup>> ListRptGroupsAsync(string? groupCode = null)
    {
        var q = db.RptSvSysGroups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(groupCode)) { var g = groupCode.Trim(); q = q.Where(x => x.GroupCode == g); }
        return await q.OrderBy(x => x.GroupCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysGroup? Data)> CreateRptGroupAsync(RptSvSysGroup model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.GroupCode) || string.IsNullOrWhiteSpace(model.GroupName))
            return (false, 400, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, "GroupCode và GroupName bắt buộc.", null);
        var gc = model.GroupCode.Trim();
        if (await db.RptSvSysGroups.AnyAsync(x => x.GroupCode == gc))
            return (false, 409, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, $"RptSv Group '{gc}' đã tồn tại.", null);
        var row = new RptSvSysGroup { GroupCode = gc, GroupName = model.GroupName.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = NowStr(), LogLUBy = user };
        db.RptSvSysGroups.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo RptSv Group '{gc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptGroupAsync(string groupCode)
    {
        var gc = groupCode?.Trim() ?? "";
        var item = await db.RptSvSysGroups.FirstOrDefaultAsync(x => x.GroupCode == gc);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, $"Không tìm thấy RptSv Group '{gc}'.");
        db.RptSvSysGroups.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa RptSv Group '{gc}'.");
    }

    public async Task<List<RptSvSysObject>> ListRptObjectsAsync(string? objectCode = null)
    {
        var q = db.RptSvSysObjects.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(objectCode)) { var o = objectCode.Trim(); q = q.Where(x => x.ObjectCode == o); }
        return await q.OrderBy(x => x.ObjectCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, RptSvSysObject? Data)> CreateRptObjectAsync(RptSvSysObject model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ObjectCode) || string.IsNullOrWhiteSpace(model.ObjectName))
            return (false, 400, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, "ObjectCode và ObjectName bắt buộc.", null);
        var oc = model.ObjectCode.Trim();
        if (await db.RptSvSysObjects.AnyAsync(x => x.ObjectCode == oc))
            return (false, 409, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, $"RptSv Object '{oc}' đã tồn tại.", null);
        var row = new RptSvSysObject
        {
            ObjectCode = oc,
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ObjectName = model.ObjectName.Trim(),
            ServiceCode = model.ServiceCode?.Trim() ?? "SKYCS",
            ObjectType = string.IsNullOrWhiteSpace(model.ObjectType) ? "MENU" : model.ObjectType.Trim(),
            FlagExecModal = model.FlagExecModal == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.RptSvSysObjects.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo RptSv Object '{oc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteRptObjectAsync(string objectCode)
    {
        var oc = objectCode?.Trim() ?? "";
        var item = await db.RptSvSysObjects.FirstOrDefaultAsync(x => x.ObjectCode == oc);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.Sys_Access_Save_InvalidInput, $"Không tìm thấy RptSv Object '{oc}'.");
        db.RptSvSysObjects.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa RptSv Object '{oc}'.");
    }

    public async Task<List<MstCountry>> ListCountriesAsync(string? countryCode = null, string? keyword = null)
    {
        var q = db.MstCountries.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(countryCode)) { var c = countryCode.Trim(); q = q.Where(x => x.CountryCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword)) { var pat = MauLike(keyword); q = q.Where(x => EF.Functions.Like(x.CountryCode, pat, "\\") || EF.Functions.Like(x.CountryName, pat, "\\")); }
        return await q.OrderBy(x => x.CountryCode).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCountry? Data)> CreateCountryAsync(MstCountry model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CountryCode) || string.IsNullOrWhiteSpace(model.CountryName))
            return (false, 400, NetworkSeqRptAdminErr.Mst_Province_CheckDB_PaymentTermNotFound, "CountryCode và CountryName bắt buộc.", null);
        var cc = model.CountryCode.Trim().ToUpperInvariant();
        if (await db.MstCountries.AnyAsync(x => x.CountryCode == cc))
            return (false, 409, NetworkSeqRptAdminErr.Mst_Province_CheckDB_PaymentTermNotFound, $"Quốc gia '{cc}' đã tồn tại.", null);

        var row = new MstCountry { CountryCode = cc, CountryName = model.CountryName.Trim(), FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(), LogLUDTimeUTC = NowStr(), LogLUBy = user, IsoAlpha3 = model.IsoAlpha3?.Trim(), DialCode = model.DialCode?.Trim(), CurrencyCode = model.CurrencyCode?.Trim(), TimeZoneOffset = model.TimeZoneOffset?.Trim(), LanguageCode = model.LanguageCode?.Trim() };
        db.MstCountries.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Quốc gia '{cc}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCountry? Data)> UpdateCountryAsync(string countryCode, MstCountryUpdateReq req, string user)
    {
        var cc = countryCode?.Trim().ToUpperInvariant() ?? "";
        var item = await db.MstCountries.FirstOrDefaultAsync(x => x.CountryCode == cc);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.Mst_Province_CheckDB_PaymentTermNotFound, $"Không tìm thấy Quốc gia '{cc}'.", null);
        if (req.CountryName != null) item.CountryName = req.CountryName.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
                if (req.IsoAlpha3 != null) item.IsoAlpha3 = req.IsoAlpha3.Trim();
        if (req.DialCode != null) item.DialCode = req.DialCode.Trim();
        if (req.CurrencyCode != null) item.CurrencyCode = req.CurrencyCode.Trim();
        if (req.TimeZoneOffset != null) item.TimeZoneOffset = req.TimeZoneOffset.Trim();
        if (req.LanguageCode != null) item.LanguageCode = req.LanguageCode.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Quốc gia '{cc}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCountryAsync(string countryCode)
    {
        var cc = countryCode?.Trim().ToUpperInvariant() ?? "";
        var item = await db.MstCountries.FirstOrDefaultAsync(x => x.CountryCode == cc);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.Mst_Province_CheckDB_PaymentTermNotFound, $"Không tìm thấy Quốc gia '{cc}'.");
        db.MstCountries.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Quốc gia '{cc}'.");
    }

    public async Task<List<OsInosOrder>> ListInosOrdersAsync(string? paymentCode = null)
    {
        var q = db.OsInosOrders.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paymentCode)) { var p = paymentCode.Trim(); q = q.Where(x => x.PaymentCode == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrder? Data)> CreateInosOrderAsync(OsInosOrder model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PaymentCode))
            return (false, 400, NetworkSeqRptAdminErr.Inos_OrderService_CreateOrder, "PaymentCode bắt buộc.", null);
        var row = new OsInosOrder
        {
            SrcOrderId = model.SrcOrderId > 0 ? model.SrcOrderId : DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            DiscountCode = model.DiscountCode?.Trim(),
            TotalCost = Math.Max(0, model.TotalCost),
            PaymentCode = model.PaymentCode.Trim(),
            PaymentStatusDesc = model.PaymentStatusDesc?.Trim() ?? "Chờ thanh toán",
            Status = model.Status,
            CreateDTime = model.CreateDTime?.Trim() ?? NowStr(),
            ApproveDTime = model.ApproveDTime?.Trim(),
            CreateUserId = user,
            Remark = model.Remark?.Trim(),
            DetailListJson = model.DetailListJson
        };
        db.OsInosOrders.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đơn hàng '{row.PaymentCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosOrder? Data)> UpdateInosOrderAsync(int id, OsInosOrderUpdateReq req)
    {
        var item = await db.OsInosOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.Inos_OrderService_CreateOrder, $"Không tìm thấy đơn hàng #{id}.", null);

        if (req.DiscountCode != null) item.DiscountCode = req.DiscountCode.Trim();
        if (req.TotalCost.HasValue) item.TotalCost = Math.Max(0, req.TotalCost.Value);
        if (req.PaymentCode != null) item.PaymentCode = req.PaymentCode.Trim();
        if (req.PaymentStatusDesc != null) item.PaymentStatusDesc = req.PaymentStatusDesc.Trim();
        if (req.Status.HasValue) item.Status = req.Status.Value;
        if (req.ApproveDTime != null) item.ApproveDTime = req.ApproveDTime.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.DetailListJson != null) item.DetailListJson = req.DetailListJson; // Anti-wipe
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật đơn hàng #{id}.", item);
    }

    public async Task<List<OsInvoiceInvoiceTemp>> ListInvoiceTempsAsync(string? invoiceCode = null, string? invoiceStatus = null)
    {
        var q = db.OsInvoiceInvoiceTemps.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(invoiceCode)) { var c = invoiceCode.Trim(); q = q.Where(x => x.InvoiceCode == c); }
        if (!string.IsNullOrWhiteSpace(invoiceStatus)) { var s = invoiceStatus.Trim(); q = q.Where(x => x.InvoiceStatus == s); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTemp? Data)> CreateInvoiceTempAsync(OsInvoiceInvoiceTemp model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.InvoiceCode))
            return (false, 400, NetworkSeqRptAdminErr.Inos_OrderService_CreateOrder, "InvoiceCode bắt buộc.", null);
        var code = model.InvoiceCode.Trim();
        if (await db.OsInvoiceInvoiceTemps.AnyAsync(x => x.InvoiceCode == code))
            return (false, 409, NetworkSeqRptAdminErr.Inos_OrderService_CreateOrder, $"Hóa đơn '{code}' đã tồn tại.", null);

        var now = NowStr();
        var row = new OsInvoiceInvoiceTemp
        {
            InvoiceCode = code,
            MST = model.MST?.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            RefNo = model.RefNo?.Trim(),
            FormNo = model.FormNo?.Trim() ?? "1/001",
            Sign = model.Sign?.Trim() ?? "C26TAA",
            SourceInvoiceCode = model.SourceInvoiceCode?.Trim(),
            InvoiceAdjType = model.InvoiceAdjType?.Trim(),
            PaymentMethodCode = model.PaymentMethodCode?.Trim(),
            InvoiceType2 = model.InvoiceType2?.Trim(),
            InvoiceDateUTC = model.InvoiceDateUTC?.Trim() ?? now,
            CustomerNNTCode = model.CustomerNNTCode?.Trim(),
            CustomerNNTName = model.CustomerNNTName?.Trim(),
            CustomerNNTAddress = model.CustomerNNTAddress?.Trim(),
            CustomerNNTPhone = model.CustomerNNTPhone?.Trim(),
            CustomerNNTBankName = model.CustomerNNTBankName?.Trim(),
            CustomerNNTEmail = model.CustomerNNTEmail?.Trim(),
            CustomerNNTAccNo = model.CustomerNNTAccNo?.Trim(),
            CustomerNNTBuyerName = model.CustomerNNTBuyerName?.Trim(),
            CustomerMST = model.CustomerMST?.Trim(),
            TInvoiceCode = model.TInvoiceCode?.Trim(),
            InvoiceNo = model.InvoiceNo?.Trim(),
            EmailSend = model.EmailSend?.Trim(),
            InvoiceFileSpec = model.InvoiceFileSpec?.Trim(),
            InvoiceFilePath = model.InvoiceFilePath?.Trim(),
            InvoicePDFFilePath = model.InvoicePDFFilePath?.Trim(),
            TotalValInvoice = Math.Max(0, model.TotalValInvoice),
            TotalValVAT = Math.Max(0, model.TotalValVAT),
            TotalValPmt = Math.Max(0, model.TotalValPmt),
            CreateDTimeUTC = now,
            CreateBy = user,
            InvoiceNoDTimeUTC = model.InvoiceNoDTimeUTC?.Trim(),
            InvoiceNoBy = model.InvoiceNoBy?.Trim(),
            SignDTimeUTC = model.SignDTimeUTC?.Trim(),
            SignBy = model.SignBy?.Trim(),
            ApprDTimeUTC = model.ApprDTimeUTC?.Trim(),
            ApprBy = model.ApprBy?.Trim(),
            CancelDTimeUTC = model.CancelDTimeUTC?.Trim(),
            CancelBy = model.CancelBy?.Trim(),
            SendEmailDTimeUTC = model.SendEmailDTimeUTC?.Trim(),
            SendEmailBy = model.SendEmailBy?.Trim(),
            IssuedDTimeUTC = model.IssuedDTimeUTC?.Trim(),
            IssuedBy = model.IssuedBy?.Trim(),
            AttachedDelFilePath = model.AttachedDelFilePath?.Trim(),
            DeleteReason = model.DeleteReason?.Trim(),
            DeleteDTimeUTC = model.DeleteDTimeUTC?.Trim(),
            DeleteBy = model.DeleteBy?.Trim(),
            ChangeDTimeUTC = model.ChangeDTimeUTC?.Trim(),
            ChangeBy = model.ChangeBy?.Trim(),
            InvoiceVerifyCQTCode = model.InvoiceVerifyCQTCode?.Trim(),
            CurrencyCode = model.CurrencyCode?.Trim() ?? "VND",
            CurrencyRate = model.CurrencyRate > 0 ? model.CurrencyRate : 1m,
            ValGoodsNotTaxable = model.ValGoodsNotTaxable,
            ValGoodsNotChargeTax = model.ValGoodsNotChargeTax,
            ValGoodsVAT5 = model.ValGoodsVAT5,
            ValVAT5 = model.ValVAT5,
            ValGoodsVAT10 = model.ValGoodsVAT10,
            ValVAT10 = model.ValVAT10,
            NNTFullName = model.NNTFullName?.Trim(),
            NNTFullAdress = model.NNTFullAdress?.Trim(),
            NNTPhone = model.NNTPhone?.Trim(),
            NNTFax = model.NNTFax?.Trim(),
            NNTEmail = model.NNTEmail?.Trim(),
            NNTWebsite = model.NNTWebsite?.Trim(),
            NNTAccNo = model.NNTAccNo?.Trim(),
            NNTBankName = model.NNTBankName?.Trim(),
            LUDTimeUTC = now,
            LUBy = user,
            Remark = model.Remark?.Trim(),
            InvoiceCF1 = model.InvoiceCF1?.Trim(),
            InvoiceCF2 = model.InvoiceCF2?.Trim(),
            InvoiceCF3 = model.InvoiceCF3?.Trim(),
            InvoiceCF4 = model.InvoiceCF4?.Trim(),
            InvoiceCF5 = model.InvoiceCF5?.Trim(),
            InvoiceCF6 = model.InvoiceCF6?.Trim(),
            InvoiceCF7 = model.InvoiceCF7?.Trim(),
            InvoiceCF8 = model.InvoiceCF8?.Trim(),
            InvoiceCF9 = model.InvoiceCF9?.Trim(),
            InvoiceCF10 = model.InvoiceCF10?.Trim(),
            InvoiceStatus = string.IsNullOrWhiteSpace(model.InvoiceStatus) ? "PENDING" : model.InvoiceStatus.Trim(),
            FlagChange = model.FlagChange?.Trim(),
            FlagPushOutSite = model.FlagPushOutSite?.Trim(),
            FlagDeleteOutSite = model.FlagDeleteOutSite?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user,
            OS_DMS_RefNo = model.OS_DMS_RefNo?.Trim(),
            OS_DMS_RefID = model.OS_DMS_RefID?.Trim(),
            SignStatus = model.SignStatus?.Trim() ?? "UNSIGNED",
            mpm_PaymentMethodCode = model.mpm_PaymentMethodCode?.Trim(),
            mpm_PaymentMethodName = model.mpm_PaymentMethodName?.Trim(),
            NNTContactName = model.NNTContactName?.Trim(),
            NNTProvinceCode = model.NNTProvinceCode?.Trim(),
            NNTProvinceName = model.NNTProvinceName?.Trim()
        };
        db.OsInvoiceInvoiceTemps.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo hóa đơn '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInvoiceInvoiceTemp? Data)> UpdateInvoiceTempAsync(string invoiceCode, OsInvoiceTempUpdateReq req, string user)
    {
        var code = invoiceCode?.Trim() ?? "";
        var item = await db.OsInvoiceInvoiceTemps.FirstOrDefaultAsync(x => x.InvoiceCode == code);
        if (item == null) return (false, 404, NetworkSeqRptAdminErr.Inos_OrderService_CreateOrder, $"Không tìm thấy hóa đơn '{code}'.", null);

        if (req.MST != null) item.MST = req.MST.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.RefNo != null) item.RefNo = req.RefNo.Trim();
        if (req.FormNo != null) item.FormNo = req.FormNo.Trim();
        if (req.Sign != null) item.Sign = req.Sign.Trim();
        if (req.SourceInvoiceCode != null) item.SourceInvoiceCode = req.SourceInvoiceCode.Trim();
        if (req.InvoiceAdjType != null) item.InvoiceAdjType = req.InvoiceAdjType.Trim();
        if (req.PaymentMethodCode != null) item.PaymentMethodCode = req.PaymentMethodCode.Trim();
        if (req.InvoiceType2 != null) item.InvoiceType2 = req.InvoiceType2.Trim();
        if (req.InvoiceDateUTC != null) item.InvoiceDateUTC = req.InvoiceDateUTC.Trim();
        if (req.CustomerNNTCode != null) item.CustomerNNTCode = req.CustomerNNTCode.Trim();
        if (req.CustomerNNTName != null) item.CustomerNNTName = req.CustomerNNTName.Trim();
        if (req.CustomerNNTAddress != null) item.CustomerNNTAddress = req.CustomerNNTAddress.Trim();
        if (req.CustomerNNTPhone != null) item.CustomerNNTPhone = req.CustomerNNTPhone.Trim();
        if (req.CustomerNNTBankName != null) item.CustomerNNTBankName = req.CustomerNNTBankName.Trim();
        if (req.CustomerNNTEmail != null) item.CustomerNNTEmail = req.CustomerNNTEmail.Trim();
        if (req.CustomerNNTAccNo != null) item.CustomerNNTAccNo = req.CustomerNNTAccNo.Trim();
        if (req.CustomerNNTBuyerName != null) item.CustomerNNTBuyerName = req.CustomerNNTBuyerName.Trim();
        if (req.CustomerMST != null) item.CustomerMST = req.CustomerMST.Trim();
        if (req.TInvoiceCode != null) item.TInvoiceCode = req.TInvoiceCode.Trim();
        if (req.InvoiceNo != null) item.InvoiceNo = req.InvoiceNo.Trim();
        if (req.EmailSend != null) item.EmailSend = req.EmailSend.Trim();
        if (req.InvoiceFileSpec != null) item.InvoiceFileSpec = req.InvoiceFileSpec.Trim();
        if (req.InvoiceFilePath != null) item.InvoiceFilePath = req.InvoiceFilePath.Trim();
        if (req.InvoicePDFFilePath != null) item.InvoicePDFFilePath = req.InvoicePDFFilePath.Trim();
        if (req.TotalValInvoice.HasValue) item.TotalValInvoice = Math.Max(0, req.TotalValInvoice.Value);
        if (req.TotalValVAT.HasValue) item.TotalValVAT = Math.Max(0, req.TotalValVAT.Value);
        if (req.TotalValPmt.HasValue) item.TotalValPmt = Math.Max(0, req.TotalValPmt.Value);
        if (req.InvoiceNoDTimeUTC != null) item.InvoiceNoDTimeUTC = req.InvoiceNoDTimeUTC.Trim();
        if (req.InvoiceNoBy != null) item.InvoiceNoBy = req.InvoiceNoBy.Trim();
        if (req.SignDTimeUTC != null) item.SignDTimeUTC = req.SignDTimeUTC.Trim();
        if (req.SignBy != null) item.SignBy = req.SignBy.Trim();
        if (req.ApprDTimeUTC != null) item.ApprDTimeUTC = req.ApprDTimeUTC.Trim();
        if (req.ApprBy != null) item.ApprBy = req.ApprBy.Trim();
        if (req.CancelDTimeUTC != null) item.CancelDTimeUTC = req.CancelDTimeUTC.Trim();
        if (req.CancelBy != null) item.CancelBy = req.CancelBy.Trim();
        if (req.SendEmailDTimeUTC != null) item.SendEmailDTimeUTC = req.SendEmailDTimeUTC.Trim();
        if (req.SendEmailBy != null) item.SendEmailBy = req.SendEmailBy.Trim();
        if (req.IssuedDTimeUTC != null) item.IssuedDTimeUTC = req.IssuedDTimeUTC.Trim();
        if (req.IssuedBy != null) item.IssuedBy = req.IssuedBy.Trim();
        if (req.AttachedDelFilePath != null) item.AttachedDelFilePath = req.AttachedDelFilePath.Trim();
        if (req.DeleteReason != null) item.DeleteReason = req.DeleteReason.Trim();
        if (req.DeleteDTimeUTC != null) item.DeleteDTimeUTC = req.DeleteDTimeUTC.Trim();
        if (req.DeleteBy != null) item.DeleteBy = req.DeleteBy.Trim();
        if (req.ChangeDTimeUTC != null) item.ChangeDTimeUTC = req.ChangeDTimeUTC.Trim();
        if (req.ChangeBy != null) item.ChangeBy = req.ChangeBy.Trim();
        if (req.InvoiceVerifyCQTCode != null) item.InvoiceVerifyCQTCode = req.InvoiceVerifyCQTCode.Trim();
        if (req.CurrencyCode != null) item.CurrencyCode = req.CurrencyCode.Trim();
        if (req.CurrencyRate.HasValue) item.CurrencyRate = req.CurrencyRate.Value;
        if (req.ValGoodsNotTaxable.HasValue) item.ValGoodsNotTaxable = req.ValGoodsNotTaxable.Value;
        if (req.ValGoodsNotChargeTax.HasValue) item.ValGoodsNotChargeTax = req.ValGoodsNotChargeTax.Value;
        if (req.ValGoodsVAT5.HasValue) item.ValGoodsVAT5 = req.ValGoodsVAT5.Value;
        if (req.ValVAT5.HasValue) item.ValVAT5 = req.ValVAT5.Value;
        if (req.ValGoodsVAT10.HasValue) item.ValGoodsVAT10 = req.ValGoodsVAT10.Value;
        if (req.ValVAT10.HasValue) item.ValVAT10 = req.ValVAT10.Value;
        if (req.NNTFullName != null) item.NNTFullName = req.NNTFullName.Trim();
        if (req.NNTFullAdress != null) item.NNTFullAdress = req.NNTFullAdress.Trim();
        if (req.NNTPhone != null) item.NNTPhone = req.NNTPhone.Trim();
        if (req.NNTFax != null) item.NNTFax = req.NNTFax.Trim();
        if (req.NNTEmail != null) item.NNTEmail = req.NNTEmail.Trim();
        if (req.NNTWebsite != null) item.NNTWebsite = req.NNTWebsite.Trim();
        if (req.NNTAccNo != null) item.NNTAccNo = req.NNTAccNo.Trim();
        if (req.NNTBankName != null) item.NNTBankName = req.NNTBankName.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.InvoiceCF1 != null) item.InvoiceCF1 = req.InvoiceCF1.Trim();
        if (req.InvoiceCF2 != null) item.InvoiceCF2 = req.InvoiceCF2.Trim();
        if (req.InvoiceCF3 != null) item.InvoiceCF3 = req.InvoiceCF3.Trim();
        if (req.InvoiceCF4 != null) item.InvoiceCF4 = req.InvoiceCF4.Trim();
        if (req.InvoiceCF5 != null) item.InvoiceCF5 = req.InvoiceCF5.Trim();
        if (req.InvoiceCF6 != null) item.InvoiceCF6 = req.InvoiceCF6.Trim();
        if (req.InvoiceCF7 != null) item.InvoiceCF7 = req.InvoiceCF7.Trim();
        if (req.InvoiceCF8 != null) item.InvoiceCF8 = req.InvoiceCF8.Trim();
        if (req.InvoiceCF9 != null) item.InvoiceCF9 = req.InvoiceCF9.Trim();
        if (req.InvoiceCF10 != null) item.InvoiceCF10 = req.InvoiceCF10.Trim();
        if (req.InvoiceStatus != null) item.InvoiceStatus = req.InvoiceStatus.Trim();
        if (req.FlagChange != null) item.FlagChange = req.FlagChange.Trim();
        if (req.FlagPushOutSite != null) item.FlagPushOutSite = req.FlagPushOutSite.Trim();
        if (req.FlagDeleteOutSite != null) item.FlagDeleteOutSite = req.FlagDeleteOutSite.Trim();
        if (req.OS_DMS_RefNo != null) item.OS_DMS_RefNo = req.OS_DMS_RefNo.Trim();
        if (req.OS_DMS_RefID != null) item.OS_DMS_RefID = req.OS_DMS_RefID.Trim();
        if (req.SignStatus != null) item.SignStatus = req.SignStatus.Trim();
        if (req.mpm_PaymentMethodCode != null) item.mpm_PaymentMethodCode = req.mpm_PaymentMethodCode.Trim();
        if (req.mpm_PaymentMethodName != null) item.mpm_PaymentMethodName = req.mpm_PaymentMethodName.Trim();
        if (req.NNTContactName != null) item.NNTContactName = req.NNTContactName.Trim();
        if (req.NNTProvinceCode != null) item.NNTProvinceCode = req.NNTProvinceCode.Trim();
        if (req.NNTProvinceName != null) item.NNTProvinceName = req.NNTProvinceName.Trim();
        item.LUDTimeUTC = NowStr();
        item.LUBy = user;
        item.LogLUDTimeUTC = item.LUDTimeUTC;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật hóa đơn '{code}'.", item);
    }
}
