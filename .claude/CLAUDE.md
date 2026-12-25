# FantasyVolleyballLeague

## Project rules

The files in `.claude/rules` load without an import, so do not `@import` them here. `project-overview.md`,
`architecture.md`, `commands-and-tests.md` and `security-and-data.md` always load. The others load only when a file
that matches their `paths` is opened or edited. **Before planning, answering or reviewing without opening such a file,
read the rule first:**

| Topic | Read |
|---|---|
| Scraper, league websites, fixtures of pages | `.claude/rules/pls-source.md` |
| Importer, manual data files | `.claude/rules/importer.md` |
| Entities, database, migrations, sorting by name | `.claude/rules/data-model.md` |
| API endpoints, slices, responses, paging | `.claude/rules/data-api.md` |
| Tests | `.claude/rules/testing.md` |

## Claude tooling

- Before reporting a code change as done or proposing a commit, run the `verify` skill (build, tests, real behaviour,
  honest report). Changes to documentation or Claude configuration alone do not need it.
- Skills (`.claude/skills`): `scraper-sources` (fix a parser after a website change, add a league or source, verify
  `data/raw`), `aspnetcore-rest-api` (REST conventions), `ef-core-queries` (EF Core read and write rules, query
  plans, indexes and migrations),
  `commit-message` (Conventional Commits), `unit-tests` (writing, fixing and reviewing unit tests: xUnit, Shouldly,
  NSubstitute), `integration-tests` (tests against real Postgres and the HTTP pipeline: WebApplicationFactory,
  Testcontainers, Respawn), `verify` (check a code change before it is done or committed).
- Tests: choose the skill by what the behaviour needs, not by the project: `unit-tests` by default,
  `integration-tests` only for what needs Postgres or the HTTP pipeline. Test each rule at one level.
- Agent `html-page-analyst`: read-only analysis of league web pages (selectors, URL patterns); use it instead of reading
  large HTML in the main conversation.
