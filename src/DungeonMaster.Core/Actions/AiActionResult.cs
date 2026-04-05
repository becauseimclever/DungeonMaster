namespace DungeonMaster.Core.Actions;

/// <summary>Represents the outcome of an AI action.</summary>
public sealed record AiActionResult
{
    /// <summary>Gets a value indicating whether the action succeeded.</summary>
    public bool Success { get; init; }

    /// <summary>Gets a value indicating whether approval is required.</summary>
    public bool RequiresApproval { get; init; }

    /// <summary>Gets the error message, if any.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets the optional payload.</summary>
    public string? Payload { get; init; }

    /// <summary>Creates a successful result.</summary>
    /// <param name="payload">Optional payload.</param>
    /// <returns>The result.</returns>
    public static AiActionResult Succeeded(string? payload = null) =>
        new() { Success = true, RequiresApproval = false, Payload = payload };

    /// <summary>Creates a failed result.</summary>
    /// <param name="errorMessage">Error message.</param>
    /// <returns>The result.</returns>
    public static AiActionResult Failed(string errorMessage) =>
        new() { Success = false, RequiresApproval = false, ErrorMessage = errorMessage };

    /// <summary>Creates a pending approval result.</summary>
    /// <returns>The result.</returns>
    public static AiActionResult PendingApproval() =>
        new() { Success = false, RequiresApproval = true };
}
