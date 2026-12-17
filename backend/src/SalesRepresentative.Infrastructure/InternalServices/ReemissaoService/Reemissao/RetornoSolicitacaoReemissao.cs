namespace SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao
{
    /// <summary>Representa um link de ação fornecido pela API.</summary>
    public class Link
    {
        public string rel { get; set; } = string.Empty;
        public string href { get; set; } = string.Empty;
        public string method { get; set; } = string.Empty;
    }

    /// <summary>Representa a resposta da API ao solicitar uma reemissão.</summary>
    public class RetornoSolicitacaoReemissao
    {
        public List<Link> Links { get; set; } = [];
    }

}
