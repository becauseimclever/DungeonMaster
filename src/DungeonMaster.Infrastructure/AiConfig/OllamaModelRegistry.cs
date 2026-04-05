using System.Net.Http.Json;
using System.Text.Json;

using DungeonMaster.Core.AiConfig;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Infrastructure.AiConfig;

/// <summary>Implements Ollama model discovery and configuration.</summary>
public sealed class OllamaModelRegistry : IOllamaModelRegistry
{
    private readonly IRepository<AiModelConfiguration> _repository;
    private readonly IHttpClientFactory _httpClientFactory;

    /// <summary>Initializes a new instance of the <see cref="OllamaModelRegistry"/> class.</summary>
    /// <param name="repository">Repository for AI model configurations.</param>
    /// <param name="httpClientFactory">HTTP client factory for Ollama API calls.</param>
    public OllamaModelRegistry(
        IRepository<AiModelConfiguration> repository,
        IHttpClientFactory httpClientFactory)
    {
        _repository = repository;
        _httpClientFactory = httpClientFactory;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<InstalledOllamaModel>> GetInstalledModelsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("ollama");
            var response = await httpClient.GetAsync("/api/tags", cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var document = JsonDocument.Parse(content);

            if (!document.RootElement.TryGetProperty("models", out var modelsArray))
            {
                return Array.Empty<InstalledOllamaModel>();
            }

            var models = new List<InstalledOllamaModel>();
            foreach (var modelElement in modelsArray.EnumerateArray())
            {
                if (!modelElement.TryGetProperty("name", out var nameProperty))
                {
                    continue;
                }

                var name = nameProperty.GetString() ?? string.Empty;
                var size = modelElement.TryGetProperty("size", out var sizeProperty)
                    ? sizeProperty.GetInt64()
                    : 0L;

                var modifiedAt = modelElement.TryGetProperty("modified_at", out var modifiedProperty)
                    ? DateTime.TryParse(modifiedProperty.GetString(), out var parsedDate)
                        ? parsedDate.ToUniversalTime()
                        : DateTime.UtcNow
                    : DateTime.UtcNow;

                models.Add(new InstalledOllamaModel(name, size, modifiedAt, true));
            }

            return models.AsReadOnly();
        }
        catch (HttpRequestException ex)
        {
            throw new OllamaUnavailableException("Failed to connect to Ollama service", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new OllamaUnavailableException("Ollama service request timed out", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<AiModelConfiguration?> GetActiveConfigurationAsync(
        OllamaModelCapability capability,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetByConditionAsync(
            cfg => cfg.Capability == capability && cfg.IsActive,
            cancellationToken);
    }

    /// <inheritdoc/>
    public async Task SetActiveModelAsync(
        OllamaModelCapability capability,
        string modelName,
        string configuredBy,
        CancellationToken cancellationToken = default)
    {
        var existingConfig = await _repository.GetByConditionAsync(
            cfg => cfg.Capability == capability && cfg.IsActive,
            cancellationToken);

        if (existingConfig != null)
        {
            existingConfig.IsActive = false;
            await _repository.UpdateAsync(existingConfig, cancellationToken);
        }

        var newConfig = new AiModelConfiguration
        {
            Capability = capability,
            ModelName = modelName,
            IsActive = true,
            ConfiguredAt = DateTime.UtcNow,
            ConfiguredBy = configuredBy,
        };

        await _repository.AddAsync(newConfig, cancellationToken);
    }
}
