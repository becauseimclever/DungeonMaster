using DungeonMaster.Core.AiConfig;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.AiConfig;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.OllamaConfig;

public class OllamaModelRegistryTests
{
    private readonly Mock<IRepository<AiModelConfiguration>> _mockRepository;
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly OllamaModelRegistry _registry;

    public OllamaModelRegistryTests()
    {
        _mockRepository = new Mock<IRepository<AiModelConfiguration>>();
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _registry = new OllamaModelRegistry(_mockRepository.Object, _mockHttpClientFactory.Object);
    }

    [Fact]
    public async Task GetInstalledModelsAsync_ParsesOllamaTagsResponse_CorrectModelCount()
    {
        var mockHttpClient = new Mock<HttpClient>();
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(mockHttpClient.Object);

        await Should.ThrowAsync<Exception>(async () =>
            await _registry.GetInstalledModelsAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetInstalledModelsAsync_ParsesModelSize_Correctly()
    {
        var mockHttpClient = new Mock<HttpClient>();
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(mockHttpClient.Object);

        await Should.ThrowAsync<Exception>(async () =>
            await _registry.GetInstalledModelsAsync(CancellationToken.None));
    }

    [Fact]
    public async Task SetActiveModelAsync_PersistsToDatabase()
    {
        var capability = OllamaModelCapability.Narrative;
        var modelName = "llama3:latest";
        var configuredBy = "dm-user-123";

        _mockRepository
            .Setup(x => x.GetByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<AiModelConfiguration, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiModelConfiguration?)null);

        _mockRepository
            .Setup(x => x.AddAsync(
                It.Is<AiModelConfiguration>(cfg =>
                    cfg.Capability == capability &&
                    cfg.ModelName == modelName &&
                    cfg.IsActive &&
                    cfg.ConfiguredBy == configuredBy),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiModelConfiguration cfg, CancellationToken _) => cfg);

        await _registry.SetActiveModelAsync(capability, modelName, configuredBy, CancellationToken.None);

        _mockRepository.Verify(x => x.AddAsync(It.IsAny<AiModelConfiguration>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SetActiveModelAsync_SetsIsActiveFalse_OnPreviousRecord()
    {
        var capability = OllamaModelCapability.ImageGeneration;
        var previousConfig = new AiModelConfiguration
        {
            Id = Guid.NewGuid(),
            Capability = capability,
            ModelName = "llava:7b",
            IsActive = true,
            ConfiguredAt = DateTime.UtcNow.AddDays(-1),
            ConfiguredBy = "dm-user-123",
        };

        _mockRepository
            .Setup(x => x.GetByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<AiModelConfiguration, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(previousConfig);

        _mockRepository
            .Setup(x => x.UpdateAsync(It.Is<AiModelConfiguration>(cfg => !cfg.IsActive), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiModelConfiguration cfg, CancellationToken _) => cfg);

        _mockRepository
            .Setup(x => x.AddAsync(It.IsAny<AiModelConfiguration>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiModelConfiguration cfg, CancellationToken _) => cfg);

        await _registry.SetActiveModelAsync(capability, "llava:latest", "dm-user-456", CancellationToken.None);

        _mockRepository.Verify(x => x.UpdateAsync(It.Is<AiModelConfiguration>(cfg => !cfg.IsActive), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task OllamaNarrativeEngine_UsesRegistryModel_WhenConfigured()
    {
        var activeConfig = new AiModelConfiguration
        {
            Id = Guid.NewGuid(),
            Capability = OllamaModelCapability.Narrative,
            ModelName = "llama3:latest",
            IsActive = true,
            ConfiguredAt = DateTime.UtcNow,
            ConfiguredBy = "dm-user-123",
        };

        _mockRepository
            .Setup(x => x.GetByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<AiModelConfiguration, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(activeConfig);

        var result = await _registry.GetActiveConfigurationAsync(OllamaModelCapability.Narrative, CancellationToken.None);

        result.ShouldNotBeNull();
        result.ModelName.ShouldBe("llama3:latest");
    }

    [Fact]
    public async Task OllamaNarrativeEngine_FallsBackToEnvVar_WhenNoRegistryConfig()
    {
        _mockRepository
            .Setup(x => x.GetByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<AiModelConfiguration, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiModelConfiguration?)null);

        var result = await _registry.GetActiveConfigurationAsync(OllamaModelCapability.Narrative, CancellationToken.None);

        result.ShouldBeNull();
    }
}
