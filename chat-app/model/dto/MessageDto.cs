using chat_app_c.model.dto.user;

namespace chat_app_c.model.dto;
public class MessageDto : ISendable
{

    public int Id { get; set; }
    public required string Content { get; set; }
    public required int GroupId { get; set; }
    public Group? Group { get; set; }
    public required int SenderId { get; set; }
    public required UserDto Sender { get; set; }
    public string GetMessageContent()
    {
        return Content;
    }
}