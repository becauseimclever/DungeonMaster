using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Locations;
using DungeonMaster.Core.Narrative;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Locations;

using Moq;

using Shouldly;

using Xunit;

namespace DungeonMaster.Infrastructure.Tests.Locations;

/// <summary>
/// Infrastructure-level tests for the LocationEngine implementation.
/// Verifies persistence behaviour via mocked repositories and Ollama integration via mocked INarrativeEngine.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class LocationEngineTests
{
    private static readonly Guid SampleCampaignId = new("d1e2f3a4-0000-0000-0000-000000000001");
    private static readonly Guid SampleNodeId = new("d1e2f3a4-0000-0000-0000-000000000002");
    private static readonly Guid SampleTargetNodeId = new("d1e2f3a4-0000-0000-0000-000000000003");
    private static readonly Guid SampleExitId = new("d1e2f3a4-0000-0000-0000-000000000004");

    private const string SampleLocationName = "Guard Room";
    private const string SampleDescription = "A ransacked guard post.";
    private const string SampleGeneratedDescription = "Overturned furniture and scattered armour litter the floor of this former guard post.";
    private const string SampleNarrativeText = "You push open the heavy door and step into the guard room.";
    private const string SampleFailureReasonNoExit = "There is no exit in that direction.";

    // ── Helpers ──────────────────────────────────────────────────────────────
    private static LocationNode BuildLocationNode(
        Guid? id = null,
        string? generatedDescription = null,
        bool descriptionEditedByHumanDm = false) =>
        new()
        {
            Id = id ?? SampleNodeId,
            Name = SampleLocationName,
            Description = SampleDescription,
            GeneratedDescription = generatedDescription,
            DescriptionEditedByHumanDm = descriptionEditedByHumanDm,
            LocationNodeType = LocationNodeType.DungeonRoom,
        };

    private static LocationExit BuildExit(Guid fromNodeId, Guid toNodeId, Direction direction, bool isLocked = false) =>
        new()
        {
            Id = SampleExitId,
            FromNodeId = fromNodeId,
            ToNodeId = toNodeId,
            Direction = direction,
            IsLocked = isLocked,
            IsHidden = false,
        };

    private static CampaignLocation BuildCampaignLocation(Guid? currentNodeId = null) =>
        new()
        {
            CampaignId = SampleCampaignId,
            CurrentLocationNodeId = currentNodeId ?? SampleNodeId,
            LastMovedAt = DateTimeOffset.UtcNow,
        };

    // ── MoveAsync_ExitExists_UpdatesCampaignLocation ─────────────────────────
    [Fact]
    public async Task MoveAsync_ExitExists_UpdatesCampaignLocation()
    {
        // Arrange
        var sourceNode = BuildLocationNode(SampleNodeId, SampleGeneratedDescription);
        var targetNode = BuildLocationNode(SampleTargetNodeId, SampleGeneratedDescription);
        var northExit = BuildExit(SampleNodeId, SampleTargetNodeId, Direction.North);

        // Wire up navigation properties
        northExit.FromNode = sourceNode;
        northExit.ToNode = targetNode;
        sourceNode.ExitsFrom = new List<LocationExit> { northExit };

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = sourceNode;

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);
        campaignLocationRepo.Setup(r => r.UpdateAsync(It.IsAny<CampaignLocation>(), It.IsAny<CancellationToken>()))
                            .ReturnsAsync((CampaignLocation cl, CancellationToken _) => cl);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        locationDiscoveryRepo.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<LocationDiscovery, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LocationDiscovery?)null);
        locationDiscoveryRepo.Setup(r => r.AddAsync(It.IsAny<LocationDiscovery>(), It.IsAny<CancellationToken>()))
                             .ReturnsAsync((LocationDiscovery ld, CancellationToken _) => ld);

        var narrativeEngine = new Mock<INarrativeEngine>();
        narrativeEngine
            .Setup(e => e.GenerateLocationDescriptionAsync(It.IsAny<LocationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NarrativeResponse(SampleGeneratedDescription, RequiresHumanReview: false, NarrativeType.Location));

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        var command = new MoveCommand(Direction.North, DestinationName: null, DestinationId: null);

        // Act
        var result = await locationEngine.MoveAsync(SampleCampaignId, command);

        // Assert
        result.Success.ShouldBeTrue();
        campaignLocationRepo.Verify(
            r => r.UpdateAsync(It.Is<CampaignLocation>(cl => cl.CurrentLocationNodeId == SampleTargetNodeId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ── MoveAsync_ExitNotFound_ReturnsFailure ─────────────────────────────────
    [Fact]
    public async Task MoveAsync_ExitNotFound_ReturnsFailure()
    {
        // Arrange — no exit exists in the requested direction
        var sourceNode = BuildLocationNode(SampleNodeId);
        sourceNode.ExitsFrom = new List<LocationExit>(); // No exits

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = sourceNode;

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        var narrativeEngine = new Mock<INarrativeEngine>();

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        var command = new MoveCommand(Direction.South, DestinationName: null, DestinationId: null);

        // Act
        var result = await locationEngine.MoveAsync(SampleCampaignId, command);

        // Assert
        result.Success.ShouldBeFalse();
        result.FailureReason.ShouldNotBeNullOrWhiteSpace();
        campaignLocationRepo.Verify(
            r => r.UpdateAsync(It.IsAny<CampaignLocation>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // ── GetDescriptionAsync_UnvisitedRoom_CallsOllamaForDescription ───────────
    [Fact]
    public async Task GetDescriptionAsync_UnvisitedRoom_CallsOllamaForDescription()
    {
        // Arrange — node has no GeneratedDescription and has not been edited by Human DM
        var node = BuildLocationNode(SampleNodeId, generatedDescription: null, descriptionEditedByHumanDm: false);
        node.ExitsFrom = new List<LocationExit>();

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = node;

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        locationDiscoveryRepo.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<LocationDiscovery, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LocationDiscovery?)null);
        locationDiscoveryRepo.Setup(r => r.AddAsync(It.IsAny<LocationDiscovery>(), It.IsAny<CancellationToken>()))
                             .ReturnsAsync((LocationDiscovery ld, CancellationToken _) => ld);

        var narrativeEngine = new Mock<INarrativeEngine>();
        narrativeEngine
            .Setup(e => e.GenerateLocationDescriptionAsync(It.IsAny<LocationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NarrativeResponse(SampleGeneratedDescription, RequiresHumanReview: false, NarrativeType.Location));

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        // Act
        await locationEngine.LookAsync(SampleCampaignId);

        // Assert — narrative engine was called to generate the first-visit description
        narrativeEngine.Verify(
            e => e.GenerateLocationDescriptionAsync(It.IsAny<LocationContext>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ── GetDescriptionAsync_PreviouslyVisited_ReturnsCachedDescription ────────
    [Fact]
    public async Task GetDescriptionAsync_PreviouslyVisited_ReturnsCachedDescription()
    {
        // Arrange — node already has a GeneratedDescription (previously visited)
        var node = BuildLocationNode(SampleNodeId, generatedDescription: SampleGeneratedDescription);
        node.ExitsFrom = new List<LocationExit>();

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = node;

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        var existingDiscovery = new LocationDiscovery
        {
            CampaignId = SampleCampaignId,
            LocationNodeId = SampleNodeId,
            DiscoveredAt = DateTimeOffset.UtcNow.AddHours(-1),
        };
        locationDiscoveryRepo.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<LocationDiscovery, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingDiscovery);

        var narrativeEngine = new Mock<INarrativeEngine>();

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        // Act
        var result = await locationEngine.LookAsync(SampleCampaignId);

        // Assert
        result.Description.ShouldBe(SampleGeneratedDescription);
    }

    // ── GetDescriptionAsync_CachedDescription_DoesNotCallOllama ──────────────
    [Fact]
    public async Task GetDescriptionAsync_CachedDescription_DoesNotCallOllama()
    {
        // Arrange — node has a GeneratedDescription; Ollama must NOT be called again
        var node = BuildLocationNode(SampleNodeId, generatedDescription: SampleGeneratedDescription);
        node.ExitsFrom = new List<LocationExit>();

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = node;

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        var existingDiscovery = new LocationDiscovery
        {
            CampaignId = SampleCampaignId,
            LocationNodeId = SampleNodeId,
            DiscoveredAt = DateTimeOffset.UtcNow.AddHours(-1),
        };
        locationDiscoveryRepo.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<LocationDiscovery, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingDiscovery);

        var narrativeEngine = new Mock<INarrativeEngine>();

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        // Act
        await locationEngine.LookAsync(SampleCampaignId);

        // Assert — narrative engine was NOT called because description is already cached
        narrativeEngine.Verify(
            e => e.GenerateLocationDescriptionAsync(It.IsAny<LocationContext>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // ── DiscoverLocation_NewLocation_CreatesLocationDiscoveryRecord ───────────
    [Fact]
    public async Task DiscoverLocation_NewLocation_CreatesLocationDiscoveryRecord()
    {
        // Arrange
        var sourceNode = BuildLocationNode(SampleNodeId);
        var targetNode = BuildLocationNode(SampleTargetNodeId);
        var northExit = BuildExit(SampleNodeId, SampleTargetNodeId, Direction.North);

        // Wire up navigation properties
        northExit.FromNode = sourceNode;
        northExit.ToNode = targetNode;
        sourceNode.ExitsFrom = new List<LocationExit> { northExit };

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = sourceNode;

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);
        campaignLocationRepo.Setup(r => r.UpdateAsync(It.IsAny<CampaignLocation>(), It.IsAny<CancellationToken>()))
                            .ReturnsAsync((CampaignLocation cl, CancellationToken _) => cl);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        locationDiscoveryRepo.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<LocationDiscovery, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LocationDiscovery?)null);
        locationDiscoveryRepo.Setup(r => r.AddAsync(It.IsAny<LocationDiscovery>(), It.IsAny<CancellationToken>()))
                             .ReturnsAsync((LocationDiscovery ld, CancellationToken _) => ld);

        var narrativeEngine = new Mock<INarrativeEngine>();
        narrativeEngine
            .Setup(e => e.GenerateLocationDescriptionAsync(It.IsAny<LocationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NarrativeResponse(SampleGeneratedDescription, RequiresHumanReview: false, NarrativeType.Location));

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        var command = new MoveCommand(Direction.North, DestinationName: null, DestinationId: null);

        // Act
        await locationEngine.MoveAsync(SampleCampaignId, command);

        // Assert — a LocationDiscovery record must be created for the newly entered room
        locationDiscoveryRepo.Verify(
            r => r.AddAsync(
                It.Is<LocationDiscovery>(ld =>
                    ld.CampaignId == SampleCampaignId &&
                    ld.LocationNodeId == SampleTargetNodeId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ── DiscoverLocation_AlreadyDiscovered_DoesNotCreateDuplicate ────────────
    [Fact]
    public async Task DiscoverLocation_AlreadyDiscovered_DoesNotCreateDuplicate()
    {
        // Arrange — target room already has a LocationDiscovery record for this campaign
        var sourceNode = BuildLocationNode(SampleNodeId);
        var targetNode = BuildLocationNode(SampleTargetNodeId);
        var northExit = BuildExit(SampleNodeId, SampleTargetNodeId, Direction.North);

        // Wire up navigation properties
        northExit.FromNode = sourceNode;
        northExit.ToNode = targetNode;
        sourceNode.ExitsFrom = new List<LocationExit> { northExit };

        var campaignLocation = BuildCampaignLocation(SampleNodeId);
        campaignLocation.CurrentLocationNode = sourceNode;

        var existingDiscovery = new LocationDiscovery
        {
            CampaignId = SampleCampaignId,
            LocationNodeId = SampleTargetNodeId,
            DiscoveredAt = DateTimeOffset.UtcNow.AddDays(-1),
        };

        var campaignLocationRepo = new Mock<IRepository<CampaignLocation>>();
        campaignLocationRepo.Setup(r => r.GetByIdAsync(SampleCampaignId, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(campaignLocation);
        campaignLocationRepo.Setup(r => r.UpdateAsync(It.IsAny<CampaignLocation>(), It.IsAny<CancellationToken>()))
                            .ReturnsAsync((CampaignLocation cl, CancellationToken _) => cl);

        var locationDiscoveryRepo = new Mock<IRepository<LocationDiscovery>>();
        locationDiscoveryRepo.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<LocationDiscovery, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingDiscovery);

        var narrativeEngine = new Mock<INarrativeEngine>();
        narrativeEngine
            .Setup(e => e.GenerateLocationDescriptionAsync(It.IsAny<LocationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NarrativeResponse(SampleGeneratedDescription, RequiresHumanReview: false, NarrativeType.Location));

        var locationEngine = new LocationEngine(
            campaignLocationRepo.Object,
            locationDiscoveryRepo.Object,
            narrativeEngine.Object);

        var command = new MoveCommand(Direction.North, DestinationName: null, DestinationId: null);

        // Act
        await locationEngine.MoveAsync(SampleCampaignId, command);

        // Assert — no new discovery record created when room is already known
        locationDiscoveryRepo.Verify(
            r => r.AddAsync(It.IsAny<LocationDiscovery>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
