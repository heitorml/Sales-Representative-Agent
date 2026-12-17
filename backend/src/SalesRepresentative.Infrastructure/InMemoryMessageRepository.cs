using SalesRepresentative.Domain.Entities;
using System.Collections.Concurrent;

namespace SalesRepresentative.Infrastructure;

public interface IMessageRepository
{
    IEnumerable<Message> GetAll(string userId, string subject);
    void Add(Message message);
    void MarkAllAsRead(string userId, string subject);
}

public class InMemoryMessageRepository : IMessageRepository
{
    private readonly ConcurrentBag<Message> _messages = new();
    private int _currentId = 0;

    public InMemoryMessageRepository()
    {
    }

    public IEnumerable<Message> GetAll(string userId, string subject)
    {
        return _messages
            .Where(m => m.UserId == userId && m.Subject == subject)
            .OrderBy(m => m.Timestamp);
    }

    public void Add(Message message)
    {
        message.Id = Interlocked.Increment(ref _currentId);
        if (message.Timestamp == default)
        {
            message.Timestamp = DateTime.UtcNow;
        }
        _messages.Add(message);
    }

    public void MarkAllAsRead(string userId, string subject)
    {
        var targetMessages = _messages.Where(m => m.UserId == userId && m.Subject == subject);
        foreach (var message in targetMessages)
        {
            message.IsRead = true;
        }
    }
}
