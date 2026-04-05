using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Locations;

/// <summary>Represents a location node in the world.</summary>
public class LocationNode : BaseEntity
{
    /// <summary>Gets or sets the location name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the human DM-authored description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the AI-generated description (cached on first visit).</summary>
    public string? GeneratedDescription { get; set; }

    /// <summary>Gets or sets a value indicating whether the description has been edited by a human DM.</summary>
    public bool DescriptionEditedByHumanDm { get; set; }

    /// <summary>Gets or sets the location node type.</summary>
    public LocationNodeType LocationNodeType { get; set; }

    /// <summary>Gets or sets the parent location ID (self-referencing).</summary>
    public Guid? ParentLocationId { get; set; }

    /// <summary>Gets or sets the parent location.</summary>
    public LocationNode? ParentLocation { get; set; }

    /// <summary>Gets or sets the child locations.</summary>
    public ICollection<LocationNode> ChildLocations { get; set; } = new List<LocationNode>();

    /// <summary>Gets or sets the exits from this location.</summary>
    public ICollection<LocationExit> ExitsFrom { get; set; } = new List<LocationExit>();

    /// <summary>Gets or sets the exits to this location.</summary>
    public ICollection<LocationExit> ExitsTo { get; set; } = new List<LocationExit>();
}
