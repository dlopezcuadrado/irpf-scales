import { SCALES } from "./data.js";
import { Region } from "./types.js";
import type { Bracket, MarginalRate, Query, RegionalScale, SavingsQuery, Scale, TaxDue, YearScales } from "./types.js";

export { Region } from "./types.js";
export type { Bracket, MarginalRate, Query, RegionalScale, SavingsQuery, Scale, TaxDue, YearScales } from "./types.js";

/** A year or region with no scale here. */
export class ScaleNotFoundError extends Error {
  override name = "ScaleNotFoundError";
}

/** The tax years with scales, oldest first. */
export function years(): number[] {
  return SCALES.map((scales) => scales.year);
}

/** The regions with a scale for a year. */
export function regions(year: number): { region: Region; name: string }[] {
  const forYear = yearScales(year).regions;
  return Object.values(Region).flatMap((region) => {
    const scale = forYear[region];
    return scale ? [{ region, name: scale.name }] : [];
  });
}

/** The state and regional scales for a year and region, as published. */
export function scales(year: number, region: Region): { state: Scale; regional: RegionalScale } {
  const forYear = yearScales(year);
  const regional = forYear.regions[region];
  if (!regional) {
    const known = Object.keys(forYear.regions).join(", ");
    throw new ScaleNotFoundError(`No scale for region ${region} in ${year}; there is for ${known}`);
  }
  return { state: forYear.state, regional };
}

/** The state and regional savings-base scales for a year, as published. */
export function savingsScales(year: number): { state: Scale; regional: Scale } {
  return yearScales(year).savings;
}

/** The combined state + regional rate on the next euro of general base. */
export function marginalRate(query: Query): MarginalRate {
  return marginalRateOn(scales(query.year, query.region), query.base);
}

/** The tax on a general base: each part rounded half up to the cent, the total their sum. */
export function taxDue(query: Query): TaxDue {
  return taxDueOn(scales(query.year, query.region), query.base);
}

/** The combined state + regional rate on the next euro of savings base. */
export function savingsMarginalRate(query: SavingsQuery): MarginalRate {
  return marginalRateOn(savingsScales(query.year), query.base);
}

/** The tax on a savings base: each part rounded half up to the cent, the total their sum. */
export function savingsTaxDue(query: SavingsQuery): TaxDue {
  return taxDueOn(savingsScales(query.year), query.base);
}

function marginalRateOn({ state, regional }: { state: Scale; regional: Scale }, unchecked: number): MarginalRate {
  const base = checkedBase(unchecked);
  const s = bracketAt(state.brackets, base);
  const r = bracketAt(regional.brackets, base);
  const from = Math.max(s.bracket.from, r.bracket.from);
  const nextEdges = [s.next?.from, r.next?.from].filter((edge): edge is number => edge !== undefined);
  return {
    ratePct: s.bracket.ratePct + r.bracket.ratePct,
    statePct: s.bracket.ratePct,
    regionalPct: r.bracket.ratePct,
    bracket: { from, to: nextEdges.length > 0 ? Math.min(...nextEdges) : null },
    aboveBracketFloor: (toCents(base) - toCents(from)) / 100,
  };
}

function taxDueOn({ state, regional }: { state: Scale; regional: Scale }, unchecked: number): TaxDue {
  const base = checkedBase(unchecked);
  const stateCents = taxCents(state.brackets, base);
  const regionalCents = taxCents(regional.brackets, base);
  return { state: stateCents / 100, regional: regionalCents / 100, total: (stateCents + regionalCents) / 100 };
}

function yearScales(year: number): YearScales {
  const found = SCALES.find((scales) => scales.year === year);
  if (!found) throw new ScaleNotFoundError(`No scales for ${year}; there are for ${years().join(", ")}`);
  return found;
}

function checkedBase(base: number): number {
  if (!Number.isFinite(base) || base < 0) throw new RangeError(`The base must be a number of euros from 0 up, not ${base}`);
  return base;
}

function bracketAt(brackets: readonly Bracket[], base: number): { bracket: Bracket; next: Bracket | undefined } {
  const index = brackets.findLastIndex((bracket) => bracket.from <= base);
  return { bracket: brackets[index]!, next: brackets[index + 1] };
}

function taxCents(brackets: readonly Bracket[], base: number): number {
  const { bracket } = bracketAt(brackets, base);
  const restCents = toCents(base) - toCents(bracket.from);
  const basisPoints = Math.round(bracket.ratePct * 100);
  return toCents(bracket.quota) + Math.floor((restCents * basisPoints + 5_000) / 10_000);
}

function toCents(euros: number): number {
  return Math.round(euros * 100);
}
