namespace DungeonMaster.Core.AiConfig;

/// <summary>Represents an installed Ollama model.</summary>
public sealed record InstalledOllamaModel(
    string Name,
    long SizeBytes,
    DateTime InstalledAt,
    bool IsAvailable)
{
    /// <summary>Gets a value indicating whether the model supports images.</summary>
    public bool IsImageCapable =>
        Name.Contains("llava", StringComparison.OrdinalIgnoreCase)
        || Name.Contains("bakllava", StringComparison.OrdinalIgnoreCase)
        || Name.Contains("sdxl", StringComparison.OrdinalIgnoreCase)
        || Name.Contains("stable-diffusion", StringComparison.OrdinalIgnoreCase)
        || Name.Contains("flux", StringComparison.OrdinalIgnoreCase)
        || Name.Contains("vision", StringComparison.OrdinalIgnoreCase);
}
