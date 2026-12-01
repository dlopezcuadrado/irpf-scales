# irpf-scales

The Spanish personal income tax (IRPF) scales for the general base - the
state's and each region's - one JSON file per tax year, read by two small
packages:

- **npm** `irpf-scales` (TypeScript)
- **NuGet** `IrpfScales` (C#)

Both answer the same two questions for a general taxable base (*base
liquidable general*), a tax year and a region: the marginal rate (state
part + regional part) and the tax due on that base, with the bracket it
falls in.

Every scale is copied from the AEAT's yearly *Manual práctico de Renta*
and links the page it was read from and the law it comes from. Both packages pass the same test cases.

Not tax advice: it applies the published scales to a base you already know.

## Covered

Tax year 2025, Aragón. More years and regions are tracked in
[the issues](https://github.com/dlopezcuadrado/irpf-scales/issues).

## TypeScript

See [`ts/README.md`](ts/README.md).

```ts
import { marginalRate } from "irpf-scales";

marginalRate({ base: 45_000, year: 2025, region: "AR" }).ratePct; // 37
```

## C#

See [`dotnet/README.md`](dotnet/README.md).

```csharp
using IrpfScales;

Irpf.MarginalRate(45_000m, 2025, "AR").RatePct; // 37
```

## License

MIT
