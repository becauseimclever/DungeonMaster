namespace DungeonMaster.Core.Entities;

/// <summary>Represents a settlement within a region.</summary>
public class Settlement : BaseEntity
{
    /// <summary>Gets or sets the settlement name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the settlement description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the region identifier.</summary>
    public Guid RegionId { get; set; }

    /// <summary>Gets or sets the region navigation.</summary>
    public Region? Region { get; set; }
}
