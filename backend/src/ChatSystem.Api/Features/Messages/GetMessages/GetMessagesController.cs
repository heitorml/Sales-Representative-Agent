using ChatSystem.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatSystem.Api.Features.Messages.GetMessages;

[ApiController]
[Route("api/messages")]
[Authorize]
public class GetMessagesController : ControllerBase
{
    private readonly IMessageRepository _repository;

    public GetMessagesController(IMessageRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] string subject, [FromQuery] string? userId)
    {
        // For security, we prefer the userId from the JWT claims if available
        var claimUserId = User.FindFirst("userId")?.Value;
        var finalUserId = claimUserId ?? userId;

        if (string.IsNullOrEmpty(finalUserId) || string.IsNullOrEmpty(subject))
        {
            return BadRequest("UserId (as claim or query) and Subject are required.");
        }

        var messages = _repository.GetAll(finalUserId, subject).ToList();
        _repository.MarkAllAsRead(finalUserId, subject);
        return Ok(messages);
    }
}
