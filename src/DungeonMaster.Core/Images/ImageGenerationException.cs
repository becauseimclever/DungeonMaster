namespace DungeonMaster.Core.Images;

/// <summary>Represents an image generation error.</summary>
public class ImageGenerationException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="ImageGenerationException"/> class.</summary>
    public ImageGenerationException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ImageGenerationException"/> class with a message.</summary>
    /// <param name="message">Exception message.</param>
    public ImageGenerationException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ImageGenerationException"/> class with a message and inner exception.</summary>
    /// <param name="message">Exception message.</param>
    /// <param name="innerException">Inner exception.</param>
    public ImageGenerationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
