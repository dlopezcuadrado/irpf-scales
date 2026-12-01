# irpf-scales - agent context

The Spanish personal income tax (IRPF) scales for the general base, state
and regional, kept as data, with a small TypeScript package and a small
C# package that read the same data. Used by Ledger
(`dlopezcuadrado/personal-finances`) to work out the owner's marginal rate,
and by MisFincas (`DLCMEDIA/misfincas.com`, C# backend).

Settled decisions and why: [`docs/decisions.md`](docs/decisions.md).

## Layout

- `scales/<year>.json` - one file per tax year: the general-base scales
  (the state's and each region's) and the savings-base scales (state and
  regional, the same for every region), each bracket's lower bound and rate, and the official source
  every scale was read from. Checked against `scales/schema.json`.
- `cases/<year>.json` - test cases: a general base and the region, or a
  savings base, and the expected marginal rate and tax. Both packages must pass every case.
- `scripts/check.mjs` - `npm run check`, what CI runs: each scale file
  against the schema, each printed quota against the brackets before it
  (so a mistyped figure shows), and each case against the scales. Run it
  before calling anything done.
- `ts/` - the npm package `@dlopezcuadrado/irpf-scales`. `npm test` there generates
  `src/data.ts` from `scales/*.json`, builds, and runs `cases/` plus its own
  tests. No runtime dependencies.
- `dotnet/` - the NuGet package `IrpfScales` (net8.0), with the scale files
  embedded. Run its tests with `dotnet run --project test/IrpfScales.Tests`
  from `dotnet/`: the shared cases plus its own. `dotnet test` from the
  .NET 10.0.201 SDK finds no tests in an xunit.v3 project, so CI uses
  `dotnet run` too.

## Conventions

- A scale is only ever copied from an official source - the AEAT's
  *Manual práctico de Renta* for that year, or the law itself - never from
  a calculator or a blog. `source` links the page it was read from and
  `law` names the provision (see `docs/decisions.md` §5).
- Amounts are euros as decimal numbers; rates are percentages (`9.5`, not
  `0.095`). Each bracket keeps the quota the official table prints at its
  lower bound, so the check can compare it with the brackets.
- Tax on a base is the quota of its bracket plus the rate on the rest,
  rounded half up to the cent, state and regional each on their own; the
  total is their sum. The marginal rate at a base is the one on the next
  euro, so a base exactly on an edge is in the bracket that starts there.
- Each bracket edge gets a case on each side of it.
- Adding a tax year is one change: its scale file, its cases, and a version
  bump in both packages.
- Both packages share one version number. Pushing a new one to `main`
  publishes it to GitHub Packages once every check passes; a version
  already published is skipped (`docs/decisions.md` §2 on why GitHub
  Packages, and the token it takes to install).

## Backlog

Work is tracked in GitHub Issues: **[dlopezcuadrado/irpf-scales](https://github.com/dlopezcuadrado/irpf-scales/issues)**. This repo has no TODO or roadmap file, and none should be added - anything that needs doing is a GitHub issue.

- **Pick work** from the repo's open issues, highest priority first (`priority: urgent` → `high` → `medium` → `low`). Skip issues labelled `blocked`: they wait on something only the owner can do, described in the issue.
- **Start**: add the `in progress` label (`gh issue edit <n> --add-label "in progress"`). Work directly on `main` - no feature branches.
- **Commits** cite the issue number: `fix(#7): add rollback to the deploy script`. GitHub then links the commit to the issue. The commit that finishes the issue also says `Closes #7` in its body.
- **Finish**: the issue closes when that commit lands on `main` (otherwise `gh issue close <n>`). Git history is the record of what happened - no "done" lists in files.
- **Found something new?** Open an issue in this repo (`gh issue create`) with a label (`bug`, `feature`, `improvement`, plus a `priority:` label; add `blocked` plus what's needed if it depends on the owner) instead of a TODO in a file.
- **Old Linear IDs** (`DLO-123`) in commits and docs come from the retired Linear workspace. Open issues were moved here with their old ID in the body: `gh issue list --search DLO-123 --state all`.
- **No GitHub access** in this session (`gh` not signed in)? Say so and ask - don't recreate a backlog file.
