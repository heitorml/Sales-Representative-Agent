namespace SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao
{
    public class Link
    {
        public string rel { get; set; } = string.Empty;
        public string href { get; set; } = string.Empty;
        public string method { get; set; } = string.Empty;
    }

    public class RetornoSolicitacaoReemissao
    {
        public List<Link> Links { get; set; } = [];
    }

}
