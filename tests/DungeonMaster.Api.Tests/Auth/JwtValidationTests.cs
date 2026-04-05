using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using DungeonMaster.Api.Extensions;
using DungeonMaster.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shouldly;

namespace DungeonMaster.Api.Tests.Auth;

/// <summary>
/// TDD kickoff integration tests for spec #12 — JWT validation behaviour.
/// Failing state: compile errors —
///   - Program is internal in DungeonMaster.Api (top-level statements generates internal class).
///     Rory must add `public partial class Program { }` at the bottom of Program.cs.
///   - DungeonMaster.Api.Extensions.AddAppAuthorization() does not exist yet.
///   - DungeonMaster.Shared.AppRoles does not exist yet.
///   - Package Microsoft.AspNetCore.Mvc.Testing must be added to DungeonMaster.Api.Tests.csproj.
///   - Package System.IdentityModel.Tokens.Jwt must be added to DungeonMaster.Api.Tests.csproj.
/// </summary>
public class JwtValidationTests : IClassFixture<JwtAuthWebApplicationFactory>
{
    private const string ProtectedEndpoint = "/api/test/protected";
    private const string DungeonMasterEndpoint = "/api/test/dungeon-master";

    private readonly HttpClient _client;

    public JwtValidationTests(JwtAuthWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UnauthenticatedRequest_ToProtectedEndpoint_Returns401()
    {
        // Arrange — no Authorization header

        // Act
        var response = await _client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthenticatedRequest_WithValidJwt_Returns200()
    {
        // Arrange
        var token = TestJwtBuilder.CreateToken(roles: [AppRoles.Player]);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task AuthenticatedRequest_WithExpiredJwt_Returns401()
    {
        // Arrange
        var token = TestJwtBuilder.CreateToken(
            roles: [AppRoles.Player],
            expires: DateTime.UtcNow.AddHours(-1));
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthenticatedRequest_WithWrongRole_Returns403()
    {
        // Arrange — player role cannot access dungeon-master endpoint
        var token = TestJwtBuilder.CreateToken(roles: [AppRoles.Player]);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync(DungeonMasterEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AuthenticatedRequest_WithInvalidSignature_Returns401()
    {
        // Arrange — token signed with a different key
        var wrongKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("wrong-key-that-is-definitely-not-the-test-signing-key!!"));
        var token = TestJwtBuilder.CreateToken(
            roles: [AppRoles.Player],
            signingCredentials: new SigningCredentials(wrongKey, SecurityAlgorithms.HmacSha256));
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}

/// <summary>
/// Test factory that replaces Authentik JWT validation with an in-memory symmetric key.
/// Adds minimal test endpoints so JWT middleware behaviour can be verified in isolation.
/// </summary>
public sealed class JwtAuthWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string RequireDungeonMasterPolicy = "RequireDungeonMaster";

    internal static readonly SymmetricSecurityKey TestSigningKey =
        new(Encoding.UTF8.GetBytes("dungeon-master-test-secret-key-must-be-at-least-32-bytes!"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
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
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapGet(
                "/api/test/protected",
                [Authorize] () => Results.Ok("ok"));

            app.MapGet(
                "/api/test/dungeon-master",
                [Authorize(Policy = RequireDungeonMasterPolicy)] () => Results.Ok("ok"));
        });
    }
}

/// <summary>Helper that mints test JWTs signed with the factory's test key.</summary>
internal static class TestJwtBuilder
{
    public static string CreateToken(
        string[] roles,
        DateTime? expires = null,
        SigningCredentials? signingCredentials = null)
    {
        var claims = roles
            .Select(r => new Claim(ClaimTypes.Role, r))
            .Append(new Claim(ClaimTypes.NameIdentifier, "test-user"))
            .ToList();

        var handler = new JwtSecurityTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expires ?? DateTime.UtcNow.AddHours(1),
            SigningCredentials = signingCredentials
                ?? new SigningCredentials(
                    JwtAuthWebApplicationFactory.TestSigningKey,
                    SecurityAlgorithms.HmacSha256),
        };

        return handler.WriteToken(handler.CreateToken(descriptor));
    }
}
