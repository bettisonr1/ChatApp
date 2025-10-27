using System.Collections.ObjectModel;
using chat_app_c.data;
using chat_app_c.model;
using Microsoft.EntityFrameworkCore;

namespace chat_app_c.service;
public class GroupService(AppDbContext dbContext, 
                            IDbContextFactory<AppDbContext> dbContextFactory) : IGroupService
{
    public readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<ICollection<UserGroup>> GetUserGroups(int userId)
    {
        //this is a hack to get around scope of DbContext being messed up for the current WebSockets set up
        using var dbContext = _dbContextFactory.CreateDbContext();
        List<UserGroup> userGroups = await dbContext.UserGroups.Where(u => u.UserId == userId).ToListAsync();
        return userGroups;
    }

    // protected virtual void OnGroupMessageReceived(GroupMessageReceivedArgs e)
    // {
    //     EventHandler<GroupMessageReceivedArgs> handler = GroupMessageReceived;
    //     if (handler != null)
    //     {
    //         handler(this, e);
    //     }
    // }

    // public event EventHandler<GroupMessageReceivedArgs> GroupMessageReceived;


}

public class GroupMessageReceivedArgs : EventArgs
{
    public int Threshold { get; set; }
    public DateTime TimeReached { get; set; }
}
