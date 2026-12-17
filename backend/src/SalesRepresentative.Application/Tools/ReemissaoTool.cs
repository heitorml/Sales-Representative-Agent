using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    public class ReemissaoTool
    {
        private readonly IReemissaoService _reemissaoService;
        private readonly ILogger<ReemissaoTool> _logger;

        public ReemissaoTool(IReemissaoService reemissaoService, ILogger<ReemissaoTool> logger)
        {
            _reemissaoService = reemissaoService;
            _logger = logger;
        }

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
