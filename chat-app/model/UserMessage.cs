namespace chat_app_c.model;
public class UserMessage
{
    public int UserId { get; set; }
    public User? User { get; set; }
    public int MessageId { get; set; }
    public Message? Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}
