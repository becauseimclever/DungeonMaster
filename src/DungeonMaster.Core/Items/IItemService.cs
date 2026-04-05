using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Items;

/// <summary>Provides item catalog operations.</summary>
public interface IItemService
{
    /// <summary>Creates an item.</summary>
    /// <param name="command">The creation command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created item.</returns>
    Task<ItemDto> CreateItemAsync(CreateItemCommand command, CancellationToken cancellationToken = default);

    /// <summary>Gets an item by its identifier.</summary>
    /// <param name="id">The item identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The item or <c>null</c> if not found.</returns>
    Task<ItemDto?> GetItemAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Gets items filtered by type.</summary>
    /// <param name="type">The item type discriminator.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matching items.</returns>
    Task<IReadOnlyList<Item>> GetItemsByTypeAsync(string? type, CancellationToken cancellationToken = default);

    /// <summary>Updates an item.</summary>
    /// <param name="command">The update command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated item or <c>null</c> if not found.</returns>
    Task<ItemDto?> UpdateItemAsync(UpdateItemCommand command, CancellationToken cancellationToken = default);

    /// <summary>Deletes an item.</summary>
    /// <param name="id">The item identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DeleteItemAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Assigns or clears an image for an item.</summary>
    /// <param name="itemId">The item identifier.</param>
    /// <param name="imageId">The image identifier, or <c>null</c> to clear.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated item or <c>null</c> if not found.</returns>
    Task<ItemDto?> SetItemImageAsync(Guid itemId, Guid? imageId, CancellationToken cancellationToken = default);
}
