import { readdirSync, readFileSync } from "node:fs";
import Ajv2020 from "ajv/dist/2020.js";
import addFormats from "ajv-formats";

const read = (path) => JSON.parse(readFileSync(new URL(`../${path}`, import.meta.url), "utf8"));
const cents = (n) => Math.round(n * 100);
const failures = [];
const fail = (where, message) => failures.push(`${where}: ${message}`);

function checkScale(where, { brackets }) {
  if (brackets[0].from !== 0) fail(where, "the first bracket must start at 0");
  if (brackets[0].quota !== 0) fail(where, "the first bracket's quota must be 0");
  for (let i = 1; i < brackets.length; i++) {
    const previous = brackets[i - 1];
    const bracket = brackets[i];
    if (bracket.from <= previous.from) fail(where, `bracket ${i} doesn't start above the one before`);
    const expected = cents(previous.quota) + Math.round((cents(bracket.from) - cents(previous.from)) * previous.ratePct / 100);
    if (Math.abs(expected - cents(bracket.quota)) > 1) {
      fail(where, `quota at ${bracket.from} is ${bracket.quota}, the brackets give ${expected / 100}`);
    }
  }
}

function apply(brackets, base) {
  const bracket = brackets.findLast((b) => b.from <= base);
  const tax = cents(bracket.quota) + Math.round((cents(base) - cents(bracket.from)) * bracket.ratePct / 100);
  return { ratePct: bracket.ratePct, tax: tax / 100 };
}

function checkCase(where, c, stateScale, regionalScale) {
  const state = apply(stateScale.brackets, c.base);
  const regional = apply(regionalScale.brackets, c.base);
  const got = {
    marginal: { ratePct: state.ratePct + regional.ratePct, statePct: state.ratePct, regionalPct: regional.ratePct },
    tax: { state: state.tax, regional: regional.tax, total: (cents(state.tax) + cents(regional.tax)) / 100 },
  };
  if (JSON.stringify(got) !== JSON.stringify({ marginal: c.marginal, tax: c.tax })) {
    fail(where, `expected ${JSON.stringify({ marginal: c.marginal, tax: c.tax })}, the scales give ${JSON.stringify(got)}`);
  }
}

function grossHalf(generalScale, savingsScale, { generalBase, savingsBase }, allowance) {
  const onGeneral = Math.min(cents(allowance), cents(generalBase)) / 100;
  const onSavings = Math.min(cents(allowance) - cents(onGeneral), cents(savingsBase)) / 100;
  const less = (brackets, base, part) => (cents(apply(brackets, base).tax) - cents(apply(brackets, part).tax)) / 100;
  return {
    general: less(generalScale.brackets, generalBase, onGeneral),
    savings: less(savingsScale.brackets, savingsBase, onSavings),
  };
}

const years = readdirSync(new URL("../scales/", import.meta.url))
  .filter((name) => /^\d{4}\.json$/.test(name))
  .map((name) => name.slice(0, 4));

const ajv = new Ajv2020({ allErrors: true });
addFormats(ajv);
const validate = ajv.compile(read("scales/schema.json"));

for (const year of years) {
  const scale = read(`scales/${year}.json`);
  if (!validate(scale)) {
    for (const error of validate.errors) fail(`scales/${year}.json${error.instancePath}`, error.message);
    continue;
  }
  if (String(scale.year) !== year) fail(`scales/${year}.json`, `says year ${scale.year}`);
  checkScale(`${year} state`, scale.state);
  for (const [code, region] of Object.entries(scale.regions)) checkScale(`${year} ${code}`, region);
  checkScale(`${year} savings state`, scale.savings.state);
  checkScale(`${year} savings regional`, scale.savings.regional);

  const { cases, savings, grossTax } = read(`cases/${year}.json`);
  for (const c of cases) {
    const where = `cases/${year}.json base ${c.base} ${c.region}`;
    const region = scale.regions[c.region];
    if (!region) {
      fail(where, "no scale for that region");
      continue;
    }
    checkCase(where, c, scale.state, region);
  }
  for (const c of savings) checkCase(`cases/${year}.json savings base ${c.base}`, c, scale.savings.state, scale.savings.regional);
  for (const c of grossTax) {
    const where = `cases/${year}.json gross tax on ${c.generalBase} + ${c.savingsBase} ${c.region}`;
    const region = scale.regions[c.region];
    if (!region) {
      fail(where, "no scale for that region");
      continue;
    }
    const state = grossHalf(scale.state, scale.savings.state, c, c.allowance.state);
    const regional = grossHalf(region, scale.savings.regional, c, c.allowance.regional);
    const sum = (a, b) => (cents(a) + cents(b)) / 100;
    const got = {
      general: { state: state.general, regional: regional.general, total: sum(state.general, regional.general) },
      savings: { state: state.savings, regional: regional.savings, total: sum(state.savings, regional.savings) },
      state: sum(state.general, state.savings),
      regional: sum(regional.general, regional.savings),
      total: (cents(state.general) + cents(state.savings) + cents(regional.general) + cents(regional.savings)) / 100,
    };
    if (JSON.stringify(got) !== JSON.stringify(c.grossTax)) {
      fail(where, `expected ${JSON.stringify(c.grossTax)}, the scales give ${JSON.stringify(got)}`);
    }
  }
  const caseCount = cases.length + savings.length + grossTax.length;
  console.log(`${year}: ${3 + Object.keys(scale.regions).length} scales, ${caseCount} cases`);
}

if (failures.length) {
  console.error(failures.join("\n"));
  process.exit(1);
}
