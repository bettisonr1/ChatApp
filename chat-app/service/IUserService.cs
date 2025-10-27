using chat_app_c.model.dto.user;
using model.dto.user;

namespace chat_app_c.service;

public interface IUserService
{
    public Task<UserDto> RegisterUser(CreateUserDto user);
}