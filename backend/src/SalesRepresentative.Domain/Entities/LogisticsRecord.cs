namespace SalesRepresentative.Domain.Entities;

/// <summary>Represents stored delivery results indexed by logistics search filters.</summary>
public sealed class LogisticsRecord : IEntity
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <summary>Gets or sets the shipment tracking reference.</summary>
    public string? Hawb { get; set; }

    /// <summary>Gets or sets the employee name associated with the delivery.</summary>
    public string? NomeColaborador { get; set; }

    /// <summary>Gets or sets the order number.</summary>
    public long Pedido { get; set; }

    /// <summary>Gets or sets the customer legal name.</summary>
    public string? RazaoSocialCliente { get; set; }

    /// <summary>Gets or sets the customer tax identifier.</summary>
    public string? CnpjCliente { get; set; }

    /// <summary>Gets or sets the serialized delivery response list.</summary>
    public string DeliveriesJson { get; set; } = "[]";

    /// <summary>Gets or sets the UTC date and time when the record was created.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
