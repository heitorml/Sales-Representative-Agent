namespace SalesRepresentative.Domain.Entities;

/// <summary>Represents the balance associated with a payment card.</summary>
public sealed class BalanceRecord : IEntity
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <summary>Gets or sets the payment card number.</summary>
    public string CardNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the current card balance.</summary>
    public string? CardBalance { get; set; }

    /// <summary>Gets or sets the UTC date and time when the balance was last updated.</summary>
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
