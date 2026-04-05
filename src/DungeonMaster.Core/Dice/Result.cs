namespace DungeonMaster.Core.Dice;

/// <summary>Represents the outcome of an operation that can succeed or fail.</summary>
/// <typeparam name="TValue">The success value type.</typeparam>
/// <typeparam name="TError">The error type.</typeparam>
public readonly struct Result<TValue, TError>
{
    private Result(TValue value)
    {
        IsOk = true;
        Value = value;
        Error = default!;
    }

    private Result(TError error)
    {
        IsOk = false;
        Value = default!;
        Error = error;
    }

    /// <summary>Gets a value indicating whether the result is successful.</summary>
    public bool IsOk { get; }

    /// <summary>Gets the success value.</summary>
    public TValue Value { get; }

    /// <summary>Gets the error value.</summary>
    public TError Error { get; }

    /// <summary>Creates a successful result.</summary>
    /// <param name="value">The success value.</param>
    /// <returns>The success result.</returns>
    public static Result<TValue, TError> Success(TValue value) => new(value);

    /// <summary>Creates a failure result.</summary>
    /// <param name="error">The error value.</param>
    /// <returns>The failure result.</returns>
    public static Result<TValue, TError> Failure(TError error) => new(error);
}
