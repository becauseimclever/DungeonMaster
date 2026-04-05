# Feature Spec: Image Management (Upload + AI Generation)

> **Filename convention:** `17-image-management.md`

| Field | Value |
|---|---|
| **Feature** | Image Management (Upload + AI Generation) |
| **Issue** | [#17](https://github.com/theguyben/DungeonMaster/issues/17) |
| **Status** | Draft |
| **Author** | the-doctor |
| **Date** | 2025-01-30 |

---

## Overview

### What it does
Enables Human DMs and players to add images to items and character sheets via two paths: uploading their own images (PNG/JPG/WEBP) or generating images using Ollama-capable image generation models.

### Why it's needed
Items (spec #6) and character sheets (spec #9) need visual representation. Players want to upload custom artwork for their characters, and DMs want to quickly generate item artwork without leaving the app. AI generation provides rapid prototyping; upload supports custom/commissioned art.

### Out of scope
- Cloud storage (S3/Azure Blob) — local disk only for now
- Image editing/cropping in the UI — upload as-is
- Bulk image operations (batch upload/generation)
- Image compression/optimization (stored as uploaded)
- Support for animated images (GIF/APNG)
- Non-Ollama image generation providers (DALL-E, Midjourney, etc.)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — image upload/generation endpoints, image serving endpoint
- [x] `DungeonMaster.Web` — `ImagePicker` component for items and character sheets
- [ ] `DungeonMaster.Bot` — not touched (bot doesn't handle images in this spec)
- [x] `DungeonMaster.Core` — `IImageService` interface, `StoredImage` entity
- [x] `DungeonMaster.Infrastructure` — file system storage implementation, Ollama integration
- [x] `DungeonMaster.Shared` — DTOs for image operations

### New interfaces in `DungeonMaster.Core`
- `IImageService` — handles upload, AI generation, retrieval, and deletion of images

### Data flow

**Upload flow:**
```
Blazor ImagePicker
  → POST /api/images/upload (multipart form)
  → ImageController
  → IImageService.StoreUploadAsync
  → Write to disk (IMAGE_STORAGE_PATH)
  → Insert StoredImage entity to DB via EF
  → Return StoredImageDto with Id and URL
  → ImagePicker updates ImageId binding
```

**AI Generation flow:**
```
Blazor ImagePicker
  → POST /api/images/generate { prompt, modelId }
  → ImageController
  → IImageService.GenerateAsync
  → Call Ollama API (spec #18 provides model)
  → Decode base64 response
  → Write to disk (IMAGE_STORAGE_PATH)
  → Insert StoredImage entity to DB
  → Return StoredImageDto
  → ImagePicker updates ImageId binding
```

**Serving flow:**
```
Browser <img src="/api/images/{id}">
  → GET /api/images/{id}
  → ImageController
  → IImageService.GetImageStreamAsync
  → Read file from disk
  → Return FileStreamResult with Content-Type
```

### Integration points with existing systems
- **Spec #6 (Item Catalog):** Add `ImageId` (Guid?) FK to `Item` entity
- **Spec #9 (Character Sheet):** Add `PortraitImageId` (Guid?) FK to `CharacterSheet` entity
- **Spec #18 (Ollama Model Config):** `IImageService.GenerateAsync` receives `modelId` from caller, who resolves it via `IOllamaModelRegistry.GetActiveConfigurationAsync(OllamaModelCapability.ImageGeneration)`
- **Spec #13 (Narrative Engine):** No direct integration; both use Ollama but for different purposes

---

## API Contract *(Rory)*

### Endpoints

#### `POST /api/images/upload`
- **Auth:** Bearer token (DM or Player role)
- **Request body:** `multipart/form-data` with field `image` (file)
- **Response body (200):**
  ```json
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "url": "/api/images/3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "fileName": "dragon-sword.png",
    "contentType": "image/png",
    "fileSizeBytes": 245760,
    "generatedByAi": false
  }
  ```
- **Error responses:**
  - `400 Bad Request` — file too large (>5MB) or invalid content type
  - `401 Unauthorized` — missing/invalid token

#### `POST /api/images/generate`
- **Auth:** Bearer token (DM or Player role)
- **Request body:**
  ```json
  {
    "prompt": "Fantasy item artwork, Dragon Sword: A flaming blade forged by dragons, digital art, detailed, high quality",
    "modelId": "llava:latest"
  }
  ```
- **Response body (200):**
  ```json
  {
    "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "url": "/api/images/7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "fileName": "generated-7c9e6679.png",
    "contentType": "image/png",
    "fileSizeBytes": 512000,
    "generatedByAi": true,
    "generationPrompt": "Fantasy item artwork, Dragon Sword: A flaming blade forged by dragons, digital art, detailed, high quality",
    "aiModelUsed": "llava:latest"
  }
  ```
- **Error responses:**
  - `400 Bad Request` — empty prompt or invalid modelId
  - `401 Unauthorized` — missing/invalid token
  - `503 Service Unavailable` — Ollama unreachable or model not found

#### `GET /api/images/{id}`
- **Auth:** Anonymous (public read)
- **Response:** Binary image data with `Content-Type` header (`image/png`, `image/jpeg`, or `image/webp`)
- **Error responses:**
  - `404 Not Found` — image ID does not exist

#### `DELETE /api/images/{id}`
- **Auth:** Bearer token (DM/Admin role only)
- **Response body (204):** No content
- **Error responses:**
  - `401 Unauthorized` — missing/invalid token
  - `403 Forbidden` — user is not DM/Admin
  - `404 Not Found` — image ID does not exist

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `StoredImages` | `Id` | `uniqueidentifier` (Guid) | N | PK |
| `StoredImages` | `FileName` | `nvarchar(255)` | N | Original or generated filename |
| `StoredImages` | `ContentType` | `nvarchar(50)` | N | MIME type (image/png, image/jpeg, image/webp) |
| `StoredImages` | `FileSizeBytes` | `bigint` | N | File size in bytes |
| `StoredImages` | `StoredAt` | `datetime2` | N | UTC timestamp when stored |
| `StoredImages` | `GeneratedByAi` | `bit` | N | True if AI-generated, false if uploaded |
| `StoredImages` | `GenerationPrompt` | `nvarchar(2000)` | Y | Prompt used for generation (null if uploaded) |
| `StoredImages` | `AiModelUsed` | `nvarchar(100)` | Y | Ollama model name (null if uploaded) |
| `Items` | `ImageId` | `uniqueidentifier` (Guid) | Y | FK to StoredImages |
| `CharacterSheets` | `PortraitImageId` | `uniqueidentifier` (Guid) | Y | FK to StoredImages |

**Migration name:** `AddStoredImagesAndImageReferences`

### Service interface signatures
```csharp
// In DungeonMaster.Core
namespace DungeonMaster.Core.Services;

public interface IImageService
{
    /// <summary>
    /// Stores an uploaded image to disk and creates a StoredImage record.
    /// </summary>
    /// <param name="imageData">The image file stream.</param>
    /// <param name="fileName">Original filename.</param>
    /// <param name="contentType">MIME type (must be image/png, image/jpeg, or image/webp).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created StoredImage entity.</returns>
    /// <exception cref="ValidationException">File too large or invalid content type.</exception>
    Task<StoredImage> StoreUploadAsync(Stream imageData, string fileName, string contentType, CancellationToken ct = default);

    /// <summary>
    /// Generates an image using an Ollama image generation model.
    /// </summary>
    /// <param name="prompt">The text prompt for image generation.</param>
    /// <param name="modelId">Ollama model identifier (e.g., "llava:latest").</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created StoredImage entity.</returns>
    /// <exception cref="ImageGenerationException">Ollama unavailable or generation failed.</exception>
    Task<StoredImage> GenerateAsync(string prompt, string modelId, CancellationToken ct = default);

    /// <summary>
    /// Retrieves the file stream for an existing image.
    /// </summary>
    /// <param name="imageId">The StoredImage ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A stream of the image file.</returns>
    /// <exception cref="NotFoundException">Image ID not found.</exception>
    Task<Stream> GetImageStreamAsync(Guid imageId, CancellationToken ct = default);

    /// <summary>
    /// Deletes an image (file and database record).
    /// </summary>
    /// <param name="imageId">The StoredImage ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <exception cref="NotFoundException">Image ID not found.</exception>
    Task DeleteAsync(Guid imageId, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **Item Management page** (existing from spec #6) — add `ImagePicker` component to item create/edit form
- **Character Sheet Setup** (existing from spec #9) — add `ImagePicker` component to character portrait section
- **New reusable component:** `ImagePicker.razor` / `ImagePicker.razor.cs`

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `ImagePicker` | `ImagePicker.razor` / `.razor.cs` | Reusable image upload/generation component |

### Component: `ImagePicker.razor.cs`
```csharp
// Properties
[Parameter] public Guid? ImageId { get; set; }
[Parameter] public EventCallback<Guid?> ImageIdChanged { get; set; }
[Parameter] public string GenerationPrompt { get; set; } = string.Empty;
[Parameter] public bool ShowGenerateButton { get; set; } = true;

// State
private string? imageUrl;
private bool isGenerating;
private string? errorMessage;

// Methods
private async Task HandleFileSelected(InputFileChangeEventArgs e);
private async Task GenerateImage();
private async Task RemoveImage();
```

### Theme / styling requirements
- Use `var(--color-primary)` for "Upload" and "Generate" buttons
- Use `var(--color-danger)` for "Remove" button
- Use `var(--spacing-md)` for component internal padding
- Use `var(--border-radius)` for image preview border radius
- Progress indicator during generation: spinner with `var(--color-accent)`
- Placeholder silhouette when no image: use `var(--color-text-muted)` with opacity 0.3

### User interaction flow

**Upload flow:**
1. User clicks "Upload Image" button
2. File picker dialog appears (accept: `.png,.jpg,.jpeg,.webp`, max size: 5MB)
3. User selects file
4. Component uploads via `POST /api/images/upload`
5. On success: image preview updates, `ImageIdChanged` fires with new ID
6. On failure: error message displays below buttons (e.g., "File too large. Maximum 5MB.")

**AI Generation flow:**
1. User clicks "Generate with AI" button (only visible if `ShowGenerateButton` is true)
2. Button disables, spinner appears with text "Generating..."
3. Component calls `POST /api/images/generate` with `GenerationPrompt` and active image model from spec #18
4. On success (after 5-30 seconds): image preview updates, `ImageIdChanged` fires, button re-enables
5. On failure: error message displays (e.g., "AI generation failed. Ollama may be unavailable."), button re-enables

**Remove flow:**
1. User clicks "Remove Image" button (only visible if `ImageId` is not null)
2. Confirmation modal: "Remove this image? This cannot be undone."
3. User confirms
4. Component sets `ImageId` to null, fires `ImageIdChanged`, clears preview
5. (Note: `DELETE /api/images/{id}` is NOT called — image remains in storage for potential future re-use; only the reference is removed)

---

## NLP / AI Behaviour *(Missy)*

### Trigger
User clicks "Generate with AI" button in `ImagePicker` component.

### Context sent to Ollama
**For item images:**
```
Prompt template: "Fantasy item artwork, {item.Name}: {item.Description}, digital art, detailed, high quality"

Example:
"Fantasy item artwork, Dragon Sword: A flaming blade forged by ancient dragons, imbued with fire magic, digital art, detailed, high quality"
```

**For character portraits:**
```
Prompt template: "Fantasy character portrait, {race} {class}, {background}, digital art, detailed, high quality"

Example:
"Fantasy character portrait, Elf Wizard, Raised in the mystical forests of Eldergrove, studied under the Archmage Council, digital art, detailed, high quality"
```

### Expected behaviour
- Tone: Fantasy art style, suitable for tabletop RPG context
- Output format: Base64-encoded PNG or JPEG (Ollama model determines format)
- Typical generation time: 5-30 seconds depending on model and hardware
- Image dimensions: Typically 512×512 or 1024×1024 (model-dependent)
- Must not: Generate NSFW, copyrighted characters, or real persons

### Edge cases in AI behaviour
- **Empty/null prompt components:** If item name or description is blank, use fallback: `"Fantasy item artwork, mysterious object, digital art, detailed, high quality"`
- **Ollama unavailable:** Throw `ImageGenerationException`, display error in UI: "AI generation failed. Ollama may be unavailable."
- **Model doesn't support image generation:** (Spec #18 prevents this by hiding the button if no image model is configured)
- **Generation timeout (>60 seconds):** Cancel request, throw `TimeoutException`, display: "Image generation timed out. Try again or upload an image instead."
- **Invalid/corrupted base64 response:** Throw `ImageGenerationException`, display: "AI returned invalid image data."

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a valid PNG file under 5MB and correct content type  
   **When** `StoreUploadAsync` is called  
   **Then** a `StoredImage` entity is created with correct metadata (FileName, ContentType, FileSizeBytes, StoredAt, GeneratedByAi=false) and file is written to disk

2. **Given** a valid prompt and Ollama is reachable  
   **When** `GenerateAsync` is called with an image-capable model  
   **Then** a `StoredImage` entity is created with GeneratedByAi=true, GenerationPrompt and AiModelUsed populated, and image file is written to disk

3. **Given** an existing StoredImage ID  
   **When** `GetImageStreamAsync` is called  
   **Then** a readable file stream is returned with correct content

4. **Given** an existing StoredImage ID  
   **When** `DeleteAsync` is called  
   **Then** the database record is deleted and the file is removed from disk

5. **Given** an Item with no ImageId  
   **When** user uploads an image via ImagePicker  
   **Then** Item.ImageId is updated with the new StoredImage.Id and image preview shows in UI

6. **Given** a CharacterSheet with no PortraitImageId  
   **When** user generates a portrait via AI  
   **Then** CharacterSheet.PortraitImageId is updated and portrait preview shows in UI

### Edge cases

1. **Given** ImagePicker with ImageId = null  
   **When** component renders  
   **Then** a placeholder silhouette image is displayed

2. **Given** ImagePicker with ShowGenerateButton = false  
   **When** component renders  
   **Then** the "Generate with AI" button is not rendered (hidden, not disabled)

3. **Given** ImagePicker is generating an image  
   **When** component is in progress  
   **Then** a spinner/progress indicator is displayed and the Generate button is disabled

4. **Given** an uploaded image with uncommon but valid content type (image/webp)  
   **When** `StoreUploadAsync` is called  
   **Then** the image is stored successfully and ContentType is preserved

### Error / failure cases

1. **Given** a file larger than 5MB  
   **When** `StoreUploadAsync` is called  
   **Then** a `ValidationException` is thrown with message "File size exceeds 5MB limit"

2. **Given** an invalid content type (e.g., "image/gif" or "application/pdf")  
   **When** `StoreUploadAsync` is called  
   **Then** a `ValidationException` is thrown with message "Invalid image type. Allowed: PNG, JPG, WEBP"

3. **Given** Ollama is unreachable or returns an error  
   **When** `GenerateAsync` is called  
   **Then** an `ImageGenerationException` is thrown with message indicating Ollama is unavailable

4. **Given** a non-existent StoredImage ID  
   **When** `GetImageStreamAsync` is called  
   **Then** a `NotFoundException` is thrown

5. **Given** a non-existent StoredImage ID  
   **When** `DeleteAsync` is called  
   **Then** a `NotFoundException` is thrown

6. **Given** Ollama returns corrupted/invalid base64 data  
   **When** `GenerateAsync` attempts to decode  
   **Then** an `ImageGenerationException` is thrown with message "AI returned invalid image data"

---

## Acceptance Criteria

### Functional
- [ ] DM can upload a PNG/JPG/WEBP image (≤5MB) to an item
- [ ] DM can generate an item image via Ollama using item name and description
- [ ] Player can upload a portrait image (≤5MB) to their character sheet
- [ ] Player can generate a portrait via Ollama using race, class, and background
- [ ] Uploaded and generated images are displayed in the UI after creation
- [ ] Images are served via `GET /api/images/{id}` with correct Content-Type
- [ ] DM/Admin can delete an image via `DELETE /api/images/{id}`
- [ ] "Generate with AI" button is hidden when no image generation model is configured (spec #18 integration)
- [ ] Image files are stored on disk at path specified by `IMAGE_STORAGE_PATH` env var

### Non-functional
- [ ] Response time: Image upload completes within 2 seconds for files under 5MB
- [ ] Response time: Image generation completes within 60 seconds (or times out gracefully)
- [ ] Security: Upload endpoint validates file size and content type server-side (not just client-side)
- [ ] Security: GET endpoint does not expose file system paths (only serves by ID)
- [ ] Security: DELETE endpoint requires DM/Admin role
- [ ] Accessibility: ImagePicker has appropriate alt text and ARIA labels for screen readers

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | Implement `IImageService`, API endpoints, EF migration, `StoredImage` entity | Danny's tests |
| Rory | Add `ImageId` to `Item` entity and `PortraitImageId` to `CharacterSheet` entity | Danny's tests |
| Clara | Implement `ImagePicker.razor` / `.razor.cs` component | Rory's API |
| Clara | Integrate `ImagePicker` into Item management and Character sheet pages | Rory's API, ImagePicker component |
| Missy | N/A (AI generation handled by Rory via Ollama HTTP API) | — |
| River | N/A (no infrastructure change; uses existing Ollama setup) | — |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit for service layer, bUnit for ImagePicker component)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (file size limit, allowed content types, storage path all configurable)
- [ ] SOLID principles respected — `IImageService` is single-responsibility, infrastructure implementation separated
- [ ] Blazor components use code-behind pattern (`ImagePicker.razor` + `ImagePicker.razor.cs`)
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles
- [ ] `IImageService` interface defined in `DungeonMaster.Core`
- [ ] EF Core migration `AddStoredImagesAndImageReferences` created and tested
- [ ] GitHub issue #17 closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
| Variable | Description | Example value |
|---|---|---|
| `IMAGE_STORAGE_PATH` | Directory path where uploaded/generated images are stored | `./images/` (default) or `/var/dungeonmaster/images/` |

### Docker / Compose changes
- Update `docker-compose.yml` to mount a volume for `IMAGE_STORAGE_PATH`:
  ```yaml
  volumes:
    - ./images:/app/images
  ```
- Ensure the directory has write permissions for the app user

### Migration strategy
- Run `dotnet ef database update` on deploy (migration: `AddStoredImagesAndImageReferences`)
- No data backfill needed (new feature, no existing data to migrate)
- Create `IMAGE_STORAGE_PATH` directory on first deploy if it doesn't exist (app should create it automatically or fail gracefully with clear error)
