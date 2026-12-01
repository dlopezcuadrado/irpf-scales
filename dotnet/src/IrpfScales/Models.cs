namespace IrpfScales;

/// <summary>One row of a published scale.</summary>
/// <param name="From">Lower bound, in euros of general taxable base.</param>
/// <param name="Quota">Tax due at <paramref name="From"/>, as the official table prints it.</param>
/// <param name="RatePct">Rate on the base above <paramref name="From"/>, in percent.</param>
public sealed record Bracket(decimal From, decimal Quota, decimal RatePct);

/// <summary>A published scale, with the page it was copied from and the provision it comes from.</summary>
public record Scale(string Source, string Law, IReadOnlyList<Bracket> Brackets);

/// <summary>A region's published scale.</summary>
public sealed record RegionalScale(string Name, string Source, string Law, IReadOnlyList<Bracket> Brackets)
    : Scale(Source, Law, Brackets);

/// <summary>The state scale and one region's, for one tax year.</summary>
public sealed record ScalePair(Scale State, RegionalScale Regional);

/// <summary>The state and regional savings-base scales for one tax year; the regional one is set by the state law, the same for every region.</summary>
public sealed record SavingsScalePair(Scale State, Scale Regional);

/// <summary>A region with a scale for a year.</summary>
public sealed record CoveredRegion(Region Region, string Name);

/// <summary>The stretch of base over which a combined rate holds; <see cref="To"/> is null for the top one.</summary>
public sealed record BracketRange(decimal From, decimal? To);

/// <summary>The combined state + regional rate on the next euro of base.</summary>
/// <param name="RatePct">State + regional, in percent.</param>
/// <param name="StatePct">The state part, in percent.</param>
/// <param name="RegionalPct">The regional part, in percent.</param>
/// <param name="Bracket">The stretch of base the combined rate holds over.</param>
/// <param name="AboveBracketFloor">How far the base is above <see cref="BracketRange.From"/>: what a deduction can take off at this rate.</param>
public sealed record MarginalRate(decimal RatePct, decimal StatePct, decimal RegionalPct, BracketRange Bracket, decimal AboveBracketFloor);

/// <summary>The tax on a base: each part rounded half up to the cent, the total their sum.</summary>
public sealed record TaxDue(decimal State, decimal Regional, decimal Total);

/// <summary>The personal and family allowance (<i>mínimo personal y familiar</i>), in euros.</summary>
/// <param name="State">The state's.</param>
/// <param name="Regional">The region's, after its own changes to the state amounts.</param>
public sealed record Allowance(decimal State, decimal Regional);

/// <summary>The <i>cuota íntegra</i>: the scales on each base less the scales on the part of it the allowance covers.</summary>
/// <param name="General">The part from the general base.</param>
/// <param name="Savings">The part from the savings base.</param>
/// <param name="State">The <i>cuota íntegra estatal</i>.</param>
/// <param name="Regional">The <i>cuota íntegra autonómica</i>.</param>
/// <param name="Total">State + regional.</param>
public sealed record GrossTax(TaxDue General, TaxDue Savings, decimal State, decimal Regional, decimal Total);

/// <summary>A year or region with no scale here.</summary>
public sealed class ScaleNotFoundException(string message) : Exception(message);
