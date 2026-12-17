using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade
{
    public interface IEligibilityService
    {
        public Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request);
    }
}
