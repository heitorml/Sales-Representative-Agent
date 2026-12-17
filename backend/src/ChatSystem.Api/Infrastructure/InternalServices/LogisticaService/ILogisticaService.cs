using Eva.Infrastructure.InternalServices.LogisticaService.Models;

namespace Eva.Infrastructure.InternalServices.LogisticaService
{
    public interface ILogisticaService
    {
        Task<DeliveryResponse> GetDeliveries(DeliveryFilterRequest filter, CancellationToken cancellationToken = default);
    }
}
