# irpf-scales

The Spanish personal income tax (IRPF) scales - for the general base, the
state's and each region's, and for the savings base - one JSON file per
tax year, read by two small
packages:

- **npm** `@dlopezcuadrado/irpf-scales` (TypeScript)
- **NuGet** `IrpfScales` (C#)

Both are published to GitHub Packages from this repo. GitHub Packages
asks for a token even to install a public package, so see
[Installing](#installing).

Both answer the same two questions for a general taxable base (*base
liquidable general*), a tax year and a region, or for a savings taxable
base (*base liquidable del ahorro*) and a tax year: the marginal rate (state
part + regional part) and the scales on that base, with the bracket it
falls in. Given both bases and the personal and family allowance, they
also give the *cuota íntegra*, state and regional.

Every scale is copied from the AEAT's yearly *Manual práctico de Renta*
and links the page it was read from and the law it comes from. Both packages pass the same test cases.

Not tax advice: it applies the published scales to bases and an allowance you
already know.

## Covered

Tax years 2023 to 2025, all 15 common-regime regions (every autonomous
community but País Vasco and Navarra, which have their own IRPF), and
Ceuta and Melilla. Residents there pay the scale of Ley 35/2006 art. 65
as their regional part; the 60% deduction on income earned there
(art. 68.4) is a deduction, and like the others it isn't applied.

For 2023, Extremadura's scale is the one set by Decreto-ley 4/2023, which
applies to everyone but taxpayers who died before 15 September 2023: they
keep the earlier scale, which isn't here. More years and regions are tracked in
[the issues](https://github.com/dlopezcuadrado/irpf-scales/issues).

## TypeScript

See [`ts/README.md`](ts/README.md).

```ts
import { marginalRate, Region } from "@dlopezcuadrado/irpf-scales";

marginalRate({ base: 45_000, year: 2025, region: Region.Aragon }).ratePct; // 37
```

## C#

See [`dotnet/README.md`](dotnet/README.md).

```csharp
using IrpfScales;

Irpf.MarginalRate(45_000m, 2025, Region.Aragon).RatePct; // 37
```

## Installing

GitHub's npm and NuGet registries need a token to install, public
packages included: in GitHub Actions the workflow's `GITHUB_TOKEN` (with
`packages: read`); anywhere else - your machine, a Docker build - a
personal access token (classic) with `read:packages`. Fine-grained tokens
don't work with GitHub Packages.

**npm** - an `.npmrc` next to `package.json`:

```
@dlopezcuadrado:registry=https://npm.pkg.github.com
//npm.pkg.github.com/:_authToken=${GITHUB_PACKAGES_TOKEN}
```

then `npm install @dlopezcuadrado/irpf-scales` with `GITHUB_PACKAGES_TOKEN`
set.

**NuGet**:

```
dotnet nuget add source https://nuget.pkg.github.com/dlopezcuadrado/index.json \
  --name github-dlopezcuadrado --username <github user> --password <token> --store-password-in-clear-text
dotnet add package IrpfScales
```

## Publishing

Bump the version in `ts/package.json` and `dotnet/src/IrpfScales/IrpfScales.csproj`
(the same number) and push to `main`. Once every check passes, CI publishes
each package whose version isn't there yet.

## License

MIT
