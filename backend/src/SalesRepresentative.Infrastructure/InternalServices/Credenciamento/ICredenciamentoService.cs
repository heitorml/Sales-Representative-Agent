using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;

namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento
{
    /// <summary>Define operações para solicitar a habilitação de um cliente.</summary>
    public interface ICredenciamentoService
    {
        /// <summary>Envia uma solicitação de habilitação para credenciamento.</summary>
        /// <param name="request">Os dados cadastrais e comerciais do cliente.</param>
        /// <returns>A resposta HTTP do serviço de credenciamento.</returns>
        Task<HttpResponseMessage> RequestHabilitacao(RequestHabilitacao request);
    }
}
