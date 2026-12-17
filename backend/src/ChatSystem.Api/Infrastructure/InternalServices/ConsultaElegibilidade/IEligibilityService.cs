using Eva.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;

namespace Eva.Infrastructure.InternalServices.ConsultaElegibilidade
{
    public interface IEligibilityService
    {
        public Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request);
    }
}
