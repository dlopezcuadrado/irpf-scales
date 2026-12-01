import assert from "node:assert/strict";
import { readdirSync, readFileSync } from "node:fs";
import { describe, it } from "node:test";
import {
  grossTax,
  marginalRate,
  Region,
  regions,
  savingsMarginalRate,
  savingsScales,
  savingsTaxDue,
  ScaleNotFoundError,
  scales,
  taxDue,
  years,
} from "../dist/index.js";

const casesDir = new URL("../../cases/", import.meta.url);
const caseFiles = readdirSync(casesDir).filter((name) => /^\d{4}\.json$/.test(name));

describe("the shared cases", () => {
  for (const file of caseFiles) {
    const { year, cases, savings, grossTax: grossTaxCases } = JSON.parse(readFileSync(new URL(file, casesDir), "utf8"));
    for (const c of cases) {
      it(`${year} ${c.region} at ${c.base} €`, () => {
        const query = { base: c.base, year, region: c.region };
        const { ratePct, statePct, regionalPct } = marginalRate(query);
        assert.deepEqual({ ratePct, statePct, regionalPct }, c.marginal);
        assert.deepEqual(taxDue(query), c.tax);
      });
    }
    for (const c of savings) {
      it(`${year} savings at ${c.base} €`, () => {
        const query = { base: c.base, year };
        const { ratePct, statePct, regionalPct } = savingsMarginalRate(query);
        assert.deepEqual({ ratePct, statePct, regionalPct }, c.marginal);
        assert.deepEqual(savingsTaxDue(query), c.tax);
      });
    }
    for (const c of grossTaxCases) {
      it(`${year} ${c.region} gross tax on ${c.generalBase} + ${c.savingsBase} €`, () => {
        const { generalBase, savingsBase, region, allowance } = c;
        assert.deepEqual(grossTax({ generalBase, savingsBase, year, region, allowance }), c.grossTax);
      });
    }
  }
});

describe("marginalRate", () => {
  it("gives the stretch of base the combined rate holds over, and how far into it the base is", () => {
    assert.deepEqual(marginalRate({ base: 45_000, year: 2025, region: Region.Aragon }), {
      ratePct: 37,
      statePct: 18.5,
      regionalPct: 18.5,
      bracket: { from: 36_960, to: 52_500 },
      aboveBracketFloor: 8_040,
    });
  });

  it("starts the combined bracket at whichever scale stepped up last", () => {
    assert.deepEqual(marginalRate({ base: 20_500, year: 2025, region: Region.Aragon }).bracket, { from: 20_200, to: 21_210 });
    assert.deepEqual(marginalRate({ base: 13_000, year: 2025, region: Region.Aragon }).bracket, { from: 12_450, to: 13_072.5 });
  });

  it("puts a base exactly on an edge in the bracket that starts there", () => {
    const atEdge = marginalRate({ base: 60_000, year: 2025, region: Region.Aragon });
    assert.equal(atEdge.ratePct, 45.5);
    assert.equal(atEdge.aboveBracketFloor, 0);
  });

  it("leaves the top bracket open", () => {
    assert.deepEqual(marginalRate({ base: 2_000_000, year: 2025, region: Region.Aragon }).bracket, { from: 300_000, to: null });
  });
});

describe("taxDue", () => {
  it("rounds each part half up to the cent", () => {
    assert.deepEqual(taxDue({ base: 1, year: 2025, region: Region.Aragon }), { state: 0.1, regional: 0.1, total: 0.2 });
  });

  it("takes cents of base", () => {
    assert.deepEqual(taxDue({ base: 0.05, year: 2025, region: Region.Aragon }), { state: 0, regional: 0, total: 0 });
    assert.deepEqual(taxDue({ base: 0.06, year: 2025, region: Region.Aragon }), { state: 0.01, regional: 0.01, total: 0.02 });
  });
});

describe("the savings base", () => {
  it("gives the stretch of base the combined rate holds over, and how far into it the base is", () => {
    assert.deepEqual(savingsMarginalRate({ base: 60_000, year: 2025 }), {
      ratePct: 23,
      statePct: 11.5,
      regionalPct: 11.5,
      bracket: { from: 50_000, to: 200_000 },
      aboveBracketFloor: 10_000,
    });
  });

  it("tops out at 28% before 2025 and at 30% from it", () => {
    assert.equal(savingsMarginalRate({ base: 400_000, year: 2024 }).ratePct, 28);
    assert.equal(savingsMarginalRate({ base: 400_000, year: 2025 }).ratePct, 30);
  });

  it("leaves the top bracket open", () => {
    assert.deepEqual(savingsMarginalRate({ base: 2_000_000, year: 2025 }).bracket, { from: 300_000, to: null });
  });

  it("refuses a year with no scales and a base below 0", () => {
    assert.throws(() => savingsTaxDue({ base: 1_000, year: 2019 }), ScaleNotFoundError);
    assert.throws(() => savingsTaxDue({ base: -1, year: 2025 }), RangeError);
  });

  it("gives the published scales with their sources", () => {
    const { state, regional } = savingsScales(2025);
    assert.match(state.law, /art\. 66/);
    assert.match(regional.law, /art\. 76/);
    assert.match(regional.source, /gravamen-base-liquidable-ahorro/);
  });
});

describe("grossTax", () => {
  const query = { generalBase: 23_900, savingsBase: 2_800, year: 2025, region: Region.Aragon };

  it("refuses an allowance below 0", () => {
    assert.throws(() => grossTax({ ...query, allowance: { state: -1, regional: 5_550 } }), RangeError);
  });

  it("refuses a code no region has", () => {
    assert.throws(() => grossTax({ ...query, region: "XX", allowance: { state: 5_550, regional: 5_550 } }), ScaleNotFoundError);
  });
});

describe("what isn't covered", () => {
  it("refuses a year with no scales, naming the years there are", () => {
    assert.throws(() => marginalRate({ base: 30_000, year: 2019, region: Region.Aragon }), (error) => {
      assert.ok(error instanceof ScaleNotFoundError);
      assert.match(error.message, /2019.*2025/);
      return true;
    });
  });

  it("refuses a code no region has, naming the ones there are", () => {
    assert.throws(() => taxDue({ base: 30_000, year: 2025, region: "XX" }), (error) => {
      assert.ok(error instanceof ScaleNotFoundError);
      assert.match(error.message, /XX.*AN, AR/);
      return true;
    });
  });

  it("refuses a base that isn't a number of euros from 0 up", () => {
    for (const base of [-1, Number.NaN, Number.POSITIVE_INFINITY]) {
      assert.throws(() => marginalRate({ base, year: 2025, region: Region.Aragon }), RangeError);
    }
  });
});

describe("what is covered", () => {
  it("lists the years and each year's regions", () => {
    assert.deepEqual(years(), [2023, 2024, 2025]);
    assert.deepEqual(
      regions(2025).map(({ region }) => region),
      Object.values(Region),
    );
    assert.deepEqual(regions(2025)[1], { region: Region.Aragon, name: "Aragón" });
  });

  it("has a region for each code the scale files may use", () => {
    const schema = JSON.parse(readFileSync(new URL("../../scales/schema.json", import.meta.url), "utf8"));
    assert.deepEqual(Object.values(Region), schema.properties.regions.propertyNames.enum);
  });

  it("gives the published scales with their sources", () => {
    const { state, regional } = scales(2025, Region.Aragon);
    assert.match(state.law, /Ley 35\/2006/);
    assert.match(regional.source, /^https:\/\/sede\.agenciatributaria\.gob\.es\//);
  });
});
