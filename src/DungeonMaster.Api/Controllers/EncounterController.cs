using DungeonMaster.Core.Encounters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Encounter management endpoints.</summary>
[ApiController]
[Route("api/encounters")]
public sealed class EncounterController : ControllerBase
{
    private readonly IEncounterService _encounterService;

    /// <summary>Initializes a new instance of the <see cref="EncounterController"/> class.</summary>
    /// <param name="encounterService">Encounter service.</param>
    public EncounterController(IEncounterService encounterService) => _encounterService = encounterService;

    /// <summary>Starts a new encounter.</summary>
    /// <param name="command">Start command.</param>
    /// <returns>The created encounter.</returns>
    [HttpPost]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> StartEncounter([FromBody] StartEncounterCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var encounter = await _encounterService.StartEncounterAsync(command.CampaignId, command.EnemyIds);
        return CreatedAtAction(nameof(GetActiveEncounter), new { campaignId = command.CampaignId }, encounter);
    }

    /// <summary>Gets the active encounter for a campaign.</summary>
    /// <param name="campaignId">Campaign identifier.</param>
    /// <returns>The active encounter.</returns>
    [HttpGet("{campaignId:guid}/active")]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetActiveEncounter(Guid campaignId)
    {
        var encounter = await _encounterService.GetActiveEncounterAsync(campaignId);
        return encounter is null ? NotFound() : Ok(encounter);
    }

    /// <summary>Marks an encounter enemy defeated.</summary>
    /// <param name="id">Encounter identifier.</param>
    /// <param name="enemyId">Enemy identifier.</param>
    /// <returns>No content.</returns>
    [HttpPost("{id:guid}/defeat-enemy/{enemyId:guid}")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> DefeatEnemy(Guid id, Guid enemyId)
    {
        await _encounterService.DefeatEnemyAsync(id, enemyId);
        return NoContent();
    }

    /// <summary>Ends an encounter.</summary>
    /// <param name="id">Encounter identifier.</param>
    /// <returns>No content.</returns>
    [HttpPost("{id:guid}/end")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> EndEncounter(Guid id)
    {
        await _encounterService.EndEncounterAsync(id);
        return NoContent();
    }

    /// <summary>Rolls loot for an encounter.</summary>
    /// <param name="id">Encounter identifier.</param>
    /// <returns>The loot results.</returns>
    [HttpGet("{id:guid}/loot")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> RollLoot(Guid id)
    {
        var loot = await _encounterService.RollLootAsync(id);
        return Ok(loot.ToList());
    }
}
