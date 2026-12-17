using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses;
using Refit;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.WhatsAppApi
{
    public interface IWhatsAppApi
    {
        [Post("/{phoneNumberId}/message_templates")]
        Task<ApiResponse<JsonElement>> SendMessageTemplateAsync(
            [AliasAs("phoneNumberId")] string phoneNumberId,
            [Body] ReservationTemplate payload,
            [Header("Authorization")] string authorization);


        [Post("/v23.0/{phoneNumberId}/messages")]
        Task<ApiResponse<JsonElement>> SendTextMessageAsync(
            [AliasAs("phoneNumberId")] string phoneNumberId,
            [Body] ReservationTemplate payload,
            [Header("Authorization")] string authorization);
    }
}