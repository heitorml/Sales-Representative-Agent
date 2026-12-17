using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.ReemissaoService
{
    /// <summary>Solicita e confirma reemissões usando a API de cartões.</summary>
    public class ReemissaoService : IReemissaoService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ReemissaoService> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ReemissaoService"/>.</summary>
        /// <param name="httpService">O cliente HTTP usado para acessar a API de reemissão.</param>
        /// <param name="configuration">A configuração do endereço e do token da API.</param>
        /// <param name="logger">O logger usado para registrar as solicitações e confirmações.</param>
        public ReemissaoService(
            IHttpService httpService,
            IConfiguration configuration,
            //TelemetryClient telemetry,
            ILogger<ReemissaoService> logger)
        {
            this._httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">O endereço ou token não está configurado, ou a API retorna uma resposta vazia.</exception>
        public async Task<string> ConfirmarReemissao(string id)
        {
            var URL_API = _configuration["ReemissaoService:FullUrl"] ??      
                throw new InvalidOperationException("Configuration value 'ReemissaoService' is required.");
       
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "token",  _configuration["ReemissaoService:Token"]
                    ?? throw new InvalidOperationException("Configuration value 'ReemissaoService:token' is required.")
                }
            };

            URL_API = $"{URL_API}/{id}";

            Console.WriteLine($"URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - ConfirmarReemissao - ROTA URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - ConfirmarReemissao - REQUEST HEADER: {JsonSerializer.Serialize(headers)}");

            return await _httpService.PostAsync<string>(URL_API, null, headers)
                ?? throw new InvalidOperationException("The reissue confirmation returned an empty response.");
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">A configuração está incompleta, a API retorna vazio ou a resposta não contém um link válido.</exception>
        public async Task<string> SolicitarReemissao(SolicitacaoReemissao solicitacao)
        {
            var URL_API = _configuration["ReemissaoService:FullUrl"] ?? throw new InvalidOperationException("Configuration value 'ReemissaoService' is required."); ;

            var queryParams = new Dictionary<string, string?>
            {
                { "cpf", solicitacao.Cpf },
                { "matricula", solicitacao.Matricula == null ? string.Empty : solicitacao.Matricula },
                { "nome", solicitacao.Nome },
                { "dt_nascimento", solicitacao.DataNascimento },
                { "motivo", solicitacao.Motivo }
            };

            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "unique_id", "1" },
                { "product", solicitacao.Produto },
                { "origin_request", "IA" },
                { "card_number", solicitacao.NumeroCartao ?? string.Empty },
                { "token",  _configuration["ReemissaoService:Token"] ?? throw new InvalidOperationException("Configuration value 'ReemissaoService' is required.") } 
            };


            Console.WriteLine($"URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - SolicitarReemissao - ROTA URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - SolicitarReemissao - REQUEST HEADER: {JsonSerializer.Serialize(headers)}");
            _logger.LogInformation(@$"ReemissaoService - SolicitarReemissao - REQUEST PAYLOAD: {JsonSerializer.Serialize(queryParams)}");

            var retorno = await _httpService.GetAsync<RetornoSolicitacaoReemissao>(URL_API, queryParams, headers)
                ?? throw new InvalidOperationException("The reissue service returned an empty response.");
            var link = retorno.Links.FirstOrDefault()
                ?? throw new InvalidOperationException("The reissue response did not contain any links.");
            if (string.IsNullOrWhiteSpace(link.href))
            {
                throw new InvalidOperationException("The first reissue link did not contain a URL.");
            }

            string[] parts = link.href.Split('/');
            string id = parts[^1];

            Console.WriteLine($"ID Extraído: {id}");


            //_telemetry.TrackEvent("ReemissaoService",
            //      new Dictionary<string, string>
            //      {
            //          ["Headers"] = JsonSerializer.Serialize(headers),
            //          ["URL"] = URL_API,
            //          ["Params"] = JsonSerializer.Serialize(queryParams),
            //          ["Request"] = JsonSerializer.Serialize(solicitacao)
            //      });

            _logger.LogInformation("ReemissaoService: {Headers} {URL} {Request} {queryParams}",
                JsonSerializer.Serialize(headers),
                URL_API,
                JsonSerializer.Serialize(solicitacao),
                JsonSerializer.Serialize(queryParams));


            return id;
        }
    }
}
