using System.Text.Json;

namespace IrpfScales;

/// <summary>The Spanish IRPF general-base scales, state and regional, as published by the AEAT.</summary>
public static class Irpf
{
    private static readonly IReadOnlyList<YearScales> All = Load();

    /// <summary>The tax years with scales, oldest first.</summary>
    public static IReadOnlyList<int> Years() => All.Select(scales => scales.Year).ToList();

    /// <summary>The regions with a scale for a year.</summary>
    public static IReadOnlyList<Region> Regions(int year) =>
        ForYear(year).Regions.Select(entry => new Region(entry.Key, entry.Value.Name)).ToList();

    /// <summary>The state and regional scales for a year and region, as published.</summary>
    public static ScalePair Scales(int year, string region)
    {
        var forYear = ForYear(year);
        if (!forYear.Regions.TryGetValue(region, out var regional))
        {
            throw new ScaleNotFoundException(
                $"No scale for region {region} in {year}; there is for {string.Join(", ", forYear.Regions.Keys)}");
        }
        return new ScalePair(forYear.State, regional);
    }

    /// <summary>The combined state + regional rate on the next euro of a general taxable base.</summary>
    public static MarginalRate MarginalRate(decimal generalBase, int year, string region)
    {
        var (state, regional) = Scales(year, region);
        CheckBase(generalBase);
        var (stateBracket, stateNext) = BracketAt(state.Brackets, generalBase);
        var (regionalBracket, regionalNext) = BracketAt(regional.Brackets, generalBase);
        var from = Math.Max(stateBracket.From, regionalBracket.From);
        var nextEdges = new[] { stateNext?.From, regionalNext?.From }.OfType<decimal>().ToList();
        return new MarginalRate(
            stateBracket.RatePct + regionalBracket.RatePct,
            stateBracket.RatePct,
            regionalBracket.RatePct,
            new BracketRange(from, nextEdges.Count > 0 ? nextEdges.Min() : null),
            generalBase - from);
    }

    /// <summary>The tax on a general taxable base: each part rounded half up to the cent, the total their sum.</summary>
    public static TaxDue TaxDue(decimal generalBase, int year, string region)
    {
        var (state, regional) = Scales(year, region);
        CheckBase(generalBase);
        var stateTax = Tax(state.Brackets, generalBase);
        var regionalTax = Tax(regional.Brackets, generalBase);
        return new TaxDue(stateTax, regionalTax, stateTax + regionalTax);
    }

    private static YearScales ForYear(int year) =>
        All.FirstOrDefault(scales => scales.Year == year)
        ?? throw new ScaleNotFoundException(
            $"No scales for {year}; there are for {string.Join(", ", All.Select(scales => scales.Year))}");

    private static void CheckBase(decimal generalBase)
    {
        if (generalBase < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(generalBase), generalBase, "The base must be a number of euros from 0 up");
        }
    }

    private static (Bracket Bracket, Bracket? Next) BracketAt(IReadOnlyList<Bracket> brackets, decimal generalBase)
    {
        var index = brackets.Count - 1;
        while (brackets[index].From > generalBase) index--;
        return (brackets[index], index + 1 < brackets.Count ? brackets[index + 1] : null);
    }

    private static decimal Tax(IReadOnlyList<Bracket> brackets, decimal generalBase)
    {
        var (bracket, _) = BracketAt(brackets, generalBase);
        var rest = Math.Round(generalBase - bracket.From, 2, MidpointRounding.AwayFromZero);
        return bracket.Quota + Math.Round(rest * bracket.RatePct / 100m, 2, MidpointRounding.AwayFromZero);
    }

    private static List<YearScales> Load()
    {
        var assembly = typeof(Irpf).Assembly;
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith("IrpfScales.Scales.", StringComparison.Ordinal))
            .Select(name =>
            {
                using var stream = assembly.GetManifestResourceStream(name)!;
                return JsonSerializer.Deserialize<YearScales>(stream, options)!;
            })
            .OrderBy(scales => scales.Year)
            .ToList();
    }

    private sealed record YearScales(int Year, Scale State, IReadOnlyDictionary<string, RegionalScale> Regions);
}
