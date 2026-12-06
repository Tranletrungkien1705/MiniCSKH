using System.Security.Claims;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Hubs;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>Kiểm thử đơn vị cho CTI Inbound Call -> Tự động tạo Ticket và SignalR WebRtcSignalingHub Chat/Peer.</summary>
public class CtiAndMeetingHubTests
{
    private static async Task<(AppDbContext db, ITicketService svc, SqliteConnection conn)> NewTicketSvcAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        await Seeder.SeedAsync(db);
        return (db, new TicketService(db), conn);
    }

    [Fact]
    public async Task HandleInboundCall_CreatesAutoTicket_ThenLinksExistingOpenTicket()
    {
        var (db, svc, conn) = await NewTicketSvcAsync();
        using (conn)
        {
            var r1 = await svc.HandleInboundCallAsync("0988777666", "Nguyễn Văn CTI", null);
            Assert.True(r1.TicketIsNew);
            Assert.False(string.IsNullOrWhiteSpace(r1.TicketCode));
            Assert.Equal("Nguyễn Văn CTI", r1.CustomerName);

            var call1 = await db.Calls.FirstAsync(c => c.Id == r1.CallId);
            Assert.Equal("Tự tạo phiếu từ cuộc gọi", call1.Note);
            Assert.Equal(r1.TicketId, call1.TicketId);

            // Cuộc gọi thứ 2 từ cùng SĐT phải nối vào ticket đang mở
            var r2 = await svc.HandleInboundCallAsync("0988777666", null, null);
            Assert.False(r2.TicketIsNew);
            Assert.Equal(r1.TicketId, r2.TicketId);
            Assert.Equal(r1.TicketCode, r2.TicketCode);
            Assert.True(r2.HistoryCount >= 1);
        }
    }

    [Fact]
    public async Task WebRtcSignalingHub_RegisterPeer_And_SendRoomMessage_BroadcastCorrectly()
    {
        var groupProxy = new CapturingClientProxy();
        var othersProxy = new CapturingClientProxy();
        var clients = new StubHubCallerClients(groupProxy, othersProxy);
        var groups = new StubGroupManager();
        var ctx = new StubHubCallerContext("conn-agent-1");

        var hub = new WebRtcSignalingHub
        {
            Clients = clients,
            Groups = groups,
            Context = ctx
        };

        await hub.RegisterPeer("room-test-1", "Agent Lan");
        Assert.Contains(("conn-agent-1", "room-test-1"), groups.Added);
        Assert.Contains(groupProxy.Sent, s => s.Method == "PeerListUpdated");

        await hub.SendRoomMessage("room-test-1", "Agent Lan", "Xin chào khách hàng!");
        var msgCall = Assert.Single(groupProxy.Sent, s => s.Method == "ReceiveRoomMessage");
        Assert.Equal("Agent Lan", msgCall.Args[0]);
        Assert.Equal("Xin chào khách hàng!", msgCall.Args[1]);
        Assert.False(string.IsNullOrWhiteSpace(msgCall.Args[2]?.ToString()));
        Assert.Equal("conn-agent-1", msgCall.Args[3]);

        await hub.LeaveRoom("room-test-1");
        Assert.Contains(("conn-agent-1", "room-test-1"), groups.Removed);
        Assert.Contains(othersProxy.Sent, s => s.Method == "PeerLeft");
        Assert.False(WebRtcSignalingHub.ContainsRoom("room-test-1"));
    }

    [Fact]
    public async Task WebRtcSignalingHub_RemovesEmptyRoom_OnLeaveAndDisconnect()
    {
        var groupProxy = new CapturingClientProxy();
        var othersProxy = new CapturingClientProxy();
        var clients = new StubHubCallerClients(groupProxy, othersProxy);
        var groups = new StubGroupManager();
        var room = "room-cleanup-" + Guid.NewGuid().ToString("N")[..8];

        var hub1 = new WebRtcSignalingHub { Clients = clients, Groups = groups, Context = new StubHubCallerContext("c1") };
        var hub2 = new WebRtcSignalingHub { Clients = clients, Groups = groups, Context = new StubHubCallerContext("c2") };

        await hub1.RegisterPeer(room, "User 1");
        await hub2.RegisterPeer(room, "User 2");
        Assert.True(WebRtcSignalingHub.ContainsRoom(room));

        await hub1.LeaveRoom(room);
        Assert.True(WebRtcSignalingHub.ContainsRoom(room));

        await hub2.OnDisconnectedAsync(null);
        Assert.False(WebRtcSignalingHub.ContainsRoom(room));
    }

    private sealed class CapturingClientProxy : IClientProxy
    {
        public List<(string Method, object?[] Args)> Sent { get; } = [];
        public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default)
        {
            Sent.Add((method, args));
            return Task.CompletedTask;
        }
    }

    private sealed class StubGroupManager : IGroupManager
    {
        public List<(string ConnectionId, string GroupName)> Added { get; } = [];
        public List<(string ConnectionId, string GroupName)> Removed { get; } = [];
        public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            Added.Add((connectionId, groupName));
            return Task.CompletedTask;
        }
        public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            Removed.Add((connectionId, groupName));
            return Task.CompletedTask;
        }
    }

    private sealed class StubHubCallerClients(IClientProxy groupProxy, IClientProxy othersProxy) : IHubCallerClients
    {
        public IClientProxy All => groupProxy;
        public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => groupProxy;
        public IClientProxy Caller => groupProxy;
        public IClientProxy Client(string connectionId) => groupProxy;
        public IClientProxy Clients(IReadOnlyList<string> connectionIds) => groupProxy;
        public IClientProxy Group(string groupName) => groupProxy;
        public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => groupProxy;
        public IClientProxy Groups(IReadOnlyList<string> groupNames) => groupProxy;
        public IClientProxy Others => othersProxy;
        public IClientProxy OthersInGroup(string groupName) => othersProxy;
        public IClientProxy User(string userId) => groupProxy;
        public IClientProxy Users(IReadOnlyList<string> userIds) => groupProxy;
    }

    private sealed class StubHubCallerContext(string connectionId) : HubCallerContext
    {
        public override string ConnectionId => connectionId;
        public override string? UserIdentifier => connectionId;
        public override ClaimsPrincipal? User => null;
        public override IDictionary<object, object?> Items { get; } = new Dictionary<object, object?>();
        public override IFeatureCollection Features { get; } = new FeatureCollection();
        public override CancellationToken ConnectionAborted => CancellationToken.None;
        public override void Abort() { }
    }
}
