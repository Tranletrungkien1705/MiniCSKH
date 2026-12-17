using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstCustomerNntUpdateReq(
    string? MST = null,
    string? NetworkID = null,
    string? AccCenterCode = null,
    string? CustomerNNTName = null,
    string? CustomerNNTType = null,
    string? CustomerNNTAddress = null,
    string? CustomerNNTEmail = null,
    string? CustomerNNTPhone = null,
    string? CustomerNNTFax = null,
    string? ContactName = null,
    string? ContactPhone = null,
    string? ContactEmail = null,
    string? CustomerNNTDOB = null,
    string? ProvinceCode = null,
    string? DistrictCode = null,
    string? AccNo = null,
    string? BankName = null,
    string? GovIDType = null,
    string? GovID = null,
    string? Remark = null,
    string? FlagActive = null,
    string? mp_ProvinceName = null,
    string? CustomerMST = null);

public record MdMetaColumnUpdateReq(string? ColCode = null, string? ColDataType = null, string? ColCaption = null, string? NetworkID = null);

public interface ICustomerContactExtService
{
    Task<List<MstCustomerPhone>> ListPhonesAsync(string? customerCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerPhone? Data)> AddPhoneAsync(MstCustomerPhone model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePhoneAsync(int id);

    Task<List<MstCustomerEmail>> ListEmailsAsync(string? customerCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerEmail? Data)> AddEmailAsync(MstCustomerEmail model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteEmailAsync(int id);

    Task<List<MstCustomerGovId>> ListGovIdsAsync(string? customerCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGovId? Data)> AddGovIdAsync(MstCustomerGovId model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGovIdAsync(int id);

    Task<List<MstCustomerGroupImage>> ListGroupImagesAsync(string? grpCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGroupImage? Data)> AddGroupImageAsync(MstCustomerGroupImage model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupImageAsync(int id);

    Task<(List<MstCustomerNnt> Items, int Total, int Page, int PageSize)> SearchCustomerNntsAsync(string? code = null, string? keyword = null, int page = 1, int pageSize = 20);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNnt? Data)> CreateCustomerNntAsync(MstCustomerNnt model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNnt? Data)> UpdateCustomerNntAsync(string code, MstCustomerNntUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomerNntAsync(string code);

    Task<List<CustomerDynamicField>> ListDynamicFieldsAsync(string? srcOrgId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CustomerDynamicField? Data)> UpsertDynamicFieldAsync(CustomerDynamicField model, string user);

    Task<List<CustomerSales>> ListCustomerSalesAsync(string? month = null, string? customerCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CustomerSales? Data)> CreateCustomerSalesAsync(CustomerSales model, string user);

    Task<List<MdMetaColumn>> ListMdMetaColumnsAsync(string? colCodeSys = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColumn? Data)> CreateMdMetaColumnAsync(MdMetaColumn model);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColumn? Data)> UpdateMdMetaColumnAsync(string colCodeSys, MdMetaColumnUpdateReq req);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMdMetaColumnAsync(string colCodeSys);
}

public class CustomerContactExtService(AppDbContext db) : ICustomerContactExtService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstCustomerPhone>> ListPhonesAsync(string? customerCodeSys = null)
    {
        var q = db.MstCustomerPhones.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerPhone? Data)> AddPhoneAsync(MstCustomerPhone model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.CtmPhoneNo))
            return (false, 400, CustomerContactExtErr.Cpn_Campaign_Import_InvalidCustomerPhoneNo1, "CustomerCodeSys và CtmPhoneNo bắt buộc.", null);
        var row = new MstCustomerPhone
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys.Trim(),
            CtmPhoneNo = model.CtmPhoneNo.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            FlagDefault = model.FlagDefault == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerPhones.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm SĐT '{row.CtmPhoneNo}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeletePhoneAsync(int id)
    {
        var item = await db.MstCustomerPhones.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerContactExtErr.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound, $"Không tìm thấy SĐT #{id}.");
        db.MstCustomerPhones.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa SĐT #{id}.");
    }

