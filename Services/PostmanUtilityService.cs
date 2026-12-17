using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;

namespace MiniCSKH.Services;

/// <summary>Mã lỗi canonical port 1:1 cho 6 nhóm endpoint tiện ích Postman (Error.idN.SkyCS.*.cs).</summary>
public static class PostmanUtilityErr
{
    public const string Cpn_Campaign_Import_InvalidExcelFile = "ErridnSkyCS.Cpn_Campaign_Import_InvalidExcelFile";
    public const string Cpn_Campaign_Import_InvalidExcelFileEmpty = "ErridnSkyCS.Cpn_Campaign_Import_InvalidExcelFileEmpty";
    public const string Cpn_Campaign_Import_InvalidCustomerPhoneNo1 = "ErridnSkyCS.Cpn_Campaign_Import_InvalidCustomerPhoneNo1";
    public const string Mst_CustomerNNT_Create_InvalidCustomerNNTCode = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidCustomerNNTCode";
    public const string Mst_CustomerNNT_Create_InvalidCustomerNNTName = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidCustomerNNTName";
    public const string Mst_CustomerNNT_Create_InvalidContactEmail = "ErridnSkyCS.Mst_CustomerNNT_Create_InvalidContactEmail";
    public const string Mst_CustomerNNT_CheckDB_CustomerNNTExist = "ErridnSkyCS.Mst_CustomerNNT_CheckDB_CustomerNNTExist";
    public const string Mst_CustomerGroup_Create_InvalidInput = "ErridnSkyCS.Mst_CustomerGroup_Create_InvalidInput";

    public const string Rpt_SLA_InvalidCreateDTimeFrom = "ErridnSkyCS.Rpt_SLA_InvalidCreateDTimeFrom";
    public const string Rpt_SLA_InvalidCreateDTimeTo = "ErridnSkyCS.Rpt_SLA_InvalidCreateDTimeTo";
    public const string Rpt_SLA_InvalidCreateDTimePeriodFromTo = "ErridnSkyCS.Rpt_SLA_InvalidCreateDTimePeriodFromTo";

    public const string Rpt_CriteriaCreditFund_InvalidCreateDateFrom = "ErridnSkyCS.Rpt_CriteriaCreditFund_InvalidCreateDateFrom";
    public const string Rpt_CriteriaCreditFund_InvalidCreateDateTo = "ErridnSkyCS.Rpt_CriteriaCreditFund_InvalidCreateDateTo";
    public const string Rpt_CriteriaCreditFund_InvalidCreateDatePeriodFromTo = "ErridnSkyCS.Rpt_CriteriaCreditFund_InvalidCreateDatePeriodFromTo";

    public const string Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCFrom = "ErridnSkyCS.Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCFrom";
    public const string Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCTo = "ErridnSkyCS.Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCTo";
    public const string Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidViolateOrgType = "ErridnSkyCs.Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidViolateOrgType";
    public const string Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidOrgIDCondition = "ErridnSkyCs.Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidOrgIDCondition";
}

public record MstCustomerImportItem(
    string? CustomerCode = null,
    string? CustomerName = null,
    string? Phone = null,
    string? Email = null,
    string? Address = null,
    int? Status = null);

public record MstCustomerExportFilter(
    string? CustomerCode = null,
    string? Phone = null,
    string? FlagActive = null,
    int? Status = null,
    string? Keyword = null,
    string? Format = "csv");

public record RptSlaSearchReq(
    string? CustomerName = null,
    string? CustomerPhoneNo = null,
    string? CustomerEmail = null,
    string? CustomerCompany = null,
    string? TicketTypeConditionList = null,
    string? TicketCustomTypeConditionList = null,
    string? AgentCodeConditionList = null,
    string? DepartmentCodeConditionList = null,
    string? OrgIDConditionList = null,
    string? CreateDTimeUTCFrom = null,
    string? CreateDTimeUTCTo = null,
    string? CustomerCodeSys = null,
    string? Keyword = null,
    int Page = 1,
    int PageSize = 20);

public record RptSlaItemDto(
    string TicketID,
    string TicketName,
    string TicketStatus,
    string TicketType,
    string? CustomerCodeSys,
    string? CustomerName,
    string? CustomerPhoneNo,
    string? AgentCode,
    string? AgentName,
    string? DepartmentCode,
    int? SLAID,
    string? SLALevel,
    string? SLAName,
    int FirstResTime,
    int ResolutionTime,
    int ProcessTime,
    bool FlagOutOfDate,
    bool FlagNotRespondingSLA,
    string SlaStatus,
    string CreateDTimeUTC);

public record RptSlaSummaryDto(int Total, int MetSla, int BreachedSla, double SlaRatePercent);

public record RptMissedCallsExportReq(
    string? AgentCode = null,
    string? CallType = null,
    string? Keyword = null,
    string? CreateDTimeUTCFrom = null,
    string? CreateDTimeUTCTo = null);

