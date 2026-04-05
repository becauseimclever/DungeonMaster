using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using DungeonMaster.Core.AiConfig;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Narrative;
using DungeonMaster.Core.Repositories;
using Microsoft.Extensions.Configuration;

namespace DungeonMaster.Infrastructure.Ollama;

/// <summary>Ollama-backed implementation of narrative generation engine.</summary>
public sealed class OllamaNarrativeEngine : INarrativeEngine
{
    private readonly HttpClient _httpClient;
    private readonly INarrativeLogRepository _narrativeLogRepository;
    private readonly IOllamaModelRegistry _modelRegistry;
    private readonly IConfiguration _configuration;
    private readonly bool _autopilotEnabled;
    private readonly string _systemPrompt;

    /// <summary>Initializes a new instance of the <see cref="OllamaNarrativeEngine"/> class.</summary>
    /// <param name="httpClient">HTTP client configured with Ollama base URL.</param>
    /// <param name="narrativeLogRepository">Repository for narrative logs.</param>
    /// <param name="modelRegistry">Registry for Ollama model configuration.</param>
    /// <param name="configuration">Configuration for fallback model.</param>
    /// <param name="autopilotEnabled">Whether autopilot mode is enabled (skips human review).</param>
    public OllamaNarrativeEngine(
        HttpClient httpClient,
        INarrativeLogRepository narrativeLogRepository,
        IOllamaModelRegistry modelRegistry,
        IConfiguration configuration,
        bool autopilotEnabled = false)
    {
        _httpClient = httpClient;
        _narrativeLogRepository = narrativeLogRepository;
        _modelRegistry = modelRegistry;
        _configuration = configuration;
        _autopilotEnabled = autopilotEnabled;
        _systemPrompt = LoadSystemPrompt();
    }

    /// <inheritdoc/>
    public Task<NarrativeResponse> GenerateSceneDescriptionAsync(SceneContext context, CancellationToken ct = default)
    {
        var prompt = BuildScenePrompt(context);
        return GenerateNarrativeAsync(prompt, NarrativeType.SceneDescription, context.CampaignId, ct);
    }

    /// <inheritdoc/>
    public Task<NarrativeResponse> GenerateNpcDialogueAsync(NpcContext context, CancellationToken ct = default)
    {
        var prompt = BuildNpcPrompt(context);
        return GenerateNarrativeAsync(prompt, NarrativeType.NpcDialogue, Guid.Empty, ct);
    }

    /// <inheritdoc/>
    public Task<NarrativeResponse> GenerateEncounterNarrationAsync(EncounterContext context, CancellationToken ct = default)
    {
        var prompt = BuildEncounterPrompt(context);
        return GenerateNarrativeAsync(prompt, NarrativeType.Encounter, Guid.Empty, ct);
    }

    /// <inheritdoc/>
    public Task<NarrativeResponse> GenerateLocationDescriptionAsync(LocationContext context, CancellationToken ct = default)
    {
        var prompt = BuildLocationPrompt(context);
        return GenerateNarrativeAsync(prompt, NarrativeType.Location, Guid.Empty, ct);
    }

    /// <inheritdoc/>
    public Task<NarrativeResponse> RespondToPlayerActionAsync(PlayerActionContext context, CancellationToken ct = default)
    {
        var prompt = BuildPlayerActionPrompt(context);
        return GenerateNarrativeAsync(prompt, NarrativeType.PlayerResponse, context.CurrentSceneContext.CampaignId, ct);
    }

