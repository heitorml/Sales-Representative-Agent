namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models
{
    /// <summary>Representa os dados de uma entrega retornada pela plataforma logística.</summary>
    public class DeliveryListResponse
    {
        public int IdEntrega { get; set; }
        public string Hawb { get; set; } = string.Empty;
        public string HAWBAnterior { get; set; } = string.Empty;
        public string NumeroContrato { get; set; } = string.Empty;
        public string CodigoRastreio { get; set; } = string.Empty;
        public string RazaoSocialTransportadora { get; set; } = string.Empty;
        public string DataProcessamento { get; set; } = string.Empty;
        public string DataPrevisaoEntregaCliente { get; set; } = string.Empty;
        public string DataPrevisaoEntrega { get; set; } = string.Empty;
        public string DataPrevisaoHot { get; set; } = string.Empty;
        public string DataBaixa { get; set; } = string.Empty;
        public string DescricaoProduto { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public int? Quantidade { get; set; }
        public string RazaoSocialCliente { get; set; } = string.Empty;
        public string CnpjCliente { get; set; } = string.Empty;
        public string UnidadeCliente { get; set; } = string.Empty;
        public string CodigoUnidade { get; set; } = string.Empty;
        public string Pedido { get; set; } = string.Empty;
        public string DescricaoTipoRegiao { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string DescricaoStatus { get; set; } = string.Empty;
        public string DescricaoMotivo { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public string Logradouro { get; set; } = string.Empty;
        public string TipoLogradouro { get; set; } = string.Empty;
        public string NumeroLogradouro { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string NomeRecebedor { get; set; } = string.Empty;
        public string TelefoneRecebedor { get; set; } = string.Empty;
        public string RGRecebedor { get; set; } = string.Empty;
        public string UsuarioCriacao { get; set; } = string.Empty;
        public string UsuarioAlteracao { get; set; } = string.Empty;
        public bool ClienteEspecial { get; set; }
        public string TipoEntrega { get; set; } = string.Empty;
        public string Interlocutor { get; set; } = string.Empty;
        public string TelefoneInterlocutor { get; set; } = string.Empty;
        public bool PrimeiraVia { get; set; }
        public List<Produtos> Produtos { get; set; } = [];
    }

    /// <summary>Representa um produto associado a uma entrega.</summary>
    public class Produtos
    {
        public string Descricao { get; set; } = string.Empty;
        public long? Pedido { get; set; }
        public int Cartoes { get; set; }
        public long Codigo { get; set; }
        public string Contrato { get; set; } = string.Empty;
    }

    /// <summary>Representa um contrato associado aos dados logísticos.</summary>
    public class Contratos
    {
        public string Codigo { get; set; } = string.Empty;
    }
}
