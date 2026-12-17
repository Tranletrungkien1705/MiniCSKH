using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record InosLicenseUpdateReq(
    string? PackageId = null,
    string? PackageName = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    InosLicenseStatuses? Status = null,
    InosLicOrderStatuses? OrderStatus = null,
    InosLicOrderTypes? OrderType = null);

public interface IInosLicenseService
{
    Task<List<InosOrgLicense>> SearchLicensesAsync(string? srcOrgId = null, string? licenseCode = null, InosLicenseStatuses? status = null);
    Task<InosOrgLicense?> GetLicenseByCodeAsync(string licenseCode);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosOrgLicense? Data)> CreateLicenseAsync(InosOrgLicense model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosOrgLicense? Data)> UpdateLicenseAsync(string licenseCode, InosLicenseUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteLicenseAsync(string licenseCode);

    Task<List<InvoiceLicenseCreHist>> ListHistoryAsync(string? srcOrgId = null, string? packageId = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceLicenseCreHist? Data)> AddHistoryAsync(InvoiceLicenseCreHist model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteHistoryAsync(int id);
}

public class InosLicenseService(AppDbContext db) : IInosLicenseService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<InosOrgLicense>> SearchLicensesAsync(string? srcOrgId = null, string? licenseCode = null, InosLicenseStatuses? status = null)
    {
        var q = db.InosOrgLicenses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        if (!string.IsNullOrWhiteSpace(licenseCode)) { var c = licenseCode.Trim(); q = q.Where(x => x.LicenseCode == c); }
        if (status.HasValue) q = q.Where(x => x.Status == status.Value);
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public Task<InosOrgLicense?> GetLicenseByCodeAsync(string licenseCode)
    {
        if (string.IsNullOrWhiteSpace(licenseCode)) return Task.FromResult<InosOrgLicense?>(null);
        var c = licenseCode.Trim();
        return db.InosOrgLicenses.FirstOrDefaultAsync(x => x.LicenseCode == c);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosOrgLicense? Data)> CreateLicenseAsync(InosOrgLicense model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.LicenseCode) || string.IsNullOrWhiteSpace(model.SrcOrgID) || string.IsNullOrWhiteSpace(model.PackageId))
            return (false, 400, InosLicenseErr.MstSv_OrgInNetwork_Create_InvalidOrgID, "LicenseCode, SrcOrgID và PackageId là bắt buộc.", null);
        var lc = model.LicenseCode.Trim();
        if (await db.InosOrgLicenses.AnyAsync(x => x.LicenseCode == lc))
            return (false, 409, InosLicenseErr.OS_Inos_OrgLicense_GetAndSave, $"License '{lc}' đã tồn tại.", null);

        var now = NowStr();
        var row = new InosOrgLicense
        {
            LicenseCode = lc,
            SrcOrgID = model.SrcOrgID.Trim(),
            PackageId = model.PackageId.Trim(),
            PackageName = model.PackageName?.Trim(),
            StartDate = model.StartDate == default ? DateTime.UtcNow.Date : model.StartDate,
            EndDate = model.EndDate == default ? DateTime.UtcNow.Date.AddYears(1) : model.EndDate,
            Status = model.Status,
            OrderStatus = model.OrderStatus,
            OrderType = model.OrderType,
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.InosOrgLicenses.Add(row);

        // Ghi lịch sử cấp phát (Invoice_licenseCreHist)
        db.InvoiceLicenseCreHists.Add(new InvoiceLicenseCreHist
        {
            SrcOrgID = row.SrcOrgID,
            PackageId = row.PackageId,
            LicStatus = row.Status.ToString(),
            StartDate = row.StartDate.ToString("yyyy-MM-dd"),
            EndDate = row.EndDate.ToString("yyyy-MM-dd"),
            osip_PackageId = row.PackageId,
            osip_PackageName = row.PackageName ?? row.PackageId,
            osip_Price = 0,
            osip_Subscription = "YEARLY",
            ModuleQtyInvoice = 1000,
            OrderStatus = row.OrderStatus,
            OrderType = row.OrderType,
            LogLUDTimeUTC = now,
            LogLUBy = user
        });

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cấp License '{lc}' cho '{row.SrcOrgID}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InosOrgLicense? Data)> UpdateLicenseAsync(string licenseCode, InosLicenseUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(licenseCode))
            return (false, 400, InosLicenseErr.OS_Inos_OrgLicense_GetAndSave, "Thiếu LicenseCode.", null);
        var lc = licenseCode.Trim();
        var item = await db.InosOrgLicenses.FirstOrDefaultAsync(x => x.LicenseCode == lc);
        if (item == null)
            return (false, 404, InosLicenseErr.OS_Inos_OrgLicense_GetAndSave, $"Không tìm thấy License '{lc}'.", null);

        if (req.PackageId != null && !string.IsNullOrWhiteSpace(req.PackageId)) item.PackageId = req.PackageId.Trim();
        if (req.PackageName != null) item.PackageName = string.IsNullOrWhiteSpace(req.PackageName) ? null : req.PackageName.Trim();
        if (req.StartDate.HasValue) item.StartDate = req.StartDate.Value;
        if (req.EndDate.HasValue) item.EndDate = req.EndDate.Value;
        if (req.Status.HasValue) item.Status = req.Status.Value;
        if (req.OrderStatus.HasValue) item.OrderStatus = req.OrderStatus.Value;
        if (req.OrderType.HasValue) item.OrderType = req.OrderType.Value;
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật License '{lc}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteLicenseAsync(string licenseCode)
    {
        var lc = licenseCode?.Trim() ?? "";
        var item = await db.InosOrgLicenses.FirstOrDefaultAsync(x => x.LicenseCode == lc);
        if (item == null) return (false, 404, InosLicenseErr.OS_Inos_OrgLicense_GetAndSave, $"Không tìm thấy License '{lc}'.");
        db.InosOrgLicenses.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa License '{lc}'.");
    }

    public async Task<List<InvoiceLicenseCreHist>> ListHistoryAsync(string? srcOrgId = null, string? packageId = null)
    {
        var q = db.InvoiceLicenseCreHists.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(srcOrgId)) { var o = srcOrgId.Trim(); q = q.Where(x => x.SrcOrgID == o); }
        if (!string.IsNullOrWhiteSpace(packageId)) { var p = packageId.Trim(); q = q.Where(x => x.PackageId == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, InvoiceLicenseCreHist? Data)> AddHistoryAsync(InvoiceLicenseCreHist model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.SrcOrgID) || string.IsNullOrWhiteSpace(model.PackageId))
            return (false, 400, InosLicenseErr.Inos_OrderService_CreateOrder, "SrcOrgID và PackageId là bắt buộc.", null);
        var row = new InvoiceLicenseCreHist
        {
            SrcOrgID = model.SrcOrgID.Trim(),
            PackageId = model.PackageId.Trim(),
            LicStatus = string.IsNullOrWhiteSpace(model.LicStatus) ? InosLicenseStatuses.Active.ToString() : model.LicStatus.Trim(),
            StartDate = model.StartDate?.Trim() ?? DateTime.UtcNow.ToString("yyyy-MM-dd"),
            EndDate = model.EndDate?.Trim() ?? DateTime.UtcNow.AddYears(1).ToString("yyyy-MM-dd"),
            osip_PackageId = string.IsNullOrWhiteSpace(model.osip_PackageId) ? model.PackageId.Trim() : model.osip_PackageId.Trim(),
            osip_PackageName = model.osip_PackageName?.Trim(),
            osip_Price = Math.Max(0, model.osip_Price),
            osip_Subscription = model.osip_Subscription?.Trim() ?? "YEARLY",
            ModuleQtyInvoice = Math.Max(0, model.ModuleQtyInvoice),
            OrderStatus = model.OrderStatus,
            OrderType = model.OrderType,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.InvoiceLicenseCreHists.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã ghi lịch sử cấp license gói '{row.PackageId}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteHistoryAsync(int id)
    {
        var row = await db.InvoiceLicenseCreHists.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, InosLicenseErr.Inos_OrderService_CheckOrderStatus, $"Không tìm thấy lịch sử #{id}.");
        db.InvoiceLicenseCreHists.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa lịch sử #{id}.");
    }
}
