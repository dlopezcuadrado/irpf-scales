using System.Text.Json;
using IrpfScales;

namespace IrpfScales.Tests;

public sealed class SharedCasesTests
{
    public static TheoryData<int, Case> Cases()
    {
        var data = new TheoryData<int, Case>();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var files = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "cases"), "2*.json");
        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            var set = JsonSerializer.Deserialize<CaseFile>(File.ReadAllText(file), options)!;
            foreach (var c in set.Cases) data.Add(set.Year, c);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void GivesTheCasesAnswers(int year, Case c)
    {
        Assert.True(RegionCodes.TryParse(c.Region, out var region), $"{c.Region} isn't a region code");
        var marginal = Irpf.MarginalRate(c.Base, year, region);
        Assert.Equal(c.Marginal, new ExpectedMarginal(marginal.RatePct, marginal.StatePct, marginal.RegionalPct));
        var tax = Irpf.TaxDue(c.Base, year, region);
        Assert.Equal(c.Tax, new ExpectedTax(tax.State, tax.Regional, tax.Total));
    }

    public sealed record CaseFile(int Year, IReadOnlyList<Case> Cases);

    public sealed record Case(decimal Base, string Region, ExpectedMarginal Marginal, ExpectedTax Tax)
    {
        public override string ToString() => $"{Region} at {Base} €";
    }

    public sealed record ExpectedMarginal(decimal RatePct, decimal StatePct, decimal RegionalPct);

    public sealed record ExpectedTax(decimal State, decimal Regional, decimal Total);
}
