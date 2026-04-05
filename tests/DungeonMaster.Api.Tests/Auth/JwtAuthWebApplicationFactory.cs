using System.Security.Claims;
using System.Text;

using DungeonMaster.Api.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DungeonMaster.Api.Tests.Auth;

/// <summary>
/// Test factory that replaces Authentik JWT validation with an in-memory symmetric key.
/// Adds minimal test endpoints so JWT middleware behaviour can be verified in isolation.
/// </summary>
public sealed class JwtAuthWebApplicationFactory : WebApplicationFactory<Program>
{
    internal const string RequireDungeonMasterPolicy = "RequireDungeonMaster";

    internal static readonly SymmetricSecurityKey TestSigningKey =
        new(Encoding.UTF8.GetBytes("dungeon-master-test-secret-key-must-be-at-least-32-bytes!"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IConfigureOptions<AuthenticationOptions>>();
            services.RemoveAll<IPostConfigureOptions<AuthenticationOptions>>();
            services.RemoveAll<IConfigureOptions<JwtBearerOptions>>();
            services.RemoveAll<IPostConfigureOptions<JwtBearerOptions>>();

            // Replace production JWT auth (Authentik OIDC) with test-key JWT validation
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opts =>
                {
                    opts.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        RoleClaimType = ClaimTypes.Role,
                        IssuerSigningKey = TestSigningKey,
                    };
                });

            // Fails to compile until Rory implements AddAppAuthorization()
            services.AddAppAuthorization();
        });

        builder.Configure(app =>
        {
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/api/test/protected", () => Results.Ok("ok"))
                    .RequireAuthorization();

                endpoints.MapGet("/api/test/dungeon-master", () => Results.Ok("ok"))
                    .RequireAuthorization(RequireDungeonMasterPolicy);
            });
        });
    }
}
