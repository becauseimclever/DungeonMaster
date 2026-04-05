namespace DungeonMaster.Core.Actions;

/// <summary>Represents an AI action that triggers an encounter.</summary>
public sealed record TriggerEncounterAction(string EncounterType, string? Notes) : IAiAction;
