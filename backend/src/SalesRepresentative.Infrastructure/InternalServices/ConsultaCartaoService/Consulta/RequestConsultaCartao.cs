namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta
{
    /// <summary>Representa os critérios enviados para consultar um cartão.</summary>
    public class RequestConsultaCartao
    {
        public string cpf { get; set; } = string.Empty;
        public string dataNascimento { get; set; } = string.Empty;
        public string produto { get; set; } = string.Empty;
        public string origemSolicitacao { get; set; } = string.Empty;
        public string idUnicoSolicitacao { get; set; } = string.Empty;
    }
}
