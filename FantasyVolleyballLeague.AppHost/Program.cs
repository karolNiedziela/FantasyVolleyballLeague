using FantasyVolleyballLeague.Shared.Persistence;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImage(DatabaseResource.PostgresImage, DatabaseResource.PostgresImageTag)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume("fantasy-volleyball-league-postgres-data")
    .WithHostPort(5432)
    .WithContainerName("fantasy-volleyball-league-postgres")
    .WithPgAdmin(pgAdmin => pgAdmin.WithLifetime(ContainerLifetime.Persistent))
    .AddDatabase(DatabaseResource.Name);

var dataApi = builder.AddDotnetProject("data-api", "../src/FantasyVolleyballLeague.DataApi/FantasyVolleyballLeague.DataApi.csproj")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WithHttpHealthCheck("/health");

// Data pipeline, started on demand from the dashboard. Full history backfills run from the CLI
builder.AddDotnetProject("scraper-matches", "../src/FantasyVolleyballLeague.Scraper/FantasyVolleyballLeague.Scraper.csproj")
    .WithArgs("--job", "Matches", "--current", "true")
    .WithExplicitStart();

builder.AddDotnetProject("scraper-rosters", "../src/FantasyVolleyballLeague.Scraper/FantasyVolleyballLeague.Scraper.csproj")
    .WithArgs("--job", "Rosters", "--current", "true")
    .WithExplicitStart();

// Waits for the DataApi, not only Postgres: the DataApi applies the EF migrations on startup.
builder.AddDotnetProject("importer", "../src/FantasyVolleyballLeague.Importer/FantasyVolleyballLeague.Importer.csproj")
    .WithReference(postgres)
    .WaitFor(dataApi)
    .WithExplicitStart();

await builder.Build().RunAsync();
