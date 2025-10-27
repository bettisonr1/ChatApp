using chat_app_c.data;
using chat_app_c.model;
using chat_app_c.model.dto.user;
using chat_app_c.service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using model.dto.user;

namespace chat_app_c.controller;

[Route("/api/[controller]")]
[ApiController]
public class UserController(AppDbContext dbContext,
                        IUserService userService) : ControllerBase
{

    private readonly AppDbContext _dbContext = dbContext;
    private readonly IUserService _userService = userService;

    [HttpGet("{id}")]
    public async Task<User?> GetById(int id)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateUserDto user)
    {
        UserDto createdUser = await _userService.RegisterUser(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, createdUser);
    }
}