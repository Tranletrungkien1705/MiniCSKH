using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record MstDepartmentResult(bool Ok, int HttpStatus, string? ErrorCode, string Message, MstDepartment? Data = null);

public record MstDepartmentPage(
    List<MstDepartment> Items,
    int Total,
    int Page,
    int PageSize,
    Dictionary<string, int> AgentCounts,
    Dictionary<string, string> ParentNames);

public record MstDepartmentUpdateReq(
    string? OrgCode = null,
    string? DepartmentName = null,
    string? ParentCode = null,
    string? Desc = null,
    int? Status = null,
    string? NNTCode = null);

public interface IMstDepartmentService
{
    Task<MstDepartmentPage> SearchAsync(string? departmentCode = null, string? departmentName = null, string? parentCode = null, int? status = null, int page = 1, int pageSize = 20);
    Task<MstDepartment?> GetByCodeAsync(string departmentCode);
    Task<List<MstDepartment>> ListAllAsync();
    Task<MstDepartmentResult> CreateAsync(MstDepartment model, string currentUser);
    Task<MstDepartmentResult> UpdateAsync(string departmentCode, MstDepartmentUpdateReq req, string currentUser);
    Task<MstDepartmentResult> DeleteAsync(string departmentCode);
    Task<int> CountUsersInDepartmentAsync(string departmentCode);
}

