using Bunit;
using DungeonMaster.Web.Components.Layout;
using Shouldly;

namespace DungeonMaster.Web.Tests.Components;

/// <summary>
/// TDD kickoff tests for TitleBar — spec #3 UI Shell.
/// These tests define the expected structure of the top header bar.
/// Failing state: compile error — TitleBar type does not yet exist.
/// Clara must create: TitleBar.razor + TitleBar.razor.cs in DungeonMaster.Web.Components.Layout.
/// </summary>
public class TitleBarTests : BunitContext
{
    private const string AppTitle = "DungeonMaster";
    private const string BrandSelector = ".dm-titlebar__brand";
    private const string LoginDisplayAreaSelector = ".dm-titlebar__login";
    private const string ThemeSelectorAreaSelector = ".dm-titlebar__theme";

    [Fact]
    public void Render_Always_RendersWithoutException()
    {
        // Arrange & Act
        var cut = RenderComponent<TitleBar>();

        // Assert
        cut.Markup.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Render_Always_DisplaysAppTitleOnLeft()
    {
        // Arrange & Act
        var cut = RenderComponent<TitleBar>();

        // Assert
        cut.Find(BrandSelector).TextContent.ShouldContain(AppTitle);
    }

    [Fact]
    public void Render_Always_HasLoginDisplayArea()
    {
        // Arrange & Act
        var cut = RenderComponent<TitleBar>();

        // Assert
        cut.Find(LoginDisplayAreaSelector).ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_HasThemeSelectorArea()
    {
        // Arrange & Act
        var cut = RenderComponent<TitleBar>();

        // Assert
        cut.Find(ThemeSelectorAreaSelector).ShouldNotBeNull();
    }

    [Fact]
    public void Render_WhenLoginDisplayContentProvided_RendersInLoginArea()
    {
        // Arrange
        const string loginContent = "<span id=\"test-login\">Login</span>";

        // Act
        var cut = RenderComponent<TitleBar>(p =>
            p.Add(t => t.LoginDisplay, loginContent));

        // Assert
        cut.Find("#test-login").ShouldNotBeNull();
    }

    [Fact]
    public void Render_WhenThemeSelectorContentProvided_RendersInThemeArea()
    {
        // Arrange
        const string themeContent = "<span id=\"test-theme\">Theme</span>";

        // Act
        var cut = RenderComponent<TitleBar>(p =>
            p.Add(t => t.ThemeSelectorContent, themeContent));

        // Assert
        cut.Find("#test-theme").ShouldNotBeNull();
    }
}
