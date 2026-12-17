namespace SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao
{
    /// <summary>Representa os dados necessários para solicitar a reemissão de um cartão.</summary>
    public class SolicitacaoReemissao
    {
        public string? Cpf { get; set; }
        public string? Matricula { get; set; }
        public string? Nome { get; set; }
        public string? DataNascimento { get; set; }
        public string? Motivo { get; set; }
        public string? NumeroCartao { get; set; }

        public string Produto { get; set; } = string.Empty;
    }

}
