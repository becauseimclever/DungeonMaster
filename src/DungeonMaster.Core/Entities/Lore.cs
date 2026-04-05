namespace DungeonMaster.Core.Entities;

/// <summary>Represents a lore entry in the world.</summary>
public class Lore : BaseEntity
{
    /// <summary>Gets or sets the lore title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the lore content.</summary>
    public string? Content { get; set; }

    /// <summary>Gets or sets the owning world identifier.</summary>
    public Guid WorldId { get; set; }

    /// <summary>Gets or sets the owning world.</summary>
    public World? World { get; set; }
}
