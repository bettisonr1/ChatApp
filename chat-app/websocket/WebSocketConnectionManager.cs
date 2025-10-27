using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using chat_app_c.model.dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace chat_app_c.websocket;
public delegate void WebSocketConnectionEventHandler<T, U>(T sender, U eventArgs);
public class WebSocketConnectionManager(IOptions<JsonOptions> jsonOptions,
ILogger<WebSocketConnectionManager> logger)
{
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
    private readonly ConcurrentDictionary<int, string> _userIdToConnectionId = new();
    private readonly ConcurrentDictionary<int, List<int>> _groupConnections = new();
    private readonly JsonSerializerOptions _jsonOptions = jsonOptions.Value.JsonSerializerOptions;

    private readonly ILogger<WebSocketConnectionManager> _logger = logger;

    public event WebSocketConnectionEventHandler<WebSocketConnectionManager,
        WebSocketConnectionEventArgs>? WebSocketConnectionEvent;

    public void AddUserConnectionToGroup(int GroupId, int UserId)
    {
        _logger.LogInformation("User {UserId} Websocket connection added to Group {GroupId}", UserId, GroupId);
        _groupConnections.GetOrAdd(GroupId, (UserId) => []).Add(UserId);
    }

    public void RemoveUserConnectionToGroup(int GroupId, int UserId)
    {
        _logger.LogInformation("User {UserId} Websocket connection removed from Group {GroupId}", UserId, GroupId);
        _groupConnections.GetOrAdd(GroupId, (userId) => []).Remove(UserId);
    }

    public List<int> GetConnectedUsersForGroup(int GroupId)
    {
        return _groupConnections.GetOrAdd(GroupId, (val) => []);
    }

    public string AddConnection(WebSocket webSocket, int userId)
    {
        var connectionId = Guid.NewGuid().ToString();
        _connections.TryAdd(connectionId, webSocket);
        _userIdToConnectionId.TryAdd(userId, connectionId);
        return connectionId;
    }

    public void RemoveConnection(string connectionId, int userId)
    {
        _connections.TryRemove(connectionId, out _);
        _userIdToConnectionId.TryRemove(userId, out _);
        WebSocketConnectionEventArgs args =
            new() { ConnectionId = connectionId, UserId = userId,
                    EventType = WebSocketEventType.CONNECTION_REMOVED };
        WebSocketConnectionEvent?.Invoke(this, args);
    }

    public WebSocket GetConnection(string connectionId)
    {
        _connections.TryGetValue(connectionId, out var connection);
        return connection;
    }

    public IEnumerable<string> GetAllConnectionIds()
    {
        return _connections.Keys;
    }

    public async Task SendAsync(string connectionId, string message)
    {
        if (_connections.TryGetValue(connectionId, out var webSocket))
        {
            if (webSocket.State == WebSocketState.Open)
            {
                var bytes = Encoding.UTF8.GetBytes(message);
                await webSocket.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None
                );
            }
        }
    }

    public async Task SendAsync<T>(string connectionId, T messageContent) where T : ISendable
    {
        if (_connections.TryGetValue(connectionId, out var webSocket))
        {
            if (webSocket.State == WebSocketState.Open)
            {
                string json = messageContent.GetMessageContent();
                try
                {
                    json = JsonSerializer.Serialize<T>(messageContent, _jsonOptions);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Exception in serialisation: " + e);
                }
                
                var bytes = Encoding.UTF8.GetBytes(json);
                await webSocket.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None
                );
            }
        }
    }

    public async Task SendAsyncToUser(int userId, MessageDto message)
    {
        if (_userIdToConnectionId.TryGetValue(userId, out var connectionId)) {
            await SendAsync<MessageDto>(connectionId, message);
        }
    }

    public async Task BroadcastAsync(string message, string excludeConnectionId = null)
    {
        var tasks = new List<Task>();

        foreach (var pair in _connections)
        {
            if (pair.Key != excludeConnectionId && pair.Value.State == WebSocketState.Open)
            {
                tasks.Add(SendAsync(pair.Key, message));
            }
        }

        await Task.WhenAll(tasks);
    }
}