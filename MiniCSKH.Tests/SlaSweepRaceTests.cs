using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

public sealed class SlaSweepRaceTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"minicskh_sla_{Guid.NewGuid():N}.db");

    // Giữ hai lượt quét lại cho tới khi cả hai đã đọc sổ sự kiện.
    private sealed class BothRead(Barrier barrier) : DbCommandInterceptor
    {
        private bool _done;
        public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken ct = default)
        {
            if (!_done && command.CommandText.StartsWith("SELECT") && command.CommandText.Contains("EtTicketSlaLedgers"))
            {
                _done = true;
                Assert.True(barrier.SignalAndWait(TimeSpan.FromSeconds(30), CancellationToken.None));
            }
            return new(result);
        }
    }

    private AppDbContext Open(params IInterceptor[] interceptors) => new(
        new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_file}").AddInterceptors(interceptors).Options,
        new TenantContext { OrgId = TenantContext.DefaultOrgId });

    [Fact]
    public async Task HaiTienTrinhCungQuet_MoiSuKienChiGhiMotLan()
    {
        string ticketId;
        await using (var db = Open())
        {
            await Seeder.SeedAsync(db);
            ticketId = (await new EtTicketService(db).CreateAsync(new EtTicket
            {
                TicketName = "Hai lượt quét", TicketType = "INCIDENT", TicketPriority = "HIGH", TicketStatus = EtTicketConst.STATUS_PROCESSING,
                CustomerCodeSys = "KH0001", DepartmentCode = "CSKH", AgentCode = "ha@cskh.vn", ResolutionTime = 60,
                TicketDeadline = DateTime.Now.AddMinutes(-10).ToString(SkyCsService.DangThoiGian),
                CreateDTimeUTC = DateTime.Now.AddHours(-3).ToString(SkyCsService.DangThoiGian)
            }, null, null, null, "ha@cskh.vn")).Data!.TicketID;
        }

        using var barrier = new Barrier(2);
        await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Run(async () =>
        {
            await using var db = Open(new BothRead(barrier));
            await new EtTicketWorkflowEngine(db).EvaluateAllOpenTicketsAsync();
        })));

        await using var check = Open();
        var events = await check.EtTicketSlaLedgers.Where(l => l.ActorCode == "SLA_ENGINE").Select(l => l.TicketID + "|" + l.EventType).ToListAsync();
        Assert.Single(events, e => e == ticketId + "|BREACH_100");
        Assert.Equal(events.Distinct().Count(), events.Count);
        Assert.Equal("BREACH_100", (await check.EtTickets.SingleAsync(t => t.TicketID == ticketId)).SlaWarningLevel);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try { File.Delete(_file); }
        catch (IOException ex) { Console.Error.WriteLine($"Chưa xóa được DB thử: {ex.Message}"); }
    }
}
