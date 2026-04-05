using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Core.WorldBuilding;

/// <summary>World-building service implementation.</summary>
public sealed class WorldService : IWorldService
{
    private readonly IRepository<World> _worldRepository;

    /// <summary>Initializes a new instance of the <see cref="WorldService"/> class.</summary>
    /// <param name="worldRepository">World repository.</param>
    public WorldService(IRepository<World> worldRepository)
    {
        _worldRepository = worldRepository;
    }

    /// <inheritdoc/>
    public async Task<WorldDto> CreateWorldAsync(CreateWorldCommand command, CancellationToken cancellationToken = default)
    {
        var existing = await _worldRepository.GetByNameAsync(command.Name, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"World '{command.Name}' already exists.");
        }

        var world = new World
        {
            Name = command.Name,
            Description = command.Description,
            ToneMood = command.ToneMood,
            CreationLore = command.CreationLore,
        };

        var created = await _worldRepository.AddAsync(world, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<WorldDto?> GetWorldAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var world = await _worldRepository.GetByIdAsync(id, cancellationToken);
        return world is null ? null : MapToDto(world);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<WorldDto>> GetAllWorldsAsync(CancellationToken cancellationToken = default)
    {
        var worlds = await _worldRepository.GetAllAsync(cancellationToken);
        return worlds.Select(MapToDto).ToList();
    }

    /// <inheritdoc/>
    public async Task<Region> AddRegionAsync(AddRegionCommand command, CancellationToken cancellationToken = default)
    {
        var world = await _worldRepository.GetByIdAsync(command.WorldId, cancellationToken);
        if (world is null)
        {
            throw new KeyNotFoundException($"World with id {command.WorldId} was not found.");
        }

        var region = new Region
        {
            Name = command.Name,
            Description = command.Description,
            TerrainType = command.TerrainType,
            PoliticalStatus = command.PoliticalStatus,
            WorldId = command.WorldId,
        };

        world.Regions ??= new List<Region>();
        world.Regions.Add(region);

        await _worldRepository.UpdateAsync(world, cancellationToken);
        return region;
    }

    /// <inheritdoc/>
    public async Task<WorldDto> UpdateWorldAsync(UpdateWorldCommand command, CancellationToken cancellationToken = default)
    {
        var world = await _worldRepository.GetByIdAsync(command.Id, cancellationToken);
        if (world is null)
        {
            throw new KeyNotFoundException($"World with id {command.Id} was not found.");
        }

        world.Name = command.Name ?? world.Name;
        world.Description = command.Description ?? world.Description;
        world.ToneMood = command.ToneMood ?? world.ToneMood;
        world.CreationLore = command.CreationLore ?? world.CreationLore;

        var updated = await _worldRepository.UpdateAsync(world, cancellationToken);
        return MapToDto(updated);
    }

    /// <inheritdoc/>
    public async Task DeleteWorldAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var world = await _worldRepository.GetByIdAsync(id, cancellationToken);
        if (world is null)
        {
            throw new KeyNotFoundException($"World with id {id} was not found.");
        }

        await _worldRepository.DeleteAsync(id, cancellationToken);
    }

    private static WorldDto MapToDto(World world)
        => new()
        {
            Id = world.Id,
            Name = world.Name,
            Description = world.Description,
            ToneMood = world.ToneMood,
            CreationLore = world.CreationLore,
            RegionCount = world.Regions?.Count ?? 0,
        };
}
