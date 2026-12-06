using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace MiniCSKH.Hubs;

/// <summary>Kênh trao đổi tín hiệu WebRTC (SDP offer/answer + ICE candidate) và Realtime Chat
/// theo phòng để 2 trình duyệt kết nối trực tiếp peer-to-peer (agent↔agent hoặc agent↔khách).</summary>
public class WebRtcSignalingHub : Hub
{
    private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, string>> _roomPeers = new();

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        await Clients.OthersInGroup(roomId).SendAsync("PeerJoined", Context.ConnectionId);
    }

    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        await Clients.OthersInGroup(roomId).SendAsync("PeerLeft", Context.ConnectionId);

        if (_roomPeers.TryGetValue(roomId, out var peers) && peers.TryRemove(Context.ConnectionId, out _))
        {
            await BroadcastPeerListAsync(roomId, peers);
        }
    }

    public async Task SendOffer(string roomId, string sdp) =>
        await Clients.OthersInGroup(roomId).SendAsync("ReceiveOffer", Context.ConnectionId, sdp);

    public async Task SendAnswer(string roomId, string sdp) =>
        await Clients.OthersInGroup(roomId).SendAsync("ReceiveAnswer", Context.ConnectionId, sdp);

    public async Task SendIceCandidate(string roomId, string candidate) =>
        await Clients.OthersInGroup(roomId).SendAsync("ReceiveIceCandidate", Context.ConnectionId, candidate);

    /// <summary>Gửi tin nhắn chat realtime tới tất cả thành viên đang trong phòng <paramref name="roomId"/>.</summary>
    public async Task SendRoomMessage(string roomId, string senderName, string message)
    {
        if (string.IsNullOrWhiteSpace(roomId) || string.IsNullOrWhiteSpace(message)) return;
        var room = roomId.Trim();
        var name = string.IsNullOrWhiteSpace(senderName) ? "Khách" : senderName.Trim();
        var text = message.Trim();
        var timestampIso = DateTime.UtcNow.ToString("o");
        await Clients.Group(room).SendAsync("ReceiveRoomMessage", name, text, timestampIso, Context.ConnectionId);
    }

    /// <summary>Đăng ký tên hiển thị của thành viên trong phòng và phát danh sách cập nhật tới cả phòng.</summary>
    public async Task RegisterPeer(string roomId, string displayName)
    {
        if (string.IsNullOrWhiteSpace(roomId)) return;
        var room = roomId.Trim();
        var cid = Context.ConnectionId ?? Guid.NewGuid().ToString("N");
        var name = string.IsNullOrWhiteSpace(displayName)
            ? $"User-{cid[..Math.Min(6, cid.Length)]}"
            : displayName.Trim();

        await Groups.AddToGroupAsync(cid, room);
        var peers = _roomPeers.GetOrAdd(room, _ => new ConcurrentDictionary<string, string>());
        peers[cid] = name;
        await BroadcastPeerListAsync(room, peers);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var cid = Context.ConnectionId;
        if (!string.IsNullOrEmpty(cid))
        {
            foreach (var (room, peers) in _roomPeers)
            {
                if (peers.TryRemove(cid, out _))
                {
                    await Clients.OthersInGroup(room).SendAsync("PeerLeft", cid);
                    await BroadcastPeerListAsync(room, peers);
                }
            }
        }
        await base.OnDisconnectedAsync(exception);
    }

    private Task BroadcastPeerListAsync(string roomId, ConcurrentDictionary<string, string> peers)
    {
        var snapshot = peers
            .OrderBy(kv => kv.Value, StringComparer.OrdinalIgnoreCase)
            .Select(kv => new { connectionId = kv.Key, displayName = kv.Value })
            .ToList();
        return Clients.Group(roomId).SendAsync("PeerListUpdated", snapshot);
    }
}
