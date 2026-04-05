using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Items;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Item catalog endpoints.</summary>
[ApiController]
[Route("api/items")]
public sealed class ItemController : ControllerBase
{
    private readonly IItemService _itemService;

    /// <summary>Initializes a new instance of the <see cref="ItemController"/> class.</summary>
    /// <param name="itemService">Item service.</param>
    public ItemController(IItemService itemService) => _itemService = itemService;

    /// <summary>Gets an item by identifier.</summary>
    /// <param name="id">Item identifier.</param>
    /// <returns>The item.</returns>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetItem(Guid id)
    {
        var item = await _itemService.GetItemAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Gets items filtered by type.</summary>
    /// <param name="type">Item type filter.</param>
    /// <returns>Matching items.</returns>
    [HttpGet]
    public async Task<IActionResult> GetItems([FromQuery] string? type)
    {
        var items = await _itemService.GetItemsByTypeAsync(type);
        var results = items.Select(MapToDto).ToList();
        return Ok(results);
    }

    /// <summary>Creates a new item.</summary>
    /// <param name="command">Creation command.</param>
    /// <returns>The created item.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateItem([FromBody] CreateItemCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _itemService.CreateItemAsync(command);
        return CreatedAtAction(nameof(GetItem), new { id = created.Id }, created);
    }

    /// <summary>Updates an item.</summary>
    /// <param name="id">Item identifier.</param>
    /// <param name="command">Update command.</param>
    /// <returns>No content.</returns>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateItem(Guid id, [FromBody] UpdateItemCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _itemService.UpdateItemAsync(command with { Id = id });
        return updated is null ? NotFound() : NoContent();
    }

    /// <summary>Deletes an item.</summary>
    /// <param name="id">Item identifier.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteItem(Guid id)
    {
        await _itemService.DeleteItemAsync(id);
        return NoContent();
    }

    private static ItemDto MapToDto(Item item) =>
        new()
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            ItemType = item.ItemType,
            Rarity = item.Rarity,
            IsAvailable = item.IsAvailable,
            ImageId = item.ImageId,
        };
}
