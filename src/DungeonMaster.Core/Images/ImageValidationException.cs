namespace DungeonMaster.Core.Images;

/// <summary>Represents an image validation error.</summary>
public class ImageValidationException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="ImageValidationException"/> class.</summary>
    public ImageValidationException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ImageValidationException"/> class with a message.</summary>
    /// <param name="message">Exception message.</param>
    public ImageValidationException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ImageValidationException"/> class with a message and inner exception.</summary>
    /// <param name="message">Exception message.</param>
    /// <param name="innerException">Inner exception.</param>
    public ImageValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
