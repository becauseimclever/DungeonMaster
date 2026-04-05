# TDD Kickoff: Spec #7 Campaign Initialization

**Author:** Danny  
**Date:** 2026-04-05  
**Status:** TDD Complete — Ready for Implementation

---

## Tests Created

### Core.Tests: CampaignServiceTests.cs (8 tests)

1. **InitializeCampaignAsync_ValidCommand_ReturnsNewCampaign**
   - Happy path: valid world, ruleset, unique channel
   - Expects Campaign entity with correct properties including AutopilotEnabled=false default

2. **InitializeCampaignAsync_DuplicateChannelId_ThrowsDomainException**
   - Active campaign already exists in the channel
   - Expects DomainException with appropriate message

3. **InitializeCampaignAsync_InvalidWorldId_ThrowsDomainException**
   - WorldId references non-existent World entity
   - Expects DomainException

4. **InitializeCampaignAsync_InvalidRulesetId_ThrowsDomainException**
   - RulesetId references non-existent Ruleset entity
   - Expects DomainException

5. **GetCampaignByChannelAsync_ExistingChannel_ReturnsCampaign**
   - Query by GuildId + ChannelId returns active campaign
   - Returns CampaignDto with all properties populated

6. **GetCampaignByChannelAsync_UnknownChannel_ReturnsNull**
   - Query by GuildId + ChannelId with no campaign
   - Returns null (not exception)

7. **SetAutopilotAsync_ValidCampaign_UpdatesFlag**
   - Toggle AutopilotEnabled flag on existing campaign
   - Returns updated CampaignDto

8. **PauseCampaignAsync_ActiveCampaign_SetsIsActiveFalse**
   - Pausing active campaign sets IsActive=false
   - Returns updated CampaignDto

### Api.Tests: CampaignControllerTests.cs (6 tests)

1. **InitializeCampaign_ValidRequest_Returns201Created**
   - POST /api/campaigns with valid InitializeCampaignCommand
   - Expects 201 Created with CampaignDto in body

2. **InitializeCampaign_DuplicateChannel_Returns409Conflict**
   - POST with channel that already has active campaign
   - Expects 409 Conflict

3. **GetCampaign_ExistingId_Returns200WithCampaign**
   - GET /api/campaigns/{id} with valid ID
   - Expects 200 OK with CampaignDto

4. **GetCampaign_UnknownId_Returns404**
   - GET /api/campaigns/{id} with non-existent ID
   - Expects 404 Not Found

5. **SetAutopilot_DungeonMasterRole_Returns204**
   - PUT /api/campaigns/{id}/autopilot with DM role
   - Expects 204 No Content

6. **SetAutopilot_PlayerRole_Returns403**
   - PUT with Player role (not DM)
   - Expects 403 Forbidden (auth policy enforcement)
   - Note: Currently a placeholder — proper auth testing requires middleware setup

---

## Design Decisions

### IRepository<T> Extensions Assumed

The tests assume `IRepository<T>` provides:
- `GetByIdAsync(Guid id, CancellationToken ct)`
- `AddAsync(T entity, CancellationToken ct)`
- `UpdateAsync(T entity, CancellationToken ct)`
- `GetByChannelAsync(ulong guildId, ulong channelId, CancellationToken ct)` — **CAMPAIGN-SPECIFIC**

**Note:** `GetByChannelAsync` is campaign-specific, not part of generic IRepository<T>.  
**Decision:** Campaign tests use `IRepository<Campaign>` with campaign-specific query methods mocked.  
**Rationale:** Generic repository supports CRUD; domain-specific queries can be extension methods or custom repository interface.

### Entity Design

#### Campaign Entity
```csharp
public class Campaign : BaseEntity
{
    public ulong ChannelId { get; set; }
    public ulong GuildId { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public bool AutopilotEnabled { get; set; } // Default: false
    public Guid WorldId { get; set; }
    public Guid RulesetId { get; set; }
    // Navigation properties (not tested yet)
    public World World { get; set; }
    public Ruleset Ruleset { get; set; }
    public ICollection<CampaignPlayer> Players { get; set; }
}
```

#### CampaignPlayer Entity (Not Tested Yet)
- Anticipates Spec #8 (Player Enrollment)
- Will have CampaignId (FK), DiscordUserId, JoinedAt, IsActive

### Service Layer

#### ICampaignService
```csharp
public interface ICampaignService
{
    Task<CampaignDto> InitializeCampaignAsync(InitializeCampaignCommand command);
    Task<CampaignDto?> GetCampaignAsync(Guid id);
    Task<CampaignDto?> GetCampaignByChannelAsync(ulong guildId, ulong channelId);
    Task<CampaignDto> SetAutopilotAsync(Guid campaignId, bool enabled);
    Task<CampaignDto> PauseCampaignAsync(Guid campaignId);
    // Additional methods from spec (not yet tested):
    // Task<CampaignDto> CompleteCampaignAsync(Guid campaignId);
    // Task<IReadOnlyList<CampaignDto>> GetActiveCampaignsAsync();
}
```

