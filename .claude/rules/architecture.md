## System overview

```
League websites ──(Scraper)──► data/raw/*.json ──(Importer)──► Postgres ◄──(EF Core)── DataApi ──► API clients
                                                                  ▲
                               AppHost (Aspire) starts Postgres and the DataApi; Scraper and Importer on demand
```

The Scraper and the Importer share nothing but the raw JSON files and the position names in `Shared`, and only the Importer and the DataApi know the database.

### Solution map

| Project | Role |
|---|---|
| `FantasyVolleyballLeague.VolleyballData` | The volleyball **data model**: the domain (`Domain/`), the EF Core `FantasyVolleyballLeagueDbContext` and the migrations (Postgres) in `Database/`. Shared by the DataApi and the Importer (`InternalsVisibleTo`). |
| `FantasyVolleyballLeague.DataApi` | Public read-only ASP.NET Core minimal API for third parties (vertical slices, URL versioning). Applies migrations on startup in Development. |
| `FantasyVolleyballLeague.Scraper` | Playwright + HtmlAgilityPack **scraper** CLI. Source-independent processors (`DataProcessors/`), shared raw models (`Models/`) and per-source scrapers (`Sources/`). Writes raw JSON to `data/raw`. |
| `FantasyVolleyballLeague.Importer` | **Importer** console app. Reads `data/raw`, upserts into Postgres using the VolleyballData DbContext (`InternalsVisibleTo`). |
| `FantasyVolleyballLeague.AppHost` | Aspire: Postgres container, DataApi (healthy once migrations are applied), and explicit-start resources started from the dashboard: `scraper-matches` (current season matches and awards), `scraper-rosters` (current season rosters) and `importer` (waits for the DataApi). Historical backfills run from the Scraper CLI. |
| `FantasyVolleyballLeague.ServiceDefaults` | Aspire service defaults (OpenTelemetry, health checks). |
| `FantasyVolleyballLeague.Shared` | Small dependency-free types and constants shared by the AppHost, the DataApi, the Importer, the Scraper, `VolleyballData` and the tests: `Constants/` (`PhaseNames`, `PositionNames`, `AwardCodes`: the values in the raw JSON and in the database), `Persistence/` (`DatabaseResource`: database name and the pinned Postgres image), `Types/` (`Entity`, `EntityId`) and `Text/` (`NameNormalizer`). No packages. |

Project references:
- `DataApi` → `VolleyballData`, `Shared`, `ServiceDefaults`.
- `Importer` → `VolleyballData`, `Shared`.
- `AppHost` → `Shared`. It starts `DataApi`, `Scraper` and `Importer` by project path (`AddDotnetProject`), without a reference.
- `Scraper` → `Shared`; it references no other project.
- `VolleyballData` → `Shared`; it references no web project.

## Backend

### Project structure

The backend is split by product area, not by technical layer. Do not add Domain/Infrastructure class libraries.

- `FantasyVolleyballLeague.VolleyballData`: the volleyball data model shared by every consumer
  (the DataApi, the Importer and a future Fantasy game). It depends on no web project.

      src/FantasyVolleyballLeague.VolleyballData/
      ├── Domain/          # Entity classes
      └── Database/        # DbContext, EF configurations, DI wiring, migrations

- `FantasyVolleyballLeague.DataApi`: the public, read-only, versioned API for third parties.

      src/FantasyVolleyballLeague.DataApi/
      ├── Common/          # Shared plumbing (endpoint scanning, versioning, base types)
      │   └── Extensions/  # Static extensions unrelated to the API (for example DateOnly)
      ├── Features/        # Vertical slices — one folder per feature
      └── Infrastructure/  # DI wiring

- `FantasyVolleyballLeague.Shared`: a small library of public, dependency-free building blocks used by several projects,
  one folder per kind: `Constants/` (`PhaseNames`, `PositionNames`, `AwardCodes`), `Persistence/` (`DatabaseResource`), `Types/`
  (`Entity`, `EntityId`) and `Text/` (`NameNormalizer`). Pure code only: no NuGet packages and no reference to another
  project, so the Importer and the AppHost do not pull in ASP.NET Core (the reason it is not part of `ServiceDefaults`).
  Something belongs here only when two projects need it; code used by one project stays in that project. Its namespaces
  contain `Shared`, a Visual Basic keyword, so CA1716 is switched off in `Shared` and `Shared.UnitTests` (the solution is C# only).
- A future Fantasy game gets its own projects (domain and API) that reference `VolleyballData`.
  Never reference `DataApi` from another project.
- `VolleyballData` types are `internal` and exposed through `InternalsVisibleTo`
  (DataApi, Importer, ArchitectureTests, DataApi.UnitTests, DataApi.IntegrationTests). EF commands: `--project src/FantasyVolleyballLeague.VolleyballData
  --startup-project src/FantasyVolleyballLeague.DataApi`.

### Namespaces

Root namespaces: `FantasyVolleyballLeague.DataApi` and `FantasyVolleyballLeague.VolleyballData`.
Follow folder structure: `FantasyVolleyballLeague.DataApi.Features.Rosters.GetRosters`,
`FantasyVolleyballLeague.VolleyballData.Domain`, etc.

### Dependency injection

Use explicit constructor injection with `private readonly` fields. Do not use primary constructors.

Every injected collaborator is an interface, registered in DI, with the interface next to its implementation: handlers
are injected into endpoints as `IQueryHandler<TQuery, TResponse>`, handlers read the database through `IDbContext`
(`Set<T>()`; writes will use `IUnitOfWork`), and a collaborator such as `IStandingsCalculator` is an interface too.
Exceptions: framework types (`ILogger<T>`, `IOptions<T>`, `CancellationToken`), records and DTOs, and static pure
functions that need no injection.

Complex logic goes into its own class behind such an interface. It takes plain records and returns plain records (not
entities) and does not touch the database, so it is unit tested directly. Queries and the flow of a handler are tested
against real Postgres. Mocking `IDbContext` does not work with EF Core (`ToListAsync` and `CountAsync` need a real
query provider), so handler tests use the real context, not a substitute.

## Packages

All NuGet package versions are managed centrally in `Directory.Packages.props`.
- Never set a version directly in a `.csproj` file.
- Always add new packages to `Directory.Packages.props` first, then reference them without a version in the project file.

## Build

Defined in `Directory.Build.props` and applies to all projects:
- Target framework: `net11.0`
- Nullable reference types: enabled
- Implicit usings: enabled
- Analysis level: latest, all rules enabled
- Code analysis warnings are treated as errors — do not suppress without a reason
- `SonarAnalyzer.CSharp` is included in every project as an analyser

## Code style

Enforced via `.editorconfig`:
- Indentation: 4 spaces
- Namespaces: block-scoped (`namespace Foo { }`)
- `using` directives: outside the namespace
- `var`: use for non-built-in types when type is not apparent
- Primary constructors: disabled — use explicit constructor + `private readonly` fields
- Braces: always required, even for single-line blocks
- Expression-bodied members: allowed for accessors and properties, not for constructors or methods
- `readonly` fields: preferred where possible
