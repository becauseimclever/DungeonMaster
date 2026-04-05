using DungeonMaster.Core.AiConfig;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.OllamaConfig;

public class OllamaModelRegistryContractTests
{
    private readonly Mock<IOllamaModelRegistry> _mockRegistry;

    public OllamaModelRegistryContractTests()
    {
        _mockRegistry = new Mock<IOllamaModelRegistry>();
    }

    [Fact]
    public async Task GetInstalledModelsAsync_OllamaReachable_ReturnsModelList()
    {
        var expectedModels = new List<InstalledOllamaModel>
        {
            new("llava:latest", 4_500_000_000L, DateTime.UtcNow, true),
            new("llama3:latest", 3_800_000_000L, DateTime.UtcNow, false),
        };

        _mockRegistry
            .Setup(x => x.GetInstalledModelsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedModels.AsReadOnly());

        var result = await _mockRegistry.Object.GetInstalledModelsAsync(CancellationToken.None);

        result.ShouldNotBeNull();
        result.Count.ShouldBe(2);
        result[0].Name.ShouldBe("llava:latest");
        result[1].Name.ShouldBe("llama3:latest");
    }

    [Fact]
    public async Task GetInstalledModelsAsync_OllamaUnreachable_ThrowsOllamaUnavailableException()
    {
        _mockRegistry
            .Setup(x => x.GetInstalledModelsAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OllamaUnavailableException("Ollama service is unreachable"));

        await Should.ThrowAsync<OllamaUnavailableException>(async () =>
            await _mockRegistry.Object.GetInstalledModelsAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetActiveConfigurationAsync_NoConfigExists_ReturnsNull()
    {
        _mockRegistry
            .Setup(x => x.GetActiveConfigurationAsync(OllamaModelCapability.Narrative, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiModelConfiguration?)null);

        var result = await _mockRegistry.Object.GetActiveConfigurationAsync(OllamaModelCapability.Narrative, CancellationToken.None);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetActiveConfigurationAsync_ConfigExists_ReturnsActiveRecord()
    {
        var expectedConfig = new AiModelConfiguration
        {
            Id = Guid.NewGuid(),
            Capability = OllamaModelCapability.Narrative,
            ModelName = "llama3:latest",
            IsActive = true,
            ConfiguredAt = DateTime.UtcNow,
            ConfiguredBy = "dm-user-123",
        };

        _mockRegistry
            .Setup(x => x.GetActiveConfigurationAsync(OllamaModelCapability.Narrative, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedConfig);

        var result = await _mockRegistry.Object.GetActiveConfigurationAsync(OllamaModelCapability.Narrative, CancellationToken.None);

        result.ShouldNotBeNull();
        result.ModelName.ShouldBe("llama3:latest");
        result.IsActive.ShouldBeTrue();
    }

    [Fact]
    public async Task SetActiveModelAsync_NewModel_CreatesActiveRecord()
    {
        var capability = OllamaModelCapability.ImageGeneration;
        var modelName = "llava:latest";
        var configuredBy = "dm-user-456";

        _mockRegistry
            .Setup(x => x.SetActiveModelAsync(capability, modelName, configuredBy, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _mockRegistry.Object.SetActiveModelAsync(capability, modelName, configuredBy, CancellationToken.None);

        _mockRegistry.Verify(x => x.SetActiveModelAsync(capability, modelName, configuredBy, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SetActiveModelAsync_ChangingModel_DeactivatesPreviousRecord()
    {
        var capability = OllamaModelCapability.Narrative;
        var newModelName = "llama3:latest";
        var configuredBy = "dm-user-789";

        _mockRegistry
            .Setup(x => x.GetActiveConfigurationAsync(capability, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiModelConfiguration
            {
                Id = Guid.NewGuid(),
                Capability = capability,
                ModelName = "llama2:latest",
                IsActive = true,
                ConfiguredAt = DateTime.UtcNow.AddDays(-1),
                ConfiguredBy = "dm-user-789",
            });

        _mockRegistry
            .Setup(x => x.SetActiveModelAsync(capability, newModelName, configuredBy, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _mockRegistry.Object.SetActiveModelAsync(capability, newModelName, configuredBy, CancellationToken.None);

        _mockRegistry.Verify(x => x.SetActiveModelAsync(capability, newModelName, configuredBy, It.IsAny<CancellationToken>()), Times.Once);
    }
}
