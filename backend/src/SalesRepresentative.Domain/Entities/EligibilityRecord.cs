namespace SalesRepresentative.Domain.Entities;

/// <summary>Represents an eligibility lookup and its response payload.</summary>
public sealed class EligibilityRecord : IEntity
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <summary>Gets or sets the document number used for the eligibility lookup.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the serialized response returned to the caller.</summary>
    public string ResponseJson { get; set; } = "{}";

    /// <summary>Gets or sets the UTC date and time when the record was created.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
