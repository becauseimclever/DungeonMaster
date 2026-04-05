using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Data;
using DungeonMaster.Infrastructure.Extensions;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Repositories;

public sealed class InfrastructureRegistrationTests
{
    private const string ValidConnectionString = "Host=localhost;Database=dungeonmaster;Username=dm;Password=test";

    [Fact]
    public void AddInfrastructure_RegistersDbContext_AsScoped()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfigurationWithDatabaseUrl(ValidConnectionString);

        // Act
        services.AddInfrastructure(configuration);

        // Assert
        var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(DungeonMasterDbContext));
        descriptor.ShouldNotBeNull();
        descriptor.Lifetime.ShouldBe(ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddInfrastructure_RegistersIRepository_AsScoped()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfigurationWithDatabaseUrl(ValidConnectionString);

        // Act
        services.AddInfrastructure(configuration);

        // Assert
        var descriptor = services.FirstOrDefault(d =>
            d.ServiceType.IsGenericType &&
            d.ServiceType.GetGenericTypeDefinition() == typeof(IRepository<>));
        descriptor.ShouldNotBeNull();
        descriptor.Lifetime.ShouldBe(ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddInfrastructure_DatabaseUrlMissing_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => services.AddInfrastructure(configuration));
    }

    private static IConfiguration BuildConfigurationWithDatabaseUrl(string connectionString)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "DATABASE_URL", connectionString },
            })
            .Build();
    }
}
