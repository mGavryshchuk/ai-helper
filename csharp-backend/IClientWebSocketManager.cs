using System.Net.WebSockets;

namespace CallCentreApi;

public interface IClientWebSocketManager
{
    Task StoreWebSocketAsync(string userId, WebSocket socket);
    Task RemoveWebSocketAsync(string userId);
    Task<WebSocket?> GetWebSocketAsync(string userId);
}