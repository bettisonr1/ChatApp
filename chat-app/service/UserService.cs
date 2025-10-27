using chat_app_c.data;
using chat_app_c.model;
using chat_app_c.model.dto.user;
using chat_app_c.service.security;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using model.dto.user;

namespace chat_app_c.service;

public class UserService(IPasswordHashService passwordHashService,
                            AppDbContext appDbContext) : IUserService
{
    private readonly IPasswordHashService _passwordHashService = passwordHashService;
    private readonly AppDbContext _dbContext = appDbContext;

    public async Task<UserDto> RegisterUser(CreateUserDto user)
    {
        User userToRegister = new()
        {
            Fullname = user.Fullname,
            Username = user.Username,
            Password = _passwordHashService.Hash(user.Password)
        };
        EntityEntry<User> createdUser = await _dbContext.Users.AddAsync(userToRegister);
        await _dbContext.SaveChangesAsync();
        return new UserDto
        {
            Id = createdUser.Entity?.Id ?? 0,
            Fullname = createdUser.Entity?.Fullname ?? string.Empty,
            Username = createdUser.Entity?.Username ?? string.Empty
        };
    }
}
