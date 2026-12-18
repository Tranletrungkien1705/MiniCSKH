using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record CarCarPage(List<CarCar> Items, int Total, int Page, int PageSize);
public record MstCustomerV20Page(List<MstCustomerV20> Items, int Total, int Page, int PageSize);

public record CarCarUpdateReq(
    string? SrcOrgID = null,
    string? CustomerCodeSys = null,
    string? PlateNo = null,
    string? VIN = null,
    string? ColorCode = null,
    string? ColorName = null,
    string? BrandCode = null,
    string? ProductGrpCode = null,
    string? ProductGrpName = null,
    string? ProductCode = null,
    string? ProductName = null,
    string? WarrantyDate = null,
    string? EngineNo = null,
    string? Remark = null,
    string? FlagActive = null,
    string? FlagPlateNo = null);

public record MstCustomerV20UpdateReq(
    string? SrcOrgID = null,
    string? NetworkID = null,
    string? CustomerCode = null,
    string? CustomerName = null,
    string? CustomerNameEN = null,
    string? CustomerType = null,
    string? CustomerGrpCode = null,
    string? CustomerSourceCode = null,
    string? CustomerGender = null,
    string? CustomerPhoneNo = null,
    string? CustomerMobilePhone = null,
    string? CustomerEmail = null,
    string? CustomerAddress = null,
    string? CustomerDateOfBirth = null,
    string? ProvinceCode = null,
    string? DistrictCode = null,
    string? WardCode = null,
    string? AreaCode = null,
    string? CustomerAvatarName = null,
    string? CustomerAvatarSpec = null,
    string? FlagCustomerAvatarPath = null,
    string? CustomerAvatarPath = null,
    string? GovIDType = null,
    string? GovIDCardNo = null,
    string? GovIDCardDate = null,
    string? GovIDCardPlace = null,
    string? TaxCode = null,
    string? MST = null,
    string? BankCode = null,
    string? BankName = null,
    string? BankAccountNo = null,
    string? RepresentName = null,
    string? RepresentPosition = null,
    string? UserCodeOwner = null,
    string? ContactName = null,
    string? ContactPhone = null,
    string? ContactEmail = null,
    string? Fax = null,
    string? Facebook = null,
    string? InvoiceCustomerName = null,
    string? InvoiceCustomerAddress = null,
    string? InvoiceOrgName = null,
    string? InvoiceEmailSend = null,
    string? ListOfCustDynamicFieldValue = null,
    string? FlagDealer = null,
    string? FlagSupplier = null,
    string? FlagEndUser = null,
    string? FlagShipper = null,
    string? FlagBank = null,
    string? FlagInsurrance = null,
    string? FlagActive = null,
    string? Remark = null,
    string? Coordinates = null,
    string? Org_NNTFullName = null,
    string? Network_NNTFullName = null,
    string? mct_CustomerTypeName = null,
    string? mcg_CustomerGrpName = null,
    string? mcs_CustomerSourceName = null,
    string? mp_ProvinceName = null,
    string? md_DistrictName = null,
    string? mw_WardName = null,
    string? ma_AreaName = null,
    string? mg_GovIDTypeName = null,
    string? SolutionCode = null,
    string? FunctionActionType = null,
    string? CodeGuid = null,
    string? GLN = null,
    string? CustomerSourceNameActual = null,
    string? OrgIDCTMInvoice = null,
    string? CTMCodeSysInvoice = null,
    List<CustomerInCustomerV20>? Lst_Customer_InCustomerV20 = null);

