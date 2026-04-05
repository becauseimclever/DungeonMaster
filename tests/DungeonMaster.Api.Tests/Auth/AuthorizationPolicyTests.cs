using System.Security.Claims;
using DungeonMaster.Api.Extensions;
using DungeonMaster.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace DungeonMaster.Api.Tests.Auth;

/// <summary>
/// TDD kickoff tests for spec #12 — Authorization Policies.
/// Failing state: compile errors —
///   - DungeonMaster.Shared.AppRoles does not exist yet (Rory/Shared to create)
///   - DungeonMaster.Api.Extensions.AddAppAuthorization() does not exist yet (Rory to implement)
/// Rory must create: AddAppAuthorization extension in DungeonMaster.Api.Extensions.AuthenticationServiceExtensions
/// </summary>
public class AuthorizationPolicyTests
{
    private const string RequireDungeonMasterPolicy = "RequireDungeonMaster";
    private const string RequirePlayerPolicy = "RequirePlayer";
    private const string RequireAdminPolicy = "RequireAdmin";

    private static IAuthorizationService BuildAuthorizationService()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        // Fails to compile until Rory implements AddAppAuthorization()
        services.AddAppAuthorization();

        return services.BuildServiceProvider().GetRequiredService<IAuthorizationService>();
    }

    private static ClaimsPrincipal CreateUser(params string[] roles)
    {
        var claims = roles
            .Select(r => new Claim(ClaimTypes.Role, r))
            .Append(new Claim(ClaimTypes.NameIdentifier, "test-user"))
            .ToList();

        var identity = new ClaimsIdentity(claims, authenticationType: "Test");
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public async Task RequireDungeonMasterPolicy_UserWithDungeonMasterRole_Authorized()
    {
        // Arrange
        var authService = BuildAuthorizationService();
        var user = CreateUser(AppRoles.DungeonMaster);

        // Act
        var result = await authService.AuthorizeAsync(user, resource: null, RequireDungeonMasterPolicy);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public async Task RequireDungeonMasterPolicy_UserWithPlayerRole_Forbidden()
    {
        // Arrange
        var authService = BuildAuthorizationService();
        var user = CreateUser(AppRoles.Player);

        // Act
        var result = await authService.AuthorizeAsync(user, resource: null, RequireDungeonMasterPolicy);

        // Assert
        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task RequirePlayerPolicy_UserWithPlayerRole_Authorized()
    {
        // Arrange
        var authService = BuildAuthorizationService();
        var user = CreateUser(AppRoles.Player);

        // Act
        var result = await authService.AuthorizeAsync(user, resource: null, RequirePlayerPolicy);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public async Task RequirePlayerPolicy_UserWithDungeonMasterRole_AlsoAuthorized()
    {
        // Arrange — dungeon-master satisfies player policy (spec #12: RequirePlayer accepts both roles)
        var authService = BuildAuthorizationService();
        var user = CreateUser(AppRoles.DungeonMaster);

        // Act
        var result = await authService.AuthorizeAsync(user, resource: null, RequirePlayerPolicy);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public async Task RequireAdminPolicy_UserWithAdminRole_Authorized()
    {
        // Arrange
        var authService = BuildAuthorizationService();
        var user = CreateUser(AppRoles.Admin);

        // Act
        var result = await authService.AuthorizeAsync(user, resource: null, RequireAdminPolicy);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public async Task RequireAdminPolicy_UserWithPlayerRole_Forbidden()
    {
        // Arrange
        var authService = BuildAuthorizationService();
        var user = CreateUser(AppRoles.Player);

        // Act
        var result = await authService.AuthorizeAsync(user, resource: null, RequireAdminPolicy);

        // Assert
        result.Succeeded.ShouldBeFalse();
    }
}
