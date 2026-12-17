namespace SalesRepresentative.Domain.Events
{

    public record MessageSentEvent(int MessageId, string UserId, string Subject, string Type, object Content, DateTime Timestamp);

}
