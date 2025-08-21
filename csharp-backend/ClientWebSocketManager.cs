using System.Net.WebSockets;

namespace CallCentreApi;

public class ClientWebSocketManager : IClientWebSocketManager
{
    private readonly Dictionary<string, WebSocket> _sockets = new();

    public Task StoreWebSocketAsync(string userId, WebSocket socket)
    {
        lock (_sockets)
        {
            _sockets[userId] = socket;
        }
        return Task.CompletedTask;
    }

    public Task RemoveWebSocketAsync(string userId)
    {
        lock (_sockets)
        {
            if (_sockets.ContainsKey(userId))
            {
                _sockets.Remove(userId);
            }
        }
        return Task.CompletedTask;
    }

    public Task<WebSocket?> GetWebSocketAsync(string userId)
    {
        lock (_sockets)
        {
            if (_sockets.TryGetValue(userId, out var socket))
            {
                return Task.FromResult<WebSocket?>(socket);
            }
            else
            {
                return Task.FromResult<WebSocket?>(null);
            }
        }
    }
}