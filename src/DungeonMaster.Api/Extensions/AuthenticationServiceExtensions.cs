using System.Security.Claims;

using DungeonMaster.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace DungeonMaster.Api.Extensions;

/// <summary>
/// Authentication/authorization wiring for the API.
/// </summary>
public static class AuthenticationServiceExtensions
{
    private const string RolesClaimType = "roles";

    /// <summary>
    /// Configures JWT Bearer authentication for Authentik OIDC.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <param name="configuration">Configuration provider.</param>
    /// <returns>The service collection.</returns>
    /// <exception cref="InvalidOperationException">Thrown when required env vars are missing.</exception>
    public static IServiceCollection AddAppAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var authority = configuration["AUTHENTIK_AUTHORITY"];
        if (string.IsNullOrWhiteSpace(authority))
        {
            throw new InvalidOperationException("AUTHENTIK_AUTHORITY is not configured.");
        }

        var audience = configuration["AUTHENTIK_AUDIENCE"];
        if (string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException("AUTHENTIK_AUDIENCE is not configured.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    RoleClaimType = RolesClaimType,
                    ClockSkew = TimeSpan.FromMinutes(5),
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var principal = context.Principal;
                        if (principal is null)
                        {
                            return Task.CompletedTask;
                        }

                        foreach (var identity in principal.Identities)
                        {
                            if (!identity.IsAuthenticated)
                            {
                                continue;
                            }

                            var roleClaims = identity.FindAll(RolesClaimType).ToList();
                            foreach (var roleClaim in roleClaims)
                            {
                                if (!identity.HasClaim(ClaimTypes.Role, roleClaim.Value))
                                {
                                    identity.AddClaim(new Claim(ClaimTypes.Role, roleClaim.Value));
                                }
                            }
                        }

                        return Task.CompletedTask;
                    },
                };
            });

        return services;
    }

    /// <summary>
    /// Registers authorization policies for DungeonMaster roles.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy("RequireDungeonMaster", policy =>
                policy.RequireRole(AppRoles.DungeonMaster));

            options.AddPolicy("RequirePlayer", policy =>
                policy.RequireRole(AppRoles.Player, AppRoles.DungeonMaster));

            options.AddPolicy("RequireAdmin", policy =>
                policy.RequireRole(AppRoles.Admin));
        });

        return services;
    }
}
