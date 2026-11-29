// Builds docs/wiki and mirrors the result into a checked-out wiki repository (commit and push on change):
//   node scripts/wiki/sync.mjs --wiki <checkout-dir> [--source <dir>] [--examples <dir>]
// The commit message uses the GITHUB_SHA environment variable when it is set.
import fs from "node:fs";
import os from "node:os";
import path from "node:path";

import { parseArgs } from "./cli.mjs";
import { buildWiki, formatErrors, syncToWiki } from "./wiki-build.mjs";

const options = parseArgs(process.argv.slice(2));
if (!options.wiki) {
    console.error("Missing --wiki <checkout-dir>.");
    process.exit(2);
}

const workDir = fs.mkdtempSync(path.join(os.tmpdir(), "wiki-sync-"));
try {
    const builtDir = path.join(workDir, "out");
    const { errors } = buildWiki({
        sourceDir: options.source,
        examplesDir: options.examples,
        outDir: builtDir,
    });
    if (errors.length > 0) {
        console.error(formatErrors(errors));
        console.error(
            `\n${errors.length} problem(s) found in the wiki sources. Nothing was synced.`,
        );
        process.exit(1);
    }

    const sha = process.env.GITHUB_SHA
        ? process.env.GITHUB_SHA.slice(0, 7)
        : "local";
    const { changed } = syncToWiki({
        builtDir,
        wikiDir: options.wiki,
        message: `Sync wiki from ${sha}`,
        author: {
            name: "github-actions[bot]",
            email: "41898282+github-actions[bot]@users.noreply.github.com",
        },
    });
    console.log(
        changed ? "Wiki updated and pushed." : "Wiki is already up to date.",
    );
} finally {
    fs.rmSync(workDir, { recursive: true, force: true });
}
