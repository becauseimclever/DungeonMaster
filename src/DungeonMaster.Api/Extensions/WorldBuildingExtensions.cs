using DungeonMaster.Core.WorldBuilding;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.Api.Extensions;

/// <summary>Extension methods for world-building service registration.</summary>
public static class WorldBuildingExtensions
{
    /// <summary>Registers world-building services.</summary>
    /// <param name="services">Service collection.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddWorldBuilding(this IServiceCollection services)
    {
        services.AddScoped<IWorldService, WorldService>();
        return services;
    }
}
