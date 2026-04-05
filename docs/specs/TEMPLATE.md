# Feature Spec: <!-- fill in: Feature Name -->

> **Filename convention:** `{issue-number}-{feature-slug}.md` (e.g., `42-campaign-management.md`)

| Field | Value |
|---|---|
| **Feature** | <!-- fill in: Feature Name --> |
| **Issue** | [#<!-- fill in -->](https://github.com/<!-- fill in: owner/repo -->/issues/<!-- fill in -->) |
| **Status** | Draft <!-- Draft / Approved / In Progress / Done --> |
| **Author** | <!-- fill in: GitHub username --> |
| **Date** | <!-- fill in: YYYY-MM-DD --> |

---

## Overview

### What it does
<!-- 1-2 sentences describing what this feature does. -->

### Why it's needed
<!-- The problem or gap this feature solves. -->

### Out of scope
<!-- Be explicit. Anything not listed here is fair game for scope creep.
- ...
- ...
-->

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
<!-- Check all that apply and add brief notes. -->
- [ ] `DungeonMaster.Api` — <!-- notes -->
- [ ] `DungeonMaster.Web` — <!-- notes -->
- [ ] `DungeonMaster.Bot` — <!-- notes -->
- [ ] `DungeonMaster.Core` — <!-- notes -->
- [ ] `DungeonMaster.Infrastructure` — <!-- notes -->
- [ ] `DungeonMaster.Shared` — <!-- notes -->

### New interfaces in `DungeonMaster.Core`
<!-- List new interfaces with a one-line description each.
- `IExampleService` — does X
-->

### Data flow
<!-- Text description or ASCII diagram of the primary data flow through the system.

e.g.:
  Discord Command
    → Bot CommandHandler
    → Core IExampleService
    → Infrastructure ExampleRepository
    → PostgreSQL
    → response up the chain
-->

### Integration points with existing systems
<!-- Describe how this feature connects with existing code, services, or external dependencies. -->

---

## API Contract *(Rory)* — *skip if bot-only feature*

### Endpoints

#### `METHOD /path/to/endpoint`
- **Auth:** <!-- e.g., Bearer token / anonymous -->
- **Request body:**
  ```json
  {
    "field": "type — description"
  }
  ```
- **Response body (200):**
  ```json
  {
    "field": "type — description"
  }
  ```
- **Error responses:** <!-- e.g., 400 Bad Request, 404 Not Found -->

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `<!-- table -->` | `<!-- column -->` | `<!-- type -->` | <!-- Y/N --> | <!-- notes --> |

**Migration name:** `<!-- fill in: e.g., AddCampaignTable -->`

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface IExampleService
{
    Task<ExampleResult> DoSomethingAsync(ExampleRequest request, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)* — *skip if API-only feature*

### Page / component breakdown
<!-- Describe which pages are new or changed. -->

### Blazor component list
<!-- Every component gets a .razor + .razor.cs pair. No C# logic in .razor files. -->
| Component | File | Purpose |
|---|---|---|
| `ExampleComponent` | `ExampleComponent.razor` / `.razor.cs` | <!-- purpose --> |

### Theme / styling requirements
<!-- Reference CSS custom properties. No hardcoded colours or sizes.
- Use `var(--color-primary)` for ...
- Use `var(--spacing-md)` for ...
-->

### User interaction flow
<!-- Step-by-step description or numbered list of what the user sees and does.
1. User navigates to ...
2. User clicks ...
3. System responds with ...
-->

---

## NLP / AI Behaviour *(Missy)* — *only when Ollama is involved*

### Trigger
<!-- What event causes the AI to respond? e.g., player sends `/describe room` command -->

### Context sent to Ollama
<!-- What narrative or game state is included in the prompt?
- Current room description
- Active player characters
- Recent event log (last N turns)
-->

### Expected behaviour
<!-- Tone, constraints, format of the response.
- Tone: ...
- Max length: ...
- Output format: ...
- Must not: ...
-->

### Edge cases in AI behaviour
<!-- Scenarios where the AI might misbehave and how to handle them.
- Empty/null game state: ...
- Ollama unavailable: ...
- Response exceeds length limit: ...
-->

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** <!-- precondition -->  
   **When** <!-- action -->  
   **Then** <!-- expected outcome -->

2. **Given** <!-- precondition -->  
   **When** <!-- action -->  
   **Then** <!-- expected outcome -->

### Edge cases

1. **Given** <!-- precondition -->  
   **When** <!-- action -->  
   **Then** <!-- expected outcome -->

2. **Given** <!-- precondition -->  
   **When** <!-- action -->  
   **Then** <!-- expected outcome -->

### Error / failure cases

1. **Given** <!-- precondition -->  
   **When** <!-- action -->  
   **Then** <!-- expected outcome -->

2. **Given** <!-- precondition -->  
   **When** <!-- action -->  
   **Then** <!-- expected outcome -->

---

## Acceptance Criteria

### Functional
- [ ] <!-- verifiable criterion -->
- [ ] <!-- verifiable criterion -->

### Non-functional
- [ ] Response time: <!-- e.g., API responds within 500 ms under normal load -->
- [ ] Security: <!-- e.g., endpoint requires authentication, inputs validated -->
- [ ] Accessibility: <!-- e.g., WCAG AA for any new UI -->

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | <!-- task --> | Danny's tests |
| Clara | <!-- task --> | Rory's API |
| Missy | <!-- task — or N/A --> | <!-- dependency --> |
| River | <!-- task — or N/A --> | <!-- dependency --> |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (colours, sizes, strings, URLs, config)
- [ ] SOLID principles respected — no god classes, no leaky abstractions
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`) — if UI feature
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles — if UI feature
- [ ] New interfaces defined in `DungeonMaster.Core`
- [ ] EF Core migration created and tested — if schema change
- [ ] GitHub issue closed and linked to merged PR

---

## Deployment Notes *(River)* — *skip if no infrastructure change*

### New environment variables
| Variable | Description | Example value |
|---|---|---|
| `<!-- VAR_NAME -->` | <!-- what it controls --> | `<!-- example -->` |

### Docker / Compose changes
<!-- Describe any changes to Dockerfiles or docker-compose.yml. -->

### Migration strategy
<!-- How will the schema change be applied in production?
- Run `dotnet ef database update` on deploy? 
- Manual DBA intervention required?
- Data backfill needed?
-->
