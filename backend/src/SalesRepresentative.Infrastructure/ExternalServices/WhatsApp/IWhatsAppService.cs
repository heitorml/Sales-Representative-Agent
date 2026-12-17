using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses;

namespace SalesRepresentative.Infrastructure.ExternalServices.WhatsApp
{
    public interface IWhatsAppService
    {
        Task<string> SendMessageAsync(ReservationTemplate template);
    }
}
