using System.Text.Json;
using IrpfScales;

namespace IrpfScales.Tests;

public sealed class SharedCasesTests
{
    public static TheoryData<int, Case> Cases()
    {
        var data = new TheoryData<int, Case>();
        foreach (var set in CaseFiles())
        {
            foreach (var c in set.Cases) data.Add(set.Year, c);
        }
        return data;
    }

    private static IEnumerable<CaseFile> CaseFiles()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var files = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "cases"), "2*.json");
        Assert.NotEmpty(files);
        return files.Select(file => JsonSerializer.Deserialize<CaseFile>(File.ReadAllText(file), options)!);
    }

    public static TheoryData<int, GrossTaxCase> GrossTaxCases()
    {
        var data = new TheoryData<int, GrossTaxCase>();
        foreach (var set in CaseFiles())
        {
            foreach (var c in set.GrossTax) data.Add(set.Year, c);
        }
        return data;
    }

    public static TheoryData<int, SavingsCase> SavingsCases()
    {
        var data = new TheoryData<int, SavingsCase>();
        foreach (var set in CaseFiles())
        {
            foreach (var c in set.Savings) data.Add(set.Year, c);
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

    [Theory]
    [MemberData(nameof(SavingsCases))]
    public void GivesTheSavingsCasesAnswers(int year, SavingsCase c)
    {
        var marginal = Irpf.SavingsMarginalRate(c.Base, year);
        Assert.Equal(c.Marginal, new ExpectedMarginal(marginal.RatePct, marginal.StatePct, marginal.RegionalPct));
        var tax = Irpf.SavingsTaxDue(c.Base, year);
        Assert.Equal(c.Tax, new ExpectedTax(tax.State, tax.Regional, tax.Total));
    }

    [Theory]
    [MemberData(nameof(GrossTaxCases))]
    public void GivesTheGrossTaxCasesAnswers(int year, GrossTaxCase c)
    {
        Assert.True(RegionCodes.TryParse(c.Region, out var region), $"{c.Region} isn't a region code");
        Assert.Equal(c.GrossTax, Irpf.GrossTax(c.GeneralBase, c.SavingsBase, year, region, c.Allowance));
    }

    public sealed record CaseFile(
        int Year, IReadOnlyList<Case> Cases, IReadOnlyList<SavingsCase> Savings, IReadOnlyList<GrossTaxCase> GrossTax);

    public sealed record GrossTaxCase(
        decimal GeneralBase, decimal SavingsBase, string Region, Allowance Allowance, GrossTax GrossTax)
    {
        public override string ToString() => $"{Region} gross tax on {GeneralBase} + {SavingsBase} €";
    }

    public sealed record SavingsCase(decimal Base, ExpectedMarginal Marginal, ExpectedTax Tax)
    {
        public override string ToString() => $"savings at {Base} €";
    }

    public sealed record Case(decimal Base, string Region, ExpectedMarginal Marginal, ExpectedTax Tax)
    {
        public override string ToString() => $"{Region} at {Base} €";
    }

    public sealed record ExpectedMarginal(decimal RatePct, decimal StatePct, decimal RegionalPct);

    public sealed record ExpectedTax(decimal State, decimal Regional, decimal Total);
}