public record RptOverdueByAgentSearchReq(
    string? FlagProcessingOverdue = null,
    string? OrgIDConditionList = null,
    string? TicketTypeConditionList = null,
    string? AgentCodeConditionList = null,
    string? CreateDTimeUTCFrom = null,
    string? CreateDTimeUTCTo = null,
    int? ProcessTimeFrom = null,
    int? ProcessTimeTo = null,
    string? ViolateOrgType = null,
    string? Keyword = null,
    int Page = 1,
    int PageSize = 20);

public record OverdueByAgentSummaryRow(
    string AgentCode,
    string AgentName,
    string DepartmentCode,
    int TotalTickets,
    int OverdueTickets,
    int ProcessingTickets,
    double AvgProcessTime,
    double OverduePercent);

public record GuestSearchReq(
    string? GuestCode = null,
    string? GuestName = null,
    string? GuestEmail = null,
    string? GuestPhone = null,
    string? Keyword = null,
    int Page = 1,
    int PageSize = 20);

public record GuestItemDto(
    string GuestCode,
    string GuestName,
    string? GuestEmail,
    string? GuestPhone,
    string? Address,
    string SourceType);

public record AccInosAccountUpdateReq(
    string? SrcUserId = null,
    string? Email = null,
    string? Name = null,
    string? Phone = null,
    string? Language = null,
    int? TimeZone = null,
    string? Avatar = null,
    string? ThirdPartyInfoJson = null,
    string? Password = null,
    string? Ft_Cols_Upd = null);

public interface IPostmanUtilityService
{
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MstCustomer> Data)> ImportCustomersAsync(
        IEnumerable<MstCustomerImportItem> rows, string currentUser);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MstCustomer> Data)> ImportCustomersCsvAsync(
        string csvContent, string currentUser);
    Task<(List<MstCustomer> Items, byte[] CsvBytes, string FileName)> ExportCustomersAsync(MstCustomerExportFilter filter);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<RptSlaItemDto> Items, int Total, int Page, int PageSize, RptSlaSummaryDto? Summary)> SearchRptSlaAsync(
        RptSlaSearchReq req, bool forExport = false);
    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, byte[] CsvBytes, string FileName)> ExportRptSlaAsync(
        RptSlaSearchReq req);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, byte[] CsvBytes, string FileName)> ExportMissedCallsAsync(
        RptMissedCallsExportReq req);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<OverdueByAgentSummaryRow> ByAgent, List<RptSlaItemDto> Items, int Total, int Page, int PageSize)> SearchOverdueByAgentAsync(
        RptOverdueByAgentSearchReq req);

    Task<(List<GuestItemDto> Items, int Total, int Page, int PageSize)> SearchGuestAsync(GuestSearchReq req);

    Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUser? Data)> UpdateAccInosAccountAsync(
        AccInosAccountUpdateReq req, string currentUser);
}

public partial class PostmanUtilityService(AppDbContext db) : IPostmanUtilityService
{
    private static string MauLike(string q) =>
        "%" + q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    private static string NowStr() => DateTime.Now.ToString(SkyCsService.DangThoiGian);

