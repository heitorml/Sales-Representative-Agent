using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Solicita a reemissão de cartão e registra falhas da operação.</summary>
    public class ReemissaoTool
    {
        private readonly IReemissaoService _reemissaoService;
        private readonly ILogger<ReemissaoTool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ReemissaoTool"/>.</summary>
        /// <param name="reemissaoService">O serviço que envia solicitações de reemissão.</param>
        /// <param name="logger">O logger usado para registrar o resultado ou a falha da solicitação.</param>
        public ReemissaoTool(IReemissaoService reemissaoService, ILogger<ReemissaoTool> logger)
        {
            _reemissaoService = reemissaoService;
            _logger = logger;
        }

        /// <summary>Cria e envia uma solicitação de reemissão com os dados do titular e o motivo informado.</summary>
        /// <param name="cpf">O CPF do titular do cartão.</param>
        /// <param name="matricula">A matrícula do titular.</param>
        /// <param name="nome">O nome do titular.</param>
        /// <param name="dataNascimento">A data de nascimento do titular.</param>
        /// <param name="motivo">O motivo da solicitação de reemissão.</param>
        /// <returns>A confirmação fornecida pelo serviço de reemissão.</returns>
        [Description("Solicita uma reemissão do cartão.")]
        public async Task<string> SolicitarReemissaoCartao(
            string cpf,
            string matricula,
            string nome,
            string dataNascimento,
            string motivo)
        {
            try
            {
                var solicitacao = new SolicitacaoReemissao
                {
                    Cpf = cpf,
                    Matricula = matricula,
                    Nome = nome,
                    DataNascimento = dataNascimento,
                    Motivo = motivo
                };
                _logger.LogInformation("Iniciando solicitação de reemissão de cartão para CPF: {Cpf}", cpf);
                var resposta = await _reemissaoService.SolicitarReemissao(solicitacao);
                _logger.LogInformation("Solicitação de reemissão de cartão concluída para CPF: {Cpf}", cpf);
                return resposta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao solicitar reemissão de cartão para CPF: {Cpf}", cpf);
                throw;
            }
        }
    }
}
