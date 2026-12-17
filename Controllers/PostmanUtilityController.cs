using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Controllers;

/// <summary>
/// 6 nhĂ³m endpoint tiá»‡n Ă­ch Postman cuá»‘i cá»§a 2023.8A.SkyCS (05.Refs/Postman):
/// MstCustomerExcel/Import|Export, RptSLA/Search|Export, RptMissedCalls/Export,
/// RptETTicketProcessingOverdueByAgent/Search, Guest/SearchGuest, AccInosAccount/Update.
/// </summary>
[ApiController]
[Microsoft.AspNetCore.Authorization.Authorize]
public class PostmanUtilityController(IPostmanUtilityService svc, ICampaignCreditRptExtService rptSvc) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOpt = new() { PropertyNameCaseInsensitive = true };

    private string CurrentUser() =>
        User?.FindFirst("email")?.Value ?? User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "system";

    private async Task<Dictionary<string, string?>> ReadStringParamsAsync()
    {
        var map = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in Request.Query)
            map[kv.Key] = kv.Value.ToString();

        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync();
            foreach (var kv in form)
                map[kv.Key] = kv.Value.ToString();
            if (map.TryGetValue("strJson", out var strJson) && !string.IsNullOrWhiteSpace(strJson))
                MergeJsonObject(strJson, map);
        }
        else if (Request.ContentLength is > 0 || (Request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) ?? false))
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
            var raw = await reader.ReadToEndAsync();
            if (!string.IsNullOrWhiteSpace(raw))
                MergeJsonObject(raw, map);
        }
        return map;
    }

    private static void MergeJsonObject(string raw, Dictionary<string, string?> map)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return;
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                map[prop.Name] = prop.Value.ValueKind switch
                {
                    JsonValueKind.Null or JsonValueKind.Undefined => null,
                    JsonValueKind.String => prop.Value.GetString(),
                    _ => prop.Value.GetRawText()
                };
            }
        }
        catch (JsonException ex)
        {
            Serilog.Log.Debug(ex, "Bỏ qua payload JSON không hợp lệ khi gộp tham số PostmanUtility.");
        }
    }

    private static string? GetStr(Dictionary<string, string?> map, string key) =>
        map.TryGetValue(key, out var v) ? v : null;

    private static int? GetInt(Dictionary<string, string?> map, string key) =>
        map.TryGetValue(key, out var v) && int.TryParse(v, out var n) ? n : null;

    // â”€â”€ 1. MstCustomerExcel/Import & Export â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("MstCustomerExcel/Import")]
    [HttpPost("api/v1/mst-customer-excel/import")]
    public async Task<IActionResult> ImportCustomers()
    {
        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();
            if (file != null)
            {
                if (file.Length == 0)
                    return BadRequest(new { ok = false, errorCode = PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFileEmpty, error = "File import rá»—ng." });
                using var sr = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
                var csv = await sr.ReadToEndAsync();
                var resCsv = await svc.ImportCustomersCsvAsync(csv, CurrentUser());
                return resCsv.Ok
                    ? Ok(new { ok = true, message = resCsv.Message, imported = resCsv.Data.Count, items = resCsv.Data })
                    : StatusCode(resCsv.HttpStatus, new { ok = false, errorCode = resCsv.ErrorCode, error = resCsv.Message });
            }
            if (form.TryGetValue("csv", out var csvField) && !string.IsNullOrWhiteSpace(csvField))
            {
                var resCsv = await svc.ImportCustomersCsvAsync(csvField.ToString(), CurrentUser());
                return resCsv.Ok
                    ? Ok(new { ok = true, message = resCsv.Message, imported = resCsv.Data.Count, items = resCsv.Data })
                    : StatusCode(resCsv.HttpStatus, new { ok = false, errorCode = resCsv.ErrorCode, error = resCsv.Message });
            }
            return BadRequest(new { ok = false, errorCode = PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFile, error = "Thiáº¿u file CSV/Excel Ä‘á»ƒ import." });
        }

        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var body = await reader.ReadToEndAsync();
        if (string.IsNullOrWhiteSpace(body))
            return BadRequest(new { ok = false, errorCode = PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFileEmpty, error = "Dá»¯ liá»‡u import rá»—ng." });

        var trimmed = body.TrimStart();
        if (trimmed.StartsWith('{'))
        {
            try
            {
                using var doc = JsonDocument.Parse(trimmed);
                if (doc.RootElement.TryGetProperty("csv", out var csvProp) && csvProp.ValueKind == JsonValueKind.String)
                {
                    var resCsv = await svc.ImportCustomersCsvAsync(csvProp.GetString() ?? "", CurrentUser());
                    return resCsv.Ok
                        ? Ok(new { ok = true, message = resCsv.Message, imported = resCsv.Data.Count, items = resCsv.Data })
                        : StatusCode(resCsv.HttpStatus, new { ok = false, errorCode = resCsv.ErrorCode, error = resCsv.Message });
                }
                if (doc.RootElement.TryGetProperty("items", out var itemsProp) && itemsProp.ValueKind == JsonValueKind.Array)
                {
                    var rows = JsonSerializer.Deserialize<List<MstCustomerImportItem>>(itemsProp.GetRawText(), JsonOpt) ?? [];
                    var res = await svc.ImportCustomersAsync(rows, CurrentUser());
                    return res.Ok
                        ? Ok(new { ok = true, message = res.Message, imported = res.Data.Count, items = res.Data })
                        : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
                }
                return BadRequest(new { ok = false, errorCode = PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFile, error = "JSON import cáº§n 'items' hoáº·c 'csv'." });
            }
            catch (JsonException)
            {
                return BadRequest(new { ok = false, errorCode = PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFile, error = "JSON import khĂ´ng há»£p lá»‡." });
            }
        }
        if (trimmed.StartsWith('['))
        {
            try
            {
                var rows = JsonSerializer.Deserialize<List<MstCustomerImportItem>>(trimmed, JsonOpt) ?? [];
                var res = await svc.ImportCustomersAsync(rows, CurrentUser());
                return res.Ok
                    ? Ok(new { ok = true, message = res.Message, imported = res.Data.Count, items = res.Data })
                    : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
            }
            catch (JsonException)
            {
                return BadRequest(new { ok = false, errorCode = PostmanUtilityErr.Cpn_Campaign_Import_InvalidExcelFile, error = "JSON import khĂ´ng há»£p lá»‡." });
            }
        }

        var csvRes = await svc.ImportCustomersCsvAsync(body, CurrentUser());
        return csvRes.Ok
            ? Ok(new { ok = true, message = csvRes.Message, imported = csvRes.Data.Count, items = csvRes.Data })
            : StatusCode(csvRes.HttpStatus, new { ok = false, errorCode = csvRes.ErrorCode, error = csvRes.Message });
    }

    [HttpGet("MstCustomerExcel/Export"), HttpPost("MstCustomerExcel/Export")]
    [HttpGet("api/v1/mst-customer-excel/export"), HttpPost("api/v1/mst-customer-excel/export")]
    public async Task<IActionResult> ExportCustomers()
    {
        var p = await ReadStringParamsAsync();
        var filter = new MstCustomerExportFilter(
            CustomerCode: GetStr(p, "CustomerCode"),
            Phone: GetStr(p, "Phone") ?? GetStr(p, "CustomerPhoneNo"),
            FlagActive: GetStr(p, "FlagActive"),
            Status: GetInt(p, "Status"),
            Keyword: GetStr(p, "Keyword") ?? GetStr(p, "q"),
            Format: GetStr(p, "Format") ?? "csv");
        var res = await svc.ExportCustomersAsync(filter);
        if (string.Equals(filter.Format, "json", StringComparison.OrdinalIgnoreCase))
            return Ok(new { ok = true, total = res.Items.Count, items = res.Items });
        return File(res.CsvBytes, "text/csv; charset=utf-8", res.FileName);
    }

    // â”€â”€ 2. RptSLA/Search & Export â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    private async Task<RptSlaSearchReq> BindRptSlaReqAsync()
    {
        var p = await ReadStringParamsAsync();
        return new RptSlaSearchReq(
            CustomerName: GetStr(p, "CustomerName"),
            CustomerPhoneNo: GetStr(p, "CustomerPhoneNo"),
            CustomerEmail: GetStr(p, "CustomerEmail"),
            CustomerCompany: GetStr(p, "CustomerCompany"),
            TicketTypeConditionList: GetStr(p, "TicketTypeConditionList"),
            TicketCustomTypeConditionList: GetStr(p, "TicketCustomTypeConditionList"),
            AgentCodeConditionList: GetStr(p, "AgentCodeConditionList"),
            DepartmentCodeConditionList: GetStr(p, "DepartmentCodeConditionList"),
            OrgIDConditionList: GetStr(p, "OrgIDConditionList"),
            CreateDTimeUTCFrom: GetStr(p, "CreateDTimeUTCFrom"),
            CreateDTimeUTCTo: GetStr(p, "CreateDTimeUTCTo"),
            CustomerCodeSys: GetStr(p, "CustomerCodeSys"),
            Keyword: GetStr(p, "Keyword"),
            Page: GetInt(p, "Page") ?? 1,
            PageSize: GetInt(p, "PageSize") ?? 20);
    }

    [HttpGet("RptSLA/Search"), HttpPost("RptSLA/Search")]
    [HttpGet("api/v1/rpt-sla/search"), HttpPost("api/v1/rpt-sla/search")]
    public async Task<IActionResult> SearchRptSla()
    {
        var req = await BindRptSlaReqAsync();
        var res = await svc.SearchRptSlaAsync(req);
        return res.Ok
            ? Ok(new { ok = true, items = res.Items, total = res.Total, page = res.Page, pageSize = res.PageSize, summary = res.Summary })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    [HttpGet("RptSLA/Export"), HttpPost("RptSLA/Export")]
    [HttpGet("api/v1/rpt-sla/export"), HttpPost("api/v1/rpt-sla/export")]
    public async Task<IActionResult> ExportRptSla()
    {
        var req = await BindRptSlaReqAsync();
        var res = await svc.ExportRptSlaAsync(req);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
        return File(res.CsvBytes, "text/csv; charset=utf-8", res.FileName);
    }

    // â”€â”€ 3. RptMissedCalls/Export (& Search alias) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("RptMissedCalls/Search"), HttpPost("RptMissedCalls/Search")]
    public async Task<IActionResult> SearchMissedCallsPostman()
    {
        var p = await ReadStringParamsAsync();
        var res = await rptSvc.SearchMissedCallsAsync(
            GetStr(p, "AgentCode") ?? GetStr(p, "AgentCodeConditionList"),
            GetStr(p, "Keyword") ?? GetStr(p, "CustomerPhoneNo"),
            GetInt(p, "Page") ?? 1,
            GetInt(p, "PageSize") ?? 20);
        return Ok(new { ok = true, items = res.Items, total = res.Total, page = res.Page, pageSize = res.PageSize });
    }

    [HttpGet("RptMissedCalls/Export"), HttpPost("RptMissedCalls/Export")]
    [HttpGet("api/v1/rpt-missed-call/export"), HttpPost("api/v1/rpt-missed-call/export")]
    public async Task<IActionResult> ExportMissedCalls()
    {
        var p = await ReadStringParamsAsync();
        var req = new RptMissedCallsExportReq(
            AgentCode: GetStr(p, "AgentCode") ?? GetStr(p, "AgentCodeConditionList"),
            CallType: GetStr(p, "CallType"),
            Keyword: GetStr(p, "Keyword") ?? GetStr(p, "CustomerPhoneNo"),
            CreateDTimeUTCFrom: GetStr(p, "CreateDTimeUTCFrom"),
            CreateDTimeUTCTo: GetStr(p, "CreateDTimeUTCTo"));
        var res = await svc.ExportMissedCallsAsync(req);
        if (!res.Ok)
            return StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
        return File(res.CsvBytes, "text/csv; charset=utf-8", res.FileName);
    }

    // â”€â”€ 4. RptETTicketProcessingOverdueByAgent/Search â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("RptETTicketProcessingOverdueByAgent/Search"), HttpPost("RptETTicketProcessingOverdueByAgent/Search")]
    [HttpGet("api/v1/rpt-et-overdue-by-agent/search"), HttpPost("api/v1/rpt-et-overdue-by-agent/search")]
    public async Task<IActionResult> SearchOverdueByAgent()
    {
        var p = await ReadStringParamsAsync();
        var req = new RptOverdueByAgentSearchReq(
            FlagProcessingOverdue: GetStr(p, "FlagProcessingOverdue"),
            OrgIDConditionList: GetStr(p, "OrgIDConditionList"),
            TicketTypeConditionList: GetStr(p, "TicketTypeConditionList"),
            AgentCodeConditionList: GetStr(p, "AgentCodeConditionList"),
            CreateDTimeUTCFrom: GetStr(p, "CreateDTimeUTCFrom"),
            CreateDTimeUTCTo: GetStr(p, "CreateDTimeUTCTo"),
            ProcessTimeFrom: GetInt(p, "ProcessTimeFrom"),
            ProcessTimeTo: GetInt(p, "ProcessTimeTo"),
            ViolateOrgType: GetStr(p, "ViolateOrgType"),
            Keyword: GetStr(p, "Keyword"),
            Page: GetInt(p, "Page") ?? 1,
            PageSize: GetInt(p, "PageSize") ?? 20);
        var res = await svc.SearchOverdueByAgentAsync(req);
        return res.Ok
            ? Ok(new { ok = true, byAgent = res.ByAgent, items = res.Items, total = res.Total, page = res.Page, pageSize = res.PageSize })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }

    // â”€â”€ 5. Guest/SearchGuest â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("Guest/SearchGuest"), HttpPost("Guest/SearchGuest")]
    [HttpGet("api/v1/guest/search"), HttpPost("api/v1/guest/search")]
    public async Task<IActionResult> SearchGuest()
    {
        var p = await ReadStringParamsAsync();
        var req = new GuestSearchReq(
            GuestCode: GetStr(p, "GuestCode"),
            GuestName: GetStr(p, "GuestName"),
            GuestEmail: GetStr(p, "GuestEmail"),
            GuestPhone: GetStr(p, "GuestPhone"),
            Keyword: GetStr(p, "Keyword"),
            Page: GetInt(p, "Page") ?? 1,
            PageSize: GetInt(p, "PageSize") ?? 20);
        var res = await svc.SearchGuestAsync(req);
        return Ok(new { ok = true, items = res.Items, total = res.Total, page = res.Page, pageSize = res.PageSize });
    }

    // â”€â”€ 6. AccInosAccount/Update â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("AccInosAccount/Update"), HttpPut("AccInosAccount/Update")]
    [HttpPut("api/v1/acc-inos-account/update"), HttpPost("api/v1/acc-inos-account/update")]
    public async Task<IActionResult> UpdateAccInosAccount()
    {
        var p = await ReadStringParamsAsync();
        string? srcUserId = GetStr(p, "SrcUserId") ?? GetStr(p, "ACId");
        string? email = GetStr(p, "Email") ?? GetStr(p, "ACEmail");
        string? name = GetStr(p, "Name") ?? GetStr(p, "ACName");
        string? phone = GetStr(p, "Phone") ?? GetStr(p, "ACPhone");
        string? lang = GetStr(p, "Language") ?? GetStr(p, "ACLanguage");
        int? tz = GetInt(p, "TimeZone") ?? GetInt(p, "ACTimeZone");
        string? avatar = GetStr(p, "Avatar") ?? GetStr(p, "ACAvatar");
        string? thirdParty = GetStr(p, "ThirdPartyInfoJson");
        string? password = GetStr(p, "Password");
        string? ftCols = GetStr(p, "Ft_Cols_Upd");

        if (p.TryGetValue("Acc_InosAccountUI", out var uiRaw) && !string.IsNullOrWhiteSpace(uiRaw))
        {
            var uiMap = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            MergeJsonObject(uiRaw, uiMap);
            srcUserId ??= GetStr(uiMap, "ACId") ?? GetStr(uiMap, "SrcUserId");
            email ??= GetStr(uiMap, "ACEmail") ?? GetStr(uiMap, "Email");
            name ??= GetStr(uiMap, "ACName") ?? GetStr(uiMap, "Name");
            phone ??= GetStr(uiMap, "ACPhone") ?? GetStr(uiMap, "Phone");
            lang ??= GetStr(uiMap, "ACLanguage") ?? GetStr(uiMap, "Language");
            tz ??= GetInt(uiMap, "ACTimeZone") ?? GetInt(uiMap, "TimeZone");
            avatar ??= GetStr(uiMap, "ACAvatar") ?? GetStr(uiMap, "Avatar");
            thirdParty ??= GetStr(uiMap, "ThirdPartyInfoJson");
            password ??= GetStr(uiMap, "Password");
        }

        var req = new AccInosAccountUpdateReq(
            SrcUserId: srcUserId,
            Email: email,
            Name: name,
            Phone: phone,
            Language: lang,
            TimeZone: tz,
            Avatar: avatar,
            ThirdPartyInfoJson: thirdParty,
            Password: password,
            Ft_Cols_Upd: ftCols);

        var res = await svc.UpdateAccInosAccountAsync(req, CurrentUser());
        return res.Ok
            ? Ok(new { ok = true, message = res.Message, data = res.Data })
            : StatusCode(res.HttpStatus, new { ok = false, errorCode = res.ErrorCode, error = res.Message });
    }
}
