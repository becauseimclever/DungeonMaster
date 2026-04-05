using DungeonMaster.Core.AiConfig;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Ollama model configuration endpoints.</summary>
[ApiController]
[Route("api/ollama")]
[Authorize(Policy = "RequireDungeonMaster")]
public sealed class OllamaController : ControllerBase
{
    private readonly IOllamaModelRegistry _modelRegistry;

    /// <summary>Initializes a new instance of the <see cref="OllamaController"/> class.</summary>
    /// <param name="modelRegistry">Ollama model registry.</param>
    public OllamaController(IOllamaModelRegistry modelRegistry) => _modelRegistry = modelRegistry;

    /// <summary>Gets installed Ollama models.</summary>
    /// <returns>List of installed models.</returns>
    [HttpGet("models")]
    public async Task<IActionResult> GetModels(CancellationToken ct)
    {
        try
        {
            var models = await _modelRegistry.GetInstalledModelsAsync(ct);
            return Ok(models);
        }
        catch (OllamaUnavailableException ex)
        {
            return StatusCode(503, new { error = ex.Message });
        }
    }

    /// <summary>Gets the active model for a capability.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The active model name.</returns>
    [HttpGet("active/{capability}")]
    public async Task<IActionResult> GetActiveModel(OllamaModelCapability capability, CancellationToken ct)
    {
        var config = await _modelRegistry.GetActiveConfigurationAsync(capability, ct);
        
        if (config == null)
        {
            return NotFound(new { message = $"No active model configured for {capability}" });
        }

        return Ok(new { modelName = config.ModelName });
    }

    /// <summary>Sets the active model for a capability.</summary>
    /// <param name="request">The request containing model name and capability.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpPut("active")]
    public async Task<IActionResult> SetActiveModel([FromBody] SetActiveModelRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.Identity?.Name ?? "unknown";
        
        await _modelRegistry.SetActiveModelAsync(
            request.Capability,
            request.ModelName,
            userId,
            ct);

        return NoContent();
    }
}

/// <summary>Request for setting active model.</summary>
/// <param name="ModelName">The model name.</param>
/// <param name="Capability">The capability.</param>
public sealed record SetActiveModelRequest(string ModelName, OllamaModelCapability Capability);
