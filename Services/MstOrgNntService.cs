using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstNntPage(List<MstNnt> Items, int Total, int Page, int PageSize);
public record MstOrgUpdateReq(string? OrgParent = null, string? OrgBUCode = null, string? OrgLevel = null, string? MST = null, string? mnnt_NNTFullName = null, string? Remark = null, string? FlagActive = null, string? OrgBUPattern = null, string? NetworkID = null);
public record MstNntUpdateReq(string? NNTFullName = null, string? NNTShortName = null, string? NNTType = null, string? ProvinceCode = null, string? DistrictCode = null, string? NNTAddress = null, string? NNTPhone = null, string? ContactName = null, string? ContactEmail = null, string? FlagActive = null, string? Remark = null, string? NetworkID = null, string? MSTParent = null, string? MSTBUCode = null, string? MSTBUPattern = null, string? MSTLevel = null, string? DLCode = null, string? NNTMobile = null, string? NNTFax = null, string? PresentBy = null, string? BusinessRegNo = null, string? NNTPosition = null, string? PresentIDNo = null, string? PresentIDType = null, string? GovTaxID = null, string? ContactPhone = null, string? Website = null, string? BizType = null, string? BizFieldCode = null, string? BizSizeCode = null, string? CANumber = null, string? CAOrg = null, string? CAEffDTimeUTCStart = null, string? CAEffDTimeUTCEnd = null, string? PackageCode = null, string? AccNo = null, string? AccHolder = null, string? BankName = null, string? TCTStatus = null, string? RegisterStatus = null, string? DealerType = null);

