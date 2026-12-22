namespace SalesRepresentative.Domain.Entities;

/// <summary>Defines the identifier shared by persisted domain entities.</summary>
public interface IEntity
{
    /// <summary>Gets or sets the entity's unique identifier.</summary>
    Guid Id { get; set; }
}
