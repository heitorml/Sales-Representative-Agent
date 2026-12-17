namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta
{
    /// <summary>Representa os dados de cartão, contrato e titular retornados pela consulta.</summary>
    public class ResponseConsultaCartao
    {
        public string numeroCnpj { get; set; } = string.Empty;
        public string numeroContrato { get; set; } = string.Empty;
        public string numeroCartao { get; set; } = string.Empty;
        public string listagemCartoes { get; set; } = string.Empty;
        public string statusConta { get; set; } = string.Empty;
        public string codigoProduto { get; set; } = string.Empty;
        public string nomePortador { get; set; } = string.Empty;
        public string dataNascimentoPortador { get; set; } = string.Empty;
        public string embossingContrato { get; set; } = string.Empty;
        public string identificacaoPortador { get; set; } = string.Empty;
        public string razaoSocialContrato { get; set; } = string.Empty;
    }
}
