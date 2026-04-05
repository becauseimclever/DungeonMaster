using Bunit;
using DungeonMaster.Web.Components.Layout;
using DungeonMaster.Web.Layout;
using Shouldly;

namespace DungeonMaster.Web.Tests.Components;

/// <summary>
/// TDD kickoff tests for MainLayout — spec #3 UI Shell.
/// These tests define the expected structure and behaviour of the app shell wrapper.
/// Failing state: compile errors (TitleBar/RightPanel types missing) + runtime assertion failures.
/// </summary>
public class MainLayoutTests : BunitContext
{
    [Fact]
    public void Render_Always_HasDmShellRootElement()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.Find(".dm-shell").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_AppliesThemeDarkClassByDefault()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.Find(".theme-dark").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_HasNavigationColumn()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.Find(".dm-nav").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_HasMainContentArea()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.Find(".dm-content").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_ContainsTitleBarComponent()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.FindComponent<TitleBar>().ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_ContainsRightPanelComponent()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.FindComponent<RightPanel>().ShouldNotBeNull();
    }

    [Fact]
    public void RightPanel_ByDefault_IsNotVisible()
    {
        // Arrange & Act
        var cut = RenderComponent<MainLayout>();

        // Assert
        cut.FindComponent<RightPanel>().Instance.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void ShowRightPanel_WhenCalled_RightPanelBecomesVisible()
    {
        // Arrange
        var cut = RenderComponent<MainLayout>();

        // Act
        cut.Instance.ShowRightPanel();

        // Assert
        cut.FindComponent<RightPanel>().Instance.IsVisible.ShouldBeTrue();
    }

    [Fact]
    public void HideRightPanel_WhenRightPanelIsVisible_RightPanelBecomesHidden()
    {
        // Arrange
        var cut = RenderComponent<MainLayout>();
        cut.Instance.ShowRightPanel();

        // Act
        cut.Instance.HideRightPanel();

        // Assert
        cut.FindComponent<RightPanel>().Instance.IsVisible.ShouldBeFalse();
    }
}
