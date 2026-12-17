using System.Text.Json.Serialization;

namespace SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses
{
    // Represents a WhatsApp message template (reservation_confirmation).
    public sealed record ReservationTemplate
    {
        [JsonPropertyName("name")]
        public string Name { get; init; } = "";

        [JsonPropertyName("language")]
        public string Language { get; init; } = "";

        [JsonPropertyName("category")]
        public string Category { get; init; } = "";

        [JsonPropertyName("parameter_format")]
        public string ParameterFormat { get; init; } = "";

        [JsonPropertyName("components")]
        public List<Component> Components { get; init; } = new();
    }

    // Generic component that covers header / body / footer / buttons components.
    public sealed record Component
    {
        [JsonPropertyName("type")]
        public string Type { get; init; } = ""; // "header" | "body" | "footer" | "buttons"

        // Optional for header components: "image" | "document" | "text" | "video"
        [JsonPropertyName("format")]
        public string Format { get; init; } = "";

        // For body/footer text components
        [JsonPropertyName("text")]
        public string Text { get; init; } = "";

        // Example payload; structure varies by component type
        [JsonPropertyName("example")]
        public ComponentExample? Example { get; init; }

        // Buttons array (present when type == "buttons")
        [JsonPropertyName("buttons")]
        public List<TemplateButton> Buttons { get; init; } = new();
    }

    // Example structures used in the template JSON
    public sealed record ComponentExample
    {
        // header example for media headers
        [JsonPropertyName("header_handle")]
        public List<string> HeaderHandle { get; init; } = new();

        // body example with named params
        [JsonPropertyName("body_text_named_params")]
        public List<BodyTextNamedParam> BodyTextNamedParams { get; init; } = new();
    }

    public sealed record BodyTextNamedParam
    {
        [JsonPropertyName("param_name")]
        public string ParamName { get; init; } = "";

        [JsonPropertyName("example")]
        public string Example { get; init; } = "";
    }

    // Button model covering url / phone_number / quick_reply types
    public sealed record TemplateButton
    {
        [JsonPropertyName("type")]
        public string Type { get; init; } = ""; // "url" | "phone_number" | "quick_reply"

        [JsonPropertyName("text")]
        public string Text { get; init; } = "";

        // For url buttons
        [JsonPropertyName("url")]
        public string Url { get; init; } = "";

        // For phone_number buttons
        [JsonPropertyName("phone_number")]
        public string PhoneNumber { get; init; } = "";
    }
}
