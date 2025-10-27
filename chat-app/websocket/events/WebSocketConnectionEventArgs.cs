namespace chat_app_c
{
    public class WebSocketConnectionEventArgs : EventArgs
    {
        public int UserId;
        public string? ConnectionId;

        public WebSocketEventType EventType; 
    }

    public enum WebSocketEventType
    {
        CONNECTION_ADDED,
        CONNECTION_REMOVED
    }
}