// Checks docs/wiki without writing anywhere except a temporary folder. Used by pull requests and locally:
//   node scripts/wiki/check.mjs [--source <dir>] [--examples <dir>]
import fs from "node:fs";
import os from "node:os";
import path from "node:path";

import { parseArgs } from "./cli.mjs";
import { buildWiki, formatErrors } from "./wiki-build.mjs";

const options = parseArgs(process.argv.slice(2));
const outDir = fs.mkdtempSync(path.join(os.tmpdir(), "wiki-check-"));

try {
    const { errors, files } = buildWiki({
        sourceDir: options.source,
        examplesDir: options.examples,
        outDir: path.join(outDir, "out"),
    });
    if (errors.length > 0) {
        console.error(formatErrors(errors));
        console.error(
            `\n${errors.length} problem(s) found in the wiki sources.`,
        );
        process.exitCode = 1;
    } else {
        console.log(`Wiki sources are valid (${files.length} files).`);
    }
} finally {
    fs.rmSync(outDir, { recursive: true, force: true });
}
