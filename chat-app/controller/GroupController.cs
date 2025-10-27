using chat_app_c.data;
using chat_app_c.model;
using chat_app_c.model.dto.user;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace chat_app_c.controller;
[Route("/api/[controller]")]
[ApiController]
public class GroupController(AppDbContext dbContext) : ControllerBase
{

    private readonly AppDbContext _dbContext = dbContext;

    [HttpGet("{id}")]
    public async Task<Group?> GetById(int id)
    { 
        return await _dbContext.Groups
            .Include(g => g.Users).FirstOrDefaultAsync(x => x.Id == id);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Group group)
    {
        foreach (User user in group.Users) {
            _dbContext.Users.Attach(user);
        }
        EntityEntry<Group> createdGroup = await _dbContext.Groups.AddAsync(group);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }

    [HttpPut("{id}/addUsers")]
    public async Task<ActionResult> AddUsers([FromBody] List<UserDto> users, int id)
    {
        foreach (UserDto user in users) {
            User? u = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id); 
            if (u == null)
            {
                return NotFound($"User with Id {user.Id} not found.");
            }
            _dbContext.Users.Attach(u);
            await _dbContext.UserGroups.AddAsync(new UserGroup { UserId = user.Id, GroupId = id });
        }
        await _dbContext.SaveChangesAsync();
        return Ok();
    }

}