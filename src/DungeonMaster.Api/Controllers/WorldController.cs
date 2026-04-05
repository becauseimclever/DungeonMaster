using DungeonMaster.Core.WorldBuilding;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>World building endpoints.</summary>
[ApiController]
[Route("api/worlds")]
public sealed class WorldController : ControllerBase
{
    private readonly IWorldService _worldService;

    /// <summary>Initializes a new instance of the <see cref="WorldController"/> class.</summary>
    /// <param name="worldService">World service.</param>
    public WorldController(IWorldService worldService) => _worldService = worldService;

    /// <summary>Gets a world by identifier.</summary>
    /// <param name="id">World identifier.</param>
    /// <returns>The world.</returns>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetWorld(Guid id)
    {
        var world = await _worldService.GetWorldAsync(id);
        return world is null ? NotFound() : Ok(world);
    }

    /// <summary>Creates a world.</summary>
    /// <param name="command">Create command.</param>
    /// <returns>The created world.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateWorld([FromBody] CreateWorldCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _worldService.CreateWorldAsync(command);
        return CreatedAtAction(nameof(GetWorld), new { id = created.Id }, created);
    }

    /// <summary>Updates a world.</summary>
    /// <param name="id">World identifier.</param>
    /// <param name="command">Update command.</param>
    /// <returns>No content.</returns>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateWorld(Guid id, [FromBody] UpdateWorldCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        await _worldService.UpdateWorldAsync(command with { Id = id });
        return NoContent();
    }

    /// <summary>Deletes a world.</summary>
    /// <param name="id">World identifier.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteWorld(Guid id)
    {
        try
        {
            await _worldService.DeleteWorldAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
