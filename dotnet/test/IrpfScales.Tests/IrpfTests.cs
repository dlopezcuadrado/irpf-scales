using IrpfScales;

namespace IrpfScales.Tests;

public sealed class IrpfTests
{
    [Fact]
    public void GivesTheStretchTheCombinedRateHoldsOverAndHowFarIntoItTheBaseIs()
    {
        Assert.Equal(
            new MarginalRate(37m, 18.5m, 18.5m, new BracketRange(36_960m, 52_500m), 8_040m),
            Irpf.MarginalRate(45_000m, 2025, "AR"));
    }

    [Theory]
    [InlineData(20_500, 20_200, 21_210)]
    [InlineData(13_000, 12_450, 13_072.5)]
    public void StartsTheCombinedBracketAtWhicheverScaleSteppedUpLast(decimal generalBase, decimal from, decimal to)
    {
        Assert.Equal(new BracketRange(from, to), Irpf.MarginalRate(generalBase, 2025, "AR").Bracket);
    }

    [Fact]
    public void PutsABaseExactlyOnAnEdgeInTheBracketThatStartsThere()
    {
        var atEdge = Irpf.MarginalRate(60_000m, 2025, "AR");
        Assert.Equal(45.5m, atEdge.RatePct);
        Assert.Equal(0m, atEdge.AboveBracketFloor);
    }

    [Fact]
    public void LeavesTheTopBracketOpen()
    {
        Assert.Equal(new BracketRange(300_000m, null), Irpf.MarginalRate(2_000_000m, 2025, "AR").Bracket);
    }

    [Theory]
    [InlineData(1, 0.1, 0.1, 0.2)]
    [InlineData(0.05, 0, 0, 0)]
    [InlineData(0.06, 0.01, 0.01, 0.02)]
    public void RoundsEachPartHalfUpToTheCent(decimal generalBase, decimal state, decimal regional, decimal total)
    {
        Assert.Equal(new TaxDue(state, regional, total), Irpf.TaxDue(generalBase, 2025, "AR"));
    }

    [Fact]
    public void RefusesAYearWithNoScalesNamingTheYearsThereAre()
    {
        var error = Assert.Throws<ScaleNotFoundException>(() => Irpf.MarginalRate(30_000m, 2019, "AR"));
        Assert.Matches("2019.*2025", error.Message);
    }

    [Fact]
    public void RefusesARegionWithNoScaleThatYearNamingTheOnesThereAre()
    {
        var error = Assert.Throws<ScaleNotFoundException>(() => Irpf.TaxDue(30_000m, 2025, "MD"));
        Assert.Matches("MD.*AR", error.Message);
    }

    [Fact]
    public void RefusesANegativeBase()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Irpf.MarginalRate(-1m, 2025, "AR"));
    }

    [Fact]
    public void ListsTheYearsAndEachYearsRegions()
    {
        Assert.Equal([2025], Irpf.Years());
        Assert.Equal([new Region("AR", "Aragón")], Irpf.Regions(2025));
    }

    [Fact]
    public void GivesThePublishedScalesWithTheirSources()
    {
        var (state, regional) = Irpf.Scales(2025, "AR");
        Assert.Contains("Ley 35/2006", state.Law);
        Assert.StartsWith("https://sede.agenciatributaria.gob.es/", regional.Source);
        Assert.Equal(new Bracket(13_072.5m, 1_241.89m, 12m), regional.Brackets[1]);
    }
}
