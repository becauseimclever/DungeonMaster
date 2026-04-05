using DungeonMaster.Core.Enemies;
using DungeonMaster.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Enemy catalog endpoints.</summary>
[ApiController]
[Route("api/enemies")]
public sealed class EnemyController : ControllerBase
{
    private readonly IEnemyService _enemyService;

    /// <summary>Initializes a new instance of the <see cref="EnemyController"/> class.</summary>
    /// <param name="enemyService">Enemy service.</param>
    public EnemyController(IEnemyService enemyService) => _enemyService = enemyService;

    /// <summary>Gets all enemies.</summary>
    /// <returns>The enemy list.</returns>
    [HttpGet]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetEnemies()
    {
        var enemies = await _enemyService.GetEnemiesAsync();
        return Ok(enemies.ToList());
    }

    /// <summary>Gets an enemy by identifier.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <returns>The enemy.</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetEnemy(Guid id)
    {
        var enemy = await _enemyService.GetEnemyAsync(id);
        return enemy is null ? NotFound() : Ok(enemy);
    }

    /// <summary>Creates a new enemy.</summary>
    /// <param name="command">Creation command.</param>
    /// <returns>The created enemy.</returns>
    [HttpPost]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> CreateEnemy([FromBody] CreateEnemyCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _enemyService.CreateEnemyAsync(command);
        return CreatedAtAction(nameof(GetEnemy), new { id = created.Id }, created);
    }

    /// <summary>Updates an enemy.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <param name="enemy">Enemy payload.</param>
    /// <returns>No content.</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> UpdateEnemy(Guid id, [FromBody] Enemy enemy)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        enemy.Id = id;
        await _enemyService.UpdateEnemyAsync(enemy);
        return NoContent();
    }

    /// <summary>Deletes an enemy.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> DeleteEnemy(Guid id)
    {
        await _enemyService.DeleteEnemyAsync(id);
        return NoContent();
    }

    /// <summary>Gets the loot table for an enemy.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <returns>The loot table.</returns>
    [HttpGet("{id:guid}/loot-table")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> GetLootTable(Guid id)
    {
        var enemy = await _enemyService.GetEnemyAsync(id);
        return enemy?.LootTable is null ? NotFound() : Ok(enemy.LootTable);
    }

    /// <summary>Updates the loot table for an enemy.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <param name="entries">Loot entries.</param>
    /// <returns>The updated enemy.</returns>
    [HttpPut("{id:guid}/loot-table")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> UpdateLootTable(Guid id, [FromBody] List<LootEntry> entries)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _enemyService.UpdateLootTableAsync(id, entries);
        return updated is null ? NotFound() : Ok(updated);
    }
}
