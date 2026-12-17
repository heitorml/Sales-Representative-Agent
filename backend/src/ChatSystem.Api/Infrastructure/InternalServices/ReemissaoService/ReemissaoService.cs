using Eva.Infrastructure.InternalServices.HTTP;
using Eva.Infrastructure.InternalServices.ReemissaoService.Reemissao;
using Microsoft.ApplicationInsights;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Eva.Infrastructure.InternalServices.ReemissaoService
{
    public class ReemissaoService : IReemissaoService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        //private readonly TelemetryClient _telemetry;
        private readonly ILogger<ReemissaoService> _logger;

        public ReemissaoService(
            IHttpService httpService,
            IConfiguration configuration,
            //TelemetryClient telemetry,
            ILogger<ReemissaoService> logger)
        {
            this._httpService = httpService;
            _configuration = configuration;
            //_telemetry = telemetry;
            _logger = logger;
        }

        public async Task<string> ConfirmarReemissao(string id)
        {
            var URL_API = _configuration["ReemissaoService:FullUrl"] ?? "https://api.ticket.edenred.com/AssistenteVirtual.API/usuarios/cartoes/reemissoes";
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "token",  _configuration["ReemissaoService:Token"] ?? "6785ea7b-3c73-4b32-a1f8-93f06834660a" }
            };
            URL_API = $"{URL_API}/{id}";

            Console.WriteLine($"URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - ConfirmarReemissao - ROTA URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - ConfirmarReemissao - REQUEST HEADER: {JsonSerializer.Serialize(headers)}");

            return await _httpService.PostAsync<string>(URL_API, null, headers);
        }

        public async Task<string> SolicitarReemissao(SolicitacaoReemissao solicitacao)
        {
            var URL_API = _configuration["ReemissaoService:FullUrl"] ?? "https://api.ticket.edenred.com/AssistenteVirtual.API/usuarios/cartoes/reemissoes";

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
                { "card_number", solicitacao.NumeroCartao },
                { "token",  _configuration["ReemissaoService:Token"] ?? "6785ea7b-3c73-4b32-a1f8-93f06834660a" }
            };


            Console.WriteLine($"URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - SolicitarReemissao - ROTA URL: {URL_API}");
            _logger.LogInformation(@$"ReemissaoService - SolicitarReemissao - REQUEST HEADER: {JsonSerializer.Serialize(headers)}");
            _logger.LogInformation(@$"ReemissaoService - SolicitarReemissao - REQUEST PAYLOAD: {JsonSerializer.Serialize(queryParams)}");

            var retorno = await _httpService.GetAsync<RetornoSolicitacaoReemissao>(URL_API, queryParams, headers);
            // Desserializa o JSON



            string[] parts = retorno.Links.FirstOrDefault().href.Split('/');

            // Pega o último elemento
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
