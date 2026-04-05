# TDD Kickoff: Spec #8 Player Enrollment

**Author:** Danny  
**Date:** 2026-04-08  
**Status:** TDD Complete — Ready for Implementation

---

## Tests Created

### Core.Tests: PlayerEnrollmentServiceTests.cs (8 tests)

1. **EnrollPlayerAsync_ValidDiscordUser_AddsCampaignPlayer**
2. **EnrollPlayerAsync_AlreadyEnrolled_ThrowsDomainException**
3. **EnrollPlayerAsync_CampaignFull_ThrowsDomainException**
4. **EnrollPlayerAsync_InactiveCampaign_ThrowsDomainException**
5. **RemovePlayerAsync_EnrolledPlayer_SetsIsActiveFalse**
6. **RemovePlayerAsync_NotEnrolled_ThrowsDomainException**
7. **GetPlayersAsync_ActiveCampaign_ReturnsActivePlayers**
8. **GetPlayersAsync_IncludeInactive_ReturnsAll**

### Api.Tests: PlayerEnrollmentControllerTests.cs (5 tests)

1. **EnrollPlayer_DungeonMasterRole_Returns201**
2. **EnrollPlayer_PlayerRole_Returns403** (auth policy placeholder)
3. **EnrollPlayer_CampaignFull_Returns409**
4. **RemovePlayer_DungeonMasterRole_Returns204**
5. **GetPlayers_PlayerRole_Returns200WithList**

---

## Decisions

- **Max players per campaign: 6** — enrollment rejects invites beyond 6 (standard party size).

---

## Next Steps

1. Rory implements campaign player enrollment service + controller
2. Danny re-enables tests and verifies green

---

**TDD Gate Status:** 🔴 RED (13 tests failing as expected) → Ready for GREEN phase
