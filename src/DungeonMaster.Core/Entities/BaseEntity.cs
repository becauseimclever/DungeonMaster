namespace DungeonMaster.Core.Entities;

/// <summary>Abstract base entity with common audit fields.</summary>
public abstract class BaseEntity
{
    /// <summary>Gets or sets the unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the UTC creation timestamp.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the UTC last-updated timestamp.</summary>
    public DateTime UpdatedAt { get; set; }
}
