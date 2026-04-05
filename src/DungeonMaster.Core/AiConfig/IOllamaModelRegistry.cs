namespace DungeonMaster.Core.AiConfig;

/// <summary>Provides access to configured Ollama models.</summary>
public interface IOllamaModelRegistry
{
    /// <summary>Gets installed Ollama models.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The installed models.</returns>
    Task<IReadOnlyList<InstalledOllamaModel>> GetInstalledModelsAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the active configuration for a capability.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The configuration or <c>null</c> if none.</returns>
    Task<AiModelConfiguration?> GetActiveConfigurationAsync(
        OllamaModelCapability capability,
        CancellationToken cancellationToken = default);

    /// <summary>Sets the active model for a capability.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="modelName">The model name.</param>
    /// <param name="configuredBy">The user configuring the model.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task SetActiveModelAsync(
        OllamaModelCapability capability,
        string modelName,
        string configuredBy,
        CancellationToken cancellationToken = default);
}
