# ADR: Character Options Architecture — Constrained Selection with Managed Reference Data

**Date:** 2025-01-21  
**Author:** The Doctor  
**Status:** Draft (pending spec #9 approval)

---

## Summary

Character sheet creation now uses constrained selection lists instead of free-text input. Players choose from pre-defined options for class and race stored as managed reference data in the database. The Human DM controls what options are available via the management UI. The system ships with placeholder seed data and will be populated with full D&D 5e SRD data later.

---

## Context

**User Directive (Fortinbra):**
> Character sheet creation must use constrained selection lists. Players choose from pre-defined options for class, race, spells, and other character-building choices. Free-text is NOT permitted for these fields.
> - Character options stored as managed reference data in the database
> - The Human DM controls what options are available (add/edit/enable/disable)
> - Ship with placeholder seed data (e.g., Fighter/Wizard/Rogue for class, Human/Elf/Dwarf for race)
> - Real D&D 5e SRD data populated later by the Human DM via the management UI
> - The `IsAvailable` flag pattern (from spec #6 Item Catalog) applies
> - Discord modals must use SelectMenuComponent for constrained fields, not TextInputComponent

**Problem:**
The original spec #9 design used free-text fields (`Race: string`, `Class: string`) on the `CharacterSheet` entity. This creates several issues:
1. **No validation**: Players could enter invalid or nonsensical values ("Pirate", "Jedi", "SuperWizard")
2. **No DM control**: No way for DM to gate which classes/races are available
3. **Inconsistency**: Different spellings/capitalization ("elf" vs "Elf" vs "ELF")
4. **No metadata**: No place to store class hit die, race traits, descriptions
5. **Poor AI context**: Ollama receives inconsistent free-text instead of structured data

**Constraints:**
- Discord API limitation: `SelectMenuComponent` cannot appear inside modals (only `TextInputComponent` allowed in modals)
- Discord `SelectMenuComponent` has a 25-option limit
- Must follow the `IsAvailable` pattern from spec #6 (Item Catalog)
- Must ship with minimal placeholder seed data (full SRD data is future work)

---

## Decisions

### 1. CharacterClass and CharacterRace Placement — Option B: Standalone Reference Data in Core Domain

**Decision:** CharacterClass and CharacterRace are standalone reference data entities in the Core domain, independent of rulesets.

**Options Considered:**

**Option A: Part of spec #5 (Ruleset Management)**
- Classes/races are ruleset-dependent entities
- Makes sense if different rulesets have completely different class lists (e.g., D&D 5e vs Pathfinder vs homebrew system)
- **Rejected:** Over-engineered for current requirements. D&D 5e SRD is the only ruleset planned. Adding ruleset dependency complicates the data model unnecessarily and creates tight coupling.

**Option B: Standalone reference data in Core domain** ✅ **CHOSEN**
- Classes/races are independent reference data managed via their own CRUD APIs
- Can be filtered by active ruleset in future if needed, but not tightly coupled
- Simpler queries: `SELECT * FROM CharacterClasses WHERE IsAvailable = true`
- Easier to manage: DM has dedicated UI for character options
- **Pros:**
  - Clean separation of concerns (character options vs ruleset mechanics)
  - Easier to understand and maintain
  - Supports current requirements without over-engineering
  - Aligns with SOLID (Single Responsibility Principle — character options are distinct from ruleset rules)
- **Cons:**
  - If future specs require ruleset-specific class lists, we'll need migration (acceptable risk — current requirements don't justify the complexity)

**Option C: Part of spec #9 itself (Character Sheet Setup)**
- Classes/races defined in the same spec that uses them
- **Rejected:** Violates separation of concerns. Character sheet setup consumes character options; it should not own them. Future specs (character progression, multi-classing) will also need these entities.

**Rationale for Option B:**
- **YAGNI (You Aren't Gonna Need It):** Ruleset-dependent classes are not a current requirement. Don't build for hypothetical future needs.
- **SRP (Single Responsibility Principle):** Character options management is a distinct responsibility from character sheet creation.
- **Open/Closed Principle:** If ruleset-specific classes are needed later, we can add a `RulesetId` FK without breaking existing code (migration is straightforward).
- **Pragmatic SOLID:** Avoid over-architecting. The simplest solution that meets requirements is best.

---

### 2. Discord SelectMenuComponent Outside Modals Constraint

**Decision:** Character creation flow is split into 3 steps to work within Discord API constraints.

**Discord API Constraint:**
- Modals only support `TextInputComponent` (text fields)
- `SelectMenuComponent` (dropdowns) cannot appear inside modals
- `SelectMenuComponent` must be sent as message components (separate from modals)

**Resulting Flow:**
1. **Step 1 Modal:** Name (text), Background (text) — 2 text input fields
2. **Step 2 Message Components:** Class (SelectMenuComponent), Race (SelectMenuComponent) — sent as message after Step 1 modal submission
3. **Step 3 Modal:** STR, DEX, CON, INT, WIS, CHA (6 integer text inputs)

**Implementation Notes:**
- Bot stores intermediate state between steps (in-memory cache, 5-minute expiration recommended)
- Step 2 select menus are populated dynamically from `GET /api/character-options/classes?available=true` and `GET /api/character-options/races?available=true`
- If available options exceed 25 (Discord SelectMenu limit), truncate alphabetically and log warning

**Consequences:**
- Players cannot abandon Step 1 and pick up later (5-minute timeout)
- More complex bot code (3-step flow instead of 2-step)
- Better UX than free-text (constrained selections prevent errors)

**Alternatives Considered:**
- Single modal with comma-separated input for class/race: Rejected (error-prone, bad UX)
- Skip modals entirely, use message components only: Rejected (modals are better UX for text input)

---

### 3. IsAvailable Flag Pattern Applied to Character Reference Data

**Decision:** CharacterClass and CharacterRace entities include `IsAvailable` boolean field (default true).

**Pattern:** Same as spec #6 Item Catalog — `IsAvailable` gates what players can select without requiring deletion.

**Behavior:**
- DM toggles `IsAvailable` via management UI
- `GET /api/character-options/classes?available=true` returns only `IsAvailable=true` classes
- Discord bot populates SelectMenuComponent with `IsAvailable=true` options only
- Management UI shows all classes/races (DM can edit unavailable ones)
- Character sheet creation validates: `CharacterClassId` and `CharacterRaceId` must reference entities where `IsAvailable=true`

**Why:**
- DM can gate experimental or unbalanced classes without deleting them
- DM can disable classes temporarily (e.g., "Warlock unavailable until I finish designing patron rules")
- Soft-delete pattern — no data loss
- Consistent with Item Catalog pattern (spec #6)

---

### 4. Seed Data Strategy — Minimal Placeholder Data

**Decision:** Ship with minimal placeholder seed data. Full D&D 5e SRD data is populated later by Human DM.

**Seed Data:**
- **CharacterClasses** (5 entries, all `IsAvailable=true`):
  - Fighter (HitDie: 10, Description: "A master of weapons and armor.")
  - Wizard (HitDie: 6, Description: "A scholarly magic-user.")
  - Rogue (HitDie: 8, Description: "A skilled trickster and scout.")
  - Cleric (HitDie: 8, Description: "A divine spellcaster and healer.")
  - Ranger (HitDie: 10, Description: "A wilderness explorer and tracker.")

- **CharacterRaces** (5 entries, all `IsAvailable=true`):
  - Human (Description: "Versatile and adaptable.")
  - Elf (Description: "Graceful and long-lived.")
  - Dwarf (Description: "Sturdy and resilient.")
  - Halfling (Description: "Small and lucky.")
  - Half-Orc (Description: "Strong and fierce.")

**Why Minimal Data:**
- Reduces initial migration complexity
- Avoids copyright issues (full SRD data is voluminous and requires careful attribution)
- Placeholder data is sufficient for early testing and development
- DM can populate full SRD data via management UI at their own pace

**Future Work:**
- Provide optional SRD data import script (JSON file with all D&D 5e SRD classes/races)
- Document SRD data source and OGL attribution requirements

---

### 5. Available Spells — Reference Item Catalog (Spec #6)

**Decision:** Character spells are selected from the Item Catalog where `Discriminator='Spell'` and `IsAvailable=true`.

**Implementation (This Spec):**
- CharacterSheet entity stores `KnownSpells` as JSON array of spell names (text array)
- Migration to FK references (`CharacterSheetSpells` join table) is **future work** (deferred to future inventory/spell management spec)

**Why Deferred:**
- Spell selection UI is complex (filter by class, level, school, ritual, concentration)
- Current spec focuses on character sheet foundation (ability scores, HP, AC, proficiencies)
- Storing spell names as text array is sufficient for MVP (Ollama reads spell names, Item Catalog provides spell details)
- Future spec will add `CharacterSheetSpells` join table with FK to `CatalogItems.Id` (Spell type)

**Consequence:**
- No referential integrity for spells in this spec (spell names are free-text within `KnownSpells` JSON array)
- Future migration will validate spell names against Item Catalog and create FK relationships

---

## Consequences

### Positive
- **Data integrity:** Players cannot enter invalid class/race values
- **DM control:** Human DM gates what classes/races are available via `IsAvailable` toggle
- **Consistency:** All characters use same spellings/capitalization for class/race
- **Better AI context:** Ollama receives structured class/race data (hit die, descriptions, traits)
- **Extensibility:** Easy to add new classes/races via management UI
- **Reusability:** CharacterClass/Race entities are reusable across future specs (multiclassing, character progression)

### Negative
- **More complexity:** 3 new tables (`CharacterClasses`, `CharacterRaces`, FK columns on `CharacterSheets`)
- **Migration risk:** Existing character sheets (if any) will need backfill migration (mitigated: this is a new feature, no existing data)
- **Discord UX:** 3-step flow instead of 2-step (mitigated: constrained selection prevents errors)

### Risks
- **Discord 25-option limit:** If DM enables >25 classes, Discord SelectMenu truncates list (mitigation: log warning, truncate alphabetically)
- **Ruleset dependency in future:** If future specs require ruleset-specific classes, we'll need migration to add `RulesetId` FK (acceptable risk — simple migration)

---

## Implementation Notes

### Database Migrations (Order Matters)
1. `AddCharacterClassesTable` — creates `CharacterClasses` table with seed data (5 classes)
2. `AddCharacterRacesTable` — creates `CharacterRaces` table with seed data (5 races)
3. `AddCharacterSheetsTable` — creates `CharacterSheets` table with FKs to CharacterClasses and CharacterRaces

**FK Constraints:**
- `CharacterSheets.CharacterClassId` → `CharacterClasses.Id` (ON DELETE RESTRICT)
- `CharacterSheets.CharacterRaceId` → `CharacterRaces.Id` (ON DELETE RESTRICT)

**Unique Constraints:**
- `CharacterClasses.Name` (unique)
- `CharacterRaces.Name` (unique)
- `CharacterSheets.PlayerCharacterId` (unique, one-to-one relationship)

### API Endpoints (New)
- `GET /api/character-options/classes` — list all classes (query param `?available=true` for filtering)
- `POST /api/character-options/classes` — create class (DM only)
- `PUT /api/character-options/classes/{id}` — update class (DM only, including IsAvailable toggle)
- `DELETE /api/character-options/classes/{id}` — delete class (DM only, fails if referenced by character sheets)
- Same pattern for `/api/character-options/races`

### Discord Bot Changes
- `/character create` flow split into 3 steps (modal → message with SelectMenuComponents → modal)
- Bot caches intermediate state (Name, Background) from Step 1 (5-minute TTL)
- Step 2: Bot fetches available classes/races from API, populates SelectMenuComponents
- Step 3: Bot submits CharacterSheet with `CharacterClassId` and `CharacterRaceId` (not free-text)
- Validation: Ensure selected class/race IDs exist and `IsAvailable=true`

### Management UI Changes
- Add "Character Options" section to left nav (under "Campaign Management" or "Configuration")
- `CharacterClassList` page: list all classes, search, IsAvailable toggle column, Create/Edit/Delete buttons
- `CharacterClassDetail` page: form with Name, Description, HitDie, IsAvailable toggle
- Same pattern for `CharacterRaceList` and `CharacterRaceDetail`
- `CharacterSheetEditor` modal: Class and Race fields change from text inputs to dropdowns (populated from API)

### Test Scenarios (Key Tests)
- **IsAvailable gating:** Create character sheet with unavailable class → fails with 400 Bad Request
- **Discord SelectMenu population:** Mock API returns 3 classes (Fighter, Wizard, Rogue) → Discord SelectMenu has 3 options
- **Discord 25-option limit:** Mock API returns 30 classes → Discord SelectMenu truncates to 25 + warning logged
- **Duplicate class name:** POST class with name "Fighter" (already exists) → fails with 409 Conflict
- **Delete referenced class:** DELETE class "Fighter" (referenced by character sheet) → fails with 409 Conflict
- **Seed data verification:** Migration applied → `SELECT COUNT(*) FROM CharacterClasses` returns 5

---

## Related Documents
- **Spec #9:** Character Sheet Setup (revised)
- **Spec #6:** Item Catalog (IsAvailable pattern source)
- **Spec #5:** Ruleset Management (potential future integration for ruleset-specific classes)
- **User Directive:** `.squad/decisions.md` — Human DM override authority applies (DM can always override player selections)

---

## Approval Status
**Draft** — pending spec #9 approval by The Doctor

Once approved, this ADR will move from `.squad/decisions/inbox/` to `.squad/decisions/` and be summarized in `.squad/decisions.md`.
