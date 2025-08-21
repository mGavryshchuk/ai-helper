using System.Net.WebSockets;
using System.Text;

namespace CallCentreApi;

public class ResponseProcessingService
{
    private readonly IClientWebSocketManager _webSocketManager;

    public ResponseProcessingService(IClientWebSocketManager webSocketManager)
    {
        _webSocketManager = webSocketManager;
    }

    public async Task SendToWebSocket(string userId, string message)
    {
        var webSocket = await _webSocketManager.GetWebSocketAsync(userId);

        if (webSocket != null && webSocket.State == WebSocketState.Open)
        {
            var encodedMessage = Encoding.UTF8.GetBytes(message);
            var buffer = new ArraySegment<byte>(encodedMessage);

            try
            {
                await webSocket.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
                Console.WriteLine($"Sent to user {userId}: {message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending WebSocket message to user {userId}: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine($"WebSocket for user {userId} is not available.");
        }
    }
}
