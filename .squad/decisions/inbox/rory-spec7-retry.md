# Decision: Spec #7 Campaign Init EF Conversions

**Date:** 2026-04-07  
**Author:** Rory  
**Status:** Implemented  
**Related Issue:** #7

## Context
Campaign initialization introduces Discord snowflake identifiers (`ulong`) on `Campaign` and `CampaignPlayer`.

## Decision
- EF Core does not support `ulong` natively, so the Fluent API maps:
  - `Campaign.ChannelId` → `long`
  - `Campaign.GuildId` → `long`
  - `CampaignPlayer.DiscordUserId` → `long`
- Domain models keep `ulong` to match Discord IDs, but persistence uses `HasConversion<long>()`.

## Consequences
- Database columns are `bigint` while the domain remains `ulong`.
- Query logic and DTOs can continue using Discord snowflake types without casting at call sites.
