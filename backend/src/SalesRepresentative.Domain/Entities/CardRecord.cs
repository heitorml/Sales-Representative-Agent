namespace SalesRepresentative.Domain.Entities;

/// <summary>Represents a card query and its corresponding card information.</summary>
public sealed class CardRecord : IEntity
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <summary>Gets or sets the applicant's tax identifier used in the query.</summary>
    public string cpf { get; set; } = string.Empty;

    /// <summary>Gets or sets the applicant's date of birth used in the query.</summary>
    public string dataNascimento { get; set; } = string.Empty;

    /// <summary>Gets or sets the product code used in the query.</summary>
    public string produto { get; set; } = string.Empty;

    /// <summary>Gets or sets the request origin.</summary>
    public string origemSolicitacao { get; set; } = string.Empty;

    /// <summary>Gets or sets the unique request identifier.</summary>
    public string idUnicoSolicitacao { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract's tax identifier.</summary>
    public string numeroCnpj { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract number.</summary>
    public string numeroContrato { get; set; } = string.Empty;

    /// <summary>Gets or sets the card number.</summary>
    public string numeroCartao { get; set; } = string.Empty;

    /// <summary>Gets or sets the serialized list of cards.</summary>
    public string listagemCartoes { get; set; } = string.Empty;

    /// <summary>Gets or sets the account status.</summary>
    public string statusConta { get; set; } = string.Empty;

    /// <summary>Gets or sets the product code returned for the card.</summary>
    public string codigoProduto { get; set; } = string.Empty;

    /// <summary>Gets or sets the cardholder name.</summary>
    public string nomePortador { get; set; } = string.Empty;

    /// <summary>Gets or sets the cardholder's date of birth.</summary>
    public string dataNascimentoPortador { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract embossing information.</summary>
    public string embossingContrato { get; set; } = string.Empty;

    /// <summary>Gets or sets the cardholder identification information.</summary>
    public string identificacaoPortador { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract legal name.</summary>
    public string razaoSocialContrato { get; set; } = string.Empty;
}
