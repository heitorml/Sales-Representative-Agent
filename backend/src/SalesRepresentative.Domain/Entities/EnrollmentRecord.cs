namespace SalesRepresentative.Domain.Entities;

/// <summary>Represents a commercial enrollment request and its serialized data.</summary>
public sealed class EnrollmentRecord : IEntity
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <summary>Gets or sets the document number associated with the enrollment.</summary>
    public string documentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the enrollment request identifier.</summary>
    public string uuid { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the enrollment is promotional.</summary>
    public bool serparPromotional { get; set; }

    /// <summary>Gets or sets the serialized contact information.</summary>
    public string ContactJson { get; set; } = "{}";

    /// <summary>Gets or sets the serialized bank information.</summary>
    public string BankDataJson { get; set; } = "{}";

    /// <summary>Gets or sets the serialized affiliations.</summary>
    public string AffiliationsJson { get; set; } = "[]";

    /// <summary>Gets or sets the serialized enrollment response.</summary>
    public string ResponseJson { get; set; } = "{}";

    /// <summary>Gets or sets the UTC date and time when the record was created.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