public interface ICarCustomerV20Service
{
    Task<CarCarPage> SearchCarsAsync(string? plateNoSys = null, string? plateNo = null, string? vin = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<CarCar?> GetCarByIdAsync(string plateNoSys);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CarCar? Data)> CreateCarAsync(CarCar model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CarCar? Data)> UpdateCarAsync(string plateNoSys, CarCarUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCarAsync(string plateNoSys);

    Task<MstCustomerV20Page> SearchCustomersV20Async(string? customerCodeSys = null, string? keyword = null, string? customerType = null, string? flagActive = null, int page = 1, int pageSize = 20);
    Task<MstCustomerV20?> GetCustomerV20Async(string customerCodeSys);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerV20? Data)> CreateCustomerV20Async(MstCustomerV20 model, List<CustomerInCustomerV20>? links, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerV20? Data)> UpdateCustomerV20Async(string customerCodeSys, MstCustomerV20UpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomerV20Async(string customerCodeSys);

    Task<List<CustomerInCustomerV20>> ListLinksAsync(string? customerCodeSysOrg = null, string? customerCodeSysPerson = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CustomerInCustomerV20? Data)> AddLinkAsync(CustomerInCustomerV20 model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteLinkAsync(int id);
}

public class CarCustomerV20Service(AppDbContext db) : ICarCustomerV20Service
{
    private static string MauLike(string q) => "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<CarCarPage> SearchCarsAsync(string? plateNoSys = null, string? plateNo = null, string? vin = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.CarCars.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(plateNoSys)) { var id = plateNoSys.Trim(); q = q.Where(x => x.PlateNoSys == id); }
        if (!string.IsNullOrWhiteSpace(plateNo)) { var pat = MauLike(plateNo); q = q.Where(x => EF.Functions.Like(x.PlateNo, pat)); }
        if (!string.IsNullOrWhiteSpace(vin)) { var v = vin.Trim(); q = q.Where(x => x.VIN == v); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<CarCar?> GetCarByIdAsync(string plateNoSys)
    {
        if (string.IsNullOrWhiteSpace(plateNoSys)) return Task.FromResult<CarCar?>(null);
        var id = plateNoSys.Trim();
        return db.CarCars.FirstOrDefaultAsync(x => x.PlateNoSys == id);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CarCar? Data)> CreateCarAsync(CarCar model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.PlateNoSys) || string.IsNullOrWhiteSpace(model.PlateNo))
            return (false, 400, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, "PlateNoSys và PlateNo không được trống.", null);
        var id = model.PlateNoSys.Trim();
        if (await db.CarCars.AnyAsync(x => x.PlateNoSys == id))
            return (false, 409, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, $"Xe '{id}' đã tồn tại.", null);

        var now = NowStr();
        var row = new CarCar
        {
            PlateNoSys = id,
            CustomerCodeSys = string.IsNullOrWhiteSpace(model.CustomerCodeSys) ? null : model.CustomerCodeSys.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            PlateNo = model.PlateNo.Trim(),
            VIN = model.VIN?.Trim(),
            ColorCode = model.ColorCode?.Trim(),
            ColorName = model.ColorName?.Trim(),
            BrandCode = model.BrandCode?.Trim(),
            ProductGrpCode = model.ProductGrpCode?.Trim(),
            ProductGrpName = model.ProductGrpName?.Trim(),
            ProductCode = model.ProductCode?.Trim(),
            ProductName = model.ProductName?.Trim(),
            WarrantyDate = model.WarrantyDate?.Trim(),
            EngineNo = model.EngineNo?.Trim(),
            Remark = model.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            FlagPlateNo = string.IsNullOrWhiteSpace(model.FlagPlateNo) ? "1" : model.FlagPlateNo.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.CarCars.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo xe '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CarCar? Data)> UpdateCarAsync(string plateNoSys, CarCarUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(plateNoSys))
            return (false, 400, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, "Thiếu PlateNoSys.", null);
        var id = plateNoSys.Trim();
        var item = await db.CarCars.FirstOrDefaultAsync(x => x.PlateNoSys == id);
        if (item == null)
            return (false, 404, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, $"Không tìm thấy xe '{id}'.", null);

        if (req.PlateNo != null)
        {
            if (string.IsNullOrWhiteSpace(req.PlateNo))
                return (false, 400, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, "PlateNo không được rỗng.", null);
            item.PlateNo = req.PlateNo.Trim();
        }
        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.CustomerCodeSys != null) item.CustomerCodeSys = string.IsNullOrWhiteSpace(req.CustomerCodeSys) ? null : req.CustomerCodeSys.Trim();
        if (req.VIN != null) item.VIN = req.VIN.Trim();
        if (req.ColorCode != null) item.ColorCode = req.ColorCode.Trim();
        if (req.ColorName != null) item.ColorName = req.ColorName.Trim();
        if (req.BrandCode != null) item.BrandCode = req.BrandCode.Trim();
        if (req.ProductGrpCode != null) item.ProductGrpCode = req.ProductGrpCode.Trim();
        if (req.ProductGrpName != null) item.ProductGrpName = req.ProductGrpName.Trim();
        if (req.ProductCode != null) item.ProductCode = req.ProductCode.Trim();
        if (req.ProductName != null) item.ProductName = req.ProductName.Trim();
        if (req.WarrantyDate != null) item.WarrantyDate = req.WarrantyDate.Trim();
        if (req.EngineNo != null) item.EngineNo = req.EngineNo.Trim();
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.FlagPlateNo != null) item.FlagPlateNo = req.FlagPlateNo.Trim();
        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = user;

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật xe '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCarAsync(string plateNoSys)
    {
        if (string.IsNullOrWhiteSpace(plateNoSys))
            return (false, 400, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, "Thiếu PlateNoSys.");
        var id = plateNoSys.Trim();
        var item = await db.CarCars.FirstOrDefaultAsync(x => x.PlateNoSys == id);
        if (item == null)
            return (false, 404, CarCustomerV20Err.MstCustomerV20SearchROByCar_PlateNoSysInvalid, $"Không tìm thấy xe '{id}'.");
        db.CarCars.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa xe '{id}'.");
    }

    public async Task<MstCustomerV20Page> SearchCustomersV20Async(string? customerCodeSys = null, string? keyword = null, string? customerType = null, string? flagActive = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.MstCustomerV20s.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) { var id = customerCodeSys.Trim(); q = q.Where(x => x.CustomerCodeSys == id); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = MauLike(keyword);
            q = q.Where(x => EF.Functions.Like(x.CustomerName, pat)
                          || EF.Functions.Like(x.CustomerCode, pat)
                          || (x.CustomerPhoneNo != null && EF.Functions.Like(x.CustomerPhoneNo, pat))
                          || (x.CustomerEmail != null && EF.Functions.Like(x.CustomerEmail, pat)));
        }
        if (!string.IsNullOrWhiteSpace(customerType)) { var ct = customerType.Trim(); q = q.Where(x => x.CustomerType == ct); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new(items, total, page, pageSize);
    }

    public Task<MstCustomerV20?> GetCustomerV20Async(string customerCodeSys)
    {
        if (string.IsNullOrWhiteSpace(customerCodeSys)) return Task.FromResult<MstCustomerV20?>(null);
        var id = customerCodeSys.Trim();
        return db.MstCustomerV20s.FirstOrDefaultAsync(x => x.CustomerCodeSys == id);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerV20? Data)> CreateCustomerV20Async(MstCustomerV20 model, List<CustomerInCustomerV20>? links, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSys) || string.IsNullOrWhiteSpace(model.CustomerName))
            return (false, 400, CarCustomerV20Err.Mst_CustomerGroup_Create_InvalidInput, "CustomerCodeSys và CustomerName không được trống.", null);
        var id = model.CustomerCodeSys.Trim();
        if (await db.MstCustomerV20s.AnyAsync(x => x.CustomerCodeSys == id))
            return (false, 409, CarCustomerV20Err.Mst_CustomerGroup_Create_InvalidInput, $"Khách hàng V20 '{id}' đã tồn tại.", null);

