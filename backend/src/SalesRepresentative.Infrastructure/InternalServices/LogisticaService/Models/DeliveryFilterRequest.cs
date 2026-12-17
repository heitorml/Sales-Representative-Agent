namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models
{
    public class DeliveryFilterRequest
    {
        public string? Hawb { get; set; }
        public string? NomeColaborador { get; set; }
        public long Pedido { get; set; }
        public string? RazaoSocialCliente { get; set; }
        public string? CnpjCliente { get; set;}
        //public string AR { get; set; }
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public bool OrderByDescending { get; set; } = true;
    }

    public enum StatusEntrega
    {
        RemessaFechadaCorreios,
        Reprogramado,
        ReprogramadoViaSedex,
        EmProducao,
        ExpedidoForaDePrazoPelaProducao,
        RemessaFechadaParaDespacho,
        RemessaRetiradaPelaTransportadora,
        EntregaNaoRecebidaPelaTransportadora,
        PreparadoParaTransferenciaEntreTransportadoras,
        EntregaNaTransportadora,
        PreparadoParaTransferenciaEntreBases,
        TransferenciaRecebidaPelaBaseDeDestino,
        EntregaEmRota,
        EmAtraso,
        CustodiaNaTransportadora,
        DevolucaoSolicitadaPelaTicket,
        DevolucaoEmTransito,
        DevolucaoRecebidaPelaTicket,
        EntregaRealizada,
        Destruida,
        EntregaCancelada,
        ReprogramacaoSolicitada,
        SinistroOuExtravio,
        SolicitacaoDeColetaRecebida,
        ColetaAtrasada,
        ColetaRealizada,
        ColetaNaoRealizada,
        AnaliseDeRisco,
        AguardandoPostagemCorreios,
        ColetadoNaOperadora,
        DisponivelAgCorreios,
        ColetaGerada,
        ColetaSinistroOuExtravio,
        ColetaCancelada,
        AnaliseLogistica,
        InsucessoNaTentativaDeEntrega
    }
}
