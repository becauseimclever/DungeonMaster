using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Infrastructure.Actions;

/// <summary>Handles GiveItemAction by adding items to player inventory.</summary>
public sealed class GiveItemActionHandler : IAiActionHandler<GiveItemAction>
{
    private readonly IRepository<PlayerInventoryItem> _inventoryRepository;
    private readonly IRepository<CharacterSheet> _characterRepository;
    private readonly IRepository<Item> _itemRepository;

    /// <summary>Initializes a new instance of the <see cref="GiveItemActionHandler"/> class.</summary>
    /// <param name="inventoryRepository">Inventory repository.</param>
    /// <param name="characterRepository">Character repository.</param>
    /// <param name="itemRepository">Item repository.</param>
    public GiveItemActionHandler(
        IRepository<PlayerInventoryItem> inventoryRepository,
        IRepository<CharacterSheet> characterRepository,
        IRepository<Item> itemRepository)
    {
        _inventoryRepository = inventoryRepository;
        _characterRepository = characterRepository;
        _itemRepository = itemRepository;
    }

    /// <inheritdoc />
    public async Task<AiActionResult> HandleAsync(GiveItemAction action, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository.GetByIdAsync(action.PlayerId, cancellationToken);
        if (character is null)
        {
            return AiActionResult.Failed($"Character with ID '{action.PlayerId}' not found.");
        }

        var item = await _itemRepository.GetByIdAsync(action.ItemId, cancellationToken);
        if (item is null)
        {
            return AiActionResult.Failed($"Item with ID '{action.ItemId}' not found.");
        }

        var inventoryItem = new PlayerInventoryItem
        {
            Id = Guid.NewGuid(),
            PlayerId = action.PlayerId,
            ItemId = action.ItemId,
            Quantity = action.Quantity,
            Source = PlayerInventoryItemSource.AiDrop,
            AcquiredAtUtc = DateTime.UtcNow,
        };

        await _inventoryRepository.AddAsync(inventoryItem, cancellationToken);

        return AiActionResult.Succeeded($"Awarded {action.Quantity}x {item.Name} to player.");
    }
}
