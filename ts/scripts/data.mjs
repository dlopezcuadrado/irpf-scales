import { readdirSync, readFileSync, writeFileSync } from "node:fs";

const scalesDir = new URL("../../scales/", import.meta.url);
const years = readdirSync(scalesDir)
  .filter((name) => /^\d{4}\.json$/.test(name))
  .sort()
  .map((name) => {
    const { $schema, ...scale } = JSON.parse(readFileSync(new URL(name, scalesDir), "utf8"));
    return scale;
  });

const body = `// Generated from scales/*.json by scripts/data.mjs.
import type { YearScales } from "./types.js";

export const SCALES: readonly YearScales[] = ${JSON.stringify(years, null, 2)};
`;
writeFileSync(new URL("../src/data.ts", import.meta.url), body);
console.log(`src/data.ts: ${years.map((y) => y.year).join(", ")}`);
