using DungeonMaster.Core.Actions;
using DungeonMaster.Core.AiConfig;
using DungeonMaster.Core.Images;
using DungeonMaster.Core.Locations;
using DungeonMaster.Core.Narrative;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Actions;
using DungeonMaster.Infrastructure.AiConfig;
using DungeonMaster.Infrastructure.Data;
using DungeonMaster.Infrastructure.Images;
using DungeonMaster.Infrastructure.Locations;
using DungeonMaster.Infrastructure.Ollama;
using DungeonMaster.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.Infrastructure.Extensions;

/// <summary>Extension methods for registering infrastructure services.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers EF Core DbContext and repository implementations.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Application configuration used to read <c>DATABASE_URL</c>.</param>
    /// <returns>The updated service collection.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>DATABASE_URL</c> is not configured.</exception>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["DATABASE_URL"]
            ?? throw new InvalidOperationException("DATABASE_URL environment variable is not configured.");

        services.AddDbContext<DungeonMasterDbContext>(opts => opts.UseNpgsql(connectionString));
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<INarrativeLogRepository, NarrativeLogRepository>();
        services.AddScoped<ILocationEngine, LocationEngine>();
        services.AddScoped<IOllamaModelRegistry, OllamaModelRegistry>();
        services.AddScoped<IImageService, ImageService>();

        services.AddScoped<IAiActionDispatcher, AiActionDispatcher>();
        services.AddScoped<IAiActionHandler<GiveItemAction>, GiveItemActionHandler>();
        services.AddScoped<IAiActionHandler<RollDiceAction>, RollDiceActionHandler>();
        services.AddScoped<IAiActionHandler<TriggerEncounterAction>, TriggerEncounterActionHandler>();
        services.AddScoped<IAiActionHandler<AwardExperienceAction>, AwardExperienceActionHandler>();
        services.AddScoped<IAiActionHandler<CreateNarrativeFlagAction>, CreateNarrativeFlagActionHandler>();

        var ollamaBaseUrl = configuration["OLLAMA_BASE_URL"] ?? "http://localhost:11434";
        services.AddHttpClient("ollama", client =>
        {
            client.BaseAddress = new Uri(ollamaBaseUrl);
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        return services;
    }
}
