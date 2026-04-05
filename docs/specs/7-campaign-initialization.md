# Feature Spec: Campaign Initialization — Discord channel binding and management UI

| Field | Value |
|---|---|
| **Feature** | Campaign Initialization |
| **Issue** | [#7](https://github.com/becauseimclever/DungeonMaster/issues/7) |
| **Status** | Approved |
| **Author** | Fortinbra |
| **Date** | 2026-04-05 |

---

## Overview

### What it does
The human Dungeon Master (Discord user with the "Dungeon Master" server role) initializes a campaign in a specific Discord channel using a slash command. From that point forward, the campaign lives exclusively in that channel — all AI DM narration, player interactions, and bot responses happen there. The management UI allows the channel binding to be changed or overridden without losing campaign state.

### Why it's needed
Campaigns need a home in Discord where the game unfolds. By binding a campaign to a specific channel at initialization, the bot knows where to listen for player commands and where to send AI-generated narrative. The management UI provides flexibility to move campaigns between channels without data loss, supporting server reorganization or channel migrations.

### Out of scope
- Multiple campaigns per guild (one active campaign per channel only for now)
- Campaign archiving/history UI
- Discord server selection (single server assumed for now)
- Session logs or event history (future spec)
- Campaign templates or starter packs

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — CRUD REST endpoints for campaigns under `/api/campaigns/`
- [x] `DungeonMaster.Web` — campaign list and detail pages with channel binding UI
- [x] `DungeonMaster.Bot` — Discord slash commands for campaign lifecycle (`/campaign start`, `/campaign status`, `/campaign start-session`, `/campaign pause`, `/campaign end`)
- [x] `DungeonMaster.Core` — `Campaign` domain entity, repository interface, CQRS command handlers
- [x] `DungeonMaster.Infrastructure` — EF Core repository, DbContext configuration, migration
- [x] `DungeonMaster.Shared` — `CampaignDto`, `CampaignStatus` enum, command/query request/response models

### New interfaces in `DungeonMaster.Core`
- `ICampaignRepository` — full CRUD for campaigns, query by Discord channel ID, query by Discord guild ID

### Data flow

**Discord campaign initialization:**
```
DM user runs /campaign start in Discord channel #gallanthia-adventures
  → Bot command handler validates user has "Dungeon Master" role
  → Bot checks for existing active campaign in channel → none found
  → Bot calls Core InitializeCampaignCommandHandler
  → Handler validates: name required, description required
  → Handler creates Campaign entity (Status=Draft, DiscordChannelId=channel snowflake)
  → Handler calls ICampaignRepository.CreateAsync()
  → Infrastructure → EF Core → Postgres
  → Bot responds with ephemeral message: "Campaign 'The Quest for the Lost Crown' initialized in this channel."
```

**Management UI channel override:**
```
DM opens campaign detail page in Web UI
  → "Change Channel" button clicked → modal with channel ID input field
  → User enters new Discord channel ID → clicks Save
  → Web UI calls PUT /api/campaigns/{id}/channel
  → Api CampaignsController validates channel ID format (ulong)
  → Api calls Core UpdateCampaignChannelCommandHandler
  → Handler updates Campaign.DiscordChannelId
  → Handler calls ICampaignRepository.UpdateAsync()
  → Infrastructure → Postgres
  → Bot receives notification (future: via event bus) and confirms in new channel
```

### Integration points with existing systems
- **Spec #4 World Building**: `Campaign.WorldId` is FK to `World.Id`
- **Spec #5 Custom Rulesets** (assumed approved): `Campaign.ActiveRulesetId` is nullable FK to `CustomRuleset.Id`
- **Future Spec #8 Player Enrollment**: `Campaign` will be referenced by `CampaignPlayer` join table
- **Discord.Net**: Bot command handlers check Discord role membership and read channel context
- **Future Ollama Integration**: Active campaign context (world + ruleset + players) will be fed to Ollama for narrative generation

### Cross-spec dependencies
- **Depends on Spec #4**: `World` entity must exist for `WorldId` FK
- **Depends on Spec #5**: `CustomRuleset` entity must exist for `ActiveRulesetId` FK (nullable)
- **Consumed by Spec #8**: `Campaign` entity referenced by player enrollment

---

## API Contract *(Rory)*

### Endpoints

#### `POST /api/campaigns`
- **Auth:** Bearer token (Dungeon Master only — future: enforce via auth policy)
- **Request body:**
  ```json
  {
    "name": "string — campaign name",
    "description": "string — narrative premise, fed to Ollama context",
    "discordGuildId": "ulong — Discord server snowflake ID",
    "discordChannelId": "ulong — bound channel snowflake ID",
    "worldId": "guid — FK to World",
    "activeRulesetId": "guid | null — FK to CustomRuleset"
  }
  ```
- **Response body (201):**
  ```json
  {
    "id": "guid",
    "name": "string",
    "description": "string",
    "status": "Draft | Active | Paused | Completed",
    "discordGuildId": "ulong",
    "discordChannelId": "ulong",
    "worldId": "guid",
    "activeRulesetId": "guid | null",
    "createdAt": "DateTimeOffset (ISO 8601)",
    "startedAt": "DateTimeOffset | null"
  }
  ```
- **Error responses:** `400 Bad Request` (validation), `401 Unauthorized`, `409 Conflict` (active campaign already exists in channel)

#### `GET /api/campaigns`
- **Auth:** Bearer token
- **Query params:** `?status=Draft|Active|Paused|Completed` (optional filter)
- **Response body (200):**
  ```json
  {
    "campaigns": [
      {
        "id": "guid",
        "name": "string",
        "status": "string — enum value",
        "discordGuildId": "ulong",
        "discordChannelId": "ulong",
        "discordChannelName": "string — resolved at query time (future: cache or read from Discord API)",
        "worldName": "string — joined from World.Name",
        "playerCount": "integer — count of enrolled players (future: from CampaignPlayer)",
        "createdAt": "DateTimeOffset"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/campaigns/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single campaign object (full detail, same schema as POST response)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `PUT /api/campaigns/{id}`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "worldId": "guid",
    "activeRulesetId": "guid | null"
  }
  ```
- **Response body (200):** Updated campaign object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `PUT /api/campaigns/{id}/channel`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "discordChannelId": "ulong — new channel snowflake ID"
  }
  ```
- **Response body (200):** Updated campaign object
- **Error responses:** `400 Bad Request` (invalid channel ID format), `401 Unauthorized`, `404 Not Found`, `409 Conflict` (active campaign already exists in target channel)

#### `PUT /api/campaigns/{id}/status`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "newStatus": "Draft | Active | Paused | Completed"
  }
  ```
