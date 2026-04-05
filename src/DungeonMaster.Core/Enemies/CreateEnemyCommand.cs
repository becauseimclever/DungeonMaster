using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Enemies;

/// <summary>Represents an enemy creation request.</summary>
public sealed record CreateEnemyCommand
{
    /// <summary>Gets the enemy name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the enemy description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the challenge rating.</summary>
    public decimal ChallengeRating { get; init; }

    /// <summary>Gets the max hit points.</summary>
    public int MaxHitPoints { get; init; }

    /// <summary>Gets the armor class.</summary>
    public int ArmorClass { get; init; }

    /// <summary>Gets the movement speed.</summary>
    public int Speed { get; init; }

    /// <summary>Gets the combat stats.</summary>
    public CombatStats CombatStats { get; init; } = new();

    /// <summary>Gets the optional ability list.</summary>
    public IReadOnlyList<EnemyAbility> Abilities { get; init; } = Array.Empty<EnemyAbility>();
}
