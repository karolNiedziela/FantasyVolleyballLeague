## Project overview

### Vision

FantasyVolleyballLeague aggregates data about volleyball leagues: matches, players, upcoming fixtures,
and historical seasons. Later it becomes a fantasy game in the style of Fantasy Premier League, where
users build squads of real players and score points from their real match statistics.

Current focus: **Polish men's leagues** and the data pipeline (scraping → raw JSON → Postgres).
The public read-only API is in progress; women's leagues and the fantasy game itself are out of scope for now.

### Data pipeline

```
tauronliga.pl / tauron1liga.pl ──(Scraper, Playwright)──► data/raw/*.json ──(Importer)──► Postgres
```

- **JSON is the raw layer and the source of truth for re-imports.** When the domain model changes,
  re-run the importer. Do not re-scrape. `data/` is gitignored.
- Layout:
  - `data/raw/matches/{LeagueKey}/{YYYY-YYYY}/{matchId}.json`
  - `data/raw/matches/{LeagueKey}/{YYYY-YYYY}/_manifest.json`
  - `data/raw/rosters/{LeagueKey}/{YYYY-YYYY}/{clubId}.json`
  - `data/raw/awards/{LeagueKey}/{YYYY-YYYY}/{awardCode}.json`
- Files are self-describing (`SchemaVersion: 1`): each file carries its league, season, phase, stage
  and round context. The importer never derives context from folder names.
- Matches have a `Status` of `Scheduled` or `Finished`. Seasons in progress are re-scraped, and a
  season is `Complete` only when it is not the latest season, has no scheduled matches and has no
  failures.
- The importer is idempotent. It upserts by natural keys and skips matches whose `ScrapedAtUtc` is
  not newer than the stored `Match.SourceScrapedAt`.
