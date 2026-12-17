using System.Data;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;

namespace MiniCSKH.Data;

/// <summary>
/// Vá bẫy #28 (EnsureCreated() là NO-OP khi file SQLite cũ đã tồn tại — từng gây crash
/// "no such table: ConvLookups" trên RUNTIME_FLEET.tsv).
/// Idempotent hoàn toàn:
///  1) Lấy DDL tạo bảng/index từ metadata EF Core rồi đổi sang IF NOT EXISTS.
///  2) Đọc PRAGMA table_info cho từng bảng để ALTER TABLE ADD COLUMN mọi cột mới còn thiếu.
/// </summary>
public static partial class MigrateSqliteAuto
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (!db.Database.IsSqlite()) return;

        var conn = db.Database.GetDbConnection();
        var needClose = conn.State != ConnectionState.Open;
        if (needClose) await conn.OpenAsync();

        try
        {
            // 1) Tạo bảng & index còn thiếu từ script metadata EF Core
            var creator = db.Database.GetService<IRelationalDatabaseCreator>();
            var rawScript = creator.GenerateCreateScript();
            var statements = SplitSqlStatements(rawScript);

            foreach (var raw in statements)
            {
                var stmt = raw.Trim();
                if (string.IsNullOrWhiteSpace(stmt)) continue;

                stmt = CreateTableRegex().Replace(stmt, "CREATE TABLE IF NOT EXISTS ", 1);
                stmt = CreateUniqueIndexRegex().Replace(stmt, "CREATE UNIQUE INDEX IF NOT EXISTS ", 1);
                stmt = CreateIndexRegex().Replace(stmt, "CREATE INDEX IF NOT EXISTS ", 1);

                using var cmd = conn.CreateCommand();
                cmd.CommandText = stmt;
                try { await cmd.ExecuteNonQueryAsync(); }
                catch (Exception ex)
                {
                    // Bỏ qua lỗi benign khi index/ràng buộc đã tồn tại ở DB cũ
                    Serilog.Log.Debug(ex, "Bỏ qua câu lệnh DDL đã tồn tại khi đồng bộ schema SQLite.");
                }
            }

            // 2) Thêm các cột còn thiếu trên bảng đã tồn tại (PRAGMA table_info)
            foreach (var et in db.Model.GetEntityTypes())
            {
                var tableName = et.GetTableName();
                if (string.IsNullOrWhiteSpace(tableName)) continue;

                var existingCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var pragma = conn.CreateCommand())
                {
                    pragma.CommandText = $"PRAGMA table_info(\"{tableName.Replace("\"", "\"\"")}\");";
                    using var rdr = await pragma.ExecuteReaderAsync();
                    while (await rdr.ReadAsync())
                    {
                        if (!rdr.IsDBNull(1)) existingCols.Add(rdr.GetString(1));
                    }
                }
                if (existingCols.Count == 0) continue;

                var storeObj = StoreObjectIdentifier.Table(tableName, et.GetSchema());
                foreach (var prop in et.GetProperties())
                {
                    var colName = prop.GetColumnName(storeObj);
                    if (string.IsNullOrWhiteSpace(colName) || existingCols.Contains(colName)) continue;

                    var colType = prop.GetColumnType(storeObj);
                    var defClause = prop.IsNullable ? "" : $" NOT NULL DEFAULT {DefaultLiteralFor(prop, colType)}";
                    var alterSql = $"ALTER TABLE \"{tableName.Replace("\"", "\"\"")}\" ADD COLUMN \"{colName.Replace("\"", "\"\"")}\" {colType}{defClause};";

                    using var alterCmd = conn.CreateCommand();
                    alterCmd.CommandText = alterSql;
                    await alterCmd.ExecuteNonQueryAsync();
                    existingCols.Add(colName);
                }
            }
        }
        finally
        {
            if (needClose) await conn.CloseAsync();
        }
    }

    private static string DefaultLiteralFor(IProperty prop, string colType)
    {
        var clr = Nullable.GetUnderlyingType(prop.ClrType) ?? prop.ClrType;
        if (clr == typeof(Guid)) return $"'{TenantContext.DefaultOrgId}'";
        if (clr == typeof(bool) || clr.IsEnum || clr == typeof(int) || clr == typeof(long)
            || clr == typeof(short) || clr == typeof(byte)) return "0";
        if (clr == typeof(decimal) || clr == typeof(double) || clr == typeof(float)) return "0";
        if (clr == typeof(DateTime)) return "'2026-01-01 00:00:00'";
        if (colType.Contains("INT", StringComparison.OrdinalIgnoreCase)
            || colType.Contains("REAL", StringComparison.OrdinalIgnoreCase)
            || colType.Contains("NUM", StringComparison.OrdinalIgnoreCase)) return "0";
        return "''";
    }

    private static List<string> SplitSqlStatements(string script)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inSingleQuote = false;
        for (int i = 0; i < script.Length; i++)
        {
            char c = script[i];
            if (c == '\'' && (i == 0 || script[i - 1] != '\\'))
            {
                inSingleQuote = !inSingleQuote;
                current.Append(c);
            }
            else if (c == ';' && !inSingleQuote)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        if (current.Length > 0) result.Add(current.ToString());
        return result;
    }

    [GeneratedRegex(@"^\s*CREATE\s+TABLE\s+(?!IF\s+NOT\s+EXISTS\b)", RegexOptions.IgnoreCase)]
    private static partial Regex CreateTableRegex();

    [GeneratedRegex(@"^\s*CREATE\s+UNIQUE\s+INDEX\s+(?!IF\s+NOT\s+EXISTS\b)", RegexOptions.IgnoreCase)]
    private static partial Regex CreateUniqueIndexRegex();

    [GeneratedRegex(@"^\s*CREATE\s+INDEX\s+(?!IF\s+NOT\s+EXISTS\b)", RegexOptions.IgnoreCase)]
    private static partial Regex CreateIndexRegex();
}
