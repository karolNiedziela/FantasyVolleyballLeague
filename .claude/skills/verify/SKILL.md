---
name: verify
description: Verifies a code change in this repository before it is reported as done or committed - build with analyzers, the affected tests, the full test run and a check of the real behaviour, with an honest report. Use after implementing or changing code, before proposing a commit, or when the user asks to verify or check a change. Not needed for changes that touch only documentation or Claude configuration.
allowed-tools: Read, Grep, Glob, Bash(git status:*), Bash(git diff:*), Bash(docker info:*), Bash(dotnet build:*), Bash(dotnet test:*), PowerShell(git status:*), PowerShell(git diff:*), PowerShell(docker info:*), PowerShell(dotnet build:*), PowerShell(dotnet test:*)
---

# Verify a change

Run all commands from the repository root. Commands and local setup: `.claude/rules/commands-and-tests.md`.

## 1. Environment

- `git status --short`: know which files belong to the change. Changes that are not yours stay untouched.
- `docker info`: Docker must be running for `DataApi.IntegrationTests`. If it is not, ask the user to start Docker
  Desktop.
- `Get-Process FantasyVolleyballLeague.*`: a running DataApi, Scraper or Importer locks its files and breaks the build.
  Ask the user to stop it; do not kill it.

## 2. Build

`dotnet build FantasyVolleyballLeague.sln`

This is also the lint step: analyzer and code style warnings are errors. There is no separate linter.

## 3. Tests

While working, run only the affected projects with `dotnet test --project tests/<Project>`:

| Changed project | Test projects (prefix `FantasyVolleyballLeague.`) |
|---|---|
| `DataApi` | `DataApi.UnitTests`, `DataApi.IntegrationTests`, `ArchitectureTests` |
| `VolleyballData` | `ArchitectureTests` (also fails when a migration is missing), `Importer.Tests`, `DataApi.IntegrationTests` |
| `Importer` | `Importer.Tests` |
| `Scraper` | `Scraper.Tests` |
| `Shared` | all |

Before proposing a commit, run everything: `dotnet test --solution FantasyVolleyballLeague.sln`.

New or changed behaviour needs a test that covers it. If there is none, add it (`unit-tests` or `integration-tests`
skill) or say in the report why it is missing.

## 4. Real behaviour

Passing tests do not replace this step. Do what fits the change:

- **DataApi:** call the changed endpoint with the requests from the `.http` file of the slice, including one error case,
  and compare the JSON with what was intended. The DataApi applies migrations on startup in Development, so ask before
  starting it when the branch has a new migration.
- **EF Core query:** check the query plan when the query or an index changed (`ef-core-queries` skill).
- **Scraper:** the parser tests on the saved fixtures are enough. Do not scrape the websites just to verify; if a live
  check is really needed, ask first and limit it to one season.
- **Importer:** tests only. Running the import writes to the dev database, so ask first.

## 5. Failures

- Fix the cause, then repeat from step 2.
- Never make a check pass by skipping or deleting a test, weakening an assertion, or suppressing an analyzer rule.
  If the test itself is wrong, explain why and ask before changing it.
- If a failure existed before the change, say so and show how you know. Do not fix it silently.
- After two failed attempts at the same problem, stop and present the diagnosis.

## 6. Report

Short, with real results only:

- build: passed or failed;
- tests: passed, failed and skipped, per project or in total;
- real behaviour: what was called and what came back;
- not checked: every omitted step and the reason.

Do not call a change done or verified when a step failed or was left out without saying so.
