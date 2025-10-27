using chat_app_c.data;
using chat_app_c.model;
using chat_app_c.service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace chat_app_c.controller;
[Route("/api/[controller]")]
[ApiController]
public class MessageController(AppDbContext dbContext, IMessageService messageService) : ControllerBase
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMessageService _messageService = messageService;

    [HttpGet("{id}")]
    public async Task<Message?> GetById(int id)
    {
        return await _dbContext.Messages
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    [HttpPut("markRead/{id}")]
    public async Task<ActionResult> MarkMessageRead(int id, [FromHeader(Name = "UserId")] int UserId)
    {
        try
        {
            await _messageService.MarkMessageRead(id, UserId);
        }
        catch (KeyNotFoundException e) {
            Console.WriteLine("No UserMessage found for Message: " + id + " and User: " + UserId
                + ". " + e);
            return NotFound();
        }
        catch (Exception e)
        {
            Console.WriteLine("Error performing Message Read Update: " + e);
            return Problem();
        }
        return Ok();
    }
}