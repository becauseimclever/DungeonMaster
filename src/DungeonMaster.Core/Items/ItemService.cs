using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Core.Items;

/// <summary>Provides item catalog operations.</summary>
public sealed class ItemService : IItemService
{
    private readonly IRepository<Item> _itemRepository;

    /// <summary>Initializes a new instance of the <see cref="ItemService"/> class.</summary>
    /// <param name="itemRepository">The item repository.</param>
    public ItemService(IRepository<Item> itemRepository) => _itemRepository = itemRepository;

    /// <inheritdoc/>
    public async Task<ItemDto> CreateItemAsync(CreateItemCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var normalizedName = command.Name?.Trim() ?? string.Empty;
        var existing = await _itemRepository.GetByNameAsync(normalizedName, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Item '{normalizedName}' already exists.");
        }

        var item = CreateItem(command, normalizedName);
        var created = await _itemRepository.AddAsync(item, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<ItemDto?> GetItemAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _itemRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : MapToDto(item);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Item>> GetItemsByTypeAsync(string? type, CancellationToken cancellationToken = default)
    {
        var normalizedType = NormalizeItemType(type);
        if (string.IsNullOrWhiteSpace(normalizedType))
        {
            return await _itemRepository.GetAllAsync(cancellationToken);
        }

        return await _itemRepository.GetByTypeAsync(normalizedType, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ItemDto?> UpdateItemAsync(UpdateItemCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var item = await _itemRepository.GetByIdAsync(command.Id, cancellationToken);
        if (item is null)
        {
            return null;
        }

        if (command.Name is not null)
        {
            item.Name = command.Name.Trim();
        }

        if (command.Description is not null)
        {
            item.Description = command.Description;
        }

        if (command.Rarity is not null)
        {
            item.Rarity = NormalizeRarity(command.Rarity);
        }

        if (command.Weight.HasValue)
        {
            item.Weight = command.Weight.Value;
        }

        if (command.Value.HasValue)
        {
            item.Value = command.Value.Value;
        }

        if (command.IsAvailable.HasValue)
        {
            item.IsAvailable = command.IsAvailable.Value;
        }

        var updated = await _itemRepository.UpdateAsync(item, cancellationToken);
        return MapToDto(updated);
    }

    /// <inheritdoc/>
    public async Task DeleteItemAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _itemRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return;
        }

        await _itemRepository.DeleteAsync(id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ItemDto?> SetItemImageAsync(Guid itemId, Guid? imageId, CancellationToken cancellationToken = default)
    {
        var item = await _itemRepository.GetByIdAsync(itemId, cancellationToken);
        if (item is null)
        {
            return null;
        }

        item.ImageId = imageId;
        var updated = await _itemRepository.UpdateAsync(item, cancellationToken);
        return MapToDto(updated);
    }

    private static Item CreateItem(CreateItemCommand command, string normalizedName)
    {
        var itemType = NormalizeItemType(command.ItemType);
        var item = itemType switch
        {
            nameof(ItemType.Weapon) => new Weapon(),
            nameof(ItemType.Armor) => new Armor(),
            nameof(ItemType.Spell) => new Spell(),
            _ => new Item(),
        };

        item.Name = normalizedName;
        item.Description = command.Description;
        item.ItemType = string.IsNullOrWhiteSpace(itemType) ? item.ItemType : itemType;
        item.Rarity = NormalizeRarity(command.Rarity);
        item.Weight = command.Weight;
        item.Value = command.Value;
        item.IsAvailable = command.IsAvailable;

        return item;
    }

    private static string? NormalizeItemType(string? type)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            return null;
        }

        return Enum.TryParse<ItemType>(type, true, out var parsed)
            ? parsed.ToString()
            : type.Trim();
    }

    private static string NormalizeRarity(string? rarity)
    {
        if (string.IsNullOrWhiteSpace(rarity))
        {
            return ItemRarity.Common.ToString();
        }

        return Enum.TryParse<ItemRarity>(rarity, true, out var parsed)
            ? parsed.ToString()
            : rarity.Trim();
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
