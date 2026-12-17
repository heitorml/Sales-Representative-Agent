using System.Text.Json.Serialization;

namespace SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses
{
    public class WhatsAppResponse
    {
        [JsonPropertyName("messaging_product")]
        public string? MessagingProduct { get; set; }

        [JsonPropertyName("contacts")]
        public List<ShortContact>? Contacts { get; set; }

        [JsonPropertyName("messages")]
        public List<MessageReference>? Messages { get; set; }
    }

    public class ShortContact
    {
        [JsonPropertyName("input")]
        public string? Input { get; set; }

        [JsonPropertyName("wa_id")]
        public string? WaId { get; set; }
    }

    public class MessageReference
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
