namespace DungeonMaster.Core.Narrative;

/// <summary>Exception thrown when narrative generation fails.</summary>
public class NarrativeEngineException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="NarrativeEngineException"/> class.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="inner">The inner exception.</param>
    public NarrativeEngineException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}
