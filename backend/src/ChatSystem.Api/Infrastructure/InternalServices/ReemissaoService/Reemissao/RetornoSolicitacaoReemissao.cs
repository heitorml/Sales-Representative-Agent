namespace Eva.Infrastructure.InternalServices.ReemissaoService.Reemissao
{

    public class Link
    {
        public string rel { get; set; }
        public string href { get; set; }
        public string method { get; set; }
    }

    public class RetornoSolicitacaoReemissao
    {
        public List<Link> Links { get; set; }
    }

}