    [GeneratedRegex(@"^(\+?\d{8,15}|0\d{8,12})$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    private static string EscCsv(object? v)
    {
        var s = v?.ToString() ?? "";
        if (s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }

    private static byte[] ToUtf8BomBytes(string content)
    {
        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(content);
        var bytes = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, bytes, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, bytes, preamble.Length, body.Length);
        return bytes;
    }

    private static List<string> SplitCsvRow(string line)
    {
        var cols = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                    else inQuotes = false;
                }
                else sb.Append(c);
            }
            else
            {
                if (c == '"') inQuotes = true;
                else if (c == ',') { cols.Add(sb.ToString().Trim()); sb.Clear(); }
                else sb.Append(c);
            }
        }
        cols.Add(sb.ToString().Trim());
        return cols;
    }

    public Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MstCustomer> Data)> ImportCustomersCsvAsync(
        string csvContent, string currentUser)
    {
        if (string.IsNullOrWhiteSpace(csvContent))
            return Task.FromResult<(bool, int, string?, string, List<MstCustomer>)>(
                (false, 400, PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFileEmpty, "File CSV rỗng.", []));

        var cleaned = csvContent.TrimStart('\uFEFF');
        var lines = cleaned.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();
        if (lines.Count == 0)
            return Task.FromResult<(bool, int, string?, string, List<MstCustomer>)>(
                (false, 400, PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFileEmpty, "File CSV không có dữ liệu.", []));

        int startIdx = 0;
        var firstCols = SplitCsvRow(lines[0]);
        if (firstCols.Count >= 2 &&
            string.Equals(firstCols[0], "CustomerCode", StringComparison.OrdinalIgnoreCase))
        {
            startIdx = 1;
        }

        var list = new List<MstCustomerImportItem>();
        for (int i = startIdx; i < lines.Count; i++)
        {
            var cols = SplitCsvRow(lines[i]);
            int? st = null;
            if (cols.Count > 5 && !string.IsNullOrWhiteSpace(cols[5]))
            {
                if (!int.TryParse(cols[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                {
                    return Task.FromResult<(bool, int, string?, string, List<MstCustomer>)>(
                        (false, 400, PostmanUtilityErr.Mst_CustomerGroup_Create_InvalidInput, $"Dòng {i + 1}: Status '{cols[5]}' không hợp lệ.", []));
                }
                st = parsed;
            }
            list.Add(new MstCustomerImportItem(
                CustomerCode: cols.ElementAtOrDefault(0),
                CustomerName: cols.ElementAtOrDefault(1),
                Phone: cols.ElementAtOrDefault(2),
                Email: cols.ElementAtOrDefault(3),
                Address: cols.ElementAtOrDefault(4),
                Status: st));
        }

        return ImportCustomersAsync(list, currentUser);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<MstCustomer> Data)> ImportCustomersAsync(
        IEnumerable<MstCustomerImportItem> rows, string currentUser)
    {
        var input = rows?.ToList() ?? [];
        if (input.Count == 0)
            return (false, 400, PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFileEmpty, "Danh sách import khách hàng rỗng.", []);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var entities = new List<MstCustomer>();

            for (int idx = 0; idx < input.Count; idx++)
            {
                var r = input[idx];
                var rowNo = idx + 1;
                if (r == null || string.IsNullOrWhiteSpace(r.CustomerCode))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return (false, 400, PostmanUtilityErr.Mst_CustomerNNT_Create_InvalidCustomerNNTCode, $"Dòng {rowNo}: CustomerCode bắt buộc.", []);
                }
                if (string.IsNullOrWhiteSpace(r.CustomerName))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return (false, 400, PostmanUtilityErr.Mst_CustomerNNT_Create_InvalidCustomerNNTName, $"Dòng {rowNo}: CustomerName bắt buộc.", []);
                }

                var code = r.CustomerCode.Trim();
                var name = r.CustomerName.Trim();
                if (code.Length > 50 || name.Length > 250)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return (false, 400, PostmanUtilityErr.Mst_CustomerGroup_Create_InvalidInput, $"Dòng {rowNo}: CustomerCode tối đa 50 / CustomerName tối đa 250 ký tự.", []);
                }

                var status = r.Status ?? MstCustomerConst.STATUS_ACTIVE;
                if (!MstCustomerConst.ValidStatuses.Contains(status))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return (false, 400, PostmanUtilityErr.Mst_CustomerGroup_Create_InvalidInput, $"Dòng {rowNo}: Status '{status}' không hợp lệ (0/1).", []);
                }

                if (!string.IsNullOrWhiteSpace(r.Phone))
                {
                    var cleanPhone = Regex.Replace(r.Phone.Trim(), @"[\s\-\.\(\)]", "");
                    if (!PhoneRegex().IsMatch(cleanPhone))
                    {
                        await tx.RollbackAsync();
                        db.ChangeTracker.Clear();
                        return (false, 400, PostmanUtilityErr.Cpn_Campaign_Import_InvalidCustomerPhoneNo1, $"Dòng {rowNo}: SĐT '{r.Phone}' không hợp lệ.", []);
                    }
                }

                if (!string.IsNullOrWhiteSpace(r.Email) && !EmailRegex().IsMatch(r.Email.Trim()))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return (false, 400, PostmanUtilityErr.Mst_CustomerNNT_Create_InvalidContactEmail, $"Dòng {rowNo}: Email '{r.Email}' không hợp lệ.", []);
                }

                if (!seenCodes.Add(code) || await db.MstCustomers.AnyAsync(x => x.CustomerCode == code))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return (false, 409, PostmanUtilityErr.Mst_CustomerNNT_CheckDB_CustomerNNTExist, $"Dòng {rowNo}: Mã khách hàng '{code}' đã tồn tại hoặc bị trùng trong file.", []);
                }

                entities.Add(new MstCustomer
                {
                    CustomerCode = code,
                    CustomerName = name,
                    Phone = string.IsNullOrWhiteSpace(r.Phone) ? null : r.Phone.Trim(),
                    Email = string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim(),
                    Address = string.IsNullOrWhiteSpace(r.Address) ? null : r.Address.Trim(),
                    Status = status,
                    CreatedBy = currentUser,
                    CreatedDate = DateTime.Now
                });
            }

            db.MstCustomers.AddRange(entities);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, 200, null, $"Đã import thành công {entities.Count} khách hàng.", entities);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<(List<MstCustomer> Items, byte[] CsvBytes, string FileName)> ExportCustomersAsync(MstCustomerExportFilter filter)
    {
        filter ??= new MstCustomerExportFilter();
        var q = db.MstCustomers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.CustomerCode))
        {
            var code = filter.CustomerCode.Trim();
            q = q.Where(x => x.CustomerCode == code);
        }
        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            var pat = MauLike(filter.Phone);
            q = q.Where(x => x.Phone != null && EF.Functions.Like(x.Phone, pat, "\\"));
        }
        if (filter.Status.HasValue)
        {
            q = q.Where(x => x.Status == filter.Status.Value);
        }
        else if (filter.FlagActive is "0" or "1")
        {
            var st = filter.FlagActive == "1" ? MstCustomerConst.STATUS_ACTIVE : MstCustomerConst.STATUS_INACTIVE;
            q = q.Where(x => x.Status == st);
        }
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var pat = MauLike(filter.Keyword);
            q = q.Where(x =>
                EF.Functions.Like(x.CustomerCode, pat, "\\") ||
                EF.Functions.Like(x.CustomerName, pat, "\\") ||
                (x.Phone != null && EF.Functions.Like(x.Phone, pat, "\\")) ||
                (x.Email != null && EF.Functions.Like(x.Email, pat, "\\")));
        }

        var items = await q.OrderBy(x => x.CustomerCode).AsNoTracking().ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("CustomerCode,CustomerName,Phone,Email,Address,Status,CreatedBy,CreatedDate");
        foreach (var c in items)
        {
            sb.AppendLine(string.Join(",",
                EscCsv(c.CustomerCode),
                EscCsv(c.CustomerName),
                EscCsv(c.Phone),
                EscCsv(c.Email),
                EscCsv(c.Address),
                c.Status,
                EscCsv(c.CreatedBy),
                EscCsv(c.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))));
        }

        return (items, ToUtf8BomBytes(sb.ToString()), $"Mst_Customer_{DateTime.Now:yyyyMMdd-HHmm}.csv");
    }

    private static List<string> SplitCond(string? raw) =>
        string.IsNullOrWhiteSpace(raw)
            ? []
            : raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToList();

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<RptSlaItemDto> Items, int Total, int Page, int PageSize, RptSlaSummaryDto? Summary)> SearchRptSlaAsync(
        RptSlaSearchReq req, bool forExport = false)
    {
        req ??= new RptSlaSearchReq();
        DateTime? fromDt = null;
        DateTime? toDt = null;
        if (!string.IsNullOrWhiteSpace(req.CreateDTimeUTCFrom))
        {
            if (!DateTime.TryParse(req.CreateDTimeUTCFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedFrom))
                return (false, 400, PostmanUtilityErr.Rpt_SLA_InvalidCreateDTimeFrom, "CreateDTimeUTCFrom không hợp lệ.", [], 0, 1, 20, null);
            fromDt = parsedFrom.Date;
        }
        if (!string.IsNullOrWhiteSpace(req.CreateDTimeUTCTo))
        {
            if (!DateTime.TryParse(req.CreateDTimeUTCTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedTo))
                return (false, 400, PostmanUtilityErr.Rpt_SLA_InvalidCreateDTimeTo, "CreateDTimeUTCTo không hợp lệ.", [], 0, 1, 20, null);
            toDt = parsedTo.Date;
        }
        if (fromDt.HasValue && toDt.HasValue && fromDt.Value > toDt.Value)
            return (false, 400, PostmanUtilityErr.Rpt_SLA_InvalidCreateDTimePeriodFromTo, "CreateDTimeUTCFrom không được lớn hơn CreateDTimeUTCTo.", [], 0, 1, 20, null);

        var q = db.EtTickets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(req.CustomerCodeSys))
        {
            var code = req.CustomerCodeSys.Trim();
            q = q.Where(x => x.CustomerCodeSys == code);
        }
        if (!string.IsNullOrWhiteSpace(req.CustomerName))
        {
            var pat = MauLike(req.CustomerName);
            q = q.Where(x => x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(req.CustomerPhoneNo))
        {
            var pat = MauLike(req.CustomerPhoneNo);
            q = q.Where(x => x.CustomerPhoneNo != null && EF.Functions.Like(x.CustomerPhoneNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(req.CustomerEmail))
        {
            var pat = MauLike(req.CustomerEmail);
            q = q.Where(x => x.CustomerEmail != null && EF.Functions.Like(x.CustomerEmail, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(req.CustomerCompany))
        {
            var pat = MauLike(req.CustomerCompany);
            var compCustQuery = db.EtTicketCustomers
                .Where(c => c.CustomerCompany != null && EF.Functions.Like(c.CustomerCompany, pat, "\\"));
            var mstCustQuery = db.MstCustomers
                .Where(m => EF.Functions.Like(m.CustomerName, pat, "\\"));
            q = q.Where(x =>
                compCustQuery.Any(c => c.TicketID == x.TicketID || (!string.IsNullOrEmpty(x.CustomerCodeSys) && c.CustomerCodeSys == x.CustomerCodeSys)) ||
                mstCustQuery.Any(m => m.CustomerCode == x.CustomerCodeSys || (x.CustomerCode != null && m.CustomerCode == x.CustomerCode)));
        }
        if (!string.IsNullOrWhiteSpace(req.Keyword))
        {
            var pat = MauLike(req.Keyword);
            q = q.Where(x =>
                EF.Functions.Like(x.TicketID, pat, "\\") ||
                EF.Functions.Like(x.TicketName, pat, "\\") ||
                (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat, "\\")));
        }

        var types = SplitCond(req.TicketTypeConditionList);
        if (types.Count > 0) q = q.Where(x => types.Contains(x.TicketType));

        var customTypes = SplitCond(req.TicketCustomTypeConditionList);
        if (customTypes.Count > 0) q = q.Where(x => x.TicketCustomType != null && customTypes.Contains(x.TicketCustomType));

        var agents = SplitCond(req.AgentCodeConditionList);
        if (agents.Count > 0) q = q.Where(x => agents.Contains(x.AgentCode));

        var depts = SplitCond(req.DepartmentCodeConditionList);
        if (depts.Count > 0) q = q.Where(x => depts.Contains(x.DepartmentCode));

        var orgs = SplitCond(req.OrgIDConditionList);
        if (orgs.Count > 0) q = q.Where(x => x.OrgIDCreate != null && orgs.Contains(x.OrgIDCreate));

        var rawTickets = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        if (fromDt.HasValue)
            rawTickets = rawTickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var dt) || dt.Date >= fromDt.Value).ToList();
        if (toDt.HasValue)
            rawTickets = rawTickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var dt) || dt.Date <= toDt.Value).ToList();

        var slaMap = (await db.Slas.AsNoTracking().ToListAsync()).ToDictionary(
            s => s.Id,
            s => string.IsNullOrWhiteSpace(s.Description) ? s.Level : $"{s.Level} - {s.Description}");

        var mapped = rawTickets.Select(t =>
        {
            var slaName = t.SLAID.HasValue && slaMap.TryGetValue(t.SLAID.Value, out var n) ? n : null;
            var breached = t.FlagNotRespondingSLA;
            return new RptSlaItemDto(
                t.TicketID,
                t.TicketName,
                t.TicketStatus,
                t.TicketType,
                t.CustomerCodeSys,
                t.CustomerName,
                t.CustomerPhoneNo,
                t.AgentCode,
                t.AgentName,
                t.DepartmentCode,
                t.SLAID,
                t.SLALevel,
                slaName,
                t.FirstResTime,
                t.ResolutionTime,
                t.ProcessTime,
                t.FlagOutOfDate,
                breached,
                breached ? "VI_PHAM" : "DAT",
                t.CreateDTimeUTC);
        }).ToList();

        var total = mapped.Count;
        var breachedCount = mapped.Count(x => x.FlagNotRespondingSLA);
        var metCount = total - breachedCount;
        var rate = total > 0 ? Math.Round(metCount * 100.0 / total, 1) : 100.0;
        var summary = new RptSlaSummaryDto(total, metCount, breachedCount, rate);

        var page = Math.Max(1, req.Page);
        var maxPageSize = forExport ? 2000 : 200;
        var pageSize = Math.Clamp(req.PageSize, 1, maxPageSize);
        var pageItems = mapped.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return (true, 200, null, "OK", pageItems, total, page, pageSize, summary);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, byte[] CsvBytes, string FileName)> ExportRptSlaAsync(
        RptSlaSearchReq req)
    {
        var fullReq = (req ?? new RptSlaSearchReq()) with { Page = 1, PageSize = 2000 };
        var res = await SearchRptSlaAsync(fullReq, forExport: true);
        if (!res.Ok)
            return (false, res.HttpStatus, res.ErrorCode, res.Message, [], "");

        var sb = new StringBuilder();
        sb.AppendLine("TicketID,TicketName,TicketStatus,TicketType,CustomerName,CustomerPhoneNo,AgentCode,AgentName,DepartmentCode,SLAID,SLAName,FirstResTime,ResolutionTime,ProcessTime,SlaStatus,CreateDTimeUTC");
        foreach (var r in res.Items)
        {
            sb.AppendLine(string.Join(",",
                EscCsv(r.TicketID),
                EscCsv(r.TicketName),
                EscCsv(r.TicketStatus),
                EscCsv(r.TicketType),
                EscCsv(r.CustomerName),
                EscCsv(r.CustomerPhoneNo),
                EscCsv(r.AgentCode),
                EscCsv(r.AgentName),
                EscCsv(r.DepartmentCode),
                r.SLAID?.ToString() ?? "",
                EscCsv(r.SLAName),
                r.FirstResTime,
                r.ResolutionTime,
                r.ProcessTime,
                EscCsv(r.SlaStatus),
                EscCsv(r.CreateDTimeUTC)));
        }
        return (true, 200, null, "OK", ToUtf8BomBytes(sb.ToString()), $"Rpt_SLA_{DateTime.Now:yyyyMMdd-HHmm}.csv");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, byte[] CsvBytes, string FileName)> ExportMissedCallsAsync(
        RptMissedCallsExportReq req)
    {
        req ??= new RptMissedCallsExportReq();
        DateTime? fromDt = null;
        DateTime? toDt = null;
        if (!string.IsNullOrWhiteSpace(req.CreateDTimeUTCFrom))
        {
            if (!DateTime.TryParse(req.CreateDTimeUTCFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var pf))
                return (false, 400, PostmanUtilityErr.Rpt_CriteriaCreditFund_InvalidCreateDateFrom, "CreateDTimeUTCFrom không hợp lệ.", [], "");
            fromDt = pf.Date;
        }
        if (!string.IsNullOrWhiteSpace(req.CreateDTimeUTCTo))
        {
            if (!DateTime.TryParse(req.CreateDTimeUTCTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var pt))
                return (false, 400, PostmanUtilityErr.Rpt_CriteriaCreditFund_InvalidCreateDateTo, "CreateDTimeUTCTo không hợp lệ.", [], "");
            toDt = pt.Date;
        }
        if (fromDt.HasValue && toDt.HasValue && fromDt.Value > toDt.Value)
            return (false, 400, PostmanUtilityErr.Rpt_CriteriaCreditFund_InvalidCreateDatePeriodFromTo, "CreateDTimeUTCFrom không được lớn hơn CreateDTimeUTCTo.", [], "");

        var q = db.RptMissedCalls.AsNoTracking();
        var agents = SplitCond(req.AgentCode);
        if (agents.Count > 0)
        {
            q = q.Where(x => x.AgentCode != null && agents.Contains(x.AgentCode));
        }
        if (!string.IsNullOrWhiteSpace(req.CallType))
        {
            var ct = req.CallType.Trim();
            q = q.Where(x => x.CallType == ct);
        }
        if (!string.IsNullOrWhiteSpace(req.Keyword))
        {
            var pat = MauLike(req.Keyword);
            q = q.Where(x =>
                EF.Functions.Like(x.CallId, pat, "\\") ||
                EF.Functions.Like(x.RemoteNumber, pat, "\\") ||
                (x.AgentName != null && EF.Functions.Like(x.AgentName, pat, "\\")));
        }

        var items = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        if (fromDt.HasValue)
            items = items.Where(x => !DateTime.TryParse(x.StartDTime, out var d) || d.Date >= fromDt.Value).ToList();
        if (toDt.HasValue)
            items = items.Where(x => !DateTime.TryParse(x.StartDTime, out var d) || d.Date <= toDt.Value).ToList();

        var sb = new StringBuilder();
        sb.AppendLine("CallId,SrcOrgID,RemoteNumber,AgentCode,AgentName,CallType,StartDTime,WaitTime,EndReason");
        foreach (var m in items)
        {
            sb.AppendLine(string.Join(",",
                EscCsv(m.CallId),
                EscCsv(m.SrcOrgID),
                EscCsv(m.RemoteNumber),
                EscCsv(m.AgentCode),
                EscCsv(m.AgentName),
                EscCsv(m.CallType),
                EscCsv(m.StartDTime),
                m.WaitTime,
                EscCsv(m.EndReason)));
        }

        return (true, 200, null, "OK", ToUtf8BomBytes(sb.ToString()), $"Rpt_MissedCalls_{DateTime.Now:yyyyMMdd-HHmm}.csv");
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, List<OverdueByAgentSummaryRow> ByAgent, List<RptSlaItemDto> Items, int Total, int Page, int PageSize)> SearchOverdueByAgentAsync(
        RptOverdueByAgentSearchReq req)
    {
        req ??= new RptOverdueByAgentSearchReq();

        if (!string.IsNullOrWhiteSpace(req.ViolateOrgType))
        {
            var vt = req.ViolateOrgType.Trim().ToUpperInvariant();
            if (vt is not ("AGENT" or "ORG" or "ALL" or "0" or "1"))
                return (false, 400, PostmanUtilityErr.Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidViolateOrgType, "ViolateOrgType không hợp lệ (AGENT/ORG/ALL/0/1).", [], [], 0, 1, 20);
        }

        DateTime? fromDt = null;
        DateTime? toDt = null;
        if (!string.IsNullOrWhiteSpace(req.CreateDTimeUTCFrom))
        {
            if (!DateTime.TryParse(req.CreateDTimeUTCFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var pf))
                return (false, 400, PostmanUtilityErr.Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCFrom, "CreateDTimeUTCFrom không hợp lệ.", [], [], 0, 1, 20);
            fromDt = pf.Date;
        }
        if (!string.IsNullOrWhiteSpace(req.CreateDTimeUTCTo))
        {
            if (!DateTime.TryParse(req.CreateDTimeUTCTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var pt))
                return (false, 400, PostmanUtilityErr.Rpt_ET_Ticket_Synthesis_InvalidCreateDTimeUTCTo, "CreateDTimeUTCTo không hợp lệ.", [], [], 0, 1, 20);
            toDt = pt.Date;
        }
        if (req.ProcessTimeFrom.HasValue && req.ProcessTimeTo.HasValue && req.ProcessTimeFrom > req.ProcessTimeTo)
            return (false, 400, PostmanUtilityErr.Rpt_ET_Ticket_ProcessingOverdue_ByAgent_InvalidOrgIDCondition, "ProcessTimeFrom không được lớn hơn ProcessTimeTo.", [], [], 0, 1, 20);

        var q = db.EtTickets.AsNoTracking();

        var types = SplitCond(req.TicketTypeConditionList);
        if (types.Count > 0) q = q.Where(x => types.Contains(x.TicketType));

        var agents = SplitCond(req.AgentCodeConditionList);
        if (agents.Count > 0) q = q.Where(x => agents.Contains(x.AgentCode));

        var orgs = SplitCond(req.OrgIDConditionList);
        if (orgs.Count > 0) q = q.Where(x => x.OrgIDCreate != null && orgs.Contains(x.OrgIDCreate));

        if (req.ProcessTimeFrom.HasValue) q = q.Where(x => x.ProcessTime >= req.ProcessTimeFrom.Value);
        if (req.ProcessTimeTo.HasValue) q = q.Where(x => x.ProcessTime <= req.ProcessTimeTo.Value);

        if (!string.IsNullOrWhiteSpace(req.Keyword))
        {
            var pat = MauLike(req.Keyword);
            q = q.Where(x =>
                EF.Functions.Like(x.TicketID, pat, "\\") ||
                EF.Functions.Like(x.TicketName, pat, "\\") ||
                (x.AgentName != null && EF.Functions.Like(x.AgentName, pat, "\\")));
        }

        var tickets = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        if (fromDt.HasValue)
            tickets = tickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var d) || d.Date >= fromDt.Value).ToList();
        if (toDt.HasValue)
            tickets = tickets.Where(t => !DateTime.TryParse(t.CreateDTimeUTC, out var d) || d.Date <= toDt.Value).ToList();

        if (req.FlagProcessingOverdue == "1")
            tickets = tickets.Where(t => t.FlagOutOfDate).ToList();

        var byAgent = tickets
            .GroupBy(t => string.IsNullOrWhiteSpace(t.AgentCode) ? "UNASSIGNED" : t.AgentCode)
            .Select(g =>
            {
                var totalT = g.Count();
                var overdueT = g.Count(x => x.FlagOutOfDate);
                var procT = g.Count(x => !x.IsClosedOrCancelled);
                var pTimes = g.Where(x => x.ProcessTime > 0).Select(x => (double)x.ProcessTime).ToList();
                var avgProc = pTimes.Count > 0 ? Math.Round(pTimes.Average(), 1) : 0;
                var pct = totalT > 0 ? Math.Round(overdueT * 100.0 / totalT, 1) : 0;
                var name = g.Select(x => x.AgentName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? g.Key;
                var dept = g.Select(x => x.DepartmentCode).FirstOrDefault(d => !string.IsNullOrWhiteSpace(d)) ?? "";
                return new OverdueByAgentSummaryRow(g.Key, name, dept, totalT, overdueT, procT, avgProc, pct);
            })
            .OrderByDescending(x => x.OverdueTickets)
            .ThenByDescending(x => x.TotalTickets)
            .ToList();

        var mapped = tickets.Select(t => new RptSlaItemDto(
            t.TicketID,
            t.TicketName,
            t.TicketStatus,
            t.TicketType,
            t.CustomerCodeSys,
            t.CustomerName,
            t.CustomerPhoneNo,
            t.AgentCode,
            t.AgentName,
            t.DepartmentCode,
            t.SLAID,
            t.SLALevel,
            null,
            t.FirstResTime,
            t.ResolutionTime,
            t.ProcessTime,
            t.FlagOutOfDate,
            t.FlagNotRespondingSLA,
            t.FlagOutOfDate ? "QUA_HAN" : "TRONG_HAN",
            t.CreateDTimeUTC)).ToList();

        var page = Math.Max(1, req.Page);
        var pageSize = Math.Clamp(req.PageSize, 1, 200);
        var total = mapped.Count;
        var pageItems = mapped.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return (true, 200, null, "OK", byAgent, pageItems, total, page, pageSize);
    }

    public async Task<(List<GuestItemDto> Items, int Total, int Page, int PageSize)> SearchGuestAsync(GuestSearchReq req)
    {
        req ??= new GuestSearchReq();
        var page = Math.Max(1, req.Page);
        var pageSize = Math.Clamp(req.PageSize, 1, 200);

        var cq = db.MstCustomers.AsQueryable();
        var ctq = db.MstCustomerContacts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(req.GuestCode))
        {
            var code = req.GuestCode.Trim();
            cq = cq.Where(x => x.CustomerCode == code);
            ctq = ctq.Where(x => x.CustomerCodeSysContact == code || x.mcc_CustomerCode == code);
        }
        if (!string.IsNullOrWhiteSpace(req.GuestName))
        {
            var pat = MauLike(req.GuestName);
            cq = cq.Where(x => EF.Functions.Like(x.CustomerName, pat, "\\"));
            ctq = ctq.Where(x => x.mcc_CustomerName != null && EF.Functions.Like(x.mcc_CustomerName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(req.GuestEmail))
        {
            var pat = MauLike(req.GuestEmail);
            cq = cq.Where(x => x.Email != null && EF.Functions.Like(x.Email, pat, "\\"));
            ctq = ctq.Where(x => x.mcc_CustomerEmailJson != null && EF.Functions.Like(x.mcc_CustomerEmailJson, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(req.GuestPhone))
        {
            var pat = MauLike(req.GuestPhone);
            cq = cq.Where(x => x.Phone != null && EF.Functions.Like(x.Phone, pat, "\\"));
            ctq = ctq.Where(x => x.mcc_CustomerPhoneJson != null && EF.Functions.Like(x.mcc_CustomerPhoneJson, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(req.Keyword))
        {
            var pat = MauLike(req.Keyword);
            cq = cq.Where(x =>
                EF.Functions.Like(x.CustomerCode, pat, "\\") ||
                EF.Functions.Like(x.CustomerName, pat, "\\") ||
                (x.Email != null && EF.Functions.Like(x.Email, pat, "\\")) ||
                (x.Phone != null && EF.Functions.Like(x.Phone, pat, "\\")));
            ctq = ctq.Where(x =>
                EF.Functions.Like(x.CustomerCodeSysContact, pat, "\\") ||
                (x.mcc_CustomerName != null && EF.Functions.Like(x.mcc_CustomerName, pat, "\\")) ||
                (x.mcc_CustomerEmailJson != null && EF.Functions.Like(x.mcc_CustomerEmailJson, pat, "\\")) ||
                (x.mcc_CustomerPhoneJson != null && EF.Functions.Like(x.mcc_CustomerPhoneJson, pat, "\\")));
        }

        var custs = await cq.OrderBy(x => x.CustomerCode).AsNoTracking().ToListAsync();
        var contacts = await ctq.OrderBy(x => x.CustomerCodeSysContact).AsNoTracking().ToListAsync();

        var combined = custs.Select(c => new GuestItemDto(
            c.CustomerCode,
            c.CustomerName,
            c.Email,
            c.Phone,
            c.Address,
            "Mst_Customer")).ToList();

        combined.AddRange(contacts.Select(ct => new GuestItemDto(
            string.IsNullOrWhiteSpace(ct.mcc_CustomerCode) ? ct.CustomerCodeSysContact : ct.mcc_CustomerCode,
            ct.mcc_CustomerName ?? ct.CustomerCodeSysContact,
            ct.mcc_CustomerEmailJson,
            ct.mcc_CustomerPhoneJson,
            null,
            "Mst_CustomerContact")));

        var total = combined.Count;
        var items = combined.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return (items, total, page, pageSize);
    }

    public async Task<(bool Ok, int HttpStatus, string? ErrorCode, string Message, OsInosUser? Data)> UpdateAccInosAccountAsync(
        AccInosAccountUpdateReq req, string currentUser)
    {
        if (req == null || (string.IsNullOrWhiteSpace(req.Email) && string.IsNullOrWhiteSpace(req.SrcUserId)))
            return (false, 400, SysSolutionInosOsErr.Inos_AccountService_EditProfile, "Email hoặc SrcUserId (ACId/ACEmail) bắt buộc.", null);

        OsInosUser? item = null;
        if (!string.IsNullOrWhiteSpace(req.Email))
        {
            var e = req.Email.Trim();
            item = await db.OsInosUsers.FirstOrDefaultAsync(x => x.Email == e);
        }
        if (item == null && !string.IsNullOrWhiteSpace(req.SrcUserId))
        {
            var uid = req.SrcUserId.Trim();
            item = await db.OsInosUsers.FirstOrDefaultAsync(x => x.SrcUserId == uid);
        }

        if (item == null)
            return (false, 404, SysSolutionInosOsErr.Inos_AccountService_GetUser, "Không tìm thấy tài khoản iNOS.", null);

        HashSet<string>? colsUpd = null;
        if (!string.IsNullOrWhiteSpace(req.Ft_Cols_Upd))
        {
            colsUpd = req.Ft_Cols_Upd
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        bool AllowCol(string name1, string name2) =>
            colsUpd == null || colsUpd.Contains(name1) || colsUpd.Contains(name2);

        // Partial PUT anti-wipe: chỉ cập nhật các trường khác null và nằm trong Ft_Cols_Upd (nếu truyền)
        if (req.Name != null && AllowCol("Name", "ACName")) item.Name = req.Name.Trim();
        if (req.Phone != null && AllowCol("Phone", "ACPhone")) item.Phone = req.Phone.Trim();
        if (req.Language != null && AllowCol("Language", "ACLanguage")) item.Language = req.Language.Trim();
        if (req.TimeZone.HasValue && AllowCol("TimeZone", "ACTimeZone")) item.TimeZone = req.TimeZone.Value;
        if (req.Avatar != null && AllowCol("Avatar", "ACAvatar")) item.Avatar = req.Avatar.Trim();
        if (req.ThirdPartyInfoJson != null && AllowCol("ThirdPartyInfoJson", "ThirdPartyInfoJson")) item.ThirdPartyInfoJson = req.ThirdPartyInfoJson;
        if (!string.IsNullOrWhiteSpace(req.Password) && AllowCol("Password", "ACPassword")) item.Password = req.Password;

        item.LogLUDTimeUTC = NowStr();
        item.LogLUBy = currentUser;
        await db.SaveChangesAsync();
        return (true, 200, null, $"Đã cập nhật tài khoản iNOS '{item.Email}'.", item);
    }
}
