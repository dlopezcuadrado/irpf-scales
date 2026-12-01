/** Where a resident pays the regional part: a common-regime autonomous community, or Ceuta or Melilla. Each value is its ISO 3166-2:ES code. */
export enum Region {
  Andalucia = "AN",
  Aragon = "AR",
  Asturias = "AS",
  IllesBalears = "IB",
  Canarias = "CN",
  Cantabria = "CB",
  CastillaYLeon = "CL",
  CastillaLaMancha = "CM",
  Cataluna = "CT",
  Extremadura = "EX",
  Galicia = "GA",
  LaRioja = "RI",
  Madrid = "MD",
  Murcia = "MC",
  ComunitatValenciana = "VC",
  Ceuta = "CE",
  Melilla = "ML",
}

export interface Bracket {
  /** Lower bound, in euros of general taxable base. */
  readonly from: number;
  /** Tax due at `from`, as the official table prints it. */
  readonly quota: number;
  /** Rate on the base above `from`, in percent. */
  readonly ratePct: number;
}

export interface Scale {
  /** The official page the scale was copied from. */
  readonly source: string;
  /** The provision it comes from. */
  readonly law: string;
  readonly brackets: readonly Bracket[];
}

export interface RegionalScale extends Scale {
  readonly name: string;
}

export interface YearScales {
  readonly year: number;
  readonly state: Scale;
  readonly regions: Readonly<Partial<Record<Region, RegionalScale>>>;
  /** The savings-base scales; the regional one is set by the state law, the same for every region. */
  readonly savings: { readonly state: Scale; readonly regional: Scale };
}

export interface Query {
  /** General taxable base (*base liquidable general*), in euros. */
  readonly base: number;
  /** Tax year, e.g. 2025 for the Renta filed in 2026. */
  readonly year: number;
  readonly region: Region;
}

/** The personal and family allowance (*mínimo personal y familiar*), in euros: the state's, and the region's after its own changes. */
export interface Allowance {
  readonly state: number;
  readonly regional: number;
}

export interface GrossTaxQuery {
  /** General taxable base (*base liquidable general*), in euros. */
  readonly generalBase: number;
  /** Savings taxable base (*base liquidable del ahorro*), in euros. */
  readonly savingsBase: number;
  /** Tax year, e.g. 2025 for the Renta filed in 2026. */
  readonly year: number;
  readonly region: Region;
  readonly allowance: Allowance;
}

/** The *cuota íntegra*: the scales on each base less the scales on the part of it the allowance covers. */
export interface GrossTax {
  readonly general: TaxDue;
  readonly savings: TaxDue;
  /** The *cuota íntegra estatal*. */
  readonly state: number;
  /** The *cuota íntegra autonómica*. */
  readonly regional: number;
  readonly total: number;
}

export interface SavingsQuery {
  /** Savings taxable base (*base liquidable del ahorro*), in euros. */
  readonly base: number;
  /** Tax year, e.g. 2025 for the Renta filed in 2026. */
  readonly year: number;
}

export interface MarginalRate {
  /** State + regional rate on the next euro, in percent. */
  readonly ratePct: number;
  readonly statePct: number;
  readonly regionalPct: number;
  /** The stretch of base over which that combined rate holds; `to` is null for the top one. */
  readonly bracket: { readonly from: number; readonly to: number | null };
  /** How far the base is above `bracket.from`: what a deduction can take off at this rate. */
  readonly aboveBracketFloor: number;
}

export interface TaxDue {
  readonly state: number;
  readonly regional: number;
  readonly total: number;
}
