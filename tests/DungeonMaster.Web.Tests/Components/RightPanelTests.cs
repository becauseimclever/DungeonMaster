using Bunit;
using DungeonMaster.Web.Components.Layout;
using Shouldly;

namespace DungeonMaster.Web.Tests.Components;

/// <summary>
/// TDD kickoff tests for RightPanel — spec #3 UI Shell.
/// These tests define the expected visibility and content behaviour of the slide-in right panel.
/// Failing state: compile error — RightPanel type does not yet exist.
/// Clara must create: RightPanel.razor + RightPanel.razor.cs in DungeonMaster.Web.Components.Layout.
/// </summary>
public class RightPanelTests : BunitContext
{
    private const string PanelSelector = ".dm-right-panel";
    private const string PanelHiddenClass = "dm-right-panel--hidden";
    private const string CloseButtonSelector = ".dm-right-panel__close";

    [Fact]
    public void Render_Always_RendersWithoutException()
    {
        // Arrange & Act
        var cut = RenderComponent<RightPanel>();

        // Assert
        cut.Markup.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Render_ByDefault_IsNotVisible()
    {
        // Arrange & Act
        var cut = RenderComponent<RightPanel>();

        // Assert
        cut.Instance.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void Render_WhenIsVisibleIsFalse_PanelHasHiddenClass()
    {
        // Arrange & Act
        var cut = RenderComponent<RightPanel>(p => p.Add(r => r.IsVisible, false));

        // Assert
        cut.Find($".{PanelHiddenClass}").ShouldNotBeNull();
    }

    [Fact]
    public void Render_WhenIsVisibleIsTrue_PanelDoesNotHaveHiddenClass()
    {
        // Arrange & Act
        var cut = RenderComponent<RightPanel>(p => p.Add(r => r.IsVisible, true));

        // Assert
        cut.FindAll($".{PanelHiddenClass}").Count.ShouldBe(0);
    }

    [Fact]
    public void Render_WhenIsVisibleIsTrue_ChildContentIsRendered()
    {
        // Arrange
        const string testContent = "<p id=\"panel-content\">Panel body</p>";

        // Act
        var cut = RenderComponent<RightPanel>(p =>
        {
            p.Add(r => r.IsVisible, true);
            p.Add(r => r.ChildContent, testContent);
        });

        // Assert
        cut.Find("#panel-content").ShouldNotBeNull();
    }

    [Fact]
    public void Render_WhenIsVisibleIsFalse_ChildContentIsNotRendered()
    {
        // Arrange
        const string testContent = "<p id=\"hidden-content\">Hidden body</p>";

        // Act
        var cut = RenderComponent<RightPanel>(p =>
        {
            p.Add(r => r.IsVisible, false);
            p.Add(r => r.ChildContent, testContent);
        });

        // Assert
        cut.FindAll("#hidden-content").Count.ShouldBe(0);
    }

    [Fact]
    public void Render_Always_HasCloseButton()
    {
        // Arrange & Act
        var cut = RenderComponent<RightPanel>(p => p.Add(r => r.IsVisible, true));

        // Assert
        cut.Find(CloseButtonSelector).ShouldNotBeNull();
    }

    [Fact]
    public void CloseButton_WhenClicked_SetsIsVisibleToFalse()
    {
        // Arrange
        var cut = RenderComponent<RightPanel>(p => p.Add(r => r.IsVisible, true));

        // Act
        cut.Find(CloseButtonSelector).Click();

        // Assert
        cut.Instance.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void IsVisible_WhenSetToTrue_PanelBecomesVisible()
    {
        // Arrange
        var cut = RenderComponent<RightPanel>(p => p.Add(r => r.IsVisible, false));

        // Act
        cut.SetParametersAndRender(p => p.Add(r => r.IsVisible, true));

        // Assert
        cut.Instance.IsVisible.ShouldBeTrue();
    }
}
