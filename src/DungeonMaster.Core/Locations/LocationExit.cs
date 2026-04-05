using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Locations;

/// <summary>Represents an exit from one location to another.</summary>
public class LocationExit : BaseEntity
{
    /// <summary>Gets or sets the source location ID.</summary>
    public Guid FromNodeId { get; set; }

    /// <summary>Gets or sets the source location.</summary>
    public LocationNode FromNode { get; set; } = default!;

    /// <summary>Gets or sets the destination location ID.</summary>
    public Guid ToNodeId { get; set; }

    /// <summary>Gets or sets the destination location.</summary>
    public LocationNode ToNode { get; set; } = default!;

    /// <summary>Gets or sets the direction of the exit.</summary>
    public Direction Direction { get; set; }

    /// <summary>Gets or sets a value indicating whether the exit is locked.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the optional required key item ID.</summary>
    public Guid? RequiredKeyItemId { get; set; }

    /// <summary>Gets or sets a value indicating whether the exit is hidden.</summary>
    public bool IsHidden { get; set; }
}
