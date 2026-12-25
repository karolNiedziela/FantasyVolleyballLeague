---
paths:
  - "src/FantasyVolleyballLeague.VolleyballData/**"
  - "src/FantasyVolleyballLeague.Importer/**"
  - "src/FantasyVolleyballLeague.DataApi/**"
  - "tests/FantasyVolleyballLeague.ArchitectureTests/**"
  - "tests/FantasyVolleyballLeague.Importer.Tests/**"
  - "tests/FantasyVolleyballLeague.DataApi.UnitTests/**"
  - "tests/FantasyVolleyballLeague.DataApi.IntegrationTests/**"
---

## Domain model

League → Season → Phase → Round (with `Stage`) → Match → SetScore / PlayerMatchStatistics; Club → Roster (per season).

`Match.HomeSetsWon` and `AwaySetsWon` are stored columns, set by `Match.ReplaceSets` (the number of sets with a higher
score); both are `null` while a match has no sets, so the API shows no `0:0` for a match that was not played. The
Importer needs no extra field.

- `Award` is a lookup of all awards, `LeagueAward` the awards a league gives, and `MatchAward` a player who won one in a
  match; tied players all win it. `MatchAward` holds only what every award has. Data of one kind of award goes to its own
  table: `MatchAwardServe` holds the speed of the awarded serve. The MVP stays in `Match.MvpId`.
- `Season.LeagueName` is the name of the league in that season (`PlusLiga` in 2015/16); `League.Name` is the current
  name. The Importer sets it from `Importer/ManualData/league-names.json`, because the league websites show the current
  brand for old seasons too.
- `Roster` is a club **in a given season** with its players. Its `ExternalId` is the club id on that website (each
  PLS site has its own ids). Matches are played by `HomeRoster` and `AwayRoster` (the same names are used in the raw
  JSON).
- `Club` is the club **across seasons and leagues**: every `Roster` belongs to one (`Roster.ClubId`). By default one club
  per (league, club id); `Importer/ManualData/clubs.json` merges ids that are the same club (no automatic merging by
  name), and `club-splits.json` splits an id that passed to another club from a given season (a licence transfer). A
  successor of a dissolved club is a separate club (as on volleybox.net). A club is named after its newest roster, and
  the men's and women's sections are different clubs.
- `Country` is the lookup of all ISO 3166-1 countries (`Id` = the numeric code, 616 for Poland; `Code` = lower-case
  alpha-2): the country of a `League` and the nationality of a `Player`.
- `Player` is a **global person**. Its `ExternalId` is the player id. `Player.Nationality` is the sporting nationality
  (a `Country`), entered by hand in `Importer/ManualData/nationalities.json` (by gender and player id, the country
  by its code), because the websites do not give it. `RosterPlayer` is the season
  roster entry (shirt number, position, `MemberFrom`/`MemberTo` = the dates the player belonged to the club, taken from his career).
- `StaffMember` is a coach or club official, without a website id: identified by the normalized name (unique), so
  namesakes are one person. `RosterStaffMember` is a role (`StaffRole`: head, second, third coach, president) in a
  roster; one person can hold two roles. Coaches come from the "Sztab" box (2023/24 onwards); the president is the
  club's current one on every season page, so the Scraper records it only for the latest season.
- Every entity derives from `Entity`, which assigns a time-ordered UUID v7 id (`EntityId.New()`).
  `Guid.NewGuid()` is banned in the projects that create entities (`Shared`, `VolleyballData`, `Importer`; each lists
  `BannedSymbols.txt` in its csproj, RS0030 is a build error) and allowed elsewhere, for example in tests. EF never generates keys, and
  PostgreSQL defaults ids to `uuidv7()`. `tests/FantasyVolleyballLeague.ArchitectureTests` guards these rules.
- Player resolution order: player id → roster shirt number confirmed by name → roster name (members valid on the match date first, one day of tolerance) → the only player of that
  name on any roster of the same gender and season → an unresolved player without `ExternalId`, listed in the import report.
  A player id that the website uses for both squads of one match is not trusted: the second line becomes a separate
  player and a warning.

## Sorting and collation

Postgres sorts text with the database collation (`en_US.utf8`), which sorts Polish letters wrongly
(`Łańcut` before `Lublin`, `Śląsk` before `Suwałki`). Name columns that are sorted for users use an ICU collation.

- **Today (Poland only):** `League.Name`, `Roster.Name`, `Club.Name`, `Player.FullName` and `StaffMember.FullName` are
  `UseCollation("pl-x-icu")` (their `...EntityTypeConfiguration` classes). Give the same
  collation to every other sorted name column when its slice is built. Do not use `EF.Functions.Collate` in queries for
  these columns.
- **When the first league from another country is added, replace this.** No single collation is right for all
  languages (Turkish `I`/`İ`, Czech `ch` after `h`, Polish `Ł`/`Ś`), and a collation belongs to a column or an
  expression, never to a row. Planned design:
  - `Country` gets a collation name (Poland `pl-x-icu`, Turkey `tr-x-icu`, Italy `it-x-icu`).
  - Remove the column collations with a migration (they would force one language on all rows).
  - Sorting by name for lists spanning countries groups by country first (`ORDER BY CountryId`), then sorts each
    group with its own collation. `EF.Functions.Collate` needs a constant, so generate one
    `CASE WHEN CountryId = n THEN Collate(Name, "<collation>") END` ordering per country from `Country.All`.
  - `SortMap` allows one expression per sort key today. A key must be able to produce several orderings.
  - `Player` and `StaffMember` have no country, so decide the rule for their names (for example use the country of the league being
    queried, or a neutral collation such as `und-x-icu`).
  - Name search (`?q=`) is unaffected: it matches on the normalized name column, not on a collation.
- ICU collations have a version. When the Postgres image (`DatabaseResource.PostgresImageTag`) is upgraded, check
  indexes on collated columns (`REINDEX`) and the collation version warning.
