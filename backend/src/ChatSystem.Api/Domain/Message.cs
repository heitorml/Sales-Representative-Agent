using System;

namespace ChatSystem.Api.Domain;

public class Message
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Type { get; set; } = "text"; // text, image, list, button
    public object? Content { get; set; } // stored as JSON/Object in memory
    public DateTime Timestamp { get; set; }
    public bool IsUser { get; set; }
    public bool IsRead { get; set; } = false;
}
