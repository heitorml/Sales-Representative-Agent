using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;

namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento
{
    public interface ICredenciamentoService
    {
        public Task<HttpResponseMessage> RequestHabilitacao(RequestHabilitacao request);
    }
}
