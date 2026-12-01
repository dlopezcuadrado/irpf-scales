using System.Text.Json;

namespace IrpfScales;

/// <summary>The Spanish IRPF general-base scales, state and regional, as published by the AEAT.</summary>
public static class Irpf
{
    private static readonly IReadOnlyList<YearScales> All = Load();

    /// <summary>The tax years with scales, oldest first.</summary>
    public static IReadOnlyList<int> Years() => All.Select(scales => scales.Year).ToList();

    /// <summary>The regions with a scale for a year.</summary>
    public static IReadOnlyList<CoveredRegion> Regions(int year)
    {
        var forYear = ForYear(year);
        return Enum.GetValues<Region>()
            .Where(region => forYear.Regions.ContainsKey(region.Code()))
            .Select(region => new CoveredRegion(region, forYear.Regions[region.Code()].Name))
            .ToList();
    }

    /// <summary>The state and regional scales for a year and region, as published.</summary>
    public static ScalePair Scales(int year, Region region)
    {
        var forYear = ForYear(year);
        if (!forYear.Regions.TryGetValue(region.Code(), out var regional))
        {
            throw new ScaleNotFoundException(
                $"No scale for region {region.Code()} in {year}; there is for {string.Join(", ", forYear.Regions.Keys)}");
        }
        return new ScalePair(forYear.State, regional);
    }

    /// <summary>The state and regional savings-base scales for a year, as published.</summary>
    public static SavingsScalePair SavingsScales(int year) => ForYear(year).Savings;

    /// <summary>The combined state + regional rate on the next euro of a general taxable base.</summary>
    public static MarginalRate MarginalRate(decimal generalBase, int year, Region region)
    {
        var (state, regional) = Scales(year, region);
        return MarginalRateOn(state, regional, generalBase);
    }

    /// <summary>The scales on a general taxable base, before the allowance: each part rounded half up to the cent, the total their sum.</summary>
    public static TaxDue TaxDue(decimal generalBase, int year, Region region)
    {
        var (state, regional) = Scales(year, region);
        return TaxDueOn(state, regional, generalBase);
    }

    /// <summary>The combined state + regional rate on the next euro of a savings taxable base.</summary>
    public static MarginalRate SavingsMarginalRate(decimal savingsBase, int year)
    {
        var (state, regional) = SavingsScales(year);
        return MarginalRateOn(state, regional, savingsBase);
    }

    /// <summary>The scales on a savings taxable base, before the allowance: each part rounded half up to the cent, the total their sum.</summary>
    public static TaxDue SavingsTaxDue(decimal savingsBase, int year)
    {
        var (state, regional) = SavingsScales(year);
        return TaxDueOn(state, regional, savingsBase);
    }

    /// <summary>
    /// The <i>cuota íntegra</i>, state and regional: each scale on its base, less the same scale on the part of
    /// that base the allowance covers. The allowance comes off the general base first and the rest off the
    /// savings base, the state's and the region's each on their own.
    /// </summary>
    public static GrossTax GrossTax(decimal generalBase, decimal savingsBase, int year, Region region, Allowance allowance)
    {
        var (state, regional) = Scales(year, region);
        var savings = SavingsScales(year);
        foreach (var amount in new[] { generalBase, savingsBase, allowance.State, allowance.Regional }) CheckBase(amount);
        var (stateGeneral, stateSavings) = GrossHalf(state, savings.State, generalBase, savingsBase, allowance.State);
        var (regionalGeneral, regionalSavings) = GrossHalf(regional, savings.Regional, generalBase, savingsBase, allowance.Regional);
        return new GrossTax(
            new TaxDue(stateGeneral, regionalGeneral, stateGeneral + regionalGeneral),
            new TaxDue(stateSavings, regionalSavings, stateSavings + regionalSavings),
            stateGeneral + stateSavings,
            regionalGeneral + regionalSavings,
            stateGeneral + stateSavings + regionalGeneral + regionalSavings);
    }

    private static (decimal General, decimal Savings) GrossHalf(
        Scale general, Scale savings, decimal generalBase, decimal savingsBase, decimal allowance)
    {
        var onGeneral = Math.Min(allowance, generalBase);
        var onSavings = Math.Min(allowance - onGeneral, savingsBase);
        return (
            Tax(general.Brackets, generalBase) - Tax(general.Brackets, onGeneral),
            Tax(savings.Brackets, savingsBase) - Tax(savings.Brackets, onSavings));
    }

    private static MarginalRate MarginalRateOn(Scale state, Scale regional, decimal taxableBase)
    {
        CheckBase(taxableBase);
        var (stateBracket, stateNext) = BracketAt(state.Brackets, taxableBase);
        var (regionalBracket, regionalNext) = BracketAt(regional.Brackets, taxableBase);
        var from = Math.Max(stateBracket.From, regionalBracket.From);
        var nextEdges = new[] { stateNext?.From, regionalNext?.From }.OfType<decimal>().ToList();
        return new MarginalRate(
            stateBracket.RatePct + regionalBracket.RatePct,
            stateBracket.RatePct,
            regionalBracket.RatePct,
            new BracketRange(from, nextEdges.Count > 0 ? nextEdges.Min() : null),
            taxableBase - from);
    }

    private static TaxDue TaxDueOn(Scale state, Scale regional, decimal taxableBase)
    {
        CheckBase(taxableBase);
        var stateTax = Tax(state.Brackets, taxableBase);
        var regionalTax = Tax(regional.Brackets, taxableBase);
        return new TaxDue(stateTax, regionalTax, stateTax + regionalTax);
    }

    private static YearScales ForYear(int year) =>
        All.FirstOrDefault(scales => scales.Year == year)
        ?? throw new ScaleNotFoundException(
            $"No scales for {year}; there are for {string.Join(", ", All.Select(scales => scales.Year))}");

    private static void CheckBase(decimal taxableBase)
    {
        if (taxableBase < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(taxableBase), taxableBase, "A base or allowance must be a number of euros from 0 up");
        }
    }

    private static (Bracket Bracket, Bracket? Next) BracketAt(IReadOnlyList<Bracket> brackets, decimal taxableBase)
    {
        var index = brackets.Count - 1;
        while (brackets[index].From > taxableBase) index--;
        return (brackets[index], index + 1 < brackets.Count ? brackets[index + 1] : null);
    }

    private static decimal Tax(IReadOnlyList<Bracket> brackets, decimal taxableBase)
    {
        var (bracket, _) = BracketAt(brackets, taxableBase);
        var rest = Math.Round(taxableBase - bracket.From, 2, MidpointRounding.AwayFromZero);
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

    private sealed record YearScales(int Year, Scale State, IReadOnlyDictionary<string, RegionalScale> Regions, SavingsScalePair Savings);
}
