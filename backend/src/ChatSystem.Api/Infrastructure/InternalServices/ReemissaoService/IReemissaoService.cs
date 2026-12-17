using Eva.Infrastructure.InternalServices.ReemissaoService.Reemissao;

namespace Eva.Infrastructure.InternalServices.ReemissaoService
{
    public interface IReemissaoService
    {
        Task<string> ConfirmarReemissao(string id);
        public Task<string> SolicitarReemissao(SolicitacaoReemissao solicitacao);
    }
}
