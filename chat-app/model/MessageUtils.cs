namespace chat_app_c.model;

using System.Text.Json;
using chat_app_c.model.dto;
using chat_app_c.model.dto.user;

public static class MessageUtils
{
    public static Message ToMessage(string msgJson)
    {
        var message = JsonSerializer.Deserialize<Message>(msgJson)
            ?? throw new InvalidOperationException("Deserialization returned null.");
        return message;
    }

    public static MessageDto ToMessageDto(Message message)
    {
        return new MessageDto
        {
            Id = message.Id,
            Content = message.Content,
            SenderId = message.SenderId,
            Sender = new UserDto
            {
                Id = message.SenderId,
                Username = message.Sender?.Username ?? string.Empty
            },
            GroupId = message.GroupId
        };
    }
}
