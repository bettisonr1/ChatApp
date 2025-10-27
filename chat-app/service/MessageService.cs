using chat_app_c.data;
using chat_app_c.model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace chat_app_c.service;
public class MessageService(IDbContextFactory<AppDbContext> dbContextFactory,
                        AppDbContext appDbContext) : IMessageService
{
    public readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly AppDbContext _appDbContext = appDbContext;

    public async Task<Message> PersistMessage(Message message)
    {

        // TODO persist a UserMessage with IsRead=false for every user in message.group
        using var dbContext = _dbContextFactory.CreateDbContext();

        User? sender = await dbContext.Users.FindAsync(message.SenderId);
        if(sender!=null) dbContext.Users.Attach(sender);
        dbContext.Groups.Attach(new Group { Id = message.GroupId });

        EntityEntry<Message> createdMessage = await dbContext.Messages.AddAsync(message);
        // here we await saveChanges to ensure the createMessage Entity has an Id populated by the DB
        await dbContext.SaveChangesAsync();

        List<UserGroup> userGroups = await dbContext.UserGroups.Where(ug => ug.GroupId == message.GroupId)
            .ToListAsync();
        
        if (userGroups != null)
        {
            foreach (UserGroup member in userGroups)
            {
                await dbContext.UserMessages.AddAsync(new UserMessage
                {
                    MessageId = createdMessage.Entity.Id,
                    UserId = member.UserId,
                    ReadAt = DateTime.UtcNow
                });
            }
        }

        await dbContext.SaveChangesAsync();
        return createdMessage.Entity;
    }

    public async Task MarkMessageRead(int MessageId, int UserId)
    {
        UserMessage? um = await _appDbContext.UserMessages
            .FirstOrDefaultAsync(um => um.UserId == UserId && um.MessageId == MessageId);
        if (um != null)
        {
            um.IsRead = true;
            um.ReadAt = DateTime.UtcNow;
            await _appDbContext.SaveChangesAsync();
        }
        else
        {
            throw new KeyNotFoundException();
        }
    }
}