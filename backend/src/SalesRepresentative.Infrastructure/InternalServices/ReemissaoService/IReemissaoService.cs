using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;

namespace SalesRepresentative.Infrastructure.InternalServices.ReemissaoService
{
    public interface IReemissaoService
    {
        Task<string> ConfirmarReemissao(string id);
        public Task<string> SolicitarReemissao(SolicitacaoReemissao solicitacao);
    }
}