/// <summary>
/// Tầng nghiệp vụ Quản lý Phòng ban / Đơn vị — port 1:1 <c>Mst_DepartmentController.cs</c> (<c>Mst_Department</c>).
/// </summary>
public class MstDepartmentService(AppDbContext db) : IMstDepartmentService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    public async Task<MstDepartmentPage> SearchAsync(
        string? departmentCode = null, string? departmentName = null, string? parentCode = null, int? status = null,
        int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = db.MstDepartments.AsQueryable();
        if (!string.IsNullOrWhiteSpace(departmentCode))
        {
            var code = departmentCode.Trim();
            query = query.Where(x => x.DepartmentCode == code);
        }
        if (!string.IsNullOrWhiteSpace(departmentName))
        {
            var m = MauLike(departmentName);
            query = query.Where(x => EF.Functions.Like(x.DepartmentName, m));
        }
        if (!string.IsNullOrWhiteSpace(parentCode))
        {
            var p = parentCode.Trim();
            query = query.Where(x => x.ParentCode == p);
        }
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.ParentCode == null ? 0 : 1)
            .ThenBy(x => x.DepartmentCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        var agentCounts = await db.Agents
            .Where(a => a.DepartmentCode != null && a.DepartmentCode != "")
            .GroupBy(a => a.DepartmentCode!)
            .Select(g => new { Code = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Code, x => x.Count);

        var parentNames = await db.MstDepartments
            .ToDictionaryAsync(d => d.DepartmentCode, d => d.DepartmentName);

        return new MstDepartmentPage(items, total, page, pageSize, agentCounts, parentNames);
    }

    public Task<MstDepartment?> GetByCodeAsync(string departmentCode)
    {
        if (string.IsNullOrWhiteSpace(departmentCode)) return Task.FromResult<MstDepartment?>(null);
        var code = departmentCode.Trim();
        return db.MstDepartments.FirstOrDefaultAsync(x => x.DepartmentCode == code);
    }

    public Task<List<MstDepartment>> ListAllAsync() =>
        db.MstDepartments.OrderBy(x => x.DepartmentCode).AsNoTracking().ToListAsync();

    public Task<int> CountUsersInDepartmentAsync(string departmentCode)
    {
        if (string.IsNullOrWhiteSpace(departmentCode)) return Task.FromResult(0);
        var code = departmentCode.Trim();
        return db.Agents.CountAsync(a => a.DepartmentCode == code);
    }

    private async Task<bool> CreatesCycleAsync(string departmentCode, string candidateParentCode)
    {
        var all = await db.MstDepartments
            .Select(d => new { d.DepartmentCode, d.ParentCode })
            .ToDictionaryAsync(d => d.DepartmentCode, d => d.ParentCode);

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { departmentCode };
        var cur = candidateParentCode;
        while (!string.IsNullOrWhiteSpace(cur))
        {
            if (!visited.Add(cur)) return true;
            if (!all.TryGetValue(cur, out var next) || string.IsNullOrWhiteSpace(next)) break;
            cur = next;
        }
        return false;
    }

    public async Task<MstDepartmentResult> CreateAsync(MstDepartment model, string currentUser)
    {
        if (model == null)
            return new(false, 400, MstDepartmentErr.Mst_Department_Create_InvalidInput, "Dữ liệu phòng ban không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.OrgCode))
            return new(false, 400, MstDepartmentErr.Mst_Department_Create_InvalidOrgID, "Mã tổ chức (OrgCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.DepartmentCode))
            return new(false, 400, MstDepartmentErr.Mst_Department_Create_InvalidInput, "Mã phòng ban (DepartmentCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(model.DepartmentName))
            return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentName, "Tên phòng ban (DepartmentName) không được để trống.");

        var orgCode = model.OrgCode.Trim();
        var code = model.DepartmentCode.Trim();
        var name = model.DepartmentName.Trim();
        if (orgCode.Length > 50 || code.Length > 50)
            return new(false, 400, MstDepartmentErr.Mst_Department_Create_InvalidInput, "OrgCode và DepartmentCode tối đa 50 ký tự.");
        if (name.Length > 250)
            return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentName, "Tên phòng ban tối đa 250 ký tự.");

        if (!MstDepartmentConst.ValidStatuses.Contains(model.Status))
            return new(false, 400, MstDepartmentErr.Mst_Department_Create_InvalidInput, $"Trạng thái '{model.Status}' không hợp lệ (0/1).");

        if (await db.MstDepartments.AnyAsync(x => x.DepartmentCode == code))
            return new(false, 409, MstDepartmentErr.Mst_Department_CheckDB_DepartmentCodeExist, $"Mã phòng ban '{code}' đã tồn tại.");

        var parent = string.IsNullOrWhiteSpace(model.ParentCode) ? null : model.ParentCode.Trim();
        if (parent != null)
        {
            if (string.Equals(parent, code, StringComparison.OrdinalIgnoreCase))
                return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, "Phòng ban cấp trên không thể là chính nó.");
            if (!await db.MstDepartments.AnyAsync(x => x.DepartmentCode == parent))
                return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, $"Không tìm thấy phòng ban cấp trên '{parent}'.");
        }

        model.OrgCode = orgCode;
        model.DepartmentCode = code;
        model.DepartmentName = name;
        model.ParentCode = parent;
        model.Desc = string.IsNullOrWhiteSpace(model.Desc) ? null : model.Desc.Trim();
        model.NNTCode = string.IsNullOrWhiteSpace(model.NNTCode) ? null : model.NNTCode.Trim();
        model.CreatedBy = currentUser;
        model.CreatedDate = DateTime.Now;
        model.ModifiedBy = null;
        model.ModifiedDate = null;

        db.MstDepartments.Add(model);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã tạo phòng ban '{model.DepartmentCode}'.", model);
    }

    public async Task<MstDepartmentResult> UpdateAsync(string departmentCode, MstDepartmentUpdateReq req, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(departmentCode))
            return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidInput, "Thiếu mã phòng ban.");

        var existing = await GetByCodeAsync(departmentCode);
        if (existing == null)
            return new(false, 404, MstDepartmentErr.Mst_Department_CheckDB_DepartmentCodeNotFound, $"Không tìm thấy phòng ban '{departmentCode}'.");

        if (req.OrgCode != null)
        {
            if (string.IsNullOrWhiteSpace(req.OrgCode))
                return new(false, 400, MstDepartmentErr.Mst_Department_Create_InvalidOrgID, "OrgCode không được để trống.");
            if (req.OrgCode.Trim().Length > 50)
                return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidInput, "OrgCode tối đa 50 ký tự.");
        }

        if (req.DepartmentName != null)
        {
            if (string.IsNullOrWhiteSpace(req.DepartmentName))
                return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentName, "Tên phòng ban không được để trống.");
            if (req.DepartmentName.Trim().Length > 250)
                return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentName, "Tên phòng ban tối đa 250 ký tự.");
        }

        if (req.ParentCode != null)
        {
            var parent = req.ParentCode.Trim();
            if (!string.IsNullOrEmpty(parent))
            {
                if (string.Equals(parent, existing.DepartmentCode, StringComparison.OrdinalIgnoreCase))
                    return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, "Phòng ban cấp trên không thể là chính nó.");
                if (!await db.MstDepartments.AnyAsync(x => x.DepartmentCode == parent))
                    return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, $"Không tìm thấy phòng ban cấp trên '{parent}'.");
                if (await CreatesCycleAsync(existing.DepartmentCode, parent))
                    return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidDepartmentCodeParent, $"Không thể chọn '{parent}' vì gây vòng lặp phân cấp.");
            }
        }

        if (req.Status.HasValue && !MstDepartmentConst.ValidStatuses.Contains(req.Status.Value))
            return new(false, 400, MstDepartmentErr.Mst_Department_Update_InvalidInput, $"Trạng thái '{req.Status.Value}' không hợp lệ (0/1).");

        if (req.OrgCode != null) existing.OrgCode = req.OrgCode.Trim();
        if (req.DepartmentName != null) existing.DepartmentName = req.DepartmentName.Trim();
        if (req.ParentCode != null) existing.ParentCode = string.IsNullOrWhiteSpace(req.ParentCode) ? null : req.ParentCode.Trim();
        if (req.Desc != null) existing.Desc = string.IsNullOrWhiteSpace(req.Desc) ? null : req.Desc.Trim();
        if (req.Status.HasValue) existing.Status = req.Status.Value;
        if (req.NNTCode != null) existing.NNTCode = string.IsNullOrWhiteSpace(req.NNTCode) ? null : req.NNTCode.Trim();
        existing.ModifiedBy = currentUser;
        existing.ModifiedDate = DateTime.Now;

        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã cập nhật phòng ban '{existing.DepartmentCode}'.", existing);
    }

    public async Task<MstDepartmentResult> DeleteAsync(string departmentCode)
    {
        if (string.IsNullOrWhiteSpace(departmentCode))
            return new(false, 400, MstDepartmentErr.Mst_Department_Delete_InvalidInput, "Thiếu mã phòng ban.");

        var existing = await GetByCodeAsync(departmentCode);
        if (existing == null)
            return new(false, 404, MstDepartmentErr.Mst_Department_CheckDB_DepartmentCodeNotFound, $"Không tìm thấy phòng ban '{departmentCode}'.");

        if (await db.MstDepartments.AnyAsync(x => x.ParentCode == existing.DepartmentCode))
            return new(false, 409, MstDepartmentErr.Mst_Department_Delete_DepartmentCode_IsDepartmentCodeParent,
                $"Không thể xóa phòng ban '{existing.DepartmentCode}' vì đang là cấp trên của phòng ban khác.");

        var userCount = await db.Agents.CountAsync(a => a.DepartmentCode == existing.DepartmentCode);
        if (userCount > 0)
            return new(false, 409, MstDepartmentErr.Mst_Department_Delete_DepartmentCode_DtimeUsedExist,
                $"Không thể xóa phòng ban '{existing.DepartmentCode}' vì đang có {userCount} nhân viên trực thuộc.");

        db.MstDepartments.Remove(existing);
        await db.SaveChangesAsync();
        return new(true, 200, null, $"Đã xóa phòng ban '{existing.DepartmentCode}'.");
    }
}
