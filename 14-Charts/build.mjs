// Builds wwwroot: copies Bootstrap and Font Awesome, bundles dashboard.ts, compiles site.scss.
import { build } from "esbuild";
import * as sass from "sass";
import { cpSync, mkdirSync, writeFileSync } from "node:fs";

const w = "wwwroot";

cpSync("node_modules/bootstrap/dist", `${w}/lib/bootstrap`, { recursive: true });
cpSync("node_modules/@fortawesome/fontawesome-free", `${w}/lib/fontawesome`, { recursive: true });

await build({
    entryPoints: [`${w}/src/dashboard.ts`],
    outfile: `${w}/js/dashboard.min.js`,
    bundle: true,
    minify: true,
    sourcemap: "inline",
    target: "es2017",
});

mkdirSync(`${w}/css`, { recursive: true });
writeFileSync(`${w}/css/site.min.css`, sass.compile(`${w}/scss/site.scss`, { style: "compressed" }).css);
