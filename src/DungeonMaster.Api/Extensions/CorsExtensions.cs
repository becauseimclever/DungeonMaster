using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.Api.Extensions;

/// <summary>Extension methods for configuring API CORS.</summary>
public static class CorsExtensions
{
    /// <summary>Registers the default CORS policy for the Blazor client.</summary>
    /// <param name="services">Service collection.</param>
    /// <param name="configuration">Configuration provider.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddAppCors(this IServiceCollection services, IConfiguration configuration)
    {
        var blazorOrigin = configuration["BLAZOR_ORIGIN"] ?? "http://localhost:5173";
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.WithOrigins(blazorOrigin)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
        });
        return services;
    }
}
