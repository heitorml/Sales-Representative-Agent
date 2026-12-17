using Eva.Infrastructure.InternalServices.Credenciamento.Credenciamento;

namespace Eva.Infrastructure.InternalServices.Credenciamento
{
    public interface ICredenciamentoService
    {
        public Task<HttpResponseMessage> RequestHabilitacao(RequestHabilitacao request);
    }
}
