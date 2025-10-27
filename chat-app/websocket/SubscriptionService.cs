using System.Collections.Concurrent;
using System.Threading.Tasks;
using chat_app_c.model;
using chat_app_c.model.dto;
using chat_app_c.service;

namespace chat_app_c.websocket;

public class SubscriptionService : IDisposable
{

    IGroupService _groupService;
    WebSocketConnectionManager _webSocketConnectionManager;

    public SubscriptionService(IGroupService groupService, WebSocketConnectionManager webSocketConnectionManager)
    {
        _groupService = groupService;
        _webSocketConnectionManager = webSocketConnectionManager;
        // _webSocketConnectionManager.WebSocketConnectionEvent += SubscriptionServiceConnectionEventAsync;
    }

    private async void SubscriptionServiceConnectionEventAsync(WebSocketConnectionManager sender,
                                                    WebSocketConnectionEventArgs eventArgs)
    {
        switch (eventArgs.EventType)
        {
            case WebSocketEventType.CONNECTION_REMOVED:
                await UnSubscribe(eventArgs.UserId);
                break;
            case WebSocketEventType.CONNECTION_ADDED:
                await Subscribe(eventArgs.UserId);
                break;
            default:
                break;
        }
    }

    public async Task Subscribe(int userId)
    {
        ICollection<UserGroup> userGroups = await _groupService.GetUserGroups(userId);
        foreach (UserGroup ug in userGroups)
        {
            _webSocketConnectionManager.AddUserConnectionToGroup(ug.GroupId, userId);
        }
    }

    public async Task UnSubscribe(int userId)
    {
        ICollection<UserGroup> userGroups = await _groupService.GetUserGroups(userId);
        foreach (UserGroup ug in userGroups)
        {
            _webSocketConnectionManager.RemoveUserConnectionToGroup(ug.GroupId, userId);
        }
    }

    public async Task Publish(MessageDto message)
    {
        List<int> connectedGroupUsers = _webSocketConnectionManager.GetConnectedUsersForGroup(message.GroupId);

        foreach (int userId in connectedGroupUsers)
        {
            if (userId != message.SenderId) await _webSocketConnectionManager.SendAsyncToUser(userId, message);
        }
    }

    public void Dispose()
    {
        _webSocketConnectionManager.WebSocketConnectionEvent -= SubscriptionServiceConnectionEventAsync;
    }
}