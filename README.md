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

Every scale is copied from the official text (BOE, or the region's
bulletin) and links it. Both packages pass the same test cases.

Not tax advice: it applies the published scales to a base you already know.

## Status

Set up; the first scales and packages are tracked in
[the issues](https://github.com/dlopezcuadrado/irpf-scales/issues).

## License

MIT
