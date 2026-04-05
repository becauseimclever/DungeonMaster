using Bunit;
using DungeonMaster.Web.Components.Layout;
using Shouldly;

namespace DungeonMaster.Web.Tests.Components;

/// <summary>
/// TDD kickoff tests for ThemeSelector — spec #3 UI Shell.
/// These tests define the expected behaviour of the theme dropdown.
/// Failing state: compile error — ThemeSelector type does not yet exist.
/// Clara must create: ThemeSelector.razor + ThemeSelector.razor.cs in DungeonMaster.Web.Components.Layout.
/// </summary>
public class ThemeSelectorTests : BunitContext
{
    private const string DefaultTheme = "dark";
    private const string LightTheme = "light";
    private const string DropdownSelector = "select.dm-theme-selector";

    [Fact]
    public void Render_Always_RendersWithoutException()
    {
        // Arrange & Act
        var cut = RenderComponent<ThemeSelector>();

        // Assert
        cut.Markup.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Render_Always_HasDropdownElement()
    {
        // Arrange & Act
        var cut = RenderComponent<ThemeSelector>();

        // Assert
        cut.Find(DropdownSelector).ShouldNotBeNull();
    }

    [Fact]
    public void Render_ByDefault_DarkThemeIsSelected()
    {
        // Arrange & Act
        var cut = RenderComponent<ThemeSelector>();

        // Assert
        cut.Instance.SelectedTheme.ShouldBe(DefaultTheme);
    }

    [Fact]
    public void Render_Always_HasDarkThemeOption()
    {
        // Arrange & Act
        var cut = RenderComponent<ThemeSelector>();

        // Assert
        cut.Find($"option[value='{DefaultTheme}']").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_HasLightThemeOption()
    {
        // Arrange & Act
        var cut = RenderComponent<ThemeSelector>();

        // Assert
        cut.Find($"option[value='{LightTheme}']").ShouldNotBeNull();
    }

    [Fact]
    public void OnThemeChanged_WhenThemeSelected_RaisesEventWithNewThemeName()
    {
        // Arrange
        string? raisedTheme = null;
        var cut = RenderComponent<ThemeSelector>(p =>
            p.Add(t => t.OnThemeChanged, (string theme) => { raisedTheme = theme; }));

        // Act
        cut.Find(DropdownSelector).Change(LightTheme);

        // Assert
        raisedTheme.ShouldBe(LightTheme);
    }

    [Fact]
    public void OnThemeChanged_WhenThemeSelected_UpdatesSelectedTheme()
    {
        // Arrange
        var cut = RenderComponent<ThemeSelector>();

        // Act
        cut.Find(DropdownSelector).Change(LightTheme);

        // Assert
        cut.Instance.SelectedTheme.ShouldBe(LightTheme);
    }

    [Fact]
    public void Render_Always_AccessibleWithoutAuthentication()
    {
        // Arrange & Act — no auth services registered, component must render cleanly
        var cut = RenderComponent<ThemeSelector>();

        // Assert
        cut.Find(DropdownSelector).ShouldNotBeNull();
    }
}
