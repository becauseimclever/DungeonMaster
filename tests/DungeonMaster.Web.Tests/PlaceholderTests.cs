using Shouldly;

namespace DungeonMaster.Web.Tests;

/// <summary>
/// Placeholder tests verifying DungeonMaster.Web.Tests is wired up correctly.
/// Blazor component tests use bUnit; code-behind pattern is required for test instrumentation.
/// Replace with component-specific tests as features are implemented.
/// </summary>
public class PlaceholderTests
{
    [Fact]
    public void WebTestProject_WhenDiscovered_ShouldBeReachable()
    {
        // Arrange
        const int expected = 42;

        // Act
        var actual = 42;

        // Assert
        actual.ShouldBe(expected);
    }
}
