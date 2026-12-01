# Decisions

## 1. Data shared, code per language

Ledger is TypeScript and MisFincas' backend is C#, so a single package
can't serve both. The scales live once, as JSON per tax year; each language
has a thin calculator over it, and both run the same test cases, so they
can't drift.

Weighed and set aside:

- **One npm package only** - MisFincas' backend couldn't use it.
- **A service or MCP on the VPS** - every calculation would depend on a
  running service, for data that changes once a year.
- **A copy in each app** - the drift this repo exists to prevent.
- **An existing library** (searched npm, NuGet, GitHub and the MCP
  registry on 2026-12-01) - none covered the state and regional scales of
  the general base and was maintained: one covers only the savings base,
  one is a front for a paid remote API, the rest are archived or stuck
  on 2024.

## 2. Public, on GitHub Packages for now

IRPF scales are public information, so the repo and its packages are
public. They are published to GitHub Packages (2026-12-02), which this
repo's workflow can do with its own `GITHUB_TOKEN` - no account or secret
elsewhere.

The cost, accepted for now: GitHub's npm and NuGet registries need a token
to install, public packages included - `GITHUB_TOKEN` inside Actions, a
classic personal access token with `read:packages` anywhere else (a
developer's machine, a Docker build, and MisFincas' CI, which is another
organisation's). npmjs.com and NuGet.org, with trusted publishing, would
install with no token at all; moving there later only changes where the
publish job pushes and where the apps install from.

## 3. The general base and the savings base, each on its own

What the apps first needed was the marginal rate on the general base:
deductible mortgage interest on a rental and pension contributions both
lower that base. The savings base (dividends, interest, gains from
selling assets) has its own scale, kept beside it in each year's file.
Its regional half is set by the state law (Ley 35/2006, art. 76), the
same for every common-regime region, so it is stored once per year and
the savings functions take no region.

## 4. Official sources only

Every scale is copied from the official text and links it. A wrong rate
here would quietly skew every figure built on it in both apps.

## 5. Read from the AEAT's yearly manual, with the law it cites

The scales for a year are copied from the AEAT's *Manual práctico de
Renta* for that year (state: *gravamen estatal*; each region: its
*gravamen autonómico* page), which prints each scale in force with its
cumulative quotas and the provision it comes from. `source` links that
page and `law` names the provision. The quotas let the check catch a
mistyped bracket.

## 6. The allowance as an input, not worked out

The *cuota íntegra* needs the personal and family allowance, which
depends on age, children, ascendants and disability, and which some
regions change. The packages take the amounts, state and regional, and
apply them as Ley 35/2006 arts. 56, 63.1 and 74.1 say: the allowance
comes off the general base first and the rest off the savings base, and
each scale on its part is taken off that scale on the base. Working the
amounts out from someone's circumstances needs the state's tables and
each region's, copied like the scales.

