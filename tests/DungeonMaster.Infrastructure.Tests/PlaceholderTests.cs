using Shouldly;

namespace DungeonMaster.Infrastructure.Tests;

/// <summary>
/// Placeholder tests verifying DungeonMaster.Infrastructure.Tests is wired up correctly.
/// Replace with EF Core repository tests as features are implemented.
/// </summary>
public class PlaceholderTests
{
    [Fact]
    public void InfrastructureTestProject_WhenDiscovered_ShouldBeReachable()
    {
        // Arrange
        const int expected = 42;

        // Act
        var actual = 42;

        // Assert
        actual.ShouldBe(expected);
    }
}
