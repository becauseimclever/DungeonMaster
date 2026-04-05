namespace DungeonMaster.Core.Entities;

/// <summary>Represents a region within a world.</summary>
public class Region : BaseEntity
{
    /// <summary>Gets or sets the region name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the region description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the terrain type (e.g., forest, desert).</summary>
    public string? TerrainType { get; set; }

    /// <summary>Gets or sets the political status.</summary>
    public string? PoliticalStatus { get; set; }

    /// <summary>Gets or sets the owning world identifier.</summary>
    public Guid WorldId { get; set; }

    /// <summary>Gets or sets the owning world.</summary>
    public World? World { get; set; }

    /// <summary>Gets or sets the settlements in this region.</summary>
    public ICollection<Settlement> Settlements { get; set; } = new List<Settlement>();
}
