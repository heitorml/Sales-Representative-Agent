namespace Eva.Infrastructure.InternalServices.LogisticaService.Models
{
    public class DeliveryListResponse
    {
        public int IdEntrega { get; set; }
        public string Hawb { get; set; }
        public string HAWBAnterior { get; set; }
        public string NumeroContrato { get; set; }
        public string CodigoRastreio { get; set; }
        public string RazaoSocialTransportadora { get; set; }
        public string DataProcessamento { get; set; }
        public string DataPrevisaoEntregaCliente { get; set; }
        public string DataPrevisaoEntrega { get; set; }
        public string DataPrevisaoHot { get; set; }
        public string DataBaixa { get; set; }
        public string DescricaoProduto { get; set; }
        public decimal Valor { get; set; }
        public int? Quantidade { get; set; }
        public string RazaoSocialCliente { get; set; }
        public string CnpjCliente { get; set; }
        public string UnidadeCliente { get; set; }
        public string CodigoUnidade { get; set; }
        public string Pedido { get; set; }
        public string DescricaoTipoRegiao { get; set; }
        public string Cep { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string DescricaoStatus { get; set; }
        public string DescricaoMotivo { get; set; }
        public string Observacao { get; set; }
        public string Logradouro { get; set; }
        public string TipoLogradouro { get; set; }
        public string NumeroLogradouro { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string NomeRecebedor { get; set; }
        public string TelefoneRecebedor { get; set; }
        public string RGRecebedor { get; set; }
        public string UsuarioCriacao { get; set; }
        public string UsuarioAlteracao { get; set; }
        public bool ClienteEspecial { get; set; }
        public string TipoEntrega { get; set; }
        public string Interlocutor { get; set; }
        public string TelefoneInterlocutor { get; set; }
        public bool PrimeiraVia { get; set; }
        public List<Produtos> Produtos { get; set; }

    }

    public class Produtos
    {
        public string Descricao { get; set; }
        public long? Pedido { get; set; }
        public int Cartoes { get; set; }
        public long Codigo { get; set; }
        public string Contrato { get; set; }

    }

    public class Contratos
    {
        public string Codigo { get; set; }
    }
}
