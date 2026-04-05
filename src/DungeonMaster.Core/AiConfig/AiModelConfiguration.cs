using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.AiConfig;

/// <summary>Represents the active model configuration.</summary>
public sealed class AiModelConfiguration : BaseEntity
{
    /// <summary>Gets or sets the capability.</summary>
    public OllamaModelCapability Capability { get; set; }

    /// <summary>Gets or sets the model name.</summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether this configuration is active.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the configuration timestamp.</summary>
    public DateTime ConfiguredAt { get; set; }

    /// <summary>Gets or sets the user who configured the model.</summary>
    public string ConfiguredBy { get; set; } = string.Empty;
}
