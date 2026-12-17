using System.Globalization;
using System.Web;

namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models
{
    /// <summary>Fornece operações de formatação para filtros de entrega.</summary>
    public static class DeliveryFilterRequestExtensions
    {
        /// <summary>Converte os filtros preenchidos em parâmetros de consulta codificados para URL.</summary>
        /// <param name="request">Os filtros de entrega a converter.</param>
        /// <returns>A sequência de parâmetros codificada ou uma string vazia quando não há filtros.</returns>
        public static string ToQueryString(this DeliveryFilterRequest request)
        {
            if (request == null) return string.Empty;

            var parts = new List<string>();

            static string Encode(object? value)
            {
                return value is null ? string.Empty : HttpUtility.UrlEncode(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
            }

            void AddIf(string key, object? value, Func<object?, bool>? predicate = null)
            {
                if (value == null) return;
                if (predicate != null && !predicate(value)) return;

                var encoded = Encode(value);
                if (!string.IsNullOrEmpty(encoded))
                    parts.Add($"{key}={encoded}");
            }

            // strings
            AddIf("Hawb", request.Hawb, v => !string.IsNullOrWhiteSpace((string)v!));
            //AddIf("AR", request.Hawb, v => !string.IsNullOrWhiteSpace((string)v!));
            //AddIf("ContratoCliente", request.ContratoCliente, v => !string.IsNullOrWhiteSpace((string)v!));
            AddIf("NomeColaborador", request.NomeColaborador, v => !string.IsNullOrWhiteSpace((string)v!));
            AddIf("RazaoSocialCliente", request.RazaoSocialCliente, v => !string.IsNullOrWhiteSpace((string)v!));
            AddIf("CnpjCliente", request.CnpjCliente, v => !string.IsNullOrWhiteSpace((string)v!));
            AddIf("Pedido", request.Pedido, v => Convert.ToInt64(v) != 0);

            if (parts.Count == 0) return string.Empty;
            return string.Join("&", parts);
        }
    }
}
