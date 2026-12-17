using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Requests
{
    public sealed record SendInteractiveMessageRequest
    {
        [JsonPropertyName("messaging_product")]
        public string MessagingProduct { get; init; } = "whatsapp";

        [JsonPropertyName("recipient_type")]
        public string RecipientType { get; init; } = "individual";

        [JsonPropertyName("to")]
        public string To { get; init; } = default!;

        [JsonPropertyName("type")]
        public string Type { get; init; } = "interactive";

        [JsonPropertyName("interactive")]
        public InteractiveContent Interactive { get; init; } = default!;

        [JsonPropertyName("document")]
        public DocumentContent Document { get; init; } = default!;
    }

    public sealed record InteractiveContent
    {
        [JsonPropertyName("type")]
        public string Type { get; init; } = "button";

        [JsonPropertyName("header")]
        public InteractiveHeader? Header { get; init; }

        [JsonPropertyName("body")]
        public InteractiveBody Body { get; init; } = default!;

        [JsonPropertyName("footer")]
        public InteractiveFooter? Footer { get; init; }

        [JsonPropertyName("action")]
        public InteractiveAction Action { get; init; } = default!;

    }

    public sealed record InteractiveHeader
    {
        // Header "type" can be "text", "image", "document", etc.
        [JsonPropertyName("type")]
        public string Type { get; init; } = "text";

        // When header is text:
        [JsonPropertyName("text")]
        public string? Text { get; init; }

        // When header is media (image/document) the object typically contains an "id"
        [JsonPropertyName("image")]
        public MediaReference? Image { get; init; }

        [JsonPropertyName("document")]
        public MediaReference? Document { get; init; }
    }

    public sealed record MediaReference
    {
        [JsonPropertyName("id")]
        public string Id { get; init; } = default!;
    }

    public sealed record InteractiveBody
    {
        [JsonPropertyName("text")]
        public string Text { get; init; } = default!;
    }

    public sealed record InteractiveFooter
    {
        [JsonPropertyName("text")]
        public string Text { get; init; } = default!;
    }

    public sealed record InteractiveAction
    {

        [JsonPropertyName("name")]
        public string Name { get; init; } = "cta_url";

        [JsonPropertyName("buttons")]
        public List<InteractiveButton> Buttons { get; init; } = new();


        [JsonPropertyName("parameters")]
        public CtaUrlParameters Parameters { get; init; } = default!;

        [JsonPropertyName("cards")]
        public List<Card> Cards { get; init; } = default!;


    }

    public sealed record InteractiveButton
    {
        // For button type "reply"
        [JsonPropertyName("type")]
        public string Type { get; init; } = "reply";

        [JsonPropertyName("reply")]
        public InteractiveReply Reply { get; init; } = default!;
    }

    public sealed record InteractiveReply
    {
        [JsonPropertyName("id")]
        public string Id { get; init; } = default!;

        [JsonPropertyName("title")]
        public string Title { get; init; } = default!;
    }



    //documentos
    public sealed record DocumentContent
    {
        // The media id returned by WhatsApp / Media upload
        [JsonPropertyName("id")]
        public string Id { get; init; } = default!;

        [JsonPropertyName("filename")]
        public string? Filename { get; init; }

        [JsonPropertyName("caption")]
        public string? Caption { get; init; }
    }



    //Url
    public sealed record CtaUrlParameters
    {
        [JsonPropertyName("display_text")]
        public string DisplayText { get; init; } = default!;

        [JsonPropertyName("url")]
        public string Url { get; init; } = default!;
    }


    // New: Models for "cards" array used in CTA URL carousels
    public sealed record Card
    {
        [JsonPropertyName("card_index")]
        public int CardIndex { get; init; }

        [JsonPropertyName("type")]
        public string Type { get; init; } = "cta_url";

        [JsonPropertyName("header")]
        public CardHeader? Header { get; init; }

        [JsonPropertyName("body")]
        public CardBody? Body { get; init; }

        [JsonPropertyName("action")]
        public CardAction? Action { get; init; }
    }

    public sealed record CardHeader
    {
        // Typically "image" for the sample payload
        [JsonPropertyName("type")]
        public string Type { get; init; } = "image";

        [JsonPropertyName("image")]
        public CardImage? Image { get; init; }
    }

    public sealed record CardImage
    {
        [JsonPropertyName("link")]
        public string Link { get; init; } = default!;
    }

    public sealed record CardBody
    {
        [JsonPropertyName("text")]
        public string Text { get; init; } = default!;
    }

    public sealed record CardAction
    {
        [JsonPropertyName("name")]
        public string Name { get; init; } = "cta_url";

        [JsonPropertyName("parameters")]
        public CtaUrlParameters Parameters { get; init; } = default!;
    }
}