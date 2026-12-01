namespace IrpfScales;

/// <summary>Where a resident pays the regional part: a common-regime autonomous community, or Ceuta or Melilla.</summary>
public enum Region
{
    /// <summary>Andalucía.</summary>
    Andalucia,
    /// <summary>Aragón.</summary>
    Aragon,
    /// <summary>Principado de Asturias.</summary>
    Asturias,
    /// <summary>Illes Balears.</summary>
    IllesBalears,
    /// <summary>Canarias.</summary>
    Canarias,
    /// <summary>Cantabria.</summary>
    Cantabria,
    /// <summary>Castilla y León.</summary>
    CastillaYLeon,
    /// <summary>Castilla-La Mancha.</summary>
    CastillaLaMancha,
    /// <summary>Cataluña.</summary>
    Cataluna,
    /// <summary>Extremadura.</summary>
    Extremadura,
    /// <summary>Galicia.</summary>
    Galicia,
    /// <summary>La Rioja.</summary>
    LaRioja,
    /// <summary>Comunidad de Madrid.</summary>
    Madrid,
    /// <summary>Región de Murcia.</summary>
    Murcia,
    /// <summary>Comunitat Valenciana.</summary>
    ComunitatValenciana,
    /// <summary>Ceuta.</summary>
    Ceuta,
    /// <summary>Melilla.</summary>
    Melilla,
}

/// <summary>Each region's ISO 3166-2:ES code, as the scale files key it.</summary>
public static class RegionCodes
{
    private static readonly IReadOnlyDictionary<Region, string> Codes = new Dictionary<Region, string>
    {
        [Region.Andalucia] = "AN",
        [Region.Aragon] = "AR",
        [Region.Asturias] = "AS",
        [Region.IllesBalears] = "IB",
        [Region.Canarias] = "CN",
        [Region.Cantabria] = "CB",
        [Region.CastillaYLeon] = "CL",
        [Region.CastillaLaMancha] = "CM",
        [Region.Cataluna] = "CT",
        [Region.Extremadura] = "EX",
        [Region.Galicia] = "GA",
        [Region.LaRioja] = "RI",
        [Region.Madrid] = "MD",
        [Region.Murcia] = "MC",
        [Region.ComunitatValenciana] = "VC",
        [Region.Ceuta] = "CE",
        [Region.Melilla] = "ML",
    };

    private static readonly IReadOnlyDictionary<string, Region> ByCode =
        Codes.ToDictionary(entry => entry.Value, entry => entry.Key);

    /// <summary>The region's ISO 3166-2:ES code, e.g. "AR" for Aragón.</summary>
    public static string Code(this Region region) =>
        Codes.TryGetValue(region, out var code)
            ? code
            : throw new ArgumentOutOfRangeException(nameof(region), region, "Not a region");

    /// <summary>The region with an ISO 3166-2:ES code, if it is one.</summary>
    public static bool TryParse(string code, out Region region) => ByCode.TryGetValue(code, out region);
}
