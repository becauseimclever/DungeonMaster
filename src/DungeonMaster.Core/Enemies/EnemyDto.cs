namespace DungeonMaster.Core.Enemies;

/// <summary>Represents a lightweight enemy view.</summary>
public sealed record EnemyDto
{
    /// <summary>Gets the enemy identifier.</summary>
    public Guid Id { get; init; }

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

    /// <summary>Gets the optional image identifier.</summary>
    public Guid? ImageId { get; init; }
}
