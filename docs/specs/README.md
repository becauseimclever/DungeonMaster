# Feature Specs

## Spec-first workflow

1. **Write the spec** — copy `TEMPLATE.md`, name it `{issue-number}-{feature-slug}.md` (e.g., `42-campaign-management.md`).
2. **Fill in all sections** relevant to the feature. At minimum: Overview, Architecture Notes, Test Scenarios, and Acceptance Criteria.
3. **The Doctor approves** — no implementation begins until the spec is approved.
4. **Danny writes failing tests** — from the _Test Scenarios_ section, before any implementation code is written. This is the TDD gate.
5. **Agents implement** — following the Agent Work Breakdown table in the spec.
6. **Definition of Done** — all checkboxes must be ticked before the PR merges.

## Filename convention

```
{issue-number}-{feature-slug}.md
```

Examples:
- `42-campaign-management.md`
- `17-room-description-ai.md`
- `5-discord-slash-commands.md`

## Approval

All specs are approved by **The Doctor** before implementation begins. A spec with status `Draft` is not actionable.

## TDD connection

The **Test Scenarios** section is the TDD gate. Danny reads it and writes failing xUnit / bUnit tests _before_ any production code is written. A spec is not approved until Test Scenarios are complete and unambiguous.

## Creating a GitHub issue

Once a spec is approved:

1. Open a new GitHub issue titled: `[Feature] {Feature Name}`.
2. In the body, link to the spec file: `Spec: docs/specs/{issue-number}-{feature-slug}.md`.
3. The issue number becomes part of the spec filename — rename if needed.
4. Assign the issue to the relevant agent(s) per the Agent Work Breakdown table.
