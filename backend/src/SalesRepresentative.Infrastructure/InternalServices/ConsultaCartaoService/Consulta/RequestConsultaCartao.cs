namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta
{
    public class RequestConsultaCartao
    {
        public string cpf { get; set; } = string.Empty;
        public string dataNascimento { get; set; } = string.Empty;
        public string produto { get; set; } = string.Empty;
        public string origemSolicitacao { get; set; } = string.Empty;
        public string idUnicoSolicitacao { get; set; } = string.Empty;
    }
}
