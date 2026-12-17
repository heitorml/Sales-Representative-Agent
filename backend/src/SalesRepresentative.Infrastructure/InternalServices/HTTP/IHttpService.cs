namespace SalesRepresentative.Infrastructure.InternalServices.HTTP
{
    /// <summary>Define operações HTTP usadas pelos serviços internos.</summary>
    public interface IHttpService
    {
        /// <summary>Envia uma solicitação GET e desserializa a resposta para o tipo solicitado.</summary>
        /// <typeparam name="T">O tipo do conteúdo esperado na resposta.</typeparam>
        /// <param name="baseUrl">O endereço base do recurso.</param>
        /// <param name="queryParams">Os parâmetros opcionais da consulta.</param>
        /// <param name="headers">Os cabeçalhos opcionais da solicitação.</param>
        /// <returns>O conteúdo desserializado ou <see langword="null"/> quando a resposta não contém conteúdo compatível.</returns>
        Task<T?> GetAsync<T>(string baseUrl, Dictionary<string, string?>? queryParams = null, Dictionary<string, string>? headers = null);

        /// <summary>Envia uma solicitação POST e desserializa a resposta para o tipo solicitado.</summary>
        /// <typeparam name="T">O tipo do conteúdo esperado na resposta.</typeparam>
        /// <param name="url">O endereço do recurso.</param>
        /// <param name="data">O conteúdo JSON opcional enviado no corpo.</param>
        /// <param name="headers">Os cabeçalhos opcionais da solicitação.</param>
        /// <param name="queryParams">Os parâmetros opcionais da consulta.</param>
        /// <returns>O conteúdo desserializado ou <see langword="null"/> quando a resposta não contém conteúdo compatível.</returns>
        Task<T?> PostAsync<T>(string url, string? data, Dictionary<string, string>? headers = null, Dictionary<string, string?>? queryParams = null);

        /// <summary>Envia uma solicitação POST e retorna a resposta HTTP sem desserializar o conteúdo.</summary>
        /// <param name="url">O endereço do recurso.</param>
        /// <param name="data">O conteúdo JSON opcional enviado no corpo.</param>
        /// <param name="headers">Os cabeçalhos opcionais da solicitação.</param>
        /// <param name="queryParams">Os parâmetros opcionais da consulta.</param>
        /// <returns>A resposta HTTP recebida do servidor.</returns>
        Task<HttpResponseMessage> PostAsync(string url, string? data, Dictionary<string, string>? headers = null, Dictionary<string, string?>? queryParams = null);
    }
}