public interface IMstOrgNntService
{
    Task<List<MstOrg>> SearchOrgsAsync(string? orgId = null, string? flagActive = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOrg? Data)> CreateOrgAsync(MstOrg model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOrg? Data)> UpdateOrgAsync(string orgId, MstOrgUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgAsync(string orgId);

    Task<MstNntPage> SearchNntsAsync(string? mst = null, string? name = null, string? nntType = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstNnt?> GetNntAsync(string mst);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstNnt? Data)> CreateNntAsync(MstNnt model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstNnt? Data)> UpdateNntAsync(string mst, MstNntUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteNntAsync(string mst);

    Task<List<MstNntType>> ListNntTypesAsync();
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstNntType? Data)> CreateNntTypeAsync(MstNntType model, string user);
}

public class MstOrgNntService(AppDbContext db) : IMstOrgNntService
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<MstOrg>> SearchOrgsAsync(string? orgId = null, string? flagActive = null)
    {
        var q = db.MstOrgs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(orgId)) { var o = orgId.Trim(); q = q.Where(x => x.OrgID == o); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.OrgID).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOrg? Data)> CreateOrgAsync(MstOrg model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.OrgID))
            return (false, 400, MstOrgNntErr.Mst_NNT_Create_InvalidInput, "OrgID không được để trống.", null);
        var id = model.OrgID.Trim();
        if (await db.MstOrgs.AnyAsync(x => x.OrgID == id))
            return (false, 409, MstOrgNntErr.Mst_NNT_Create_InvalidInput, $"Tổ chức '{id}' đã tồn tại.", null);

        var row = new MstOrg
        {
            OrgID = id,
            NetworkID = model.NetworkID?.Trim(),
            OrgParent = model.OrgParent?.Trim(),
            OrgBUCode = model.OrgBUCode?.Trim() ?? id,
            OrgBUPattern = model.OrgBUPattern?.Trim(),
            OrgLevel = model.OrgLevel?.Trim() ?? "1",
            MST = model.MST?.Trim(),
            mnnt_NNTFullName = model.mnnt_NNTFullName?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.MstOrgs.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo tổ chức '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstOrg? Data)> UpdateOrgAsync(string orgId, MstOrgUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(orgId)) return (false, 400, MstOrgNntErr.Mst_NNT_Update_InvalidInput, "Thiếu OrgID.", null);
        var id = orgId.Trim();
        var item = await db.MstOrgs.FirstOrDefaultAsync(x => x.OrgID == id);
        if (item == null) return (false, 404, MstOrgNntErr.Mst_NNT_Update_InvalidInput, $"Không tìm thấy tổ chức '{id}'.", null);
        if (req.OrgParent != null) item.OrgParent = string.IsNullOrWhiteSpace(req.OrgParent) ? null : req.OrgParent.Trim();
        if (req.OrgBUCode != null) item.OrgBUCode = string.IsNullOrWhiteSpace(req.OrgBUCode) ? null : req.OrgBUCode.Trim();
        if (req.OrgBUPattern != null) item.OrgBUPattern = string.IsNullOrWhiteSpace(req.OrgBUPattern) ? null : req.OrgBUPattern.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.OrgLevel != null) item.OrgLevel = string.IsNullOrWhiteSpace(req.OrgLevel) ? null : req.OrgLevel.Trim();
        if (req.MST != null) item.MST = string.IsNullOrWhiteSpace(req.MST) ? null : req.MST.Trim();
        if (req.mnnt_NNTFullName != null) item.mnnt_NNTFullName = string.IsNullOrWhiteSpace(req.mnnt_NNTFullName) ? null : req.mnnt_NNTFullName.Trim();
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật tổ chức '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteOrgAsync(string orgId)
    {
        if (string.IsNullOrWhiteSpace(orgId)) return (false, 400, MstOrgNntErr.Mst_NNT_Update_InvalidInput, "Thiếu OrgID.");
        var id = orgId.Trim();
        var item = await db.MstOrgs.FirstOrDefaultAsync(x => x.OrgID == id);
        if (item == null) return (false, 404, MstOrgNntErr.Mst_NNT_Update_InvalidInput, $"Không tìm thấy tổ chức '{id}'.");
        db.MstOrgs.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa tổ chức '{id}'.");
    }

    public async Task<MstNntPage> SearchNntsAsync(string? mst = null, string? name = null, string? nntType = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstNnts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); q = q.Where(x => x.MST == m); }
        if (!string.IsNullOrWhiteSpace(name))
        {
            var pat = MauLike(name);
            q = q.Where(x => EF.Functions.Like(x.NNTFullName, pat) || (x.NNTShortName != null && EF.Functions.Like(x.NNTShortName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(nntType)) { var nt = nntType.Trim(); q = q.Where(x => x.NNTType == nt); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<MstNnt?> GetNntAsync(string mst)
    {
        if (string.IsNullOrWhiteSpace(mst)) return Task.FromResult<MstNnt?>(null);
        var m = mst.Trim();
        return db.MstNnts.FirstOrDefaultAsync(x => x.MST == m);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstNnt? Data)> CreateNntAsync(MstNnt model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.MST) || string.IsNullOrWhiteSpace(model.NNTFullName))
            return (false, 400, MstOrgNntErr.Mst_NNT_Create_InvalidInput, "Mã số thuế (MST) và Tên đơn vị (NNTFullName) không được trống.", null);
        var mst = model.MST.Trim();
        if (await db.MstNnts.AnyAsync(x => x.MST == mst))
            return (false, 409, MstOrgNntErr.Mst_NNT_Create_InvalidInput, $"MST '{mst}' đã tồn tại.", null);

        var row = new MstNnt
        {
            MST = mst,
            NNTFullName = model.NNTFullName.Trim(),
            NNTShortName = model.NNTShortName?.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            MSTParent = model.MSTParent?.Trim(),
            MSTBUCode = model.MSTBUCode?.Trim() ?? mst,
            MSTBUPattern = model.MSTBUPattern?.Trim(),
            MSTLevel = model.MSTLevel?.Trim() ?? "1",
            ProvinceCode = model.ProvinceCode?.Trim(),
            DistrictCode = model.DistrictCode?.Trim(),
            NNTType = model.NNTType?.Trim() ?? "DN",
            DLCode = model.DLCode?.Trim(),
            NNTAddress = model.NNTAddress?.Trim(),
            NNTMobile = model.NNTMobile?.Trim(),
            NNTPhone = model.NNTPhone?.Trim(),
            NNTFax = model.NNTFax?.Trim(),
            PresentBy = model.PresentBy?.Trim(),
            BusinessRegNo = model.BusinessRegNo?.Trim(),
            NNTPosition = model.NNTPosition?.Trim(),
            PresentIDNo = model.PresentIDNo?.Trim(),
            PresentIDType = model.PresentIDType?.Trim(),
            GovTaxID = model.GovTaxID?.Trim(),
            ContactName = model.ContactName?.Trim(),
            ContactPhone = model.ContactPhone?.Trim(),
            ContactEmail = model.ContactEmail?.Trim(),
            Website = model.Website?.Trim(),
            BizType = model.BizType?.Trim(),
            BizFieldCode = model.BizFieldCode?.Trim(),
            BizSizeCode = model.BizSizeCode?.Trim(),
            CANumber = model.CANumber?.Trim(),
            CAOrg = model.CAOrg?.Trim(),
            CAEffDTimeUTCStart = model.CAEffDTimeUTCStart?.Trim(),
            CAEffDTimeUTCEnd = model.CAEffDTimeUTCEnd?.Trim(),
            PackageCode = model.PackageCode?.Trim(),
            AccNo = model.AccNo?.Trim(),
            AccHolder = model.AccHolder?.Trim(),
            BankName = model.BankName?.Trim(),
            FlagActive = model.FlagActive == "0" ? "0" : "1",
            TCTStatus = model.TCTStatus?.Trim(),
            RegisterStatus = model.RegisterStatus?.Trim(),
            CreatedDate = string.IsNullOrWhiteSpace(model.CreatedDate) ? NowStr() : model.CreatedDate.Trim(),
            OrgID = string.IsNullOrWhiteSpace(model.OrgID) ? "ORG_DEFAULT" : model.OrgID.Trim(),
            DealerType = model.DealerType?.Trim(),
            Remark = model.Remark?.Trim()
        };
        db.MstNnts.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo đơn vị NNT '{mst}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstNnt? Data)> UpdateNntAsync(string mst, MstNntUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(mst)) return (false, 400, MstOrgNntErr.Mst_NNT_Update_InvalidInput, "Thiếu MST.", null);
        var m = mst.Trim();
        var item = await db.MstNnts.FirstOrDefaultAsync(x => x.MST == m);
        if (item == null) return (false, 404, MstOrgNntErr.Mst_NNT_Update_InvalidInput, $"Không tìm thấy MST '{m}'.", null);
        if (req.NNTFullName != null && !string.IsNullOrWhiteSpace(req.NNTFullName)) item.NNTFullName = req.NNTFullName.Trim();
        if (req.NNTShortName != null) item.NNTShortName = string.IsNullOrWhiteSpace(req.NNTShortName) ? null : req.NNTShortName.Trim();
        if (req.NetworkID != null) item.NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? null : req.NetworkID.Trim();
        if (req.MSTParent != null) item.MSTParent = string.IsNullOrWhiteSpace(req.MSTParent) ? null : req.MSTParent.Trim();
        if (req.MSTBUCode != null) item.MSTBUCode = string.IsNullOrWhiteSpace(req.MSTBUCode) ? null : req.MSTBUCode.Trim();
        if (req.MSTBUPattern != null) item.MSTBUPattern = string.IsNullOrWhiteSpace(req.MSTBUPattern) ? null : req.MSTBUPattern.Trim();
        if (req.MSTLevel != null) item.MSTLevel = string.IsNullOrWhiteSpace(req.MSTLevel) ? null : req.MSTLevel.Trim();
        if (req.NNTType != null) item.NNTType = string.IsNullOrWhiteSpace(req.NNTType) ? null : req.NNTType.Trim();
        if (req.DLCode != null) item.DLCode = string.IsNullOrWhiteSpace(req.DLCode) ? null : req.DLCode.Trim();
        if (req.ProvinceCode != null) item.ProvinceCode = string.IsNullOrWhiteSpace(req.ProvinceCode) ? null : req.ProvinceCode.Trim();
        if (req.DistrictCode != null) item.DistrictCode = string.IsNullOrWhiteSpace(req.DistrictCode) ? null : req.DistrictCode.Trim();
        if (req.NNTAddress != null) item.NNTAddress = string.IsNullOrWhiteSpace(req.NNTAddress) ? null : req.NNTAddress.Trim();
        if (req.NNTMobile != null) item.NNTMobile = string.IsNullOrWhiteSpace(req.NNTMobile) ? null : req.NNTMobile.Trim();
        if (req.NNTPhone != null) item.NNTPhone = string.IsNullOrWhiteSpace(req.NNTPhone) ? null : req.NNTPhone.Trim();
        if (req.NNTFax != null) item.NNTFax = string.IsNullOrWhiteSpace(req.NNTFax) ? null : req.NNTFax.Trim();
        if (req.PresentBy != null) item.PresentBy = string.IsNullOrWhiteSpace(req.PresentBy) ? null : req.PresentBy.Trim();
        if (req.BusinessRegNo != null) item.BusinessRegNo = string.IsNullOrWhiteSpace(req.BusinessRegNo) ? null : req.BusinessRegNo.Trim();
        if (req.NNTPosition != null) item.NNTPosition = string.IsNullOrWhiteSpace(req.NNTPosition) ? null : req.NNTPosition.Trim();
        if (req.PresentIDNo != null) item.PresentIDNo = string.IsNullOrWhiteSpace(req.PresentIDNo) ? null : req.PresentIDNo.Trim();
        if (req.PresentIDType != null) item.PresentIDType = string.IsNullOrWhiteSpace(req.PresentIDType) ? null : req.PresentIDType.Trim();
        if (req.GovTaxID != null) item.GovTaxID = string.IsNullOrWhiteSpace(req.GovTaxID) ? null : req.GovTaxID.Trim();
        if (req.ContactName != null) item.ContactName = string.IsNullOrWhiteSpace(req.ContactName) ? null : req.ContactName.Trim();
        if (req.ContactPhone != null) item.ContactPhone = string.IsNullOrWhiteSpace(req.ContactPhone) ? null : req.ContactPhone.Trim();
        if (req.ContactEmail != null) item.ContactEmail = string.IsNullOrWhiteSpace(req.ContactEmail) ? null : req.ContactEmail.Trim();
        if (req.Website != null) item.Website = string.IsNullOrWhiteSpace(req.Website) ? null : req.Website.Trim();
        if (req.BizType != null) item.BizType = string.IsNullOrWhiteSpace(req.BizType) ? null : req.BizType.Trim();
        if (req.BizFieldCode != null) item.BizFieldCode = string.IsNullOrWhiteSpace(req.BizFieldCode) ? null : req.BizFieldCode.Trim();
        if (req.BizSizeCode != null) item.BizSizeCode = string.IsNullOrWhiteSpace(req.BizSizeCode) ? null : req.BizSizeCode.Trim();
        if (req.CANumber != null) item.CANumber = string.IsNullOrWhiteSpace(req.CANumber) ? null : req.CANumber.Trim();
        if (req.CAOrg != null) item.CAOrg = string.IsNullOrWhiteSpace(req.CAOrg) ? null : req.CAOrg.Trim();
        if (req.CAEffDTimeUTCStart != null) item.CAEffDTimeUTCStart = string.IsNullOrWhiteSpace(req.CAEffDTimeUTCStart) ? null : req.CAEffDTimeUTCStart.Trim();
        if (req.CAEffDTimeUTCEnd != null) item.CAEffDTimeUTCEnd = string.IsNullOrWhiteSpace(req.CAEffDTimeUTCEnd) ? null : req.CAEffDTimeUTCEnd.Trim();
        if (req.PackageCode != null) item.PackageCode = string.IsNullOrWhiteSpace(req.PackageCode) ? null : req.PackageCode.Trim();
        if (req.AccNo != null) item.AccNo = string.IsNullOrWhiteSpace(req.AccNo) ? null : req.AccNo.Trim();
        if (req.AccHolder != null) item.AccHolder = string.IsNullOrWhiteSpace(req.AccHolder) ? null : req.AccHolder.Trim();
        if (req.BankName != null) item.BankName = string.IsNullOrWhiteSpace(req.BankName) ? null : req.BankName.Trim();
        if (req.TCTStatus != null) item.TCTStatus = string.IsNullOrWhiteSpace(req.TCTStatus) ? null : req.TCTStatus.Trim();
        if (req.RegisterStatus != null) item.RegisterStatus = string.IsNullOrWhiteSpace(req.RegisterStatus) ? null : req.RegisterStatus.Trim();
        if (req.DealerType != null) item.DealerType = string.IsNullOrWhiteSpace(req.DealerType) ? null : req.DealerType.Trim();
        if (req.FlagActive != null) item.FlagActive = req.FlagActive.Trim() == "1" ? "1" : "0";
        if (req.Remark != null) item.Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim();
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật MST '{m}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteNntAsync(string mst)
    {
        if (string.IsNullOrWhiteSpace(mst)) return (false, 400, MstOrgNntErr.Mst_NNT_Update_InvalidInput, "Thiếu MST.");
        var m = mst.Trim();
        var item = await db.MstNnts.FirstOrDefaultAsync(x => x.MST == m);
        if (item == null) return (false, 404, MstOrgNntErr.Mst_NNT_Update_InvalidInput, $"Không tìm thấy MST '{m}'.");
        db.MstNnts.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa MST '{m}'.");
    }

    public Task<List<MstNntType>> ListNntTypesAsync() => db.MstNntTypes.OrderBy(x => x.NNTType).AsNoTracking().ToListAsync();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstNntType? Data)> CreateNntTypeAsync(MstNntType model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.NNTType) || string.IsNullOrWhiteSpace(model.NNTTypeName))
            return (false, 400, MstOrgNntErr.Mst_NNT_Create_InvalidInput, "NNTType và NNTTypeName không được trống.", null);
        var code = model.NNTType.Trim();
        if (await db.MstNntTypes.AnyAsync(x => x.NNTType == code))
            return (false, 409, MstOrgNntErr.Mst_NNT_Create_InvalidInput, $"Loại NNT '{code}' đã tồn tại.", null);
        var row = new MstNntType { NNTType = code, NNTTypeName = model.NNTTypeName.Trim(), FlagActive = model.FlagActive == "0" ? "0" : "1", LogLUDTimeUTC = NowStr(), LogLUBy = user, TaxScaleTier = model.TaxScaleTier?.Trim(), RequireTaxCode = model.RequireTaxCode, SupportMultiBranch = model.SupportMultiBranch, DefaultSlaLevel = model.DefaultSlaLevel?.Trim(), Description = model.Description?.Trim() };
        db.MstNntTypes.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo loại NNT '{code}'.", row);
    }
}