        var now = NowStr();
        var row = new MstCustomerV20
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSys = id,
            NetworkID = model.NetworkID?.Trim(),
            CustomerCode = string.IsNullOrWhiteSpace(model.CustomerCode) ? id : model.CustomerCode.Trim(),
            CustomerType = string.IsNullOrWhiteSpace(model.CustomerType) ? "CANHAN" : model.CustomerType.Trim(),
            CustomerGrpCode = model.CustomerGrpCode?.Trim(),
            CustomerSourceCode = model.CustomerSourceCode?.Trim(),
            CustomerName = model.CustomerName.Trim(),
            CustomerNameEN = model.CustomerNameEN?.Trim(),
            CustomerGender = model.CustomerGender?.Trim(),
            CustomerPhoneNo = model.CustomerPhoneNo?.Trim(),
            CustomerMobilePhone = model.CustomerMobilePhone?.Trim(),
            ProvinceCode = model.ProvinceCode?.Trim(),
            DistrictCode = model.DistrictCode?.Trim(),
            WardCode = model.WardCode?.Trim(),
            AreaCode = model.AreaCode?.Trim(),
            CustomerAvatarName = model.CustomerAvatarName?.Trim(),
            CustomerAvatarSpec = model.CustomerAvatarSpec?.Trim(),
            FlagCustomerAvatarPath = model.FlagCustomerAvatarPath?.Trim(),
            CustomerAvatarPath = model.CustomerAvatarPath?.Trim(),
            CustomerAddress = model.CustomerAddress?.Trim(),
            CustomerEmail = model.CustomerEmail?.Trim(),
            CustomerDateOfBirth = model.CustomerDateOfBirth?.Trim(),
            GovIDType = model.GovIDType?.Trim(),
            GovIDCardNo = model.GovIDCardNo?.Trim(),
            GovIDCardDate = model.GovIDCardDate?.Trim(),
            GovIDCardPlace = model.GovIDCardPlace?.Trim(),
            TaxCode = model.TaxCode?.Trim(),
            BankCode = model.BankCode?.Trim(),
            BankName = model.BankName?.Trim(),
            BankAccountNo = model.BankAccountNo?.Trim(),
            RepresentName = model.RepresentName?.Trim(),
            RepresentPosition = model.RepresentPosition?.Trim(),
            UserCodeOwner = model.UserCodeOwner?.Trim(),
            ContactName = model.ContactName?.Trim(),
            ContactPhone = model.ContactPhone?.Trim(),
            ContactEmail = model.ContactEmail?.Trim(),
            Fax = model.Fax?.Trim(),
            Facebook = model.Facebook?.Trim(),
            InvoiceCustomerName = model.InvoiceCustomerName?.Trim(),
            InvoiceCustomerAddress = model.InvoiceCustomerAddress?.Trim(),
            InvoiceOrgName = model.InvoiceOrgName?.Trim(),
            InvoiceEmailSend = model.InvoiceEmailSend?.Trim(),
            MST = model.MST?.Trim(),
            ListOfCustDynamicFieldValue = model.ListOfCustDynamicFieldValue,
            FlagDealer = model.FlagDealer ?? "0",
            FlagSupplier = model.FlagSupplier ?? "0",
            FlagEndUser = model.FlagEndUser ?? "1",
            FlagShipper = model.FlagShipper ?? "0",
            FlagBank = model.FlagBank ?? "0",
            FlagInsurrance = model.FlagInsurrance ?? "0",
            CreateDTimeUTC = now,
            CreateBy = user,
            LUDTimeUTC = now,
            LUBy = user,
            FlagActive = string.IsNullOrWhiteSpace(model.FlagActive) ? "1" : model.FlagActive.Trim(),
            Remark = model.Remark?.Trim(),
            Coordinates = model.Coordinates?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user,
            Org_NNTFullName = model.Org_NNTFullName?.Trim(),
            Network_NNTFullName = model.Network_NNTFullName?.Trim(),
            mct_CustomerTypeName = model.mct_CustomerTypeName?.Trim(),
            mcg_CustomerGrpName = model.mcg_CustomerGrpName?.Trim(),
            mcs_CustomerSourceName = model.mcs_CustomerSourceName?.Trim(),
            mp_ProvinceName = model.mp_ProvinceName?.Trim(),
            md_DistrictName = model.md_DistrictName?.Trim(),
            mw_WardName = model.mw_WardName?.Trim(),
            ma_AreaName = model.ma_AreaName?.Trim(),
            mg_GovIDTypeName = model.mg_GovIDTypeName?.Trim(),
            SolutionCode = model.SolutionCode?.Trim(),
            FunctionActionType = model.FunctionActionType?.Trim(),
            CodeGuid = model.CodeGuid?.Trim(),
            GLN = model.GLN?.Trim(),
            CustomerSourceNameActual = model.CustomerSourceNameActual?.Trim(),
            OrgIDCTMInvoice = model.OrgIDCTMInvoice?.Trim(),
            CTMCodeSysInvoice = model.CTMCodeSysInvoice?.Trim()
        };
        db.MstCustomerV20s.Add(row);

        if (links != null && links.Count > 0)
        {
            foreach (var l in links.Where(x => !string.IsNullOrWhiteSpace(x.CustomerCodeSysPerson)))
            {
                db.CustomerInCustomerV20s.Add(new CustomerInCustomerV20
                {
                    SrcOrgID = row.SrcOrgID,
                    CustomerCodeSysOrg = string.IsNullOrWhiteSpace(l.CustomerCodeSysOrg) ? id : l.CustomerCodeSysOrg.Trim(),
                    CustomerCodeSysPerson = l.CustomerCodeSysPerson.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã tạo khách hàng V20 '{id}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstCustomerV20? Data)> UpdateCustomerV20Async(string customerCodeSys, MstCustomerV20UpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(customerCodeSys))
            return (false, 400, CarCustomerV20Err.Mst_CustomerGroup_Update_InvalidInput, "Thiếu CustomerCodeSys.", null);
        var id = customerCodeSys.Trim();
        var item = await db.MstCustomerV20s.FirstOrDefaultAsync(x => x.CustomerCodeSys == id);
        if (item == null)
            return (false, 404, CarCustomerV20Err.Mst_CustomerGroup_Update_InvalidInput, $"Không tìm thấy khách hàng V20 '{id}'.", null);

        if (req.SrcOrgID != null) item.SrcOrgID = req.SrcOrgID.Trim();
        if (req.NetworkID != null) item.NetworkID = req.NetworkID.Trim();
        if (req.CustomerCode != null) item.CustomerCode = req.CustomerCode.Trim();
        if (req.CustomerName != null)
        {
            if (string.IsNullOrWhiteSpace(req.CustomerName))
                return (false, 400, CarCustomerV20Err.Mst_CustomerGroup_Update_InvalidInput, "CustomerName không được rỗng.", null);
            item.CustomerName = req.CustomerName.Trim();
        }
        if (req.CustomerNameEN != null) item.CustomerNameEN = req.CustomerNameEN.Trim();
        if (req.CustomerType != null) item.CustomerType = req.CustomerType.Trim();
        if (req.CustomerGrpCode != null) item.CustomerGrpCode = req.CustomerGrpCode.Trim();
        if (req.CustomerSourceCode != null) item.CustomerSourceCode = req.CustomerSourceCode.Trim();
        if (req.CustomerGender != null) item.CustomerGender = req.CustomerGender.Trim();
        if (req.CustomerPhoneNo != null) item.CustomerPhoneNo = req.CustomerPhoneNo.Trim();
        if (req.CustomerMobilePhone != null) item.CustomerMobilePhone = req.CustomerMobilePhone.Trim();
        if (req.CustomerEmail != null) item.CustomerEmail = req.CustomerEmail.Trim();
        if (req.CustomerAddress != null) item.CustomerAddress = req.CustomerAddress.Trim();
        if (req.CustomerDateOfBirth != null) item.CustomerDateOfBirth = req.CustomerDateOfBirth.Trim();
        if (req.ProvinceCode != null) item.ProvinceCode = req.ProvinceCode.Trim();
        if (req.DistrictCode != null) item.DistrictCode = req.DistrictCode.Trim();
        if (req.WardCode != null) item.WardCode = req.WardCode.Trim();
        if (req.AreaCode != null) item.AreaCode = req.AreaCode.Trim();
        if (req.CustomerAvatarName != null) item.CustomerAvatarName = req.CustomerAvatarName.Trim();
        if (req.CustomerAvatarSpec != null) item.CustomerAvatarSpec = req.CustomerAvatarSpec.Trim();
        if (req.FlagCustomerAvatarPath != null) item.FlagCustomerAvatarPath = req.FlagCustomerAvatarPath.Trim();
        if (req.CustomerAvatarPath != null) item.CustomerAvatarPath = req.CustomerAvatarPath.Trim();
        if (req.GovIDType != null) item.GovIDType = req.GovIDType.Trim();
        if (req.GovIDCardNo != null) item.GovIDCardNo = req.GovIDCardNo.Trim();
        if (req.GovIDCardDate != null) item.GovIDCardDate = req.GovIDCardDate.Trim();
        if (req.GovIDCardPlace != null) item.GovIDCardPlace = req.GovIDCardPlace.Trim();
        if (req.TaxCode != null) item.TaxCode = req.TaxCode.Trim();
        if (req.MST != null) item.MST = req.MST.Trim();
        if (req.BankCode != null) item.BankCode = req.BankCode.Trim();
        if (req.BankName != null) item.BankName = req.BankName.Trim();
        if (req.BankAccountNo != null) item.BankAccountNo = req.BankAccountNo.Trim();
        if (req.RepresentName != null) item.RepresentName = req.RepresentName.Trim();
        if (req.RepresentPosition != null) item.RepresentPosition = req.RepresentPosition.Trim();
        if (req.UserCodeOwner != null) item.UserCodeOwner = req.UserCodeOwner.Trim();
        if (req.ContactName != null) item.ContactName = req.ContactName.Trim();
        if (req.ContactPhone != null) item.ContactPhone = req.ContactPhone.Trim();
        if (req.ContactEmail != null) item.ContactEmail = req.ContactEmail.Trim();
        if (req.Fax != null) item.Fax = req.Fax.Trim();
        if (req.Facebook != null) item.Facebook = req.Facebook.Trim();
        if (req.InvoiceCustomerName != null) item.InvoiceCustomerName = req.InvoiceCustomerName.Trim();
        if (req.InvoiceCustomerAddress != null) item.InvoiceCustomerAddress = req.InvoiceCustomerAddress.Trim();
        if (req.InvoiceOrgName != null) item.InvoiceOrgName = req.InvoiceOrgName.Trim();
        if (req.InvoiceEmailSend != null) item.InvoiceEmailSend = req.InvoiceEmailSend.Trim();
        if (req.ListOfCustDynamicFieldValue != null) item.ListOfCustDynamicFieldValue = req.ListOfCustDynamicFieldValue;
        if (req.FlagDealer != null) item.FlagDealer = req.FlagDealer.Trim();
        if (req.FlagSupplier != null) item.FlagSupplier = req.FlagSupplier.Trim();
        if (req.FlagEndUser != null) item.FlagEndUser = req.FlagEndUser.Trim();
        if (req.FlagShipper != null) item.FlagShipper = req.FlagShipper.Trim();
        if (req.FlagBank != null) item.FlagBank = req.FlagBank.Trim();
        if (req.FlagInsurrance != null) item.FlagInsurrance = req.FlagInsurrance.Trim();
        if (req.FlagActive != null && (req.FlagActive == "0" || req.FlagActive == "1")) item.FlagActive = req.FlagActive;
        if (req.Remark != null) item.Remark = req.Remark.Trim();
        if (req.Coordinates != null) item.Coordinates = req.Coordinates.Trim();
        if (req.Org_NNTFullName != null) item.Org_NNTFullName = req.Org_NNTFullName.Trim();
        if (req.Network_NNTFullName != null) item.Network_NNTFullName = req.Network_NNTFullName.Trim();
        if (req.mct_CustomerTypeName != null) item.mct_CustomerTypeName = req.mct_CustomerTypeName.Trim();
        if (req.mcg_CustomerGrpName != null) item.mcg_CustomerGrpName = req.mcg_CustomerGrpName.Trim();
        if (req.mcs_CustomerSourceName != null) item.mcs_CustomerSourceName = req.mcs_CustomerSourceName.Trim();
        if (req.mp_ProvinceName != null) item.mp_ProvinceName = req.mp_ProvinceName.Trim();
        if (req.md_DistrictName != null) item.md_DistrictName = req.md_DistrictName.Trim();
        if (req.mw_WardName != null) item.mw_WardName = req.mw_WardName.Trim();
        if (req.ma_AreaName != null) item.ma_AreaName = req.ma_AreaName.Trim();
        if (req.mg_GovIDTypeName != null) item.mg_GovIDTypeName = req.mg_GovIDTypeName.Trim();
        if (req.SolutionCode != null) item.SolutionCode = req.SolutionCode.Trim();
        if (req.FunctionActionType != null) item.FunctionActionType = req.FunctionActionType.Trim();
        if (req.CodeGuid != null) item.CodeGuid = req.CodeGuid.Trim();
        if (req.GLN != null) item.GLN = req.GLN.Trim();
        if (req.CustomerSourceNameActual != null) item.CustomerSourceNameActual = req.CustomerSourceNameActual.Trim();
        if (req.OrgIDCTMInvoice != null) item.OrgIDCTMInvoice = req.OrgIDCTMInvoice.Trim();
        if (req.CTMCodeSysInvoice != null) item.CTMCodeSysInvoice = req.CTMCodeSysInvoice.Trim();

        var now = NowStr();
        item.LUDTimeUTC = now;
        item.LUBy = user;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;

        // Anti-wipe: chỉ thay liên kết Customer_InCustomerV20 khi caller truyền Lst_Customer_InCustomerV20 != null
        if (req.Lst_Customer_InCustomerV20 != null)
        {
            var old = await db.CustomerInCustomerV20s.Where(x => x.CustomerCodeSysOrg == id).ToListAsync();
            db.CustomerInCustomerV20s.RemoveRange(old);
            foreach (var l in req.Lst_Customer_InCustomerV20.Where(x => !string.IsNullOrWhiteSpace(x.CustomerCodeSysPerson)))
            {
                db.CustomerInCustomerV20s.Add(new CustomerInCustomerV20
                {
                    SrcOrgID = item.SrcOrgID,
                    CustomerCodeSysOrg = id,
                    CustomerCodeSysPerson = l.CustomerCodeSysPerson.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                });
            }
        }

        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật khách hàng V20 '{id}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomerV20Async(string customerCodeSys)
    {
        if (string.IsNullOrWhiteSpace(customerCodeSys))
            return (false, 400, CarCustomerV20Err.Mst_CustomerDefaultTiket_Update_InvalidInput, "Thiếu CustomerCodeSys.");
        var id = customerCodeSys.Trim();
        var item = await db.MstCustomerV20s.FirstOrDefaultAsync(x => x.CustomerCodeSys == id);
        if (item == null)
            return (false, 404, CarCustomerV20Err.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy khách hàng V20 '{id}'.");
        var links = await db.CustomerInCustomerV20s.Where(x => x.CustomerCodeSysOrg == id || x.CustomerCodeSysPerson == id).ToListAsync();
        db.CustomerInCustomerV20s.RemoveRange(links);
        db.MstCustomerV20s.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa khách hàng V20 '{id}'.");
    }

    public async Task<List<CustomerInCustomerV20>> ListLinksAsync(string? customerCodeSysOrg = null, string? customerCodeSysPerson = null)
    {
        var q = db.CustomerInCustomerV20s.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(customerCodeSysOrg)) { var o = customerCodeSysOrg.Trim(); q = q.Where(x => x.CustomerCodeSysOrg == o); }
        if (!string.IsNullOrWhiteSpace(customerCodeSysPerson)) { var p = customerCodeSysPerson.Trim(); q = q.Where(x => x.CustomerCodeSysPerson == p); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CustomerInCustomerV20? Data)> AddLinkAsync(CustomerInCustomerV20 model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CustomerCodeSysOrg) || string.IsNullOrWhiteSpace(model.CustomerCodeSysPerson))
            return (false, 400, CarCustomerV20Err.Mst_CustomerDefaultTiket_Update_InvalidInput, "CustomerCodeSysOrg và CustomerCodeSysPerson không được trống.", null);
        var orgCode = model.CustomerCodeSysOrg.Trim();
        var perCode = model.CustomerCodeSysPerson.Trim();
        if (await db.CustomerInCustomerV20s.AnyAsync(x => x.CustomerCodeSysOrg == orgCode && x.CustomerCodeSysPerson == perCode))
            return (false, 409, CarCustomerV20Err.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Liên kết '{perCode}' → '{orgCode}' đã tồn tại.", null);
        var row = new CustomerInCustomerV20
        {
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            CustomerCodeSysOrg = orgCode,
            CustomerCodeSysPerson = perCode,
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user,
            PersonName = model.PersonName?.Trim(),
            OrgName = model.OrgName?.Trim(),
            RelationRole = model.RelationRole?.Trim(),
            PhoneNo = model.PhoneNo?.Trim(),
            Email = model.Email?.Trim(),
            IsPrimaryContact = model.IsPrimaryContact
        };
        db.CustomerInCustomerV20s.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, "Đã thêm liên kết khách hàng V20.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteLinkAsync(int id)
    {
        var item = await db.CustomerInCustomerV20s.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return (false, 404, CarCustomerV20Err.Mst_CustomerDefaultTiket_Update_InvalidInput, $"Không tìm thấy liên kết #{id}.");
        db.CustomerInCustomerV20s.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa liên kết #{id}.");
    }
}
