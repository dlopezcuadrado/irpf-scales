using IrpfScales;

namespace IrpfScales.Tests;

public sealed class IrpfTests
{
    [Fact]
    public void GivesTheStretchTheCombinedRateHoldsOverAndHowFarIntoItTheBaseIs()
    {
        Assert.Equal(
            new MarginalRate(37m, 18.5m, 18.5m, new BracketRange(36_960m, 52_500m), 8_040m),
            Irpf.MarginalRate(45_000m, 2025, Region.Aragon));
    }

    [Theory]
    [InlineData(20_500, 20_200, 21_210)]
    [InlineData(13_000, 12_450, 13_072.5)]
    public void StartsTheCombinedBracketAtWhicheverScaleSteppedUpLast(decimal generalBase, decimal from, decimal to)
    {
        Assert.Equal(new BracketRange(from, to), Irpf.MarginalRate(generalBase, 2025, Region.Aragon).Bracket);
    }

    [Fact]
    public void PutsABaseExactlyOnAnEdgeInTheBracketThatStartsThere()
    {
        var atEdge = Irpf.MarginalRate(60_000m, 2025, Region.Aragon);
        Assert.Equal(45.5m, atEdge.RatePct);
        Assert.Equal(0m, atEdge.AboveBracketFloor);
    }

    [Fact]
    public void LeavesTheTopBracketOpen()
    {
        Assert.Equal(new BracketRange(300_000m, null), Irpf.MarginalRate(2_000_000m, 2025, Region.Aragon).Bracket);
    }

    [Theory]
    [InlineData(1, 0.1, 0.1, 0.2)]
    [InlineData(0.05, 0, 0, 0)]
    [InlineData(0.06, 0.01, 0.01, 0.02)]
    public void RoundsEachPartHalfUpToTheCent(decimal generalBase, decimal state, decimal regional, decimal total)
    {
        Assert.Equal(new TaxDue(state, regional, total), Irpf.TaxDue(generalBase, 2025, Region.Aragon));
    }

    [Fact]
    public void RefusesAYearWithNoScalesNamingTheYearsThereAre()
    {
        var error = Assert.Throws<ScaleNotFoundException>(() => Irpf.MarginalRate(30_000m, 2019, Region.Aragon));
        Assert.Matches("2019.*2025", error.Message);
    }

    [Fact]
    public void RefusesAValueThatIsntARegion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Irpf.TaxDue(30_000m, 2025, (Region)99));
    }

    [Fact]
    public void RefusesANegativeBase()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Irpf.MarginalRate(-1m, 2025, Region.Aragon));
    }

    [Fact]
    public void ListsTheYearsAndEachYearsRegions()
    {
        Assert.Equal([2023, 2024, 2025], Irpf.Years());
        Assert.Equal(Enum.GetValues<Region>(), Irpf.Regions(2025).Select(covered => covered.Region));
        Assert.Contains(new CoveredRegion(Region.Aragon, "Aragón"), Irpf.Regions(2025));
    }

    [Fact]
    public void KeysEachRegionByItsIsoCode()
    {
        Assert.Equal("AR", Region.Aragon.Code());
        Assert.True(RegionCodes.TryParse("MD", out var madrid));
        Assert.Equal(Region.Madrid, madrid);
        Assert.False(RegionCodes.TryParse("XX", out _));
        Assert.All(Enum.GetValues<Region>(), region => Assert.Matches("^[A-Z]{2}$", region.Code()));
    }

    [Fact]
    public void GivesTheSavingsRateAndTheStretchItHoldsOver()
    {
        Assert.Equal(
            new MarginalRate(23m, 11.5m, 11.5m, new BracketRange(50_000m, 200_000m), 10_000m),
            Irpf.SavingsMarginalRate(60_000m, 2025));
        Assert.Equal(new BracketRange(300_000m, null), Irpf.SavingsMarginalRate(2_000_000m, 2025).Bracket);
    }

    [Theory]
    [InlineData(2023, 28)]
    [InlineData(2024, 28)]
    [InlineData(2025, 30)]
    public void TopsTheSavingsRateOutAt28BeforeTwentyTwentyFiveAnd30FromIt(int year, decimal topRate)
    {
        Assert.Equal(topRate, Irpf.SavingsMarginalRate(400_000m, year).RatePct);
    }

    [Fact]
    public void RefusesASavingsBaseForAYearWithNoScalesOrBelowZero()
    {
        Assert.Throws<ScaleNotFoundException>(() => Irpf.SavingsTaxDue(1_000m, 2019));
        Assert.Throws<ArgumentOutOfRangeException>(() => Irpf.SavingsTaxDue(-1m, 2025));
    }

    [Fact]
    public void GivesThePublishedSavingsScalesWithTheirSources()
    {
        var (state, regional) = Irpf.SavingsScales(2025);
        Assert.Contains("art. 66", state.Law);
        Assert.Contains("art. 76", regional.Law);
        Assert.Equal(new Bracket(300_000m, 35_940m, 15m), regional.Brackets[^1]);
    }

    [Fact]
    public void RefusesAnAllowanceBelowZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Irpf.GrossTax(23_900m, 2_800m, 2025, Region.Aragon, new Allowance(-1m, 5_550m)));
    }

    [Fact]
    public void GivesThePublishedScalesWithTheirSources()
    {
        var (state, regional) = Irpf.Scales(2025, Region.Aragon);
        Assert.Contains("Ley 35/2006", state.Law);
        Assert.StartsWith("https://sede.agenciatributaria.gob.es/", regional.Source);
        Assert.Equal(new Bracket(13_072.5m, 1_241.89m, 12m), regional.Brackets[1]);
    }
}
