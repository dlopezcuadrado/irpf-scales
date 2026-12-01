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

grossTax({
  generalBase: 23_900,
  savingsBase: 2_800,
  year: 2025,
  region: Region.Aragon,
  allowance: { state: 5_550, regional: 5_550 },
});
// { general: { state: 2140.5, regional: 2094.64, total: 4235.14 },
//   savings: { state: 266, regional: 266, total: 532 },
//   state: 2406.5, regional: 2360.64, total: 4767.14 }
```

- `year` is the tax year: 2025 is the Renta filed in 2026.
- `region` is a `Region`, one per common-regime autonomous community plus
  Ceuta and Melilla; its
  value is the ISO 3166-2:ES code (`Region.Aragon` is `"AR"`).
  `regions(year)` lists the ones with a scale that year.
- The marginal rate is the one on the next euro, so a base exactly on an
  edge is in the bracket that starts there. `aboveBracketFloor` is how
  much a deduction can take off before the rate drops.
- Each part of the tax is rounded half up to the cent; the total is their
  sum.
- `taxDue` and `savingsTaxDue` apply the scales to a base and nothing
  else, so they are more than the tax owed. The tax the law charges, the
  *cuota íntegra*, takes off the scales on the personal and family
  allowance (*mínimo personal y familiar*): `grossTax` gives it.
- `grossTax` takes the allowance as amounts you work out: the state's,
  and the region's, which is the same unless the region changes the state
  amounts. It comes off the general base first and the rest off the
  savings base, as the AEAT's worked example does.
- A year or region with no scale throws `ScaleNotFoundError`, naming the
  ones there are. A base or allowance below 0 or not a number throws `RangeError`.
- `scales(year, region)` gives the published tables, with the page and
  the law each comes from.
- The savings base (dividends, interest, gains from selling assets) has
  its own scale: `savingsMarginalRate` and `savingsTaxDue` take a base and
  a year, no region, since its regional half is the same everywhere.
  `savingsScales(year)` gives its tables.

Published to GitHub Packages, which needs a token even to install a
public package - see [Installing](https://github.com/dlopezcuadrado/irpf-scales#installing).

Covered: tax years 2023 to 2025, every common-regime region and Ceuta and
Melilla (their scale, not the 60% deduction on income earned there). No runtime dependencies; ESM; Node 18 or later.

This applies the published scales to a base you already know. It doesn't
work out the base, the allowance or the deductions, and it isn't tax
advice.

Source, data and the C# package with the same answers:
https://github.com/dlopezcuadrado/irpf-scales
