namespace SalesRepresentative.Domain.Entities;

/// <summary>Represents a card reissue request and its current status.</summary>
public sealed class ReissueRecord : IEntity
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <summary>Gets or sets the customer's tax identifier.</summary>
    public string? Cpf { get; set; }

    /// <summary>Gets or sets the employee registration number.</summary>
    public string? Matricula { get; set; }

    /// <summary>Gets or sets the cardholder name.</summary>
    public string? Nome { get; set; }

    /// <summary>Gets or sets the cardholder's date of birth.</summary>
    public string? DataNascimento { get; set; }

    /// <summary>Gets or sets the reason for the reissue.</summary>
    public string? Motivo { get; set; }

    /// <summary>Gets or sets the payment card number.</summary>
    public string? NumeroCartao { get; set; }

    /// <summary>Gets or sets the product associated with the card.</summary>
    public string Produto { get; set; } = string.Empty;

    /// <summary>Gets or sets the current request status.</summary>
    public string Status { get; set; } = "Solicitada";

    /// <summary>Gets or sets the UTC date and time when the record was created.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
