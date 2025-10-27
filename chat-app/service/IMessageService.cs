using chat_app_c.model;

namespace chat_app_c.service;
public interface IMessageService
{
    public Task<Message> PersistMessage(Message message);
    public Task MarkMessageRead(int MessageId, int UserId);
}