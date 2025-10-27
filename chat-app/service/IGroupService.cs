using chat_app_c.model;

namespace chat_app_c.service;
public interface IGroupService
{
    public Task<ICollection<UserGroup>> GetUserGroups(int userId);
}
