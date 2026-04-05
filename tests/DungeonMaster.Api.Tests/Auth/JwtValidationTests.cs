using System.Net;
using System.Net.Http.Headers;
using System.Text;

using DungeonMaster.Shared;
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
    public const string ProtectedEndpoint = "/api/test/protected";
    public const string DungeonMasterEndpoint = "/api/test/dungeon-master";

    public JwtValidationTests(JwtAuthWebApplicationFactory factory)
    {
        Client = factory.CreateClient();
    }

    public HttpClient Client { get; }

    [Fact]
    public async Task UnauthenticatedRequest_ToProtectedEndpoint_Returns401()
    {
        // Arrange — no Authorization header

        // Act
        var response = await Client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthenticatedRequest_WithValidJwt_Returns200()
    {
        // Arrange
        var token = TestJwtBuilder.CreateToken(roles: [AppRoles.Player]);
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await Client.GetAsync(ProtectedEndpoint);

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
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await Client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthenticatedRequest_WithWrongRole_Returns403()
    {
        // Arrange — player role cannot access dungeon-master endpoint
        var token = TestJwtBuilder.CreateToken(roles: [AppRoles.Player]);
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await Client.GetAsync(DungeonMasterEndpoint);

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
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await Client.GetAsync(ProtectedEndpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
