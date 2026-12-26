---
paths:
  - "src/FantasyVolleyballLeague.Scraper/**"
  - "tests/FantasyVolleyballLeague.Scraper.Tests/**"
  - "tools/fixtures/**"
---

## Data sources

The Scraper scrapes each league through a **source**: the website system the data comes from, identified by its
HTML structure and URL patterns. A league selects it with `Leagues:Source` in `Scraper/appsettings.json`.
Every source implements `Scraper/Sources/ILeagueSource` and lives in `Scraper/Sources/{Country}/{Provider}/`;
`LeagueSourceResolver` picks it from all registered sources (no service locator) and the Scraper fails at
startup on an unknown source. One source can serve several leagues, and a new country or website means a new
source folder, not changes in the data processors or the raw JSON format.

**`Pls` (Poland)**: PLS is Polska Liga Siatkówki S.A., the company operating the Polish professional leagues
(TAURON Liga, TAURON Liga Kobiet, TAURON 1. Liga, TAURON 1. Liga Kobiet). All their websites run on the same
PLS CMS ("PLS S.A." in the footer, pls.pl), so they share the HTML structure, URL patterns and match ids.
Code: `Scraper/Sources/Poland/Pls/` (classes prefixed `Pls`). The domains were rebranded for the 2026/27
season, and the old domains now return 301 redirects:

| Config key | League | Current domain | Data from |
|---|---|---|---|
| `PlusLiga` | Men, division 1 ("TAURON Liga", formerly PlusLiga) | `https://www.tauronliga.pl` (was plusliga.pl) | 2000/01 |
| `PLS1Liga` | Men, division 2 ("TAURON 1. Liga", formerly PLS 1 Liga) | `https://www.tauron1liga.pl` (was pls1liga.pl) | 2018/19 |
| `TauronLigaKobiet` | Women, division 1 ("TAURON Liga Kobiet") | `https://www.tauronligakobiet.pl` (tauronliga.pl used to be the women's site) | 2008/09 |
| `Tauron1LigaKobiet` | Women, division 2 ("TAURON 1. Liga Kobiet") | `https://www.tauron1ligakobiet.pl` | 2026/27 (single season: the page has a button instead of a season dropdown) |

The women's sites link players as `/zawodnicy/id/{playerId}/...` instead of `/players/id/...`. Player ids are
unique only within one gender, so `Player` is keyed by `(GenderId, ExternalId)`.

Config keys are stable identifiers used for folder names. They stay the same when the sponsor brand
changes.

PLS URL patterns (`PlsUrls`):
- Season list: `/games.html`. The season dropdown links look like `/games/tour/{tour}/nocookies/1.html`. `tour` is the season id **of that site**: each PLS site numbers its seasons itself (2026/27 is 53 on tauronliga.pl and 55 on tauron1liga.pl), so only the start year is shared.
- Match: `/games/action/show/id/{matchId}.html`. Match ids are global across PLS sites.
- Team: `/teams/id/{clubId}/tour/{tour}.html`. The club id is stable across seasons **within one site only**: each PLS site has its own club ids
  (BBTS Bielsko-Biała is 11 on tauronliga.pl and 12 on tauron1liga.pl), and the same id means different clubs on
  different sites. Filter rosters by club id together with the league. The site navigation also contains `/teams/id/` links, so selectors must be scoped to the match header.
- Player: `/players/id/{playerId}/tour/{tour}.html`. The player id is stable across seasons.
- Red Bull Super As ranking: `/super-as/p/{page}/rankingScope/season/tour/{tour}/action/ranking.html` on
  `https://superas.tauronliga.pl` (men's TAURON Liga only, from 2026/27). It lists every ace of at least 100 km/h with
  the player id and the match id. The fastest ace of a match wins the award; speeds are whole km/h, so players can tie.
  The `super-ace` widget on the match page shows the same aces without ids, so it is not used.

PLS match page eras (each has its own parser in `Scraper/Sources/Poland/Pls/Matches`; the header
`PlsMatchHeaderParser` works for all eras):
- **Archive (2000/01–2007/08)**: lineup only (set participation, no counting stats). Player links are present.
- **Table-colored (2008/09–2018/19)**: `table.table-colored`, full stats. Player links are present. The shirt number is `<span>&nbsp;1 &nbsp;</span>`, so always `HtmlEntity.DeEntitize` it.
- **Widget (2019/20+)**: stats are in volleystation iframes (`iframe.widget-team-a|b`, `widgets.volleystation.com/team-stats/{id}`), rendered client-side. **There are no player ids.** Players are resolved through the season roster by shirt number and name.

Known pitfalls:
- Name order differs between sources. Rosters and the MVP use "First Last", widget stats use "Last First". Compare names as an order-, case- and diacritics-insensitive token set.
- Dates on the page are Polish local time (`dd.MM.yyyy, HH:mm`) and are stored as UTC.
