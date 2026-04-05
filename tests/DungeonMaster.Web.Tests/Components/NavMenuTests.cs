using Bunit;
using DungeonMaster.Web.Layout;
using Shouldly;

namespace DungeonMaster.Web.Tests.Components;

/// <summary>
/// TDD kickoff tests for NavMenu — spec #3 UI Shell.
/// These tests define the expected collapse/expand behaviour of the left sidebar navigation.
/// Failing state: compile errors (IsCollapsed property and ToggleCollapse method missing).
/// </summary>
public class NavMenuTests : BunitContext
{
    private const string NavToggleSelector = ".dm-nav__toggle";
    private const string NavCollapsedClass = "dm-nav--collapsed";
    private const string NavItemLabelSelector = ".dm-nav__item-label";

    [Fact]
    public void Render_Always_RendersWithoutException()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>();

        // Assert
        cut.Markup.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Render_Always_HasCollapseToggleButton()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>();

        // Assert
        cut.Find(NavToggleSelector).ShouldNotBeNull();
    }

    [Fact]
    public void Render_ByDefault_IsExpanded()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>();

        // Assert
        cut.Instance.IsCollapsed.ShouldBeFalse();
    }

    [Fact]
    public void CollapseToggle_WhenClickedOnce_CollapsesNav()
    {
        // Arrange
        var cut = RenderComponent<NavMenu>();

        // Act
        cut.Find(NavToggleSelector).Click();

        // Assert
        cut.Instance.IsCollapsed.ShouldBeTrue();
    }

    [Fact]
    public void CollapseToggle_WhenClickedTwice_ExpandsNavAgain()
    {
        // Arrange
        var cut = RenderComponent<NavMenu>();
        cut.Find(NavToggleSelector).Click();

        // Act
        cut.Find(NavToggleSelector).Click();

        // Assert
        cut.Instance.IsCollapsed.ShouldBeFalse();
    }

    [Fact]
    public void Render_WhenCollapsed_AppliesCollapsedCssClass()
    {
        // Arrange
        var cut = RenderComponent<NavMenu>(p => p.Add(m => m.IsCollapsed, true));

        // Assert
        cut.Find($".{NavCollapsedClass}").ShouldNotBeNull();
    }

    [Fact]
    public void Render_WhenExpanded_ItemLabelsAreVisible()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>(p => p.Add(m => m.IsCollapsed, false));

        // Assert
        cut.FindAll(NavItemLabelSelector).Count.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Render_Always_HasDashboardLink()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>();

        // Assert
        cut.Find("a[href='/dashboard']").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_HasWorldBuildingLink()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>();

        // Assert
        cut.Find("a[href='/worlds']").ShouldNotBeNull();
    }

    [Fact]
    public void Render_Always_HasRulesetsLink()
    {
        // Arrange & Act
        var cut = RenderComponent<NavMenu>();

        // Assert
        cut.Find("a[href='/rulesets']").ShouldNotBeNull();
    }

    [Fact]
    public void ToggleCollapse_WhenCalled_TogglesIsCollapsedState()
    {
        // Arrange
        var cut = RenderComponent<NavMenu>();
        var initialState = cut.Instance.IsCollapsed;

        // Act
        cut.Instance.ToggleCollapse();

        // Assert
        cut.Instance.IsCollapsed.ShouldBe(!initialState);
    }
}