- **Response body (200):** Updated campaign object
- **Error responses:** `400 Bad Request` (invalid transition, e.g., Completed → Active), `401 Unauthorized`, `404 Not Found`

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `Campaigns` | `Id` | `uuid` | N | PK |
| `Campaigns` | `Name` | `varchar(200)` | N | |
| `Campaigns` | `Description` | `text` | N | Narrative premise, fed to Ollama |
| `Campaigns` | `Status` | `varchar(50)` | N | Enum: Draft, Active, Paused, Completed |
| `Campaigns` | `DiscordGuildId` | `bigint` | N | Discord server snowflake (ulong) |
| `Campaigns` | `DiscordChannelId` | `bigint` | N | Bound channel snowflake (ulong), mutable |
| `Campaigns` | `WorldId` | `uuid` | N | FK to `World.Id` |
| `Campaigns` | `ActiveRulesetId` | `uuid` | Y | FK to `CustomRulesets.Id` (nullable) |
| `Campaigns` | `CreatedAt` | `timestamptz` | N | |
| `Campaigns` | `StartedAt` | `timestamptz` | Y | Timestamp when status transitioned to Active |

**Unique constraint:** `(DiscordGuildId, DiscordChannelId, Status)` where `Status = 'Active'` — only one active campaign per channel. (Implement as unique partial index in Postgres: `CREATE UNIQUE INDEX idx_campaigns_active_channel ON Campaigns (DiscordGuildId, DiscordChannelId) WHERE Status = 'Active';`)

