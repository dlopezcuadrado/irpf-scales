# IrpfScales

The Spanish IRPF scales, state and regional, copied from the AEAT's
yearly *Manual práctico de Renta*: the marginal rate and the tax due on a
general taxable base (*base liquidable general*) and on a savings taxable
base (*base liquidable del ahorro*).

```csharp
using IrpfScales;

Irpf.MarginalRate(45_000m, 2025, Region.Aragon);
// MarginalRate { RatePct = 37, StatePct = 18.5, RegionalPct = 18.5,
//   Bracket = BracketRange { From = 36960, To = 52500 }, AboveBracketFloor = 8040 }

Irpf.TaxDue(45_000m, 2025, Region.Aragon);
// TaxDue { State = 6175.75, Regional = 6068.29, Total = 12244.04 }

Irpf.SavingsTaxDue(60_000m, 2025);
// TaxDue { State = 6340, Regional = 6340, Total = 12680 }
```

- The year is the tax year: 2025 is the Renta filed in 2026.
- The region is a `Region`, one per common-regime autonomous community.
  `region.Code()` gives its ISO 3166-2:ES code and `RegionCodes.TryParse`
  reads one back. `Irpf.Regions(year)` lists the ones with a scale that year.
- The marginal rate is the one on the next euro, so a base exactly on an
  edge is in the bracket that starts there. `AboveBracketFloor` is how
  much a deduction can take off before the rate drops.
- Each part of the tax is rounded half up to the cent; the total is their
  sum. All amounts are `decimal`.
- A year or region with no scale throws `ScaleNotFoundException`, naming
  the ones there are. A negative base throws `ArgumentOutOfRangeException`.
- `Irpf.Scales(year, region)` gives the published tables, with the page and
  the law each comes from.
- The savings base (dividends, interest, gains from selling assets) has
  its own scale: `Irpf.SavingsMarginalRate` and `Irpf.SavingsTaxDue` take a
  base and a year, no region, since its regional half is the same
  everywhere. `Irpf.SavingsScales(year)` gives its tables.

Published to GitHub Packages, which needs a token even to install a
public package - see [Installing](https://github.com/dlopezcuadrado/irpf-scales#installing).

Covered: 2025; the general base for Aragón, the savings base for every common-regime region. Targets .NET 8 and later; no dependencies.

This applies the published scales to a base you already know. It doesn't
work out the base, the deductions or the allowances, and it isn't tax
advice.

Source, data and the npm package with the same answers:
https://github.com/dlopezcuadrado/irpf-scales
