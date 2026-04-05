using Bunit;
using Bunit.TestDoubles;
using DungeonMaster.Shared;
using DungeonMaster.Web.Components.Auth;
using Shouldly;

namespace DungeonMaster.Web.Tests.Auth;

/// <summary>
/// TDD kickoff tests for spec #12 — LoginDisplay component.
/// Failing state: compile errors —
///   - DungeonMaster.Web.Components.Auth.LoginDisplay does not exist yet (Clara to create).
///     Clara must create: LoginDisplay.razor + LoginDisplay.razor.cs
///     in DungeonMaster.Web/Components/Auth/
///   - DungeonMaster.Shared.AppRoles does not exist yet (referenced for role constants).
/// </summary>
public class LoginDisplayTests : BunitContext
{
    private const string LoginButtonSelector = ".dm-login__login-btn";
    private const string LogoutButtonSelector = ".dm-login__logout-btn";
    private const string UserNameSelector = ".dm-login__username";
    private const string TestUserName = "Fortinbra";

    [Fact]
    public void LoginDisplay_WhenUnauthenticated_ShowsLoginButton()
    {
        // Arrange
        this.AddTestAuthorization(); // unauthenticated by default

        // Act
        var cut = RenderComponent<LoginDisplay>();

        // Assert
        cut.Find(LoginButtonSelector).ShouldNotBeNull();
    }

    [Fact]
    public void LoginDisplay_WhenUnauthenticated_DoesNotShowUserName()
    {
        // Arrange
        this.AddTestAuthorization(); // unauthenticated by default

        // Act
        var cut = RenderComponent<LoginDisplay>();

        // Assert
        cut.FindAll(UserNameSelector).ShouldBeEmpty();
    }

    [Fact]
    public void LoginDisplay_WhenAuthenticated_ShowsUserNameAndLogoutButton()
    {
        // Arrange
        var authContext = this.AddTestAuthorization();
        authContext.SetAuthorized(TestUserName);
        authContext.SetRoles(AppRoles.Player);

        // Act
        var cut = RenderComponent<LoginDisplay>();

        // Assert
        cut.Find(LogoutButtonSelector).ShouldNotBeNull();
        cut.FindAll(LoginButtonSelector).ShouldBeEmpty();
    }

    [Fact]
    public void LoginDisplay_WhenAuthenticated_ShowsCorrectUserName()
    {
        // Arrange
        var authContext = this.AddTestAuthorization();
        authContext.SetAuthorized(TestUserName);

        // Act
        var cut = RenderComponent<LoginDisplay>();

        // Assert
        cut.Find(UserNameSelector).TextContent.ShouldContain(TestUserName);
    }
}
