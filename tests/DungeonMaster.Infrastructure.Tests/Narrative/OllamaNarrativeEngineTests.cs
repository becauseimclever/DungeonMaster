using System.Net;
using System.Text;
using System.Text.Json;

using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Narrative;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Ollama;

using Moq;
using Moq.Protected;

using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Narrative;

/// <summary>
/// Unit tests for OllamaNarrativeEngine — verifies HTTP communication with Ollama,
/// JSON parsing, NarrativeLog persistence, and autopilot behaviour.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class OllamaNarrativeEngineTests
{
    private const string ValidOllamaResponse =
        """{"model":"llama3","response":"You stand in a dimly lit stone chamber. The air smells of rot and old stone.","done":true}""";

    private const string InvalidOllamaJson = "{ this is not valid json }";

    private const string ExpectedNarrativeText =
        "You stand in a dimly lit stone chamber. The air smells of rot and old stone.";

    private const string OllamaBaseUrl = "http://localhost:11434";
    private const string OllamaGenerateEndpoint = "/api/generate";
    private const string OllamaChatEndpoint = "/api/chat";
    private const string DefaultOllamaModel = "llama3";

    private static readonly Guid SampleCampaignId = new("c1d2e3f4-0000-0000-0000-000000000001");
    private static readonly Guid SampleLocationId = new("c1d2e3f4-0000-0000-0000-000000000002");

    // ── GenerateAsync_WhenOllamaReturnsValidJson_ParsesNarrativeResponse ─────
    [Fact]
    public async Task GenerateAsync_WhenOllamaReturnsValidJson_ParsesNarrativeResponse()
    {
        // Arrange
        var httpClient = BuildHttpClientWithResponse(HttpStatusCode.OK, ValidOllamaResponse);
        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object);

        // Act
        var result = await engine.GenerateLocationDescriptionAsync(BuildLocationContext());

        // Assert
        result.ShouldNotBeNull();
        result.Text.ShouldBe(ExpectedNarrativeText);
        result.Type.ShouldBe(NarrativeType.Location);
    }

    // ── GenerateAsync_WhenOllamaReturnsInvalidJson_FallsBackToRawText ────────
    [Fact]
    public async Task GenerateAsync_WhenOllamaReturnsInvalidJson_FallsBackToRawText()
    {
        // Arrange
        var httpClient = BuildHttpClientWithResponse(HttpStatusCode.OK, InvalidOllamaJson);
        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object);

        // Act
        var result = await engine.GenerateLocationDescriptionAsync(BuildLocationContext());

        // Assert
        result.ShouldNotBeNull();
        result.Text.ShouldNotBeNullOrWhiteSpace();
    }

    // ── GenerateAsync_WhenOllamaIsUnreachable_ThrowsNarrativeEngineException ──
    [Fact]
    public async Task GenerateAsync_WhenOllamaIsUnreachable_ThrowsNarrativeEngineException()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("Connection refused"));

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri(OllamaBaseUrl) };
        var logRepo = new Mock<INarrativeLogRepository>();
        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object);

        // Act & Assert
        await Should.ThrowAsync<NarrativeEngineException>(
            () => engine.GenerateLocationDescriptionAsync(BuildLocationContext()));
    }

    // ── GenerateAsync_PromptIncludesCampaignContext ───────────────────────────
    [Fact]
    public async Task GenerateAsync_PromptIncludesCampaignContext()
    {
        // Arrange — capture the outgoing HTTP request body to verify campaign context inclusion
        HttpRequestMessage? capturedRequest = null;

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(ValidOllamaResponse, Encoding.UTF8, "application/json"),
            });

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri(OllamaBaseUrl) };
        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object);
        var context = BuildLocationContext();

        // Act
        await engine.GenerateLocationDescriptionAsync(context);

        // Assert
        capturedRequest.ShouldNotBeNull();
        var body = await capturedRequest!.Content!.ReadAsStringAsync();
        body.ShouldContain(context.LocationName);
    }

    // ── GenerateAsync_LogsNarrativeToDatabase ─────────────────────────────────
    [Fact]
    public async Task GenerateAsync_LogsNarrativeToDatabase()
    {
        // Arrange
        var httpClient = BuildHttpClientWithResponse(HttpStatusCode.OK, ValidOllamaResponse);

        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object);

        // Act
        await engine.GenerateLocationDescriptionAsync(BuildLocationContext());

        // Assert — a NarrativeLog record must be persisted for every AI generation
        logRepo.Verify(
            r => r.CreateAsync(It.Is<NarrativeLog>(l => l.AiProposal == ExpectedNarrativeText), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ── GenerateAsync_WithAutopilotEnabled_SkipsApprovalFlag ─────────────────
    [Fact]
    public async Task GenerateAsync_WithAutopilotEnabled_SkipsApprovalFlag()
    {
        // Arrange — when autopilot is on, the engine must produce RequiresHumanReview = false
        var httpClient = BuildHttpClientWithResponse(HttpStatusCode.OK, ValidOllamaResponse);
        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        // OllamaNarrativeEngine is constructed with autopilot=true
        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object, autopilotEnabled: true);

        // Act
        var result = await engine.GenerateLocationDescriptionAsync(BuildLocationContext());

        // Assert
        result.RequiresHumanReview.ShouldBeFalse();
    }

    // ── Autopilot cross-cutting: CampaignAutopilotEnabled ────────────────────
    [Fact]
    public async Task GenerateAsync_CampaignAutopilotEnabled_SetsRequiresHumanReviewFalse()
    {
        // Arrange
        var httpClient = BuildHttpClientWithResponse(HttpStatusCode.OK, ValidOllamaResponse);
        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object, autopilotEnabled: true);

        // Act
        var result = await engine.GenerateSceneDescriptionAsync(BuildSceneContext());

        // Assert
        result.RequiresHumanReview.ShouldBeFalse();
    }

    // ── Autopilot cross-cutting: CampaignAutopilotDisabled ───────────────────
    [Fact]
    public async Task GenerateAsync_CampaignAutopilotDisabled_SetsRequiresHumanReviewTrue()
    {
        // Arrange
        var httpClient = BuildHttpClientWithResponse(HttpStatusCode.OK, ValidOllamaResponse);
        var logRepo = new Mock<INarrativeLogRepository>();
        logRepo.Setup(r => r.CreateAsync(It.IsAny<NarrativeLog>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((NarrativeLog log, CancellationToken _) => log);

        var engine = new OllamaNarrativeEngine(httpClient, logRepo.Object, autopilotEnabled: false);

        // Act
        var result = await engine.GenerateSceneDescriptionAsync(BuildSceneContext());

        // Assert
        result.RequiresHumanReview.ShouldBeTrue();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    private static LocationContext BuildLocationContext() =>
        new(
            LocationId: SampleLocationId,
            LocationName: "Ancient Crypt",
            LocationType: "DungeonRoom",
            Description: "A dank chamber carved from living rock.",
            ConnectedLocations: ["North Passage"],
            VisitCount: 0);

    private static SceneContext BuildSceneContext() =>
        new(
            CampaignId: SampleCampaignId,
            WorldDescription: "The world of Gallanthia.",
            ActiveHouseRules: [],
            CurrentLocation: "Ironhold Keep",
            PlayerCharacters: ["Aldric the Bold"],
            RecentEvents: []);

    private static NpcContext BuildNpcContext() =>
        new(
            NpcName: "Theron the Innkeeper",
            NpcRole: "Innkeeper",
            CampaignContext: "The party seeks lodging in Ironhold.",
            ConversationHistory: []);

    private static HttpClient BuildHttpClientWithResponse(HttpStatusCode statusCode, string content)
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json"),
            });

        return new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri(OllamaBaseUrl),
        };
    }

    private static Mock<HttpMessageHandler> BuildHandlerMock(HttpStatusCode statusCode, string content)
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json"),
            });

        return handlerMock;
    }
}
