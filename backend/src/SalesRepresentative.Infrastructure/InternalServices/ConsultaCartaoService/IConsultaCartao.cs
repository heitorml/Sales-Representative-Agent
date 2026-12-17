using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService
{
    /// <summary>Define a consulta de dados de cartão, contrato e titular.</summary>
    public interface IConsultaCartao
    {
        /// <summary>Consulta os dados de cartão correspondentes à solicitação.</summary>
        /// <param name="request">Os critérios usados para localizar o cartão.</param>
        /// <returns>Os dados do cartão, contrato e titular encontrados.</returns>
        Task<ResponseConsultaCartao> ConsultarCartao(RequestConsultaCartao request);
    }
}