    public async Task<List<MstCustomerEmail>> ListEmailsAsync(string? customerCodeSys = null)
    {
        var q = db.MstCustomerEmails.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerEmail? Data)> AddEmailAsync(MstCustomerEmail model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.CtmEmail))
            return (false, 400, CustomerContactExtErr.Mst_CustomerNNT_Create_InvalidContactEmail, "CustomerCodeSys và CtmEmail bắt buộc.", null);
        var row = new MstCustomerEmail
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys.Trim(),
            CtmEmail = model.CtmEmail.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            FlagDefault = model.FlagDefault == "1" ? "1" : "0",
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerEmails.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm Email '{row.CtmEmail}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteEmailAsync(int id)
    {
        var item = await db.MstCustomerEmails.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerContactExtErr.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound, $"Không tìm thấy Email #{id}.");
        db.MstCustomerEmails.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Email #{id}.");
    }

    public async Task<List<MstCustomerGovId>> ListGovIdsAsync(string? customerCodeSys = null)
    {
        var q = db.MstCustomerGovIds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGovId? Data)> AddGovIdAsync(MstCustomerGovId model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.GovID))
            return (false, 400, CustomerContactExtErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerCodeSys và GovID bắt buộc.", null);
        var row = new MstCustomerGovId
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = model.CustomerCodeSys.Trim(),
            GovIDType = string.IsNullOrWhiteSpace(model.GovIDType) ? "CCCD" : model.GovIDType.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            GovID = model.GovID.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerGovIds.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm giấy tờ '{row.GovID}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGovIdAsync(int id)
    {
        var item = await db.MstCustomerGovIds.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerContactExtErr.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound, $"Không tìm thấy giấy tờ #{id}.");
        db.MstCustomerGovIds.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa giấy tờ #{id}.");
    }

    public async Task<List<MstCustomerGroupImage>> ListGroupImagesAsync(string? grpCode = null)
    {
        var q = db.MstCustomerGroupImages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(grpCode)) { var g = grpCode.Trim(); q = q.Where(x => x.CustomerGrpCode == g); }
        return await q.OrderBy(x => x.Idx).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerGroupImage? Data)> AddGroupImageAsync(MstCustomerGroupImage model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerGrpCode))
            return (false, 400, CustomerContactExtErr.Mst_CustomerGroup_Create_InvalidInput, "CustomerGrpCode bắt buộc.", null);
        var row = new MstCustomerGroupImage
        {
            AutoID = model.AutoID > 0 ? model.AutoID : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Idx = model.Idx > 0 ? model.Idx : 1,
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerGrpCode = model.CustomerGrpCode.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ImagePath = model.ImagePath?.Trim(),
            ImageName = model.ImageName?.Trim(),
            ImageDesc = model.ImageDesc?.Trim(),
            FlagPrimaryImage = model.FlagPrimaryImage == "1" ? "1" : "0",
            ImageSpec = model.ImageSpec?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerGroupImages.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm ảnh nhóm '{row.CustomerGrpCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteGroupImageAsync(int id)
    {
        var item = await db.MstCustomerGroupImages.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CustomerContactExtErr.Mst_CustomerGroup_CheckDB_CustomerGroupNotFound, $"Không tìm thấy ảnh #{id}.");
        db.MstCustomerGroupImages.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa ảnh #{id}.");
    }

    public async Task<(List<MstCustomerNnt> Items, int Total, int Page, int PageSize)> SearchCustomerNntsAsync(string? code = null, string? keyword = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstCustomerNnts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code)) { var c = code.Trim(); q = q.Where(x => x.CustomerNNTCode == c); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.CustomerNNTCode, pat, "\\") || EF.Functions.Like(x.CustomerNNTName, pat, "\\") || (x.MST != null && EF.Functions.Like(x.MST, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CustomerNNTCode).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNnt? Data)> CreateCustomerNntAsync(MstCustomerNnt model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerNNTCode))
            return (false, 400, CustomerContactExtErr.Mst_CustomerNNT_Create_InvalidCustomerNNTCode, "CustomerNNTCode bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.CustomerNNTName))
            return (false, 400, CustomerContactExtErr.Mst_CustomerNNT_Create_InvalidCustomerNNTName, "CustomerNNTName bắt buộc.", null);
        var code = model.CustomerNNTCode.Trim();
        if (await db.MstCustomerNnts.AnyAsync(x => x.CustomerNNTCode == code))
            return (false, 409, CustomerContactExtErr.Mst_CustomerNNT_CheckDB_CustomerNNTExist, $"Khách hàng NNT '{code}' đã tồn tại.", null);

        var row = new MstCustomerNnt
        {
            CustomerNNTCode = code,
            MST = model.MST?.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            AccCenterCode = model.AccCenterCode?.Trim(),
            CustomerNNTName = model.CustomerNNTName.Trim(),
            CustomerNNTType = model.CustomerNNTType?.Trim() ?? "ENTERPRISE",
            CustomerNNTAddress = model.CustomerNNTAddress?.Trim(),
            CustomerNNTEmail = model.CustomerNNTEmail?.Trim(),
            CustomerNNTPhone = model.CustomerNNTPhone?.Trim(),
            CustomerNNTFax = model.CustomerNNTFax?.Trim(),
            ContactName = model.ContactName?.Trim(),
            ContactPhone = model.ContactPhone?.Trim(),
            ContactEmail = model.ContactEmail?.Trim(),
            CustomerNNTDOB = model.CustomerNNTDOB?.Trim(),
            ProvinceCode = model.ProvinceCode?.Trim(),
            DistrictCode = model.DistrictCode?.Trim(),
            AccNo = model.AccNo?.Trim(),
            BankName = model.BankName?.Trim(),
            GovIDType = model.GovIDType?.Trim(),
            GovID = model.GovID?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            mp_ProvinceName = model.mp_ProvinceName?.Trim(),
            CustomerMST = model.CustomerMST?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstCustomerNnts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo Khách hàng NNT '{code}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerNnt? Data)> UpdateCustomerNntAsync(string code, MstCustomerNntUpdateReq req, string user)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstCustomerNnts.FirstOrDefaultAsync(x => x.CustomerNNTCode == c);
        if (item == null) return (false, 404, CustomerContactExtErr.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound, $"Không tìm thấy Khách hàng NNT '{c}'.", null);

        if (req.MST != null) item.MST = req.MST.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.AccCenterCode != null) item.AccCenterCode = req.AccCenterCode.Trim();
        if (req.CustomerNNTName != null) item.CustomerNNTName = req.CustomerNNTName.Trim();
        if (req.CustomerNNTType != null) item.CustomerNNTType = req.CustomerNNTType.Trim();
        if (req.CustomerNNTAddress != null) item.CustomerNNTAddress = req.CustomerNNTAddress.Trim();
        if (req.CustomerNNTEmail != null) item.CustomerNNTEmail = req.CustomerNNTEmail.Trim();
        if (req.CustomerNNTPhone != null) item.CustomerNNTPhone = req.CustomerNNTPhone.Trim();
        if (req.CustomerNNTFax != null) item.CustomerNNTFax = req.CustomerNNTFax.Trim();
        if (req.ContactName != null) item.ContactName = req.ContactName.Trim();
        if (req.ContactPhone != null) item.ContactPhone = req.ContactPhone.Trim();
        if (req.ContactEmail != null) item.ContactEmail = req.ContactEmail.Trim();
        if (req.CustomerNNTDOB != null) item.CustomerNNTDOB = req.CustomerNNTDOB.Trim();
        if (req.ProvinceCode != null) item.ProvinceCode = req.ProvinceCode.Trim();
        if (req.DistrictCode != null) item.DistrictCode = req.DistrictCode.Trim();
        if (req.AccNo != null) item.AccNo = req.AccNo.Trim();
        if (req.BankName != null) item.BankName = req.BankName.Trim();
        if (req.GovIDType != null) item.GovIDType = req.GovIDType.Trim();
        if (req.GovID != null) item.GovID = req.GovID.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive is "0" or "1") item.FlagActive = req.FlagActive;
        if (req.mp_ProvinceName != null) item.mp_ProvinceName = req.mp_ProvinceName.Trim();
        if (req.CustomerMST != null) item.CustomerMST = req.CustomerMST.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật Khách hàng NNT '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomerNntAsync(string code)
    {
        var c = code?.Trim() ?? "";
        var item = await db.MstCustomerNnts.FirstOrDefaultAsync(x => x.CustomerNNTCode == c);
        if (item == null) return (false, 404, CustomerContactExtErr.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound, $"Không tìm thấy Khách hàng NNT '{c}'.");
        db.MstCustomerNnts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa Khách hàng NNT '{c}'.");
    }

    public async Task<List<CustomerDynamicField>> ListDynamicFieldsAsync(string? srcOrgId = null)
    {
        var q = db.CustomerDynamicFields.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        return await q.OrderBy(x => x.SrcOrgID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CustomerDynamicField? Data)> UpsertDynamicFieldAsync(CustomerDynamicField model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID))
            return (false, 400, CustomerContactExtErr.Mst_CustomerGroup_Create_InvalidInput, "SrcOrgID bắt buộc.", null);
        var org = model.SrcOrgID.Trim();
        var item = await db.CustomerDynamicFields.FirstOrDefaultAsync(x => x.SrcOrgID == org);
        var now = NowStr();
        if (item == null)
        {
            item = new CustomerDynamicField
            {
                SrcOrgID = org,
                NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
                Detail = model.Detail,
                FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = user,
                FieldCode = model.FieldCode?.Trim(),
                FieldCaption = model.FieldCaption?.Trim(),
                FieldDataType = model.FieldDataType?.Trim(),
                FieldGroup = model.FieldGroup?.Trim(),
                IsRequired = model.IsRequired,
                OrderIdx = model.OrderIdx
            };
            db.CustomerDynamicFields.Add(item);
        }
        else
        {
            if (model.Detail != null) item.Detail = model.Detail; // Anti-wipe
            if (model.FlagActive is "0" or "1") item.FlagActive = model.FlagActive;
            item.LogLUDTimeUTC = now;
            item.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã lưu trường động KH '{org}'.", item);
    }

    public async Task<List<CustomerSales>> ListCustomerSalesAsync(string? month = null, string? customerCodeSys = null)
    {
        var q = db.CustomerSaleses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(month)) { var m = month.Trim(); q = q.Where(x => x.Month == m); }
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var c = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == c); }
        return await q.OrderByDescending(x => x.Month).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CustomerSales? Data)> CreateCustomerSalesAsync(CustomerSales model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Month) || string.IsNullOrWhiteSpace(model.CustomerCodeSys))
            return (false, 400, CustomerContactExtErr.Mst_CustomerGroup_Create_InvalidInput, "Month và CustomerCodeSys bắt buộc.", null);
        model.Id = 0;
        model.Month = model.Month.Trim();
        model.CustomerCodeSys = model.CustomerCodeSys.Trim();
        model.SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim();
        model.LUDTime = NowStr();
        model.LUBy = user;
        model.LogLUDateTime = model.LUDTime;
        model.LogLUBy = user;
        db.CustomerSaleses.Add(model);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi doanh số KH '{model.CustomerCodeSys}' tháng {model.Month}.", model);
    }

    public async Task<List<MdMetaColumn>> ListMdMetaColumnsAsync(string? colCodeSys = null)
    {
        var q = db.MdMetaColumns.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(colCodeSys)) { var c = colCodeSys.Trim(); q = q.Where(x => x.ColCodeSys == c); }
        return await q.OrderBy(x => x.ColCodeSys).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColumn? Data)> CreateMdMetaColumnAsync(MdMetaColumn model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.ColCodeSys))
            return (false, 400, CustomerContactExtErr.ET_MetaColumn_Create_InvalidInput, "ColCodeSys bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.ColCaption))
            return (false, 400, CustomerContactExtErr.ET_MetaColumn_Update_InvalidColCaption, "ColCaption bắt buộc.", null);
        var codeSys = model.ColCodeSys.Trim();
        if (await db.MdMetaColumns.AnyAsync(x => x.ColCodeSys == codeSys))
            return (false, 409, CustomerContactExtErr.ET_MetaColumn_CheckDB_MetaColumnExist, $"MD_MetaColumn '{codeSys}' đã tồn tại.", null);
        var row = new MdMetaColumn
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            ColCodeSys = codeSys,
            ColCode = string.IsNullOrWhiteSpace(model.ColCode) ? codeSys : model.ColCode.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(model.NetworkID) ? "NW_DEFAULT" : model.NetworkID.Trim(),
            ColDataType = string.IsNullOrWhiteSpace(model.ColDataType) ? "TEXT" : model.ColDataType.Trim(),
            ColCaption = model.ColCaption.Trim()
        };
        db.MdMetaColumns.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo MD_MetaColumn '{codeSys}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MdMetaColumn? Data)> UpdateMdMetaColumnAsync(string colCodeSys, MdMetaColumnUpdateReq req)
    {
        var c = colCodeSys?.Trim() ?? "";
        var item = await db.MdMetaColumns.FirstOrDefaultAsync(x => x.ColCodeSys == c);
        if (item == null) return (false, 404, CustomerContactExtErr.ET_MetaColumn_CheckDB_MetaColumnNotFound, $"Không tìm thấy MD_MetaColumn '{c}'.", null);
        if (req.ColCode != null) item.ColCode = req.ColCode.Trim();
        if (req.ColDataType != null) item.ColDataType = req.ColDataType.Trim();
        if (req.ColCaption != null) item.ColCaption = req.ColCaption.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật MD_MetaColumn '{c}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteMdMetaColumnAsync(string colCodeSys)
    {
        var c = colCodeSys?.Trim() ?? "";
        var item = await db.MdMetaColumns.FirstOrDefaultAsync(x => x.ColCodeSys == c);
        if (item == null) return (false, 404, CustomerContactExtErr.ET_MetaColumn_CheckDB_MetaColumnNotFound, $"Không tìm thấy MD_MetaColumn '{c}'.");
        db.MdMetaColumns.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa MD_MetaColumn '{c}'.");
    }
}