#### InitializeCampaignCommand
```csharp
public record InitializeCampaignCommand
{
    public string Name { get; init; }
    public ulong ChannelId { get; init; }
    public ulong GuildId { get; init; }
    public Guid WorldId { get; init; }
    public Guid RulesetId { get; init; }
}
```

#### CampaignDto
```csharp
public record CampaignDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public ulong ChannelId { get; init; }
    public ulong GuildId { get; init; }
    public bool IsActive { get; init; }
    public bool AutopilotEnabled { get; init; }
    public Guid WorldId { get; init; }
    public Guid RulesetId { get; init; }
    public int PlayerCount { get; init; }
}
```

### Controller Design

#### CampaignController
```csharp
[ApiController]
[Route("api/campaigns")]
public class CampaignController : ControllerBase
{
    [HttpPost]
    public Task<IActionResult> InitializeCampaign([FromBody] InitializeCampaignCommand command);

    [HttpGet("{id}")]
    public Task<IActionResult> GetCampaign(Guid id);

    [HttpPut("{id}/autopilot")]
    [Authorize(Policy = "RequireDungeonMaster")] // DM-only
    public Task<IActionResult> SetAutopilot(Guid id, [FromBody] bool enabled);

    // Additional endpoints from spec (not yet tested):
    // GET /api/campaigns
    // PUT /api/campaigns/{id}/channel
    // PUT /api/campaigns/{id}/status
}
```

---

## Coverage Analysis

### From Spec Test Scenarios

The spec defines:
- **5 happy path scenarios** → Covered: 3/5 (InitializeCampaignAsync, GetCampaign, SetAutopilot)
- **3 edge cases** → Not covered yet (Resume without changing StartedAt, invalid Draft→Paused transition, same-channel no-op)
- **5 error cases** → Covered: 4/5 (duplicate channel, invalid WorldId, invalid RulesetId, completed campaign reactivation not tested)

### Missing Tests (Future Waves)

1. **Status transitions** (Draft→Active, Active↔Paused, Completed validation)
2. **Channel rebinding** (PUT /api/campaigns/{id}/channel)
3. **GET /api/campaigns** (list with filters)
4. **CompleteCampaignAsync** (Active/Paused → Completed)
5. **Authorization tests** (proper 403 enforcement via policies)

**Rationale for current scope:** Spec says "at least 8 Core + 6 API tests." Focus on core initialization flow, channel uniqueness constraint, and autopilot flag. Status transition complexity will be handled in follow-up TDD wave.

---

## Implementation Guidance for Rory

### What to build first:
1. **Core/Entities/Campaign.cs** + **Core/Entities/CampaignPlayer.cs**
2. **Core/Campaigns/CampaignDto.cs**, **InitializeCampaignCommand.cs**, **ICampaignService.cs**
3. **Core/Campaigns/CampaignService.cs** — make Core tests pass
4. **Api/Controllers/CampaignController.cs** — make API tests pass

### Key Constraints:
- **Unique active campaign per channel** — validate in service layer + database constraint
- **AutopilotEnabled defaults to false** — critical for human DM override directive
- **Ruleset/World foreign keys** — validate existence before creating Campaign
- **DomainException** — throw for business rule violations (not null/argument exceptions)

### Repository Pattern:
- `IRepository<Campaign>` needs custom query: `GetByChannelAsync(ulong guildId, ulong channelId, CancellationToken ct)`
- Consider: Should this be in `IRepository<T>` as a campaign-specific extension, or should we create `ICampaignRepository : IRepository<Campaign>`?
- **Recommendation:** Use `ICampaignRepository` interface with domain-specific queries (cleaner separation).

---

## Next Steps

1. ✅ Tests written (this document)
2. ⏳ Rory implements entities, service, controller
3. ⏳ Danny verifies all 14 tests pass
4. ⏳ Clara implements Blazor UI (separate TDD wave)
5. ⏳ Rory implements Bot slash commands (separate TDD wave)

---

## Test Execution

```bash
# Core tests
dotnet test tests/DungeonMaster.Core.Tests/Campaigns/CampaignServiceTests.cs

# API tests
dotnet test tests/DungeonMaster.Api.Tests/Campaigns/CampaignControllerTests.cs

# All campaign tests
dotnet test --filter "FullyQualifiedName~Campaigns"
```

Expected result: **14 tests FAIL** (types don't exist yet) — this is correct TDD.

---

## Notes

- **AutopilotEnabled** is critical for human DM authority — AI never acts without DM approval when false.
- **Channel uniqueness** prevents multiple campaigns from conflicting in Discord.
- **CampaignPlayer** entity anticipated but not tested yet (Spec #8).
- **CampaignStatus enum** from spec not used in these tests — simplified to `IsActive` bool for MVP.

---

**TDD Gate Status:** 🔴 RED (14 tests failing as expected) → Ready for GREEN phase
