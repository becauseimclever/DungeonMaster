namespace DungeonMaster.Core.AiConfig;

/// <summary>Represents an error when Ollama is unavailable.</summary>
public class OllamaUnavailableException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="OllamaUnavailableException"/> class.</summary>
    public OllamaUnavailableException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OllamaUnavailableException"/> class with a message.</summary>
    /// <param name="message">The exception message.</param>
    public OllamaUnavailableException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OllamaUnavailableException"/> class with a message and inner exception.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">Inner exception.</param>
    public OllamaUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
