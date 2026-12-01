# @dlopezcuadrado/irpf-scales

The Spanish IRPF scales, state and regional, copied from the AEAT's
yearly *Manual práctico de Renta*: the marginal rate and the tax due on a
general taxable base (*base liquidable general*) and on a savings taxable
base (*base liquidable del ahorro*).

```ts
import { marginalRate, Region, taxDue } from "@dlopezcuadrado/irpf-scales";

marginalRate({ base: 45_000, year: 2025, region: Region.Aragon });
// { ratePct: 37, statePct: 18.5, regionalPct: 18.5,
//   bracket: { from: 36960, to: 52500 }, aboveBracketFloor: 8040 }

taxDue({ base: 45_000, year: 2025, region: Region.Aragon });
// { state: 6175.75, regional: 6068.29, total: 12244.04 }

savingsTaxDue({ base: 60_000, year: 2025 });
// { state: 6340, regional: 6340, total: 12680 }
```

- `year` is the tax year: 2025 is the Renta filed in 2026.
- `region` is a `Region`, one per common-regime autonomous community; its
  value is the ISO 3166-2:ES code (`Region.Aragon` is `"AR"`).
  `regions(year)` lists the ones with a scale that year.
- The marginal rate is the one on the next euro, so a base exactly on an
  edge is in the bracket that starts there. `aboveBracketFloor` is how
  much a deduction can take off before the rate drops.
- Each part of the tax is rounded half up to the cent; the total is their
  sum.
- A year or region with no scale throws `ScaleNotFoundError`, naming the
  ones there are. A base below 0 or not a number throws `RangeError`.
- `scales(year, region)` gives the published tables, with the page and
  the law each comes from.
- The savings base (dividends, interest, gains from selling assets) has
  its own scale: `savingsMarginalRate` and `savingsTaxDue` take a base and
  a year, no region, since its regional half is the same everywhere.
  `savingsScales(year)` gives its tables.

Published to GitHub Packages, which needs a token even to install a
public package - see [Installing](https://github.com/dlopezcuadrado/irpf-scales#installing).

Covered: 2025; the general base for Aragón, the savings base for every common-regime region. No runtime dependencies; ESM; Node 18 or later.

This applies the published scales to a base you already know. It doesn't
work out the base, the deductions or the allowances, and it isn't tax
advice.

Source, data and the C# package with the same answers:
https://github.com/dlopezcuadrado/irpf-scales
