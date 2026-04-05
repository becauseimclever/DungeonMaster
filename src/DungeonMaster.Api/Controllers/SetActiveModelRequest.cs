using DungeonMaster.Core.AiConfig;

namespace DungeonMaster.Api.Controllers;

/// <summary>Request for setting active model.</summary>
/// <param name="ModelName">The model name.</param>
/// <param name="Capability">The capability.</param>
public sealed record SetActiveModelRequest(string ModelName, OllamaModelCapability Capability);
