using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;

namespace SalesRepresentative.Infrastructure.InternalServices.ReemissaoService
{
    /// <summary>Define operações para solicitar e confirmar a reemissão de cartões.</summary>
    public interface IReemissaoService
    {
        /// <summary>Confirma uma solicitação de reemissão já registrada.</summary>
        /// <param name="id">O identificador da solicitação a confirmar.</param>
        /// <returns>A resposta textual do serviço de reemissão.</returns>
        Task<string> ConfirmarReemissao(string id);

        /// <summary>Registra uma nova solicitação de reemissão de cartão.</summary>
        /// <param name="solicitacao">Os dados do titular e da reemissão solicitada.</param>
        /// <returns>O identificador extraído da resposta da solicitação.</returns>
        Task<string> SolicitarReemissao(SolicitacaoReemissao solicitacao);
    }
}
