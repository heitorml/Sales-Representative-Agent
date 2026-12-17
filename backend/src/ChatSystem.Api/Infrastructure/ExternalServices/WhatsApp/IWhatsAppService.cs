using Eva.Infrastructure.ExternalServices.WhatsApp.Responses;

namespace Eva.Infrastructure.ExternalServices.WhatsApp
{
    public interface IWhatsAppService
    {
        Task<string> SendMessageAsync(ReservationTemplate template);
    }
}
