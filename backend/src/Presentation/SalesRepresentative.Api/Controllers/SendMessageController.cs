using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Api.Models;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Domain.Events;
using SalesRepresentative.Infrastructure;

namespace SalesRepresentative.Api.Controllers;


[ApiController]
[Route("api/messages")]
[Authorize]
public class SendMessageController : ControllerBase
{
    private readonly IMessageRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public SendMessageController(IMessageRepository repository, IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] SendMessageRequest request)
    {
        var claimUserId = User.FindFirst("userId")?.Value;
        var finalUserId = claimUserId ?? request.UserId;

        if (string.IsNullOrEmpty(finalUserId))
        {
            return BadRequest("UserId is required.");
        }

        var message = new Message
        {
            UserId = finalUserId,
            Subject = request.Subject,
            Type = request.Type,
            Content = request.Content,
            IsUser = true,
            Timestamp = DateTime.UtcNow
        };

        _repository.Add(message);

        // Publish event via MassTransit
        await _publishEndpoint.Publish(
            new MessageSentEvent(
                message.Id, 
                message.UserId, 
                message.Subject, 
                message.Type, 
                message.Content, 
                message.Timestamp)
            );

        return CreatedAtAction(nameof(Post), new { id = message.Id }, message);
    }
}
