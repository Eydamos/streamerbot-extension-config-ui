// Shared helpers for the command-line entry points. No wiki logic lives here.
import path from "node:path";
import { fileURLToPath } from "node:url";

const repoRoot = path.resolve(
    path.dirname(fileURLToPath(import.meta.url)),
    "..",
    "..",
);

// Parses "--name value" pairs and returns them together with the repository defaults.
export function parseArgs(argv) {
    const options = {
        source: path.join(repoRoot, "docs", "wiki"),
        examples: path.join(repoRoot, "ExtensionConfigUi.Examples"),
        wiki: null,
    };
    for (let index = 0; index < argv.length; index += 2) {
        const name = argv[index];
        const value = argv[index + 1];
        if (
            !name.startsWith("--") ||
            value === undefined ||
            !(name.slice(2) in options)
        ) {
            throw new Error(
                `Unknown or incomplete argument '${name}'. Known: --source, --examples, --wiki.`,
            );
        }
        options[name.slice(2)] = path.resolve(value);
    }
    return options;
}
