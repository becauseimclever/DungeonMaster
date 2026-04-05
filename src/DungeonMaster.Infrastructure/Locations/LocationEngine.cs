using DungeonMaster.Core.Locations;
using DungeonMaster.Core.Narrative;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DungeonMaster.Infrastructure.Locations;

/// <summary>Location engine implementation.</summary>
public sealed class LocationEngine : ILocationEngine
{
    private readonly IRepository<CampaignLocation> _campaignLocationRepository;
    private readonly IRepository<LocationDiscovery> _locationDiscoveryRepository;
    private readonly INarrativeEngine _narrativeEngine;
    private readonly DungeonMasterDbContext? _context;

    /// <summary>Initializes a new instance of the <see cref="LocationEngine"/> class.</summary>
    /// <param name="campaignLocationRepository">Campaign location repository.</param>
    /// <param name="locationDiscoveryRepository">Location discovery repository.</param>
    /// <param name="narrativeEngine">Narrative engine.</param>
    public LocationEngine(
        IRepository<CampaignLocation> campaignLocationRepository,
        IRepository<LocationDiscovery> locationDiscoveryRepository,
        INarrativeEngine narrativeEngine)
    {
        _campaignLocationRepository = campaignLocationRepository;
        _locationDiscoveryRepository = locationDiscoveryRepository;
        _narrativeEngine = narrativeEngine;
    }

    /// <summary>Initializes a new instance of the <see cref="LocationEngine"/> class with DbContext access.</summary>
    /// <param name="campaignLocationRepository">Campaign location repository.</param>
    /// <param name="locationDiscoveryRepository">Location discovery repository.</param>
    /// <param name="narrativeEngine">Narrative engine.</param>
    /// <param name="context">Database context for navigation property loading.</param>
    internal LocationEngine(
        IRepository<CampaignLocation> campaignLocationRepository,
        IRepository<LocationDiscovery> locationDiscoveryRepository,
        INarrativeEngine narrativeEngine,
        DungeonMasterDbContext context)
        : this(campaignLocationRepository, locationDiscoveryRepository, narrativeEngine)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<MovementResult> MoveAsync(Guid campaignId, MoveCommand command, CancellationToken cancellationToken = default)
    {
        var campaignLocation = await _campaignLocationRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaignLocation is null)
        {
            return new MovementResult(
                Success: false,
                FailureReason: "Campaign location not found.",
                NewLocation: null,
                NarrativeText: string.Empty);
        }

        if (campaignLocation.CurrentLocationNode is null)
        {
            return new MovementResult(
                Success: false,
                FailureReason: "Current location not set.",
                NewLocation: null,
                NarrativeText: string.Empty);
        }

        // Find the exit matching the direction
        if (command.Direction is null)
        {
            return new MovementResult(
                Success: false,
                FailureReason: "Direction not specified.",
                NewLocation: null,
                NarrativeText: string.Empty);
        }

        var exit = campaignLocation.CurrentLocationNode.ExitsFrom
            .FirstOrDefault(e => e.Direction == command.Direction && !e.IsHidden);

        if (exit is null)
        {
            return new MovementResult(
                Success: false,
                FailureReason: "There is no exit in that direction.",
                NewLocation: null,
                NarrativeText: string.Empty);
        }

        if (exit.IsLocked)
        {
            return new MovementResult(
                Success: false,
                FailureReason: "The exit is locked.",
                NewLocation: null,
                NarrativeText: string.Empty);
        }

        // Move to the target location
        var targetNode = exit.ToNode;
        campaignLocation.CurrentLocationNodeId = targetNode.Id;
        campaignLocation.LastMovedAt = DateTimeOffset.UtcNow;
        await _campaignLocationRepository.UpdateAsync(campaignLocation, cancellationToken);

        // Check if location has been discovered
        var discovery = await _locationDiscoveryRepository.FindAsync(
            d => d.CampaignId == campaignId && d.LocationNodeId == targetNode.Id,
            cancellationToken);

        if (discovery is null)
        {
            // First visit - create discovery record
            await _locationDiscoveryRepository.AddAsync(
                new LocationDiscovery
                {
                    CampaignId = campaignId,
                    LocationNodeId = targetNode.Id,
                    DiscoveredAt = DateTimeOffset.UtcNow,
                },
                cancellationToken);
        }