**Migration name:** `AddCampaignTable`

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface ICampaignRepository
{
    Task<IReadOnlyList<Campaign>> GetAllAsync(CampaignStatus? status = null, CancellationToken ct = default);
    Task<Campaign?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Campaign?> GetByDiscordChannelAsync(ulong guildId, ulong channelId, CancellationToken ct = default);
    Task<Campaign?> GetActiveByDiscordChannelAsync(ulong guildId, ulong channelId, CancellationToken ct = default);
    Task<Campaign> CreateAsync(Campaign campaign, CancellationToken ct = default);
    Task<Campaign> UpdateAsync(Campaign campaign, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **New section in NavMenu**: "Campaigns" (top-level)
- **CampaignList page** (`/campaigns`): List all campaigns with filters (status dropdown)
- **CampaignDetail page** (`/campaigns/{id}`): View and edit campaign details, change channel binding, transition status

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `CampaignList` | `Pages/Campaigns/CampaignList.razor` / `.razor.cs` | List all campaigns with status filter, search, and create button |
| `CampaignDetail` | `Pages/Campaigns/CampaignDetail.razor` / `.razor.cs` | View/edit campaign: name, description, world dropdown, ruleset dropdown, status transitions |
| `CampaignChannelModal` | `Components/Campaigns/CampaignChannelModal.razor` / `.razor.cs` | Modal dialog for changing Discord channel binding (text input for channel ID) |
| `CampaignStatusButtons` | `Components/Campaigns/CampaignStatusButtons.razor` / `.razor.cs` | Status transition buttons (Start Session, Pause, Resume, End) with confirmation dialogs |

### Theme / styling requirements
- Use `var(--color-primary)` for campaign status badges (Active = primary, Draft = secondary, Paused = warning, Completed = success)
- Use `var(--spacing-md)` for card padding on campaign list items
- Use `var(--font-size-lg)` for campaign name headings
- Use `var(--color-danger)` for destructive status transitions (e.g., End Campaign button)

### User interaction flow
1. **Create campaign (via Web UI — future):**
   - User clicks "New Campaign" on CampaignList page
   - Modal opens: name, description, world dropdown (from spec #4 API), ruleset dropdown (from spec #5 API, optional), Discord guild ID, Discord channel ID
   - User submits → POST /api/campaigns → campaign created with Status=Draft
   - UI navigates to CampaignDetail page

2. **Change channel binding:**
   - User opens CampaignDetail page for existing campaign
   - User clicks "Change Channel" button → CampaignChannelModal opens
   - User enters new Discord channel ID (ulong) → clicks Save
   - Modal calls PUT /api/campaigns/{id}/channel
   - On success: modal closes, detail page re-renders with new channel ID
   - On error (e.g., channel already has active campaign): error toast displayed

3. **Transition campaign status:**
   - User opens CampaignDetail page
   - User clicks "Start Session" (Draft → Active) → confirmation dialog → PUT /api/campaigns/{id}/status
   - User clicks "Pause" (Active → Paused) → confirmation → status updated
   - User clicks "Resume" (Paused → Active) → status updated
   - User clicks "End Campaign" (Active/Paused → Completed) → confirmation with warning → status updated

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration in this spec. Campaign entity is read-only context for future AI narrative generation.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a Discord user with the "Dungeon Master" role invokes `/campaign start` in a channel with no active campaign  
   **When** the bot processes the command with name="The Quest for the Lost Crown" and description="A heroic journey to recover the ancient crown."  
   **Then** a new Campaign entity is created with Status=Draft, DiscordChannelId set to the invoking channel, and the bot replies with an ephemeral confirmation message

2. **Given** an active campaign exists in the database  
   **When** the DM calls GET /api/campaigns  
   **Then** the API returns a list containing the campaign with status, channel ID, world name, and player count (0 for now)

3. **Given** a campaign with Status=Draft  
   **When** the DM transitions status to Active via PUT /api/campaigns/{id}/status with newStatus="Active"  
   **Then** the campaign's Status field updates to Active, StartedAt timestamp is set to current time, and the API returns 200 OK

4. **Given** a campaign exists with DiscordChannelId=123456789  
   **When** the DM calls PUT /api/campaigns/{id}/channel with discordChannelId=987654321 (new channel with no active campaign)  
   **Then** the campaign's DiscordChannelId updates to 987654321 and the API returns 200 OK

5. **Given** a campaign with Status=Active  
   **When** a DM invokes `/campaign status` in the bound channel  
   **Then** the bot replies with an embed showing campaign name, status, world name, and enrolled player count

### Edge cases

1. **Given** a campaign with Status=Paused  
   **When** the DM transitions status to Active (Resume)  
   **Then** the status updates to Active but StartedAt timestamp remains unchanged (preserves original start time)

2. **Given** a campaign with Status=Draft  
   **When** the DM calls `/campaign pause` (invalid transition from Draft)  
   **Then** the bot replies with an ephemeral error "Campaign must be Active to be paused."

3. **Given** a campaign with DiscordChannelId=123456789  
   **When** the DM calls PUT /api/campaigns/{id}/channel with discordChannelId=123456789 (same channel)  
   **Then** the API accepts the request as a no-op and returns 200 OK

### Error / failure cases

1. **Given** a Discord user without the "Dungeon Master" role invokes `/campaign start`  
   **When** the bot processes the command  
   **Then** the bot replies with an ephemeral error "You must have the Dungeon Master role to initialize campaigns."

2. **Given** an active campaign already exists in Discord channel 123456789  
   **When** the DM runs `/campaign start` in the same channel  
   **Then** the bot replies with an ephemeral error "This channel already has an active campaign. Use `/campaign end` to complete it first."

3. **Given** a campaign with Status=Completed  
   **When** the DM attempts to transition status to Active via PUT /api/campaigns/{id}/status  
   **Then** the API returns 400 Bad Request with message "Invalid status transition: Completed campaigns cannot be reactivated."

4. **Given** two campaigns exist: one active in channel 111, another draft in channel 222  
   **When** the DM tries to change the draft campaign's channel to 111 via PUT /api/campaigns/{id}/channel  
   **Then** the API returns 409 Conflict with message "An active campaign already exists in the target channel."

5. **Given** a campaign create request with worldId pointing to a non-existent World  
   **When** POST /api/campaigns is called  
   **Then** the API returns 400 Bad Request with message "Invalid WorldId: world not found."

---

## Acceptance Criteria

### Functional
- [ ] Discord slash command `/campaign start` creates a campaign with Status=Draft and binds it to the invoking channel
- [ ] Only Discord users with "Dungeon Master" role can invoke campaign management slash commands
- [ ] Only one active campaign per Discord channel is enforced (unique constraint in database + API validation)
- [ ] Management UI displays campaign list with name, status, channel ID, world name, player count
- [ ] Campaign detail page allows editing name, description, world, and ruleset
- [ ] "Change Channel" action updates DiscordChannelId and validates target channel has no active campaign
- [ ] Status transitions enforce valid state machine: Draft → Active, Active ↔ Paused, Active/Paused → Completed (no reverse from Completed)
- [ ] `/campaign status` displays current campaign details in Discord as an embed

### Non-functional
- [ ] API endpoints respond within 200 ms under normal load (single-campaign queries)
- [ ] Database unique partial index enforces one active campaign per channel at the database level
- [ ] All campaign mutations log to application telemetry (future: event sourcing)
- [ ] Blazor UI uses `var(--color-*)` for all status badge colors — no hardcoded hex values

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | Implement `Campaign` domain entity, `ICampaignRepository` interface, command handlers in Core | Danny's tests |
| Rory | Implement EF Core repository, migration `AddCampaignTable`, API endpoints in `CampaignsController` | Core entities |
| Rory | Implement Discord.Net slash commands in Bot: `/campaign start`, `/campaign status`, `/campaign start-session`, `/campaign pause`, `/campaign end` | API + Bot host |
| Clara | Implement Blazor components: `CampaignList`, `CampaignDetail`, `CampaignChannelModal`, `CampaignStatusButtons` | Rory's API |
| Danny | Confirm all tests pass (unit, integration, bot command tests, bUnit UI tests) | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] `Campaign` entity defined in `DungeonMaster.Core` with no external dependencies
- [ ] `ICampaignRepository` interface defined in `DungeonMaster.Core`
- [ ] EF Core migration `AddCampaignTable` created and tested
- [ ] Unique partial index enforces one active campaign per channel
- [ ] Discord slash commands validate "Dungeon Master" role before executing
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`) — no C# in `.razor` files
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles
- [ ] GitHub issue [#7](https://github.com/becauseimclever/DungeonMaster/issues/7) closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
N/A — no new environment variables for this spec.

### Docker / Compose changes
N/A — no Docker changes for this spec.

### Migration strategy
- Migration `AddCampaignTable` will be applied automatically on container startup via EF Core migration runner (configured in spec #2 CI/CD).
- No data backfill required (new table).
- Rollback: Drop `Campaigns` table if migration needs to be reverted (no dependent data in this spec).
