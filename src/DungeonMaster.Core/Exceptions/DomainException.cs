namespace DungeonMaster.Core.Exceptions;

/// <summary>Represents a domain validation exception.</summary>
public class DomainException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="DomainException"/> class.</summary>
    public DomainException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DomainException"/> class with a message.</summary>
    /// <param name="message">The exception message.</param>
    public DomainException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DomainException"/> class with a message and inner exception.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception.</param>
    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
