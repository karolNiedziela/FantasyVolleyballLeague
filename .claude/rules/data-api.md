---
paths:
  - "src/FantasyVolleyballLeague.DataApi/**"
  - "tests/FantasyVolleyballLeague.DataApi.UnitTests/**"
  - "tests/FantasyVolleyballLeague.DataApi.IntegrationTests/**"
---

## Vertical slice architecture

Each feature owns everything it needs. Organise by feature, not by technical layer.

    Features/<FeatureName>/<UseCaseName>/
    ├── <UseCaseName>Query.cs          # or <UseCaseName>Command.cs
    ├── <UseCaseName>QueryHandler.cs   # or <UseCaseName>CommandHandler.cs
    ├── <UseCaseName>Response.cs       # or <UseCaseName>Request.cs
    └── <UseCaseName>Endpoint.cs

- One use case = one folder. Do not merge multiple use cases into one file. Each slice has a `<UseCaseName>.http` file
  next to it for manual requests.
- Each use case has its own `IEndpoint` class, not one class per resource. What the use cases of one feature share
  (route prefix, OpenAPI tag) lives in `Features/<Feature>/<Feature>Routes.cs`, for example `LeaguesRoutes`. Policies
  for the whole API (authorization, rate limiting) go on the `v1` group in `MapEndpoints`, not on each endpoint.
- Handlers must not call other handlers.
- Nested routes are navigation aliases of a top-level list, at most one level deep (`/leagues/{id}/seasons` aliases
  `/seasons?leagueId=`). An alias is its own use case in the feature of the returned resource
  (`Features/Seasons/GetLeagueSeasons/`), returns the same DTO with the same sorting, paging and filters, and returns
  404 when the parent does not exist (the top-level filter returns an empty list). The list and its aliases share the
  projection and filters through `IQueryable` extensions of the feature, not through each other's handlers.
  Exception: `/players/{id}/rosters` (the career of a player) is not an alias of `/rosters?playerId=`. A roster player
  is a resource of its own (shirt number, position, `memberFrom`/`memberTo`, which `RosterResponse` does not carry), so
  it has its own DTO in `Features/Players/GetPlayerRosters/`. It keeps the rest of the alias rules: paging, sorting
  and 404 when the player does not exist.
- A feature never references another feature (`FeatureIndependenceTests`). A projection that several features need
  lives next to its DTO in `Common/API/Summaries` (`MatchSummaryQueryExtensions.ProjectToSummary`, used by `Matches`
  and `Statistics`).
- Detail responses carry the summaries of their parents and the navigation the client cannot compute
  (`currentSeason`, `previousSeason`/`nextSeason`, `previousRound`/`nextRound`) as typed fields. No `links` to
  sub-collections: `links` exist only in the paging envelope.
- Features read from the DbContext directly (through `IDbContext`) — no generic repository pattern.
- Queries and responses are records. A query is a positional record (`[AsParameters]` binds its parameters). A
  response is a non-positional `sealed record` with `init` properties, so its `///` comments stay on the properties
  for OpenAPI and projections use object initializers. Value equality is shallow: a list property compares by
  reference. Entities stay classes, and so does `PagedResponse<T>` (its constructor validates).

## Endpoints

Use minimal APIs. Every endpoint is a class that implements `IEndpoint`:

```csharp
public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
```

Endpoints are auto-registered via `AddEndpoints()` / `MapEndpoints()` in `Program.cs`.
Do not use controllers.

Validation of `sort`, `offset` and `limit` runs in endpoint filters that exist only when the endpoint asks for them.
An endpoint whose query implements `ISortableQuery<>` must call `.WithSorting<TQuery, TEntity>()`, and one whose query
implements `IPagedQuery` must call `.WithPaging()`. Without them a bad `sort` or `limit` gives a 500 instead of a 400
(and no upper limit on `limit`). No architecture test enforces this, so check it in every list endpoint.
Range and allow-list checks stay in the filters. Unparseable parameters (`?offset=abc`) are handled by the framework
and `GlobalExceptionHandler`.

Expected failures are values, not exceptions and not `null`. A handler that can fail returns `Result<T>` (a union of `T`
and `Error`, in `Common/ErrorHandling`), for example `return NotFoundErrors.Season;`, and the endpoint ends with
`return result.ToOk();`, or `return result.ToPagedOk();` for a page.

- Endpoints do not `switch` over a result: `ResultExtensions` does it once. In any other `switch` over a union a missing
  case is a build error (CS8509), so do not add a `_` or `var` arm, which would hide it.
- `ErrorExtensions.ToProblem` is the only place that maps an error to an HTTP status. A handler that cannot fail (a
  top-level list) returns its response directly.
- Exceptions stay for what is not expected: a programming error (argument checks), wrong configuration, cancellation, a
  database failure. `GlobalExceptionHandler` answers them. The Scraper and the Importer are console applications and
  keep using exceptions.
- The endpoint returns `Results<..., ProblemHttpResult>` with `.ProducesProblem(StatusCodes.Status404NotFound)`. Do not
  put `NotFound` in `Results<...>`: it describes the 404 a second time, and since ASP.NET Core 11 two descriptions of
  one status code make the OpenAPI document answer 500.

Lookups (gender, country, position, match status, statistics level, staff role, award) are exposed by their `Code`: a stable `snake_case`
value (`women`, `outside_hitter`, `lineup_only`; countries use lowercase ISO 3166-1 alpha-2, `pl`), never by id or
`Name`. Responses carry the plain code (`"gender": "women"`); labels and translations belong to the clients. A lookup
filter is a `string?` query parameter registered with `.WithCodeFilter(parameter, description, codes)`, which answers
an unknown or wrongly cased code with 400 and lists the codes as an OpenAPI `enum`. The handler maps the code to the id
with `FromCode` and filters by the foreign key. Codes are a public contract: add new ones, never rename or remove one
(`LookupCodeTests` pins them). `Name` stays for the Importer, which matches raw JSON values by it.

Paging: a list endpoint returns `PagedResults.Ok(page)` (`ToPagedOk()` for a `Result`), with `links` in the body and no `Link` header. This is the one
place where this file overrides the REST skill's `{ data, pagination, links }` envelope. Paging is offset-based (`offset`,
`limit`), not keyset, on purpose: lists hold at most a few thousand rows, and clients need random page access. Revisit it for
a list that grows far beyond that.

OpenAPI: `.WithPaging()` and `.WithSorting<,>()` describe `offset`, `limit` and `sort`. Describe other query parameters
with `.WithParameterDescription(name, text)`. Do not use `[Description]` on the parameters of an `[AsParameters]` type:
it throws in Microsoft.AspNetCore.OpenApi 10.0.14.

## REST conventions

Follow the `aspnetcore-rest-api` skill (resource naming, status codes, Problem Details,
pagination, URL versioning, OpenAPI). Where it conflicts with this file, this file wins:
- One `IEndpoint` class and one handler per use case, not a static `Map<Resource>` class
  and not a service layer behind an interface.
- Handlers read the database through `IDbContext` directly, with no repository layer.
