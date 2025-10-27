using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using chat_app_c.model;
using chat_app_c.service;

namespace chat_app_c.websocket;
public class WebSocketHandler
{
    private readonly WebSocketConnectionManager _connectionManager;
private readonly ILogger<WebSocketHandler> _logger;

    public IMessageService _messageService;

    private SubscriptionService _subscriptionService;

    public WebSocketHandler(
                WebSocketConnectionManager connectionManager,
                ILogger<WebSocketHandler> logger,
                IMessageService messageService,
                SubscriptionService subscriptionService)
    {
        _connectionManager = connectionManager;
        _logger = logger;
        _messageService = messageService;
        _subscriptionService = subscriptionService;
    }

public async Task HandleAsync(int userId, WebSocket webSocket)
{
    
    var connectionId = _connectionManager.AddConnection(webSocket, userId);
    await _subscriptionService.Subscribe(userId);
    
    _logger.LogInformation($"WebSocket connection established: {connectionId}");
        Console.WriteLine($"WebSocket connection established: {connectionId}");

    try
        {
            await ReceiveAsync(connectionId, webSocket);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ex," + $"Error in WebSocket connection {connectionId}");
        }
        finally
        {
            _connectionManager.RemoveConnection(connectionId, userId);
            await _subscriptionService.UnSubscribe(userId);
            Console.WriteLine($"WebSocket connection closed: {connectionId}");
        }
}

// The first step is to begin a receive operation on the WebSocket. `ReceiveAsync` takes two parameters:
//
// * An `ArraySegment` to write the received data to. 
// * A cancellation token. In this example we are not using any timeouts so we use `CancellationToken.None`.
//
// `ReceiveAsync` returns a `Task<WebSocketReceiveResult>`. The `WebSocketReceiveResult` provides information on the receive operation that was just 
// completed, such as:                
//
// * `WebSocketReceiveResult.MessageType` - What type of data was received and written to the provided buffer. Was it binary, utf8, or a close message?                
// * `WebSocketReceiveResult.Count` - How many bytes were read?                
// * `WebSocketReceiveResult.EndOfMessage` - Have we finished reading the data for this message or is there more coming?
private async Task ReceiveAsync(string connectionId, WebSocket webSocket)
{
    var buffer = new ArraySegment<byte>(new byte[4096]);

    while (webSocket.State == WebSocketState.Open)
    {
        var result = await webSocket.ReceiveAsync(buffer, CancellationToken.None);

        switch (result.MessageType)
        {
            case WebSocketMessageType.Text:
                var message = Encoding.UTF8.GetString(buffer.Array, 0, result.Count);
                await HandleTextMessage(connectionId, message);
                break;

            // case WebSocketMessageType.Binary:
            //     await HandleBinaryMessage(connectionId, buffer.Array.Take(result.Count).ToArray());
            //     break;

            case WebSocketMessageType.Close:
                await webSocket.CloseAsync(
                    result.CloseStatus.Value,
                    result.CloseStatusDescription,
                    CancellationToken.None
                );
                break;
        }
    }
}

private async Task HandleTextMessage(string connectionId, string message)
{
    Console.WriteLine($"Received from {connectionId}: {message}");



        try
        {
            var json = JsonDocument.Parse(message);
            // var type = json.RootElement.GetProperty("type").GetString();

            // switch (type)
            //     {
            //         case "broadcast":
            //             await BroadcastMessage(connectionId, message);
            //             break;
            //         case "private":
            //             await SendPrivateMessage(connectionId, json.RootElement);
            //             break;
            //         default:
            Message m = MessageUtils.ToMessage(message);
            await _messageService.PersistMessage(m);
            await _subscriptionService.Publish(MessageUtils.ToMessageDto(m));
            // break;
            // }
        }
        catch (InvalidOperationException e) {
            Console.WriteLine(e);
        }
        catch (JsonException)
        {
            await Echo(connectionId, message);
        }
}

// private async Task HandleBinaryMessage(string connectionId, byte[] data)
// {
//     _logger.LogInformation($"Received binary from {connectionId}: {data.Length} bytes");
//     // Process binary data
// }

private async Task Echo(string connectionId, string message)
{
    await _connectionManager.SendAsync(connectionId, $"Echo: {message}");
}

private async Task BroadcastMessage(string senderId, string message)
{
    await _connectionManager.BroadcastAsync(message, senderId);
}

private async Task SendPrivateMessage(string senderId, JsonElement json)
{
    var targetId = json.GetProperty("target").GetString();
    var content = json.GetProperty("content").GetString();

    await _connectionManager.SendAsync(targetId, content);
}
}