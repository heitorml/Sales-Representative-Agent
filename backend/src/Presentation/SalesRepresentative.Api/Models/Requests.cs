namespace SalesRepresentative.Api.Models
{
    public record SendMessageRequest(string UserId, string Subject, string Type, object Content);
}
