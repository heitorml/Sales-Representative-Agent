using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService
{
    public interface IConsultaCartao
    {
        public Task<ResponseConsultaCartao> ConsultarCartao(RequestConsultaCartao request);
    }
}
