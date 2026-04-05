namespace DungeonMaster.Core.Locations;

/// <summary>Result of a movement attempt.</summary>
/// <param name="Success">Whether the movement succeeded.</param>
/// <param name="FailureReason">Optional reason for failure.</param>
/// <param name="NewLocation">Optional snapshot of the new location.</param>
/// <param name="NarrativeText">Narrative description of the movement.</param>
public sealed record MovementResult(
    bool Success,
    string? FailureReason,
    LocationSnapshot? NewLocation,
    string NarrativeText);
