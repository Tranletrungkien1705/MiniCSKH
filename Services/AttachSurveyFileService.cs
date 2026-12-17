using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

public record FileSvUpdateReq(
    string? FileFullName = null,
    string? FileType = null,
    string? FileUrl = null,
    string? RefNo = null,
    string? RefType = null,
    bool? FlagIsDeleted = null,
    bool? FlagIsRecycle = null);

public interface IAttachSurveyFileService
{
    Task<List<CpnSurveyTicketCustomField>> ListCustomFieldsAsync(string? cpnSvTicketCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicketCustomField? Data)> AddCustomFieldAsync(CpnSurveyTicketCustomField model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomFieldAsync(int id);

    Task<List<CpnSurveyTicketETAttachFile>> ListSurveyAttachmentsAsync(string? cpnSvTicketCode = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicketETAttachFile? Data)> AddSurveyAttachmentAsync(CpnSurveyTicketETAttachFile model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSurveyAttachmentAsync(int id);

    Task<List<BizAttachFile>> ListBizFilesAsync(string? bizAttachType = null, string? bizAttachCode = null, string? md5 = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, BizAttachFile? Data)> AddBizFileAsync(BizAttachFile model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizFileAsync(int id);

    Task<List<FileSvFile>> ListFileSvAsync(string? fileId = null, string? refNo = null, string? md5 = null);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, FileSvFile? Data)> CreateFileSvAsync(FileSvFile model, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, FileSvFile? Data)> UpdateFileSvAsync(string fileId, FileSvUpdateReq req, string user);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFileSvAsync(string fileId);
}

public class AttachSurveyFileService(AppDbContext db) : IAttachSurveyFileService
{
    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    public async Task<List<CpnSurveyTicketCustomField>> ListCustomFieldsAsync(string? cpnSvTicketCode = null)
    {
        var q = db.CpnSurveyTicketCustomFields.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(cpnSvTicketCode)) { var c = cpnSvTicketCode.Trim(); q = q.Where(x => x.CpnSvTicketCode == c); }
        return await q.OrderBy(x => x.CpnSvTicketCode).ThenBy(x => x.OrderIdx).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicketCustomField? Data)> AddCustomFieldAsync(CpnSurveyTicketCustomField model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CpnSvTicketCode))
            return (false, 400, AttachSurveyFileErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "CpnSvTicketCode không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.ColCode) || string.IsNullOrWhiteSpace(model.ColCaption))
            return (false, 400, AttachSurveyFileErr.Cpn_SurveyTicket_Save_Cpn_SurveyTicketCustomFieldTblInvalid, "ColCode và ColCaption là bắt buộc.", null);

        var row = new CpnSurveyTicketCustomField
        {
            CpnSvTicketCode = model.CpnSvTicketCode.Trim(),
            ColCode = model.ColCode.Trim(),
            NetworkID = model.NetworkID?.Trim(),
            ColDataType = string.IsNullOrWhiteSpace(model.ColDataType) ? "TEXT" : model.ColDataType.Trim(),
            ColCaption = model.ColCaption.Trim(),
            JsonListOption = model.JsonListOption?.Trim(),
            OrderIdx = model.OrderIdx,
            FlagIsColDynamic = model.FlagIsColDynamic,
            FlagIsNotNull = model.FlagIsNotNull,
            FlagActive = model.FlagActive,
            DTimeUsed = model.DTimeUsed?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.CpnSurveyTicketCustomFields.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã thêm trường khảo sát '{row.ColCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteCustomFieldAsync(int id)
    {
        var row = await db.CpnSurveyTicketCustomFields.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, AttachSurveyFileErr.Cpn_SurveyTicket_Save_Cpn_SurveyTicketCustomFieldTblNotFound, $"Không tìm thấy CustomField #{id}.");
        db.CpnSurveyTicketCustomFields.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa CustomField #{id}.");
    }

    public async Task<List<CpnSurveyTicketETAttachFile>> ListSurveyAttachmentsAsync(string? cpnSvTicketCode = null)
    {
        var q = db.CpnSurveyTicketETAttachFiles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(cpnSvTicketCode)) { var c = cpnSvTicketCode.Trim(); q = q.Where(x => x.CpnSvTicketCode == c); }
        return await q.OrderBy(x => x.CpnSvTicketCode).ThenBy(x => x.Idx).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, CpnSurveyTicketETAttachFile? Data)> AddSurveyAttachmentAsync(CpnSurveyTicketETAttachFile model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.CpnSvTicketCode))
            return (false, 400, AttachSurveyFileErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, "CpnSvTicketCode là bắt buộc.", null);
        if (string.IsNullOrWhiteSpace(model.FileName))
            return (false, 400, AttachSurveyFileErr.Cpn_SurveyTicket_Save_InvalidFileName, "FileName không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.FilePath))
            return (false, 400, AttachSurveyFileErr.Cpn_SurveyTicket_Save_InvalidFilePath, "FilePath không được trống.", null);

        var row = new CpnSurveyTicketETAttachFile
        {
            CpnSvTicketCode = model.CpnSvTicketCode.Trim(),
            Idx = model.Idx > 0 ? model.Idx : 1,
            NetworkID = model.NetworkID?.Trim(),
            SrcOrgID = string.IsNullOrWhiteSpace(model.SrcOrgID) ? "ORG_DEFAULT" : model.SrcOrgID.Trim(),
            FileName = model.FileName.Trim(),
            FilePath = model.FilePath.Trim(),
            FileType = model.FileType?.Trim(),
            FileSize = Math.Max(0, model.FileSize),
            FileMD5Hash = model.FileMD5Hash?.Trim(),
            LogLUDTimeUTC = NowStr(),
            LogLUBy = user
        };
        db.CpnSurveyTicketETAttachFiles.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã đính kèm '{row.FileName}' vào khảo sát '{row.CpnSvTicketCode}'.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteSurveyAttachmentAsync(int id)
    {
        var row = await db.CpnSurveyTicketETAttachFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, AttachSurveyFileErr.Cpn_SurveyTicket_Save_Cpn_SurveyTicketETAttachFileTblNotFound, $"Không tìm thấy đính kèm #{id}.");
        db.CpnSurveyTicketETAttachFiles.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa đính kèm #{id}.");
    }

    public async Task<List<BizAttachFile>> ListBizFilesAsync(string? bizAttachType = null, string? bizAttachCode = null, string? md5 = null)
    {
        var q = db.BizAttachFiles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(bizAttachType)) { var t = bizAttachType.Trim(); q = q.Where(x => x.BizAttachType == t); }
        if (!string.IsNullOrWhiteSpace(bizAttachCode)) { var c = bizAttachCode.Trim(); q = q.Where(x => x.BizAttachCode == c); }
        if (!string.IsNullOrWhiteSpace(md5)) { var m = md5.Trim(); q = q.Where(x => x.FileMD5Hash == m); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, BizAttachFile? Data)> AddBizFileAsync(BizAttachFile model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.FileName) || string.IsNullOrWhiteSpace(model.FilePath) || string.IsNullOrWhiteSpace(model.BizAttachCode))
            return (false, 400, AttachSurveyFileErr.Biz_AttachFile_GetByFileMD5Hash_Input_BizAttachFileTblNotFound, "FileName, FilePath và BizAttachCode là bắt buộc.", null);
        var now = NowStr();
        var row = new BizAttachFile
        {
            FileName = model.FileName.Trim(),
            FileMD5Hash = string.IsNullOrWhiteSpace(model.FileMD5Hash) ? Guid.NewGuid().ToString("N") : model.FileMD5Hash.Trim(),
            FilePath = model.FilePath.Trim(),
            UploadDTime = model.UploadDTime?.Trim() ?? now,
            BizAttachType = string.IsNullOrWhiteSpace(model.BizAttachType) ? "ATTICKET" : model.BizAttachType.Trim(),
            BizAttachCode = model.BizAttachCode.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = user
        };
        db.BizAttachFiles.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã gắn file '{row.FileName}' vào {row.BizAttachType}:{row.BizAttachCode}.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteBizFileAsync(int id)
    {
        var row = await db.BizAttachFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null) return (false, 404, AttachSurveyFileErr.Biz_AttachFile_GetByFileMD5Hash, $"Không tìm thấy BizAttachFile #{id}.");
        db.BizAttachFiles.Remove(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa BizAttachFile #{id}.");
    }

    public async Task<List<FileSvFile>> ListFileSvAsync(string? fileId = null, string? refNo = null, string? md5 = null)
    {
        var q = db.FileSvFiles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(fileId)) { var id = fileId.Trim(); q = q.Where(x => x.FileId == id); }
        if (!string.IsNullOrWhiteSpace(refNo)) { var r = refNo.Trim(); q = q.Where(x => x.RefNo == r); }
        if (!string.IsNullOrWhiteSpace(md5)) { var m = md5.Trim(); q = q.Where(x => x.FileMD5Hash == m); }
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, FileSvFile? Data)> CreateFileSvAsync(FileSvFile model, string user)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.FileId))
            return (false, 400, AttachSurveyFileErr.FileSv_File_Create_InvalidFileId, "FileId không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.FileFullName))
            return (false, 400, AttachSurveyFileErr.FileSv_File_Create_InvalidFileFullName, "FileFullName không được trống.", null);
        if (string.IsNullOrWhiteSpace(model.FileType))
            return (false, 400, AttachSurveyFileErr.FileSv_File_Create_InvalidFileType, "FileType không được trống.", null);

        var fid = model.FileId.Trim();
        if (await db.FileSvFiles.AnyAsync(x => x.FileId == fid))
            return (false, 409, AttachSurveyFileErr.FileSv_File_CheckDB_FileExist, $"File '{fid}' đã tồn tại.", null);

        var now = NowStr();
        var row = new FileSvFile
        {
            FileId = fid,
            NodeID = model.NodeID?.Trim() ?? "NODE_01",
            NetworkID = model.NetworkID?.Trim(),
            SolutionCode = model.SolutionCode?.Trim() ?? "SKYCS",
            FileUrlLocal = model.FileUrlLocal?.Trim(),
            FileUrlFS = model.FileUrlFS?.Trim(),
            FileFullName = model.FileFullName.Trim(),
            FileType = model.FileType.Trim(),
            FileSize = Math.Max(0, model.FileSize),
            FileContent = model.FileContent,
            RefNo = model.RefNo?.Trim(),
            RefType = model.RefType?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = user,
            LUDTimeUTC = now,
            LUBy = user,
            LogLUDTimeUTC = now,
            LogLUBy = user,
            FileUrl = model.FileUrl?.Trim(),
            Idx = model.Idx > 0 ? model.Idx : 1,
            FileMD5Hash = model.FileMD5Hash?.Trim(),
            FlagIsDeleted = model.FlagIsDeleted,
            FlagIsRecycle = model.FlagIsRecycle
        };
        db.FileSvFiles.Add(row);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã đăng ký file '{fid}' trên FileServer.", row);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, FileSvFile? Data)> UpdateFileSvAsync(string fileId, FileSvUpdateReq req, string user)
    {
        var fid = fileId?.Trim() ?? "";
        var item = await db.FileSvFiles.FirstOrDefaultAsync(x => x.FileId == fid);
        if (item == null)
            return (false, 404, AttachSurveyFileErr.FileSv_File_CheckDB_FileNotFound, $"Không tìm thấy file '{fid}'.", null);

        var now = NowStr();
        if (req.FileFullName != null && !string.IsNullOrWhiteSpace(req.FileFullName)) item.FileFullName = req.FileFullName.Trim();
        if (req.FileType != null && !string.IsNullOrWhiteSpace(req.FileType)) item.FileType = req.FileType.Trim();
        if (req.FileUrl != null) item.FileUrl = string.IsNullOrWhiteSpace(req.FileUrl) ? null : req.FileUrl.Trim();
        if (req.RefNo != null) item.RefNo = string.IsNullOrWhiteSpace(req.RefNo) ? null : req.RefNo.Trim();
        if (req.RefType != null) item.RefType = string.IsNullOrWhiteSpace(req.RefType) ? null : req.RefType.Trim();
        if (req.FlagIsDeleted.HasValue) item.FlagIsDeleted = req.FlagIsDeleted.Value;
        if (req.FlagIsRecycle.HasValue) item.FlagIsRecycle = req.FlagIsRecycle.Value;
        item.UpdDTimeUTC = now;
        item.UpdBy = user;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = user;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật file '{fid}'.", item);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message)> DeleteFileSvAsync(string fileId)
    {
        var fid = fileId?.Trim() ?? "";
        var item = await db.FileSvFiles.FirstOrDefaultAsync(x => x.FileId == fid);
        if (item == null)
            return (false, 404, AttachSurveyFileErr.FileSv_File_CheckDB_FileNotFound, $"Không tìm thấy file '{fid}'.");
        db.FileSvFiles.Remove(item);
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã xóa file '{fid}'.");
    }
}
