using DungeonMaster.Core.Narrative;

namespace DungeonMaster.Core.Entities;

/// <summary>Narrative log entity tracking all AI-generated narrative proposals and human decisions.</summary>
public class NarrativeLog : BaseEntity
{
    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the Discord channel ID where this narrative was posted.</summary>
    public long DiscordChannelId { get; set; }

    /// <summary>Gets or sets the type of narrative.</summary>
    public NarrativeType NarrativeType { get; set; }

    /// <summary>Gets or sets the JSON-serialized prompt context.</summary>
    public string PromptContext { get; set; } = string.Empty;

    /// <summary>Gets or sets the AI-generated proposal text.</summary>
    public string AiProposal { get; set; } = string.Empty;

    /// <summary>Gets or sets the human DM decision (null until reviewed).</summary>
    public HumanDecision? HumanDecision { get; set; }

    /// <summary>Gets or sets the final text posted to players (null until resolved).</summary>
    public string? FinalText { get; set; }

    /// <summary>Gets or sets the UTC timestamp when the narrative was resolved (null until resolved).</summary>
    public DateTime? ResolvedAt { get; set; }
}
