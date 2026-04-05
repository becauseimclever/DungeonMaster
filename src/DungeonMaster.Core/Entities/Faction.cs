namespace DungeonMaster.Core.Entities;

/// <summary>Represents a faction within a world.</summary>
public class Faction : BaseEntity
{
    /// <summary>Gets or sets the faction name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the faction description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the alignment tendency.</summary>
    public string? AlignmentTendency { get; set; }

    /// <summary>Gets or sets the owning world identifier.</summary>
    public Guid WorldId { get; set; }

    /// <summary>Gets or sets the owning world.</summary>
    public World? World { get; set; }
}
