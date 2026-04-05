### Danny TDD Kickoff — Spec #11 EF Core Infrastructure

Tests written and failing (compile errors — types don't exist).
Rory is clear to implement spec #11.

Key types needed:
- `DungeonMaster.Core.Repositories.IRepository<T>`
- `DungeonMaster.Core.Entities.CharacterClass`, `CharacterRace` (plus other entities from spec)
- `DungeonMaster.Infrastructure.Data.DungeonMasterDbContext`
- `DungeonMaster.Infrastructure.Repositories.EfRepository<T>`
- `DungeonMaster.Infrastructure.Extensions.ServiceCollectionExtensions` (`AddInfrastructure`)

Test files: `tests/DungeonMaster.Infrastructure.Tests/Repositories/`

Test count: **15 test cases** across 3 files
- `EfRepositoryTests.cs` — 6 tests (CRUD + GetAll)
- `DbContextTests.cs` — 6 tests (timestamps, GuidId, seed data)
- `InfrastructureRegistrationTests.cs` — 3 tests (DI registration + missing DATABASE_URL)

Packages added to test project:
- `Microsoft.EntityFrameworkCore.Sqlite` 10.0.5
- `Microsoft.Extensions.Configuration` 10.0.5
- `Microsoft.Extensions.DependencyInjection` 10.0.5

Build status: **10 compile errors** (all expected — types do not exist yet).
