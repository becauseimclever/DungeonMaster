# Feature Spec: Ollama Model Configuration

> **Filename convention:** `18-ollama-model-config.md`

| Field | Value |
|---|---|
| **Feature** | Ollama Model Configuration |
| **Issue** | [#18](https://github.com/theguyben/DungeonMaster/issues/18) |
| **Status** | Draft |
| **Author** | the-doctor |
| **Date** | 2025-01-30 |

---

## Overview

### What it does
Provides a management UI for discovering Ollama models installed locally, assigning models to specific capabilities (Narrative, ImageGeneration), and optionally overriding model assignments per-campaign.

### Why it's needed
Currently the Ollama model is hardcoded via `OLLAMA_MODEL` env var. DMs need flexibility to:
- See which models are available on their Ollama instance
- Use different models for text generation (narrative) vs. image generation
- Override model selection on a per-campaign basis (e.g., use a faster model for a casual campaign, a more sophisticated model for a serious campaign)
- Maintain backwards compatibility with the existing env var approach

### Out of scope
- Downloading/installing models via the UI (DM uses `ollama pull` CLI separately)
- Fine-tuning or training models
- Non-Ollama AI providers (OpenAI, Anthropic, etc.)
- Automatic model capability detection via Ollama API (use name heuristics for now)
- Performance benchmarking or model comparison features
- Model version pinning (just use the tag as-is, e.g., "llama2:latest" vs "llama2:13b")

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — endpoints for model discovery and configuration
- [x] `DungeonMaster.Web` — AI Settings management page
- [ ] `DungeonMaster.Bot` — not touched
- [x] `DungeonMaster.Core` — `IOllamaModelRegistry` interface, `AiModelConfiguration` entity, `OllamaModelCapability` enum
- [x] `DungeonMaster.Infrastructure` — implementation of `IOllamaModelRegistry`, HTTP calls to Ollama API
- [x] `DungeonMaster.Shared` — DTOs for model discovery and configuration

### New interfaces in `DungeonMaster.Core`
- `IOllamaModelRegistry` — discovers installed models, reads/writes active configuration per capability

### Data flow

**Model discovery flow:**
```
Blazor AI Settings page (DM)
  → GET /api/ai/models
  → AiController
  → IOllamaModelRegistry.GetInstalledModelsAsync()
  → HTTP GET {OLLAMA_BASE_URL}/api/tags
  → Parse response, determine IsImageCapable from model name heuristic
  → Return InstalledOllamaModel[]
  → Display in UI table
```

**Configuration flow:**
```
Blazor AI Settings page (DM)
  → PUT /api/ai/configuration/Narrative { modelName: "llama2:latest" }
  → AiController
  → IOllamaModelRegistry.SetActiveModelAsync(Narrative, "llama2:latest", userId)
  → Deactivate old record (IsActive = false)
  → Insert new AiModelConfiguration (IsActive = true)
  → Return success
  → UI refreshes
```

**Runtime resolution (Narrative Engine):**
```
Discord command → Narrative request
  → OllamaNarrativeEngine
  → IOllamaModelRegistry.GetActiveConfigurationAsync(Narrative)
  → If found: use AiModelConfiguration.ModelName
  → Else: fall back to OLLAMA_MODEL env var
  → Call Ollama with resolved model
```

### Integration points with existing systems
- **Spec #13 (Narrative Engine):** `OllamaNarrativeEngine` must call `IOllamaModelRegistry.GetActiveConfigurationAsync(OllamaModelCapability.Narrative)` instead of reading env var directly
- **Spec #17 (Image Management):** Callers of `IImageService.GenerateAsync` must first call `IOllamaModelRegistry.GetActiveConfigurationAsync(OllamaModelCapability.ImageGeneration)` to get the model name; if null, hide the "Generate with AI" button
- **Campaign entity (spec #7):** Add optional `NarrativeModelOverride` and `ImageModelOverride` fields

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/ai/models`
- **Auth:** Bearer token (DM/Admin role)
- **Response body (200):**
  ```json
  [
    {
      "name": "llama2:latest",
      "size": 3826793728,
      "modifiedAt": "2025-01-29T10:23:45Z",
      "isImageCapable": false
    },
    {
      "name": "llava:13b",
      "size": 7365107456,
      "modifiedAt": "2025-01-28T14:12:33Z",
      "isImageCapable": true
    }
  ]
  ```
- **Error responses:**
  - `401 Unauthorized` — missing/invalid token
  - `403 Forbidden` — user is not DM/Admin
  - `503 Service Unavailable` — Ollama unreachable

#### `GET /api/ai/configuration`
- **Auth:** Bearer token (DM/Admin role)
- **Response body (200):**
  ```json
  [
    {
      "capability": "Narrative",
      "modelName": "llama2:latest",
      "isActive": true,
      "configuredAt": "2025-01-30T08:00:00Z",
      "configuredBy": "dm-user-123"
    },
    {
      "capability": "ImageGeneration",
      "modelName": "llava:13b",
      "isActive": true,
      "configuredAt": "2025-01-30T08:05:00Z",
      "configuredBy": "dm-user-123"
    }
  ]
  ```
- **Error responses:**
  - `401 Unauthorized` — missing/invalid token
  - `403 Forbidden` — user is not DM/Admin

#### `PUT /api/ai/configuration/{capability}`
- **Auth:** Bearer token (DM/Admin role)
- **Path parameters:**
  - `capability` — enum value: `Narrative` or `ImageGeneration`
- **Request body:**
  ```json
  {
    "modelName": "llama2:latest"
  }
  ```
- **Response body (200):**
  ```json
  {
    "capability": "Narrative",
    "modelName": "llama2:latest",
    "isActive": true,
    "configuredAt": "2025-01-30T09:15:00Z",
    "configuredBy": "dm-user-123"
  }
  ```
- **Error responses:**
  - `400 Bad Request` — invalid capability or modelName is empty
  - `401 Unauthorized` — missing/invalid token
  - `403 Forbidden` — user is not DM/Admin

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `AiModelConfigurations` | `Id` | `uniqueidentifier` (Guid) | N | PK |
| `AiModelConfigurations` | `Capability` | `int` | N | Enum: 0=Narrative, 1=ImageGeneration |
| `AiModelConfigurations` | `ModelName` | `nvarchar(100)` | N | Ollama model tag (e.g., "llama2:latest") |
| `AiModelConfigurations` | `IsActive` | `bit` | N | True for current active, false for history |
| `AiModelConfigurations` | `ConfiguredAt` | `datetime2` | N | UTC timestamp when configured |
| `AiModelConfigurations` | `ConfiguredBy` | `nvarchar(100)` | N | Discord user ID or "system" |
| `Campaigns` | `NarrativeModelOverride` | `nvarchar(100)` | Y | Optional campaign-specific narrative model |
| `Campaigns` | `ImageModelOverride` | `nvarchar(100)` | Y | Optional campaign-specific image model |

**Migration name:** `AddAiModelConfigurationAndCampaignOverrides`

### Service interface signatures
```csharp
// In DungeonMaster.Core
namespace DungeonMaster.Core.Services;

public enum OllamaModelCapability
{
    Narrative = 0,
    ImageGeneration = 1
}

public interface IOllamaModelRegistry
{
    /// <summary>
    /// Fetches the list of models currently installed in Ollama.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A read-only list of installed models with metadata.</returns>
    /// <exception cref="OllamaUnavailableException">Ollama is unreachable.</exception>
    Task<IReadOnlyList<InstalledOllamaModel>> GetInstalledModelsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the currently active model configuration for a specific capability.
    /// </summary>
    /// <param name="capability">The AI capability (Narrative or ImageGeneration).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The active configuration, or null if none is set.</returns>
    Task<AiModelConfiguration?> GetActiveConfigurationAsync(OllamaModelCapability capability, CancellationToken ct = default);

    /// <summary>
    /// Sets the active model for a specific capability, deactivating the previous one.
    /// </summary>
    /// <param name="capability">The AI capability.</param>
    /// <param name="modelName">The Ollama model name (e.g., "llama2:latest").</param>
    /// <param name="configuredBy">User ID or "system".</param>
    /// <param name="ct">Cancellation token.</param>
    Task SetActiveModelAsync(OllamaModelCapability capability, string modelName, string configuredBy, CancellationToken ct = default);
}

// Value object (not persisted, returned from GetInstalledModelsAsync)
public record InstalledOllamaModel(
    string Name,
    long Size,
    DateTime ModifiedAt,
    bool IsImageCapable
);

// Entity (persisted in DB)
public class AiModelConfiguration
{
    public Guid Id { get; set; }
    public OllamaModelCapability Capability { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime ConfiguredAt { get; set; }
    public string ConfiguredBy { get; set; } = string.Empty;
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **New page:** AI Settings (`/admin/ai-settings`) — accessible to DM/Admin only
- **Existing page update:** Campaign detail page — add model override fields

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `AiSettings` | `AiSettings.razor` / `.razor.cs` | AI Settings management page |
| `CampaignDetail` (update) | `CampaignDetail.razor` / `.razor.cs` | Add model override dropdowns |

### Page: `AiSettings.razor.cs`
```csharp
// State
private InstalledOllamaModel[]? installedModels;
private AiModelConfigurationDto[]? activeConfigurations;
private bool isLoading;
private string? errorMessage;

// Sections
private string? selectedNarrativeModel;
private string? selectedImageModel;

// Methods
private async Task LoadModelsAsync();
private async Task LoadConfigurationsAsync();
private async Task SaveNarrativeModelAsync();
private async Task SaveImageModelAsync();
```

### Theme / styling requirements
- Use `var(--color-primary)` for "Save" buttons
- Use `var(--color-accent)` for "Refresh" button
- Use `var(--spacing-lg)` for section spacing
- Use `var(--border-radius)` for table and section borders
- Warning banner (Ollama unreachable): `var(--color-warning)` background, `var(--color-warning-text)` text

### User interaction flow

**AI Settings page load:**
1. DM navigates to `/admin/ai-settings` (link in admin menu)
2. Page loads installed models via `GET /api/ai/models`
3. Page loads active configurations via `GET /api/ai/configuration`
4. Three sections render:
   - **Installed Models** (table with Name, Size, Image Capable, Model Tag)
   - **Capability Assignments** (dropdowns for Narrative and Image Generation)
   - **Troubleshooting** (shows Ollama base URL, connection status)

**Refresh models:**
1. DM clicks "Refresh" button in Installed Models section
2. Button disables, spinner appears
3. Re-fetch via `GET /api/ai/models`
4. Table updates with latest models
5. Button re-enables

**Assign Narrative model:**
1. DM selects a model from "Narrative Model" dropdown (all installed models)
2. DM clicks "Save"
3. `PUT /api/ai/configuration/Narrative` with selected model
4. On success: success toast, active config table updates
5. On failure: error message below dropdown

**Assign Image Generation model:**
1. DM selects a model from "Image Generation Model" dropdown (only image-capable models)
2. DM clicks "Save"
3. `PUT /api/ai/configuration/ImageGeneration` with selected model
4. On success: success toast, active config table updates
5. On failure: error message below dropdown

**Campaign model overrides:**
1. DM navigates to Campaign detail page
2. New section: "AI Model Overrides (Optional)"
3. Two dropdowns: Narrative Model Override, Image Generation Model Override
4. Defaults to "(Use global setting)" — represented as null in DB
5. DM selects a model, clicks "Save Campaign"
6. Campaign update endpoint includes the override fields
7. Narrative engine and image service check campaign overrides before global config

---

## NLP / AI Behaviour *(Missy)* — *only when Ollama is involved*

### Trigger
Not applicable — this spec is about configuring which Ollama models to use, not about AI-generated content.

### Context sent to Ollama
Not applicable — this spec only calls Ollama's `/api/tags` endpoint for model discovery, which doesn't involve prompts.

### Expected behaviour
Not applicable.

### Edge cases in AI behaviour
Not applicable.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** Ollama is reachable and has models installed  
   **When** `GetInstalledModelsAsync` is called  
   **Then** a list of `InstalledOllamaModel` objects is returned with correct Name, Size, ModifiedAt, and IsImageCapable

2. **Given** a model name containing "llava" (case-insensitive)  
   **When** `InstalledOllamaModel` is created  
   **Then** `IsImageCapable` is true

3. **Given** a model name is "llama2:latest" (standard text model)  
   **When** `InstalledOllamaModel` is created  
   **Then** `IsImageCapable` is false

4. **Given** no active configuration exists for Narrative capability  
   **When** `GetActiveConfigurationAsync(Narrative)` is called  
   **Then** null is returned

5. **Given** a valid model name and capability  
   **When** `SetActiveModelAsync(Narrative, "llama2:latest", "dm-user-123")` is called  
   **Then** a new `AiModelConfiguration` record is created with IsActive=true, ConfiguredAt is now, ConfiguredBy is "dm-user-123"

6. **Given** an active configuration for Narrative capability already exists  
   **When** `SetActiveModelAsync(Narrative, "llama3:latest", "dm-user-456")` is called  
   **Then** the old record's IsActive is set to false, and a new record is created with IsActive=true

7. **Given** the Narrative Engine needs a model and an active config exists  
   **When** `OllamaNarrativeEngine` resolves the model  
   **Then** it uses the model from `IOllamaModelRegistry.GetActiveConfigurationAsync(Narrative)` instead of the env var

8. **Given** the Narrative Engine needs a model and no active config exists  
   **When** `OllamaNarrativeEngine` resolves the model  
   **Then** it falls back to the `OLLAMA_MODEL` env var (backwards compatibility)

9. **Given** a campaign with NarrativeModelOverride = "llama3:latest"  
   **When** the Narrative Engine generates content for that campaign  
   **Then** it uses "llama3:latest" instead of the global config or env var

### Edge cases

1. **Given** a model name contains "vision" (case-insensitive)  
   **When** `InstalledOllamaModel` is created  
   **Then** `IsImageCapable` is true

2. **Given** a model name contains "stable-diffusion"  
   **When** `InstalledOllamaModel` is created  
   **Then** `IsImageCapable` is true

3. **Given** a model name contains "flux"  
   **When** `InstalledOllamaModel` is created  
   **Then** `IsImageCapable` is true

4. **Given** a model name is "codellama:13b" (code model, not image-capable)  
   **When** `InstalledOllamaModel` is created  
   **Then** `IsImageCapable` is false

5. **Given** no image-capable models are installed  
   **When** AI Settings page loads  
   **Then** the "Image Generation Model" dropdown is empty or shows "No image models available"

6. **Given** a campaign has no model overrides (both null)  
   **When** Narrative Engine resolves the model  
   **Then** it uses the global active config or env var fallback

### Error / failure cases

1. **Given** Ollama is unreachable (HTTP connection failure)  
   **When** `GetInstalledModelsAsync` is called  
   **Then** an `OllamaUnavailableException` is thrown with a descriptive message

2. **Given** Ollama returns a 500 error  
   **When** `GetInstalledModelsAsync` is called  
   **Then** an `OllamaUnavailableException` is thrown

3. **Given** an invalid capability enum value  
   **When** `SetActiveModelAsync` is called  
   **Then** an `ArgumentException` is thrown

4. **Given** an empty or null model name  
   **When** `SetActiveModelAsync` is called  
   **Then** a `ValidationException` is thrown with message "Model name cannot be empty"

5. **Given** DM is not authenticated  
   **When** `GET /api/ai/models` is called  
   **Then** 401 Unauthorized is returned

6. **Given** user is a Player (not DM/Admin)  
   **When** `GET /api/ai/models` is called  
   **Then** 403 Forbidden is returned

---

## Acceptance Criteria

### Functional
- [ ] DM/Admin can view a list of installed Ollama models with metadata (name, size, modified date, image capable flag)
- [ ] DM/Admin can assign a Narrative model from the installed models list
- [ ] DM/Admin can assign an Image Generation model (only image-capable models shown in dropdown)
- [ ] DM/Admin can refresh the installed models list to see newly pulled models
- [ ] Campaign detail page shows optional model override fields for Narrative and Image Generation
- [ ] Narrative Engine uses the campaign override, then global config, then env var (in that order)
- [ ] Image Service uses the campaign override, then global config (no env var fallback for image models)
- [ ] "Generate with AI" button in ImagePicker (spec #17) is hidden when no image generation model is configured globally or for the campaign
- [ ] Configuration history is preserved (old records with IsActive=false remain in DB)

### Non-functional
- [ ] Response time: Model discovery completes within 5 seconds
- [ ] Security: All AI configuration endpoints require DM/Admin role
- [ ] Backwards compatibility: If no DB config exists, system falls back to `OLLAMA_MODEL` env var for narrative
- [ ] Reliability: If Ollama is unreachable, UI displays clear error message (not a generic 500 error)
- [ ] Data integrity: Only one active configuration per capability at any given time

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | Implement `IOllamaModelRegistry`, `AiModelConfiguration` entity, API endpoints | Danny's tests |
| Rory | Update `OllamaNarrativeEngine` to resolve model via `IOllamaModelRegistry` | Danny's tests |
| Rory | Add `NarrativeModelOverride` and `ImageModelOverride` to `Campaign` entity, EF migration | Danny's tests |
| Clara | Implement `AiSettings.razor` / `.razor.cs` page | Rory's API |
| Clara | Update `CampaignDetail.razor` to include model override dropdowns | Rory's API |
| Missy | N/A (no AI generation in this spec) | — |
| River | N/A (no infrastructure change) | — |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit for service layer, bUnit for UI components)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (Ollama base URL from env var, model name heuristics configurable in future)
- [ ] SOLID principles respected — `IOllamaModelRegistry` is single-responsibility
- [ ] Blazor components use code-behind pattern (`AiSettings.razor` + `AiSettings.razor.cs`)
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles
- [ ] `IOllamaModelRegistry` interface defined in `DungeonMaster.Core`
- [ ] EF Core migration `AddAiModelConfigurationAndCampaignOverrides` created and tested
- [ ] GitHub issue #18 closed and linked to merged PR
- [ ] Backwards compatibility verified: existing env var `OLLAMA_MODEL` still works when no DB config exists

---

## Deployment Notes *(River)*

### New environment variables
| Variable | Description | Example value |
|---|---|---|
| `OLLAMA_BASE_URL` | Base URL for Ollama API (already exists from spec #13) | `http://localhost:11434` (default) |

*(No new env vars; this spec uses existing `OLLAMA_BASE_URL` and `OLLAMA_MODEL`)*

### Docker / Compose changes
No changes required — this spec uses existing Ollama integration.

### Migration strategy
- Run `dotnet ef database update` on deploy (migration: `AddAiModelConfigurationAndCampaignOverrides`)
- No data backfill needed — new feature, defaults to env var fallback if no DB config
- Post-deployment: DM should visit AI Settings page and configure models (optional but recommended)
