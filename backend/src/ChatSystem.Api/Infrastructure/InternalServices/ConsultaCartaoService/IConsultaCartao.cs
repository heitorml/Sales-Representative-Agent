using Eva.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;

namespace Eva.Infrastructure.InternalServices.ConsultaCartaoService
{
    public interface IConsultaCartao
    {
        public Task<ResponseConsultaCartao> ConsultarCartao(RequestConsultaCartao request);
    }
}
