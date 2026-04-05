# Feature Spec: Dice Engine

| Field | Value |
|---|---|
| **Feature** | Dice Engine |
| **Issue** | [#16](https://github.com/becauseimclever/DungeonMaster/issues/16) |
| **Status** | Draft |
| **Author** | The Doctor |
| **Date** | 2026-04-06 |

---

## Overview

### What it does
Provides cryptographically-secure dice rolling with full transparency, auditability, and flexibility. Supports all standard D&D dice (d4–d100), roll expressions (e.g., `2d6+3`, advantage/disadvantage), and integrates with Discord slash commands, the AI DM (via AI Action System from Spec #15), and human DM overrides. Every roll is logged immutably and visible to all campaign participants.

### Why it's needed
D&D is fundamentally a dice game. Attacks, ability checks, saving throws, skill checks, loot generation, and random encounters all depend on dice rolls. The engine must be trustworthy (cryptographically random), transparent (all rolls logged), and integrated into every DM toolchain (Discord, AI narratives, Web UI). Human DM overrides must preserve audit trails without breaking the game's fairness.

### Out of scope
- Custom dice beyond d4, d6, d8, d10, d12, d20, d100 (extensible but not in scope for v1)
- Probability analysis or roll prediction
- Dice pool mechanics (keep/drop N dice) — only standard notation supported
- Batch roll history export (CSV, etc.)
- Client-side dice rolling (server-side only for auditability)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — dice roll history endpoints, override endpoints
- [x] `DungeonMaster.Web` — campaign roll history viewer, statistics dashboard
- [x] `DungeonMaster.Bot` — `/roll`, `/roll [expression]`, `/roll advantage|disadvantage`, `/dm roll`, `/dm override-roll` commands
- [x] `DungeonMaster.Core` — `IDiceService`, `DiceExpression`, `DiceRoll`, `DieType`, `RollMode`, expression parser
- [x] `DungeonMaster.Infrastructure` — `DiceRollLog` entity, `DiceRollRepository`, EF Core migration

### New interfaces in `DungeonMaster.Core`

- `IDiceService` — rolls dice, parses expressions
  - `Task<DiceRoll> RollAsync(DiceExpression expr, string rolledBy, Guid campaignId, CancellationToken ct)`
  - `Task<DiceRoll> RollAdvantageAsync(string rolledBy, Guid campaignId, CancellationToken ct)` — roll 2d20, keep higher
  - `Task<DiceRoll> RollDisadvantageAsync(string rolledBy, Guid campaignId, CancellationToken ct)` — roll 2d20, keep lower
  - `Task<Result<DiceExpression, string>> ParseExpressionAsync(string input, CancellationToken ct)` — parse `NdX±M` notation

### Data flow

```
Discord Command (/roll, /dm roll, /dm override-roll)
  → Bot CommandHandler
  → Core IDiceService.RollAsync() or ParseExpressionAsync()
  → Infrastructure DiceRollRepository.LogRollAsync()
  → PostgreSQL DiceRollLog table
  → response with [roll][details] posted to campaign channel

AI DM Narrative (Spec #15)
  → NarrativeResponse includes RollDiceAction
  → AI Action Dispatcher calls IDiceService.RollAsync()
  → Result feeds back into narrative context
  → Human DM approval gate (in Autopilot mode: roll auto-approved; Manual mode: human review)
  → Logged to DiceRollLog
```

### Integration points with existing systems

- **AI Action System (Spec #15):** New `RollDiceAction` action type added to `AiActionType` enum; dispatcher calls `IDiceService.Roll()`.
- **Campaign entity:** `DiceRollLog` has FK to `Campaign`.
- **Discord Bot:** Slash commands output roll details to campaign channel.
- **Web UI:** Campaign detail page includes roll history viewer and statistics.

---

## Domain Model

### Enums

```csharp
// In DungeonMaster.Core
public enum DieType
{
    D4 = 4,
    D6 = 6,
    D8 = 8,
    D10 = 10,
    D12 = 12,
    D20 = 20,
    D100 = 100
}

public enum RollMode
{
    Normal,
    Advantage,      // roll 2d20, take the higher
    Disadvantage    // roll 2d20, take the lower
}
```

### Value Objects

```csharp
// In DungeonMaster.Core
public record DiceExpression(
    int DiceCount,
    DieType DieType,
    int Modifier,
    RollMode Mode)
{
    public int TotalFaces => DiceCount * (int)DieType;
    public string Expression => Mode switch
    {
        RollMode.Normal => $"{DiceCount}d{(int)DieType}{(Modifier != 0 ? (Modifier > 0 ? $"+{Modifier}" : $"{Modifier}") : "")}",
        RollMode.Advantage => $"{DiceCount}d{(int)DieType}{(Modifier != 0 ? (Modifier > 0 ? $"+{Modifier}" : $"{Modifier}") : "")} (advantage)",
        RollMode.Disadvantage => $"{DiceCount}d{(int)DieType}{(Modifier != 0 ? (Modifier > 0 ? $"+{Modifier}" : $"{Modifier}") : "")} (disadvantage)",
        _ => throw new ArgumentOutOfRangeException()
    };
}

public record DiceRoll(
    Guid Id,
    DiceExpression Expression,
    IReadOnlyList<int> IndividualResults,  // [15, 8, 3] for 3d6
    int Total,                              // sum of individual results + modifier
    int Modifier,
    RollMode Mode,
    Guid CampaignId,
    string RolledBy,                        // Discord user ID or "ai-dm"
    DateTime RolledAtUtc)
{
    public int EffectiveTotal => Total + Modifier;
}
```

---

## Implementation

### IDiceService

```csharp
// In DungeonMaster.Core
public interface IDiceService
{
    /// <summary>
    /// Rolls according to a DiceExpression. Individual die values are preserved.
    /// </summary>
    Task<DiceRoll> RollAsync(
        DiceExpression expression,
        string rolledBy,            // Discord user ID or "ai-dm"
        Guid campaignId,
        CancellationToken ct = default);

    /// <summary>
    /// Convenience: rolls d20 with advantage (2d20, take higher).
    /// Equivalent to RollAsync(new DiceExpression(2, DieType.D20, 0, RollMode.Advantage), ...)
    /// but only returns the result for the rolled-by player (not exposed as separate action).
    /// </summary>
    Task<DiceRoll> RollAdvantageAsync(
        string rolledBy,
        Guid campaignId,
        CancellationToken ct = default);

    /// <summary>
    /// Convenience: rolls d20 with disadvantage (2d20, take lower).
    /// </summary>
    Task<DiceRoll> RollDisadvantageAsync(
        string rolledBy,
        Guid campaignId,
        CancellationToken ct = default);

    /// <summary>
    /// Parses a roll expression string (e.g., "2d6+3", "1d20", "4d8-2").
    /// Returns error if expression is invalid.
    /// </summary>
    Result<DiceExpression, string> ParseExpression(string input);
}
```

### DiceService Implementation

- Uses `System.Security.Cryptography.RandomNumberGenerator` (not `System.Random`)
- Regex-based expression parser: `^(\d+)d(\d+)([\+\-]\d+)?$` (e.g., `3d6+2`)
- No exceptions for invalid input — returns `Result<DiceExpression, string>`
- All rolls delegated to `IDiceRollRepository.LogRollAsync()`

**Key invariants:**
- `DiceCount >= 1 && DiceCount <= 100`
- `DieType` is one of the seven defined types
- `Modifier` can be negative or positive
- Individual die values are always recorded (never just totals)
- Advantage/Disadvantage mode: internally rolls 2d20 and applies the rule; `Expression` property shows which die was actually used in total

---

## Persistence

### DiceRollLog Entity

```csharp
// In DungeonMaster.Infrastructure
public class DiceRollLog
{
    public Guid Id { get; set; }
    
    // Foreign keys
    public Guid CampaignId { get; set; }
    public Campaign Campaign { get; set; }
    
    // Roll details
    public string ExpressionString { get; set; }        // e.g., "2d6+3"
    public int DiceCount { get; set; }
    public int DieSize { get; set; }                    // 4, 6, 8, 10, 12, 20, 100
    public int Modifier { get; set; }
    public int RollModeValue { get; set; }              // 0=Normal, 1=Advantage, 2=Disadvantage
    
    // Results
    public string IndividualResultsJson { get; set; }   // JSON array: [15, 8]
    public int Total { get; set; }                      // sum of individual results
    public int EffectiveTotal { get; set; }             // Total + Modifier
    
    // Metadata
    public string RolledBy { get; set; }                // Discord user ID or "ai-dm"
    public DateTime RolledAtUtc { get; set; }
    
    // Override (if human DM overrode this result)
    public int? OverrideValue { get; set; }             // the overridden total
    public string? OverrideReason { get; set; }         // why it was overridden
    public DateTime? OverriddenAtUtc { get; set; }
}
```

**Immutability:** Rolls are never updated after creation. Overrides are logged as additional fields on the same row, not as separate records, to keep the audit trail atomic.

**Indexes:**
- `(CampaignId, RolledAtUtc DESC)` — campaign roll history
- `(CampaignId, RolledBy)` — player statistics
- `(RolledAtUtc DESC)` — global roll audit log

### IDiceRollRepository

```csharp
// In DungeonMaster.Core (interface), Infrastructure (implementation)
public interface IDiceRollRepository
{
    Task<DiceRollLog> LogRollAsync(DiceRoll roll, CancellationToken ct);
    Task<IReadOnlyList<DiceRollLog>> GetCampaignRollsAsync(Guid campaignId, int skip, int take, CancellationToken ct);
    Task<IReadOnlyList<DiceRollLog>> GetPlayerRollsAsync(Guid campaignId, string rolledBy, CancellationToken ct);
    Task UpdateOverrideAsync(Guid rollId, int overrideValue, string reason, CancellationToken ct);
    Task<DiceRollLog?> GetByIdAsync(Guid rollId, CancellationToken ct);
}
```

---

## Discord Integration

### Slash Commands

#### `/roll [expression]`
- **Usage:** `/roll 1d20+5`, `/roll 2d6`, `/roll d20` (shorthand for `1d20`)
- **Behavior:** Player rolls; result posted to campaign channel with formatting
- **Format:** `Rolled **2d6+3**: [5][3] +3 = **11**`
- **Permissions:** Any campaign participant

#### `/roll advantage`
- **Usage:** `/roll advantage`
- **Behavior:** Rolls 2d20, takes the higher; formatted as above
- **Format:** `Rolled 2d20 (advantage): [19][14] → **19**`

#### `/roll disadvantage`
- **Usage:** `/roll disadvantage`
- **Behavior:** Rolls 2d20, takes the lower
- **Format:** `Rolled 2d20 (disadvantage): [8][15] → **8**`

#### `/dm roll [expression] for [player]`
- **Usage:** `/dm roll 2d6+1 for @Alice`
- **Behavior:** DM rolls on behalf of a player; credited to player in audit log
- **Permissions:** DM only

#### `/dm override-roll [roll-id] [new-value] [reason]`
- **Usage:** `/dm override-roll 550e8400-e29b-41d4-a716-446655440000 15 "Player rerolled per house rules"`
- **Behavior:** Overrides a previous roll; original roll preserved in audit log with reason and timestamp
- **Permissions:** DM only
- **Response:** Shows original roll, override value, and reason

### Output Formatting

All rolls posted to the campaign's Discord channel:
- Expression (with mode if advantage/disadvantage)
- Individual die brackets: `[15][8][12]`
- Modifier applied: `+3` or `-1`
- **Bold total:** `**35**`
- Timestamp and rolled-by name

---

## AI DM Integration

### RollDiceAction (Addition to Spec #15)

```csharp
// In DungeonMaster.Core (added to AiActionType enum and action records)
public enum AiActionType
{
    GiveItem,
    RemoveItem,
    RevealLocation,
    LockLocation,
    TriggerEncounter,
    UpdateCharacterStat,
    AwardExperience,
    CreateNarrativeFlag,
    RollDice               // NEW
}

public record RollDiceAction(
    string Expression,
    string Reason,          // e.g., "random encounter check", "loot table roll"
    Guid? AffectedCharacterId = null)  // optional: if this roll affects a specific player
    : IAiAction;
```

### Dispatcher Behavior

- **Autopilot mode:** Dispatcher calls `IDiceService.RollAsync()` immediately; result feeds back into narrative context
- **Manual mode:** Human DM sees the proposed action with the expression; approval/rejection gate before execution
- **Result type:** `ActionResult` includes the `DiceRoll` details (individual results, total)

### Narrative Integration

AI DM can propose: *"I'm rolling for a random encounter check (1d20+2). The party enters a new area."* The dispatcher rolls, returns result, and narrative continues: *"You rolled 18—a young dragon appears!"*

---

## Human DM Overrides

### `/dm override-roll` Command

```
/dm override-roll {roll-id} {new-value} {reason}
```

- **Reason examples:**
  - "House rule: always round up"
  - "Player re-rolled with permission"
  - "System roll, correcting for balance"

### Audit Trail

The override is logged on the same `DiceRollLog` row (not a separate record):
- `OverrideValue` — the new total
- `OverrideReason` — why it was overridden
- `OverriddenAtUtc` — when the override occurred
- Original roll fields remain untouched

### Gameplay Semantics

- **Authoritative total:** If overridden, use `OverrideValue` in all game mechanics
- **Auditability:** Original roll always visible in roll history; override reason and timestamp also visible
- **No cascading:** Override doesn't affect other rolls or retroactive game state

---

## Management UI

### Campaign Detail Page — Dice Roll History

**Location:** Campaign page → "Roll History" tab

**Columns:**
- Timestamp
- Rolled by (player name or "AI DM")
- Expression
- Individual results `[15][8][12]`
- Total
- Override status (if any)

**Filters:**
- Date range (from/to)
- Rolled by (player name or "AI DM")
- Die type (d20, d6, etc.)
- Exclude overrides / Show only overrides

**Statistics Card:**
- Total rolls (all time, this campaign)
- Rolls per player (sortable)
- Average d20 roll per player (fun stat, not gameplay-affecting)
- Luck index (very high or very low average — just for flavor)

### Override History

**Location:** Campaign page → "Override Log" tab

**Columns:**
- Timestamp
- Roll ID / Expression
- Original total
- Override value
- Reason
- DM name

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a valid expression `"2d6+3"`  
   **When** `ParseExpression("2d6+3")` is called  
   **Then** returns `Result.Ok(DiceExpression(2, D6, 3, Normal))`

2. **Given** a `DiceExpression(3, D6, 0, Normal)`  
   **When** `RollAsync()` is called  
   **Then** `DiceRoll` contains three integers in `IndividualResults`, each between 1–6, and `Total` is their sum

3. **Given** a campaign and a player  
   **When** player calls `/roll 1d20+5`  
   **Then** roll is logged to `DiceRollLog` with correct expression, individual results, and effective total

4. **Given** an advantage mode expression  
   **When** `RollAdvantageAsync()` is called  
   **Then** internally rolls 2d20, returns the higher value

5. **Given** a disadvantage mode expression  
   **When** `RollDisadvantageAsync()` is called  
   **Then** internally rolls 2d20, returns the lower value

6. **Given** a logged roll and an override command  
   **When** `/dm override-roll {id} 20 "reason"` is called  
   **Then** `DiceRollLog.OverrideValue`, `OverrideReason`, and `OverriddenAtUtc` are set; original roll fields unchanged

7. **Given** a `RollDiceAction` in a `NarrativeResponse`  
   **When** dispatcher executes the action  
   **Then** `IDiceService.RollAsync()` is called and result is included in `ActionResult`

### Edge cases

1. **Given** an expression with a negative modifier `"1d20-5"`  
   **When** parsed and rolled  
   **Then** effective total can be zero or negative (no clamping to 1)

2. **Given** a dice count of 0 or >100  
   **When** parsed  
   **Then** returns error result

3. **Given** a die type that doesn't exist (e.g., `"1d13"`)  
   **When** parsed  
   **Then** returns error result

4. **Given** a roll with a very large modifier `"1d20+1000"`  
   **When** rolled  
   **Then** effective total correctly computed (no overflow)

5. **Given** 100 consecutive rolls of `1d20`  
   **When** statistics are computed  
   **Then** distribution roughly uniform (randomness test; may use entropy check)

### Error / failure cases

1. **Given** a malformed expression `"2d6+3+1"` or `"2d6 +3"` or `"foo"`  
   **When** parsed  
   **Then** returns error string describing the problem

2. **Given** a player trying to override a roll  
   **When** they call `/dm override-roll`  
   **Then** command fails (permissions)

3. **Given** a non-existent roll ID for override  
   **When** override is attempted  
   **Then** returns 404 or error

4. **Given** `RandomNumberGenerator` throwing an exception  
   **When** roll is attempted  
   **Then** exception is propagated (catastrophic failure; not masked)

---

## Acceptance Criteria

### Functional
- [ ] Expression parser accepts `NdX±M` notation (regex-based, no exceptions)
- [ ] All seven die types (d4, d6, d8, d10, d12, d20, d100) roll correctly
- [ ] Advantage/Disadvantage modes roll 2d20 and select correctly
- [ ] Individual die results always preserved (not just total)
- [ ] `DiceRollLog` entity immutable after creation
- [ ] Overrides logged with original roll intact
- [ ] `/roll` slash command works (shorthand and full expressions)
- [ ] `/roll advantage|disadvantage` shortcuts work
- [ ] `/dm roll` and `/dm override-roll` work with proper permissions
- [ ] Discord output format shows `[die][die]...` and **bold total**
- [ ] `RollDiceAction` integrates with AI Action Dispatcher (Spec #15)
- [ ] Campaign roll history page filters and displays correctly
- [ ] Roll statistics (per player, average d20, luck index) computed correctly

### Non-functional
- [ ] Cryptographic randomness: uses `System.Security.Cryptography.RandomNumberGenerator`
- [ ] Performance: roll completes <100 ms (including DB log)
- [ ] Security: `/dm` commands require DM role (Discord permission check)
- [ ] Auditability: every roll logged with timestamp, expression, and rolled-by name
- [ ] Scalability: indexes on `(CampaignId, RolledAtUtc)` and `(CampaignId, RolledBy)`

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec ✓ | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | Build API endpoints (history, override), integrate Discord commands | Danny's tests |
| Clara | Build campaign roll history page, statistics dashboard | Rory's API |
| Missy | AI DM integration (RollDiceAction in narrative context) | Rory's API |
| River | EF Core migration (`DiceRollLog` table, indexes), deployment notes | — |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (strings, URLs, config)
- [ ] SOLID principles respected — `IDiceService` interface clean, expression parser returns `Result`, no leaky abstractions
- [ ] `System.Security.Cryptography.RandomNumberGenerator` used (not `System.Random`)
- [ ] New interfaces defined in `DungeonMaster.Core`
- [ ] EF Core migration created and tested
- [ ] GitHub issue closed and linked to merged PR
- [ ] Discord slash commands tested manually
- [ ] Roll history page tested manually

---

## Deployment Notes *(River)*

### New environment variables
None — RandomNumberGenerator is a pure .NET class, no seeding required.

### Database migration
**Migration name:** `AddDiceRollLogTable`

```sql
CREATE TABLE "DiceRollLog" (
    "Id" uuid NOT NULL PRIMARY KEY,
    "CampaignId" uuid NOT NULL,
    "ExpressionString" varchar(100) NOT NULL,
    "DiceCount" int NOT NULL,
    "DieSize" int NOT NULL,
    "Modifier" int NOT NULL,
    "RollModeValue" int NOT NULL,
    "IndividualResultsJson" jsonb NOT NULL,
    "Total" int NOT NULL,
    "EffectiveTotal" int NOT NULL,
    "RolledBy" varchar(100) NOT NULL,
    "RolledAtUtc" timestamp NOT NULL,
    "OverrideValue" int,
    "OverrideReason" varchar(500),
    "OverriddenAtUtc" timestamp,
    CONSTRAINT "FK_DiceRollLog_Campaign_CampaignId" FOREIGN KEY ("CampaignId")
        REFERENCES "Campaign" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_DiceRollLog_CampaignId_RolledAtUtc"
    ON "DiceRollLog" ("CampaignId", "RolledAtUtc" DESC);

CREATE INDEX "IX_DiceRollLog_CampaignId_RolledBy"
    ON "DiceRollLog" ("CampaignId", "RolledBy");

CREATE INDEX "IX_DiceRollLog_RolledAtUtc"
    ON "DiceRollLog" ("RolledAtUtc" DESC);
```

### No breaking changes
- No changes to existing tables
- Schema is append-only (new rows only)

### Rollback strategy
If rolled back: all `DiceRollLog` rows lost (acceptable — this is a new feature, not data migration)
