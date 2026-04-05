namespace DungeonMaster.Core.Locations;

/// <summary>Types of location nodes.</summary>
public enum LocationNodeType
{
    /// <summary>A building structure.</summary>
    Building,

    /// <summary>A dungeon room.</summary>
    DungeonRoom,

    /// <summary>A dungeon level.</summary>
    DungeonLevel,

    /// <summary>A ruin or abandoned structure.</summary>
    Ruin,

    /// <summary>A wilderness area.</summary>
    Wilderness,
}