        // Generate or retrieve description
        string description;
        if (!string.IsNullOrWhiteSpace(targetNode.GeneratedDescription))
        {
            // Use cached description
            description = targetNode.GeneratedDescription;
        }
        else if (targetNode.DescriptionEditedByHumanDm)
        {
            // Use human-edited description
            description = targetNode.GeneratedDescription ?? targetNode.Description;
        }
        else
        {
            // Generate new description
            var locationContext = new LocationContext(
                LocationId: targetNode.Id,
                LocationName: targetNode.Name,
                LocationType: targetNode.LocationNodeType.ToString(),
                Description: targetNode.Description,
                ConnectedLocations: Array.Empty<string>(),
                VisitCount: 0);

            var narrativeResponse = await _narrativeEngine.GenerateLocationDescriptionAsync(locationContext, cancellationToken);
            description = narrativeResponse.Text;

            // Cache the generated description if first visit
            if (discovery is null)
            {
                targetNode.GeneratedDescription = description;
            }
        }

        var snapshot = new LocationSnapshot(
            LocationName: targetNode.Name,
            Type: targetNode.LocationNodeType,
            Description: description,
            VisibleExits: Array.Empty<ExitSummary>(),
            VisibleItems: Array.Empty<string>());

        return new MovementResult(
            Success: true,
            FailureReason: null,
            NewLocation: snapshot,
            NarrativeText: description);
    }

    /// <inheritdoc/>
    public async Task<LocationSnapshot> GetCurrentLocationAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var campaignLocation = await _campaignLocationRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaignLocation?.CurrentLocationNode is null)
        {
            throw new InvalidOperationException("Campaign location not initialized.");
        }

        var description = GetLocationDescription(campaignLocation.CurrentLocationNode);

        return new LocationSnapshot(
            LocationName: campaignLocation.CurrentLocationNode.Name,
            Type: campaignLocation.CurrentLocationNode.LocationNodeType,
            Description: description,
            VisibleExits: Array.Empty<ExitSummary>(),
            VisibleItems: Array.Empty<string>());
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<LocationExit>> GetAvailableExitsAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var campaignLocation = await _campaignLocationRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaignLocation?.CurrentLocationNode is null)
        {
            return Array.Empty<LocationExit>();
        }

        return campaignLocation.CurrentLocationNode.ExitsFrom
            .Where(e => !e.IsHidden)
            .ToList();
    }

    /// <inheritdoc/>
    public async Task<LocationSnapshot> LookAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var campaignLocation = await _campaignLocationRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaignLocation?.CurrentLocationNode is null)
        {
            throw new InvalidOperationException("Campaign location not initialized.");
        }

        var currentNode = campaignLocation.CurrentLocationNode;

        // Check if location has been discovered before
        var discovery = await _locationDiscoveryRepository.FindAsync(
            d => d.CampaignId == campaignId && d.LocationNodeId == currentNode.Id,
            cancellationToken);

        string description;
        if (!string.IsNullOrWhiteSpace(currentNode.GeneratedDescription))
        {
            // Use cached description
            description = currentNode.GeneratedDescription;
        }
        else if (!currentNode.DescriptionEditedByHumanDm)
        {
            // Generate new description
            var locationContext = new LocationContext(
                LocationId: currentNode.Id,
                LocationName: currentNode.Name,
                LocationType: currentNode.LocationNodeType.ToString(),
                Description: currentNode.Description,
                ConnectedLocations: Array.Empty<string>(),
                VisitCount: discovery is not null ? 1 : 0);

            var narrativeResponse = await _narrativeEngine.GenerateLocationDescriptionAsync(locationContext, cancellationToken);
            description = narrativeResponse.Text;

            // Cache if first visit
            if (discovery is null && !currentNode.DescriptionEditedByHumanDm)
            {
                currentNode.GeneratedDescription = description;
            }
        }
        else
        {
            // Use human-edited description
            description = currentNode.GeneratedDescription ?? currentNode.Description;
        }

        var visibleExits = currentNode.ExitsFrom
            .Where(e => !e.IsHidden)
            .Select(e => new ExitSummary(
                ExitId: e.Id,
                Direction: e.Direction,
                DestinationName: e.ToNode.Name,
                IsLocked: e.IsLocked))
            .ToList();

        return new LocationSnapshot(
            LocationName: currentNode.Name,
            Type: currentNode.LocationNodeType,
            Description: description,
            VisibleExits: visibleExits,
            VisibleItems: Array.Empty<string>());
    }

    private static string GetLocationDescription(LocationNode node)
        => node.GeneratedDescription ?? node.Description;
}