    private async Task<NarrativeResponse> GenerateNarrativeAsync(
        string prompt,
        NarrativeType narrativeType,
        Guid campaignId,
        CancellationToken ct)
    {
        try
        {
            var activeConfig = await _modelRegistry.GetActiveConfigurationAsync(
                OllamaModelCapability.Narrative,
                ct);

            var modelName = activeConfig?.ModelName
                ?? _configuration["OLLAMA_MODEL"]
                ?? "llama3";

            var requestBody = new OllamaGenerateRequest
            {
                Model = modelName,
                Prompt = $"{_systemPrompt}\n\n{prompt}",
                Stream = false,
            };

            var response = await _httpClient.PostAsJsonAsync("/api/generate", requestBody, ct);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(ct);
            var narrativeText = ParseOllamaResponse(content);

            var narrativeResponse = new NarrativeResponse(
                narrativeText,
                RequiresHumanReview: !_autopilotEnabled,
                narrativeType);

            await LogNarrativeAsync(campaignId, narrativeType, prompt, narrativeText, ct);

            return narrativeResponse;
        }
        catch (HttpRequestException ex)
        {
            throw new NarrativeEngineException("Failed to communicate with Ollama service", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new NarrativeEngineException("Ollama request timed out", ex);
        }
    }

    private string ParseOllamaResponse(string jsonResponse)
    {
        try
        {
            var doc = JsonDocument.Parse(jsonResponse);
            if (doc.RootElement.TryGetProperty("response", out var responseElement))
            {
                return responseElement.GetString() ?? jsonResponse;
            }

            return jsonResponse;
        }
        catch (JsonException)
        {
            return jsonResponse;
        }
    }

    private async Task LogNarrativeAsync(
        Guid campaignId,
        NarrativeType narrativeType,
        string promptContext,
        string aiProposal,
        CancellationToken ct)
    {
        var log = new NarrativeLog
        {
            CampaignId = campaignId,
            DiscordChannelId = 0,
            NarrativeType = narrativeType,
            PromptContext = promptContext,
            AiProposal = aiProposal,
            HumanDecision = _autopilotEnabled ? Core.Narrative.HumanDecision.Approved : null,
            FinalText = _autopilotEnabled ? aiProposal : null,
            ResolvedAt = _autopilotEnabled ? DateTime.UtcNow : null,
        };

        await _narrativeLogRepository.CreateAsync(log, ct);
    }

    private string LoadSystemPrompt()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = "DungeonMaster.Infrastructure.Ollama.Prompts.narrative-system.txt";

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            return "You are a Dungeon Master for a fantasy adventure.";
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private string BuildScenePrompt(SceneContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Generate a scene description for the following context:");
        sb.AppendLine($"World: {context.WorldDescription}");
        sb.AppendLine($"Current Location: {context.CurrentLocation}");
        sb.AppendLine($"Player Characters: {string.Join(", ", context.PlayerCharacters)}");

        if (context.ActiveHouseRules.Count > 0)
        {
            sb.AppendLine($"Active House Rules: {string.Join("; ", context.ActiveHouseRules)}");
        }

        if (context.RecentEvents.Count > 0)
        {
            sb.AppendLine($"Recent Events: {string.Join("; ", context.RecentEvents)}");
        }

        return sb.ToString();
    }

    private string BuildNpcPrompt(NpcContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Generate dialogue for {context.NpcName}, a {context.NpcRole}.");
        sb.AppendLine($"Campaign Context: {context.CampaignContext}");

        if (context.ConversationHistory.Count > 0)
        {
            sb.AppendLine("Conversation History:");
            foreach (var turn in context.ConversationHistory)
            {
                sb.AppendLine($"  {turn}");
            }
        }

        return sb.ToString();
    }

    private string BuildEncounterPrompt(EncounterContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Generate encounter narration for a {context.EncounterType}.");
        sb.AppendLine($"Participants: {string.Join(", ", context.Participants)}");
        sb.AppendLine($"Campaign Context: {context.CampaignContext}");
        return sb.ToString();
    }

    private string BuildLocationPrompt(LocationContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Generate a location description for {context.LocationName}.");
        sb.AppendLine($"Type: {context.LocationType}");
        sb.AppendLine($"Base Description: {context.Description}");
        sb.AppendLine($"Connected Locations: {string.Join(", ", context.ConnectedLocations)}");
        sb.AppendLine($"Visit Count: {context.VisitCount}");

        if (context.VisitCount > 0)
        {
            sb.AppendLine("Note: The party has been here before. Keep the description fresh but consistent.");
        }

        return sb.ToString();
    }

    private string BuildPlayerActionPrompt(PlayerActionContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Generate a narrative response to the player's action:");
        sb.AppendLine($"Action: {context.ActionText}");
        sb.AppendLine($"Command Type: {context.CommandType}");
        sb.AppendLine();
        sb.AppendLine("Current Scene:");
        sb.AppendLine($"  Location: {context.CurrentSceneContext.CurrentLocation}");
        sb.AppendLine($"  World: {context.CurrentSceneContext.WorldDescription}");
        return sb.ToString();
    }

    private sealed class OllamaGenerateRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "llama3";

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; } = string.Empty;

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }
}
