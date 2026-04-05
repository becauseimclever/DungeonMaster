using DungeonMaster.Core.AiConfig;
using Shouldly;

namespace DungeonMaster.Core.Tests.OllamaConfig;

public class InstalledOllamaModelTests
{
    [Fact]
    public void InstalledOllamaModel_NameContainsLlava_IsImageCapableTrue()
    {
        var model = new InstalledOllamaModel("llava:latest", 4_500_000_000L, DateTime.UtcNow, true);

        model.IsImageCapable.ShouldBeTrue();
    }

    [Fact]
    public void InstalledOllamaModel_NameContainsBakllava_IsImageCapableTrue()
    {
        var model = new InstalledOllamaModel("bakllava:7b", 4_200_000_000L, DateTime.UtcNow, true);

        model.IsImageCapable.ShouldBeTrue();
    }

    [Fact]
    public void InstalledOllamaModel_NameContainsStableDiffusion_IsImageCapableTrue()
    {
        var model = new InstalledOllamaModel("stable-diffusion:v1", 6_000_000_000L, DateTime.UtcNow, true);

        model.IsImageCapable.ShouldBeTrue();
    }

    [Fact]
    public void InstalledOllamaModel_NameContainsFlux_IsImageCapableTrue()
    {
        var model = new InstalledOllamaModel("flux:dev", 5_500_000_000L, DateTime.UtcNow, true);

        model.IsImageCapable.ShouldBeTrue();
    }

    [Fact]
    public void InstalledOllamaModel_StandardTextModel_IsImageCapableFalse()
    {
        var model = new InstalledOllamaModel("llama3:latest", 3_800_000_000L, DateTime.UtcNow, false);

        model.IsImageCapable.ShouldBeFalse();
    }

    [Fact]
    public void InstalledOllamaModel_NameContainsVision_IsImageCapableTrue()
    {
        var model = new InstalledOllamaModel("llama-vision:latest", 4_100_000_000L, DateTime.UtcNow, true);

        model.IsImageCapable.ShouldBeTrue();
    }
}
