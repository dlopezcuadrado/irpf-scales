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

## 2. Public packages

IRPF scales are public information. Publishing to npm and NuGet means the
apps install them with no tokens in their CI.

## 3. The general base only, to start

What the apps need is the marginal rate on the general base: deductible
mortgage interest on a rental and pension contributions both lower that
base. The savings base has its own scale and can be added when an app
needs it.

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
