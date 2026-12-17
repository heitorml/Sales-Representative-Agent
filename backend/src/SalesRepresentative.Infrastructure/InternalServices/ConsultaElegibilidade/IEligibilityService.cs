using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade
{
    /// <summary>Define a consulta de elegibilidade de um cliente.</summary>
    public interface IEligibilityService
    {
        /// <summary>Envia o documento do cliente para consulta de elegibilidade.</summary>
        /// <param name="request">A solicitação que contém o documento a consultar.</param>
        /// <returns>A resposta HTTP do serviço de elegibilidade.</returns>
        Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request);
    }
}
