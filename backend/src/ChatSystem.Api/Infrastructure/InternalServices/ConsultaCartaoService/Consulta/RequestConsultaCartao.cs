namespace Eva.Infrastructure.InternalServices.ConsultaCartaoService.Consulta
{
    public class RequestConsultaCartao
    {
        public string cpf { get; set; }
        public string dataNascimento { get; set; }
        public string produto { get; set; }
        public string origemSolicitacao { get; set; }
        public string idUnicoSolicitacao { get; set; }
    }
}
